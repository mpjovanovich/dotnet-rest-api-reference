using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class DeleteRegion
{
    public static IResult Handle(long id)
    {
        var region = RegionStore.GetById(id);
        if (region is null)
        {
            return Results.NotFound("Region not found");
        }

        // Check if region has birds
        if (BirdStore.GetAll().Any(b => b.RegionIds.Contains(id)))
        {
            return Results.Conflict("Region has birds");
        }

        RegionStore.Delete(id);

        return Results.Ok(region);
    }
}
