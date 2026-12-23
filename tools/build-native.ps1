param(
    [ValidateSet('restore', 'build', 'test', 'publish', 'package')]
    [string]$Action = 'build'
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$bundledDotNet = Join-Path $root 'tools\dotnet\dotnet.exe'
$dotnet = if (Test-Path $bundledDotNet) { $bundledDotNet } else { 'dotnet' }
$solution = Join-Path $root 'app\native\SKNY.PlutoControl.sln'
$project = Join-Path $root 'app\native\SKNY.PlutoControl\SKNY.PlutoControl.csproj'
$testProject = Join-Path $root 'app\native\SKNY.PlutoControl.Tests\SKNY.PlutoControl.Tests.csproj'
$artifacts = Join-Path $root 'artifacts'
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
if (Test-Path $bundledDotNet) { $env:DOTNET_ROOT = Join-Path $root 'tools\dotnet' }
$env:DOTNET_CLI_HOME = Join-Path $root 'tools\home'
$env:NUGET_PACKAGES = Join-Path $root 'tools\nuget'
if ([string]::IsNullOrWhiteSpace($env:USERPROFILE)) { $env:USERPROFILE = [Environment]::GetFolderPath('UserProfile') }
$env:HOME = $env:USERPROFILE
if ([string]::IsNullOrWhiteSpace($env:APPDATA)) { $env:APPDATA = [Environment]::GetFolderPath('ApplicationData') }
if ([string]::IsNullOrWhiteSpace($env:LOCALAPPDATA)) { $env:LOCALAPPDATA = [Environment]::GetFolderPath('LocalApplicationData') }
if ([string]::IsNullOrWhiteSpace($env:PROGRAMDATA)) { $env:PROGRAMDATA = [Environment]::GetFolderPath('CommonApplicationData') }
$env:ALLUSERSPROFILE = $env:PROGRAMDATA
if ([string]::IsNullOrWhiteSpace($env:PROGRAMFILES)) { $env:PROGRAMFILES = [Environment]::GetFolderPath('ProgramFiles') }
if ([string]::IsNullOrWhiteSpace(${env:PROGRAMFILES(X86)})) { Set-Item -Path 'Env:PROGRAMFILES(X86)' -Value ([Environment]::GetFolderPath('ProgramFilesX86')) }
New-Item -ItemType Directory -Force -Path $env:DOTNET_CLI_HOME, $env:NUGET_PACKAGES, $artifacts | Out-Null

function Invoke-DotNet {
    & $dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet $($args -join ' ') failed with exit code $LASTEXITCODE" }
}

function Publish-Native {
    $output = Join-Path $artifacts 'portable'
    Invoke-DotNet restore $project -r win-x64
    Invoke-DotNet publish $project -c Release -r win-x64 --self-contained true --no-restore -o $output
}

switch ($Action) {
    'restore' {
        Invoke-DotNet restore $project
        Invoke-DotNet restore $testProject
    }
    'build' { Invoke-DotNet build $solution -c Release --no-restore }
    'test' { Invoke-DotNet test $testProject -c Release --no-restore }
    'publish' { Publish-Native }
    'package' {
        Publish-Native
        $portable = Join-Path $artifacts 'portable'
        $zip = Join-Path $artifacts 'SKNY-Pluto-Control-Portable.zip'
        if (Test-Path $zip) { Remove-Item -LiteralPath $zip -Force }
        Add-Type -AssemblyName System.IO.Compression
        Add-Type -AssemblyName System.IO.Compression.FileSystem
        $archive = [System.IO.Compression.ZipFile]::Open($zip, [System.IO.Compression.ZipArchiveMode]::Create)
        try {
            $packageFiles = Get-ChildItem -LiteralPath $portable -Recurse -File | Where-Object {
                $_.Name -notmatch '(?i)(\.pdb$|\.log$|^SKNY-Pluto-Control-diagnostics-.*\.json$)'
            }
            foreach ($file in $packageFiles) {
                $entryName = $file.FullName.Substring($portable.Length).TrimStart('\').Replace('\', '/')
                [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive, $file.FullName, $entryName, [System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
            }
        }
        finally {
            $archive.Dispose()
        }

        $bundledInno = Join-Path $root 'tools\inno\ISCC.exe'
        $inno = if (Test-Path $bundledInno) { $bundledInno } else { 'ISCC.exe' }
        $script = Join-Path $root 'packaging\SKNY-Pluto-Control.iss'
        & $inno $script
        if ($LASTEXITCODE -ne 0) { throw "Inno Setup failed with exit code $LASTEXITCODE" }
        Get-Item (Join-Path $artifacts 'SKNY-Pluto-Control-Setup.exe'), $zip | Select-Object FullName, Length
    }
}
