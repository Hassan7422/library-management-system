# Library Management System

An ASP.NET Core MVC application on .NET 7 that runs a small library: an admin keeps the catalogue, and members register, browse it, borrow a copy and return it.

Built as the graduation project of the DEPI .NET web developer track (Digital Egypt Pioneers Program, Ministry of Communications and Information Technology), October 2024.

There is no hosted demo. The Vercel URL set as this repository's homepage returns 404, so the only way to see it run is locally, as described below.

## What it does

**Accounts and roles.** Login, registration and logout use ASP.NET Core Identity with cookie authentication. There are two roles, `admin` and `user`, and a new registration is given the `user` role. A user record holds a first and last name, national ID, address, birth date, profile image and a penalty flag.

**Catalogue.** A book has a name, cover image, publication year, price, quantity, availability status, genre, language, author and publisher. The books page takes a free text search plus filters for author, publisher, genre, language and a price range (`BookController.Index` calls `BookRepository.GetFilteredBooksAsync`).

**Borrowing.** One `BookUser` row is one loan: reserve date, due date, an optional return date, and the book and user it belongs to. Borrowing starts on a book's detail page. Returning happens from the loans list, which puts the copy back into stock and sets the member's penalty flag when the book came back after its due date (`BookUserController.ReturnAsync`).

**Admin area.** Create, edit and delete for books, including the cover upload. These actions are restricted to the `admin` role.

**Member dashboard.** A member sees their own loans and edits their profile, including the profile image. Restricted to the `user` role.

**Covers.** Uploaded to Cloudinary by `Services/PhotoService.cs`, which also deletes an image by its public ID.

## Layout

```
Controllers/        Account, Book, BookUser, Home, UserDashboard
Data/               ApplicationDbContext (Identity), Seed, UserRoles, BookGenre, BookLanguage
Interface/          repository and service interfaces
Repository/         EF Core data access behind those interfaces
Services/           PhotoService (Cloudinary upload and delete)
Models/             AppUser, Book, Author, Publisher, BookUser
ViewModel/          one view model per screen or form
Views/              Razor views
Validation/         MinimumAgeAttribute, a custom validation attribute
Migrations/         a single migration, 20241018154848_final
```

Repositories are registered scoped in `Program.cs`. Data access goes through `ApplicationDbContext`, an `IdentityDbContext<AppUser>` with `Books`, `Authors`, `publishers` and `bookUsers` sets.

`ERDforLMS.drawio` is the entity relationship diagram. `LMSReport.docx` and `LibraryManagementSystem.pptx` are the written report and the presentation that went with the project.

## Running it locally

You need the .NET 7 SDK and an **isolated local** SQL Server instance. This repository is an archived learning project targeting a version of .NET that is [out of support](https://dotnet.microsoft.com/en-us/platform/support/policy/dotnet-core). Do not expose it to the internet or use it with real member data until the runtime, dependencies and application security have been reviewed and updated.

1. Configure `ConnectionStrings__DefaultConnection` outside Git (environment variables or a local secret store). Cover uploads also need `CloudinarySettings__CloudName`, `CloudinarySettings__ApiKey` and `CloudinarySettings__ApiSecret`. Keep their real values out of `appsettings.json`, Git, screenshots and logs. The committed configuration contains placeholders only.
2. Create the **local** database: `dotnet ef database update`.
3. With both `LMS_SEED_ADMIN_EMAIL` and `LMS_SEED_ADMIN_PASSWORD` unset, run `dotnet run -- seeddata`. This creates the two roles but no accounts. The app then starts as usual; stop it when you are done.
4. If an administrator is required for a new isolated installation, set both variables in the process environment using a unique email and a unique strong password (at least 12 characters, meeting Identity's password requirements). Do not put the password in the command line, source code, shell history or the README. For example, in Bash, using interactive prompts:

   ```bash
   read -r -p 'Local admin email: ' LMS_SEED_ADMIN_EMAIL
   read -r -s -p 'Unique admin password: ' LMS_SEED_ADMIN_PASSWORD; echo
   export LMS_SEED_ADMIN_EMAIL LMS_SEED_ADMIN_PASSWORD
   dotnet run -- seeddata
   unset LMS_SEED_ADMIN_EMAIL LMS_SEED_ADMIN_PASSWORD
   ```

   Stop the running app with Ctrl+C before unsetting the variables. Use the equivalent secret-injection mechanism on Windows. An existing administrator is left unchanged; an existing non-admin account is never automatically promoted. The seeded profile values are synthetic placeholders for local testing; do not use this step to establish a real person's identity. No fixed member account is seeded; register a test member using the app.
5. Run `dotnet run` normally for subsequent local sessions.

If a database was initialized with the old starter accounts, changing this source does **not** remove them or invalidate their credentials. The database owner must disable or rotate previously created credentials, review sessions and remove any unused test accounts before exposing the application. Historical Git commits may still contain the former sample credentials; never reuse them. Do not change or test a live account or deployment as part of local setup.

The repository also contains the build output from the machine it was developed on, under `bin/` and `obj/`. It is not needed to build or run the project.

## My part

**Fill this in:** [TODO Abdelrahman: one or two sentences on what you built yourself in this team project, so a reader knows what to look at.]
