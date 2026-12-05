# Redraws the God Mode artwork at any size. Drawn on a 512-high grid, so it is sharp at every resolution.
param([Parameter(Mandatory = $true)][string]$OutFile, [int]$Width = 2048, [int]$Height = 2048,
    [string]$Footer = 'Native mod, no loader needed', [switch]$BoldFooter)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
$k = $Height / 512.0
$w = $Width / $k            # grid width
$c = $w / 2                 # grid center
function New-Brush([int]$a, [int]$r, [int]$g, [int]$b) { New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb($a, $r, $g, $b)) }
function New-Points([double[]]$xy) {
    $list = New-Object 'System.Collections.Generic.List[System.Drawing.PointF]'
    for ($i = 0; $i -lt $xy.Count; $i += 2) { $list.Add((New-Object Drawing.PointF ([single]($xy[$i] + $c - 256)), ([single]$xy[$i + 1]))) }
    , $list.ToArray()
}
$bmp = New-Object Drawing.Bitmap $Width, $Height
$g = [Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode = 'AntiAlias'; $g.TextRenderingHint = 'AntiAlias'; $g.PixelOffsetMode = 'HighQuality'
$g.ScaleTransform([single]$k, [single]$k)
$full = New-Object Drawing.RectangleF ([single]-1), ([single]-1), ([single]($w + 2)), ([single]514)
$sky = New-Object Drawing.Drawing2D.LinearGradientBrush $full, ([Drawing.Color]::FromArgb(255, 24, 42, 66)), ([Drawing.Color]::FromArgb(255, 232, 158, 84)), ([single]90)
$g.FillRectangle($sky, $full)
$sun = New-Brush 70 255 224 150
foreach ($s in 330, 260, 200) { $g.FillEllipse($sun, [single]($c - $s / 2), [single](235 - $s / 2), [single]$s, [single]$s) }
$g.FillEllipse((New-Brush 255 255 226 160), [single]($c - 70), [single]165, [single]140, [single]140)
$g.FillRectangle((New-Brush 255 38 52 40), [single]-1, [single]330, [single]($w + 2), [single]184)
$g.FillPolygon((New-Brush 255 66 70 72), (New-Points @(236, 330, 276, 330, 380, 513, 132, 513)))
$dash = New-Brush 255 240 236 220
$g.FillRectangle($dash, [single]($c - 3), [single]345, [single]6, [single]18)
$g.FillRectangle($dash, [single]($c - 4), [single]375, [single]8, [single]24)
$g.FillRectangle($dash, [single]($c - 6), [single]412, [single]12, [single]32)
$plane = New-Brush 255 28 34 38
$g.FillEllipse($plane, [single]($c - 20), [single]150, [single]40, [single]130)
$g.FillPolygon($plane, (New-Points @(256, 190, 420, 222, 420, 236, 256, 240, 92, 236, 92, 222)))
$g.FillPolygon($plane, (New-Points @(256, 262, 312, 278, 312, 286, 200, 286, 200, 278)))
$g.FillEllipse($plane, [single]($c - 30), [single]142, [single]60, [single]10)
$g.DrawEllipse((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(255, 255, 220, 120)), ([single]9)), [single]($c - 60), [single]88, [single]120, [single]36)
$big = New-Object Drawing.Font 'Segoe UI', ([single]61.33), ([Drawing.FontStyle]::Bold), ([Drawing.GraphicsUnit]::Pixel)
$small = New-Object Drawing.Font 'Segoe UI', ([single]25.33), ([Drawing.FontStyle]::Regular), ([Drawing.GraphicsUnit]::Pixel)
$mid = New-Object Drawing.StringFormat; $mid.Alignment = 'Center'
$shade = New-Brush 190 10 14 18
$white = New-Object Drawing.SolidBrush ([Drawing.Color]::White)
$g.DrawString('GOD MODE', $big, $shade, [single]($c + 2), [single]9, $mid)
$g.DrawString('GOD MODE', $big, $white, [single]$c, [single]6, $mid)
$g.FillRectangle($shade, [single]-1, [single]452, [single]($w + 2), [single]62)
if ($BoldFooter) {
    $label = New-Object Drawing.Font 'Segoe UI', ([single]44), ([Drawing.FontStyle]::Bold), ([Drawing.GraphicsUnit]::Pixel)
    $g.DrawString($Footer, $label, (New-Brush 255 255 220 120), [single]$c, [single]450, $mid)
}
else { $g.DrawString($Footer, $small, $white, [single]$c, [single]462, $mid) }
$bmp.Save($OutFile, [Drawing.Imaging.ImageFormat]::Png)
$g.Dispose(); $bmp.Dispose()
"{0}: {1}x{2}, {3:N0} KB" -f $OutFile, $Width, $Height, ((Get-Item -LiteralPath $OutFile).Length / 1KB)
