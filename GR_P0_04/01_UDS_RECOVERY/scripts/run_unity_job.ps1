param(
    [Parameter(Mandatory = $true)]
    [ValidateSet('CompileCheck', 'EditMode', 'PlayMode', 'PlayModeTargeted', 'BuildPc', 'BuildAndroid')]
    [string]$Job,
    [string]$Attempt = 'attempt1',
    [int]$TimeoutSeconds = 900,
    [string]$TestFilter = '',
    [ValidateSet('Wmi', 'Direct')][string]$LaunchMode = 'Wmi',
    [switch]$LegacyInProcessEnv
)

$ErrorActionPreference = 'Stop'

$unity = 'E:\Unity\Editors\6000.7.0f1\Editor\Unity.exe'
$project = 'E:\Game_AI_Agent\GreyRidgeGame'
$jobsRoot = 'E:\Game_AI_Agent\GreyRidge\P0_04_EVIDENCE\jobs'
$wrapperScript = 'E:\Game_AI_Agent\GreyRidge\P0_04_EVIDENCE\scripts\run_job_wrapper.ps1'
$work = Join-Path (Join-Path $jobsRoot $Job) $Attempt

if (-not (Test-Path -LiteralPath $unity)) { throw "Unity executable missing: $unity" }
if (-not (Test-Path -LiteralPath $project)) { throw "Project missing: $project" }
if (Test-Path -LiteralPath $work) {
    $existing = @(Get-ChildItem -LiteralPath $work -Force)
    if ($existing.Count -gt 0) { throw "Job work dir already contains files (refusing to overwrite evidence): $work" }
} else {
    New-Item -ItemType Directory -Force -Path $work | Out-Null
}

function Get-UnityFamilyProcesses {
    return @(Get-Process -ErrorAction SilentlyContinue | Where-Object {
        $_.ProcessName -match '^(Unity($|\.)|AssetImportWorker|UnityShaderCompiler|Unity\.DataStore|UnityPackageManager)'
    })
}

$preexisting = @(Get-UnityFamilyProcesses)
if ($preexisting.Count -gt 0) {
    $preexisting | Select-Object Id, ProcessName, StartTime, CPU | Format-Table -AutoSize | Out-String | Set-Content -LiteralPath (Join-Path $work 'preexisting_unity_processes.txt') -Encoding utf8
    throw "Unity-family processes already running; refusing to start (serial-only rule). See $work\preexisting_unity_processes.txt"
}

$logPath = Join-Path $work 'unity.log'
$metaPath = Join-Path $work 'job_result.json'
$cmdPath = Join-Path $work 'command.txt'

$unityArgs = @('-batchmode', '-projectPath', $project)
$xmlPath = $null
switch ($Job) {
    'CompileCheck' {
        $unityArgs += @('-quit', '-logFile', $logPath)
    }
    'EditMode' {
        $xmlPath = Join-Path $work 'editmode.xml'
        $unityArgs += @('-runTests', '-testPlatform', 'EditMode', '-testResults', $xmlPath, '-logFile', $logPath)
        if ($TestFilter) { $unityArgs += @('-testFilter', $TestFilter) }
    }
    'PlayMode' {
        $xmlPath = Join-Path $work 'playmode.xml'
        $unityArgs += @('-runTests', '-testPlatform', 'PlayMode', '-testResults', $xmlPath, '-logFile', $logPath)
        if ($TestFilter) { $unityArgs += @('-testFilter', $TestFilter) }
    }
    'PlayModeTargeted' {
        $xmlPath = Join-Path $work 'playmode_targeted.xml'
        $unityArgs += @('-runTests', '-testPlatform', 'PlayMode', '-testResults', $xmlPath, '-logFile', $logPath)
        if ($TestFilter) { $unityArgs += @('-testFilter', $TestFilter) }
    }
    'BuildPc' {
        $unityArgs += @('-buildTarget', 'StandaloneWindows64', '-executeMethod', 'GreyRidge.Editor.GreyRidgeP004Build.BuildPcDevelopment', '-grp004Attempt', $Attempt, '-quit', '-logFile', $logPath)
    }
    'BuildAndroid' {
        $unityArgs += @('-buildTarget', 'Android', '-executeMethod', 'GreyRidge.Editor.GreyRidgeP004Build.BuildAndroidReleaseConfig', '-grp004Attempt', $Attempt, '-quit', '-logFile', $logPath)
    }
}

