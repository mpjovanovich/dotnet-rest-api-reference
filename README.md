# Learning Goals: `no-di`

This lesson starts from the single file in `single-file` and grows it into the full API, with every endpoint for birds and regions. One file is no longer enough, so the code is reorganized into vertical slices: one file for each thing the API does.

## Learning goals

After this lesson, students should be able to:

- Find the code for any endpoint by starting from its route in `Program.cs`.
- Explain what a vertical slice is, and what belongs in a slice or in `Shared`.
- Add a new slice and map a route to it.
- Explain what it means for the data store to be static, and one drawback of that.

## Key concepts

**Organizing code**

- Each slice has its own file, which holds the request shape, the checks, and the handler for one operation.
- `Program.cs` configures the app and lists the routes. It no longer contains the handlers.
- Code that several slices need, such as the data store, goes in `Shared`.
- Namespaces match the folders, and `using` makes a namespace's types available.

**.NET and C#**

- A route can be given a named method, such as `CreateBird.Handle`, instead of a lambda.
- A static class is used without creating an object, so the whole app shares one copy of its data.
- Each slice uses the static store by name. That is simple, but it ties the slices to that one store. The next lesson addresses this.

**HTTP**

- PUT updates an existing item, and DELETE removes one.
- A query string, such as `/birds?regionId=1`, filters a list.

**API design**

- Birds and regions have a many-to-many relationship. Each bird keeps a list of region ids.
- A response can differ from what is stored. Getting one bird returns the names of its regions, not only their ids.
- Some rules involve more than one type of data: a region cannot be deleted while it still has birds.
