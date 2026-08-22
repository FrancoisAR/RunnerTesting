# Sol03-Net8-Modern

**Combo under test:** pure .NET 8, fully modern SDK-style. The baseline "everything should just
work" solution — cross-platform runner friendly, no legacy tooling dependencies at all.

## Structure

```
Sol03-Net8-Modern/
├── Backend/
│   ├── Core8/          class library, net8.0
│   ├── Data8/          class library, net8.0 -> Core8
│   └── WebApi8/        ASP.NET Core Web API (controllers), net8.0 -> Core8, Data8
├── Middleware/
│   └── Worker8/        Worker Service (BackgroundService), net8.0 -> Data8
└── Tests/
    └── Tests8.xUnit/    xUnit, net8.0 -> Core8, Data8
```

## Project reference graph

`Data8` → `Core8`
`WebApi8` → `Core8`, `Data8`
`Worker8` → `Data8`
`Tests8.xUnit` → `Core8`, `Data8`

## Build notes

- `dotnet build Sol03-Net8-Modern.sln` (or `dotnet test`) — builds and runs on any OS/runner with
  the .NET 8 SDK installed. No Windows-only requirements.
