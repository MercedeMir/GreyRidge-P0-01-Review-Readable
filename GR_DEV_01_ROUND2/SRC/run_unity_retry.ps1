param(
  [string]$Unity = 'E:\Unity\Editors\6000.7.0f1\Editor\Unity.exe',
  [string]$Project = 'E:\Game_AI_Agent\GreyRidgeGame_DEV01',
  [string]$LogBase = 'E:\Game_AI_Agent\GreyRidge\GR_DEV_01\logs\editor\unity_round2_build_pc.log',
  [string[]]$ExtraArgs = @('-grr2build','pc','-grr2buildOut','E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\build'),
  [int]$MaxAttempts = 5,
  [int]$StallSeconds = 90
)
# Runs a Unity batchmode batch job, auto-retrying on the known UDS fatal failure mode of Unity 6000.7.0f1:
#   (a) "Aborting batchmode due to fatal error" (UDS shared state unusable)
#   (b) log stops growing for $StallSeconds while the process is still alive.
# NOTE: "worker timed out connecting with editor" is NOT treated as fatal: it is noisy background log in this
# UDS-degraded environment (workers cannot connect) while shader compilation / build keeps making progress.
$dir = Split-Path -Parent $LogBase
$base = [IO.Path]::GetFileNameWithoutExtension($LogBase)
$attempts = @()
for ($i = 1; $i -le $MaxAttempts; $i++) {
  $log = Join-Path $dir ("{0}_attempt{1}.log" -f $base, $i)
  Remove-Item $log -ErrorAction SilentlyContinue
  $argList = @('-batchmode','-projectPath',$Project) + $ExtraArgs + @('-logFile',$log)
  $p = Start-Process -FilePath $Unity -ArgumentList $argList -PassThru
  $reason = $null
  $lastLen = 0; $lastGrowth = Get-Date
  while (-not $p.HasExited) {
    Start-Sleep -Seconds 5
    if ($p.HasExited) { break }
    if (Test-Path $log) {
      $len = (Get-Item $log).Length
      if ($len -ne $lastLen) { $lastLen = $len; $lastGrowth = Get-Date }
      $txt = Get-Content $log -Tail 30 -ErrorAction SilentlyContinue
      if ($txt -match 'Aborting batchmode due to fatal error') { $reason = 'UDS_FATAL'; break }
    }
    if (((Get-Date) - $lastGrowth).TotalSeconds -gt $StallSeconds) { $reason = 'STALL_NO_LOG_GROWTH'; break }
  }
  if ($reason) {
    "ATTEMPT $i FAILED_REASON=$reason pid=$($p.Id) at $(Get-Date -Format 'HH:mm:ss')"
    & taskkill /F /T /PID $p.Id 2>&1 | Out-Null
    Start-Sleep -Seconds 4
    Get-CimInstance Win32_Process -Filter "Name='Unity.exe' OR Name='AssetImportWorker.exe' OR Name='UnityShaderCompiler.exe' OR Name='UnityPackageManager.exe'" | Where-Object { ([string]$_.CommandLine) -match 'GreyRidgeGame_DEV01' -or $_.Name -eq 'AssetImportWorker.exe' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
    Start-Sleep -Seconds 4
    $attempts += "attempt$i=$reason"
    continue
  }
  $code = $p.ExitCode
  "ATTEMPT $i EXITED code=$code at $(Get-Date -Format 'HH:mm:ss')"
  $attempts += "attempt$i=exit$code"
  if ($code -eq 0) {
    Copy-Item $log $LogBase -Force
    "SUCCESS_LOG=$log"
    "RESULT_ATTEMPTS=$($attempts -join ';')"
    exit 0
  }
  # Non-zero exit is a real failure of the batch method (e.g. compile error) - do not loop blindly on it.
  Copy-Item $log $LogBase -Force
  "FAILED_LOG=$log"
  "RESULT_ATTEMPTS=$($attempts -join ';')"
  exit $code
}
"EXHAUSTED attempts=$($attempts -join ';')"
exit 99