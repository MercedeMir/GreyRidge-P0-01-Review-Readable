#!/usr/bin/env python3
"""GR-DEV-01 R6 independent review access verifier.
Modes:
  local  : verify local public staging tree (parser results, reconciled stats, previews/base64)
  remote : anonymous ls-remote + shallow sparse clone + full SHA-256 compare + Raw URL checks (incl. 10 Base64 files)
"""
import argparse, base64, hashlib, json, os, shutil, stat, struct, subprocess, sys, time, urllib.parse
from datetime import datetime, timezone
import xml.etree.ElementTree as ET

GR = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01"
OUT = os.path.join(GR, "out")
PUB = os.path.join(OUT, "round6_public", "GR_DEV_01_ROUND6")
EV = os.path.join(OUT, "round6_evidence")
REPO = "MercedeMir/GreyRidge-P0-01-Review-Readable"
URL = f"https://github.com/{REPO}.git"
RAW = f"https://raw.githubusercontent.com/{REPO}"
BRANCH = "gr-dev-01-round6"
PREFIX = "GR_DEV_01_ROUND6"
READBACK = r"C:\Users\kenan\AppData\Local\Doubao\User Data\Default\.doubao\agent_mode\workspace\gr_dev01_r6_review_readback"
META_FILES = ["MANIFEST.json", "PUBLIC_INDEX.json", "PUBLIC_INDEX.md", "sha256sums.txt", "REVIEW_ACCESS/PREVIEW_MANIFEST.json"]
INDEX_INCLUDED_METADATA = ["MANIFEST.json", "REVIEW_ACCESS/PREVIEW_MANIFEST.json"]
SELF_EXCLUDED = ["PUBLIC_INDEX.json", "PUBLIC_INDEX.md", "sha256sums.txt"]
EXPECTED_PROTECTED = {
    "refs/heads/main": "d799f0606097c2012d9d2ddadc72d0646a1bf048",
    "refs/heads/gr-a-01": "8e3dbc143889cd337fab75ecafd34b170ccadd0a",
    "refs/heads/gr-dev-01-round1": "baaf8d2c4976ca3c725758ef4c8c5132f6899421",
    "refs/heads/gr-dev-01-round2": "7d00895eee0c12595e40e5b801e82ef65a262a52",
    "refs/heads/gr-dev-01-round3": "25bac44eb84c489fe3ae00af8490d36d915a3497",
    "refs/heads/gr-dev-01-round4": "48b2a24bed7b19ebd52556d39238acb0aa97bb7f",
    "refs/heads/gr-dev-01-round5": "6baf56c3ec98ac4e12fa60c7c26acfe45784da0a",
}


def now():
    return datetime.now(timezone.utc).isoformat()


def sha_bytes(b):
    return hashlib.sha256(b).hexdigest()


def sha_file(p):
    h = hashlib.sha256()
    with open(p, "rb") as f:
        for b in iter(lambda: f.read(1 << 20), b""):
            h.update(b)
    return h.hexdigest()


def jload(p):
    with open(p, encoding="utf-8") as f:
        return json.load(f)


def sys_proxy():
    try:
        import winreg
        with winreg.OpenKey(winreg.HKEY_CURRENT_USER, r"Software\Microsoft\Windows\CurrentVersion\Internet Settings") as k:
            if winreg.QueryValueEx(k, "ProxyEnable")[0]:
                v = winreg.QueryValueEx(k, "ProxyServer")[0]
                return v if "://" in v else "http://" + v
    except Exception:
        pass
    return ""


def git_cmd(extra=None):
    cmd = ["git", "-c", "http.version=HTTP/1.1", "-c", "credential.helper="]
    px = sys_proxy()
    if px:
        cmd += ["-c", "http.proxy=" + px, "-c", "https.proxy=" + px]
    else:
        cmd += ["-c", "http.proxy=", "-c", "https.proxy="]
    return cmd + (extra or [])


def png_size(path):
    b = open(path, "rb").read(24)
    return struct.unpack(">II", b[16:24])


