using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class CreateRegion
{
    internal record Request(string Name);

    public static IResult Handle(Request request, RegionStore regionStore)
    {
        if (string.IsNullOrEmpty(request.Name))
        {
            return Results.BadRequest("Region name cannot be empty");
        }

        if (regionStore.IsDuplicate(request.Name))
        {
            return Results.Conflict("Region name must be unique");
        }

        var region = regionStore.Add(request.Name);

        return Results.Created($"/regions/{region.Id}", region);
    }
}
