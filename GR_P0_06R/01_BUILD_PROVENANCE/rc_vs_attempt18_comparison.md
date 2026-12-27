# Old attempt18 vs GR-P0-06R Release Candidate — provenance comparison

- Old attempt18 record: `task=GR-P0-05`, `bundleVersion=0.44-p0-05-pc-verify`, `gitHead=ce35eaa613d85ef019d8a85305966d6777031cde`, EXE path `P0_05_EVIDENCE/builds/PC/attempt18/GreyRidgeFrontline_P0_05_Win64.exe`.
- New RC record: `task=GR-P0-06R`, `bundleVersion=0.44-p0-06r-pc-verify`, `gitHead=ef325f4f96324cf44b27c1f89d58fcb84f4e1760`, EXE path `E:/Game_AI_Agent/GreyRidgeGame/Docs/Evidence/GR_P0_06R/build/PC/attempt1/GreyRidgeFrontline_P0_06R_Win64.exe`.
- Old attempt18 EXE stub SHA-256 = `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab` (575,488 bytes).
- New RC EXE stub SHA-256 = `729e4487c655a72b64e6c69e5bbacc3b61fc2b672497017d4f0b624d585eb3ab` (575,488 bytes).
- The two EXE stub files are byte-identical because this is Unity's generic Windows launcher stub. Therefore the EXE stub hash alone must not be used as the build identity discriminator.
- Decisive identity evidence: new RC `GreyRidgeFrontline_P0_06R_Win64_Data/globalgamemanagers` contains `0.44-p0-06r-pc-verify` and does NOT contain `0.44-p0-05-pc-verify`; old attempt18 `GreyRidgeFrontline_P0_05_Win64_Data/globalgamemanagers` contains `0.44-p0-05-pc-verify` and does NOT contain `0.44-p0-06r-pc-verify`.
- Runtime log `GRP0_05-VERIFY BOOT` prints `version=0.44-p0-06r-pc-verify`, and the Mono/player paths point to `GR_P0_06R/build/PC/attempt1`.
- Build record new RC: `task=GR-P0-06R`, `bundleVersion=0.44-p0-06r-pc-verify`, `gitHead=ef325f4f96324cf44b27c1f89d58fcb84f4e1760`, `worktreeDirty=true`, 712 worktree status entries with recorded hashes, 171 source manifest entries, total size 546,629,447 bytes.

| data file | old attempt18 SHA-256 | new RC SHA-256 | identical |
|---|---|---|---|
| globalgamemanagers | a27b4cadc82900e23fb5365796d6de60759546d871e3ed5b818cf53546827640 | d863ee73d81f1f2060695c92af73fa24db632dbc424658433b39f2f448526c3c | False |
| globalgamemanagers.assets | fd69e4409e50b2a8bfb8be6363a951521184afd6e29db95ba8f1ed268223b6d3 | 7c808690ec7896d942aa6605280497265728138855800e2fc1ba73ef4f915ef7 | False |
| resources.assets | 7b9c59329a7afe570c0b0ad1372c34483086b17c61aae9df432813dd504ea039 | 160c6a13850d1b0585a932bed6e9ca423c51496b2f973192690cb58bf8a4b1ed | False |
| resources.assets.resS | 7be8f2f6830c3206ab57bfdf536cffea326227ac65a972806f40b609c79dc409 | 7be8f2f6830c3206ab57bfdf536cffea326227ac65a972806f40b609c79dc409 | True |
| Managed/GreyRidge.P1.Runtime.dll | ff6a225e62e7372af74949ce3f3306c67930ac3f85e23d372a797e43c9a5013a | ff6a225e62e7372af74949ce3f3306c67930ac3f85e23d372a797e43c9a5013a | True |
| Managed/GreyRidge.P1.Runtime.pdb | c4b775434604cfd9364c08b79a25d787140036af388a869cd74a74bdec5009b2 | c4b775434604cfd9364c08b79a25d787140036af388a869cd74a74bdec5009b2 | True |
| boot.config | e85f623de1e183667caa1497f57c25e25ad8eefdc127686730c0a78d9a3fc722 | 1fdfb5a3e85a275a8a716eb0069f5e72fcd78e74ab3b0cbb3cd6ad3041175700 | False |

The runtime assembly and `.resS` are identical to old attempt18 (as expected for the same GR-P0-06 runtime source and resources), while identity/metadata payloads (`globalgamemanagers`, `globalgamemanagers.assets`, `resources.assets`, `boot.config`) differ, matching the new task name, bundleVersion and output path.