def jpeg_size(path):
    b = open(path, "rb").read()
    i = 2
    while i < len(b):
        if b[i] != 0xFF:
            i += 1; continue
        while i < len(b) and b[i] == 0xFF:
            i += 1
        m = b[i]; i += 1
        if m in (0xD8, 0xD9) or 0xD0 <= m <= 0xD7 or m == 0x01:
            continue
        seglen = int.from_bytes(b[i:i + 2], "big")
        if m in (0xC0, 0xC1, 0xC2, 0xC3, 0xC5, 0xC6, 0xC7, 0xC9, 0xCA, 0xCB, 0xCD, 0xCE, 0xCF):
            h = int.from_bytes(b[i + 3:i + 5], "big")
            w = int.from_bytes(b[i + 5:i + 7], "big")
            return w, h
        i += seglen
    raise ValueError("JPEG SOF not found")


def all_rels(root):
    out = []
    for r, ds, fs in os.walk(root):
        for f in fs:
            out.append(os.path.relpath(os.path.join(r, f), root).replace("\\", "/"))
    return sorted(out)


def parse_nunit(path):
    root = ET.parse(path).getroot()
    r = root if root.tag == "test-run" else root.find(".//test-run")
    if r is None:
        raise ValueError("no test-run in " + path)
    return {
        "result": r.get("result"), "total": int(r.get("total")), "passed": int(r.get("passed")),
        "failed": int(r.get("failed")), "inconclusive": int(r.get("inconclusive") or 0),
        "skipped": int(r.get("skipped")), "durationSec": round(float(r.get("duration")), 2),
        "xmlSha256": sha_file(path),
    }


