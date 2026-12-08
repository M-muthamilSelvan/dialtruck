# DialTruck API

ASP.NET Core 8 Web API starter with EF Core + PostgreSQL.

## Configure local database
Set environment variable `ConnectionStrings__DefaultConnection`, for example:
`Host=localhost;Port=5432;Database=dialtruck_dev;Username=postgres;Password=YOUR_LOCAL_PASSWORD`

Run:
```bash
dotnet restore
dotnet run
```

Swagger: `/swagger` in Development. Health: `GET /api/health`. Services: `GET /api/services`.

Create and apply the first migration after configuring the connection string:
```bash
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef migrations add InitialCreate
dotnet ef database update
```

The first milestone deliberately does not include production authentication, booking writes or payments. Those need proper validation, authorization, database migrations and provider-side verification in subsequent milestones.
