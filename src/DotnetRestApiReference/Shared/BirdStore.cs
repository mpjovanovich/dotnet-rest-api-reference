namespace DotnetRestApiReference.Shared;

// This is just a simple in-memory store; we will later use a real database.
// It is static, so the whole application shares one list of birds.
internal static class BirdStore
{
    private static long _nextId = 1;
    private static readonly List<Bird> _birds = new()
    {
        // Fake some startup data
        new Bird(_nextId++, "Northern Cardinal", "Cardinalis cardinalis", [1, 2], "northern-cardinal.jpg"),
        new Bird(_nextId++, "Mourning Dove", "Zenaida macroura", [1, 2, 3], "mourning-dove.jpg")
    };

    public static List<Bird> GetAll() => _birds;

    public static Bird? GetById(long id) => _birds.FirstOrDefault(b => b.Id == id);

    // When updating, exceptId keeps a bird from counting as a duplicate of itself.
    public static bool IsDuplicate(string commonName, string species, long? exceptId = null) =>
        _birds.Any(b => b.Id != exceptId && (b.CommonName == commonName || b.Species == species));

    public static Bird Add(string commonName, string species, List<long> regionIds, string imageUrl)
    {
        var bird = new Bird(_nextId++, commonName, species, regionIds, imageUrl);
        _birds.Add(bird);
        return bird;
    }

    public static void Update(Bird bird)
    {
        var index = _birds.FindIndex(b => b.Id == bird.Id);
        _birds[index] = bird;
    }

    public static void Delete(long id) => _birds.RemoveAll(b => b.Id == id);
}
