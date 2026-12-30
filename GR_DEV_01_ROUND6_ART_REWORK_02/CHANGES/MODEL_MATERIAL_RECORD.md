# Model & Material Record — GR-DEV-01-R6-ART-REWORK-02

## 1. What actually changed in the production method

REWORK-02 stops relying on procedurally assembled low-poly stand-ins for natural assets:

- **Natural scatter assets (trees, shrubs, ferns, weeds, rocks, dead log) are now Poly Haven CC0 scan geometry** converted in Blender to FBX, keeping actual trunk / branch / leaf / rock-face geometry and 2K PBR texture slots. 37 FBX files are present in `Assets/GreyRidge/Art/Rework02/Models` (1,020,827 triangles total in the FBX assets before instancing).
- **Ground is rebuilt as a baked 88 m × 74 m macro material + 4-layer world-tiled PBR detail system** rendered by the new `GreyRidge/GroundR2` shader. Macro maps were offline composited from CC0 Poly Haven photo textures (`bake_ground_r2.py`); no AI imagery is used. Ground mesh: 52,297 vertices / 103,680 triangles; far apron: 25,821 vertices / 51,000 triangles.
- **House, ruin and V14 factory** remain the in-project procedural builders / existing V14 prefab; REWORK-02 refines their materials, roof, wall-base, rubble and yard props. **They are NOT newly replaced by external scan / hero models.** This distinction is important and is repeated in the final report.
- **Lighting / capture bench**: every screenshot uses one scene, one PC_RPAsset, HDR, MSAA 4, same sun (43,324,0 intensity 1.36), same ambient (0.550,0.565,0.560) and same post stack. Only camera pose changes. 132 gold-sample instances spawned with 0 spawn failures; 500 legacy renderers are runtime-hidden (never deleted, colliders/functions untouched), leaving 14 factory-child renderers visible + 9 runtime-restyled factory renderers.

## 2. Material table (runtime-created URP materials in `P1GoldSampleR2.cs`)

