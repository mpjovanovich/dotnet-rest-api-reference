using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class CreateBird
{
    internal record Request(string CommonName, string Species, List<long> RegionIds, string ImageUrl);

    public static IResult Handle(Request request)
    {
        // Check for empty required fields
        if (string.IsNullOrEmpty(request.CommonName)
            || string.IsNullOrEmpty(request.Species)
            || request.RegionIds is null
            || string.IsNullOrEmpty(request.ImageUrl))
        {
            return Results.BadRequest("Bird common name, species, region ids, and image are required");
        }

        // Check for invalid region ids
        if (request.RegionIds.Any(id => RegionStore.GetById(id) is null))
        {
            return Results.BadRequest("Invalid region ids");
        }

        // Check if bird unique constraints are met
        if (BirdStore.IsDuplicate(request.CommonName, request.Species))
        {
            return Results.Conflict("Bird common name and species must be unique");
        }

        var bird = BirdStore.Add(request.CommonName, request.Species, request.RegionIds, request.ImageUrl);

        return Results.Created($"/birds/{bird.Id}", BirdResponse.From(bird));
    }
}
