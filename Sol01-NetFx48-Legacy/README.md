# Sol01-NetFx48-Legacy

**Combo under test:** pure .NET Framework 4.8, fully legacy (non-SDK-style) MSBuild project format throughout.

This is the "as old as it gets" baseline: every project uses the classic `ToolsVersion="15.0"` csproj
header with explicit `<Reference>`/`<Compile>` item groups, rather than the modern SDK-style
(`<Project Sdk="...">`) format. It exists to verify that a GitHub runner can build genuinely
old-school .NET Framework code with full MSBuild.

## Structure

```
Sol01-NetFx48-Legacy/
├── Backend/
│   ├── Legacy.Core/            class library, net48, legacy csproj
│   ├── Legacy.Data/             class library, net48, legacy csproj -> Legacy.Core
│   └── Legacy.WebApi/           ASP.NET Web API 2, net48, legacy csproj, System.Web + IIS, packages.config
├── Middleware/
│   └── Legacy.WindowsService/  System.ServiceProcess Windows Service, net48, legacy csproj -> Legacy.Core
└── Tests/
    └── Legacy.Tests/            MSTest, net48, SDK-style csproj -> Legacy.Core, Legacy.Data
```

## Project reference graph

`Legacy.Data` → `Legacy.Core`
`Legacy.WebApi` → `Legacy.Core`, `Legacy.Data`
`Legacy.WindowsService` → `Legacy.Core`
`Legacy.Tests` → `Legacy.Core`, `Legacy.Data`

## Build notes

- `Legacy.Core`, `Legacy.Data`, `Legacy.WindowsService`, and `Legacy.Tests` build with either
  `dotnet build` or full `MSBuild.exe` (the .NET SDK's bundled MSBuild toolset handles old-style
  csproj files fine for plain class libraries/console-style outputs).
- `Legacy.WebApi` is a genuine IIS-hosted ASP.NET Web API 2 project (`System.Web`, `Global.asax`,
  `Web.config`) using **packages.config** (not PackageReference — PackageReference does not flow
  into compiled references on non-SDK-style projects without the SDK's own targets, which is one
  of the exact gotchas this repo exists to surface). Building it requires:
  1. NuGet package restore into a `packages\` folder (`nuget restore Sol01-NetFx48-Legacy.sln`, or
     an equivalent restore step in CI) — this folder is gitignored, so it does not exist until restored.
  2. Full `MSBuild.exe` from a Visual Studio install/Build Tools with the **ASP.NET and web
     development** workload (`Microsoft.VisualStudio.Workload.NetWeb`), because the project imports
     `$(VSToolsPath)\WebApplications\Microsoft.WebApplication.targets`. `dotnet build` alone cannot
     build this project.
  - On GitHub-hosted runners this means pinning to an image that carries that workload (see the
    root README and `.github/workflows/sol01-netfx48-legacy.yml`).
