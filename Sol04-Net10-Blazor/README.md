# Sol04-Net10-Blazor

**Combo under test:** pure .NET 10, fully modern SDK-style, with a Blazor Web App (interactive
server render mode) as the frontend. Verifies runner behavior on the newest TFM plus the Blazor
build/publish pipeline.

## Structure

```
Sol04-Net10-Blazor/
├── Backend/
│   ├── Core10/            class library, net10.0
│   └── WebApi10/          ASP.NET Core minimal API, net10.0 -> Core10
├── Frontend/
│   └── BlazorApp10/       Blazor Web App (Server interactivity), net10.0 -> Core10
└── Tests/
    └── Tests10.MSTest/    MSTest, net10.0 -> Core10
```

## Project reference graph

`WebApi10` → `Core10`
`BlazorApp10` → `Core10`
`Tests10.MSTest` → `Core10`

## Build notes

- `dotnet build Sol04-Net10-Blazor.sln` — builds on any OS/runner with the .NET 10 SDK installed.
- Requires a .NET 10 SDK on the runner (not just the runtime); GitHub-hosted runner images may need
  `actions/setup-dotnet` with `dotnet-version: '10.0.x'` until .NET 10 ships preinstalled by default.
