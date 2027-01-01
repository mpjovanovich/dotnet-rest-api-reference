# Learning Goals: `pure-di`

In `no-di`, every slice used the same static stores by name. In this lesson the stores become ordinary objects, which are created in one place and passed to the slices that need them. This is called **dependency injection (DI)**. It is called "pure" here because it is done by hand, without a tool to help (which we will use in the next branch).

The API itself does not change: the same requests get the same responses. What changes is how the parts of the code are connected, and that makes it possible to add the first automated tests.

## Learning goals

After this lesson, students should be able to:

- Explain what a dependency is, and what it means to inject one.
- Explain what the _composition root_ of an application is.
- Find where the app creates its stores, and follow one from there into a slice.
- Explain why injected stores are easier to test than static ones.
- Run the tests, and write a similar one.

## Where to focus

### 1. A store is now an ordinary object

[Shared/BirdStore.cs, lines 4-7](src/DotnetRestApiReference/Shared/BirdStore.cs#L4-L7)

```csharp
internal class BirdStore
{
    private int _nextId = 1;
    private readonly List<Bird> _birds = new();
```

[Program.cs, lines 22-23](src/DotnetRestApiReference/Program.cs#L22-L23)

```csharp
var regionStore = new RegionStore();
var birdStore = new BirdStore();
```

`BirdStore` is no longer static. Each `BirdStore` object has its own list of birds, and nothing exists until `new` creates one. `Program.cs` creates one store of each kind when the app starts.

_Related Questions_

- Why do we keep the data store objects, BirdStore and RegionStore, in Program.cs? What would happen if each handler kept its own instance of a data store?

### 2. A slice asks for what it needs

[Features/Birds/CreateBird.cs, line 9](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L9)

```csharp
public static IResult Handle(Request request, BirdStore birdStore, RegionStore regionStore)
```

A **dependency** is something that a piece of code needs in order to do its work. This slice needs both stores, so both are parameters. In `no-di`, this line mentioned only `request`, and the stores were hidden in the body of the method.

The slice does not create the stores or know where they come from. It only uses what it is given.

_Related Questions_

- Compare the first line of `Handle` in some of the endpoint handlers such as `ListBirds.cs` and `DeleteRegion.cs`. Identify the dependencies in each.

### 3. `Program.cs` passes the stores into the handlers

[Program.cs, line 36](src/DotnetRestApiReference/Program.cs#L36)

```csharp
app.MapPost("/birds", (CreateBird.Request request) => CreateBird.Handle(request, birdStore, regionStore));
```

Here the dependencies are passed to the method that uses them. `Program.cs` is the _composition root_ - the piece that gathers all of the dependencies for the whole application and injects them into the components that need them.

_Related Questions_

- Put a breakpoint in `CreateBird.Handle` and send a `POST /birds` request. Which of the three arguments came from the client, and which came from `Program.cs`?
- What would go wrong if this lambda passed `new BirdStore()` instead of `birdStore`?

### 4. Each test gets its own stores

[tests/DotnetRestApiReference.Tests/BirdTests.cs, lines 13-21](tests/DotnetRestApiReference.Tests/BirdTests.cs#L13-L21)

```csharp
// xUnit runs this constructor before each test, so every test gets its own
// copy of the app with new, empty data stores.
public BirdTests()
{
    // Any environment other than Development leaves out the startup data.
    _app = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(builder => builder.UseEnvironment("Testing"));
    _client = _app.CreateClient();
}
```

This branch contains a test project, which is used to verify that the application is working as expected. These tests are run using the `dotnet test` command on the CLI.

This command executes any function with a `[Fact]` attribute above it:

[tests/DotnetRestApiReference.Tests/BirdTests.cs, lines 67-68](tests/DotnetRestApiReference.Tests/BirdTests.cs#L67-L68)

```csharp
[Fact]
public async Task creating_a_duplicate_bird_is_rejected()
```

Each test in the test project launches its own independent instance of the web application, which creates new, empty stores. This way each test acts like using the `dotnet run` command, starting the application from scratch.

_Related Questions_

- What is the advantage of having automated tests in place rather than having developers manually test changes as they are added?

### 5. A test sends requests, as a client would

[tests/DotnetRestApiReference.Tests/BirdTests.cs, lines 67-80](tests/DotnetRestApiReference.Tests/BirdTests.cs#L67-L80)

```csharp
[Fact]
public async Task creating_a_duplicate_bird_is_rejected()
{
    // Arrange
    var regionId = await CreateRegion();
    var first = await PostCardinal(regionId);

    // Act
    var second = await PostCardinal(regionId);

    // Assert
    Assert.Equal(HttpStatusCode.Created, first.StatusCode);
    Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
}
```

A test has three parts. **Arrange** sets up the situation, **act** does the thing being tested, and **assert** checks the result. This one does in code what you could do by hand in Postman.

Sending a request takes time, and `await` waits for the response. A later lesson explains `async` and `await`, so for now it is enough to follow the pattern.

_Related Questions_

```csharp
// Check if bird unique constraints are met
if (birdStore.IsDuplicate(request.CommonName, request.Species))
{
    return Results.Conflict("Bird common name and species must be unique");
}
```

- Run the tests with `dotnet test`. Then remove the duplicate check from `CreateBird.cs` and run them again. What does the output tell you? Make sure to put the check back afterward.

### What to skim (optional)

The other slices changed in the same way as `CreateBird`: the stores are now parameters, and the rest of the code is the same.

`Program.cs` also adds the startup data now, and only when the app runs in the `Development` environment.

## Understanding the branch

- Write a test that checks that a region with birds cannot be deleted.
