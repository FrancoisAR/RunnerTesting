# RunnerTesting

A grab-bag of 10 Visual Studio solutions used to test how GitHub Actions runners handle different
project-type and .NET-version combinations — pure .NET Framework 4.8, pure .NET 8/10, and every
mix in between, in both legacy (non-SDK-style) and modern (SDK-style) MSBuild project formats.

Each solution folder is self-contained (its own `.sln`, its own `README.md`) and maps to one
`.github/workflows/*.yml` pinned to whatever runner image that combination actually needs.

## Building everything locally

```powershell
./build-all.ps1                  # dotnet build every solution, Debug config
./build-all.ps1 -Configuration Release
./build-all.ps1 -FullMSBuild     # also attempt the legacy IIS web projects via nuget restore + full MSBuild.exe
```

Without `-FullMSBuild`, Sol01, Sol05, Sol07, and Sol09 each report `FAILED (expected)` — every
project in them builds except their one genuine IIS-hosted ASP.NET (System.Web) project, which
needs a packages.config restore plus full MSBuild.exe with the ASP.NET/web development workload
(see the caveat section below). `-FullMSBuild` attempts that too, if `nuget.exe` and a Visual
Studio/Build Tools install with that workload are discoverable on the machine.

## Folder convention

Every solution follows the same layout:

```
SolNN-Name/
├── SolNN-Name.sln
├── README.md
├── Backend/       class libraries, WebAPIs
├── Frontend/       React apps, ASP.NET/Blazor websites
├── Middleware/     Worker Services, Windows Services
└── Tests/          xUnit / NUnit / MSTest projects
(not every solution uses every folder — only what's relevant to that combo)
```

## The 10 solutions

| # | Solution | Frameworks | Project style | What it's testing | Workflow runner |
|---|----------|-----------|----------------|--------------------|------------------|
| 1 | [Sol01-NetFx48-Legacy](Sol01-NetFx48-Legacy) | net48 only | legacy (non-SDK) | fully old-school MSBuild: class libs, WebAPI 2 (System.Web/IIS), Windows Service | `windows-2022` |
| 2 | [Sol02-NetFx48-SdkStyle](Sol02-NetFx48-SdkStyle) | net48 only | SDK-style | old TFM, modern csproj + PackageReference; OWIN self-hosted WebAPI, generic-host worker | `windows-latest` |
| 3 | [Sol03-Net8-Modern](Sol03-Net8-Modern) | net8.0 only | SDK-style | fully modern, cross-platform baseline | `ubuntu` / `windows` / `macos` matrix |
| 4 | [Sol04-Net10-Blazor](Sol04-Net10-Blazor) | net10.0 only | SDK-style | newest TFM + Blazor Web App | `ubuntu` / `windows` matrix |
| 5 | [Sol05-Mixed-SharedContracts](Sol05-Mixed-SharedContracts) | net48 + net8.0 | mixed | one multi-targeted library consumed by both a legacy and a modern WebAPI | `windows-2022` |
| 6 | [Sol06-Mixed-Services](Sol06-Mixed-Services) | net48 + net8.0 | mixed | legacy Windows Service next to a modern Worker Service, independent libs | `windows-latest` |
| 7 | [Sol07-AspNet-ClassicWebsite](Sol07-AspNet-ClassicWebsite) | net48 only | legacy (non-SDK) | classic ASP.NET MVC 5 website (System.Web/IIS, Razor views) | `windows-2022` |
| 8 | [Sol08-AspNetCore-RazorReact](Sol08-AspNetCore-RazorReact) | net8.0 + npm | SDK-style | ASP.NET Core Razor Pages + standalone React/TypeScript frontend | `ubuntu-latest` (2 jobs) |
| 9 | [Sol09-FullStack-Everything](Sol09-FullStack-Everything) | net48 + net8.0 + npm | mixed | every project type in this repo, all at once | `windows-2022` + `ubuntu-latest` |
| 10 | [Sol10-Net10-TestMatrix](Sol10-Net10-TestMatrix) | net48 + net10.0 | mixed | one multi-targeted library, all three test frameworks (xUnit/NUnit/MSTest) | `windows-latest` |

## Project-type coverage

| Project type | Solutions |
|---|---|
| Class library (with internal deps) | all 10 |
| WebAPI | 1, 2, 3, 4, 5, 7\*, 8, 9, 10 |
| Worker Service / Windows Service | 1, 2, 3, 6, 9 |
| Unit tests (xUnit / NUnit / MSTest) | all 10 — xUnit: 3, 5, 8, 9, 10 · NUnit: 1, 6, 9, 10 · MSTest: 4, 7, 10 |
| React | 8, 9 |
| ASP.NET website (classic MVC 5 / Razor Pages) | 7 (classic), 8 (Razor Pages) |
| Blazor | 4, 9 |

\* Sol07's `Website` project is the ASP.NET *website*, not a WebAPI — see its own README.

## The legacy-web caveat (reused across Sol01, 05, 07, 09)

Any project that's a genuine IIS-hosted ASP.NET Web API 2 / MVC 5 app (`System.Web`, `Global.asax`,
`Web.config`, **packages.config** — not PackageReference, which doesn't flow into compiled
references on non-SDK-style csproj) needs two things a plain `dotnet build` doesn't provide:

1. A NuGet restore into a `packages\` folder — `nuget restore <sln>` (the folder is gitignored,
   so it doesn't exist until restored).
2. Full `MSBuild.exe` from a Visual Studio / Build Tools install with the **ASP.NET and web
   development** workload (`Microsoft.VisualStudio.Workload.NetWeb`), because these projects
   import `$(VSToolsPath)\WebApplications\Microsoft.WebApplication.targets`.

Locally that means these specific projects (`Legacy.WebApi`, `WebApi.Legacy`, `Website`) won't
build with a bare `dotnet build` unless you've restored NuGet packages and are invoking full
MSBuild with that workload installed — that's expected, not broken. Their workflows are pinned to
`windows-2022` specifically (rather than `windows-latest`) so the workload is guaranteed present,
since `windows-latest` is scheduled to move off Visual Studio 2022 to a newer image during 2026.

## Other things worth knowing before you dig in

- **Multi-targeted shared libraries** (`Contracts` in Sol05, `SharedLib` in Sol10) target both
  net48 and a modern TFM from a single SDK-style csproj. Non-SDK-style *consumers* of these
  (`WebApi.Legacy`) resolve the correct TFM slice automatically via `ProjectReference` — but the
  shared library needs to have already been restored/built at least once for both TFMs before a
  consumer builds in isolation, or MSBuild can't find that TFM's `project.assets.json` entry.
- **Cross-style project references** (a modern SDK-style test project referencing an old
  non-SDK-style class library, e.g. `Legacy.Tests` → `Legacy.Core`) can't be added with
  `dotnet add reference` — the CLI's compatibility check can't read a target framework off a
  legacy csproj and refuses. The `<ProjectReference>` element was added by hand instead; the
  resulting build works fine either way.
- **Naming collision**: in Sol09, a project named `Worker.Modern` containing a class also named
  `Worker` fails to compile ("`Worker` is a namespace but is used like a type") when referenced
  unqualified from top-level statements, because `Worker` is also a reachable namespace segment.
  Renamed to `TickWorker` there. Worth remembering if a generated/templated project's name and its
  main class name are ever the same word.
