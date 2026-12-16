# OPTIKA Local Demo

## Launch the prepared demo

On the development machine, double-click `C:\Users\kat20\OptikDemo\Start Demo.cmd` or the **Optik Store Demo** desktop shortcut. The Windows x64 demo includes its .NET runtime; Visual Studio is not required.

The overview shows customer, prescription and product counts, total revenue, recent sales, inventory health and store insights. Use the left navigation or quick actions to open a workspace. Close that window to return to the refreshed overview.

## Suggested walkthrough

1. Open **Customers** to search profiles and review contact details.
2. Open **Products and inventory** and note an available product's stock quantity.
3. Open **Sales**, choose a customer, select a product, add it to the cart and complete payment.
4. Return to **Products and inventory** to verify the reduced stock quantity.
5. Open **Reports** to review revenue, category stock and the latest sale.
6. Open **Prescriptions** or **AI assistant** to request lens/frame advice. Prescription advice works without an API key; online store questions require provider configuration.

Fresh databases receive two sample customers, one prescription, three products and one sale. The prepared demo stores changes in `C:\Users\kat20\OptikDemo\optik_magaza.db`, outside the source checkout. Existing data survives restarts and republishing. Do not delete that file unless you intend to remove its records.

## Build another local demo

Run from the repository root on Windows with the .NET 8 SDK:

```powershell
dotnet publish OptikOtomasyonu/OptikOtomasyonu.csproj --configuration Release --runtime win-x64 --self-contained true --output "$HOME\OptikDemo\app"
```

Save the following as `Start Demo.cmd` in the parent `OptikDemo` folder:

```batch
@echo off
cd /d "%~dp0"
start "" "%~dp0app\OptikOtomasyonu.exe"
```

Close running demo windows before republishing. Launch using this script to keep the database in the same working directory. See [README.md](README.md) for optional AI settings.

## Preview

![Overview](docs/images/optika-dashboard.png)

![Reports](docs/images/optika-reports.png)

## Licensing and advice

DevExpress evaluation notices may appear in the development environment. A valid DevExpress license is required before redistributing this build; the prepared files are for local development review, not a public release. Assistant recommendations are general guidance, not clinical prescriptions; confirm lens selection and fitting with an eye-care professional.
