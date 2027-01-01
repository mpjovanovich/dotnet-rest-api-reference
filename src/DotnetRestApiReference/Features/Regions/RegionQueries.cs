using System.Data;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

// Queries that more than one region slice needs. A query that only one slice
// needs stays in that slice.
internal static class RegionQueries
{
    public static Region? GetById(long id, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, name FROM regions WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        return reader.Read() ? new Region(reader.GetInt64("id"), reader.GetString("name")) : null;
    }
}
