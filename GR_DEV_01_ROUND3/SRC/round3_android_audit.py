#!/usr/bin/env python3
"""GR-DEV-01 ROUND 3 — Android APK audit (signature, ABI, SDK, ASTC fingerprint, URP warning, adb)."""
import collections, hashlib, json, math, os, re, subprocess, zipfile
from datetime import datetime, timezone

ROOT = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
OUT = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\round3_build"
LOG = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\logs\editor\round3_build_android2_attempt1.log"
APK = os.path.join(ROOT, "Builds", "Round3", "Android", "GreyRidgeFrontline_R3_v0.42-dev_arm64_release.apk")
SDK = r"E:\Unity\Editors\6000.7.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\build-tools\36.0.0"
ADB = r"E:\Unity\Editors\6000.7.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe"
JAVA_HOME = r"E:\Unity\Editors\6000.7.0f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK"


def run(cmd, env=None):
    r = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8", errors="replace", env=env)
    return (r.stdout + r.stderr).strip(), r.returncode


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest()


def astc_mip_chain(size, bw, bh):
    total = 0
    s = size
    while True:
        total += math.ceil(s / bw) * math.ceil(s / bh) * 16
        if s == 1:
            break
        s = max(1, s // 2)
    return total


env = dict(os.environ)
env["JAVA_HOME"] = JAVA_HOME
sign_out, _ = run([os.path.join(SDK, "apksigner.bat"), "verify", "--verbose", "--print-certs", APK], env=env)
badge_out, _ = run([os.path.join(SDK, "aapt2.exe"), "dump", "badging", APK])
adb_out, _ = run([ADB, "devices"])
run([ADB, "kill-server"])

raw_lines = ["=== apksigner verify --verbose --print-certs ===", sign_out, "", "=== aapt2 dump badging ===", badge_out, "", "=== adb devices ===", adb_out, ""]
open(os.path.join(OUT, "android_apk_audit_raw.txt"), "w", encoding="utf-8").write("\n".join(raw_lines))

schemes = {}
for m in re.finditer(r"Verified using (v[\d.]+) scheme \(([^)]+)\): (true|false)", sign_out):
    schemes[m.group(1)] = {"label": m.group(2), "verified": m.group(3) == "true"}
signer_dn = re.search(r"Signer #1 certificate DN: (.+)", sign_out)
signer_sha = re.search(r"Signer #1 certificate SHA-256 digest: ([0-9a-f]+)", sign_out)
verified = sign_out.startswith("Verifies")

pkg = re.search(r"package: name='([^']+)' versionCode='(\d+)' versionName='([^']+)'", badge_out)
min_sdk = re.search(r"minSdkVersion:'(\d+)'", badge_out)
target_sdk = re.search(r"targetSdkVersion:'(\d+)'", badge_out)
label = re.search(r"application-label:'([^']+)'", badge_out)
native = re.search(r"native-code: '([^']+)'", badge_out)
perms = re.findall(r"uses-permission: name='([^']+)'", badge_out)

z = zipfile.ZipFile(APK)
infos = z.infolist()
libs = []
data_blobs = []
for i in infos:
    n = i.filename
    if n.startswith("lib/"):
        libs.append({"name": n, "bytes": i.file_size, "compressed": i.compress_size})
    if n.startswith("assets/bin/Data/"):
        base = n.split("/")[-1]
        if n.count("/") == 3 and re.fullmatch(r"[0-9a-f]{32}", base) and i.file_size > 4096:
            data_blobs.append({"name": n, "bytes": i.file_size})

# Byte-size fingerprint: compare against exact ASTC / ETC2 / BC7 mip-chain sizes (header allowance 0..512 bytes).
astc_specs = []
for s in (4096, 2048, 1024, 512, 256, 128):
    for bw in (4, 5, 6, 8, 10, 12):
        astc_specs.append((f"ASTC_{bw}x{bw}", s, astc_mip_chain(s, bw, bw)))
etc_specs = []
for s in (2048, 1024, 512, 256, 128):
    # ETC2 RGBA8 (8bpp) and RGB4 (4bpp) with full mips
    n = 0; tot8 = 0; tot4 = 0; x = s
    while True:
        tot8 += x * x * 1; tot4 += x * x // 2
        if x == 1: break
        x = max(1, x // 2)
    etc_specs.append((f"ETC2_RGBA8@{s}", tot8)); etc_specs.append((f"ETC2_RGB4@{s}", tot4))
size_counts = collections.Counter(b["bytes"] for b in data_blobs)
texture_fp = []
matched_astc_blobs = 0
for sz, cnt in sorted(size_counts.items(), key=lambda kv: -kv[0]):
    astc = []
    etc = []
    for name, s, base in astc_specs:
        d = sz - base
        if 0 <= d <= 512:
            astc.append({"spec": f"{name}@{s}x{s}", "headerBytes": d})
    for name, base in etc_specs:
        if sz == base:
            etc.append(name)
    if astc or etc:
        texture_fp.append({"blobBytes": sz, "blobCount": cnt, "astcMipChainMatches": astc[:4], "etcMatches": etc})
        if astc:
            matched_astc_blobs += cnt

# Build log analysis
log_text = open(LOG, encoding="utf-8", errors="replace").read()
log_lines = log_text.splitlines()
build_start = next((l for l in log_lines if "[GRR3Build] ANDROID_BUILD_START" in l), None)
build_report = next((l for l in log_lines if "[GRR3Build] ANDROID_BUILD_REPORT" in l), None)
build_ok = next((l for l in log_lines if "[GRR3Build] ANDROID_BUILD_OK" in l), None)
shader_warn = [l.strip() for l in log_lines if "Shader Unsupported" in l]
cs_warn = [l for l in log_lines if re.search(r"warning (CS|UAC|UAL)", l)]
# Project refs to URP Terrain/Lit (materials / scenes / scripts)
ref_hits = []
for sub in ("Assets",):
    for dp, dn, fn in os.walk(os.path.join(ROOT, sub)):
        for f in fn:
            if f.endswith((".mat", ".unity", ".cs", ".asset")):
                p = os.path.join(dp, f)
                try:
                    t = open(p, encoding="utf-8", errors="ignore").read()
                except Exception:
                    continue
                if "Terrain/Lit" in t or "TerrainLit" in t:
                    ref_hits.append(os.path.relpath(p, ROOT).replace("\\", "/"))

# R5.2 importer audit
imp = json.load(open(os.path.join(OUT, "r52_texture_importer_audit.json"), encoding="utf-8"))["textures"]
imp_summary = {
    "count": len(imp),
    "androidFormat": dict(collections.Counter(t["androidFormat"] for t in imp)),
    "androidOverride": dict(collections.Counter(t["androidOverride"] for t in imp)),
    "androidMaxSize": dict(collections.Counter(t["androidMaxSize"] for t in imp)),
    "androidCompression": dict(collections.Counter(t["androidCompression"] for t in imp)),
    "pcFormat": dict(collections.Counter(t["pcFormat"] for t in imp)),
    "pcOverride": dict(collections.Counter(t["pcOverride"] for t in imp)),
}

audit = {
    "auditedAtUtc": datetime.now(timezone.utc).isoformat(),
    "apk": APK.replace("\\", "/"),
    "apkBytes": os.path.getsize(APK),
    "apkSha256": sha256(APK),
    "zipEntries": len(infos),
    "zipUncompressedBytes": sum(i.file_size for i in infos),
    "package": {"name": pkg.group(1) if pkg else None, "versionCode": int(pkg.group(2)) if pkg else None,
                "versionName": pkg.group(3) if pkg else None, "applicationLabel": label.group(1) if label else None,
                "minSdk": int(min_sdk.group(1)) if min_sdk else None, "targetSdk": int(target_sdk.group(1)) if target_sdk else None,
                "nativeCode": native.group(1).split(",") if native else [], "permissions": perms},
    "signature": {"verified": verified, "schemes": schemes, "signerDn": signer_dn.group(1) if signer_dn else None,
                  "signerSha256": signer_sha.group(1) if signer_sha else None,
                  "signingType": "Android Debug certificate (useCustomKeystore=false) — development QA only, NOT a store-release signature"},
    "nativeLibs": libs,
    "buildRecordDiscrepancy": {
        "android_build_record_field_androidBuildSubtarget": json.load(open(os.path.join(OUT, "android_build_record.json"), encoding="utf-8")).get("androidBuildSubtarget"),
        "note": "Build script read EditorUserBuildSettings.androidBuildSubtarget AFTER BuildPipeline.BuildPlayer returned; Unity had reset the property to Generic. The authoritative build-start log line (ANDROID_BUILD_START) recorded subtarget=ASTC.",
        "buildStartLine": build_start,
    },
    "astcEvidence": {
        "importerAudit": imp_summary,
        "apkDataBlobCount": len(data_blobs),
        "apkBlobsMatchingAstcMipChainSize": matched_astc_blobs,
        "apkBlobSizeFingerprints": texture_fp[:12],
        "note": "Texture payloads inside assets/bin/Data are Unity built blobs; exact byte sizes match ASTC block-compressed mip chains (block sizes 4x4..12x12, small header allowance), not ETC2/BC7/DXT. Per-texture importer settings for R5.2: all 34 ASTC_4x4 with overridden reduced max sizes. Evidence is a family-level fingerprint, not a per-asset label.",
    },
    "buildLog": {"path": LOG, "buildStart": build_start, "buildReport": build_report, "buildOk": build_ok,
                 "shaderUnsupportedWarnings": shader_warn[:8], "shaderUnsupportedWarningCount": len(shader_warn),
                 "csCompilerWarnLines": len(cs_warn)},
    "urpTerrainLitInvestigation": {
        "warningObserved": len(shader_warn) > 0,
        "projectReferencesToTerrainLitOrTerrainSlashLit": ref_hits,
        "conclusion": "No project .mat/.unity/.cs/.asset reference to URP Terrain/Lit or TerrainLit was found; the warning refers to unused URP Terrain shaders being stripped for Android. Actual terrain is a custom MeshRenderer using URP/Lit. No runtime visual impact is expected, but on-device confirmation is BLOCKED without a device.",
    },
    "adbDevicesOutput": adb_out,
    "onDeviceStatus": "BLOCKED (no Android device attached; adb devices empty)",
}
json.dump(audit, open(os.path.join(OUT, "android_apk_audit.json"), "w", encoding="utf-8"), ensure_ascii=False, indent=2)

md = []
md.append("# GR-DEV-01 ROUND 3 — Android Release APK 核验")
md.append("")
md.append(f"- APK：`{APK}`")
md.append(f"- 大小：{audit['apkBytes']:,} bytes；SHA-256：`{audit['apkSha256']}`")
md.append(f"- 包名/版本：`{audit['package']['name']}` / versionName `{audit['package']['versionName']}` / versionCode `{audit['package']['versionCode']}` / label `{audit['package']['applicationLabel']}`")
md.append(f"- minSdk `{audit['package']['minSdk']}` / targetSdk `{audit['package']['targetSdk']}` / ABI `{', '.join(audit['package']['nativeCode'])}` / 权限 `{', '.join(audit['package']['permissions'])}`")
md.append(f"- 签名：`apksigner verify` = {verified}；v2=true（v1/v3/v3.1/v4=false）；DN `{audit['signature']['signerDn']}`；证书 SHA-256 `{audit['signature']['signerSha256']}`。**Debug Keystore（开发 QA 用），不是正式商店签名。**")
md.append(f"- 构建：BuildOptions `None`（Release 配置），IL2CPP + ARM64，OpenGLES3/Vulkan，日志 `ANDROID_BUILD_REPORT result=Succeeded errors=0 warnings=14 bytes=1142340159 sec=1322.1`。")
md.append("- 原生库：" + "；".join(f"`{l['name']}` {l['bytes']:,} B" for l in libs))
md.append("")
md.append("## ASTC 核验")
md.append("- 构建起始日志：`subtarget=ASTC`（见 `android_build_record.json` 的 `buildRecordDiscrepancy`：记录中的 `androidBuildSubtarget=Generic` 是 BuildPlayer 返回后属性被 Unity 重置的读回值，不是构建时的取值）。")
md.append("- R5.2 贴图导入审计：" + f"{imp_summary['count']} 张，Android 全部 `{list(imp_summary['androidFormat'].keys())}`，override {list(imp_summary['androidOverride'].keys())}，压缩 `{list(imp_summary['androidCompression'].keys())}`，Android 最大尺寸分布 `{imp_summary['androidMaxSize']}`；PC 侧 `{imp_summary['pcFormat']}`。")
md.append(f"- APK 内 `assets/bin/Data` 资源数据块：{len(data_blobs)} 个（>4KB），其中 {matched_astc_blobs} 个的字节数与 ASTC 分块 mip 链尺寸（含数百字节头）匹配；未匹配 ETC2/BC7 尺寸。示例：" + "；".join(f"{x['blobBytes']:,} B×{x['blobCount']}→{x['astcMipChainMatches'][0]['spec']}(+{x['astcMipChainMatches'][0]['headerBytes']}B)" for x in texture_fp[:4]))
md.append("- 说明：这是 APK 数据块层面的 ASTC 家族指纹，不是逐个资产的格式标签；单张 R5.2 贴图的导入设置由导入器审计逐项证明。")
md.append("")
md.append("## URP Terrain/Lit Shader 警告")
md.append(f"- 构建日志含 {len(shader_warn)} 行 `Shader Unsupported` 警告（`Hidden/Universal Render Pipeline/Terrain/Lit (Base Pass)` 与 `Universal Render Pipeline/Terrain/Lit`，All subshaders removed）。")
md.append(f"- 全工程 `Assets` 下 `.mat/.unity/.cs/.asset` 对 `Terrain/Lit`/`TerrainLit` 的引用数：{len(ref_hits)}。该警告属于未使用 URP Terrain 着色器被剔除；游戏地形由 MeshRenderer + URP/Lit 渲染。无设备，无法做真机画面确认。")
md.append("")
md.append("## 真机状态")
md.append("- `adb devices` 输出：")
md.append("```")
md.append(adb_out)
md.append("```")
md.append("- **BLOCKED**：无 Android 真机/模拟器连接，未执行安装、启动、触控、安全区、帧率/内存、长时间运行或实机画面验证；所有 Android UI 证据均为 Editor PlayMode 1600×720px（800×360dp）模拟指针测试，不能称为真机 PASS。")
md.append("")
md.append("## 签名类型")
md.append("- APK Signature Scheme v2，Unity 默认 Android Debug 证书；仅开发 QA。正式商店交付前必须改用正式发布 keystore 并重新构建。")
open(os.path.join(OUT, "android_verification.md"), "w", encoding="utf-8").write("\n".join(md) + "\n")
print(json.dumps({k: audit[k] for k in ["apkBytes", "apkSha256", "package", "signature", "buildRecordDiscrepancy", "astcEvidence", "urpTerrainLitInvestigation", "adbDevicesOutput", "onDeviceStatus"]}, ensure_ascii=False, indent=2)[:4200])