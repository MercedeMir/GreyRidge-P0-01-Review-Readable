# Performance and Android Status — GR-DEV-01-R6-ART-REWORK-01

## Runtime performance (not re-measured this round)

- No new runtime frame-time benchmark was executed in this round. The task forbids GUI automation, and the existing Round 6 performance script launches the built player fullscreen; therefore it was not run.
- Historical **Windows Combat 52.10 ms over-limit record is retained and NOT auto-upgraded to PASS**. (See prior Round 6 performance evidence in `GR_DEV_01_ROUND6/I_PERFORMANCE/`.)
- Static/render evidence captured this round (from `SCREENSHOTS/rework_asset_metrics.json` / capture log):
  - Showcase: 49 renderers, 81,252 triangles.
  - Battlefield art: 154 renderers, 76 trees, 285 bushes, 420 grass tufts, 33 props, 4 ruins, 64 rocks; terrain baked, splat bakedV2, groundPbr cc0_3layer.
  - Reworked asset triangle counts: R6_House 21,194; R6_Ruin 19,380; R6_Rocks 16,000; R6_Broadleaf 3,342 / 3,056; R6_Conifer 6,646; R6_DeadTree 826; R6_ShrubCluster 2,142 each.
  - V14 R6 structure: 9 material groups, 14,744 triangles (old renderers disabled, not destroyed; nodes/colliders preserved).
- Performance impact of the new ground shader/textures/trees and V14 rebuild still requires a fresh runtime benchmark in a later authorized step; it must not be declared improved or passing without measurement.
