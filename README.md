# TranspoLink

A modular .NET solution for traffic and transport management.

## Setup

1. Clone the repo
2. Update `appsettings.Development.json` with your local DB connection string
3. Run migrations per module:
   ```
   dotnet ef database update --project src/TranspoLink.Modules.Identity
   ```
4. Run the API:
   ```
   dotnet run --project src/TranspoLink.Api
   ```

## Docker

```
docker-compose up --build
```
