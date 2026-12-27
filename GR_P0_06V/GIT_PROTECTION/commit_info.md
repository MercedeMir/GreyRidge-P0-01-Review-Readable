# GR-P0-06V · Git Protection & Commit Info

## Formal project

- Repo: `E:\Game_AI_Agent\GreyRidgeGame`
- Branch: `wp/integrate-v035`
- Start HEAD: `200c8272b15662dc117070c181ed3c3fb420f5d6`
- Payload commit: `d87889780022a7b4cf9f6a190bc77127cb210d4d` — `docs(evidence): add GR-P0-06V visual review access pack`
  - 80 files, all under `Docs/Evidence/GR_P0_06V/`
  - `git add` used explicit path only (`Docs/Evidence/GR_P0_06V`), no `git add -A` / `git add .`
  - No Push, Merge, Rebase or history rewrite on formal repo
- Follow-up local commit contains this report, `GITHUB_READBACK/visual_readback_verification.json` and `GIT_PROTECTION/commit_info.md` under `Docs/Evidence/GR_P0_06V/` only; final formal HEAD is recorded in the final handoff message / local `git log -1`.
- Pre-existing user tracked modifications at start (unchanged, not committed): `Assets/Settings/Mobile_RPAsset.asset`, `Assets/Settings/PC_RPAsset.asset`, `README.md`.
- Pre-existing user untracked files (718 snapshot entries): preserved 718/718 MATCH.

## Protection checks

- 8/8 protected files MATCH (`protected_hashes_start.csv` vs `protected_hashes_final.csv`).
- 718/718 user uncommitted snapshot MATCH (`user_snapshot_preservation_check.json`).
- 130/130 original PNG unchanged (`SOURCE_MAPPING/original_png_immutability_check.json`).
- Unity / build processes: not started in GR-P0-06V.

## Public review repository

- Repo: `https://github.com/MercedeMir/GreyRidge-P0-01-Review-Readable` (branch `main`)
- Start HEAD: `f4f32259b5d44716f8f4f11fd0a97f7e18e7370d`
- Payload commit: `96721be4cac1a0dfd33a924e66677b8731b6a1bd` — `docs(GR-P0-06V): publish visual review access pack`
  - 80 files under `GR_P0_06V/`
  - Pushed with `git push origin main` (per-command proxy override used because local global git proxy `127.0.0.1:51843` was unreachable; global git config not modified)
- Follow-up public commit adds `GR_P0_06V_EXECUTION_REPORT.md`, `GIT_PROTECTION/commit_info.md`, `GITHUB_READBACK/visual_readback_verification.json`; final public HEAD is recorded in the final handoff message / `git log -1`.

## Readback

- Anonymous commit-pinned readback on payload commit `96721be4cac1a0dfd33a924e66677b8731b6a1bd`:
  - repo tree blobs: 1627; `GR_P0_06V/` tree files: 80
  - non-self verified: 80/80; HTTP 200: 80/80; SHA-256 match: 80/80; Git blob match: 80/80; failed: 0
  - categories verified: JPEG proxies 60; contact sheets 4; CSV 6; Markdown 2; other 8
  - self-generated `GITHUB_READBACK/visual_readback_verification.json` excluded from verification; absent in payload commit, published in follow-up and excluded in consolidated readback JSON.