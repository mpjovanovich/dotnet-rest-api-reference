# Learning Goals: `di-container`

In `pure-di`, `Program.cs` created the stores and passed them to every slice by hand. In this lesson, a container does that work instead.

The **dependency injection container** is an object that .NET provides. We tell it which classes our app uses. When some code needs one of them, the container supplies an object of that class.

The idea of dependency injection is the same as before, and so is the API. Only `Program.cs` has changed in this branch.

## Learning goals

After this lesson, students should be able to:

- Explain what a DI container does, and what it replaces from `pure-di`.
- Register a class with the container, and use it in a slice.
- Explain what the singleton lifetime means, and why the stores need it.
- Understand when to use alternative lifetimes such as Scoped and Transient.

## Resources

- [Service lifetimes](https://learn.microsoft.com/en-us/dotnet/core/extensions/dependency-injection/service-lifetimes)

## Where to focus

### 1. The stores are registered with the container

[Program.cs, lines 15-16](src/DotnetRestApiReference/Program.cs#L15-L16)

```csharp
builder.Services.AddSingleton<RegionStore>();
builder.Services.AddSingleton<BirdStore>();
```

These lines **register** the stores with the container. Registering doesn't create a store. It tells the container, "when some code asks for a `BirdStore`, supply one."

The container creates the store the first time it is needed, so we no longer write `new BirdStore()` ourselves. Unlike the static stores in `no-di`, it is still an ordinary object that gets passed to the code that uses it.

`Program.cs` is still the _composition root_. It now describes the dependencies that should be supplied when asked for later in the program instead of creating them directly.

_Related Questions_

- After these two lines run, does a `BirdStore` object exist yet? Find the line in `Program.cs` that first causes one to be created.

### 2. The container supplies the dependencies

[Program.cs, line 40](src/DotnetRestApiReference/Program.cs#L40)

```csharp
app.MapPost("/birds", CreateBird.Handle);
```

[CreateBird.cs, line 9](src/DotnetRestApiReference/Features/Birds/CreateBird.cs#L9)

```csharp
public static IResult Handle(Request request, BirdStore birdStore, RegionStore regionStore)
```

We no longer need to manually create the data store objects in advance, as with `new BirdStore()`, and pass them into the endpoint handlers.

When a request arrives, .NET finds a value for each parameter of `CreateBird.Handle`. `BirdStore` and `RegionStore` are registered, so it asks the container for them. `Request` is not registered, so it is read from the body of the HTTP request.

_Related Questions_

- Find this same `POST /birds` route in the `pure-di` version of `Program.cs`. It used a lambda. What was the lambda doing, and why don't we need it anymore?

### 3. A lifetime says how long an object is kept

[Program.cs, lines 13-16](src/DotnetRestApiReference/Program.cs#L13-L16)

```csharp
// Registers the stores with the container. Singleton means that it creates one
// of each and shares it, which our in-memory stores need to keep their data.
builder.Services.AddSingleton<RegionStore>();
builder.Services.AddSingleton<BirdStore>();
```

When code asks for an object, should the container supply a new one or reuse one? The **lifetime** decides. .NET has three:

- **Singleton:** One instance for as long as the app (web server) runs.
- **Scoped:** One instance per HTTP request.
- **Transient:** A new instance every time the container resolves the type.

The birds are kept inside an instance of the data store class that is shared across the whole application (for many web requests). This is why we use the Singleton scope.

_Related Questions_

- Change `AddSingleton` to `AddTransient` for both stores, and run the app. Change it back afterward.
  - Add a new bird with an empty list of regions (`"regionIds": []`). What does `GET /birds` return afterwards?
  - Why is this the case?
- Which lifetime would you choose for each of these, and why?
  - A class that collects log messages from several other classes during a single request, then writes them out together at the end.
  - A small class that formats a bird's name and stores no persistent data.

### 4. Startup code can ask the container directly

[Program.cs, lines 28-29](src/DotnetRestApiReference/Program.cs#L28-L29)

```csharp
var regionStore = app.Services.GetRequiredService<RegionStore>();
var birdStore = app.Services.GetRequiredService<BirdStore>();
```

The rule for dependency injection using a DI container is:

> Methods declare what they need, and the container provides them.

The startup data (_seed data_) is initialized in `Program.cs` so that developers have some values to work with. This code asks the container for the stores directly because it is not inside a method that .NET calls, so the container can't automatically provide them. This is a special case, and not the norm.

_Related Questions_

- Remove the line that registers `BirdStore`, and run the app. What does the error message say? Which line of `Program.cs` caused it, and why that line? Put the line back afterward.

### What to skim (optional)

The slices, the stores, and the tests are the same as in `pure-di`. The slices already listed what they needed, so they do not care whether `Program.cs` or the container supplies it.

Take note that these did not have to change - that's the point of this branch! The DI container provides values to the handler methods.

## Understanding the branch

- Suppose all five bird handlers needed a third dependency. What would you change in `Program.cs` in `pure-di`, and what would you change here?
