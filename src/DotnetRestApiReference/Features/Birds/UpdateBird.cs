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
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT COUNT(*) FROM birds
            WHERE (common_name = @commonName OR species = @species) AND id <> @exceptId
            """;
        command.Parameters.AddWithValue("@commonName", commonName);
        command.Parameters.AddWithValue("@species", species);
        command.Parameters.AddWithValue("@exceptId", exceptId);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static void Update(Bird bird, SqliteConnection connection)
    {
        // The transaction saves the bird and its regions together, or not at all.
        using var transaction = connection.BeginTransaction();

        using var updateCommand = connection.CreateCommand();
        updateCommand.CommandText = """
            UPDATE birds
            SET common_name = @commonName, species = @species, image_url = @imageUrl
            WHERE id = @id
            """;
        updateCommand.Parameters.AddWithValue("@commonName", bird.CommonName);
        updateCommand.Parameters.AddWithValue("@species", bird.Species);
        updateCommand.Parameters.AddWithValue("@imageUrl", bird.ImageUrl);
        updateCommand.Parameters.AddWithValue("@id", bird.Id);
        updateCommand.ExecuteNonQuery();

        // Replace the bird's old regions with the new ones.
        using var deleteCommand = connection.CreateCommand();
        deleteCommand.CommandText = "DELETE FROM bird_regions WHERE bird_id = @id";
        deleteCommand.Parameters.AddWithValue("@id", bird.Id);
        deleteCommand.ExecuteNonQuery();

        BirdQueries.AddRegions(bird.Id, bird.RegionIds, connection);

        transaction.Commit();
    }
}