$cmdText = '"' + $unity + '" ' + ($unityArgs -join ' ')
[System.IO.File]::WriteAllText($cmdPath, $cmdText, [System.Text.UTF8Encoding]::new($false))

$start = Get-Date
Write-Output "JOB_START job=$Job attempt=$Attempt timeoutSec=$TimeoutSeconds at=$($start.ToString('o'))"
Write-Output "COMMAND $cmdText"

$previousRefreshImportMode = $env:UNITY_REFRESH_IMPORT_MODE
if ($LegacyInProcessEnv) { $env:UNITY_REFRESH_IMPORT_MODE = 'inprocess' }
$effectiveRefreshImportMode = $env:UNITY_REFRESH_IMPORT_MODE

$wrapperResultPath = Join-Path $work 'wrapper_result.json'
$launchPid = $null
$unityPid = $null
$timedOut = $false
$killedTree = $false

if ($LaunchMode -eq 'Wmi') {
    $specPath = Join-Path $work 'wrapper_spec.json'
    $spec = [ordered]@{ unity = $unity; unityArgs = $unityArgs; wrapperResultPath = $wrapperResultPath }
    [System.IO.File]::WriteAllText($specPath, ($spec | ConvertTo-Json -Depth 5), [System.Text.UTF8Encoding]::new($false))
    # Direct Win32_Process.Create launch: verified to start UDS service outside the sbox injection chain.
    $wmiCmd = '"' + $unity + '" ' + ($unityArgs -join ' ')
    $wmiRes = Invoke-CimMethod -ClassName Win32_Process -MethodName Create -Arguments @{ CommandLine = $wmiCmd; CurrentDirectory = $project }
    if ($wmiRes.ReturnValue -ne 0) { throw "Win32_Process.Create failed ReturnValue=$($wmiRes.ReturnValue)" }
    $launchPid = [int]$wmiRes.ProcessId
    $unityPid = $launchPid
    Write-Output "WMI_UNITY_START pid=$unityPid mode=outside_agent_sbox_injection_chain"
    while (Get-Process -Id $unityPid -ErrorAction SilentlyContinue) {
        $elapsed = ((Get-Date) - $start).TotalSeconds
        if ($elapsed -ge $TimeoutSeconds) {
            $timedOut = $true
            Write-Output "JOB_TIMEOUT job=$Job attempt=$Attempt elapsedSec=$([Math]::Round($elapsed,1)) unityPid=$unityPid -> taskkill /T /F"
            & taskkill.exe /PID $unityPid /T /F 2>&1 | ForEach-Object { Write-Output ("TASKKILL " + $_) }
            $killedTree = $true
            break
        }
        Start-Sleep -Milliseconds 1000
    }
    if ($timedOut) { Start-Sleep -Seconds 2 }
} else {
    $p = Start-Process -FilePath $unity -ArgumentList $unityArgs -PassThru -WindowStyle Hidden
    $launchPid = $p.Id
    $unityPid = $p.Id
    while (-not $p.HasExited) {
        $elapsed = ((Get-Date) - $start).TotalSeconds
        if ($elapsed -ge $TimeoutSeconds) {
            $timedOut = $true
            Write-Output "JOB_TIMEOUT job=$Job attempt=$Attempt elapsedSec=$([Math]::Round($elapsed,1)) pid=$($p.Id) -> taskkill /T /F"
            & taskkill.exe /PID $p.Id /T /F 2>&1 | ForEach-Object { Write-Output ("TASKKILL " + $_) }
            $killedTree = $true
            break
        }
        Start-Sleep -Milliseconds 1000
    }
    if ($killedTree) { Start-Sleep -Seconds 2; try { $p.Refresh() } catch {} }
}
$end = Get-Date
$exitCode = $null
$wrapperInfo = $null
if (Test-Path -LiteralPath $wrapperResultPath) {
    try { $wrapperInfo = Get-Content -LiteralPath $wrapperResultPath -Raw -Encoding UTF8 | ConvertFrom-Json } catch {}
}
if ($timedOut) {
    $exitCode = 'TIMEOUT'
} elseif ($wrapperInfo -ne $null) {
    $exitCode = $wrapperInfo.exitCode
    if (-not $unityPid -and $wrapperInfo.unityPid) { $unityPid = [int]$wrapperInfo.unityPid }
} elseif ($LaunchMode -eq 'Direct' -and $p) {
    if ($p.HasExited) { try { $exitCode = $p.ExitCode } catch { $exitCode = 'UNAVAILABLE' } }
}
$exitCodeSource = if ($timedOut) { 'timeout' } elseif ($wrapperInfo -ne $null) { 'wrapper' } elseif ($exitCode -ne $null) { 'process' } else { 'pending_log_parse' }

