# 03 – ASP.NET Core MVC ja Entity Framework Core

Microsoft Learn: https://learn.microsoft.com/en-us/previous-versions/aspnet/core/data/ef-mvc/?view=aspnetcore-9.0

Lauri Tiismaa – .NET 9 õppeprojekt üliõpilaste registri näitel. Näitab MVC arhitektuuri, EF Core'i relatsioonilist andmemudelit, andmebaasiseoseid ja CRUD-toiminguid.

## Käivitamine
Vajalik .NET 9 SDK.

```sh
dotnet restore ASP.NET-Core/03-EFCore-MVC/UniversityMvc.csproj
dotnet run --project ASP.NET-Core/03-EFCore-MVC
```

Ava terminalis kuvatud kohalik aadress.

## Funktsioonid
- Üliõpilaste nimekiri, otsing ja detailvaade.
- Lisamine, muutmine ja kustutamine.
- Osakonna ja üliõpilase seos ning kursustele registreerumised.
- EF Core + SQLite ja algandmed.

## Õppimise järjekord
1. Models – Department, Student ja Enrollment.
2. Data/UniversityContext.cs – DbContext ning seosed.
3. Controllers/StudentsController.cs – päringud ja CRUD.
4. Views/Students – Razor-vaated.
5. Program.cs – teenuste registreerimine.

Versioonimärkus: antud link on varasem EF MVC õpetussari (Microsoft märgib, et seda pole uuendatud ASP.NET Core 3.0-le ja see on kohandatud .NET 5 jaoks). Siin on ülesande põhimõisted teostatud .NET 9 ja EF Core 9 SQLite'iga. Andmebaasi skeemi edasisel muutmisel kasuta migratsioone.