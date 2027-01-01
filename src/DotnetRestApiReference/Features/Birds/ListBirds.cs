using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

internal static class ListBirds
{
    // regionId comes from the query string, as in /birds?regionId=1
    public static IResult Handle(long? regionId)
    {
        var birds = BirdStore.GetAll()
            .Where(b => regionId is null || b.RegionIds.Contains(regionId.Value))
            .Select(BirdResponse.From)
            .ToList();

        return Results.Ok(birds);
    }
}
