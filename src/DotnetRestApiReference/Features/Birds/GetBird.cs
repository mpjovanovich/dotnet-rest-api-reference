using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class GetBird
{
    internal record Response(long Id, string CommonName, string Species, List<Region> Regions, string ImageUrl);

    public static IResult Handle(long id)
    {
        var bird = BirdStore.GetById(id);
        if (bird is null)
        {
            return Results.NotFound("Bird not found");
        }

        var regions = RegionStore.GetAll()
            .Where(r => bird.RegionIds.Contains(r.Id))
            .ToList();

        return Results.Ok(new Response(
            bird.Id, bird.CommonName, bird.Species, regions, $"/images/{bird.ImageUrl}"));
    }
}
