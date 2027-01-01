using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

// One row from joining birds to bird_regions: a bird and one of its regions.
// A bird with no regions still gets one row, with a null RegionId.
internal record BirdRow(long Id, string CommonName, string Species, string ImageUrl, long? RegionId)
{
    // A bird with several regions spans several rows, so group them by bird.
    public static List<Bird> ToBirds(IEnumerable<BirdRow> rows) =>
        rows.GroupBy(row => row.Id)
            .Select(birdRows => ToBird(birdRows.ToList()))
            .ToList();

    private static Bird ToBird(List<BirdRow> birdRows)
    {
        var first = birdRows[0];
        var regionIds = birdRows
            .Where(row => row.RegionId is not null)
            .Select(row => row.RegionId!.Value)
            .ToList();

        return new Bird(first.Id, first.CommonName, first.Species, regionIds, first.ImageUrl);
    }
}
