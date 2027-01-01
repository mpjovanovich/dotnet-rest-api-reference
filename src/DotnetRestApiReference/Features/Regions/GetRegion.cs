using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Regions;

internal static class GetRegion
{
    public static IResult Handle(long id, SqliteConnection connection)
    {
        var region = RegionQueries.GetById(id, connection);
        if (region is null)
        {
            return Results.NotFound("Region not found");
        }

        return Results.Ok(region);
    }
}
