param(
    [Parameter(Mandatory = $true)][string]$ExePath,
    [Parameter(Mandatory = $true)][string]$Attempt = 'attempt1',
    [int]$TimeoutSeconds = 360,
    [int]$Width = 1280,
    [int]$Height = 720
)
$ErrorActionPreference = 'Stop'
$root = 'E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE\pc_run'
$work = Join-Path $root $Attempt
if (-not (Test-Path -LiteralPath $ExePath)) { throw "Exe missing: $ExePath" }
if (Test-Path -LiteralPath $work) {
    $existing = @(Get-ChildItem -LiteralPath $work -Force)
    if ($existing.Count -gt 0) { throw "PC verify work dir already contains files (refusing to overwrite): $work" }
} else { New-Item -ItemType Directory -Force -Path $work | Out-Null }

$pre = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.ProcessName -match '^(GreyRidgeFrontline|Unity($|\.)|AssetImportWorker)' })
if ($pre.Count -gt 0) { throw ("Game/Unity process already running; refusing to start: " + ($pre | ForEach-Object { $_.ProcessName } | Out-String)) }

$logPath = Join-Path $work 'player.log'
$outDir = Join-Path $work 'captures'
New-Item -ItemType Directory -Force -Path $outDir | Out-Null
$exeArgs = @('-screen-width', "$Width", '-screen-height', "$Height", '-screen-fullscreen', '0', '-grvP003VerifyOut', $outDir, '-logFile', $logPath)
$cmdText = '"' + $ExePath + '" ' + ($exeArgs -join ' ')
[System.IO.File]::WriteAllText((Join-Path $work 'command.txt'), $cmdText, [System.Text.UTF8Encoding]::new($false))
$start = Get-Date
Write-Output "PC_VERIFY_START attempt=$Attempt at=$($start.ToString('o'))"
Write-Output "COMMAND $cmdText"
$p = Start-Process -FilePath $ExePath -ArgumentList $exeArgs -PassThru -WindowStyle Normal
$timedOut = $false
while (-not $p.HasExited) {
    $elapsed = ((Get-Date) - $start).TotalSeconds
    if ($elapsed -ge $TimeoutSeconds) {
        $timedOut = $true
        Write-Output "PC_VERIFY_TIMEOUT elapsedSec=$([Math]::Round($elapsed,1)) pid=$($p.Id)"
        & taskkill.exe /PID $p.Id /T /F 2>&1 | ForEach-Object { Write-Output ("TASKKILL " + $_) }
        break
    }
    Start-Sleep -Milliseconds 500
}
Start-Sleep -Seconds 2
try { $p.Refresh() } catch {}
$exitCode = if ($p.HasExited) { try { $p.ExitCode } catch { 'UNAVAILABLE' } } else { 'STILL_RUNNING' }
$end = Get-Date
$post = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.ProcessName -match '^(GreyRidgeFrontline)' })
$leftovers = @()
foreach ($lp in $post) {
    $st = $null; try { $st = $lp.StartTime } catch {}
    if ($st -ne $null -and $st -ge $start.AddSeconds(-5)) {
        $leftovers += [ordered]@{ pid = $lp.Id; name = $lp.ProcessName }
        & taskkill.exe /PID $lp.Id /T /F 2>&1 | Out-Null
    }
}
function Sha256File([string]$path) {
    if (-not (Test-Path -LiteralPath $path)) { return $null }
    return (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash.ToLowerInvariant()
}
$captures = @()
if (Test-Path -LiteralPath $outDir) {
    foreach ($f in (Get-ChildItem -LiteralPath $outDir -File | Sort-Object Name)) {
        $captures += [ordered]@{ name = $f.Name; bytes = $f.Length; sha256 = Sha256File $f.FullName }
    }
}
$verifyJsonPath = Join-Path $outDir 'verify.json'
$verifyOk = $null
if (Test-Path -LiteralPath $verifyJsonPath) {
    try { $verifyOk = (Get-Content -LiteralPath $verifyJsonPath -Raw -Encoding utf8 | ConvertFrom-Json).ok } catch {}
}
$result = [ordered]@{
    attempt = $Attempt
    exe = $ExePath
    command = $cmdText
    startTime = $start.ToString('o')
    endTime = $end.ToString('o')
    durationSeconds = [Math]::Round(($end - $start).TotalSeconds, 2)
    timeoutSeconds = $TimeoutSeconds
    timedOut = $timedOut
    exitCode = $exitCode
    verifyOk = $verifyOk
    logPath = $logPath
    logExists = (Test-Path -LiteralPath $logPath)
    logBytes = if (Test-Path -LiteralPath $logPath) { (Get-Item -LiteralPath $logPath).Length } else { 0 }
    verifyJsonExists = (Test-Path -LiteralPath $verifyJsonPath)
    captureDir = $outDir
    captureCount = $captures.Count
    captures = $captures
    leftoverProcessesKilled = $leftovers
    postPlayerProcessCount = @(Get-Process -ErrorAction SilentlyContinue | Where-Object { $_.ProcessName -match '^(GreyRidgeFrontline)' }).Count
}
[System.IO.File]::WriteAllText((Join-Path $work 'pc_run_result.json'), ($result | ConvertTo-Json -Depth 6), [System.Text.UTF8Encoding]::new($false))
Write-Output "PC_VERIFY_END attempt=$Attempt exitCode=$exitCode timedOut=$timedOut verifyOk=$verifyOk captures=$($captures.Count) durationSec=$($result.durationSeconds) logBytes=$($result.logBytes)"
exit 0