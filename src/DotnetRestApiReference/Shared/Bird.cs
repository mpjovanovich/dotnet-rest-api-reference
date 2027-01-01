namespace DotnetRestApiReference.Shared;

internal record Bird(long Id, string CommonName, string Species, List<long> RegionIds, string ImageUrl);
