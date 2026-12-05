# Purpose: checks the setup file really installs and really cleans up.
# Expected: a silent install puts Blackout.exe in the folder, adds the
#           uninstall entry and the "start with Windows" entry. A silent
#           uninstall removes all three plus the saved settings. Exits 1 if not.
# Related: first release (1.0.0) installer.
# Preconditions: Blackout.exe is built (run build.ps1) and Inno Setup 6 is
#           installed. The test uses its own install ID and a temp folder, so
#           a real install is left alone. Your own startup entry and settings
#           are saved first and put back at the end. A running Blackout is
#           closed during the test and started again after.
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\..\packaging\common.ps1')

$testId = '0B1ACC00-7E57-4000-8000-000000000001'
$work = Join-Path $env:TEMP 'blackout-installer-test'
$dir = Join-Path $work 'app'
$exe = Join-Path $dir 'Blackout.exe'
$runKey = 'HKCU:\Software\Microsoft\Windows\CurrentVersion\Run'
$appKey = 'HKCU:\Software\BlackoutApp'
$uninstallKey = "HKCU:\Software\Microsoft\Windows\CurrentVersion\Uninstall\{$testId}_is1"
$quiet = '/VERYSILENT', '/SUPPRESSMSGBOXES', '/NORESTART'

function Get-RunEntry { (Get-ItemProperty $runKey -ErrorAction SilentlyContinue).Blackout }
function Get-Skipped { (Get-ItemProperty $appKey -ErrorAction SilentlyContinue).SkippedScreens }
function Wait-Gone($path) { foreach ($i in 1..40) { if (-not (Test-Path $path)) { return }; Start-Sleep -Milliseconds 500 } }

$fails = @()
function Check($ok, $text) { if ($ok) { "ok:   $text" } else { "FAIL: $text"; $script:fails += $text } }

# Remember the user's own state so it can be put back.
$oldRun = Get-RunEntry
$oldSkipped = Get-Skipped
$oldExe = (Get-Process Blackout -ErrorAction SilentlyContinue | Select-Object -First 1).Path

try {
  if (Test-Path $work) { Remove-Item $work -Recurse -Force }
  $iss = Join-Path $PSScriptRoot '..\..\packaging\installer.iss'
  & (Get-IsccPath) /Q "/DAppVersion=$(Get-BlackoutVersion)" "/DAppId={{$testId}" /DOutputName=Setup-Test "/O$work" $iss
  if ($LASTEXITCODE -ne 0) { throw 'Could not build the test setup file' }

  Start-Process (Join-Path $work 'Setup-Test.exe') -ArgumentList ($quiet + "/DIR=`"$dir`"") -Wait
  Check (Test-Path $exe) 'install: Blackout.exe is in the folder'
  Check (Test-Path $uninstallKey) 'install: shows up in Windows "Installed apps"'
  Check ((Get-RunEntry) -eq "`"$exe`"") 'install: starts with Windows from the install folder'

  New-Item $appKey -Force | Out-Null
  Set-ItemProperty $appKey -Name SkippedScreens -Value 'TEST'
  Start-Process (Join-Path $dir 'unins000.exe') -ArgumentList $quiet -Wait
  Wait-Gone $exe
  Check (-not (Test-Path $exe)) 'uninstall: Blackout.exe is gone'
  Check (-not (Test-Path $uninstallKey)) 'uninstall: gone from "Installed apps"'
  Check ($null -eq (Get-RunEntry)) 'uninstall: startup entry is gone'
  Check (-not (Test-Path $appKey)) 'uninstall: saved settings are gone'
}
finally {
  if ($oldRun) { Set-ItemProperty $runKey -Name Blackout -Value $oldRun }
  else { Remove-ItemProperty $runKey -Name Blackout -ErrorAction SilentlyContinue }
  if ($null -ne $oldSkipped) {
    New-Item $appKey -Force | Out-Null
    Set-ItemProperty $appKey -Name SkippedScreens -Value $oldSkipped
  }
  elseif (Test-Path $appKey) { Remove-Item $appKey -Recurse -Force }
  if ($oldExe -and -not (Get-Process Blackout -ErrorAction SilentlyContinue)) { Start-Process $oldExe }
  Remove-Item $work -Recurse -Force -ErrorAction SilentlyContinue
}

if ($fails) { 'FAIL'; exit 1 }
'PASS'
