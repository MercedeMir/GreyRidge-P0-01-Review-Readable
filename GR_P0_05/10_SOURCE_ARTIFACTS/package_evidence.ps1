$ErrorActionPreference = 'Stop'
$proj = 'E:\Game_AI_Agent\GreyRidgeGame'
$evWork = 'E:\Game_AI_Agent\GreyRidge\P0_05_EVIDENCE'
$out = Join-Path $proj 'Docs\Evidence\GR_P0_05'
$cap = Join-Path $evWork 'pc_run\attempt8\captures'

function NewDir([string]$p) { New-Item -ItemType Directory -Force -Path $p | Out-Null }
function CopyCount([string]$src, [string]$dstDir) {
    NewDir $dstDir
    Copy-Item -LiteralPath $src -Destination $dstDir -Force
    return 1
}
function Sha([string]$p) { return (Get-FileHash -LiteralPath $p -Algorithm SHA256).Hash }

$dirs = @(
    '01_LIGHTING_AB','02_HIGHLAND','03_HOUSES','04_ROAD_MATERIALS','05_RUINS_CRATERS_VEGETATION',
    '06_R4_IN_SCENE','07_HUD_AND_FLOW','08_TESTS','09_WINDOWS_BUILD_RUN','10_SOURCE_ARTIFACTS',
    '11_GIT_PROTECTION','12_HASHES'
)
foreach ($d in $dirs) { NewDir (Join-Path $out $d) }

# ---------- 1. distribute all 114 PNG captures ----------
$pngs = Get-ChildItem -LiteralPath $cap -File -Filter '*.png' | Sort-Object Name
$counts = @{}
foreach ($p in $pngs) {
    $n = $p.Name
    $cat = ''
    if ($n -like 'AB_*') { $cat = '01_LIGHTING_AB' }
    elseif ($n -like 'ENV_highland_*') { $cat = '02_HIGHLAND' }
    elseif ($n -like 'ENV_house_*' -or $n -like 'ENV_houses_*') { $cat = '03_HOUSES' }
    elseif ($n -like 'ENV_road_*' -or $n -like 'ENV_material_*') { $cat = '04_ROAD_MATERIALS' }
    elseif ($n -like 'ENV_ruin_*' -or $n -like 'ENV_crater_*' -or $n -like 'ENV_vegetation_*') { $cat = '05_RUINS_CRATERS_VEGETATION' }
    elseif ($n -like 'V14_R4_*' -or $n -like 'V15A_R4_*' -or $n -like 'V15B_R4_*' -or $n -like 'BF_*' -or $n -like 'ENV_blue_red_battlefield_wide*') { $cat = '06_R4_IN_SCENE' }
    elseif ($n -like 'PC_run_*') { $cat = '07_HUD_AND_FLOW' }
    else { $cat = '04_ROAD_MATERIALS' }
    CopyCount $p.FullName (Join-Path $out $cat) | Out-Null
    $counts[$cat] = 1 + [int]$counts[$cat]
}
foreach ($f in 'verify.json','verify.log') {
    $src = Join-Path $cap $f
    if (Test-Path -LiteralPath $src) { CopyCount $src (Join-Path $out '09_WINDOWS_BUILD_RUN\pc_run_attempt8') | Out-Null }
}

