<#
.SYNOPSIS
    Builds the release package with the Production publish profile: a framework-dependent win-x64 folder
    (MW5SaveEditor.exe beside the editor's own DLLs, no bundled .NET runtime) plus Install-Requirements.bat, its
    notices and add-on packs, staged in obj\package\MW5SaveEditor\ and zipped to dist\MechWarrior5.SaveEditor-<version>.zip.

.DESCRIPTION
    The staged folder is the payload /publish hashes for its no-op guard (it holds no file whose
    content changes on every publish; the git commit is kept out of the version for the same reason), and the zip is the GitHub release asset CI uploads to
    NexusMods. The profile (src\MechWarrior5.SaveEditor.App\Properties\PublishProfiles\Production.pubxml) leaves the
    .NET runtime out, so the zip is a few MB instead of about 60 (M5SE-T284): players need the .NET 10 Desktop
    Runtime (x64), which Install-Requirements.bat checks for and installs with winget. It is a plain folder, not one
    single-file exe: a launcher with its payload appended reads as a packer to antivirus heuristics (M5SE-T126).

.OUTPUTS
    The zip path, on the pipeline.
#>
[CmdletBinding()]
param(
    # The publish profile that defines the build; Production is the release players download.
    [string]$PublishProfile = 'Production'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$props = [xml](Get-Content (Join-Path $root 'Directory.Build.props'))
$version = ($props.Project.PropertyGroup | Where-Object { $_.Version } | Select-Object -First 1).Version
if (-not $version) { throw 'No <Version> in Directory.Build.props.' }

$stage = Join-Path $root 'obj\package\MW5SaveEditor'
$dist = Join-Path $root 'dist'
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path $stage, $dist | Out-Null

$project = Join-Path $root 'src\MechWarrior5.SaveEditor.App\MechWarrior5.SaveEditor.App.csproj'
# Every build setting (Release, win-x64, framework-dependent, no symbols or docs, English satellites only) lives in
# the profile, so the release build is defined in one place.
dotnet publish $project -p:PublishProfile=$PublishProfile -nologo -o $stage
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed ($LASTEXITCODE)." }

# The program and its runtime ship; build leftovers (symbols, XML docs, a WebView2 stray) don't. Nor do (M5SE-T149, the
# NexusMods quarantine review): createdump.exe, the runtime's crash-dump tool, which the editor never runs; a second exe
# that dumps process memory is a known LSASS-dumping trick, so scanners flag it. And WebView2Loader.dll (an embedded
# browser's native loader, one per CPU under runtimes\), which a dependency drags in for a control this app never uses.
Get-ChildItem $stage -File -Recurse |
    Where-Object { $_.Extension -in @('.pdb', '.xml') -or $_.Name -like '*WebView2*' -or $_.Name -eq 'createdump.exe' } |
    Remove-Item -Force
# Folders the removals left empty (runtimes\win-*\native) go too, deepest first.
Get-ChildItem $stage -Directory -Recurse | Sort-Object { $_.FullName.Length } -Descending |
    Where-Object { -not (Get-ChildItem $_.FullName -Force) } | Remove-Item -Force
# The zip must hold exactly one program: anything else executable is a packaging mistake, so stop before it ships.
$exes = @(Get-ChildItem $stage -File -Recurse -Filter *.exe)
if ($exes.Count -ne 1 -or $exes[0].Name -ne 'MW5SaveEditor.exe') { throw "Package must hold only MW5SaveEditor.exe, found: $($exes.Name -join ', ')" }

# Authenticode-sign the one exe when a code-signing certificate is configured (M5SE-T282): an unsigned self-contained
# .NET exe is what antivirus heuristics, and so the NexusMods quarantine, distrust most. Either name a certificate already
# in the user's store (MW5_SIGN_CERT_THUMBPRINT) or a .pfx file (MW5_SIGN_PFX, password in MW5_SIGN_PFX_PASSWORD). With
# neither set the exe ships unsigned, as before. The RFC 3161 timestamp keeps the signature valid after the certificate
# expires; it also makes every signed build's bytes differ, so /publish's no-op guard sees each signed package as new.
$cert = $null
if ($env:MW5_SIGN_CERT_THUMBPRINT) {
    $thumb = $env:MW5_SIGN_CERT_THUMBPRINT -replace '\s', ''
    $cert = Get-ChildItem Cert:\CurrentUser\My, Cert:\LocalMachine\My -CodeSigningCert | Where-Object Thumbprint -eq $thumb | Select-Object -First 1
    if (-not $cert) { throw "No code-signing certificate with thumbprint $thumb in CurrentUser\My or LocalMachine\My." }
}
elseif ($env:MW5_SIGN_PFX) {
    $cert = [System.Security.Cryptography.X509Certificates.X509Certificate2]::new($env:MW5_SIGN_PFX, [string]$env:MW5_SIGN_PFX_PASSWORD)
    if (-not $cert.HasPrivateKey) { throw "$env:MW5_SIGN_PFX holds no private key to sign with." }
}
if ($cert) {
    $timestamp = if ($env:MW5_SIGN_TIMESTAMP_URL) { $env:MW5_SIGN_TIMESTAMP_URL } else { 'http://timestamp.digicert.com' }
    $signature = Set-AuthenticodeSignature -FilePath $exes[0].FullName -Certificate $cert -HashAlgorithm SHA256 -TimestampServer $timestamp
    if ($signature.Status -ne 'Valid') { throw "Signing MW5SaveEditor.exe failed: $($signature.Status) $($signature.StatusMessage)" }
    Write-Host "Signed MW5SaveEditor.exe as $($cert.Subject)"
}
else {
    Write-Warning 'MW5SaveEditor.exe is unsigned: set MW5_SIGN_CERT_THUMBPRINT or MW5_SIGN_PFX to sign it.'
}
Copy-Item (Join-Path $root 'THIRD-PARTY-NOTICES.md') $stage
# The one thing the exe needs that the zip doesn't carry is the .NET 10 Desktop Runtime; this checks for it and installs
# it with winget when missing (M5SE-T284).
Copy-Item (Join-Path $PSScriptRoot 'package\Install-Requirements.bat') $stage
# Add-on packs: plain JSON data for other mods, read from the Addons folder beside the exe.
New-Item -ItemType Directory -Force -Path (Join-Path $stage 'Addons') | Out-Null
Copy-Item (Join-Path $root 'addons\*.json') (Join-Path $stage 'Addons')
Copy-Item (Join-Path $root 'docs\USER_GUIDE.md') (Join-Path $stage 'README.md')

# The one NexusMods description always carries the full changelog (M5SE-T132).
& (Join-Path $PSScriptRoot 'nexus-description.ps1') | Out-Null

$zip = Join-Path $dist "MechWarrior5.SaveEditor-$version.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
# A plain Deflate zip with '/' in every entry name, written entry by entry so it comes out the same under Windows
# PowerShell 5.1 and PowerShell 7 (older Compress-Archive versions write '\', which extractors and mod managers unpack as
# flat file names, and NexusMods' uploader blocks an archive it can't preview).
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::Open($zip, [System.IO.Compression.ZipArchiveMode]::Create)
try {
    foreach ($file in Get-ChildItem $stage -File -Recurse | Sort-Object FullName) {
        $name = $file.FullName.Substring($stage.Length).TrimStart('\', '/').Replace('\', '/')
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $file.FullName, $name, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
    }
}
finally {
    $archive.Dispose()
}
$zip
