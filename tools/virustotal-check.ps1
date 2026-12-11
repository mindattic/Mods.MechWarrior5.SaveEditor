<#
.SYNOPSIS
    Looks the release zip (and the exe inside it) up on VirusTotal by SHA-256 before it goes to NexusMods (M5SE-T282).

.DESCRIPTION
    NexusMods quarantines a file that has "a significant number of positives in the VirusTotal scan", so check first.
    This only looks hashes up: it never uploads a file, so nothing is shared that isn't already public. A hash VirusTotal
    hasn't seen yet reports "not known"; to get a verdict for it, upload the zip by hand at https://www.virustotal.com
    (or wait: the GitHub release is public and gets scanned once anyone submits it).

    Needs a VirusTotal API key (a free account's key is enough) in VT_API_KEY or -ApiKey.

.PARAMETER Zip
    The zip to check. Default: dist\MechWarrior5.SaveEditor-<version>.zip for the version in Directory.Build.props.

.OUTPUTS
    One row per file: name, SHA-256, and VirusTotal's malicious / suspicious / harmless / undetected counts.
    Exits 1 when any engine calls a file malicious or suspicious.
#>
[CmdletBinding()]
param(
    [string]$Zip,
    [string]$ApiKey = $env:VT_API_KEY
)

$ErrorActionPreference = 'Stop'
if (-not $ApiKey) { throw 'Set VT_API_KEY (or pass -ApiKey) to a VirusTotal API key.' }
$root = Split-Path -Parent $PSScriptRoot
if (-not $Zip) {
    $props = [xml](Get-Content (Join-Path $root 'Directory.Build.props'))
    $version = ($props.Project.PropertyGroup | Where-Object { $_.Version } | Select-Object -First 1).Version
    $Zip = Join-Path $root "dist\MechWarrior5.SaveEditor-$version.zip"
}
if (-not (Test-Path $Zip)) { throw "No zip at $Zip; run tools\package.ps1 first." }

# The zip itself, and the exe inside it (scanners judge the exe on its own too).
$targets = @([pscustomobject]@{ Name = Split-Path $Zip -Leaf; Hash = (Get-FileHash $Zip -Algorithm SHA256).Hash.ToLowerInvariant() })
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::OpenRead($Zip)
try {
    foreach ($entry in $archive.Entries | Where-Object { $_.FullName -like '*.exe' }) {
        $sha = [System.Security.Cryptography.SHA256]::Create()
        $stream = $entry.Open()
        try { $hash = ([System.BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLowerInvariant() }
        finally { $stream.Dispose(); $sha.Dispose() }
        $targets += [pscustomobject]@{ Name = $entry.FullName; Hash = $hash }
    }
}
finally { $archive.Dispose() }

$flagged = $false
$rows = foreach ($target in $targets) {
    $row = [ordered]@{ File = $target.Name; SHA256 = $target.Hash; Malicious = ''; Suspicious = ''; Harmless = ''; Undetected = ''; Verdict = '' }
    try {
        $report = Invoke-RestMethod -Uri "https://www.virustotal.com/api/v3/files/$($target.Hash)" -Headers @{ 'x-apikey' = $ApiKey }
        $stats = $report.data.attributes.last_analysis_stats
        $row.Malicious = $stats.malicious; $row.Suspicious = $stats.suspicious
        $row.Harmless = $stats.harmless; $row.Undetected = $stats.undetected
        if ($stats.malicious -gt 0 -or $stats.suspicious -gt 0) {
            $flagged = $true
            $names = $report.data.attributes.last_analysis_results.PSObject.Properties |
                Where-Object { $_.Value.category -in 'malicious', 'suspicious' } | ForEach-Object { "$($_.Name): $($_.Value.result)" }
            $row.Verdict = 'FLAGGED - ' + ($names -join '; ')
        }
        else { $row.Verdict = 'clean' }
    }
    catch {
        $status = $null
        if ($_.Exception.Response) { $status = [int]$_.Exception.Response.StatusCode }
        if ($status -eq 404) { $row.Verdict = 'not known to VirusTotal yet' }
        else { throw }
    }
    [pscustomobject]$row
}
$rows | Format-List
if ($flagged) { exit 1 }
