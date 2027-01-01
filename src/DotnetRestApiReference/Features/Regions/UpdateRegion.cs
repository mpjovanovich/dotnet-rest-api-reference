using Dapper;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

internal static class UpdateRegion
{
    internal record Request(string Name);

    public static IResult Handle(long id, Request request, SqliteConnection connection)
    {
        if (string.IsNullOrEmpty(request.Name))
        {
            return Results.BadRequest("Region name cannot be empty");
        }

        if (RegionQueries.GetById(id, connection) is null)
        {
            return Results.NotFound("Region not found");
        }

        if (IsDuplicate(request.Name, exceptId: id, connection))
        {
            return Results.Conflict("Region name must be unique");
        }

        var region = new Region(id, request.Name);
        Update(region, connection);

        return Results.Ok(region);
    }

    // exceptId keeps a region from counting as a duplicate of itself.
    private static bool IsDuplicate(string name, long exceptId, SqliteConnection connection)
    {
        return connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM regions WHERE name = @name AND id <> @exceptId", new { name, exceptId }) > 0;
    }

    private static void Update(Region region, SqliteConnection connection)
    {
        connection.Execute(
            "UPDATE regions SET name = @name WHERE id = @id", new { name = region.Name, id = region.Id });
    }
}
