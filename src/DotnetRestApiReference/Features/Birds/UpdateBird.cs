using Dapper;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

internal static class UpdateBird
{
    internal record Request(string CommonName, string Species, List<long> RegionIds, string ImageUrl);

    public static IResult Handle(long id, Request request, SqliteConnection connection)
    {
        // Check for empty required fields
        if (string.IsNullOrEmpty(request.CommonName)
            || string.IsNullOrEmpty(request.Species)
            || request.RegionIds is null
            || string.IsNullOrEmpty(request.ImageUrl))
        {
            return Results.BadRequest("Bird common name, species, region ids, and image are required");
        }

        if (BirdQueries.GetById(id, connection) is null)
        {
            return Results.NotFound("Bird not found");
        }

        // Check for invalid region ids
        if (request.RegionIds.Any(regionId => !BirdQueries.RegionExists(regionId, connection)))
        {
            return Results.BadRequest("Invalid region ids");
        }

        // Check if bird unique constraints are met
        if (IsDuplicate(request.CommonName, request.Species, exceptId: id, connection))
        {
            return Results.Conflict("Bird common name and species must be unique");
        }

        var regionIds = request.RegionIds.Distinct().ToList();
        var bird = new Bird(id, request.CommonName, request.Species, regionIds, request.ImageUrl);
        Update(bird, connection);

        return Results.Ok(BirdResponse.From(bird));
    }

    // exceptId keeps a bird from counting as a duplicate of itself.
    private static bool IsDuplicate(string commonName, string species, long exceptId, SqliteConnection connection)
    {
        var sql = """
            SELECT COUNT(*) FROM birds
            WHERE (common_name = @commonName OR species = @species) AND id <> @exceptId
            """;

        return connection.ExecuteScalar<int>(sql, new { commonName, species, exceptId }) > 0;
    }

    private static void Update(Bird bird, SqliteConnection connection)
    {
        // The transaction saves the bird and its regions together, or not at all.
        using var transaction = connection.BeginTransaction();

        var sql = """
            UPDATE birds
            SET common_name = @CommonName, species = @Species, image_url = @ImageUrl
            WHERE id = @Id
            """;
        connection.Execute(sql, new { bird.CommonName, bird.Species, bird.ImageUrl, bird.Id });

        // Replace the bird's old regions with the new ones.
        connection.Execute("DELETE FROM bird_regions WHERE bird_id = @Id", new { bird.Id });
        BirdQueries.AddRegions(bird.Id, bird.RegionIds, connection);

        transaction.Commit();
    }
}
