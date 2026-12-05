# Builds Blackout.exe, then wraps it into dist\Blackout-Setup.exe.
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'common.ps1')

& (Join-Path $PSScriptRoot '..\build.ps1')

$version = Get-BlackoutVersion
$iss = Join-Path $PSScriptRoot 'installer.iss'
& (Get-IsccPath) /Qp "/DAppVersion=$version" $iss
if ($LASTEXITCODE -ne 0) { throw 'Installer build failed' }
Write-Output "Built dist\Blackout-Setup.exe (version $version)"
