using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class CreateBird
{
    internal record Request(string CommonName, string Species);

    public static IResult Handle(Request request)
    {
        // Check for empty required fields
        if (string.IsNullOrEmpty(request.CommonName) || string.IsNullOrEmpty(request.Species))
        {
            return Results.BadRequest("Bird common name and species cannot be empty");
        }

        // Check if bird unique constraints are met
        if (BirdStore.IsDuplicate(request.CommonName, request.Species))
        {
            return Results.Conflict("Bird common name and species must be unique");
        }

        var bird = BirdStore.Add(request.CommonName, request.Species);

        return Results.Created($"/birds/{bird.Id}", bird);
    }
}
