# Performance status — GR-DEV-01-R6-ART-REWORK-02

**Real FPS / frame time / GPU profiler measurement: NOT RUN.** Do not treat any number here as a performance result.

Static Editor capture-scene metrics (`GRDev01R6Rework02Capture.WriteAssetMetrics`, `rework02_asset_metrics.json`):

| Metric | Value | Now |
|---|---:|---|
| Gold-sample instances / spawn failures | 132 / 0 | static count |
| Zone draw calls (all renderers) | 300 | static count |
| Zone triangles | 4,504,195 | static count |
| Active scene mesh renderers | 193 | static count |
| Active scene mesh triangles | 4,518,951 | static count |
| Factory totals (draws / triangles) | 10 / 14,756 | static count |
| Textures (active materials) | 164 | static count |
| Runtime texture bytes (uncompressed estimate) | 2,053,038,243 (~1.91 GB) | static estimate |

These counts show the current gold-sample bench is heavy (~4.5M triangles, ~2 GB estimated runtime texture bytes) and would need LOD, texture compression/streaming and draw-call batching before any full-map replacement. No optimisation pass was run in REWORK-02, and no performance PASS is claimed.
