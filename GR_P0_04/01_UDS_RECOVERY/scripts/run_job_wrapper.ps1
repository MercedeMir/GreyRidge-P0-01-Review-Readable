param(
    [Parameter(Mandatory = $true)][string]$SpecPath
)
# GR-P0-03 Unity job wrapper.
# Launched via Win32_Process.Create (WMI) so Unity + Unity.DataStore.exe run outside the
# Doubao agent-shell sbox injection chain. Runs Unity synchronously and records its exit code.
$ErrorActionPreference = 'Stop'
$spec = Get-Content -LiteralPath $SpecPath -Raw -Encoding UTF8 | ConvertFrom-Json
$out = [ordered]@{ wrapperPid = $PID; unityPid = $null; wrapperStart = (Get-Date).ToString('o') }
try {
    $argList = @($spec.unityArgs)
    $p = Start-Process -FilePath $spec.unity -ArgumentList $argList -PassThru -WindowStyle Hidden
    $out.unityPid = $p.Id
    $out.unityStart = (Get-Date).ToString('o')
    $p.WaitForExit()
    $out.wrapperEnd = (Get-Date).ToString('o')
    $out.exitCode = $p.ExitCode
} catch {
    $out.wrapperEnd = (Get-Date).ToString('o')
    $out.exitCode = 1
    $out.error = $_.Exception.ToString()
}
[System.IO.File]::WriteAllText($spec.wrapperResultPath, ($out | ConvertTo-Json -Depth 4), [System.Text.UTF8Encoding]::new($false))
if ($null -ne $out.exitCode) { exit ([int]$out.exitCode) } else { exit 1 }