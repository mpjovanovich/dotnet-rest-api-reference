# Learning Goals: `single-file`

This lesson goes from the starter app created by `dotnet new web` to a small API, all in `Program.cs`. It introduces .NET, some C#, and HTTP together, so a working understanding of each is enough. Later lessons build on all of them.

## Before the lesson

### Software

Students should have the [required software](https://software-resilience-reliability-book.github.io/srr-book/builds/required-software/) and Postman installed, and should know how to [use the debugger](https://software-resilience-reliability-book.github.io/srr-book/builds/understanding-the-debugger/).

### Static Typing

C# is a statically typed language: every variable has a type that is known before the program runs and cannot change. The compiler uses these types to catch mistakes early. Students who have only used a language such as Python or JavaScript may need extra time with this. Students should be able to answer these questions before starting:

- `var nextId = 1;` does not name a type. What type is `nextId`, and how does the compiler know? Is this the same as typing `int nextId = 1`?
- What would happen if a later line said `nextId = "two";`? Would the program run?
- `birds` is a `List<Bird>`. What does the `<Bird>` part tell you?

### Object-Oriented Programming

Students also need a strong understanding of object-oriented programming (OOP): classes, objects, constructors, methods, properties, and the difference between static and instance members. These lessons use OOP throughout but do not teach it. Students should be able to answer these questions before starting:

- What is the difference between a class and an object?
- In `new Bird(1, "Eastern Bluebird", "Sialia sialis")`, what is being created, and what are the values in parentheses used for? Find the constructor function in the codebase that is actually being called. Hint: `Bird` is a record, so its constructor doesn't look like a typical one. Check the bottom of `Program.cs`.
- `CreateBuilder` is a static method, called on the `WebApplication` class itself. `Build` is an instance method, called on the `builder` object. What is the difference?

## Learning goals

After this lesson, students should be able to:

- Create a web app from the starter template, run it, and reach it from a browser.
- Explain how a .NET web app is configured, built, given its routes, and run.
- Follow a request through the debugger, from the matching route to the response.
- Add a GET or POST endpoint similar to those shown in the lesson.

## Where to focus

### 1. A web app is configured, built, and run

[Program.cs, line 4](src/DotnetRestApiReference/Program.cs#L4)

```csharp
var builder = WebApplication.CreateBuilder(args);
```

[Program.cs, line 9](src/DotnetRestApiReference/Program.cs#L9)

```csharp
var app = builder.Build();
```

[Program.cs, line 67](src/DotnetRestApiReference/Program.cs#L67)

```csharp
app.Run();
```

The builder is used to configure the app, and `Build` creates it. The routes are added next, and then `Run` starts the app, which listens for requests until it is stopped. Here it listens at `http://localhost:5001`, where `5001` is the port.

You can run the application with the following command in the terminal:

```
dotnet run --project src/DotnetRestApiReference
```

_Related Questions_

- What type of object is returned by `builder.Build`? What is a quick way to check this? Hint: hover over the method and look at the tooltip.
- The routes are added between `Build` and `Run`. Why would it not work to add them after `app.Run()`?

### 2. A route connects a request to code

[Program.cs, line 25](src/DotnetRestApiReference/Program.cs#L25)

```csharp
app.MapGet("/birds", () => Results.Ok(birds));
```

An HTTP request has a method, which says what kind of action is wanted, and a path, which says what it applies to. This route matches a GET request for `/birds`. GET is used to read data.

The second argument is the handler: the code that runs when a request matches. It is written as a lambda, which is a method without a name. The handler is not run on this line. It is stored, and it runs each time a matching request arrives.

_Related Questions_

- Put a breakpoint inside the handler for `/birds/{id}`, and start the app. When does the debugger stop there?

### 3. The status code tells the client what happened

[Program.cs, lines 30-39](src/DotnetRestApiReference/Program.cs#L30-L39)

```csharp
app.MapGet("/birds/{id}", (long id) =>
{
    var bird = birds.FirstOrDefault(b => b.Id == id);
    if (bird is null)
    {
        return Results.NotFound("Bird not found");
    }

    return Results.Ok(bird);
});
```

The `{id}` in the path is a placeholder. For a request to `/birds/1`, the handler receives `1` as its `id`.

Every response has a status code. `Results.Ok` sends `200 OK` along with the bird, and `Results.NotFound` sends `404 Not Found`. .NET converts the bird to JSON, a text format that programs in any language can read.

_Related Questions_

For the snippet:

```csharp
var bird = birds.FirstOrDefault(b => b.Id == id);
```

- In `b.Id == id`, what is the difference between `b.Id` and `id`? Where does each value come from?
- Write the equivalent `for` loop instead of using the `FirstOrDefault` extension method.

### 4. A POST request sends data to the server

[Program.cs, line 76](src/DotnetRestApiReference/Program.cs#L76)

```csharp
internal record CreateBirdRequest(string CommonName, string Species);
```

[Program.cs, line 44](src/DotnetRestApiReference/Program.cs#L44)

```csharp
app.MapPost("/birds", (CreateBirdRequest request) =>
```

[Program.cs, lines 58-61](src/DotnetRestApiReference/Program.cs#L58-L61)

```csharp
var bird = new Bird(nextId++, request.CommonName, request.Species);
birds.Add(bird);

return Results.Created($"/birds/{bird.Id}", bird);
```

POST is used here to create a bird. The client sends the new bird as JSON in the body of the request, and .NET uses it to create a `CreateBirdRequest` object. If the bird is added, the response is `201 Created`.

_Related Questions_

- `Bird` has an `Id`, but `CreateBirdRequest` does not. Why should the client not send one?

### 5. The server does not trust the client

[Program.cs, lines 46-56](src/DotnetRestApiReference/Program.cs#L46-L56)

```csharp
// Check for empty required fields
if (string.IsNullOrEmpty(request.CommonName) || string.IsNullOrEmpty(request.Species))
{
    return Results.BadRequest("Bird common name and species cannot be empty");
}

// Check if bird unique constraints are met
if (birds.Any(b => b.CommonName == request.CommonName || b.Species == request.Species))
{
    return Results.Conflict("Bird common name and species must be unique");
}
```

A client can send anything, so the server checks the data before using it. Missing values get `400 Bad Request`, and a bird that already exists gets `409 Conflict`.

_Related Questions_

- What JSON would you send in the request body to get each of these responses?
- Use Postman to send those requests and check your answers.

## Understanding the branch

- Create a bird, then stop and restart the app. Is the bird still there? Why or why not?
- This API is very small, but is likely to grow. What are some ways that we might reorganize a codebase to make it easier to maintain?
