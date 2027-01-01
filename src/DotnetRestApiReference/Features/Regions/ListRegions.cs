using System.Data;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

internal static class ListRegions
{
    public static IResult Handle(SqliteConnection connection) => Results.Ok(GetAll(connection));

    private static List<Region> GetAll(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name FROM regions ORDER BY id";

        var regions = new List<Region>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            regions.Add(new Region(reader.GetInt64("id"), reader.GetString("name")));
        }

        return regions;
    }
}
