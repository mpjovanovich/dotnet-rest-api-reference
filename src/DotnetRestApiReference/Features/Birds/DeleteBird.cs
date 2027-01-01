using Microsoft.Data.Sqlite;

namespace DotnetRestApiReference.Features.Birds;

internal static class DeleteBird
{
    public static IResult Handle(long id, SqliteConnection connection)
    {
        var bird = BirdQueries.GetById(id, connection);
        if (bird is null)
        {
            return Results.NotFound("Bird not found");
        }

        Delete(id, connection);

        // Whether or not to return the deleted bird is an API design decision.
        // We'll go ahead and return it to confirm that the delete was successful.
        return Results.Ok(BirdResponse.From(bird));
    }

    private static void Delete(long id, SqliteConnection connection)
    {
        using var transaction = connection.BeginTransaction();

        // The region links must go first, because they refer to the bird.
        using var command = connection.CreateCommand();
        command.CommandText = """
            DELETE FROM bird_regions WHERE bird_id = @id;
            DELETE FROM birds WHERE id = @id;
            """;
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();

        transaction.Commit();
    }
}