# ---------- 2. side-by-side A/B composites ----------
Add-Type -AssemblyName System.Drawing
$abBases = @('AB_1280x720_overview','AB_1600x900_overview','AB_1280x720_building_closeup','AB_1280x720_road','AB_1280x720_vegetation','AB_1280x720_ruins')
foreach ($b in $abBases) {
    $a = Join-Path $cap ($b + '_Legacy_P0_04.png')
    $c = Join-Path $cap ($b + '_P0_05.png')
    if (-not ((Test-Path -LiteralPath $a) -and (Test-Path -LiteralPath $c))) { continue }
    $ia = [System.Drawing.Image]::FromFile($a); $ic = [System.Drawing.Image]::FromFile($c)
    $halfW = 800; $halfH = [int]($halfW * $ia.Height / $ia.Width)
    if ($halfH -gt 450) { $halfW = 640; $halfH = 360 }
    $bmp = New-Object System.Drawing.Bitmap ($halfW * 2 + 8), $halfH
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.Clear([System.Drawing.Color]::FromArgb(20,20,20)); $g.InterpolationMode = 'HighQualityBicubic'
    $g.DrawImage($ia, 0, 0, $halfW, $halfH)
    $g.DrawImage($ic, $halfW + 8, 0, $halfW, $halfH)
    $g.Dispose(); $ia.Dispose(); $ic.Dispose()
    $bmp.Save((Join-Path $out ('01_LIGHTING_AB\side_by_side_' + $b + '.png')), [System.Drawing.Imaging.ImageFormat]::Png)
    $bmp.Dispose()
}

# ---------- 3. tests & logs ----------
$t = Join-Path $out '08_TESTS'
NewDir (Join-Path $t 'editmode_attempt1'); NewDir (Join-Path $t 'playmode_targeted_attempt1'); NewDir (Join-Path $t 'playmode_full_attempt1_FAILED'); NewDir (Join-Path $t 'playmode_full_attempt2')
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\EditMode\attempt1\editmode.xml') -Destination (Join-Path $t 'editmode_attempt1\editmode.xml') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\EditMode\attempt1\job_result.json') -Destination (Join-Path $t 'editmode_attempt1\job_result.json') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\EditMode\attempt1\unity.log') -Destination (Join-Path $t 'editmode_attempt1\unity.log') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\PlayModeTargeted\attempt1\playmode_targeted.xml') -Destination (Join-Path $t 'playmode_targeted_attempt1\playmode_targeted.xml') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\PlayModeTargeted\attempt1\job_result.json') -Destination (Join-Path $t 'playmode_targeted_attempt1\job_result.json') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\PlayModeTargeted\attempt1\unity.log') -Destination (Join-Path $t 'playmode_targeted_attempt1\unity.log') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\PlayMode\attempt1\playmode.xml') -Destination (Join-Path $t 'playmode_full_attempt1_FAILED\playmode.xml') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\PlayMode\attempt1\job_result.json') -Destination (Join-Path $t 'playmode_full_attempt1_FAILED\job_result.json') -Force
$x1 = [xml](Get-Content -LiteralPath (Join-Path $evWork 'jobs\PlayMode\attempt1\playmode.xml') -Raw)
$failLines = @('# GR-P0-05 Full PlayMode attempt1 FAILURE RECORD (preserved, not deleted)', '')
foreach ($tc in $x1.SelectNodes("//test-case[@result!='Passed']")) {
    $msg = ($tc.failure.message.'#cdata-section' -replace "`r?`n", ' ')
    $failLines += ("FAILED: " + $tc.fullname)
    $failLines += ("reason: " + $msg)
}
$failLines += ''
$failLines += 'Root cause: PC build script GreyRidgeP005Build.cs set PlayerSettings.bundleVersion=0.44-p0-05-pc-verify and other PlayerSettings in-memory; Unity 6000.7 persisted them into ProjectSettings/ProjectSettings.asset on exit.'
$failLines += 'The menu test expects Chinese-only version label (no A-Za-z). Fix: restored ProjectSettings.asset to P0-05 baseline 6093151177C6E94A997D4F3E60072599AF50F94E9F378DFFD9DDF6E92D2C541 and added try/finally restoration of all PlayerSettings fields in GreyRidgeP005Build.cs. Re-run = playmode_full_attempt2 (71/71 PASS).'
Set-Content -LiteralPath (Join-Path $t 'playmode_full_attempt1_FAILED\failure_record.txt') -Value $failLines -Encoding utf8
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\PlayMode\attempt2\playmode.xml') -Destination (Join-Path $t 'playmode_full_attempt2\playmode.xml') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\PlayMode\attempt2\job_result.json') -Destination (Join-Path $t 'playmode_full_attempt2\job_result.json') -Force
$inLog = Join-Path $evWork 'jobs\PlayMode\attempt2\unity.log'
$gzLog = Join-Path $t 'playmode_full_attempt2\unity.log.gz'
if (Test-Path -LiteralPath $gzLog) { Remove-Item -LiteralPath $gzLog -Force }
$inFs = [System.IO.File]::OpenRead($inLog); $outFs = [System.IO.File]::Create($gzLog); $gz = New-Object System.IO.Compression.GZipStream($outFs, [System.IO.Compression.CompressionLevel]::Optimal); $inFs.CopyTo($gz); $gz.Dispose(); $outFs.Dispose(); $inFs.Dispose()

