# How This Project Works

A plain-English walkthrough of the architecture and every important C# / ASP.NET Core
concept used in this project. Read this before an interview — these are exactly the
questions juniors get asked.

## 1. How a request travels: Controller → Service → Database

Example: `POST /api/students` with a new student in the body.

1. **Program.cs middleware** — the request enters the pipeline. `[ApiController]`
   validation runs first: if the JSON is missing a required field, ASP.NET Core
   immediately returns **400** and the request never reaches our code.
2. **StudentsController.Create(...)** — model binding converts the JSON body into a
   `StudentCreateDto` object. The controller's only job is to call the service and
   decide which HTTP status code to return.
3. **StudentService.CreateAsync(...)** — the business rules live here. It checks the
   email is not already taken, copies the DTO into a `Student` entity, and tells
   EF Core to insert it.
4. **AppDbContext (EF Core)** — translates the C# into SQL: `INSERT INTO Students (...)`,
   runs it through the MySQL connection, and reads back the auto-generated `Id`.
5. The response goes back up the same path: entity → DTO → JSON → **201 Created**
   with a `Location` header pointing at the new resource.

Layer rule of thumb: **the Controller knows HTTP, the Service knows the rules,
the DbContext knows SQL.** Each layer only talks to the one below it.

## 2. What Entity Framework Core does

EF Core is an **ORM** (Object-Relational Mapper). Instead of writing SQL strings, you
work with C# objects and LINQ, and EF Core generates the SQL:

```csharp
// this C#...
var list = await _context.Students.Where(s => s.Age > 20).ToListAsync();
```

```sql
-- becomes this SQL (roughly)
SELECT * FROM Students WHERE Age > 20;
```

Benefits: type-safe queries (mistakes fail at compile time), automatic mapping of rows
to objects, and database independence — swap the provider (Pomelo MySQL) without
touching the queries.

## 3. What DbContext does

`AppDbContext` is the **session** between the app and the database:

- `DbSet<Student> Students` = the `Students` table.
- It **tracks** entities you load. When you change a tracked entity and call
  `SaveChangesAsync()`, it figures out which properties changed and generates an
  `UPDATE` that touches only those columns.
- `Add`, `Remove`, `FindAsync` are its "staging area" — nothing hits MySQL until
  `SaveChangesAsync()`.
- One instance per HTTP request (registered as **Scoped**), so requests never share state.

`AsNoTracking()` is used on read-only queries: since we only read and return data, we
tell EF Core to skip the tracking overhead — a common performance answer in interviews.

## 4. What dependency injection (DI) does

**Dependency injection = classes receive their dependencies from outside instead of
creating them.** ASP.NET Core contains a built-in DI container. In `Program.cs` we
register what we need:

```csharp
builder.Services.AddDbContext<AppDbContext>(...);           // one per request (Scoped)
builder.Services.AddScoped<IStudentService, StudentService>(); // one per request
builder.Services.AddControllers();                          // controllers themselves
```

Then any class simply asks for what it needs in its constructor, and the container
supplies it:

```csharp
public StudentsController(IStudentService studentService) { _studentService = studentService; }
public StudentService(AppDbContext context) { _context = context; }
```

Why it matters:
- **Loose coupling** — the controller depends on the `IStudentService` *interface*, not
  the concrete class. You could swap `StudentService` for another implementation
  (e.g. a mock for tests) without changing the controller.
- **Shared instances managed for you** — no `new AppDbContext(...)` scattered around.

Lifetimes worth knowing: **Transient** = new instance every time it's requested,
**Scoped** = one per HTTP request (what we use), **Singleton** = one for the whole app.

## 5. Why DTOs are used

DTO = **Data Transfer Object**: the shape the API sends and receives over HTTP.

We never expose the `Student` entity directly because:

- **Security / control** — a client could POST an `Id` or a `CreatedAt` value and try to
  overwrite data the server should own. The DTO simply has no such properties, so it's
  impossible to send them.
- **Contract stability** — we can rename database columns without breaking API clients.
- **Validation lives on the DTO** — `[Required]`, `[EmailAddress]`, `[Range]` describe
  what *incoming requests* must look like, which is not the same as how the table is defined.

In this project the mapping is a small explicit `MapToDto(...)` method — simple enough
that you can explain it without libraries like AutoMapper.

## 6. How async/await works in this project

Every database method is `async` and returns `Task<T>`:

```csharp
public async Task<StudentResponseDto> CreateAsync(StudentCreateDto dto)
{
    var emailTaken = await _context.Students.AnyAsync(...);
    ...
}
```

