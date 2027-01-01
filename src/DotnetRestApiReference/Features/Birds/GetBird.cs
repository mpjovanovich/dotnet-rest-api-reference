using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class GetBird
{
    internal record Response(int Id, string CommonName, string Species, List<Region> Regions, string ImageUrl);

    public static IResult Handle(int id, BirdStore birdStore, RegionStore regionStore)
    {
        var bird = birdStore.GetById(id);
        if (bird is null)
        {
            return Results.NotFound("Bird not found");
        }

        var regions = regionStore.GetAll()
            .Where(r => bird.RegionIds.Contains(r.Id))
            .ToList();

        return Results.Ok(new Response(
            bird.Id, bird.CommonName, bird.Species, regions, $"/images/{bird.ImageUrl}"));
    }
}
