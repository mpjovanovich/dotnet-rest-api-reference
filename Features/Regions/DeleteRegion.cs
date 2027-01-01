using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

internal static class DeleteRegion
{
    public static IResult Handle(int id, SqliteConnection connection, BirdStore birdStore)
    {
        var region = RegionQueries.GetById(id, connection);
        if (region is null)
        {
            return Results.NotFound("Region not found");
        }

        // Check if region has birds
        if (birdStore.GetAll().Any(b => b.RegionIds.Contains(id)))
        {
            return Results.Conflict("Region has birds");
        }

        Delete(id, connection);

        return Results.Ok(region);
    }

    private static void Delete(int id, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM regions WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }
}
