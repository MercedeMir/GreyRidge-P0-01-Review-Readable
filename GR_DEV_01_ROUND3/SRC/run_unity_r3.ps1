param(
  [Parameter(Mandatory=$true)][string]$LogBase,
  [Parameter(Mandatory=$true)][string[]]$ExtraArgs,
  [int]$MaxAttempts = 3,
  [int]$StallSeconds = 150,
  [int]$WaitSeconds = 270,
  [switch]$Quit
)
$Unity = 'E:\Unity\Editors\6000.7.0f1\Editor\Unity.exe'
$Project = 'E:\Game_AI_Agent\GreyRidgeGame_DEV01'
$dir = Split-Path -Parent $LogBase
$base = [IO.Path]::GetFileNameWithoutExtension($LogBase)
New-Item -ItemType Directory -Force -Path $dir | Out-Null
for ($i = 1; $i -le $MaxAttempts; $i++) {
  $log = Join-Path $dir ("{0}_attempt{1}.log" -f $base, $i)
  Remove-Item $log -ErrorAction SilentlyContinue
  $argList = @('-batchmode','-projectPath',$Project) + $ExtraArgs + @('-logFile',$log)
  if ($Quit) { $argList += '-quit' }
  $p = Start-Process -FilePath $Unity -ArgumentList $argList -PassThru
  $reason = $null
  $lastLen = 0; $lastGrowth = Get-Date; $start = Get-Date
  while (-not $p.HasExited) {
    Start-Sleep -Seconds 4
    if ($p.HasExited) { break }
    if (Test-Path $log) {
      $len = (Get-Item $log).Length
      if ($len -ne $lastLen) { $lastLen = $len; $lastGrowth = Get-Date }
      if ($len -gt 0) {
        $tail = Get-Content $log -Tail 6 -ErrorAction SilentlyContinue
        if ($tail -match 'Aborting batchmode due to fatal error') { $reason = 'UDS_FATAL'; break }
      }
    }
    if (((Get-Date) - $lastGrowth).TotalSeconds -gt $StallSeconds) { $reason = 'STALL_NO_LOG_GROWTH'; break }
    if (((Get-Date) - $start).TotalSeconds -gt $WaitSeconds) { $reason = 'WAIT_LIMIT_TOOL'; break }
  }
  if ($reason -eq 'WAIT_LIMIT_TOOL') {
    "STILL_RUNNING pid=$($p.Id) log=$log logLen=$((Get-Item $log -ErrorAction SilentlyContinue).Length)";
    exit 10
  }
  if ($reason) {
    "ATTEMPT $i FAILED_REASON=$reason pid=$($p.Id)"
    & taskkill /F /T /PID $p.Id 2>&1 | Out-Null
    Start-Sleep -Seconds 4
    Get-CimInstance Win32_Process -Filter "Name='Unity.exe' OR Name='AssetImportWorker.exe' OR Name='UnityShaderCompiler.exe' OR Name='UnityPackageManager.exe'" | Where-Object { ([string]$_.CommandLine) -match 'GreyRidgeGame_DEV01' -or $_.Name -eq 'AssetImportWorker.exe' } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
    Start-Sleep -Seconds 4
    continue
  }
  $code = $p.ExitCode
  "ATTEMPT $i EXITED code=$code log=$log logLen=$((Get-Item $log -ErrorAction SilentlyContinue).Length) elapsed=$([math]::Round(((Get-Date)-$start).TotalSeconds,1))s"
  exit $code
}
exit 1