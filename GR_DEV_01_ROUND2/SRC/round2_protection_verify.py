#!/usr/bin/env python3
"""GR-DEV-01 ROUND 2 — verify the protected formal project against the Round1 baseline."""
import csv, hashlib, json, os, subprocess
from datetime import datetime, timezone

FORMAL = r"E:\Game_AI_Agent\GreyRidgeGame"
DEV = r"E:\Game_AI_Agent\GreyRidgeGame_DEV01"
BASE = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\00_BASELINE"
OUT = r"E:\Game_AI_Agent\GreyRidge\GR_DEV_01\out\round2_evidence\protection_verification.json"
os.makedirs(os.path.dirname(OUT), exist_ok=True)


def git(repo, *args):
    r = subprocess.run(["git", "-C", repo] + list(args), capture_output=True, text=True, encoding="utf-8", errors="replace")
    return r.stdout.strip()


def sha256(path):
    h = hashlib.sha256()
    with open(path, "rb") as f:
        for chunk in iter(lambda: f.read(1 << 20), b""):
            h.update(chunk)
    return h.hexdigest().upper()


summary = json.load(open(os.path.join(BASE, "baseline_summary.json"), encoding="utf-8-sig"))
formal_branch = git(FORMAL, "rev-parse", "--abbrev-ref", "HEAD")
formal_head = git(FORMAL, "rev-parse", "HEAD")
status_lines = [l for l in git(FORMAL, "status", "--short").splitlines() if l.strip()]
status_uall_lines = [l for l in git(FORMAL, "status", "--porcelain", "-uall").splitlines() if l.strip()]
rows = list(csv.DictReader(open(os.path.join(BASE, "formal_workspace_file_hashes.csv"), encoding="utf-8-sig", newline="")))
mismatches = []
missing = []
for r in rows:
    p = os.path.join(FORMAL, r["relative_path"].replace("/", os.sep))
    if not os.path.exists(p):
        missing.append(r["relative_path"]); continue
    if os.path.getsize(p) != int(r["length"]) or sha256(p) != r["sha256"]:
        mismatches.append({"path": r["relative_path"], "expected_len": int(r["length"]), "actual_len": os.path.getsize(p), "expected_sha": r["sha256"]})

dev_branch = git(DEV, "rev-parse", "--abbrev-ref", "HEAD")
dev_head = git(DEV, "rev-parse", "HEAD")
dev_status = [l for l in git(DEV, "status", "--porcelain", "-uall").splitlines() if l.strip()]

out = {
    "verified_at_utc": datetime.now(timezone.utc).isoformat(),
    "formal_branch": formal_branch,
    "formal_head": formal_head,
    "baseline_branch": summary["branch"],
    "baseline_head": summary["head"],
    "formal_head_matches_baseline": formal_head == summary["head"],
    "formal_branch_matches_baseline": formal_branch == summary["branch"],
    "status_short_count": len(status_lines),
    "status_uall_count": len(status_uall_lines),
    "baseline_status_short_count": summary["status_short_count"],
    "status_count_matches_baseline": len(status_lines) == summary["status_short_count"],
    "status_lines_sample": status_lines[:5],
    "baseline_hashed_entries": len(rows),
    "checked_entries": len(rows),
    "missing_entries": missing,
    "mismatches": len(mismatches),
    "mismatch_details": mismatches[:20],
    "formal_matches_baseline": (formal_head == summary["head"] and formal_branch == summary["branch"] and len(status_lines) == summary["status_short_count"] and not mismatches and not missing),
    "dev_worktree": {
        "path": DEV, "branch": dev_branch, "head": dev_head,
        "head_is_round1_base": dev_head == "bf3bf4408ae5305ae3b333c42edfa8251a5e47b1",
        "dirty_entries": len(dev_status),
        "note": "Round2 changes are committed locally on dev/gr-dev-01-production; formal project untouched."
    }
}
json.dump(out, open(OUT, "w", encoding="utf-8"), ensure_ascii=False, indent=2)
print(json.dumps({k: out[k] for k in ["formal_branch", "formal_head", "status_short_count", "checked_entries", "mismatches", "missing_entries", "formal_matches_baseline"]}, ensure_ascii=False))
print("dev:", dev_branch, dev_head, "dirty:", len(dev_status))