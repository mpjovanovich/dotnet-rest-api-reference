using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class DeleteBird
{
    public static IResult Handle(long id, BirdStore birdStore)
    {
        var bird = birdStore.GetById(id);
        if (bird is null)
        {
            return Results.NotFound("Bird not found");
        }

        birdStore.Delete(id);

        // Whether or not to return the deleted bird is an API design decision.
        // We'll go ahead and return it to confirm that the delete was successful.
        return Results.Ok(BirdResponse.From(bird));
    }
}
