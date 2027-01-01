namespace DotnetRestApiReference.Shared;

// Fake data, so that there is something to look at while developing.
internal static class DevelopmentData
{
    public static void Add(RegionStore regionStore, BirdStore birdStore)
    {
        var east = regionStore.Add("Eastern United States");
        var central = regionStore.Add("Central United States");
        var west = regionStore.Add("Western United States");

        birdStore.Add("Northern Cardinal", "Cardinalis cardinalis", [east.Id, central.Id], "northern-cardinal.jpg");
        birdStore.Add("Mourning Dove", "Zenaida macroura", [east.Id, central.Id, west.Id], "mourning-dove.jpg");
    }
}
