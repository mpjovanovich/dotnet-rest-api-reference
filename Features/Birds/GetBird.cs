using System.Data;
using DotnetRestApiReference.Shared;
using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

internal static class GetBird
{
    internal record Response(int Id, string CommonName, string Species, List<Region> Regions, string ImageUrl);

    public static IResult Handle(int id, SqliteConnection connection)
    {
        var bird = BirdQueries.GetById(id, connection);
        if (bird is null)
        {
            return Results.NotFound("Bird not found");
        }

        var regions = GetRegions(id, connection);

        return Results.Ok(new Response(
            bird.Id, bird.CommonName, bird.Species, regions, $"/images/{bird.ImageUrl}"));
    }

    private static List<Region> GetRegions(int birdId, SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT r.id, r.name
            FROM regions r
            JOIN bird_regions br ON br.region_id = r.id
            WHERE br.bird_id = @birdId
            ORDER BY r.id
            """;
        command.Parameters.AddWithValue("@birdId", birdId);

        var regions = new List<Region>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            regions.Add(new Region(reader.GetInt32("id"), reader.GetString("name")));
        }

        return regions;
    }
}
