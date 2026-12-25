<#
.SYNOPSIS
  Builds the Electron app and its UiHost from a source tree into one folder (M5SE-T275). tools\deploy.ps1 runs it on
  the clean snapshot it deploys, before the installed copy is touched.
.DESCRIPTION
  The UiHost is published self-contained and goes into resources\backend through the kit's release step, which takes
  the version from Directory.Build.props. npm ci rewrites node_modules, so point -Source at a throwaway copy of the
  repo, not at a checkout someone is working in.
  The UiHost reads Addons and settings.json beside its own exe: the add-on packs are copied there, and whoever installs
  -Out keeps the settings.json the app writes there.
.PARAMETER Source
  The root of the source tree to build.
.PARAMETER Out
  The folder to write the app into; it gets MechWarrior5.SaveEditor.Electron.exe at its top.
#>
param([Parameter(Mandatory)][string]$Source, [Parameter(Mandatory)][string]$Out)
$ErrorActionPreference = 'Stop'
$Source = (Resolve-Path -LiteralPath $Source).Path.TrimEnd('\')
$Out = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Out)
$app = Join-Path $Source 'src\MechWarrior5.SaveEditor.Electron'
$uiHost = Join-Path $Source '.uihost'
# Checked up front: under Continue below, a missing command would leave the last exit code at 0.
if (-not (Get-Command npm.cmd, npx.cmd -ErrorAction SilentlyContinue | Select-Object -Skip 1)) { throw 'Node.js (npm and npx on PATH) is needed to build the Electron app.' }

dotnet publish (Join-Path $Source 'src\MechWarrior5.SaveEditor.UiHost\MechWarrior5.SaveEditor.UiHost.csproj') -c Release -r win-x64 --self-contained true `
    -p:DebugType=None -o $uiHost --nologo -v quiet
if ($LASTEXITCODE -ne 0) { throw "dotnet publish of the UiHost failed ($LASTEXITCODE)" }

Push-Location -LiteralPath $app
try {
    # npm.cmd and npx.cmd, not the .ps1 shims; Continue so their stderr warnings don't end the script.
    & {
        $ErrorActionPreference = 'Continue'
        npm.cmd ci
        if ($LASTEXITCODE -ne 0) { throw "npm ci failed ($LASTEXITCODE)" }
        npx.cmd --no-install mindattic-electron release . --ui-host $uiHost --out $Out
        if ($LASTEXITCODE -ne 0) { throw "mindattic-electron release failed ($LASTEXITCODE)" }
    }
} finally { Pop-Location }

$addons = Join-Path $Source 'addons'
if (Test-Path -LiteralPath $addons) {
    $to = Join-Path $Out 'resources\backend\Addons'
    New-Item -ItemType Directory -Force $to | Out-Null
    Copy-Item (Join-Path $addons '*.json') $to -Force
}
