# GR-P0-06W — Public Commit Graph & Readback Consistency Analysis

Generated: `2026-12-28T03:05:16+08:00`

## Commits investigated

- GR-P0-06V payload commit: `96721be4cac1a0dfd33a924e66677b8731b6a1bd`
- GR-P0-06V prior verified commit: `83ff409d9a539dfb74a33ed0e3d0c0302d20a990`
- GR-P0-06V final `main`: `750a46aa4da00c6a97a8f61b5bb1b2b3c8c5ab53`
- Parent chain observed in local clone: `f4f32259b5d44716f8f4f11fd0a97f7e18e7370d` -> `96721be4cac1a0dfd33a924e66677b8731b6a1bd` -> `83ff409d9a539dfb74a33ed0e3d0c0302d20a990` -> `750a46aa4da00c6a97a8f61b5bb1b2b3c8c5ab53`

## Answers to required checks

1. **Parent-child relationship**:
   - `96721be` is parent `f4f3225`. Commit subject: `docs(GR-P0-06V): publish visual review access pack` (80 files under `GR_P0_06V/`).
   - `83ff409` has parent `96721be`. Commit subject: `docs(GR-P0-06V): add execution report and initial readback verification` (3 files added).
   - `750a46a` has parent `83ff409`. Commit subject: `docs(GR-P0-06V): publish consolidated anonymous readback verification` (1 file modified: `GR_P0_06V/GITHUB_READBACK/visual_readback_verification.json`).
2. **`83ff409` ancestor of `750a46a`**: YES (`git merge-base --is-ancestor` exit 0).
3. **Did `750a46a` add or modify GR_P0_06V files after `83ff409`**: `git diff --name-status 83ff409 750a46a` returns exactly `M GR_P0_06V/GITHUB_READBACK/visual_readback_verification.json` — only the self-generated readback JSON was refreshed; all 82 non-self files are byte-identical.
4. **Current `main` at readback**: GitHub API `commits/main` = `750a46aa4da00c6a97a8f61b5bb1b2b3c8c5ab53` (matches user-provided final main).
5. **Final index/report/JPEG/SHA files exist in `750a46a`**: `git ls-tree -r --name-only 750a46a GR_P0_06V | wc -l` = 83 files, including `REVIEW_ACCESS_INDEX.md`, `VISUAL_REVIEW_REPORT.md`, `GR_P0_06V_EXECUTION_REPORT.md`, `SHA256SUMS.txt`, 60 JPEG proxies, 4 contact sheets, source mapping, protection records and the self readback JSON.

## Fresh readback at 750a46a

- Commit-pinned anonymous GitHub API tree + Raw URL readback executed against `750a46aa4da00c6a97a8f61b5bb1b2b3c8c5ab53`.
- `GR_P0_06V/` files in tree: 83 (self readback JSON present).
- Excluding self readback JSON: **82/82** HTTP 200, **82/82** SHA-256 match, **82/82** Git blob match, `failed_files=[]`.
- Category counts (non-self): independent JPEG proxies 60; contact sheets 4; CSV 6; Markdown 4; other 8.
- Current main equals verified commit: `branch_head_matches_verified_commit=true`.
- Result JSON: `GITHUB_READBACK/final_main_readback_verification.json`.

## Target repository suitability

`MercedeMir/GreyRidge-P0-01-Review-Handoff` is public but only hosts the legacy encrypted GR-P0-01 ZIP handoff (`README.md`, `SHA256SUMS.txt`, release asset; default `main` = `2dd8d7c5ac961b5da04e8b57f672153e3598b627`; GitHub Pages not enabled). It is unsuitable for a static visual review gallery. Per execution order, the static gallery is published under `MercedeMir/GreyRidge-P0-01-Review-Readable/GR_P0_06W/`, referencing existing `GR_P0_06V` JPEGs without duplication.
