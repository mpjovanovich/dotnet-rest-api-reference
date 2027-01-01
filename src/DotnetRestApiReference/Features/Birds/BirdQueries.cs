using Dapper;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

// Queries that more than one bird slice needs. A query that only one slice
// needs stays in that slice.
internal static class BirdQueries
{
    public static Bird? GetById(long id, SqliteConnection connection)
    {
        var sql = """
            SELECT b.id, b.common_name AS CommonName, b.species, b.image_url AS ImageUrl, br.region_id AS RegionId
            FROM birds b
            LEFT JOIN bird_regions br ON br.bird_id = b.id
            WHERE b.id = @id
            ORDER BY br.region_id
            """;
        var rows = connection.Query<BirdRow>(sql, new { id });

        return BirdRow.ToBirds(rows).SingleOrDefault();
    }

    public static bool RegionExists(long id, SqliteConnection connection)
    {
        return connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM regions WHERE id = @id", new { id }) > 0;
    }

    public static void AddRegions(long birdId, List<long> regionIds, SqliteConnection connection)
    {
        // Given a list, Dapper runs the SQL once for each item in it.
        connection.Execute(
            "INSERT INTO bird_regions (bird_id, region_id) VALUES (@birdId, @regionId)",
            regionIds.Select(regionId => new { birdId, regionId }));
    }
}
