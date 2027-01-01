using DotnetRestApiReference.Shared;

namespace DotnetRestApiReference.Features.Birds;

// What the client gets back from every bird slice except GetBird, which adds region names
internal record BirdResponse(long Id, string CommonName, string Species, List<long> RegionIds, string ImageUrl)
{
    public static BirdResponse From(Bird bird) =>
        new(bird.Id, bird.CommonName, bird.Species, bird.RegionIds, $"/images/{bird.ImageUrl}");
}
