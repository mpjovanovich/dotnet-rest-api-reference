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
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM regions WHERE name = @name";
        command.Parameters.AddWithValue("@name", name);

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private static Region Add(string name, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO regions (name) VALUES (@name) RETURNING id";
        command.Parameters.AddWithValue("@name", name);
        var id = Convert.ToInt64(command.ExecuteScalar());

        return new Region(id, name);
    }
}
