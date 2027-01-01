using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class DeleteRegion
{
    public static IResult Handle(long id, RegionStore regionStore, BirdStore birdStore)
    {
        var region = regionStore.GetById(id);
        if (region is null)
        {
            return Results.NotFound("Region not found");
        }

        // Check if region has birds
        if (birdStore.GetAll().Any(b => b.RegionIds.Contains(id)))
        {
            return Results.Conflict("Region has birds");
        }

        regionStore.Delete(id);

        return Results.Ok(region);
    }
}
