# Dotnet Rest API Reference

## Overview

This is a reference project for learning to build a REST API with .NET Minimal APIs. Every lesson builds the same small API, which manages birds and the regions where they live.

Each lesson is a separate branch that introduces one new idea. This `main` branch is the table of contents: it describes the lessons but does not contain the API code.

## How the code is organized

The lessons use **vertical slice architecture**: code is grouped by what the API does. Each operation, such as creating a bird, is a "slice" with its own file. That file holds the request, the response, the validation, and the code that handles the operation.

```
Features/
  Birds/
    CreateBird.cs
    GetBird.cs
    ListBirds.cs
    UpdateBird.cs
    DeleteBird.cs
  Regions/
    ...
Shared/
  (code that several slices need, such as data storage)
```

To understand or change how a bird is created, start with `CreateBird.cs`.

The last lesson, `layered`, organizes the same API by technical role instead, so that you can compare the two approaches.

## Lessons

Work through the branches in order. All of them are currently **planned**; this list will be updated as each one is finished.

| # | Branch | Builds on | New idea |
|---|---|---|---|
| 1 | `no-di` | | HTTP requests, routing, and slices |
| 2 | `pure-di` | `no-di` | Dependency injection by hand |
| 3 | `di-container` | `pure-di` | Dependency injection with a container |
| 4 | `sqlite-ado` | `di-container` | Using a database with ADO.NET |
| 5 | `sqlite-dapper` | `sqlite-ado` | Mapping query results with Dapper |
| 6 | `postgres-dapper` | `sqlite-dapper` | Moving to a database server |
| 7 | `sqlite-ef-core` | `sqlite-ado` | Using a full ORM, EF Core |
| 8 | `layered` | `postgres-dapper` | Layered architecture |

### 1. no-di

The simplest version. Data is kept in memory in a static class, which the slices use directly. Data is lost when the application stops.

### 2. pure-di

The data store becomes an object that is created in `Program.cs` and passed to the code that needs it. This is dependency injection without any framework. The first HTTP tests are added here.

### 3. di-container

.NET's built-in container now creates the data store and passes it to the slices, replacing the wiring written by hand in `pure-di`.

### 4. sqlite-ado

Data is saved in a SQLite database using ADO.NET. Each slice runs its own SQL and converts the results to C# objects by hand. Database constraints now enforce rules such as unique bird names.

### 5. sqlite-dapper

Dapper replaces the handwritten conversion code. The slices still contain their own SQL.

### 6. postgres-dapper

SQLite is replaced with Postgres, which runs as a separate database server.

### 7. sqlite-ef-core

An alternative to Dapper that builds on `sqlite-ado`. EF Core generates the SQL from C# code.

### 8. layered

The same API as `postgres-dapper`, organized into endpoints, services, and repositories. Many existing projects are built this way, so it is important to recognize.

## Comparing lessons

To see what a lesson changed, compare its branch with the one it builds on:

```
git diff origin/no-di origin/pure-di
```

## Not covered in this project

These topics will possibly be treated in more depth in future projects, but were left out of this project to keep it focused.

- Testing in depth (basic HTTP tests are included starting with `pure-di`)
- Validation and error handling patterns (only a little included)
- Authentication and authorization
- Logging
- Monitoring
- Configuration management (app settings, environment variables, etc.)
- Infrastructure as code - CI/CD pipelines, deployment, etc.
