# Purpose: checks that Ctrl + Alt + D dims every screen noticeably, keeps dim
#          active when Esc is pressed, and restores full brightness on a second
#          Ctrl + Alt + D.
# Expected: "dim" and "after Esc" brightness are under half of "off"; "restored"
#           is back near "off". Exits 1 if not.
# Related: dim mode feature (v1.1.0).
# Preconditions: Blackout.exe is built (run build.ps1), Blackout is not already
#           running, and every screen is ticked under "Screens to cover".
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type 'using System;using System.Runtime.InteropServices;public class DpiDim{[DllImport("user32.dll")]public static extern bool SetProcessDpiAwarenessContext(IntPtr v);}'
[void][DpiDim]::SetProcessDpiAwarenessContext([IntPtr]-4)

function Get-MeanBrightness {
  $b = [System.Windows.Forms.SystemInformation]::VirtualScreen
  $bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.CopyFromScreen($b.Location, [System.Drawing.Point]::Empty, $b.Size)
  $sum = [double]0; $n = 0
  for ($x = 3; $x -lt $b.Width; $x += 35) {
    for ($y = 3; $y -lt $b.Height; $y += 35) {
      $c = $bmp.GetPixel($x, $y)
      $sum += ($c.R + $c.G + $c.B) / 3.0
      $n++
    }
  }
  $g.Dispose(); $bmp.Dispose()
  return [math]::Round($sum / [math]::Max($n, 1), 2)
}

if (Get-Process Blackout -ErrorAction SilentlyContinue) {
  'FAIL: Blackout is already running. Exit it from the tray icon first.'; exit 1
}

$exe = Join-Path $PSScriptRoot '..\..\Blackout.exe'
$p = Start-Process $exe -PassThru
try {
  Start-Sleep -Seconds 2
  $off = Get-MeanBrightness
  "off:       $off"

  [System.Windows.Forms.SendKeys]::SendWait('^%d'); Start-Sleep -Milliseconds 800
  $dim = Get-MeanBrightness
  "dim:       $dim"

  [System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep -Milliseconds 600
  $afterEsc = Get-MeanBrightness
  "after Esc: $afterEsc"

  [System.Windows.Forms.SendKeys]::SendWait('^%d'); Start-Sleep -Milliseconds 800
  $restored = Get-MeanBrightness
  "restored:  $restored"
}
finally {
  if ($p -and -not $p.HasExited) { Stop-Process -Id $p.Id -Force }
}

$pass = ($off -gt 5) -and ($dim -lt ($off * 0.5)) -and ($afterEsc -lt ($off * 0.5)) -and ($restored -gt ($off * 0.8))
if ($pass) { 'PASS' } else { 'FAIL'; exit 1 }
