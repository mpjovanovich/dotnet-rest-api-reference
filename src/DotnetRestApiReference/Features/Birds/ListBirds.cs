using Dapper;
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
        var sql = """
            SELECT b.id, b.common_name AS CommonName, b.species, b.image_url AS ImageUrl, br.region_id AS RegionId
            FROM birds b
            LEFT JOIN bird_regions br ON br.bird_id = b.id
            WHERE @regionId IS NULL
                OR b.id IN (SELECT bird_id FROM bird_regions WHERE region_id = @regionId)
            ORDER BY b.id, br.region_id
            """;
        var rows = connection.Query<BirdRow>(sql, new { regionId });

        return BirdRow.ToBirds(rows);
    }
}
