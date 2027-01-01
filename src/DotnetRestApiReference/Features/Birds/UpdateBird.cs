using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class UpdateBird
{
    internal record Request(string CommonName, string Species, List<long> RegionIds, string ImageUrl);

    public static IResult Handle(long id, Request request, BirdStore birdStore, RegionStore regionStore)
    {
        // Check for empty required fields
        if (string.IsNullOrEmpty(request.CommonName)
            || string.IsNullOrEmpty(request.Species)
            || request.RegionIds is null
            || string.IsNullOrEmpty(request.ImageUrl))
        {
            return Results.BadRequest("Bird common name, species, region ids, and image are required");
        }

        if (birdStore.GetById(id) is null)
        {
            return Results.NotFound("Bird not found");
        }

        // Check for invalid region ids
        if (request.RegionIds.Any(regionId => regionStore.GetById(regionId) is null))
        {
            return Results.BadRequest("Invalid region ids");
        }

        // Check if bird unique constraints are met
        if (birdStore.IsDuplicate(request.CommonName, request.Species, exceptId: id))
        {
            return Results.Conflict("Bird common name and species must be unique");
        }

        var bird = new Bird(id, request.CommonName, request.Species, request.RegionIds, request.ImageUrl);
        birdStore.Update(bird);

        return Results.Ok(BirdResponse.From(bird));
    }
}