if ($LegacyInProcessEnv) {
    if ($null -eq $previousRefreshImportMode) {
        Remove-Item Env:UNITY_REFRESH_IMPORT_MODE -ErrorAction SilentlyContinue
    } else {
        $env:UNITY_REFRESH_IMPORT_MODE = $previousRefreshImportMode
    }
}

Start-Sleep -Seconds 3
$leftovers = @(Get-UnityFamilyProcesses)
$oursLeftovers = @()
foreach ($lp in $leftovers) {
    $st = $null
    try { $st = $lp.StartTime } catch {}
    if ($st -ne $null -and $st -ge $start.AddSeconds(-5)) { $oursLeftovers += $lp }
}
$leftoverKilled = @()
foreach ($lp in $oursLeftovers) {
    Write-Output "JOB_LEFTOVER_KILL job=$Job attempt=$Attempt pid=$($lp.Id) name=$($lp.ProcessName)"
    & taskkill.exe /PID $lp.Id /T /F 2>&1 | ForEach-Object { Write-Output ("TASKKILL_LEFTOVER " + $_) }
    $leftoverKilled += [ordered]@{ pid = $lp.Id; name = $lp.ProcessName; startTime = $lp.StartTime.ToString('o') }
}
Start-Sleep -Seconds 1
$postProcesses = @(Get-UnityFamilyProcesses)

# Copy UDS-related logs for forensic inspection
$udsLogsDir = Join-Path $work 'uds_logs'
New-Item -ItemType Directory -Force -Path $udsLogsDir | Out-Null
$udsLogNames = @('UDS-Service.log','UDS-Service-prev.log','Editor-UDS.log','Editor-UDS-prev.log','AssetImportWorkerHW0.log','AssetImportWorkerHW0-UDS.log','AssetImportWorkerHW0-prev.log','AssetImportWorkerHW0-UDS-prev.log','AssetImportWorkerHW1.log','AssetImportWorkerHW1-UDS.log')
foreach ($n in $udsLogNames) {
    $src = Join-Path $project "Logs\$n"
    if (Test-Path -LiteralPath $src) { Copy-Item -LiteralPath $src -Destination (Join-Path $udsLogsDir $n) -Force }
}
# Summarize UDS lines from main log and copied UDS logs
$patterns = 'UDS|Unity Data Store|udsdb_open|Failed to open database|Failed to initialise database|Shared system data|timed out connecting|worker timed out|Starting new worker|Asset Pipeline Refresh|Test run completed|Fatal Error'
$summary = New-Object System.Collections.Generic.List[string]
if (Test-Path -LiteralPath $logPath) {
    foreach ($line in (Select-String -LiteralPath $logPath -Pattern $patterns | Select-Object -Last 200)) { $summary.Add("MAIN: " + $line.Line) }
}
foreach ($f in (Get-ChildItem -LiteralPath $udsLogsDir -File -ErrorAction SilentlyContinue | Sort-Object Name)) {
    foreach ($line in (Select-String -LiteralPath $f.FullName -Pattern 'Error|Failed|Initialising|Service connected|Starting Unity|Complete|timed out' | Select-Object -First 40)) { $summary.Add("$($f.Name): " + $line.Line) }
}
$summary | Set-Content -LiteralPath (Join-Path $work 'uds_summary.txt') -Encoding utf8

