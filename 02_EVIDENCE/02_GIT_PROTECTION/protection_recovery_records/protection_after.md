# Protection Check — after

- Timestamp: 2026-12-27 11:37:25 +08:00
- Governance repo: `main` @ `3545409ba6cdbe14f61dd7b82451e3116c9cf401`, status entries: 9
- Formal repo: `wp/integrate-v035` @ `c5ff493b99dd882b4b13234d3d3be43db062576b`
- Branch match: **True**; HEAD match: **True**; Unity version match: **True** (`6000.7.0f1 (ea2b73bb28cf)`)
- Formal status entries: 28 (baseline: 25); diff: +3 / -0
  - ADDED: ` M README.md`
  - ADDED: `?? Assets/Editor/P0Verification.meta`
  - ADDED: `?? Assets/Editor/P0Verification/`
- RPAsset hashes match: **True**
  - `Assets/Settings/PC_RPAsset.asset`: `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA` (expected `4C1324BE5167758AF153CF60EDDC155D717F0BEFCAEAA019F178665D37758BFA`, match=True)
  - `Assets/Settings/Mobile_RPAsset.asset`: `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6` (expected `78C6EE31DBA885FA0558C28A4B27E5B91928054E0A474C1679B79C7A6DECFDF6`, match=True)
- Running Unity-family processes observed: 0
- **Protected baseline unchanged (strict): False**

Raw formal `git status --short`:
```
 M Assets/Settings/Mobile_RPAsset.asset
 M Assets/Settings/PC_RPAsset.asset
 M README.md
?? Assets/Editor/P0Verification.meta
?? Assets/Editor/P0Verification/
?? Docs/Evidence/VISUAL14E/
?? Tools/Blender/V14_ArmorFactory/AR_ArmorFactory_master.bak18_r14.blend
?? Tools/Blender/V14_ArmorFactory/NOTES_VISUAL14E_R14.md
?? Tools/Blender/V14_ArmorFactory/exports/occlusion8_r14.txt
?? Tools/Blender/V14_ArmorFactory/review/07_rework/clay15_r14/
?? Tools/Blender/V14_ArmorFactory/review/07_rework/lookdev16_r14/
?? Tools/Blender/V14_ArmorFactory/scripts_local/diag_count.py
?? Tools/Blender/V14_ArmorFactory/scripts_local/probe_bbox_y.py
?? Tools/Blender/V14_ArmorFactory/scripts_local/probe_occlusion8.py
?? Tools/Blender/V14_ArmorFactory/scripts_local/probe_sky_diag.py
?? Tools/Blender/V14_ArmorTex/build_log_r14.txt
?? Tools/Blender/V14_ArmorTex/build_log_r14b.txt
?? Tools/Blender/V14_ArmorTex/build_manifest_r14.py
?? Tools/Blender/V14_ArmorTex/make_before_after_r14.py
?? Tools/Blender/V14_ArmorTex/out_14c_backup/
?? Tools/Blender/V14_ArmorTex/out_14d_r13_backup/
?? Tools/Blender/V14_ArmorTex/out_14d_r1_backup/
?? Tools/Blender/V14_ArmorTex/preview/14e_r14/
?? Tools/Blender/V15A_ArtilleryTex/out/unity/
?? Tools/Blender/V15B_ResearchCenter/AR_ResearchCenter_final.blend1
?? Tools/Blender/V15B_ResearchCenter/AR_ResearchCenter_master.blend1
?? Tools/Blender/V15B_ResearchCenter/build/__pycache__/
?? Tools/Blender/V15B_ResearchCenterTex/out/unity/
```
