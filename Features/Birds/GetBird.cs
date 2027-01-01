using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class GetBird
{
    public static IResult Handle(int id)
    {
        var bird = BirdStore.GetById(id);
        if (bird is null)
        {
            return Results.NotFound("Bird not found");
        }

        return Results.Ok(bird);
    }
}
