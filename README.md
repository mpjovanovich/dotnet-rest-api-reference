# Learning Goals: `sqlite-dapper`

In `sqlite-ado`, every query needed several lines of code to create a command, add its parameters, and turn the results into objects. In this lesson, a package named **Dapper** does that work.

Dapper is a small **object-relational mapper (ORM)**: a tool that turns database rows into objects. Some ORMs also write the SQL, but Dapper does not. We still write it ourselves, so Dapper is a middle ground between ADO.NET and a full ORM, which a later lesson covers.

The API, the database, and the `Handle` methods are the same as before. Only the code that runs the SQL changes.

## Learning goals

After this lesson, students should be able to:

- Explain which parts of the work Dapper does, and which parts are still ours.
- Run a query with Dapper, and choose the type of object that it returns.
- Explain which mistakes the compiler can catch in a query, and which it cannot.

## Resources

- [Dapper on GitHub](https://github.com/DapperLib/Dapper)
- [Learn Dapper](https://www.learndapper.com/)

## Where to focus

### 1. Dapper turns rows into objects

[Features/Regions/ListRegions.cs, line 13](src/DotnetRestApiReference/Features/Regions/ListRegions.cs#L13)

```csharp
return connection.Query<Region>("SELECT id, name FROM regions ORDER BY id").ToList();
```

In `sqlite-ado`, the same query looked like this:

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

`Query` runs the SQL, reads each row, and creates an object from it. It is a **generic method**: the type in the angle brackets, `<Region>`, says what kind of object to create. Dapper matches the columns `id` and `name` to the values that a `Region` needs.

The compiler knows that `Query<Region>` returns `Region` objects, so it can catch mistakes in how we use them. It cannot check the SQL, which is only text until the app runs.

_Related Questions_

```
//internal record Region(long Id, string Name);
internal record Region(long Id, string Location);
```

- What would happen if we changed the property "Name" in Region to something else, like "Location", as shown above? Explore how Dapper is mapping results to the objects being populated.

### 2. We still write SQL and manage transactions

[Features/Birds/CreateBird.cs, lines 51-62](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L51-L62)

```csharp
using var transaction = connection.BeginTransaction();

var sql = """
    INSERT INTO birds (common_name, species, image_url)
    VALUES (@commonName, @species, @imageUrl)
    RETURNING id
    """;
var id = connection.ExecuteScalar<long>(sql, new { commonName, species, imageUrl });

BirdQueries.AddRegions(id, regionIds, connection);

transaction.Commit();
```

Dapper replaces the command, but not the decisions. We still write the SQL, and we still decide which changes belong in one transaction.

`new { commonName, species, imageUrl }` creates a small anonymous object without naming a class for it. Dapper uses each of its properties to fill in the SQL parameter with the same name.

_Related Questions_

- Is this code still safe from SQL injection? How can you tell?

### What to skim (optional)

The other slices changed in the same way. These are the Dapper methods that they use:

| Method                    | What it returns                             |
| ------------------------- | ------------------------------------------- |
| `Query<T>`                | An object for each row                      |
| `QuerySingleOrDefault<T>` | One object, or `null` if there are no rows  |
| `ExecuteScalar<T>`        | A single value, such as a count or a new id |
| `Execute`                 | The number of rows that changed             |

## Understanding the branch

- You are starting a new project with a database. What would you gain by using Dapper instead of ADO.NET? In what ways can it make the code less error-prone?
