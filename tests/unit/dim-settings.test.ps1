# Purpose: checks that Settings.DimLevel defaults cleanly, saves/loads valid
#          values, rejects out-of-range values, and exposes the dim presets.
# Expected: all assertions pass and the PC's own DimLevel registry value is
#           restored unchanged. Exits 1 on any failure.
# Related: dim mode feature (v1.1.0).
# Preconditions: Blackout.exe is built (run build.ps1).
$ErrorActionPreference = 'Stop'
$exe = Join-Path $PSScriptRoot '..\..\Blackout.exe'
$asm = [System.Reflection.Assembly]::LoadFrom((Resolve-Path $exe).Path)
$flags = [System.Reflection.BindingFlags]'NonPublic,Public,Static'
$settingsType = $asm.GetType('Blackout.Settings', $true)
$dimProp = $settingsType.GetProperty('DimLevel', $flags)
$presetsField = $settingsType.GetField('DimPresets', $flags)

$regPath = 'HKCU:\Software\BlackoutApp'
$hadKey = Test-Path $regPath
$hadValue = $false
$oldValue = $null
if ($hadKey) {
  $item = Get-ItemProperty -Path $regPath -Name 'DimLevel' -ErrorAction SilentlyContinue
  if ($null -ne $item) { $hadValue = $true; $oldValue = $item.DimLevel }
}

$fails = @()
try {
  $presets = @($presetsField.GetValue($null))
  if (($presets -join ',') -ne '70,85,92,96') { $fails += "DimPresets was $($presets -join ','), expected 70,85,92,96" }

  if ($hadKey) { Remove-ItemProperty -Path $regPath -Name 'DimLevel' -ErrorAction SilentlyContinue }
  $def = $dimProp.GetValue($null, $null)
  if ($def -ne 85) { $fails += "default DimLevel was $def, expected 85" }

  $dimProp.SetValue($null, 92, $null)
  $loaded = $dimProp.GetValue($null, $null)
  if ($loaded -ne 92) { $fails += "saved 92, got $loaded" }

  $dimProp.SetValue($null, 5, $null)
  $low = $dimProp.GetValue($null, $null)
  if ($low -ne 85) { $fails += "out-of-range 5 became $low, expected 85" }

  $dimProp.SetValue($null, 150, $null)
  $high = $dimProp.GetValue($null, $null)
  if ($high -ne 85) { $fails += "out-of-range 150 became $high, expected 85" }
}
finally {
  if ($hadValue) {
    New-ItemProperty -Path $regPath -Name 'DimLevel' -Value $oldValue -PropertyType DWord -Force | Out-Null
  } elseif (Test-Path $regPath) {
    Remove-ItemProperty -Path $regPath -Name 'DimLevel' -ErrorAction SilentlyContinue
  }
}

if ($fails) { $fails | ForEach-Object { "FAIL: $_" }; exit 1 }
'PASS'
