\# FailSafe WeatherMonitor



Konsolapp i C# som samlar in väderdata till en SQL Server-databas med Entity Framework Core.



\## Kom igång



1\. Öppna `FailSafeWeatherMonitor.slnx` i Visual Studio.

2\. Anslutningssträngen finns i `appsettings.json` och pekar på `(localdb)\\MSSQLLocalDB`.

3\. Kör `Update-Database` i Package Manager Console.

4\. Starta programmet.



\## Funktioner



\- \*\*Importera från fil\*\* – läser `weatherdata.csv`, sparar giltiga rader och skriver felaktiga rader till `bad\_data.log`.

\- \*\*Hämta live-data\*\* – hämtar aktuell temperatur och luftfuktighet i Göteborg från Open-Meteo.

\- \*\*Visa statistik\*\* – visar stationer, mätningar och högsta, lägsta och genomsnittlig temperatur.



\## Struktur



\- `Models/` – datamodellen och API-svaret

\- `Data/` – DbContext

\- `Services/` – databas, filimport, API och statistik

\- `Migrations/` – EF Core-migrationer



\## Teknik



\- .NET 10 och EF Core 10. Projektet använder .NET 10 eftersom EF Core 11 kräver .NET 11, som fortfarande är en förhandsversion i Visual Studio.

\- Spectre.Console för menyer och tabeller.



\## Säkerhet



`System.Security.Cryptography.Pkcs` och `System.Security.Cryptography.Xml` är uppdaterade till 10.0.15 för att åtgärda kända sårbarheter i de versioner som EF Core drar in.

