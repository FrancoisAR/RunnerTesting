<#
.SYNOPSIS
    Builds every SolNN-* solution in this repo locally and prints a pass/fail summary.

.DESCRIPTION
    Runs `dotnet build` against each solution's .sln in turn. This mirrors what a runner
    without the Visual Studio "ASP.NET and web development" workload can do: everything
    builds except the genuine IIS-hosted ASP.NET (System.Web) projects in Sol01, Sol05,
    Sol07, and Sol09, which need a packages.config NuGet restore plus full MSBuild.exe with
    that workload installed (see README.md). Those four are expected to report a failure
    here unless you pass -FullMSBuild on a machine that has the workload.

.PARAMETER Configuration
    Build configuration to use (default: Debug).

.PARAMETER FullMSBuild
    Also attempt a full restore+build of the legacy IIS web projects (Sol01/05/07/09) via
    nuget.exe restore + full MSBuild.exe, instead of leaving them to their expected
    dotnet-build failure. Requires nuget.exe and a Visual Studio/Build Tools install with
    the ASP.NET and web development workload on PATH/discoverable via vswhere.

.EXAMPLE
    ./build-all.ps1
    ./build-all.ps1 -Configuration Release
    ./build-all.ps1 -FullMSBuild
#>
param(
    [string]$Configuration = "Debug",
    [switch]$FullMSBuild
)

$ErrorActionPreference = "Continue"
$root = $PSScriptRoot

$legacyWebSolutions = @(
    "Sol01-NetFx48-Legacy",
    "Sol05-Mixed-SharedContracts",
    "Sol07-AspNet-ClassicWebsite",
    "Sol09-FullStack-Everything"
)

function Find-MSBuild {
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (-not (Test-Path $vswhere)) { return $null }
    $vsPath = & $vswhere -latest -prerelease -products * -requires Microsoft.Component.MSBuild -property installationPath 2>$null
    if (-not $vsPath) { return $null }
    $candidate = Join-Path $vsPath "MSBuild\Current\Bin\amd64\MSBuild.exe"
    if (Test-Path $candidate) { return $candidate }
    return $null
}

$msbuild = $null
$nuget = $null
if ($FullMSBuild) {
    $msbuild = Find-MSBuild
    $nugetCmd = Get-Command nuget -ErrorAction SilentlyContinue
    if ($nugetCmd) { $nuget = $nugetCmd.Source }
    if (-not $msbuild) { Write-Warning "MSBuild.exe not found via vswhere; -FullMSBuild will fall back to dotnet build for legacy web solutions." }
    if (-not $nuget) { Write-Warning "nuget.exe not found on PATH; packages.config projects will not be restored." }
}

$solutions = Get-ChildItem -Path $root -Directory -Filter "Sol*" | Sort-Object Name
$results = New-Object System.Collections.Generic.List[object]

foreach ($sol in $solutions) {
    $slnFile = Get-ChildItem -Path $sol.FullName -Filter "*.sln" -File | Select-Object -First 1
    if (-not $slnFile) { continue }

    Write-Host ""
    Write-Host "==================== $($sol.Name) ====================" -ForegroundColor Cyan

    Push-Location $sol.FullName
    try {
        $useFullBuild = $FullMSBuild -and $msbuild -and ($legacyWebSolutions -contains $sol.Name)

        if ($useFullBuild) {
            if ($nuget) {
                Write-Host "Restoring packages.config packages..."
                & $nuget restore $slnFile.Name | Out-Null
            }
            & $msbuild $slnFile.Name "/t:Restore" "/p:Configuration=$Configuration" /nologo /v:minimal | Out-Null
            & $msbuild $slnFile.Name "/p:Configuration=$Configuration" /m /nologo /v:minimal
            $exitCode = $LASTEXITCODE
        } else {
            dotnet build $slnFile.Name --configuration $Configuration --nologo -v minimal
            $exitCode = $LASTEXITCODE
        }

        $expected = ($legacyWebSolutions -contains $sol.Name) -and ($exitCode -ne 0) -and -not $useFullBuild
        $results.Add([pscustomobject]@{
            Solution = $sol.Name
            Status   = if ($exitCode -eq 0) { "OK" } elseif ($expected) { "FAILED (expected)" } else { "FAILED" }
        })
    } finally {
        Pop-Location
    }
}

Write-Host ""
Write-Host "==================== Summary ====================" -ForegroundColor Cyan
$results | Format-Table -AutoSize

$unexpectedFailures = $results | Where-Object { $_.Status -eq "FAILED" }

if (-not $FullMSBuild) {
    Write-Host ""
    Write-Host "Note: Sol01, Sol05, Sol07, and Sol09 each contain one genuine IIS-hosted ASP.NET" -ForegroundColor Yellow
    Write-Host "(System.Web) project that needs a packages.config NuGet restore plus full MSBuild.exe" -ForegroundColor Yellow
    Write-Host "with the 'ASP.NET and web development' workload. 'FAILED (expected)' there is normal" -ForegroundColor Yellow
    Write-Host "on a machine without that workload -- see README.md. Re-run with -FullMSBuild to" -ForegroundColor Yellow
    Write-Host "attempt a full local build of those too if you have the workload installed." -ForegroundColor Yellow
}

if ($unexpectedFailures) {
    exit 1
}
exit 0
