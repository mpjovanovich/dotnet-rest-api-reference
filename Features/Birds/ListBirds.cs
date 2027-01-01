using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class ListBirds
{
    public static IResult Handle() => Results.Ok(BirdStore.GetAll());
}
