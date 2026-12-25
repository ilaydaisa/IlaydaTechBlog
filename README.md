# Ilayda Tech Blog

A personal blog application built with ASP.NET Core MVC. Visitors read posts, and an admin can add, edit and delete posts from an admin panel.

## Features

- Post listing and detail pages
- Admin panel to add, edit and delete posts
- Session-based admin login (30-minute timeout) with a hashed password
- CSRF protection on forms and server-side validation
- EF Core migrations applied automatically at startup

## Technologies

C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQLite, Bootstrap

## Getting started

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/ilaydaisa/IlaydaTechBlog.git
cd IlaydaTechBlog
dotnet run --launch-profile http
```

The app opens at http://localhost:5079. The admin panel is at `/Admin/Login`.

### Admin account

Admin credentials are not kept in the repository. Until they are configured, the panel is closed to login.

First, generate the hash of your password:

```bash
dotnet run -- hash-password
```

Save the resulting hash together with a username:

```bash
dotnet user-secrets set "Admin:Username" "your-username"
dotnet user-secrets set "Admin:PasswordHash" "generated-hash"
```

On a server, the same values are provided through the `Admin__Username` and `Admin__PasswordHash` environment variables.

## Project structure

```text
Controllers/   Page, post and admin controllers
Data/          EF Core DbContext
Migrations/    Database migrations
Models/        Post and login models
Views/         Razor pages
wwwroot/       CSS, JavaScript and libraries
```

## Known limitations

This is a learning project. It supports a single admin account and does not rate-limit login attempts.
