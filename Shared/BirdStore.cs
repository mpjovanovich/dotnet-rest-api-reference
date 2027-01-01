namespace DotnetRestApiReference.Shared;

// This is just a simple in-memory store; we will later use a real database.
// It is static, so the whole application shares one list of birds.
internal static class BirdStore
{
    private static int _nextId = 1;
    private static readonly List<Bird> _birds = new()
    {
        // Fake some startup data
        new Bird(_nextId++, "Eastern Bluebird", "Sialia sialis")
    };

    public static List<Bird> GetAll() => _birds;

    public static Bird? GetById(int id) => _birds.FirstOrDefault(b => b.Id == id);

    public static bool IsDuplicate(string commonName, string species) =>
        _birds.Any(b => b.CommonName == commonName || b.Species == species);

    public static Bird Add(string commonName, string species)
    {
        var bird = new Bird(_nextId++, commonName, species);
        _birds.Add(bird);
        return bird;
    }
}