| Material key | Texture set (all CC0 Poly Haven unless noted) | Tint / tiling notes | Used on |
|---|---|---|---|
| `R2_GroundR2_Material` | `GroundR2_Albedo` 4096×3444, `GroundR2_NormalGL` 2048×1722, `GroundR2_ARM` 2048×1722, `GroundR2_Control` 2048×1722; detail layers `Detail_Grass` (forrest_ground_01), `Detail_Gravel` (gravel_road), `Detail_Mud` (muddy_tracks), `Detail_Litter` (forest_floor) | World rect (-16,-22,88,74); detail tiles/m (0.46,0.55,0.50,0.36); mirrored UV clamp 0.0025–0.9975; ambient fill `SampleSH*_AmbientScale + (0.22,0.23,0.205)` | GroundR2 macro mesh + far apron |
| `House_Plaster` | damaged_plaster diff/nor/ms/ao | tint (0.98,0.95,0.90), tiling 0.48, bump 1.15 | House walls |
| `House_PlasterDamp` | worn_cracked_plaster | tint (0.84,0.82,0.77), tiling 0.50 | House damp/lower wall patches |
| `House_Wood` | weathered_brown_planks | tint (0.86,0.83,0.77), tiling 0.52 | Doors, shutters, porch, fence, firewood |
| `House_Brick` | worn_brick_wall | tint (0.92,0.88,0.84), tiling 0.46 | Exposed brick/reveals |
| `House_Stone` | old_stone_wall | tint (0.92,0.90,0.86), tiling 0.46 | Stone foundation/stepping stones |
| `House_Concrete` / `House_Metal` | concrete_floor_worn_001 / rusty_metal_02 | tint muted, tiling 0.42 / 0.70 | Threshold, gutters, small details |
| `RoofClay` | grey_roof_tiles_02 | tint (0.94,0.91,0.86), tiling 0.28, bump 1.3 | House roof planes (REWORK-02: replaced saturated orange roof) |
| `RidgeClay` | grey_roof_tiles_02 | tint (0.76,0.74,0.70), tiling 0.52 | Roof ridge caps / porch roof |
| `Ruin_Plaster` | damaged_plaster | tint (0.88,0.85,0.80), tiling 0.40, 2-sided | Ruin standing plaster walls |
| `Ruin_Brick` | worn_brick_wall | tint (0.84,0.76,0.69), tiling 0.52, 2-sided | Exposed ruin brickwork + front wall footing |
| `Ruin_CharBrick` | worn_brick_wall | tint (0.50,0.45,0.41), tiling 0.52 | Charred brick zones |
| `Ruin_CharWood` | weathered_brown_planks | tint (0.68,0.59,0.51), tiling 0.72, 2-sided | Broken beams / charred timber |
| `Ruin_Rubble` | old_stone_wall | tint (0.82,0.76,0.70), tiling 0.72, 2-sided | Rubble mounds (REWORK-02: replaced red-soil look) |
| `Ruin_RubblePlaster` | damaged_plaster albedo/normal + concrete_floor_worn_001 ms | tint (0.74,0.70,0.64), tiling 0.80 | Plaster rubble chunks |
| `F_Concrete` | concrete_floor_worn_001 | tint (0.95,0.94,0.91), tiling 0.44 | Factory base/floor/pads/lamps |
| `F_Brick` | worn_brick_wall | tint (0.88,0.82,0.76), tiling 0.44 | Factory brick base |
| `F_WallSteel` | worn_corrugated_iron | tint (0.90,0.95,0.97), tiling 0.48, bump 1.25 | Factory corrugated wall skin |
| `F_Roof` | worn_corrugated_iron | tint (0.70,0.75,0.79), tiling 0.46, bump 1.2 | Factory grey steel roof |
| `F_Steel` / `F_Galv` | metal_plate_02 | tint (0.64,0.67,0.68) / (0.90,0.93,0.95), tiling 0.52 / 0.56 | Structure, frames, ladders, pipes |
| `F_Yellow` / `F_Dark` | plain URP Lit colours | yellow (0.64,0.48,0.12) / dark (0.065,0.075,0.082) | Safety markings / openings |
| `Prop_TankShell` | worn_corrugated_iron | tint (0.86,0.88,0.85), tiling 0.42 | Two vertical yard tanks |
| `Prop_Pipe` | rusty_metal_02 | tint (0.68,0.66,0.62), tiling 0.80 | Pipes, barrel rings |
| `Prop_Crate` | weathered_brown_planks | tint (0.84,0.80,0.73), tiling 0.85 | Shipping crate cluster |
| `Prop_BarrelBlue` / `Prop_BarrelRust` | metal_plate_02 / rusty_metal_02 | blue tint (0.28,0.41,0.52) / rust tint (0.64,0.50,0.40) | Barrel clusters |
| Scan-model materials | Each CC0 scan’s PBR slot textures (diff/nor/ms/ao converted to URP Lit) | Foliage slots forced `_Metallic=0`, `_Smoothness=0.42` for matte leaves | Trees, shrubs, ferns, weeds, rocks, dead log |

All external texture sources and licenses are enumerated in `../PROVENANCE/TEXTURES_SOURCE_LICENSE.csv`; scanned model sources in `../PROVENANCE/MODELS_SOURCE_LICENSE.csv`.

## 3. Model assets and counts (from capture18 metrics)

| Gold-sample group | Instances / renderers | Draws | Triangles | Notes |
|---|---:|---:|---:|---|
| `R2_GroundR2_MacroDetail` | 1 renderer | 1 | 103,680 | 88 m × 74 m displaced ground mesh, no shadow caster |
| `R2_GroundR2_FarApron` | 1 renderer | 1 | 51,000 | Smooth transition to flat surrounding field height |
| `R2_Gold_House` + yard (stepping stones, fence, firewood) | 15 renderers | 13 | 17,086 | 12-renderer house (15,514 tris) + 3 yard props; REWORK-01 procedural geometry, REWORK-02 material/roof refinement |
| `R2_Gold_Ruin` | 13 renderers | 13 | 20,142 | Wall footing, raised mounds, 88 brick / 22 tile / 14 concrete fragments; procedural |
| `R2_Rocks_Outcrop` | 17 renderers | 17 | 267,285 | 17 unique CC0 scan rock FBX (boulders, rock face, moss rock sets) |
| `R2_Trees_Forest` | 40 renderers | 127 | 3,751,498 | CC0 scan broadleaf, conifer and standing dead-tree models (9 conifer instances, 5 conifer models/trees added in REWORK-02 iterations) |
| `R2_Shrubs_Undergrowth` | 75 renderers | 105 | 289,080 | CC0 scan shrubs, ferns, weeds |
| `R2_FactoryProps` | 23 renderers | 23 | 4,424 | 2 tanks, pipes, crate cluster, barrel cluster, 2 lamps, electrical cabinet, loading dock |
| `V14_ArmorFactory_R63` (existing prefab) | 27 renderers (10 active draws) | 10 | 14,756 | Existing V14 mesh/prefab untouched; 9 renderers material-swapped at runtime; `P1Building` ambient disabled only in static capture |
| **Gold-zone totals** | **185 renderers** | **300** | **4,504,195** | Active scene total: 193 mesh renderers / 4,518,951 tris; 164 active textures / 2,053,038,243 runtime bytes |

