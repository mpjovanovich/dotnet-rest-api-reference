# Learning Goals: `single-file`

This lesson goes from the starter app created by `dotnet new web` to the small API in `Program.cs`. It introduces .NET, some C#, and HTTP together, so a working understanding of each is enough. Later lessons build on all of them.

## Before the lesson

Students should have the [required software](https://software-resilience-reliability-book.github.io/srr-book/builds/required-software/) and Postman installed, and should know how to [use the debugger](https://software-resilience-reliability-book.github.io/srr-book/builds/understanding-the-debugger/).

## Learning goals

After this lesson, students should be able to:

- Create a web app from the starter template, run it, and reach it from a browser.
- Explain the components that the .NET Framework uses to build and run a web app, such as the WebApplicationBuilder and WebApplication classes.
- Follow a request through the debugger, from the matching route to the response.
- Add a similar GET or POST endpoint as those shown in the lesson.

## Key concepts

**.NET and C#**

- A web app is configured, built, given its routes, and then run.
- Routes are configured via the .NET `Map` methods, which accept a route pattern and a lambda handler function.
- Routes return a .NET `Results` type, which corresponds to an HTTP status code.
- The live application is accessed via a URL and a port.
- Lambdas, records, and generic lists such as `List<Bird>` are used throughout the file.
- Data held in memory is lost when the app stops.

**HTTP**

- Each HTTP request points to an endpoint in the application.
- The HTTP request method says what kind of action is requested: GET reads, and POST creates.
- The HTTP request may or may not contain JSON data in the body section, depending on the action.
- The HTTP response status code reports the result: `200 OK`, `201 Created`, `400 Bad Request`, `404 Not Found`, or `409 Conflict`.
- The HTTP response may or may not return JSON data in the body section.

**API design**

- Paths follow a conventions with endpoints naming the thing to be fetched or operated on, such as `/birds` and `/birds/{id}`.
- The server never trusts input from the client, so it checks for missing and duplicate values.
