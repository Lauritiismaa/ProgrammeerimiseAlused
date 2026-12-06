# 02 – ASP.NET Core Razor Pages

Microsoft Learn: https://learn.microsoft.com/en-us/aspnet/core/tutorials/razor-pages/?view=aspnetcore-11.0

Lauri Tiismaa – .NET 11 ülesannete haldamise rakendus. Tutvustab Razor Page'i ja PageModeli paarisfaile, vormide töötlemist ning EF Core SQLite andmebaasi.

## Käivitamine
Vajalik .NET 11 SDK.

```sh
dotnet restore ASP.NET-Core/02-RazorPages/RazorTasks.csproj
dotnet run --project ASP.NET-Core/02-RazorPages
```

Ava terminalis kuvatud kohalik aadress.

## Funktsioonid
- Ülesannete nimekiri, lisamine, muutmine, detailid ja kustutamine.
- Ülesande kirjeldus, tähtaeg ja tehtud/pooleli olek.
- EF Core + SQLite ning näidisandmed.

## Koodi lugemine
- Pages/Index.cshtml ja Index.cshtml.cs – Razor-vaade ja PageModel.
- Models/TaskItem.cs – andmemudel.
- Data/TaskContext.cs – andmebaasikontekst.
- Program.cs – teenuste ja marsruutide seadistamine.

Iga lehekülje .cshtml-fail sisaldab kasutajaliidest ning .cshtml.cs-fail C# sündmuste käsitlemist.