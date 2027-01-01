# Learning Goals: `sqlite-ado`

Until now, the birds and regions were kept in memory, so they were lost whenever the app stopped. In this lesson they move into a **SQLite** database, which keeps its data in a file named `birds.db`.

We interface with the database using **ADO.NET**, the basic set of database classes in .NET. With ADO.NET we write the SQL ourselves, and we turn the results into objects ourselves.

The API has the same endpoints as before. The store classes are gone, and each slice now runs its own SQL.

## Learning goals

After this lesson, students should be able to:

- Find the external packages that a project depends on.
- Explain when a database connection is opened and closed, and what is responsible for doing it.
- Use SQL parameters, and explain why they matter.
- Explain what a transaction does, and when one is needed.
- Read a SQL result set, and turn its rows into objects.

## Resources

- [Microsoft.Data.Sqlite overview](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/)
- [The `using` statement](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/using)

## Where to focus

### 1. The project has an external dependency

[DotnetRestApiReference.csproj, line 11](src/DotnetRestApiReference/DotnetRestApiReference.csproj#L11)

```xml
<PackageReference Include="Microsoft.Data.Sqlite" Version="10.0.16" />
```

The classes that interface with the SQLite database are not built into .NET. They come from a **package**, which is code that someone else has published for others to use. The `.csproj` file lists each package that the project needs, and `dotnet build` downloads any that are missing.

_Related Questions_

- Why might the team that maintains the `Microsoft.Data.Sqlite` release a new version of that package? Would we want to update it in our project if they did?

### 2. The schema describes the data

[Shared/schema.sql, lines 13-18](src/DotnetRestApiReference/Shared/schema.sql#L13-L18)

```sql
-- A bird can live in many regions, and a region can have many birds.
CREATE TABLE IF NOT EXISTS bird_regions (
    bird_id INTEGER NOT NULL REFERENCES birds (id),
    region_id INTEGER NOT NULL REFERENCES regions (id),
    PRIMARY KEY (bird_id, region_id)
);
```

The app runs this file every time it starts. `IF NOT EXISTS` means that the tables are only created the first time.

In C#, a bird holds a list of region ids. A database column holds a single value, so the list becomes a table of its own, with one row for each bird and region pair.

_Related Questions_

- If a client creates a bird that lives in three regions, how many rows are added to each table - birds, regions, and bird_regions?
- `CreateRegion.cs` checks for a duplicate name in the code, and the `regions` table also places a `UNIQUE` constraint on `name`. Why is it a good idea to have both checks in place?
- As a developer how can you run your own ad-hoc SQL queries against the database? Make sure that you're able to do so using VS Code extensions or other database software. Run the app once first, which creates the database at `src/DotnetRestApiReference/birds.db`.

### 3. Each request gets its own connection

[Program.cs, lines 17-22](src/DotnetRestApiReference/Program.cs#L17-L22)

```csharp
builder.Services.AddScoped(_ =>
{
    var connection = new SqliteConnection(connectionString);
    connection.Open();
    return connection;
});
```

A database connection must be **opened** before it is used, and should always be **closed** when the work is done. An app that leaves connections open can eventually run out of them.

Here the DI container does both jobs. The connection is **scoped**, so the container supplies one for each request that needs it, and closes it when that request ends. This is why no slice opens or closes a connection.

In this call to `AddScoped` we provide a lambda function with instructions on how to create and return the connection whenever a `SqliteConnection` is requested.

_Related Questions_

- Remove `connection.Open();` on line 20 of `Program.cs`, run the app, and send `GET /regions`. What does the error say? Put the line back afterward.
- The stores in `di-container` were singletons. What could go wrong if we used the `AddSingleton` lifetime, and every user's request shared one connection?

### 4. `using` closes a connection when the containing scope ends

[Program.cs, lines 32-40](src/DotnetRestApiReference/Program.cs#L32-L40)

```csharp
using (var connection = new SqliteConnection(connectionString))
{
    connection.Open();

    var schemaPath = Path.Combine(app.Environment.ContentRootPath, "Shared", "schema.sql");
    using var command = connection.CreateCommand();
    command.CommandText = File.ReadAllText(schemaPath);
    command.ExecuteNonQuery();
}
```

An object created with `using` is **disposed** (cleaned up) as soon as the program leaves the curly braces that contain it, even if there was an error. Disposing a connection closes it. There are two ways to write it:

- `using (...) { }` has its own curly braces, and the object is disposed at the end of them.
- `using var` has no braces of its own, so the object is disposed at the end of the closest braces around it.

This is different from the `using` lines at the top of a file, which let us use classes from other namespaces. Those operate more like `import` statements that you may have seen in other languages.

_Related Questions_

- Look at line 47 of `Program.cs`, which creates the connection for the startup data with `using var`. On which line is that connection closed?

### 5. Values are passed to SQL as parameters

[Features/Regions/CreateRegion.cs, lines 38-41](src/DotnetRestApiReference/Features/Regions/CreateRegion.cs#L38-L41)

```csharp
using var command = connection.CreateCommand();
command.CommandText = "INSERT INTO regions (name) VALUES (@name) RETURNING id";
command.Parameters.AddWithValue("@name", name);
var id = Convert.ToInt64(command.ExecuteScalar());
```

`@name` is a **parameter**. It marks where a value belongs, and the value is sent separately from the SQL. The database treats it only as data, and never runs it as SQL.

The name comes from the client, so it could contain anything. If we built the SQL by joining strings together, a client could add SQL of their own. This attack is called **SQL injection**.

_Related Questions_

- Send `POST /regions` with the body below, and then `GET /regions`. What was saved? What was the client trying to do?

  ```json
  { "name": "Hawaii'); DROP TABLE regions; --" }
  ```

### 6. A transaction saves everything or nothing

[Features/Birds/CreateBird.cs, lines 52-53](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L52-L53)

```csharp
// The transaction saves the bird and its regions together, or not at all.
using var transaction = connection.BeginTransaction();
```

[Features/Birds/CreateBird.cs, lines 64-68](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L64-L68)

```csharp
var id = Convert.ToInt64(command.ExecuteScalar());

BirdQueries.AddRegions(id, regionIds, connection);

transaction.Commit();
```

A **transaction** groups a set of changes together. They only become permanent at `Commit`. If the code never gets that far, the database undoes all of them.

Creating a bird adds a row to `birds`, and then adds its rows to `bird_regions`. If something failed in between, we would be left with a bird that is missing its regions.

_Related Questions_

- Add `throw new Exception("Something went wrong");` just above `transaction.Commit();`. Run the app, create a bird, and then list the birds. Was it saved? What would have happened without the transaction? Remove the line afterward.
- `CreateRegion` does not use a transaction. Why doesn't it need one?

### 7. A query returns a result set

[Features/Regions/ListRegions.cs, lines 13-23](src/DotnetRestApiReference/Features/Regions/ListRegions.cs#L13-L23)

```csharp
using var command = connection.CreateCommand();
command.CommandText = "SELECT id, name FROM regions ORDER BY id";

var regions = new List<Region>();
using var reader = command.ExecuteReader();
while (reader.Read())
{
    regions.Add(new Region(reader.GetInt64("id"), reader.GetString("name")));
}

return regions;
```

A `SELECT` returns a **result set**: rows and columns, like a small table.

| id  | name                  |
| --- | --------------------- |
| 1   | Eastern United States |
| 2   | Central United States |
| 3   | Western United States |

The **reader** goes through the result set one row at a time. Each call to `Read()` moves to the next row, and returns `false` when there are no more. For each row, we read the columns by name and use them to create a `Region`.

_Related Questions_

- Run the query in `GetById` in `BirdQueries.cs` for the Mourning Dove, in your database tool or on paper. Use `2` in place of `@id`. How many rows does it return? How does the code turn them into one bird?

### What to skim (optional)

The other slices follow the same pattern: `Handle` lists the steps, and the private methods below it run the SQL. Queries that more than one slice needs are in `BirdQueries.cs` and `RegionQueries.cs`.

Each test in the test project now creates its own database file, and deletes it at the end.

To start over with the original data, stop the app, delete `birds.db` from the `src/DotnetRestApiReference` folder, and run the app again.

## Understanding the branch

[Features/Birds/ListBirds.cs, lines 10-17](src/DotnetRestApiReference/Features/Birds/ListBirds.cs#L10-L17)

```csharp
public static IResult Handle(long? regionId, SqliteConnection connection)
{
    var birds = GetAll(regionId, connection)
        .Select(BirdResponse.From)
        .ToList();

    return Results.Ok(birds);
}
```

- Compare `Bird.cs` with `BirdResponse.cs`. Which value does `.Select(BirdResponse.From)` change, and why does the client need the changed version?