These are static Editor capture counts, **not FPS / frame time**. No LODGroup or performance profiling was added in this round.

## 4. Asset change classification (honest)

| Asset | Classification | What changed |
|---|---|---|
| Ground material + shader | **Truly rebuilt** | New `GreyRidge/GroundR2` shader; new 4096×3444 macro maps + 4 detail layers; new displaced ground mesh and far apron; removed old flat green ground in the bench; removed shader out-of-bounds neutral wedge and UV seams; added contact-friendly ambient fill and road/crater/yard/ruts baking. |
| Trees / shrubs / ferns / weeds | **Truly rebuilt** | Replaced old procedural low-poly cones/leaf cards with 34 CC0 scan FBX + 3 derived dead trees; 17 unique rock FBX; actual leaf/branch/rock geometry and PBR slots; foliage shininess reduced. |
| Rocks | **Truly rebuilt** | 17 distinct CC0 rock scans placed/rotated/scaled individually; not one rounded mesh repeated. |
| House | **Refined, not fully remodelled** | REWORK-01 C# procedural house mesh retained (15,514 tris); REWORK-02 swapped roof to grey slate tiles, unified walls/wood/brick/stone with CC0 PBR, added roof/porch/foundation trim adjustments and yard props. |
| Ruin | **Refined, not remodelled** | REWORK-01 procedural wall segments retained; REWORK-02 added wall-base footing that follows crater terrain, raised rubble mounds (front 0.82 m / interior 0.65 m / right 0.40 m / back 0.36 m), increased fragment count and changed materials (charred brick/wood/stone rubble). No new structural scan or simulation-based collapse. |
| V14 ArmorFactory | **Retained existing prefab; restyled** | Existing R63 geometry (14,756 tris) + production/collision/interaction untouched; 9 renderers swapped to CC0 worn brick/corrugated steel/concrete/steel; added procedural yard props (2 tanks, pipes, crates, barrels, lamps, electrical cabinet, loading dock). Box volume and louver/grille windows remain from V14. |
| Old containers / blue-dome lab / old base buildings | **Not modified; hidden for bench isolation** | `HideLegacyVisuals` disables 500 legacy renderers at runtime in the capture session only; objects and colliders remain; no deletion or destruction. Thus REWORK-02 screenshots do not show them, but the normal game map still contains them. |

## 5. Known residual visual risks (do not treat as PASS)

- House/ruin/factory shells remain procedural/legacy meshes; material upgrades cannot fully hide simple silhouette and box logic. The ruin may still read as assembled blocks to a strict reviewer; the factory may still read as a dressed box with louver windows.
- Distant apron is flat: D3 horizon shows two low flat green mounds and sparse/empty background. Asset-to-ground integration outside the inner 88 m × 74 m bake is limited.
- C5 left-front wall base retains a small dark seam; C1/C4/C11 house foundation shows a thin blue-grey trim band.
- Conifers are relatively thin/sparse in silhouette; close-up scan foliage alpha edges can still show in places; no wind or LOD.
- Ground detail relies on world-tiled textures over a single 4096 macro map; extreme close-ups or much larger maps will need higher texel density/triplanar detail and stronger variation.
- These are visual judgment items for ChatGPT independent review; MainAgent does not sign off art PASS.