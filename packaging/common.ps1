# Shared helpers for the build script and the tests. Dot-source this file.

# Reads the app version (like 1.0.0) from its one home, src\AssemblyInfo.cs.
function Get-BlackoutVersion {
  $file = Join-Path $PSScriptRoot '..\src\AssemblyInfo.cs'
  $match = Select-String -Path $file -Pattern 'AssemblyVersion\("(\d+\.\d+\.\d+)"\)'
  if (-not $match) { throw "No version found in $file" }
  $match.Matches[0].Groups[1].Value
}

# Finds the Inno Setup compiler that turns installer.iss into a setup file.
function Get-IsccPath {
  $roots = ${env:ProgramFiles(x86)}, $env:ProgramFiles, (Join-Path $env:LOCALAPPDATA 'Programs')
  foreach ($root in $roots) {
    $path = Join-Path $root 'Inno Setup 6\ISCC.exe'
    if (Test-Path $path) { return $path }
  }
  throw 'Inno Setup 6 is not installed. Get it from https://jrsoftware.org/isdl.php'
}
