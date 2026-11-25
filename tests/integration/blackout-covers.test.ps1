# Purpose: checks that Blackout really covers every screen.
# Expected: "off" and "after Esc" lines report bright spots (normal desktop);
#           all three "on" lines say "all black". Exits 1 if not.
# Related: none (first test of the app).
# Preconditions: Blackout.exe is built (run build.ps1), Blackout is not already
#           running, and every screen is ticked under "Screens to black out".
#           Your screens go black for about 6 seconds while this runs.
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
Add-Type 'using System;using System.Runtime.InteropServices;public class Dpi{[DllImport("user32.dll")]public static extern bool SetProcessDpiAwarenessContext(IntPtr v);}'
[void][Dpi]::SetProcessDpiAwarenessContext([IntPtr]-4)

function Get-NonBlack {
  $b = [System.Windows.Forms.SystemInformation]::VirtualScreen
  $bmp = New-Object System.Drawing.Bitmap $b.Width, $b.Height
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.CopyFromScreen($b.Location, [System.Drawing.Point]::Empty, $b.Size)
  $bad = @()
  for ($x = 3; $x -lt $b.Width; $x += 25) { for ($y = 3; $y -lt $b.Height; $y += 25) {
    $c = $bmp.GetPixel($x, $y)
    if (($c.R + $c.G + $c.B) -ne 0) { $bad += [pscustomobject]@{X = $x + $b.X; Y = $y + $b.Y} } } }
  $g.Dispose(); $bmp.Dispose()
  if (-not $bad.Count) { return 'all black' }
  $mx = $bad | Measure-Object X -Minimum -Maximum; $my = $bad | Measure-Object Y -Minimum -Maximum
  "$($bad.Count) bright spots, X $($mx.Minimum)..$($mx.Maximum) Y $($my.Minimum)..$($my.Maximum)"
}

if (Get-Process Blackout -ErrorAction SilentlyContinue) {
  'FAIL: Blackout is already running. Exit it from the tray icon first.'; exit 1
}
$exe = Join-Path $PSScriptRoot '..\..\Blackout.exe'
$p = Start-Process $exe -PassThru
Start-Sleep -Seconds 2
$off = Get-NonBlack
"off:       $off"
[System.Windows.Forms.SendKeys]::SendWait('^%b'); Start-Sleep -Milliseconds 3800
$on = 1..3 | ForEach-Object { Get-NonBlack; Start-Sleep -Milliseconds 700 }
$on | ForEach-Object { "on:        $_" }
[System.Windows.Forms.SendKeys]::SendWait('{ESC}'); Start-Sleep -Milliseconds 700
$after = Get-NonBlack
"after Esc: $after"
Stop-Process -Id $p.Id -Force

$pass = ($off -ne 'all black') -and ($after -ne 'all black') -and -not ($on | Where-Object { $_ -ne 'all black' })
if ($pass) { 'PASS' } else { 'FAIL'; exit 1 }
