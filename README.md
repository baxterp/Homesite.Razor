# Homesite.Razor

A personal portfolio website and lightweight content management system built with ASP.NET Core Razor Pages. The public site presents portfolio, services, news, and contact information; authenticated administrators can update site content through the management area.

## Features

- Responsive portfolio homepage with editable sections for the hero, about, services, custom CMS, published work, testimonials, and location.
- Admin area for managing site content and settings.
- First-time administrator setup, cookie-based sign-in, and authorization for admin pages.
- News widgets for technology, cryptocurrency, Formula 1, and UK news.
- Optional AI chat assistant integration.
- Image processing with ImageMagick.

## Requirements

- .NET 10 SDK
- API credentials for integrations you intend to use (OpenAI and RapidAPI)

## Run locally

1. Clone the repository and open `Homesite.Razor.slnx` in Visual Studio, or open a terminal in the repository directory.
2. Configure secrets and any integration settings as described below.
3. Restore and run the application:

   ```powershell
   dotnet restore
   dotnet run --project .\Homesite.Razor.csproj
   ```

4. Open the local URL printed by `dotnet run`.
5. On a fresh setup, visit `/Auth/Setup` to create the initial administrator account, then sign in at `/Auth/Login`. The admin area is available at `/Admin`.

## Configuration and secrets

The app uses the standard ASP.NET Core configuration system. Keep credentials out of committed settings files. Supply integration keys through .NET User Secrets for local development or environment variables in deployment. For example:

```powershell
dotnet user-secrets init --project .\Homesite.Razor.csproj
dotnet user-secrets set "OpenAI:ApiKey" "your-openai-api-key" --project .\Homesite.Razor.csproj
dotnet user-secrets set "RapidApi:ApiKey" "your-rapidapi-api-key" --project .\Homesite.Razor.csproj
```

Equivalent environment variable names are `OpenAI__ApiKey` and `RapidApi__ApiKey`. Configure only the services you use. Never commit API keys or other secrets.

## Project layout

- `Pages/Frontend/` — public portfolio pages.
- `Pages/Backend/` — administrator content and settings pages.
- `Pages/Auth/` — sign-in, sign-out, access-denied, and initial setup pages.
- `Models/`, `Helpers/`, and `Services/` — content models, persistence helpers, and application services.
- `NewsClients/` — news provider integrations.
- `wwwroot/` — static assets and frontend styles/scripts.
- `TextFiles/` — application-provided text content and instructions.

## Build

```powershell
dotnet build .\Homesite.Razor.csproj
```