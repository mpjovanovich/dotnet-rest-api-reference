# Dotnet Rest API Reference

## Overview

This is a reference project for learning to build a REST API with .NET Minimal APIs. The lessons build one small API, which manages birds and the regions where they live.

Each lesson is a separate branch that introduces one new idea. This `main` branch is the table of contents: it describes the lessons but does not contain the API code.

## What the API does

The API is the backend for a small bird wiki.

| Request                 | What it does                                     |
| ----------------------- | ------------------------------------------------ |
| `GET /birds`            | List all birds                                   |
| `GET /birds?regionId=1` | List only the birds in one region                |
| `GET /birds/{id}`       | Get one bird, including the names of its regions |
| `POST /birds`           | Create a bird                                    |
| `PUT /birds/{id}`       | Update a bird                                    |
| `DELETE /birds/{id}`    | Delete a bird                                    |
| `GET /regions`          | List all regions                                 |
| `GET /regions/{id}`     | Get one region                                   |
| `POST /regions`         | Create a region                                  |
| `PUT /regions/{id}`     | Update a region                                  |
| `DELETE /regions/{id}`  | Delete a region, unless it still has birds       |

A bird can live in several regions, and a region can have many birds.

The API also serves the bird images, such as `/images/northern-cardinal.jpg`.

## How the code is organized

The first lesson keeps everything in one file. Starting with `no-di`, the lessons use **vertical slice architecture**: code is grouped by what the API does. A vertical slice is all the code for one operation, such as creating a bird, from the incoming request down to the data. Each slice has a main file, which holds the request, the checks, and the code that handles the operation. Code that several slices need is in `Shared`.

```
Features/
  Birds/
    CreateBird.cs
    GetBird.cs
    ListBirds.cs
    UpdateBird.cs
    DeleteBird.cs
  Regions/
    CreateRegion.cs
    GetRegion.cs
    ListRegions.cs
    UpdateRegion.cs
    DeleteRegion.cs
Shared/
  (code that several slices need, such as data storage)
```

To understand or change how a bird is created, start with `CreateBird.cs`.

The last lesson, `layered`, organizes the same API by technical role instead, so that you can compare the two approaches. Although architecture is trending toward vertical slice, many traditional architectures such as **clean architecture** use this structure, and it is still very prevalent.

## Lessons

Work through the branches in order.

| #   | Branch            | Builds on         | New idea                                       |
| --- | ----------------- | ----------------- | ---------------------------------------------- |
| 1   | `single-file`     |                   | HTTP requests, routing, JSON, and status codes |
| 2   | `no-di`           | `single-file`     | Organizing code into slices                    |
| 3   | `pure-di`         | `no-di`           | Dependency injection by hand                   |
| 4   | `di-container`    | `pure-di`         | Dependency injection with a container          |
| 5   | `sqlite-ado`      | `di-container`    | Using a database with ADO.NET                  |
| 6   | `sqlite-dapper`   | `sqlite-ado`      | Mapping query results with Dapper              |
| 7   | `postgres-dapper` | `sqlite-dapper`   | Moving to a database server, and `async` code  |
| 8   | `sqlite-ef-core`  | `sqlite-ado`      | Using a full ORM, EF Core                      |
| 9   | `layered`         | `postgres-dapper` | Layered architecture                           |

### 1. single-file

A few bird endpoints, all in `Program.cs`. This is the smallest useful API, so you can focus on how requests and responses work. Data is kept in memory and is lost when the application stops.

### 2. no-di

The API grows to its full set of endpoints, and one file is no longer enough. The code is reorganized into slices. Data is still in memory, in a static class that the slices use directly.

### 3. pure-di

The data store becomes an object that is created in `Program.cs` and passed to the code that needs it. This is dependency injection without any framework. The first HTTP tests are added here, and they show why this matters: each test can create its own fresh data store, so tests cannot affect each other.

### 4. di-container

.NET's built-in container now creates the data store and passes it to the slices, replacing the wiring written by hand in `pure-di`.

### 5. sqlite-ado

Data is saved in a SQLite database using ADO.NET. Each slice runs its own SQL and converts the results to C# objects by hand. Database constraints now enforce rules such as unique bird names, and a foreign key backs up the rule that a region with birds cannot be deleted. The database code is synchronous for now, because SQLite runs inside the application and reads a local file.

### 6. sqlite-dapper

Dapper replaces the handwritten conversion code. The slices still contain their own SQL.

### 7. postgres-dapper

TODO prior to building: students are going to struggle with running Postgres in a container. Even though this is a highly valuable exercise that they really need, we may have to compromise. I'm assuming that's why the EF Core branch went back to sqlite.

SQLite is replaced with Postgres, which runs as a separate database server. The application now waits on another program for every query, so the database code becomes `async`. This lets the API handle other requests while it waits.

### 8. sqlite-ef-core

An alternative to Dapper that builds on `sqlite-ado`. EF Core generates the SQL from C# code.

### 9. layered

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
- Middleware
- Authentication and authorization
- Logging
- Monitoring
- Configuration management (app settings, environment variables, etc.)
- Infrastructure as code - CI/CD pipelines, deployment, etc.
