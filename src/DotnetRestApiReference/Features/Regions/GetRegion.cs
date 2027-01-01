using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class GetRegion
{
    public static IResult Handle(long id)
    {
        var region = RegionStore.GetById(id);
        if (region is null)
        {
            return Results.NotFound("Region not found");
        }

        return Results.Ok(region);
    }
}
