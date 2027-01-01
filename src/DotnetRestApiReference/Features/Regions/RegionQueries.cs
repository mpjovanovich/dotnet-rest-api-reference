using Dapper;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

// Queries that more than one region slice needs. A query that only one slice
// needs stays in that slice.
internal static class RegionQueries
{
    public static Region? GetById(long id, SqliteConnection connection)
    {
        return connection.QuerySingleOrDefault<Region>(
            "SELECT id, name FROM regions WHERE id = @id", new { id });
    }
}