# ---------- 4. Windows build / run ----------
$w = Join-Path $out '09_WINDOWS_BUILD_RUN'
NewDir (Join-Path $w 'build_attempt9'); NewDir (Join-Path $w 'pc_run_attempt8')
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\BuildPc\attempt9\unity.log') -Destination (Join-Path $w 'build_attempt9\unity.log') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'jobs\BuildPc\attempt9\job_result.json') -Destination (Join-Path $w 'build_attempt9\job_result.json') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'builds\PC\attempt9\pc-build-record.json') -Destination (Join-Path $w 'build_attempt9\pc-build-record.json') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'pc_run\attempt8\player.log') -Destination (Join-Path $w 'pc_run_attempt8\player.log') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'pc_run\attempt8\pc_run_result.json') -Destination (Join-Path $w 'pc_run_attempt8\pc_run_result.json') -Force
Copy-Item -LiteralPath (Join-Path $evWork 'pc_run\attempt8\command.txt') -Destination (Join-Path $w 'pc_run_attempt8\command.txt') -Force

# ---------- 5. lighting params / perf excerpt ----------
$plog = Join-Path $evWork 'pc_run\attempt8\player.log'
$keys = 'LIGHT_PARAMS_P005_ACTIVE','POSTFX_PARAMS_P005_ACTIVE','POSTFX_VALUES_P005','PERF_CONFIG_P005','AB_STATE_A','AB_STATE_B','GROUND_DRESSED','BATTLEFIELD_MAP','ENV_ART_BUILT','ENV_ART renderers','TEXTURE_CHECK','TREES_MODEL','SCREEN file=PC_run_'
$sel = Select-String -LiteralPath $plog -Pattern $keys -SimpleMatch | ForEach-Object { $_.Line }
Set-Content -LiteralPath (Join-Path $out '01_LIGHTING_AB\lighting_perf_params_excerpt.txt') -Value $sel -Encoding utf8

$perf = Select-String -LiteralPath $plog -Pattern 'PERF|FPS|ms=' -SimpleMatch | Select-Object -First 40 | ForEach-Object { $_.Line }
Set-Content -LiteralPath (Join-Path $out '01_LIGHTING_AB\performance_log_excerpt.txt') -Value $perf -Encoding utf8

