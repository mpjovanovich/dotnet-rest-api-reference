using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class UpdateRegion
{
    internal record Request(string Name);

    public static IResult Handle(long id, Request request, RegionStore regionStore)
    {
        if (string.IsNullOrEmpty(request.Name))
        {
            return Results.BadRequest("Region name cannot be empty");
        }

        if (regionStore.GetById(id) is null)
        {
            return Results.NotFound("Region not found");
        }

        if (regionStore.IsDuplicate(request.Name, exceptId: id))
        {
            return Results.Conflict("Region name must be unique");
        }

        var region = new Region(id, request.Name);
        regionStore.Update(region);

        return Results.Ok(region);
    }
}
