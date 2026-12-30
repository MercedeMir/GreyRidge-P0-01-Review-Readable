param(
    [string]$PubRoot = 'E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\round6_public\GR_DEV_01_ROUND6'
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing

$targetMaxW = 960
$targetMaxH = 540
$quality = 85

$items = @(
    @{ n = '01'; rel = 'H_INTEGRATION/screenshots/16_h_showcase_mid.png'; base = '16_h_showcase_mid' },
    @{ n = '02'; rel = 'H_INTEGRATION/screenshots/17_h_showcase_rts_oblique.png'; base = '17_h_showcase_rts_oblique' },
    @{ n = '03'; rel = 'H_INTEGRATION/screenshots/18_h_showcase_rts_top.png'; base = '18_h_showcase_rts_top' },
    @{ n = '04'; rel = 'H_INTEGRATION/screenshots/20_h_battlefield_full_rts.png'; base = '20_h_battlefield_full_rts' },
    @{ n = '05'; rel = 'B_GROUND_V8/screenshots/04_b_ground_v8_close.png'; base = '04_b_ground_v8_close' },
    @{ n = '06'; rel = 'C_VEGETATION/screenshots/12_c_broadleaf_close.png'; base = '12_c_broadleaf_close' },
    @{ n = '07'; rel = 'D_ROCKS/screenshots/10_d_rocks_close.png'; base = '10_d_rocks_close' },
    @{ n = '08'; rel = 'E_HOUSES/screenshots/05_e_house_front_close.png'; base = '05_e_house_front_close' },
    @{ n = '09'; rel = 'F_RUINS/screenshots/08_f_ruin_front_close.png'; base = '08_f_ruin_front_close' },
    @{ n = '10'; rel = 'G_V14_R53/screenshots/26_g_r53_refined_rts.png'; base = '26_g_r53_refined_rts' }
)

$access = Join-Path $PubRoot 'REVIEW_ACCESS'
$jpgDir = Join-Path $access 'previews_jpeg'
$b64Dir = Join-Path $access 'previews_base64'
if (Test-Path $jpgDir) { Remove-Item $jpgDir -Recurse -Force }
if (Test-Path $b64Dir) { Remove-Item $b64Dir -Recurse -Force }
New-Item -ItemType Directory -Force $jpgDir, $b64Dir | Out-Null

$jpegEncoder = [System.Drawing.Imaging.ImageCodecInfo]::GetImageEncoders() | Where-Object { $_.MimeType -eq 'image/jpeg' }
$encParams = New-Object System.Drawing.Imaging.EncoderParameters(1)
$encParams.Param[0] = New-Object System.Drawing.Imaging.EncoderParameter([System.Drawing.Imaging.Encoder]::Quality, [int64]$quality)

foreach ($it in $items) {
    $src = Join-Path $PubRoot ($it.rel -replace '/', '\')
    if (-not (Test-Path $src)) { throw "MISSING source: $src" }
    $img = [System.Drawing.Image]::FromFile($src)
    try {
        $w = $img.Width; $h = $img.Height
        $scale = [Math]::Min($targetMaxW / $w, $targetMaxH / $h)
        $nw = [int][Math]::Round($w * $scale)
        $nh = [int][Math]::Round($h * $scale)
        $bmp = New-Object System.Drawing.Bitmap($nw, $nh, [System.Drawing.Imaging.PixelFormat]::Format24bppRgb)
        try {
            $bmp.SetResolution($img.HorizontalResolution, $img.VerticalResolution)
            $g = [System.Drawing.Graphics]::FromImage($bmp)
            try {
                $g.CompositingMode = [System.Drawing.Drawing2D.CompositingMode]::SourceCopy
                $g.CompositingQuality = [System.Drawing.Drawing2D.CompositingQuality]::HighQuality
                $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
                $g.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::HighQuality
                $g.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::HighQuality
                $g.DrawImage($img, (New-Object System.Drawing.Rectangle(0, 0, $nw, $nh)), 0, 0, $w, $h, [System.Drawing.GraphicsUnit]::Pixel)
            } finally { $g.Dispose() }
            $stem = "$($it.n)_$($it.base)_${nw}x${nh}"
            $jpgPath = Join-Path $jpgDir ($stem + '.jpg')
            $bmp.Save($jpgPath, $jpegEncoder, $encParams)
        } finally { $bmp.Dispose() }
    } finally { $img.Dispose() }

    $b64Path = Join-Path $b64Dir ($stem + '.jpg.b64.txt')
    $b64 = [Convert]::ToBase64String([IO.File]::ReadAllBytes($jpgPath))
    [IO.File]::WriteAllText($b64Path, $b64, [Text.Encoding]::ASCII)

    # Validate decoded JPEG dimensions and exact bytes
    $back = [Convert]::FromBase64String([IO.File]::ReadAllText($b64Path, [Text.Encoding]::ASCII))
    $jpgBytes = [IO.File]::ReadAllBytes($jpgPath)
    if ($back.Length -ne $jpgBytes.Length) { throw "Base64 roundtrip length mismatch for $stem" }
    $ms = New-Object System.IO.MemoryStream(,$back)
    $chk = [System.Drawing.Image]::FromStream($ms)
    $cw = $chk.Width; $ch = $chk.Height; $chk.Dispose(); $ms.Dispose()
    if ($cw -ne $nw -or $ch -ne $nh) { throw "Decoded dimensions mismatch for $stem" }
    Write-Output ("PREVIEW {0} src={1} {2}x{3} -> jpg={4}x{5} jpgBytes={6} b64Bytes={7}" -f $stem, $it.rel, $w, $h, $nw, $nh, $jpgBytes.Length, $b64.Length)
}