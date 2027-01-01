using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

internal static class CreateBird
{
    internal record Request(string CommonName, string Species, List<int> RegionIds, string ImageUrl);

    public static IResult Handle(Request request, SqliteConnection connection)
    {
        // Check for empty required fields
        if (string.IsNullOrEmpty(request.CommonName)
            || string.IsNullOrEmpty(request.Species)
            || request.RegionIds is null
            || string.IsNullOrEmpty(request.ImageUrl))
        {
            return Results.BadRequest("Bird common name, species, region ids, and image are required");
        }

        // Check for invalid region ids
        if (request.RegionIds.Any(id => !RegionExists(id, connection)))
        {
            return Results.BadRequest("Invalid region ids");
        }

        // Check if bird unique constraints are met
        if (IsDuplicate(request.CommonName, request.Species, connection))
        {
            return Results.Conflict("Bird common name and species must be unique");
        }

        var regionIds = request.RegionIds.Distinct().ToList();
        var bird = Add(request.CommonName, request.Species, regionIds, request.ImageUrl, connection);

        return Results.Created($"/birds/{bird.Id}", BirdResponse.From(bird));
    }

    private static bool RegionExists(int id, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM regions WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static bool IsDuplicate(string commonName, string species, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM birds WHERE common_name = @commonName OR species = @species";
        command.Parameters.AddWithValue("@commonName", commonName);
        command.Parameters.AddWithValue("@species", species);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static Bird Add(
        string commonName, string species, List<int> regionIds, string imageUrl, SqliteConnection connection)
    {
        // The transaction saves the bird and its regions together, or not at all.
        using var transaction = connection.BeginTransaction();

        using var birdCommand = connection.CreateCommand();
        birdCommand.CommandText = """
            INSERT INTO birds (common_name, species, image_url)
            VALUES (@commonName, @species, @imageUrl)
            RETURNING id
            """;
        birdCommand.Parameters.AddWithValue("@commonName", commonName);
        birdCommand.Parameters.AddWithValue("@species", species);
        birdCommand.Parameters.AddWithValue("@imageUrl", imageUrl);
        var id = Convert.ToInt32(birdCommand.ExecuteScalar());

        foreach (var regionId in regionIds)
        {
            using var regionCommand = connection.CreateCommand();
            regionCommand.CommandText = "INSERT INTO bird_regions (bird_id, region_id) VALUES (@birdId, @regionId)";
            regionCommand.Parameters.AddWithValue("@birdId", id);
            regionCommand.Parameters.AddWithValue("@regionId", regionId);
            regionCommand.ExecuteNonQuery();
        }

        transaction.Commit();

        return new Bird(id, commonName, species, regionIds, imageUrl);
    }
}
