# Draws the Blackout icon (a small black monitor on a dark tile) and saves it
# as assets\app_icon.ico. Run again only if the icon design changes.
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

# One picture of the icon at the given size, as PNG bytes.
function New-IconPng([int]$size) {
  $bmp = New-Object System.Drawing.Bitmap $size, $size
  $g = [System.Drawing.Graphics]::FromImage($bmp)
  $g.SmoothingMode = 'AntiAlias'
  $g.ScaleTransform($size / 32, $size / 32)   # drawn on a 32 x 32 grid

  $tile = New-Object System.Drawing.Drawing2D.GraphicsPath
  foreach ($corner in @(0, 0, 180), @(20, 0, 270), @(20, 20, 0), @(0, 20, 90)) {
    $tile.AddArc($corner[0], $corner[1], 12, 12, $corner[2], 90)
  }
  $tile.CloseFigure()
  $g.FillPath((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(38, 40, 52))), $tile)

  $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::White), 2.2
  $g.FillRectangle([System.Drawing.Brushes]::Black, 6, 7, 20, 13)
  $g.DrawRectangle($pen, 6, 7, 20, 13)
  $g.DrawLine($pen, 16, 20, 16, 24)
  $g.DrawLine($pen, 11, 25, 21, 25)

  $stream = New-Object System.IO.MemoryStream
  $bmp.Save($stream, [System.Drawing.Imaging.ImageFormat]::Png)
  $g.Dispose(); $bmp.Dispose()
  , $stream.ToArray()
}

$sizes = 16, 24, 32, 48, 64, 256
$pngs = $sizes | ForEach-Object { , (New-IconPng $_) }

# An .ico file is a small list of the pictures, followed by the pictures.
$out = New-Object System.IO.MemoryStream
$w = New-Object System.IO.BinaryWriter $out
$w.Write([uint16]0); $w.Write([uint16]1); $w.Write([uint16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
  $side = if ($sizes[$i] -eq 256) { 0 } else { $sizes[$i] }   # 0 means 256
  $w.Write([byte]$side); $w.Write([byte]$side); $w.Write([byte]0); $w.Write([byte]0)
  $w.Write([uint16]1); $w.Write([uint16]32)
  $w.Write([uint32]$pngs[$i].Length); $w.Write([uint32]$offset)
  $offset += $pngs[$i].Length
}
foreach ($png in $pngs) { $w.Write($png) }

$dir = Join-Path $PSScriptRoot '..\assets'
New-Item -ItemType Directory -Force $dir | Out-Null
$file = Join-Path $dir 'app_icon.ico'
[System.IO.File]::WriteAllBytes($file, $out.ToArray())
Write-Output "Saved $file"
