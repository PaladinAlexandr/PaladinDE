# PaladinDE

WPF desktop application (.NET 8) for product catalog management with SQL Server (Entity Framework Core).

## Requirements

- .NET 8 SDK
- SQL Server with database `V1` (Windows authentication, `localhost`)

## Build

```bash
dotnet build PaladinDE.sln
```

## Run

```bash
dotnet run --project PaladinDE/PaladinDE.csproj
```

Connection string is configured in `PaladinDE/V1Context.cs`.
