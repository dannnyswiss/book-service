# Book service

An ASP.NET Web API 2 and MVC application on .NET Framework 4.8.1 with Entity Framework 6, and a plain
JavaScript page that lists and adds books. It started from Microsoft's Web API tutorial and was later
moved from .NET Framework 4.5.

## Endpoints

| Method and path | What it does |
|---|---|
| `GET /api/books` | List books with their authors |
| `GET /api/books/{id}` | One book in detail |
| `POST /api/books` | Add a book for an existing author |
| `GET`, `POST`, `PUT`, `DELETE /api/authors` | Manage authors |

The generated API help page is at `/Help`.

## Run it

You need Windows, Visual Studio 2022 with the web workload, the .NET Framework 4.8.1 Developer Pack and
SQL Server LocalDB. Open `BookService45.sln` and start the `BookService` project. The database and its
sample data are created on first use.

## Test it

Run the tests from Test Explorer. They use a separate LocalDB database, which they create and delete.

## License

View-only: you may read this code, but not use it without permission. See [LICENSE](LICENSE).
