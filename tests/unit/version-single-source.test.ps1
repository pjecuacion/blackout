# Purpose: checks the version number lives in one place and everything agrees.
# Expected: the version in src\AssemblyInfo.cs is the newest entry in both
#           changelogs, and packaging\installer.iss has no version typed in
#           (it is passed in at build time). Exits 1 if not.
# Related: rule "the version lives in one place" (first release, 1.0.0).
# Preconditions: none. Reads files only.
. (Join-Path $PSScriptRoot '..\..\packaging\common.ps1')
$root = Join-Path $PSScriptRoot '..\..'
$version = Get-BlackoutVersion
$fails = @()

foreach ($name in 'changelog_plain.md', 'changelog_tech.md') {
  $first = Select-String -Path (Join-Path $root "docs\$name") -Pattern '^## \[(.+?)\]' | Select-Object -First 1
  $found = if ($first) { $first.Matches[0].Groups[1].Value } else { 'nothing' }
  if ($found -ne $version) { $fails += "$name starts at $found, expected $version" }
}

$typed = Select-String -Path (Join-Path $root 'packaging\installer.iss') -Pattern '\d+\.\d+\.\d+'
if ($typed) { $fails += "installer.iss has a version typed in on line $($typed[0].LineNumber)" }

"version: $version"
if ($fails) { $fails | ForEach-Object { "FAIL: $_" }; exit 1 }
'PASS'
