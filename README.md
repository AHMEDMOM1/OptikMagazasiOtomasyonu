# Optical Store Management

A Windows Forms application for customers, prescriptions, products, stock and sales, using DevExpress, Entity Framework Core and SQLite.

## Requirements

- Windows 10/11 and the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- DevExpress WinForms. NuGet restores the required packages. Environments without an activated license show evaluation warnings `DX1000`/`DX1001`; redistribution requires a valid DevExpress license.

## Run

From the repository root in PowerShell:

```powershell
dotnet restore OptikMagazasiOtomasyonu.sln
dotnet build OptikMagazasiOtomasyonu.sln --configuration Release
dotnet run --project OptikOtomasyonu/OptikOtomasyonu.csproj --configuration Release --no-build
```

The first launch creates `optik_magaza.db` in the working directory and adds two sample customers, one prescription, three products and one sample sale. Later launches reuse existing data. Always use the same working directory to access the same database. Database files and local settings are excluded from Git.

## Optional AI configuration

Prescription advice works offline without an API key. To configure an online provider, run this command from the repository root:

```powershell
Copy-Item OptikOtomasyonu/appsettings.example.json appsettings.local.json
```

The root JSON fields are `GeminiApiKey`, `AiApiKey`, `AiBaseUrl` and `AiModelName`. The `GEMINI_API_KEY`, `NVIDIA_API_KEY` and `FREELLMAPI_API_KEY` environment variables take precedence over file-based keys. Empty keys skip network calls. If the primary provider fails, the service tries Gemini and then local prescription advice.

## Tests

```powershell
dotnet test OptikMagazasiOtomasyonu.sln --configuration Release --logger "trx;LogFileName=tests.trx" --blame-hang-timeout 2m
dotnet list OptikMagazasiOtomasyonu.sln package --vulnerable --include-transitive
```

The 17 tests cover real SQLite persistence, sales and stock consistency, tax and discount calculations, prescription relationships, stale stock, AI behavior through mock HTTP, and Windows Forms rendering. The UI smoke test requires a Windows desktop session. Tests do not call live AI services or change the user's database.

GitHub Actions builds the actual solution and saves test results as artifacts. See [REVIEW_REPORT.md](REVIEW_REPORT.md) for findings, validation and remaining limitations.