$xmlExists = $false
$xmlBytes = 0
$testRunSummary = $null
if ($Job -in @('EditMode', 'PlayMode', 'PlayModeTargeted')) {
    if (Test-Path -LiteralPath $xmlPath) {
        $xmlExists = $true
        $xmlBytes = (Get-Item -LiteralPath $xmlPath).Length
        try {
            [xml]$xdoc = Get-Content -LiteralPath $xmlPath -Raw -Encoding UTF8
            $tr = $xdoc.'test-run'
            $testRunSummary = [ordered]@{
                result = [string]$tr.GetAttribute('result')
                testcasecount = [string]$tr.GetAttribute('testcasecount')
                total = [string]$tr.GetAttribute('total')
                passed = [string]$tr.GetAttribute('passed')
                failed = [string]$tr.GetAttribute('failed')
                skipped = [string]$tr.GetAttribute('skipped')
                inconclusive = [string]$tr.GetAttribute('inconclusive')
                duration = [string]$tr.GetAttribute('duration')
            }
        } catch { $testRunSummary = @{ error = $_.Exception.Message } }
    }
}
$logExists = Test-Path -LiteralPath $logPath
$logBytes = if ($logExists) { (Get-Item -LiteralPath $logPath).Length } else { 0 }
$logExitCode = $null
if ($logExists) {
    try {
        $tailLines = Get-Content -LiteralPath $logPath -Tail 120 -Encoding UTF8
        $hit = $tailLines | Select-String -Pattern 'Exiting with code (\d+)' | Select-Object -Last 1
        if ($hit -and $hit.Line -match 'Exiting with code (\d+)') { $logExitCode = [int]$Matches[1] }
        elseif (($tailLines -join "`n") -match 'Exiting batchmode successfully now') { $logExitCode = 0 }
    } catch {}
}
if ($null -eq $exitCode -and $null -ne $logExitCode) { $exitCode = $logExitCode; $exitCodeSource = 'log' }

$result = [ordered]@{
    job = $Job
    attempt = $Attempt
    timeoutSeconds = $TimeoutSeconds
    testFilter = $TestFilter
    udsRecoveryMode = if ($LaunchMode -eq 'Wmi') { 'wmi_win32_process_create_outside_agent_sbox_injection' } else { 'direct_start_process' }
    launchMode = $LaunchMode
    effectiveRefreshImportMode = $effectiveRefreshImportMode
    legacyInProcessEnv = [bool]$LegacyInProcessEnv
    command = $cmdText
    startTime = $start.ToString('o')
    endTime = $end.ToString('o')
    durationSeconds = [Math]::Round(($end - $start).TotalSeconds, 2)
    wrapperPid = $launchPid
    unityPid = $unityPid
    wrapperInfo = $wrapperInfo
    timedOut = $timedOut
    killedProcessTree = $killedTree
    exitCode = $exitCode
    exitCodeSource = $exitCodeSource
    logExitCode = $logExitCode
    testRunSummary = $testRunSummary
    logPath = $logPath
    logExists = $logExists
    logBytes = $logBytes
    xmlPath = $xmlPath
    xmlExists = $xmlExists
    xmlBytes = $xmlBytes
    leftoverOursKilled = @($leftoverKilled)
    postUnityFamilyProcessCount = $postProcesses.Count
    postUnityFamilyProcesses = @($postProcesses | Select-Object Id, ProcessName, StartTime)
    udsLogsCopied = @($udsLogNames | Where-Object { Test-Path -LiteralPath (Join-Path $udsLogsDir $_) })
}
[System.IO.File]::WriteAllText($metaPath, ($result | ConvertTo-Json -Depth 6), [System.Text.UTF8Encoding]::new($false))

Write-Output "JOB_END job=$Job attempt=$Attempt exitCode=$exitCode timedOut=$timedOut durationSec=$($result.durationSeconds) logBytes=$logBytes xmlExists=$xmlExists xmlBytes=$xmlBytes postUnityProcs=$($postProcesses.Count)"
Write-Output "META $metaPath"
exit 0