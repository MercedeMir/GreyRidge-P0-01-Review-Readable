# GR-P0-06 commit_info placeholder correction

- Formal-repo first correction commit: `ef325f4f96324cf44b27c1f89d58fcb84f4e1760`; final cleanup of the explanatory literal and refreshed hash are included in the GR-P0-06R main evidence commit (not pushed/merged/rebased).
- Old public `GR_P0_06/12_GIT_PROTECTION/commit_info.md` SHA-256: `9c0bbb61c221a0efd03f34cb396562d32dd979a0ee015433ef02eefbb2320d4d` (contained an unreplaced placeholder).
- Corrected `commit_info.md` SHA-256: `feab8f0cc815dfce51852b3b6ac93f1bb44a4f450d947eba8d646d3585b3b563` (records main commit `00e826737cfec46dcc0f3338a44d0db4d67182f1` and full 00e8267/0852206/82fcdb7 chain/path lists; literal placeholder present: False).
- Old public `GR_P0_06_SHA256SUMS.txt` SHA-256: `f93eb479a8d88242876d2d8fcb7df8b83146cabf1bd0c613320c11275dc77c3c`.
- Corrected `GR_P0_06_SHA256SUMS.txt` SHA-256: `e4bd818a3e4a0958002efc09c7e53fc42ea83912d7c369777f9930351c4aa437`.

The public readback clone is synced with the corrected two files from the formal repo; the old `GR_P0_06/14_GITHUB_READBACK/readback_verification.json` is retained as a pre-correction historical snapshot (its old commit_info hash no longer matches the corrected file by design). GR_P0_06R includes a fresh readback for the corrected public tree in `06_GITHUB_READBACK/readback_verification.json`.