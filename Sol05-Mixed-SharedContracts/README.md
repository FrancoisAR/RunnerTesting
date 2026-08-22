# Sol05-Mixed-SharedContracts

**Combo under test:** a single multi-targeted class library (`net48;net8.0`) consumed by *both* a
legacy net48 WebAPI and a modern net8 WebAPI in the same solution. This is the sharpest test of
whether a runner/toolchain can resolve the correct target-framework slice of a shared dependency
across a legacy/modern split — a very common real-world "shared contracts" migration shape.

## Structure

```
Sol05-Mixed-SharedContracts/
├── Backend/
│   ├── Contracts/         class library, multi-targeted (net48;net8.0), SDK-style csproj
│   ├── WebApi.Legacy/     ASP.NET Web API 2, net48, legacy csproj, System.Web + IIS, packages.config -> Contracts (net48 slice)
│   └── WebApi.Modern/     ASP.NET Core Web API, net8.0 -> Contracts (net8.0 slice)
└── Tests/
    └── Contracts.Tests/   xUnit, net8.0 -> Contracts (net8.0 slice)
```

## Project reference graph

`WebApi.Legacy` → `Contracts` (resolves the `net48` TFM slice)
`WebApi.Modern` → `Contracts` (resolves the `net8.0` TFM slice)
`Contracts.Tests` → `Contracts` (resolves the `net8.0` TFM slice)

## Build notes

- `Contracts`, `WebApi.Modern`, and `Contracts.Tests` build with plain `dotnet build`.
- `WebApi.Legacy` needs the same two things as every legacy web project in this repo: a NuGet
  restore into `packages\` (packages.config) and full `MSBuild.exe` with the ASP.NET/web
  development workload — see [Sol01's README](../Sol01-NetFx48-Legacy/README.md) for details.
- Build `Contracts` (or the whole solution) once before building `WebApi.Legacy` in isolation —
  MSBuild needs `Contracts`' `obj/project.assets.json` to already contain a `net48` target entry
  to resolve the cross-targeted project reference.