What actually happens:
- `Task<T>` is a **promise** of a result that will arrive later.
- `await` = "pause this method here, release the thread, and resume when the database
  responds." The thread is **not blocked** while waiting — it goes back to serving
  other requests.
- Why it matters: a web server has a limited thread pool. If threads sat blocked on
  slow database I/O, the server would queue requests. With async, the same threads
  handle many concurrent requests.
- Rule: with `await`, everything that can be async should be — that's why
  `SaveChangesAsync`, `FirstOrDefaultAsync`, `AnyAsync`, `ToListAsync` are all used.
  A method containing `await` must be marked `async` and return `Task`/`Task<T>`.
- The EF Core **async methods generate truly async SQL** — they release the DB
  connection thread while waiting for MySQL.

## 7. Important C# concepts used

| Concept | Where | What it means |
|---|---|---|
| `namespace` | every file | Organizes classes into named groups; the folder matches the namespace. |
| `class` / `interface` | `StudentService` / `IStudentService` | A class is implementation; an interface is only a contract of method signatures. |
| `readonly` field | `_context` in the service | Can only be set once (in the constructor) — protects the injected dependency. |
| Constructor injection | everywhere | DI supplies dependencies through the constructor (see section 4). |
| Properties `{ get; set; }` | DTOs, `Student` | Fields with optional access logic; annotations attach validation to them. |
| Nullable types `string?` | `Phone`, `Address` | `?` = the value may be null. The compiler forces you to check it (`dto.Phone?.Trim()`). |
| `string.Empty` default | required strings | Guarantees a non-null default so no null-check warnings. |
| LINQ | service queries | Query C# collections (and EF Core tables) with `.Where`, `.OrderBy`, `.Select`, `.Any`, `.Count`. |
| `FirstOrDefaultAsync` | `GetByIdAsync` | First match or `null` — the null is translated by the controller into 404. |
| `AnyAsync` | duplicate email check | Efficient "does at least one row match?" — generates `SELECT ... LIMIT 1`-style SQL. |
| `Skip` / `Take` | pagination | Skip `(page-1)*pageSize` rows, take `pageSize` — generates SQL `LIMIT/OFFSET`. |
| Expression-bodied members | `=> Set<Student>()`, `MapToDto` | Shortcut syntax for one-line members. |
| `try/catch` + custom exception | controller ↔ service | The service throws `DuplicateEmailException`; the controller catches it and returns 409. Exceptions should cross layer boundaries only when the caller can turn them into something meaningful. |
| Data annotations | DTOs / model | `[Required]`, `[MaxLength]`, `[EmailAddress]`, `[Range]` — metadata consumed by ASP.NET Core (validation) and EF Core (column types). |
| `[ApiController]`, `[HttpGet("{id:int}")]` | controller | Routing + automatic 400 on validation failure; `{id:int}` constrains the route parameter to integers. |
| `CreatedAtAction` | POST handler | Returns 201 with a `Location` header pointing to the new resource — proper REST style. |
| `dotnet user-secrets` | connection string | Stores secrets per machine outside source control. |

## 8. Status codes used (and why)

- **200 OK** — GET / PUT succeeded.
- **201 Created** — POST succeeded; body + `Location` header.
- **204 No Content** — DELETE succeeded; nothing left to return.
- **400 Bad Request** — validation failed (automatic via `[ApiController]`).
- **404 Not Found** — id doesn't exist (or route didn't match).
- **409 Conflict** — duplicate email; the request itself is fine, but it clashes
  with existing data.

---

# MVC Part: the Browser UI

The second half of this document covers the MVC side (Razor views, ViewModels,
anti-forgery). Read the sections above first — everything about the service layer,
EF Core, DI and async applies to MVC too.

## 9. What ASP.NET Core MVC is

**MVC = Model-View-Controller**, the classic pattern for server-rendered web pages:

- **Controller** — a C# class with "actions". Each action handles one URL, does the
  work (usually via a service), and returns a *result* (a rendered page or a redirect).
- **View** — an `.cshtml` Razor template: HTML with C# sprinkled in. The controller
  hands it a ViewModel and the view's only job is to display it.
- **Model** — here: the **ViewModel** passed to the view.

Flow for `GET /Students`: routing maps the URL to `StudentsController.Index()` →
the action calls `IStudentService.GetAllAsync(...)` → wraps the data in a
`StudentListViewModel` → `View(model)` finds `Views/Students/Index.cshtml` → Razor
turns it into HTML → the browser displays it.

