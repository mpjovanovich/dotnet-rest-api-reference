# Learning Goals: `no-di`

The API from `single-file` grows here to its full set of endpoints for birds and regions. One file is no longer enough, so the code is reorganized into **vertical slices**. A vertical slice is all the code for one operation, such as creating a bird, from the incoming request down to the data.

This branch has many more files than the last one, but most of them repeat the same pattern. Follow the guide below instead of reading every file.

## Learning goals

After this lesson, students should be able to:

- Find the code behind any endpoint.
- Explain what belongs in a slice, and what belongs in `Shared`.
- Add a new slice and give it a route.
- Explain how the slices share data, and one drawback of doing it this way.

## Where to focus

### 1. A route points to a slice

[Program.cs, lines 20-24](src/DotnetRestApiReference/Program.cs#L20-L24)

```csharp
app.MapGet("/birds", ListBirds.Handle);
app.MapGet("/birds/{id}", GetBird.Handle);
app.MapPost("/birds", CreateBird.Handle);
app.MapPut("/birds/{id}", UpdateBird.Handle);
app.MapDelete("/birds/{id}", DeleteBird.Handle);
```

Each route is the starting point of one slice: it connects a request to the method that handles it. In `single-file`, that handler was written here as a lambda. Now it is a named method in its own file, so this list works as a map of the whole API. Two request methods are new: PUT updates an existing bird, and DELETE removes one.

_Related Questions_

- A client sends `PUT /birds/2`. Which file handles it?

### 2. A slice covers one operation from request to data

[Features/Birds/CreateBird.cs, lines 7-9](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L7-L9)

```csharp
internal record Request(string CommonName, string Species, List<int> RegionIds, string ImageUrl);

public static IResult Handle(Request request)
```

[Features/Birds/CreateBird.cs, lines 26-34](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L26-L34)

```csharp
// Check if bird unique constraints are met
if (BirdStore.IsDuplicate(request.CommonName, request.Species))
{
    return Results.Conflict("Bird common name and species must be unique");
}

var bird = BirdStore.Add(request.CommonName, request.Species, request.RegionIds, request.ImageUrl);

return Results.Created($"/birds/{bird.Id}", BirdResponse.From(bird));
```

Follow the operation from top to bottom: the request comes in, the data is checked, the bird is saved, and a response goes back. The slice is called "vertical" because it cuts through all of those steps for a single operation. The alternative is to group code by its job, with all of the request handling in one place and all of the data access in another. The last lesson, `layered`, does that.

Code that changes together stays together, so a change to how birds are created should mostly affect this file. Slices also avoid calling each other, so that changing one is less likely to break another.

Not every part of this slice is in this file. Its route is in `Program.cs`, and the code that stores the data is in `Shared`, because other slices use it too.

_Related Questions_

- Find each `return` in this file. What would a client have to send to reach each one?

### 3. The slices share one static store

A _data store_ is a general term for the type of data storage in an application. This is usually a database, but can also be a regular file, or an in-memory collection.

Our data store is just that: an in-memory List holding the birds and regions. The `BirdStore` and `RegionStore` classes simply wrap that list and add some functionality to increment the ID field when new objects are added.

[Shared/BirdStore.cs, lines 5-8](src/DotnetRestApiReference/Shared/BirdStore.cs#L5-L8)

```csharp
internal static class BirdStore
{
    private static int _nextId = 1;
    private static readonly List<Bird> _birds = new()
```

[Features/Birds/CreateBird.cs, line 32](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L32)

```csharp
var bird = BirdStore.Add(request.CommonName, request.Species, request.RegionIds, request.ImageUrl);
```

Several slices need the list of birds, so it is in `Shared` instead of in any one slice. The class is static, which means there is only one list for the whole app, and any slice can use it by name.

This is simple, but it has a drawback. The first line of `Handle` mentions only `request`, so you cannot tell that the method also depends on `BirdStore` without reading further. The next lesson fixes this.

_Related Questions_

- After `CreateBird` adds a bird, why does `ListBirds` then see it when called?

### 4. A response can differ from what is stored

[Shared/Bird.cs, line 3](src/DotnetRestApiReference/Shared/Bird.cs#L3)

```csharp
internal record Bird(int Id, string CommonName, string Species, List<int> RegionIds, string ImageUrl);
```

[Features/Birds/GetBird.cs, lines 17-19](src/DotnetRestApiReference/Features/Birds/GetBird.cs#L17-L19)

```csharp
var regions = RegionStore.GetAll()
    .Where(r => bird.RegionIds.Contains(r.Id))
    .ToList();
```

A bird can live in several regions, and a region can have many birds. Each stored bird keeps only the ids of its regions. Ids alone are not useful to someone reading about a bird, so this slice looks up the matching regions and returns their names too.

_Related Questions_

- What would go wrong if each bird contained a list of its associated region names (rather than one shared list), and a region was then renamed?

### 5. A rule can involve more than one kind of data

[Features/Regions/DeleteRegion.cs, lines 15-19](src/DotnetRestApiReference/Features/Regions/DeleteRegion.cs#L15-L19)

```csharp
// Check if region has birds
if (BirdStore.GetAll().Any(b => b.RegionIds.Contains(id)))
{
    return Results.Conflict("Region has birds");
}
```

A region cannot be deleted while it still has birds. The slice is about regions, but it has to look at the birds to enforce the rule.

_Related Questions_

- What would `GET /birds/1` return if this check were missing and one of that bird's regions was deleted?

### What to skim (optional)

The remaining slices repeat these patterns, and `RegionStore` works like `BirdStore`.

`ListBirds` shows how to use an optional filter from the URL, as in `/birds?regionId=1`.

## Understanding the branch

- Suppose the API needs an endpoint that counts the birds in a region. Which files would you add, and which would need changes?
- Why does all of the data disappear when the app stops? What technique could be used to keep it?
- Look at line 22 of `GetBird.cs`. What URL path does the API return for the "Northern Cardinal" image, and where is that file in the project? Hint: check `BirdStore.cs` and the `wwwroot` folder.
