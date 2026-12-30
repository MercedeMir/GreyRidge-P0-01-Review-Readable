# Formal project protection — GR-DEV-01-R6-ART-REWORK-02

`protection_verification.json` was produced by `src/round6_art_rework02_protection_verify.py` (new OUT path; it does not overwrite REWORK-01 protection evidence).

It verifies, against `GR_DEV_01/00_BASELINE/baseline_summary.json` and `formal_workspace_file_hashes.csv`:
- formal project `E:\Game_AI_Agent\GreyRidgeGame`, branch `wp/integrate-v035`, HEAD `90dde4078dbe311ead4e6c92a214cd12d2270012` matches frozen baseline;
- formal git status count matches baseline; all 917 baseline-hashed workspace entries exist with identical size/SHA-256; 0 mismatches, 0 missing;
- formal and DEV01 worktrees are physically separate and have different git top-levels;
- formal project was never modified, pushed, merged or rebased in this task.

DEV01 local commit and history are preserved; no history rewrite; no push of the formal project; Round 1–5 and REWORK-01 public evidence untouched.
