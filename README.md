# Mineral Catalog (ASP.NET Advanced)

A web application for browsing a catalog of minerals, the places where they are found and the museums that display them. Visitors can search and filter minerals. Registered users can review minerals and keep a list of favorites. Administrators manage the catalog from a separate Admin area.


> Continuation of my ASP.NET Fundamentals project, extended with Identity, roles, an Admin area, reviews, favorites, search and filtering, custom error pages and unit tests.

## Table of Contents

1. [Features](#features)
2. [Technologies](#technologies)
3. [Architecture](#architecture)
4. [Data Model](#data-model)
5. [Security](#security)
6. [Validation and Error Handling](#validation-and-error-handling)
7. [Seeding](#seeding)
8. [Unit Tests](#unit-tests)
9. [Setup Instructions](#setup-instructions)
10. [Demo Accounts](#demo-accounts)

## Features

**Public visitors**
- Browse minerals with search by name or color, filters by category, location and museum, and paging
- View full mineral details (physical properties, description, collecting and processing tips, where it is found and displayed)
- Browse locations and museums and see which minerals belong to each
- Read reviews and the average rating of every mineral

**Registered users (role `User`)**
- Register and log in
- Write, edit and delete their own reviews (one review per mineral, rating 1 to 5)
- Add minerals to a personal favorites list and remove them

**Administrators (role `Administrator`)**
- Admin area with a dashboard
- Create, edit and delete minerals
- Delete any review



## Technologies

- C# and ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8 with Microsoft SQL Server
- ASP.NET Core Identity (users, roles, default UI)
- Razor views with a shared layout, partial views, sections and view components
- Bootstrap 5, jQuery and jQuery Validation
- xUnit and the EF Core InMemory provider for tests

## Architecture

The application is a layered MVC monolith. Controllers stay thin, and all data access and business rules live in services that are injected through dependency injection.

| Layer | Folder | Responsibility |
| --- | --- | --- |
| Presentation | `Controllers`, `Views`, `ViewComponents`, `Areas/Admin` | Handle requests, choose views, no data access |
| View models | `ViewModels` | Carry form and list data between controllers and views |
| Services | `Services` | Business logic and database queries behind interfaces |
| Data | `Data` (`Models`, `Configurations`, `Constants`, `Seed`, `MineralApplicationDbContext`) | Entities, EF Core configuration, seeding |

**Services** (all registered as `Scoped`): `IMineralService`, `ILocationService`, `IMuseumService`, `IReviewService`, `IFavoriteService`.


### Project structure

```
ASP NET Project
├── Areas
│   └── Admin          (Controllers, Views)
├── ASP NET Project Advanced
|   └── Areas		   (scaffolded Identity pages)
├── Attributes         (custom MohsScale validation attribute)
├── Controllers
├── Data
├── Services
├── ViewComponents
├── ViewModels
├── Views
└── Program.cs
ASP_NET_Project.Tests  (xUnit tests)
```


## Data Model

| Entity | Main properties |
| --- | --- |
| **Mineral** | Name, category, colors, luster, transparency, Mohs scale, crystal system, crystal habit, cleavage, fracture, streak, description, collecting and processing tips |
| **Location** | Country, region name, mining history notes, active mining site |
| **Museum** | Name, city, country, description |
| **Review** | Mineral, user, rating (1 to 5), comment, created date |
| **Favorite** | Mineral, user, added date |

**Relationships**
- Mineral and Location: many-to-many
- Mineral and Museum: many-to-many
- Mineral and Review: one-to-many (deleting a mineral deletes its reviews)
- User and Review: one-to-many
- Mineral, User and Favorite: a user can favorite a mineral once

## Security

- **Authentication and authorization:** ASP.NET Core Identity with the roles `User` and `Administrator`. All admin controllers require the `Administrator` role, and review and favorite actions require a logged-in user.
- **Parameter tampering:** the user id always comes from the login cookie, never from a form. Services check that a review belongs to the current user (or that the user is an administrator) before editing or deleting it.
- **CSRF:** the anti-forgery token is validated globally on every POST.
- **XSS:** all user text (reviews, search terms) is HTML-encoded by Razor. `Html.Raw` is not used on user input.
- **SQL injection:** all queries use Entity Framework Core and LINQ, which are parameterized. No raw SQL is built from user input.
- **Privacy:** reviewer email addresses are not shown, only the part before the `@`.
- **Errors:** users see custom error pages and never exception details.

## Validation and Error Handling

- **Client side:** data annotations with jQuery Validation on all forms.
- **Server side:** the same rules are checked again through `ModelState`, and a custom `MohsScale` attribute accepts only values like `7` or `6-6.5` between 1 and 10.
- **Database level:** required columns and maximum lengths, a unique index so a user can review or favorite a mineral only once, and a check constraint that keeps review ratings between 1 and 5.
- **Error pages:** custom 404 (page not found) and 500 (server error) pages.

## Seeding

- **Catalog data:** locations, museums, minerals and the links between them are seeded through EF Core `HasData` and inserted when the database is created.
- **Roles and administrator:** the roles `Administrator` and `User` and one administrator account are created at application startup by `IdentitySeeder`. The account comes from the `AdminUser` section of `appsettings.json`.

## Unit Tests

- **Project:** `ASP_NET_Project.Tests` (xUnit, EF Core InMemory provider)
- **Tests:** 25
- **Line coverage of the service classes:** 96% 
- **Covered:** search, filters and paging, mineral create, edit and delete, review ownership rules, favorites rules, locations and museums

## Setup Instructions

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (Express, Developer or LocalDB)
- Visual Studio 2022 or later (optional)
- EF Core tool for the terminal: `dotnet tool install --global dotnet-ef`

### Steps

1. **Get the code**
   ```
   when creating new project select "Clone a repository" https://github.com/Goskoo/ASP-NET-Project-Advanced
   ```


2. **Create the database.** This repository does not contain migration files, so create the first migration and then apply it. **Run both commands, in this order, before starting the application:**
   - Visual Studio, Package Manager Console:
     ```
     Add-Migration InitialCreate
     Update-Database
     ```

3. **Run the application**
   - Visual Studio: press **F5**

### Configuration

- No API keys or secrets are required.
- The database uses Windows authentication, so no SQL username or password is needed.
- The demo administrator comes from `appsettings.json` (see below).

## Demo Accounts

| Role | Email | Password |
| --- | --- | --- |
| Administrator | `admin@minerals.local` | `Adminpassword123!` |

These are demo credentials for local testing only. Regular users can register from the Register page and receive the `User` role automatically.

## Author

Georgi Dimitrov