## 10. What Razor Views are

Razor (`.cshtml`) = HTML + C#. `@Model.Email` inserts a value, `@if`/`@foreach`
control markup, `asp-for`/`asp-action` are **tag helpers** that generate correct HTML
for you (form fields wired to properties, correct URLs). Razor **HTML-encodes** every
`@` expression automatically — if a student's name contained `<script>`, it renders
as harmless text. That's XSS protection for free.

Shared pieces live in `Views/Shared`: `_Layout.cshtml` (the sidebar/page skeleton that
every page uses — one place to change the nav or footer) and partials like
`_Pagination.cshtml` (reusable markup with its own model).

## 11. MVC controllers vs API controllers

| | API `StudentsApiController` | MVC `StudentsController` |
|---|---|---|
| Returns | JSON (`Ok`, `NotFound`, `CreatedAtAction`) | HTML (`View()`, `RedirectToAction`) |
| Routing | Attributes (`[Route("api/students")]`) | Conventional (`{controller}/{action}`) |
| Base class | `ControllerBase` | `Controller` (adds view support) |
| Input | JSON body → DTO | Form fields / query string → ViewModel |
| Invalid input | 400 problem-details JSON | Re-render the form with red error messages |

The API controller is named `StudentsApiController` and the pages controller
`StudentsController` — deliberately different. Razor's `asp-action` tag helpers
resolve links by controller name: if both were named `StudentsController`, UI
buttons like Delete/Create would match the API's actions and generate
`/api/students/...` URLs instead of page URLs.
**Crucially, both call the same `IStudentService`** — one implementation of the
business rules serves both consumers. Adding the UI changed no business logic.

## 12. What ViewModels are

A ViewModel is the exact shape **one page** needs — same idea as a DTO, but for Razor.

- `StudentListViewModel` — rows **plus** search term, page number, totals: everything
  `Index.cshtml` needs to render the table, the search box and the pager in one object.
- `StudentFormViewModel` — the Create and Edit forms. It deliberately contains no
  `Id`-from-client trust, no timestamps: just editable fields with the same
  `[Required]`/`[EmailAddress]`/`[Range]` annotations as the DTOs, so both the API and
  the UI validate identically.
- We never bind the `Student` **entity** to a form: a malicious POST could then
  overwrite `CreatedAt` or probe fields that shouldn't be editable. ViewModel → DTO →
  service is a short explicit mapping (no AutoMapper needed for 6 fields).

## 13. How model binding works

When a POST arrives, MVC reads the form fields and tries to fill the action's
parameter by name (`FirstName` → `form.FirstName`), converting strings to the
property types. Then **validation** runs: every `[Required]` etc. annotation on the
ViewModel is checked, failures are recorded in `ModelState`, and because of
`[ValidateAntiForgeryToken]` the request's hidden token is also verified. The action
checks `ModelState.IsValid` — if false it re-renders the form: the ViewModel keeps the
user's entered values and the `<span asp-validation-for>` spots show the messages.

Client-side: the `asp-for` tag helper also emits `data-val-*` attributes; jQuery
unobtrusive validation reads them and checks the same rules in the browser *before*
submitting — but server-side validation always runs again, because client-side
checks can be bypassed.

## 14. How anti-forgery protection works

CSRF = a malicious site making your browser submit a form to our app using your
existing session. Defense: every form includes a hidden
`__RequestVerificationToken` generated server-side and paired with a cookie; a POST
whose token doesn't match the cookie is rejected (400). `[ValidateAntiForgeryToken]`
enforces this on Create/Edit/DeleteConfirmed. Search stays a plain GET form because
it only reads data.

## 15. How data reaches MySQL from the browser

`POST /Students/Create` → model binding → `ModelState.IsValid` → controller maps
ViewModel → `StudentCreateDto` → `_studentService.CreateAsync(dto)` (same method the
API uses: duplicate email check, entity mapping, `SaveChangesAsync`) → EF Core runs
`INSERT INTO Students` → redirect to `/Students` with a `TempData["Success"]`
message (TempData carries one-shot data across a redirect). The only new query is
`GetDashboardStatsAsync` — additive, the API endpoints are unchanged.

## 16. How the dashboard gets real numbers

`DashboardController.Index()` calls `GetDashboardStatsAsync(5)`: one `COUNT(*)` and
one newest-first query (`.OrderByDescending(s => s.Id).Take(5)`). No hardcoding —
delete all students and the dashboard shows 0 and an empty-state message.