def verify_tree(root, require_report=False, old_tree_root=None):
    allf = all_rels(root)
    manifest = jload(os.path.join(root, "MANIFEST.json"))
    index = jload(os.path.join(root, "PUBLIC_INDEX.json"))
    pm = jload(os.path.join(root, "REVIEW_ACCESS", "PREVIEW_MANIFEST.json"))
    checks = {}
    payload = sorted([f for f in allf if f not in META_FILES])
    payload_bytes = sum(os.path.getsize(os.path.join(root, f.replace("/", os.sep))) for f in payload)
    meta_present = {m: os.path.getsize(os.path.join(root, m.replace("/", os.sep))) for m in META_FILES if os.path.isfile(os.path.join(root, m.replace("/", os.sep)))}
    tree_bytes = sum(os.path.getsize(os.path.join(root, f.replace("/", os.sep))) for f in allf)
    meta_bytes = sum(meta_present.values())
    index_paths = sorted(payload + INDEX_INCLUDED_METADATA)
    stats = {
        "payloadFileCount": len(payload), "payloadBytes": payload_bytes,
        "indexEntryCount": len(index["files"]), "sha256sumsEntryCount": None,
        "indexMetadataFileCount": len(META_FILES), "indexMetadataBytes": meta_bytes,
        "repositoryTreeFileCount": len(allf), "repositoryTreeBytes": tree_bytes,
    }
    sums_lines = [l for l in open(os.path.join(root, "sha256sums.txt"), encoding="utf-8").read().splitlines() if l.strip()]
    stats["sha256sumsEntryCount"] = len(sums_lines)
    fields = ["payloadFileCount", "payloadBytes", "indexEntryCount", "sha256sumsEntryCount", "indexMetadataFileCount", "indexMetadataBytes", "repositoryTreeFileCount", "repositoryTreeBytes"]
    checks["manifest_stats_match_actual"] = all(manifest.get(k) == stats[k] for k in fields)
    checks["index_stats_match_actual"] = all(index.get(k) == stats[k] for k in fields)
    checks["manifest_index_stats_equal"] = all(manifest.get(k) == index.get(k) for k in fields)
    checks["stats_equations"] = (
        stats["repositoryTreeFileCount"] == stats["payloadFileCount"] + stats["indexMetadataFileCount"]
        and stats["repositoryTreeBytes"] == stats["payloadBytes"] + stats["indexMetadataBytes"]
        and stats["indexEntryCount"] == stats["payloadFileCount"] + len(INDEX_INCLUDED_METADATA)
        and stats["indexEntryCount"] == stats["repositoryTreeFileCount"] - len(SELF_EXCLUDED)
        and stats["sha256sumsEntryCount"] == stats["indexEntryCount"]
    )
    checks["metadata_files_exact"] = sorted(meta_present.keys()) == sorted(META_FILES)
    checks["manifest_metadata_list_exact"] = manifest.get("indexMetadataFiles") == META_FILES
    checks["index_metadata_list_exact"] = index.get("indexMetadataFiles") == META_FILES
    # index entries
    idx_paths = sorted([e["path"] for e in index["files"]])
    checks["index_paths_exact"] = idx_paths == index_paths
    bad_index = []
    for e in index["files"]:
        p = os.path.join(root, e["path"].replace("/", os.sep))
        if not os.path.isfile(p) or os.path.getsize(p) != e["bytes"] or sha_file(p) != e["sha256"]:
            bad_index.append(e["path"])
    checks["index_entries_hash_match"] = len(bad_index) == 0 and len(index["files"]) == len(index_paths)
    # sha256sums
    bad_sums = []
    sum_paths = []
    for line in sums_lines:
        hp, rel = line.split("  ", 1)
        sum_paths.append(rel)
        p = os.path.join(root, rel.replace("/", os.sep))
        if not os.path.isfile(p) or sha_file(p) != hp:
            bad_sums.append(rel)
    checks["sha256sums_match_files"] = len(bad_sums) == 0 and sorted(sum_paths) == index_paths
    # PlayMode / EditMode
    stab = jload(os.path.join(root, "J_PLAYMODESTABILITY", "stability_summary.json"))
    tests = jload(os.path.join(root, "M_BUILD_TESTS", "test_summary.json"))
    xml_ok = True
    rows = []
    for i in (1, 2, 3):
        xp = os.path.join(root, "J_PLAYMODESTABILITY", "playmode_r%d.xml" % i)
        s = parse_nunit(xp)
        rows.append({"round": i, **s})
        if not (s["result"] == "Passed" and s["total"] == 74 and s["passed"] == 74 and s["failed"] == 0 and s["skipped"] == 0):
            xml_ok = False
        sr = stab["rounds"][i - 1]
        if not (sr.get("result") == "Passed" and sr.get("total") == 74 and sr.get("passed") == 74 and sr.get("failed") == 0 and sr.get("skipped") == 0 and "parseError" not in sr):
            xml_ok = False
        tr = tests["playmodeFullSingleProcess"][i - 1]
        if not (tr.get("result") == "Passed" and tr.get("passed") == 74 and tr.get("failed") == 0 and tr.get("skipped") == 0 and "parseError" not in tr):
            xml_ok = False
    checks["playmode_xml_3x_74_pass"] = xml_ok
    checks["consecutivePassCount_is_3"] = stab.get("consecutivePassCount") == 3 and tests.get("playmodeConsecutivePassCount") == 3
    checks["stability_verdict_still_PARTIAL"] = stab.get("verdict") == "PARTIAL" and tests.get("stabilityVerdict", "").startswith("PARTIAL")
    hang_files = ["historical_hang_final1_attempt1.log", "historical_hang_final4_attempt1.log", "historical_hang_final4b_attempt1.log"]
    checks["historical_hang_logs_retained"] = all(os.path.isfile(os.path.join(root, "J_PLAYMODESTABILITY", "logs", h)) and os.path.getsize(os.path.join(root, "J_PLAYMODESTABILITY", "logs", h)) > 0 for h in hang_files)
    em = parse_nunit(os.path.join(root, "M_BUILD_TESTS", "editmode_results_final.xml"))
    checks["editmode_399_399_xml"] = em["result"] == "Passed" and em["total"] == 399 and em["passed"] == 399 and em["failed"] == 0 and em["skipped"] == 0
    ef = tests.get("editmodeFinal", {})
    checks["editmode_399_399_summary"] = ef.get("result") == "Passed" and ef.get("total") == 399 and ef.get("passed") == 399 and ef.get("failed") == 0 and ef.get("skipped") == 0 and "error" not in ef
    # Previews
    pv_bad = []
    pv_rows = []
    for e in pm.get("images", []):
        src = os.path.join(root, e["originalPath"].replace("/", os.sep))
        jpg = os.path.join(root, e["previewPath"].replace("/", os.sep))
        b64p = os.path.join(root, e["base64Path"].replace("/", os.sep))
        ok = True
        if not (os.path.isfile(src) and os.path.isfile(jpg) and os.path.isfile(b64p)):
            ok = False
        else:
            sw, sh = png_size(src)
            jw, jh = jpeg_size(jpg)
            b64txt = open(b64p, encoding="ascii").read()
            dec = base64.b64decode(b64txt, validate=True)
            jb = open(jpg, "rb").read()
            ok = (
                sha_file(src) == e["originalSha256"] and os.path.getsize(src) == e["originalBytes"] and (sw, sh) == (e["originalWidth"], e["originalHeight"])
                and sha_file(jpg) == e["previewSha256"] and os.path.getsize(jpg) == e["previewBytes"] and (jw, jh) == (e["previewWidth"], e["previewHeight"])
                and sha_file(b64p) == e["base64Sha256"] and os.path.getsize(b64p) == e["base64Bytes"]
                and dec == jb and (jw, jh) == (960, 540) and jw * e["originalHeight"] == jh * e["originalWidth"]
            )
            if old_tree_root:
                oldp = os.path.join(old_tree_root, e["originalPath"].replace("/", os.sep))
                ok = ok and os.path.isfile(oldp) and sha_file(oldp) == e["originalSha256"]
        if not ok:
            pv_bad.append(e.get("index"))
        pv_rows.append({"index": e.get("index"), "ok": ok, "originalPath": e.get("originalPath")})
    checks["preview_manifest_count_10"] = pm.get("count") == 10 and len(pm.get("images", [])) == 10
    checks["previews_and_base64_verified"] = len(pv_bad) == 0 and len(pv_rows) == 10
    report_exists = os.path.isfile(os.path.join(root, "GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md"))
    if require_report:
        checks["report_present"] = report_exists
    allok = all(v is True for v in checks.values())
    return {
        "root": root, "fileCount": len(allf), "bytes": tree_bytes, "statsComputed": stats,
        "manifestStats": {k: manifest.get(k) for k in fields}, "indexStats": {k: index.get(k) for k in fields},
        "playmodeRows": rows, "editmode": em, "previews": pv_rows, "badIndex": bad_index, "badSums": bad_sums, "badPreviews": pv_bad,
        "checks": checks, "allOk": allok,
        "note": "MainAgent self-verification; not ChatGPT independent acceptance.",
    }


