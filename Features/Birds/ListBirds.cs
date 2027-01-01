using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

internal static class ListBirds
{
    // regionId comes from the query string, as in /birds?regionId=1
    public static IResult Handle(int? regionId, SqliteConnection connection)
    {
        var birds = GetAll(regionId, connection)
            .Select(BirdResponse.From)
            .ToList();

        return Results.Ok(birds);
    }

    private static List<Bird> GetAll(int? regionId, SqliteConnection connection)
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

        // The join returns one row for each of a bird's regions, so a bird can
        // span several rows. Start a new bird only when the id changes.
        var birds = new List<Bird>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var id = reader.GetInt32(0);
            if (birds.Count == 0 || birds[^1].Id != id)
            {
                birds.Add(new Bird(id, reader.GetString(1), reader.GetString(2), [], reader.GetString(3)));
            }

            if (!reader.IsDBNull(4))
            {
                birds[^1].RegionIds.Add(reader.GetInt32(4));
            }
        }

        return birds;
    }
}
