using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class CreateRegion
{
    internal record Request(string Name);

    public static IResult Handle(Request request)
    {
        if (string.IsNullOrEmpty(request.Name))
        {
            return Results.BadRequest("Region name cannot be empty");
        }

        if (RegionStore.IsDuplicate(request.Name))
        {
            return Results.Conflict("Region name must be unique");
        }

        var region = RegionStore.Add(request.Name);

        return Results.Created($"/regions/{region.Id}", region);
    }
}
