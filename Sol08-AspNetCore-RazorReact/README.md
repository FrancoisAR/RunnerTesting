# Sol08-AspNetCore-RazorReact

**Combo under test:** pure .NET 8 backend/website (ASP.NET Core Razor Pages) paired with a
standalone React + TypeScript frontend (Vite) that talks to a separate WebAPI — i.e. a two
different build toolchains (`dotnet` and `npm`) in one solution folder.

## Structure

```
Sol08-AspNetCore-RazorReact/
├── Backend/
│   ├── Domain8/          class library, net8.0
│   └── WebApi8b/         ASP.NET Core Web API (minimal APIs) + CORS, net8.0 -> Domain8
├── Frontend/
│   ├── RazorSite/        ASP.NET Core Razor Pages website, net8.0 -> Domain8
│   └── react-app/        React + TypeScript app (Vite 5), npm — standalone, not part of the .sln
└── Tests/
    └── Domain8.Tests/    xUnit, net8.0 -> Domain8
```

## Project reference graph

`WebApi8b` → `Domain8`
`RazorSite` → `Domain8`
`Domain8.Tests` → `Domain8`

`react-app` calls `WebApi8b`'s `/api/greet/{name}` endpoint over HTTP — it is a separate npm
project, not an MSBuild project, so it is **not** listed in `Sol08-AspNetCore-RazorReact.sln`
(a `.sln` can't meaningfully host a non-MSBuild project). It lives under `Frontend/` alongside
`RazorSite` because it's frontend code, and is built independently via npm.

## Build notes

- .NET side: `dotnet build Sol08-AspNetCore-RazorReact.sln` — builds on any OS/runner with the
  .NET 8 SDK. No Windows-only requirements.
- React side: `cd Frontend/react-app && npm ci && npm run build` — requires Node.js. Deliberately
  pinned to Vite 5 / React 19 / TypeScript 5.5 (rather than the bleeding-edge rolldown-based Vite
  the `npm create vite` scaffold currently defaults to) because that combination needs Node
  `^20.19 || >=22.12`; pin your runner's `actions/setup-node` version accordingly if you bump it.
