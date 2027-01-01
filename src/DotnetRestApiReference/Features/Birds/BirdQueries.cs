using System.Data;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

// Queries that more than one bird slice needs. A query that only one slice
// needs stays in that slice.
internal static class BirdQueries
{
    public static Bird? GetById(long id, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT b.id, b.common_name, b.species, b.image_url, br.region_id
            FROM birds b
            LEFT JOIN bird_regions br ON br.bird_id = b.id
            WHERE b.id = @id
            ORDER BY br.region_id
            """;
        command.Parameters.AddWithValue("@id", id);

        // The join returns one row for each of the bird's regions.
        Bird? bird = null;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            bird ??= new Bird(
                reader.GetInt64("id"),
                reader.GetString("common_name"),
                reader.GetString("species"),
                [],
                reader.GetString("image_url"));
            if (!reader.IsDBNull("region_id"))
            {
                bird.RegionIds.Add(reader.GetInt64("region_id"));
            }
        }

        return bird;
    }

    public static bool RegionExists(long id, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM regions WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    public static void AddRegions(long birdId, List<long> regionIds, SqliteConnection connection)
    {
        foreach (var regionId in regionIds)
        {
            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO bird_regions (bird_id, region_id) VALUES (@birdId, @regionId)";
            command.Parameters.AddWithValue("@birdId", birdId);
            command.Parameters.AddWithValue("@regionId", regionId);
            command.ExecuteNonQuery();
        }
    }
}
