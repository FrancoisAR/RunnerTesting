# Sol06-Mixed-Services

**Combo under test:** a net48-legacy Windows Service and a net8 Worker Service sitting side by
side in one solution, each with its own independent class library (no cross-framework project
reference, unlike [Sol05](../Sol05-Mixed-SharedContracts)) — plus NUnit test coverage for both.

## Structure

```
Sol06-Mixed-Services/
├── Backend/
│   ├── Legacy.Common/          class library, net48, legacy csproj
│   └── Modern.Common/          class library, net8.0, SDK-style csproj
├── Middleware/
│   ├── Legacy.WinService/      System.ServiceProcess Windows Service, net48, legacy csproj -> Legacy.Common
│   └── Modern.Worker/          Worker Service (BackgroundService), net8.0 -> Modern.Common
└── Tests/
    ├── Legacy.Tests.NUnit/     NUnit, net48, SDK-style csproj -> Legacy.Common
    └── Modern.Tests.NUnit/     NUnit, net8.0 -> Modern.Common
```

## Project reference graph

`Legacy.WinService` → `Legacy.Common`
`Modern.Worker` → `Modern.Common`
`Legacy.Tests.NUnit` → `Legacy.Common`
`Modern.Tests.NUnit` → `Modern.Common`

## Build notes

- The entire solution builds with plain `dotnet build Sol06-Mixed-Services.sln` — no full
  MSBuild/Visual Studio required. Unlike the WebAPI2/MVC5 projects elsewhere in this repo, a
  classic Windows Service has no `System.Web`/IIS dependency and no third-party NuGet packages,
  so there's nothing that requires the ASP.NET/web workload or a packages.config restore step.
- `Legacy.Tests.NUnit` references the non-SDK-style `Legacy.Common` project via a hand-written
  `<ProjectReference>` (rather than `dotnet add reference`) — the dotnet CLI's reference-compat
  check can't read the target framework off a legacy csproj and refuses the add, even though the
  resulting build works fine.
