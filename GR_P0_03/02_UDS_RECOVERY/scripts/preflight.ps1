param(
    [string]$Stage = 'before'
)
$ErrorActionPreference = 'Stop'
$project = 'E:\Game_AI_Agent\GreyRidgeGame'
$ev = Join-Path $project 'Docs\Evidence\GR_P0_03'
$work = 'E:\Game_AI_Agent\GreyRidge\P0_03_EVIDENCE'
$pre = Join-Path $ev '00_PREFLIGHT'
New-Item -ItemType Directory -Force -Path $pre | Out-Null

function Sha256File([string]$path) {
    return (Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash
}

# 1. Git baseline
& git -C $project rev-parse HEAD | Set-Content -LiteralPath (Join-Path $pre "git_head_$Stage.txt") -Encoding ascii
& git -C $project branch --show-current | Set-Content -LiteralPath (Join-Path $pre "git_branch_$Stage.txt") -Encoding utf8
& git -C $project status --short | Set-Content -LiteralPath (Join-Path $pre "git_status_short_$Stage.txt") -Encoding utf8
& git -C $project status --porcelain=v1 -uall | Set-Content -LiteralPath (Join-Path $pre "git_status_porcelain_all_$Stage.txt") -Encoding utf8
& git -C $project log -n 8 --oneline | Set-Content -LiteralPath (Join-Path $pre "git_log_top8_$Stage.txt") -Encoding utf8

# 2. Protected files
$protected = [ordered]@{
    'Assets/Settings/PC_RPAsset.asset' = '4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA'
    'Assets/Settings/Mobile_RPAsset.asset' = '78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6'
    'Assets/Settings/UniversalRenderPipelineGlobalSettings.asset' = '72B6D571B2971780BA8E3B035B35BD5DEED303AFD569CA1EC990C1C5578945D5'
    'ProjectSettings/ProjectSettings.asset' = '6093151177C6E94AA997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541'
    'ProjectSettings/EditorBuildSettings.asset' = '47F29A1ADAB4671A84572EC231F4CA842DC486647187AF466DA779CBE648C5C6'
    'BuildConfig/version-counter.json' = '397FC0986C024DFE713AFF91F1B982AF660BA0744DB3C4F0101E0DADFB4C8709'
    'Assets/_Project/Scenes/00_MainMenu.unity' = '61000FD4E26206D3B5769A8596C4540FE00AB1A2FA6BB0866C82DCF6CFF34270'
    'Assets/_Project/Scenes/01_GreyboxBattle.unity' = '368C53C5CCC9129BCB9BF8B96286503283F7EDDA480B9CAC01D05D1D4B74EEB7'
}
$rows = @()
foreach ($rel in $protected.Keys) {
    $p = Join-Path $project $rel
    $exists = Test-Path -LiteralPath $p
    $bytes = if ($exists) { (Get-Item -LiteralPath $p).Length } else { -1 }
    $sha = if ($exists) { Sha256File $p } else { 'MISSING' }
    $rows += [pscustomobject]@{
        path = $rel
        expected_sha256 = $protected[$rel]
        actual_sha256 = $sha
        status = if ($exists -and $sha -eq $protected[$rel]) { 'MATCH' } else { 'MISMATCH' }
        bytes = $bytes
    }
}
$rows | Export-Csv -LiteralPath (Join-Path $pre "protected_hashes_$Stage.csv") -NoTypeInformation -Encoding utf8

# 3. Preexisting workspace snapshot (25 historical paths, tracked individually)
$preexisting = @(
    'Assets/Editor/P0Verification.meta',
    'Assets/Editor/P0Verification/GreyRidgeP0Build.cs',
    'Assets/Editor/P0Verification/GreyRidgeP0Build.cs.meta',
    'Docs/Evidence/VISUAL14E',
    'Tools/Blender/V14_ArmorFactory/AR_ArmorFactory_master.bak18_r14.blend',
    'Tools/Blender/V14_ArmorFactory/NOTES_VISUAL14E_R14.md',
    'Tools/Blender/V14_ArmorFactory/exports/occlusion8_r14.txt',
    'Tools/Blender/V14_ArmorFactory/review/07_rework/clay15_r14',
    'Tools/Blender/V14_ArmorFactory/review/07_rework/lookdev16_r14',
    'Tools/Blender/V14_ArmorFactory/scripts_local/diag_count.py',
    'Tools/Blender/V14_ArmorFactory/scripts_local/probe_bbox_y.py',
    'Tools/Blender/V14_ArmorFactory/scripts_local/probe_occlusion8.py',
    'Tools/Blender/V14_ArmorFactory/scripts_local/probe_sky_diag.py',
    'Tools/Blender/V14_ArmorTex/build_log_r14.txt',
    'Tools/Blender/V14_ArmorTex/build_log_r14b.txt',
    'Tools/Blender/V14_ArmorTex/build_manifest_r14.py',
    'Tools/Blender/V14_ArmorTex/make_before_after_r14.py',
    'Tools/Blender/V14_ArmorTex/out_14c_backup',
    'Tools/Blender/V14_ArmorTex/out_14d_r13_backup',
    'Tools/Blender/V14_ArmorTex/out_14d_r1_backup',
    'Tools/Blender/V14_ArmorTex/preview/14e_r14',
    'Tools/Blender/V15A_ArtilleryTex/out/unity',
    'Tools/Blender/V15B_ResearchCenter/AR_ResearchCenter_final.blend1',
    'Tools/Blender/V15B_ResearchCenter/AR_ResearchCenter_master.blend1',
    'Tools/Blender/V15B_ResearchCenter/build/__pycache__',
    'Tools/Blender/V15B_ResearchCenterTex/out/unity'
)
$snapRows = @()
foreach ($rel in $preexisting) {
    $full = Join-Path $project ($rel -replace '/', '\')
    if (-not (Test-Path -LiteralPath $full)) {
        $snapRows += [pscustomobject]@{ original_path = $rel; rel_file = ''; kind = 'missing'; bytes = -1; sha256 = 'MISSING'; mtime_utc = '' }
        continue
    }
    $item = Get-Item -LiteralPath $full -Force
    if ($item.PSIsContainer) {
        $snapRows += [pscustomobject]@{ original_path = $rel; rel_file = '.'; kind = 'dir'; bytes = 0; sha256 = ''; mtime_utc = $item.LastWriteTimeUtc.ToString('o') }
        foreach ($f in (Get-ChildItem -LiteralPath $full -Recurse -File -Force | Sort-Object FullName)) {
            $r = $f.FullName.Substring($full.Length).TrimStart('\')
            $snapRows += [pscustomobject]@{ original_path = $rel; rel_file = $r; kind = 'file'; bytes = $f.Length; sha256 = Sha256File $f.FullName; mtime_utc = $f.LastWriteTimeUtc.ToString('o') }
        }
    } else {
        $snapRows += [pscustomobject]@{ original_path = $rel; rel_file = ''; kind = 'file'; bytes = $item.Length; sha256 = Sha256File $item.FullName; mtime_utc = $item.LastWriteTimeUtc.ToString('o') }
    }
}
$snapRows | Export-Csv -LiteralPath (Join-Path $pre "preexisting_workspace_snapshot_$Stage.csv") -NoTypeInformation -Encoding utf8

# 4. Process snapshot
$procRows = @()
Get-CimInstance Win32_Process | Where-Object { $_.Name -match 'Unity|DataStore|AssetImport|ShaderCompiler|bee_backend|il2cpp|adb|GreyRidgeFrontline' } | ForEach-Object {
    $procRows += [pscustomobject]@{ pid = $_.ProcessId; name = $_.Name; creation = $_.CreationDate; cmd = $_.CommandLine }
}
$procRows | Export-Csv -LiteralPath (Join-Path $pre "processes_unity_family_$Stage.csv") -NoTypeInformation -Encoding utf8

# 5. DataStore / Library state inventory
$ds = Join-Path $project 'Library\DataStore'
$dsFiles = @(Get-ChildItem -LiteralPath $ds -Recurse -File -Force -ErrorAction SilentlyContinue)
$dsInfo = [ordered]@{
    capturedAt = (Get-Date).ToString('o')
    dataStoreExists = (Test-Path -LiteralPath $ds)
    fileCount = $dsFiles.Count
    totalBytes = ($dsFiles | Measure-Object Length -Sum).Sum
    topLevel = @()
    keyFiles = @()
}
foreach ($f in (Get-ChildItem -LiteralPath $ds -Force -ErrorAction SilentlyContinue | Sort-Object Name)) {
    $dsInfo.topLevel += [ordered]@{ name = $f.Name; isDir = $f.PSIsContainer; bytes = if ($f.PSIsContainer) { 0 } else { $f.Length }; lastWriteTime = $f.LastWriteTime.ToString('o'); attributes = $f.Attributes.ToString() }
}
foreach ($name in 'uds.db','uds.db-lock','uds.lock') {
    $p = Join-Path $ds $name
    if (Test-Path -LiteralPath $p) {
        $f = Get-Item -LiteralPath $p -Force
        $dsInfo.keyFiles += [ordered]@{ name = $name; bytes = $f.Length; attributes = $f.Attributes.ToString(); sha256 = Sha256File $p; lastWriteTime = $f.LastWriteTime.ToString('o') }
    }
}
$dsInfo | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $pre "datastore_state_$Stage.json") -Encoding utf8
$dsFiles | Select-Object @{n='rel';e={$_.FullName.Substring($ds.Length).TrimStart('\')}},Length,LastWriteTimeUtc,Attributes | Export-Csv -LiteralPath (Join-Path $pre "datastore_files_$Stage.csv") -NoTypeInformation -Encoding utf8

# 6. Copy current UDS logs for forensics
$logDst = Join-Path $pre "uds_logs_$Stage"
New-Item -ItemType Directory -Force -Path $logDst | Out-Null
foreach ($n in 'UDS-Service.log','UDS-Service-prev.log','Editor-UDS.log','Editor-UDS-prev.log','AssetImportWorkerHW0.log','AssetImportWorkerHW0-UDS.log','AssetImportWorkerHW0-prev.log','AssetImportWorkerHW0-UDS-prev.log','upm.log') {
    $p = Join-Path $project "Logs\$n"
    if (Test-Path -LiteralPath $p) { Copy-Item -LiteralPath $p -Destination (Join-Path $logDst $n) -Force }
}

# 7. Disk / OS / Unity environment snapshot
$envInfo = [ordered]@{
    capturedAt = (Get-Date).ToString('o')
    computer = $env:COMPUTERNAME
    user = $env:USERNAME
    os = (Get-CimInstance Win32_OperatingSystem | Select-Object Caption,Version,BuildNumber | Format-List | Out-String).Trim()
    unityExe = 'E:\Unity\Editors\6000.7.0f1\Editor\Unity.exe'
    unityVersionMarker = (Get-Item -LiteralPath 'E:\Unity\Editors\6000.7.0f1\Editor\Unity.exe').VersionInfo.FileVersion
    adbPresent = [bool](Get-Command adb.exe -ErrorAction SilentlyContinue)
}
$envInfo | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $pre "environment_$Stage.json") -Encoding utf8

Write-Output "PREFLIGHT_DONE stage=$Stage protected=$(($rows | Where-Object status -eq 'MATCH').Count)/$($rows.Count) preexistingRows=$($snapRows.Count) dsFiles=$($dsFiles.Count) dsBytes=$($dsInfo.totalBytes) unityProcs=$($procRows.Count)"