def compare_local_remote(local_root, remote_root):
    lf = {f: (os.path.getsize(os.path.join(local_root, f.replace("/", os.sep))), sha_file(os.path.join(local_root, f.replace("/", os.sep)))) for f in all_rels(local_root)}
    rf = {f: (os.path.getsize(os.path.join(remote_root, f.replace("/", os.sep))), sha_file(os.path.join(remote_root, f.replace("/", os.sep)))) for f in all_rels(remote_root)}
    mismatch = [{"path": k, "local": lf[k], "remote": rf[k]} for k in lf if k in rf and lf[k] != rf[k]]
    missing = [k for k in lf if k not in rf]
    extra = [k for k in rf if k not in lf]
    return {"localFileCount": len(lf), "remoteFileCount": len(rf), "bytesCompared": sum(v[0] for v in lf.values()), "mismatches": mismatch, "missingInRemote": missing, "extraInRemote": extra, "allMatch": not mismatch and not missing and not extra}


def raw_fetch(url, out_tmp):
    px = sys_proxy()
    last = None
    for attempt in range(1, 5):
        try:
            if os.path.exists(out_tmp):
                os.remove(out_tmp)
            cmd = ["curl.exe", "-sS", "-L", "--fail", "--max-time", "120", "-o", out_tmp, "-w", "%{http_code}", url]
            if px:
                cmd[1:1] = ["--proxy", px]
            p = subprocess.run(cmd, capture_output=True, text=True, timeout=150)
            if p.returncode != 0 or not os.path.isfile(out_tmp):
                raise RuntimeError("curl rc=%s %s" % (p.returncode, p.stderr.strip()[:160]))
            return int((p.stdout or "0").strip() or 0), open(out_tmp, "rb").read(), attempt, None
        except Exception as e:
            last = str(e)
            time.sleep(2 * attempt)
    return None, None, 4, last


