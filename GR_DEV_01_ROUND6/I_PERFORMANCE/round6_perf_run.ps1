param(
  [string]$Exe = 'E:\Game_AI_Agent\GreyRidgeGame_DEV01\Builds\Round6\PC\GreyRidgeFrontline_R6_Win64.exe',
  [int]$Rounds = 3,
  [int]$StartRound = 1,
  [string]$OutRoot = 'E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out'
)
$ErrorActionPreference = 'Stop'
if (-not (Test-Path $Exe)) { throw "exe missing: $Exe" }
for ($i = $StartRound; $i -le $Rounds; $i++) {
  $out = Join-Path $OutRoot ("round6_pc_final_r{0}" -f $i)
  if (Test-Path $out) { Remove-Item -Recurse -Force $out }
  New-Item -ItemType Directory -Force -Path $out | Out-Null
  $json = Join-Path $out 'r4_pc_verify.json'
  $log = Join-Path $out 'player.log'
  $cmd = '"{0}" -grr4VerifyOut "{1}" -screen-fullscreen 1 -screen-width 1920 -screen-height 1080 -window-mode exclusive -logFile "{2}"' -f $Exe, $out, $log
  $t0 = Get-Date
  $res = Invoke-CimMethod -ClassName Win32_Process -MethodName Create -Arguments @{ CommandLine = $cmd }
  "ROUND $i START return=$($res.ReturnValue) pid=$($res.ProcessId) at=$($t0.ToString('HH:mm:ss'))"
  if ($res.ReturnValue -ne 0) { throw "WMI create failed: $($res.ReturnValue)" }
  $pid2 = [int]$res.ProcessId
  $ok = $false
  while (((Get-Date) - $t0).TotalSeconds -lt 220) {
    Start-Sleep -Seconds 5
    if (Test-Path $json) {
      $sz1 = (Get-Item $json).Length
      Start-Sleep -Seconds 2
      if ((Get-Item $json -ErrorAction SilentlyContinue).Length -eq $sz1 -and $sz1 -gt 100) { $ok = $true; break }
    }
  }
  if (-not $ok) {
    Get-Process -Id $pid2 -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
    "ROUND $i FAILED_TIMEOUT elapsed=$([math]::Round(((Get-Date)-$t0).TotalSeconds,1))s"
    continue
  }
  # wait for process exit (bounded)
  $texit = Get-Date
  while ((Get-Process -Id $pid2 -ErrorAction SilentlyContinue) -and ((Get-Date) - $texit).TotalSeconds -lt 40) { Start-Sleep -Seconds 2 }
  $alive = [bool](Get-Process -Id $pid2 -ErrorAction SilentlyContinue)
  if ($alive) { Get-Process -Id $pid2 -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue }
  $j = Get-Content $json -Raw | ConvertFrom-Json
  $rows = $j.perf | ForEach-Object { "{0}: avg={1} max={2}@{3} fps={4}" -f $_.scenario, $_.frameAvgMs, $_.frameMaxMs, $_.maxFrameIndex, $_.fps }
  "ROUND $i DONE elapsed=$([math]::Round(((Get-Date)-$t0).TotalSeconds,1))s jsonSec=$([math]::Round((((Get-Date)-$t0).TotalSeconds),1)) dev=$($j.developmentBuild) allOk=$($j.allOk) forceExit=$alive"
  $rows | ForEach-Object { "  $_" }
  Start-Sleep -Seconds 8
}