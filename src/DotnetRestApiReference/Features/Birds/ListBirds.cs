using System.Data;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

internal static class ListBirds
{
    // regionId comes from the query string, as in /birds?regionId=1
    public static IResult Handle(long? regionId, SqliteConnection connection)
    {
        var birds = GetAll(regionId, connection)
            .Select(BirdResponse.From)
            .ToList();

        return Results.Ok(birds);
    }

    private static List<Bird> GetAll(long? regionId, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
        SELECT b.id, b.common_name, b.species, b.image_url, br.region_id
        FROM birds b
        LEFT JOIN bird_regions br ON br.bird_id = b.id
        WHERE @regionId IS NULL
            OR b.id IN (SELECT bird_id FROM bird_regions WHERE region_id = @regionId)
        ORDER BY b.id, br.region_id
        """;
        command.Parameters.AddWithValue("@regionId", (object?)regionId ?? DBNull.Value);

        // The join returns one row per bird/region pair, so a bird with several
        // regions spans several rows. ORDER BY b.id keeps those rows together,
        // so a change in id means a new bird has started.
        var birds = new List<Bird>();
        Bird? current = null;

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var id = reader.GetInt64("id");
            if (current is null || current.Id != id)
            {
                current = new Bird(
                    id,
                    reader.GetString("common_name"),
                    reader.GetString("species"),
                    [],
                    reader.GetString("image_url"));
                birds.Add(current);
            }

            // A bird with no regions still gets one row, with a null region_id.
            if (!reader.IsDBNull("region_id"))
            {
                current.RegionIds.Add(reader.GetInt64("region_id"));
            }
        }

        return birds;
    }
}