def raw_checks(root, hdrreport=True):
    pm = jload(os.path.join(root, "REVIEW_ACCESS", "PREVIEW_MANIFEST.json"))
    items = []
    for e in pm["images"]:
        items.append({"label": "base64_%02d" % e["index"], "url": e["base64RawUrl"], "expectedSha256": e["base64Sha256"], "expectedBytes": e["base64Bytes"], "kind": "base64_text"})
        items.append({"label": "preview_%02d" % e["index"], "url": e["previewRawUrl"], "expectedSha256": e["previewSha256"], "expectedBytes": e["previewBytes"], "kind": "jpeg_preview"})
    base = f"{RAW}/{BRANCH}/{PREFIX}/"
    extra = [
        "J_PLAYMODESTABILITY/playmode_r1.xml", "J_PLAYMODESTABILITY/playmode_r2.xml", "J_PLAYMODESTABILITY/playmode_r3.xml",
        "J_PLAYMODESTABILITY/stability_summary.json", "M_BUILD_TESTS/test_summary.json", "M_BUILD_TESTS/editmode_results_final.xml",
        "MANIFEST.json", "PUBLIC_INDEX.json", "PUBLIC_INDEX.md", "sha256sums.txt",
    ]
    if hdrreport:
        extra.insert(0, "GR-DEV-01-R6-INDEPENDENT-REVIEW-ACCESS-REPORT.md")
    for rel in extra:
        p = os.path.join(root, rel.replace("/", os.sep))
        if os.path.isfile(p):
            items.append({"label": rel, "url": base + rel, "expectedSha256": sha_file(p), "expectedBytes": os.path.getsize(p), "kind": "evidence"})
    res = []
    tmp = os.path.join(EV, "_raw_fetch.tmp")
    for it in items:
        status, data, attempts, err = raw_fetch(it["url"], tmp)
        ok = bool(data is not None and sha_bytes(data) == it["expectedSha256"] and len(data) == it["expectedBytes"] and status == 200)
        res.append({**it, "http": status, "bytes": len(data) if data is not None else None, "sha256": sha_bytes(data) if data is not None else None,
                    "matchesLocal": ok, "attempts": attempts, "error": err})
    try:
        if os.path.exists(tmp):
            os.remove(tmp)
    except Exception:
        pass
    return res


