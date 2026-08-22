# Sol02-NetFx48-SdkStyle

**Combo under test:** pure .NET Framework 4.8, but every project uses the modern SDK-style csproj
format (`<Project Sdk="Microsoft.NET.Sdk">`, `TargetFramework=net48`, PackageReference). This is
the contrast case to [Sol01](../Sol01-NetFx48-Legacy) — same target framework, different project
file format, so a runner/build script that special-cases "old .NET Framework = old csproj" will
get this one wrong.

## Structure

```
Sol02-NetFx48-SdkStyle/
├── Backend/
│   ├── Modern.Core/       class library, net48, SDK-style csproj
│   ├── Modern.Utils/      class library, net48, SDK-style csproj -> Modern.Core
│   └── Modern.WebApi/     OWIN self-hosted Web API 2, net48, SDK-style csproj, PackageReference -> Modern.Core
├── Middleware/
│   └── Modern.Worker/     console app using Microsoft.Extensions.Hosting (generic host + BackgroundService), net48, SDK-style -> Modern.Utils
└── Tests/
    └── Modern.Tests/      xUnit, net48, SDK-style csproj -> Modern.Core, Modern.Utils
```

## Project reference graph

`Modern.Utils` → `Modern.Core`
`Modern.WebApi` → `Modern.Core`
`Modern.Worker` → `Modern.Utils`
`Modern.Tests` → `Modern.Core`, `Modern.Utils`

## Build notes

- Everything here builds with plain `dotnet build` — no full MSBuild/Visual Studio required, and
  no separate NuGet restore folder to manage, because PackageReference works normally once the
  project is SDK-style (even while targeting net48).
- `Modern.WebApi` deliberately avoids `System.Web`/IIS: it hosts ASP.NET Web API 2 in-process via
  OWIN self-hosting (`Microsoft.AspNet.WebApi.OwinSelfHost`), which is itself a useful "legacy web
  stack without the legacy web *tooling* requirement" combination to test.
