namespace DotnetRestApiReference.Shared;

internal static class RegionStore
{
    private static int _nextId = 1;
    private static readonly List<Region> _regions = new()
    {
        // Fake some startup data
        new Region(_nextId++, "Eastern United States"),
        new Region(_nextId++, "Central United States"),
        new Region(_nextId++, "Western United States")
    };

    public static List<Region> GetAll() => _regions;

    public static Region? GetById(int id) => _regions.FirstOrDefault(r => r.Id == id);

    public static bool IsDuplicate(string name, int? exceptId = null) =>
        _regions.Any(r => r.Id != exceptId && r.Name == name);

    public static Region Add(string name)
    {
        var region = new Region(_nextId++, name);
        _regions.Add(region);
        return region;
    }

    public static void Update(Region region)
    {
        var index = _regions.FindIndex(r => r.Id == region.Id);
        _regions[index] = region;
    }

    public static void Delete(int id) => _regions.RemoveAll(r => r.Id == id);
}
