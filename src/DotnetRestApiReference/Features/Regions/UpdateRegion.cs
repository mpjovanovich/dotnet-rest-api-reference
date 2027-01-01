using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class UpdateRegion
{
    internal record Request(string Name);

    public static IResult Handle(long id, Request request)
    {
        if (string.IsNullOrEmpty(request.Name))
        {
            return Results.BadRequest("Region name cannot be empty");
        }

        if (RegionStore.GetById(id) is null)
        {
            return Results.NotFound("Region not found");
        }

        if (RegionStore.IsDuplicate(request.Name, exceptId: id))
        {
            return Results.Conflict("Region name must be unique");
        }

        var region = new Region(id, request.Name);
        RegionStore.Update(region);

        return Results.Ok(region);
    }
}
