# Builds Blackout.exe with the C# compiler that ships inside Windows.
$ErrorActionPreference = 'Stop'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$out = Join-Path $PSScriptRoot 'Blackout.exe'
$src = Join-Path $PSScriptRoot 'src\*.cs'
$icon = Join-Path $PSScriptRoot 'assets\app_icon.ico'
& $csc /nologo /target:winexe /optimize+ /out:$out /win32icon:$icon /r:System.Windows.Forms.dll /r:System.Drawing.dll $src
if ($LASTEXITCODE -ne 0) { throw 'Build failed' }
Write-Output "Built $out"
