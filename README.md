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

You need the .NET 7 SDK and a SQL Server instance.

1. Open `appsettings.json` and fill in `ConnectionStrings:DefaultConnection` and the three `CloudinarySettings` values. The committed file holds placeholders only. Cover upload needs the Cloudinary values; the rest of the app runs without them.
2. Create the database: `dotnet ef database update`
3. Seed the roles and the two starter accounts: `dotnet run seeddata`
4. Run it: `dotnet run`

The seeded admin account and the seeded member account both use the password `ChangeMe@123!`. Change it, or edit `Data/Seed.cs` before seeding, before putting this anywhere reachable.

The repository also contains the build output from the machine it was developed on, under `bin/` and `obj/`. It is not needed to build or run the project.

## My part

**Fill this in:** [TODO Abdelrahman: one or two sentences on what you built yourself in this team project, so a reader knows what to look at.]
