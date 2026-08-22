# Sol07-AspNet-ClassicWebsite

**Combo under test:** a classic ASP.NET MVC 5 website (`System.Web`, Razor views, IIS-hosted) —
the "ASP.NET website" project type in its most old-school form, contrasted with the modern
ASP.NET Core Razor Pages site in [Sol08](../Sol08-AspNetCore-RazorReact).

## Structure

```
Sol07-AspNet-ClassicWebsite/
├── Backend/
│   └── Website.Services/   class library, net48, SDK-style csproj
├── Frontend/
│   └── Website/            ASP.NET MVC 5 website, net48, legacy csproj, System.Web + IIS, packages.config -> Website.Services
└── Tests/
    └── Website.Tests/      MSTest, net48, SDK-style csproj -> Website.Services
```

## Project reference graph

`Website` → `Website.Services`
`Website.Tests` → `Website.Services`

## Build notes

- `Website.Services` and `Website.Tests` build with plain `dotnet build`.
- `Website` is a genuine IIS-hosted ASP.NET MVC 5 project (`Global.asax`, `Web.config`,
  `Views\Web.config` for the Razor view engine) using **packages.config**
  (`Microsoft.AspNet.Mvc`, `Microsoft.AspNet.Razor`, `Microsoft.AspNet.WebPages`,
  `Microsoft.Web.Infrastructure`). Building it needs the same two things as every legacy web
  project here: a NuGet restore into `packages\`, and full `MSBuild.exe` with the ASP.NET/web
  development workload — see [Sol01's README](../Sol01-NetFx48-Legacy/README.md) for details.
- Note: with `MvcBuildViews` left at its default (`false`), `msbuild /t:Build` does **not**
  compile the `.cshtml` views — only the C# code-behind. View compilation errors only surface at
  runtime (or via `msbuild /t:Build /p:MvcBuildViews=true`, which is closer to what an IIS deploy
  would eventually catch).
