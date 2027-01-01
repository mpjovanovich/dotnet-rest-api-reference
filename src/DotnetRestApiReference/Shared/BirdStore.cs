namespace DotnetRestApiReference.Shared;

// This is just a simple in-memory store; we will later use a real database.
internal class BirdStore
{
    private long _nextId = 1;
    private readonly List<Bird> _birds = new();

    public List<Bird> GetAll() => _birds;

    public Bird? GetById(long id) => _birds.FirstOrDefault(b => b.Id == id);

    // When updating, exceptId keeps a bird from counting as a duplicate of itself.
    public bool IsDuplicate(string commonName, string species, long? exceptId = null) =>
        _birds.Any(b => b.Id != exceptId && (b.CommonName == commonName || b.Species == species));

    public Bird Add(string commonName, string species, List<long> regionIds, string imageUrl)
    {
        var bird = new Bird(_nextId++, commonName, species, regionIds, imageUrl);
        _birds.Add(bird);
        return bird;
    }

    public void Update(Bird bird)
    {
        var index = _birds.FindIndex(b => b.Id == bird.Id);
        _birds[index] = bird;
    }

    public void Delete(long id) => _birds.RemoveAll(b => b.Id == id);
}
