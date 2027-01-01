using Dapper;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

internal static class ListRegions
{
    public static IResult Handle(SqliteConnection connection) => Results.Ok(GetAll(connection));

    private static List<Region> GetAll(SqliteConnection connection)
    {
        return connection.Query<Region>("SELECT id, name FROM regions ORDER BY id").ToList();
    }
}
