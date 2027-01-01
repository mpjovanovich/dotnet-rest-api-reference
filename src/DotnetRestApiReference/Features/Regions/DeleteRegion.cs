using Dapper;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

internal static class DeleteRegion
{
    public static IResult Handle(long id, SqliteConnection connection)
    {
        var region = RegionQueries.GetById(id, connection);
        if (region is null)
        {
            return Results.NotFound("Region not found");
        }

        // Check if region has birds
        if (HasBirds(id, connection))
        {
            return Results.Conflict("Region has birds");
        }

        Delete(id, connection);

        return Results.Ok(region);
    }

    private static bool HasBirds(long id, SqliteConnection connection)
    {
        return connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM bird_regions WHERE region_id = @id", new { id }) > 0;
    }

    private static void Delete(long id, SqliteConnection connection)
    {
        connection.Execute("DELETE FROM regions WHERE id = @id", new { id });
    }
}