# ---------- 6. source artifacts hashes ----------
$srcList = @(
    'Assets/_Project/Scripts/Runtime/P1/P1BattlefieldArt.cs',
    'Assets/_Project/Scripts/Runtime/P1/P1BattlefieldMap.cs',
    'Assets/_Project/Scripts/Runtime/P1/P1EnvArt.cs',
    'Assets/_Project/Scripts/Runtime/P1/P1CoverDecor.cs',
    'Assets/_Project/Scripts/Runtime/P1/P1LightingV13.cs',
    'Assets/_Project/Scripts/Runtime/P1/P1PostFx.cs',
    'Assets/_Project/Scripts/Runtime/P1/P1Base.cs',
    'Assets/_Project/Scripts/Runtime/P1/P1BaseArt.cs',
    'Assets/_Project/Scripts/Runtime/QA/GRP0_05Verify.cs',
    'Assets/Editor/P0Verification/GreyRidgeP005Build.cs',
    'Assets/Tests/PlayMode/P1ArtilleryFactoryV15APlayModeTests.cs',
    'Assets/Tests/PlayMode/P1ResearchCenterV15BPlayModeTests.cs',
    'Tools/Blender/P0_05/gen_p005_textures.py',
    'Tools/Blender/P0_05/build_r3_polish.py',
    'Assets/_Project/Resources/P1Battlefield/Tex_P1GroundPBR_Base_V4.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_RoadDirt_V2.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_RoadDirt_Normal.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_PlazaSlabs_V2.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_PlazaSlabs_Normal.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_HouseBrick_V2.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_HouseBrick_Normal_V2.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_RoofTiles_V2.png',
    'Assets/_Project/Resources/P1Battlefield/Tex_RoofTiles_Normal_V2.png',
    'Assets/GreyRidge/Art/Resources/P1Buildings/R4/ArmorFactory_R4.fbx',
    'Assets/GreyRidge/Art/Resources/P1Buildings/R4/ArtilleryFactory_R4.fbx',
    'Assets/GreyRidge/Art/Resources/P1Buildings/R4/ResearchCenter_R4.fbx'
)
$rows = @()
foreach ($rel in $srcList) {
    $full = Join-Path $proj ($rel -replace '/', '\')
    if (Test-Path -LiteralPath $full) { $rows += [pscustomobject]@{ path = $rel; bytes = (Get-Item -LiteralPath $full).Length; sha256 = (Sha $full) } }
    else { $rows += [pscustomobject]@{ path = $rel; bytes = -1; sha256 = 'MISSING' } }
}
$rows | Export-Csv -LiteralPath (Join-Path $out '12_HASHES\source_asset_sha256.csv') -NoTypeInformation -Encoding utf8

# ---------- 7. git protection ----------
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
$pr = @()
foreach ($rel in $protected.Keys) {
    $full = Join-Path $proj ($rel -replace '/', '\')
    $sha = if (Test-Path -LiteralPath $full) { Sha $full } else { 'MISSING' }
    $pr += [pscustomobject]@{ path = $rel; baseline_sha256 = $protected[$rel]; final_sha256 = $sha; status = if ($sha -eq $protected[$rel]) { 'MATCH' } else { 'MISMATCH' } }
}
$pr | Export-Csv -LiteralPath (Join-Path $out '11_GIT_PROTECTION\protected_hashes_final.csv') -NoTypeInformation -Encoding utf8
Copy-Item -LiteralPath (Join-Path $proj 'Docs\Evidence\GR_P0_05\00_PREFLIGHT\protected_hashes_before.csv') -Destination (Join-Path $out '11_GIT_PROTECTION\protected_hashes_before.csv') -Force
& git -C $proj status --short | Set-Content -LiteralPath (Join-Path $out '11_GIT_PROTECTION\git_status_short_before_commit.txt') -Encoding utf8
& git -C $proj status --porcelain=v1 -uall | Set-Content -LiteralPath (Join-Path $out '11_GIT_PROTECTION\git_status_porcelain_before_commit.txt') -Encoding utf8
& git -C $proj rev-parse HEAD | Set-Content -LiteralPath (Join-Path $out '11_GIT_PROTECTION\git_head_before_commit.txt') -Encoding ascii
& git -C $proj branch --show-current | Set-Content -LiteralPath (Join-Path $out '11_GIT_PROTECTION\git_branch.txt') -Encoding utf8
Write-Output ("PACKAGE_DONE pngCopied=" + $pngs.Count + " categories=" + (($counts.GetEnumerator() | Sort-Object Name | ForEach-Object { $_.Key + ':' + $_.Value }) -join ', '))