def snapshot_remote_heads():
    ls = subprocess.check_output(git_cmd(["ls-remote", "--heads", URL]), text=True)
    refs = {}
    for line in ls.splitlines():
        h, r = line.split("\t")
        if r.startswith("refs/heads/"):
            refs[r] = h
    return refs


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--mode", choices=["local", "remote"], default="local")
    ap.add_argument("--out", required=True)
    ap.add_argument("--require-report", action="store_true")
    ap.add_argument("--skip-raw", action="store_true")
    args = ap.parse_args()
    result = {"generatedAtUtc": now(), "mode": args.mode, "branch": BRANCH, "prefix": PREFIX, "repository": REPO}
    if args.mode == "local":
        old_root = r"C:\Users\kenan\AppData\Local\Doubao\User Data\Default\.doubao\agent_mode\workspace\gr_dev01_public\GR_DEV_01_ROUND6"
        res = verify_tree(PUB, require_report=args.require_report, old_tree_root=old_root if os.path.isdir(old_root) else None)
        result["local"] = res
        result["allOk"] = res["allOk"]
    else:
        # snapshot pre-existing heads before this reconcile if absent
        snap_path = os.path.join(EV, "remote_heads_before_reconcile.txt")
        if not os.path.isfile(snap_path):
            open(snap_path, "w", encoding="ascii").write(subprocess.check_output(git_cmd(["ls-remote", "--heads", URL]), text=True))
        prepush = {}
        for line in open(snap_path, encoding="utf-8"):
            parts = line.strip().split()
            if len(parts) == 2:
                prepush[parts[1]] = parts[0]
        refs = snapshot_remote_heads()
        remote_sha = refs.get("refs/heads/" + BRANCH)
        prepush_ok = {r: (refs.get(r) == h) for r, h in prepush.items() if r != "refs/heads/" + BRANCH}
        new_heads = sorted(r for r in refs if r not in prepush)
        removed_heads = sorted(r for r in prepush if r not in refs)
        protected_ok = {r: refs.get(r) == h for r, h in EXPECTED_PROTECTED.items()}
        # fresh anonymous shallow sparse clone
        if os.path.exists(READBACK):
            def _force_rm(func, path, exc_info):
                os.chmod(path, stat.S_IWRITE)
                func(path)
            shutil.rmtree(READBACK, onerror=_force_rm)
        last = None
        for attempt in range(1, 4):
            try:
                if os.path.exists(READBACK):
                    shutil.rmtree(READBACK, onerror=_force_rm)
                subprocess.check_call(git_cmd(["clone", "--quiet", "--depth", "1", "--filter=blob:none", "--sparse", "--branch", BRANCH, URL, READBACK]))
                subprocess.check_call(git_cmd(["-C", READBACK, "sparse-checkout", "set", PREFIX]))
                last = None
                break
            except Exception as e:
                last = str(e)
                time.sleep(5 * attempt)
        if last:
            raise SystemExit("anonymous clone failed: " + last)
        clone_sha = subprocess.check_output(["git", "-C", READBACK, "rev-parse", "HEAD"], text=True).strip()
        remote_root = os.path.join(READBACK, PREFIX)
        cmp_res = compare_local_remote(PUB, remote_root)
        tree_res = verify_tree(remote_root, require_report=args.require_report)
        local_res = verify_tree(PUB, require_report=args.require_report)
        raw = [] if args.skip_raw else raw_checks(remote_root, hdrreport=args.require_report)
        raw_ok = all(x["matchesLocal"] for x in raw)
        # branch history check: all pre-existing heads except target branch unchanged, only target branch advanced, no new/removed heads other than existing
        target_ref = "refs/heads/" + BRANCH
        target_old = prepush.get(target_ref)
        history_ok = all(prepush_ok.values()) and all(protected_ok.values()) and not removed_heads and all(r == target_ref for r in new_heads) and bool(remote_sha) and clone_sha == remote_sha and target_old is not None
        result.update({
            "remoteBranchSha": remote_sha, "cloneHeadSha": clone_sha, "remoteMatchesClone": clone_sha == remote_sha,
            "anonymousCloneMethod": "git clone --depth 1 --filter=blob:none --sparse --branch gr-dev-01-round6 + sparse-checkout set GR_DEV_01_ROUND6; credential.helper cleared; no GitHub credentials; local system proxy only for connectivity",
            "targetBranchBefore": target_old, "targetBranchAdvanced": target_old != remote_sha,
            "preExistingHeadsCount": len(prepush), "preExistingOtherHeadsUnchanged": prepush_ok,
            "newHeadsAfter": new_heads, "removedHeadsAfter": removed_heads,
            "protectedBranchesUnchanged": protected_ok, "historyAppendOnlyOk": history_ok,
            "fileCompare": cmp_res, "remoteTreeVerification": tree_res, "localTreeVerification": local_res,
            "rawChecks": raw, "rawCheckCount": len(raw), "rawChecksAllOk": raw_ok,
        })
        result["allOk"] = bool(tree_res["allOk"] and local_res["allOk"] and cmp_res["allMatch"] and raw_ok and history_ok)
    with open(args.out, "w", encoding="utf-8", newline="\n") as f:
        json.dump(result, f, ensure_ascii=False, indent=2)
        f.write("\n")
    print(json.dumps({"mode": args.mode, "allOk": result.get("allOk"), "out": args.out,
                      "remoteBranchSha": result.get("remoteBranchSha"),
                      "localFileCount": (result.get("fileCompare") or {}).get("localFileCount"),
                      "rawChecks": result.get("rawCheckCount"),
                      "rawOk": result.get("rawChecksAllOk")}, ensure_ascii=False))


if __name__ == "__main__":
    main()