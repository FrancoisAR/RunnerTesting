# Sol10-Net10-TestMatrix

**Combo under test:** .NET 10 paired with .NET Framework 4.8 via one multi-targeted shared
library, with all three major .NET test frameworks (xUnit, NUnit, MSTest) represented across the
repo's newest TFM.

## Structure

```
Sol10-Net10-TestMatrix/
├── Backend/
│   ├── SharedLib/            class library, multi-targeted (net48;net10.0), SDK-style csproj
│   └── WebApi10b/            ASP.NET Core minimal API, net10.0 -> SharedLib (net10.0 slice)
└── Tests/
    ├── Tests.xUnit10/        xUnit, net10.0 -> SharedLib (net10.0 slice)
    ├── Tests.NUnit10/        NUnit, net10.0 -> SharedLib (net10.0 slice)
    └── Tests.MSTestFx48/     MSTest, net48, SDK-style csproj -> SharedLib (net48 slice)
```

## Project reference graph

`WebApi10b` → `SharedLib` (net10.0 slice)
`Tests.xUnit10` → `SharedLib` (net10.0 slice)
`Tests.NUnit10` → `SharedLib` (net10.0 slice)
`Tests.MSTestFx48` → `SharedLib` (net48 slice)

## Build notes

- `dotnet build Sol10-Net10-TestMatrix.sln` — every project here is SDK-style, so this is a
  plain, no-workload, no-restore-folder build. Only .NET SDKs (10.0 and, for the net48 slice's
  targeting pack, the .NET Framework 4.8 reference assemblies on the runner) are required.
- Build `SharedLib` (or the whole solution) once before building an individual consumer in
  isolation — MSBuild needs `SharedLib`'s `obj/project.assets.json` to already contain both TFM
  target entries to resolve the cross-targeted project reference.
- Requires a .NET 10 SDK on the runner; use `actions/setup-dotnet` with `dotnet-version: '10.0.x'`
  if the runner image doesn't preinstall it yet.
