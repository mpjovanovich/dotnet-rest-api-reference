using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Regions;

internal static class ListRegions
{
    public static IResult Handle(RegionStore regionStore) => Results.Ok(regionStore.GetAll());
}
