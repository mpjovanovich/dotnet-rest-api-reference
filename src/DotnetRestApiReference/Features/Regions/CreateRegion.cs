using Dapper;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

internal static class CreateRegion
{
    internal record Request(string Name);

    public static IResult Handle(Request request, SqliteConnection connection)
    {
        if (string.IsNullOrEmpty(request.Name))
        {
            return Results.BadRequest("Region name cannot be empty");
        }

        if (IsDuplicate(request.Name, connection))
        {
            return Results.Conflict("Region name must be unique");
        }

        var region = Add(request.Name, connection);

        return Results.Created($"/regions/{region.Id}", region);
    }

    private static bool IsDuplicate(string name, SqliteConnection connection)
    {
        return connection.ExecuteScalar<int>(
            "SELECT COUNT(*) FROM regions WHERE name = @name", new { name }) > 0;
    }

    private static Region Add(string name, SqliteConnection connection)
    {
        var id = connection.ExecuteScalar<long>(
            "INSERT INTO regions (name) VALUES (@name) RETURNING id", new { name });

        return new Region(id, name);
    }
}
