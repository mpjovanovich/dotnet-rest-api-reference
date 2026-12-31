# Vertical slice migration plan

## Goal

Rebuild this project as a series of teaching branches that use vertical slice architecture from the first lesson. Layered architecture comes last, as a comparison.

This is a rebuild, not a port. We start from the simplest lesson and work up, copying from the old code only where it helps.

## Lesson branches

Students know SQL but are new to dependency injection.

| Order | Branch | Starts from | New idea |
|---|---|---|---|
| 1 | `no-di` | `main` | HTTP, routing, and slices, with a static in-memory store |
| 2 | `pure-di` | `no-di` | Passing dependencies in by hand; first HTTP tests |
| 3 | `di-container` | `pure-di` | Letting the container do the wiring |
| 4 | `sqlite-ado` | `di-container` | SQL, schema, and constraints from C# |
| 5 | `sqlite-dapper` | `sqlite-ado` | Less mapping code |
| 6 | `postgres-dapper` | `sqlite-dapper` | A database server |
| 7 | `sqlite-ef-core` | `sqlite-ado` | A full ORM, as an alternative to Dapper |
| 8 | `layered` | `postgres-dapper` | The same API organized by layer |

## Cutover steps

1. **Preserve the old work (done).** On GitHub, rename `no-di`, `pure-di`, `di-container`, and `sqlite-ado` with an `-old` suffix. Copy `main` to `main-old`; `main` keeps its name because it is the default branch.
2. **Verify (done).** Confirm all five `-old` branches exist on GitHub before removing anything.
3. **Clear `main`.** Update the README with the new lessons and remove the old code.
4. **Build `no-di`.** Do one slice end to end (`CreateBird`), agree on its shape, then add the rest.
5. **Continue in order.** Finish each lesson before branching the next one from it.
6. **Finish up.** Delete the `-old` branches and remove this folder.

## Avoiding collisions

- Keep old code in the `-old` branches, not in folders beside the new code. Duplicate code confuses builds, searches, and students.
- Treat `-old` branches as read-only, and never merge them into new ones.
- To view old code alongside new, use a separate worktree: `git worktree add ../dotnet-rest-api-reference-old main-old`
- Fix a mistake in the earliest branch that has it, then merge forward one lesson at a time. Never merge backward.

## Decisions

- **We work in this repository.** The `-old` branches stay available as context until the migration is finished.
- **`main` is a table of contents.** It holds the README, which guides students through the lesson branches, and no lesson code. This planning folder also lives there until the migration ends.
