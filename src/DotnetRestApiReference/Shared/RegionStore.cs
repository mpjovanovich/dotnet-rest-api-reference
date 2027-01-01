namespace DotnetRestApiReference.Shared;

internal class RegionStore
{
    private long _nextId = 1;
    private readonly List<Region> _regions = new();

    public List<Region> GetAll() => _regions;

    public Region? GetById(long id) => _regions.FirstOrDefault(r => r.Id == id);

    public bool IsDuplicate(string name, long? exceptId = null) =>
        _regions.Any(r => r.Id != exceptId && r.Name == name);

    public Region Add(string name)
    {
        var region = new Region(_nextId++, name);
        _regions.Add(region);
        return region;
    }

    public void Update(Region region)
    {
        var index = _regions.FindIndex(r => r.Id == region.Id);
        _regions[index] = region;
    }

    public void Delete(long id) => _regions.RemoveAll(r => r.Id == id);
}
