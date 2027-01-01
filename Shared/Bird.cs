namespace DotnetRestApiReference.Shared;

internal record Bird(int Id, string CommonName, string Species, List<int> RegionIds, string ImageUrl);
