# 01 – ASP.NET Core MVC

Microsoft Learn: https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-mvc-app/start-mvc?view=aspnetcore-11.0&tabs=visual-studio

Lauri Tiismaa – .NET 11 MVC filmikataloog. Näitab Model-View-Controller arhitektuuri, EF Core'i, SQLite'i ning filmide lisamist, vaatamist, muutmist ja kustutamist.

## Käivitamine
Vajalik .NET 11 SDK.

```sh
dotnet restore ASP.NET-Core/01-MVC/MvcMovies.csproj
dotnet run --project ASP.NET-Core/01-MVC
```

Ava terminalis kuvatud kohalik aadress.

## Õppimise järjekord
1. Models/Movie.cs – mudel ja valideerimine.
2. Data/MovieContext.cs – andmebaasikontekst.
3. Controllers/MoviesController.cs – päringud ja CRUD.
4. Views/Movies – Razor-vaated.
5. Program.cs – teenused ja marsruudid.

SQLite andmebaas luuakse esimesel käivitamisel. Õppelahendus kasutab EnsureCreated(); skeemi muutmisel on pärisrakenduses soovitatav kasutada EF Core migratsioone.