# Sol09-FullStack-Everything

**Combo under test:** the kitchen sink. Every project type in this repo's brief, mixed net48
legacy and net8 modern side by side, in one solution — the worst case for a runner/build script
to get right, and the best stress test of the whole matrix at once.

## Structure

```
Sol09-FullStack-Everything/
├── Backend/
│   ├── Core.Legacy/              class library, net48, SDK-style csproj
│   ├── Core.Modern/              class library, net8.0
│   ├── WebApi.Legacy/            ASP.NET Web API 2, net48, legacy csproj, System.Web + IIS, packages.config -> Core.Legacy
│   └── WebApi.Modern/            ASP.NET Core Web API, net8.0 -> Core.Modern
├── Middleware/
│   ├── WindowsService.Legacy/    System.ServiceProcess Windows Service, net48, legacy csproj -> Core.Legacy
│   └── Worker.Modern/            Worker Service (BackgroundService), net8.0 -> Core.Modern
├── Frontend/
│   ├── BlazorApp/                Blazor Web App (Server interactivity), net8.0 -> Core.Modern
│   └── react-app/                React + TypeScript app (Vite 5), npm — standalone, not part of the .sln
└── Tests/
    ├── Tests.xUnit/              xUnit, net8.0 -> Core.Modern
    └── Tests.NUnit/              NUnit, net48, SDK-style csproj -> Core.Legacy
```

## Project reference graph

`WebApi.Legacy` → `Core.Legacy`
`WindowsService.Legacy` → `Core.Legacy`
`Tests.NUnit` → `Core.Legacy`
`WebApi.Modern` → `Core.Modern`
`Worker.Modern` → `Core.Modern`
`BlazorApp` → `Core.Modern`
`Tests.xUnit` → `Core.Modern`

`react-app` calls `WebApi.Modern` over HTTP; it's a separate npm project and not in the `.sln`.

## Build notes

- `dotnet build Sol09-FullStack-Everything.sln` builds 8 of the 9 MSBuild projects (everything
  except `WebApi.Legacy`) with just the .NET SDK.
- `WebApi.Legacy` needs a NuGet restore into `packages\` (packages.config) plus full `MSBuild.exe`
  with the ASP.NET/web development workload — see [Sol01's README](../Sol01-NetFx48-Legacy/README.md).
- React: `cd Frontend/react-app && npm ci && npm run build`.
- **Naming gotcha worth knowing about:** the worker project here is named `Worker.Modern` (not
  just `Worker`) specifically because a project/namespace named `Worker` containing a class also
  named `Worker` is ambiguous to the C# compiler ("`Worker` is a namespace but is used like a
  type") when that class is referenced unqualified from top-level statements — the class had to be
  renamed to `TickWorker` to resolve it. Naming a project so its root namespace's first segment
  matches one of its own class names is a real footgun worth testing for.
