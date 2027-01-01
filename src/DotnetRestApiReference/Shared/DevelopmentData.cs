using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Shared;

// Fake data, so that there is something to look at while developing.
internal static class DevelopmentData
{
    public static void Add(SqliteConnection connection)
    {
        // The database keeps its data between runs, so only fill it when it is empty.
        if (HasRegions(connection))
        {
            return;
        }

        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO regions (id, name) VALUES
                (1, 'Eastern United States'),
                (2, 'Central United States'),
                (3, 'Western United States');

            INSERT INTO birds (id, common_name, species, image_url) VALUES
                (1, 'Northern Cardinal', 'Cardinalis cardinalis', 'northern-cardinal.jpg'),
                (2, 'Mourning Dove', 'Zenaida macroura', 'mourning-dove.jpg');

            INSERT INTO bird_regions (bird_id, region_id) VALUES
                (1, 1), (1, 2),
                (2, 1), (2, 2), (2, 3);
            """;
        command.ExecuteNonQuery();
    }

    private static bool HasRegions(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM regions";

        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
}
