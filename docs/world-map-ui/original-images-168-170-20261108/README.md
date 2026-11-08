# Original local images for maps168/170

This resource-only subfeature fills the two materialized-image gaps found by the preceding source coverage audit. It is stacked on the audit commit da0e569b517c0f80ca94e16f37f30f162d120e58; it contains neither the zoom-center candidate nor the uncompleted exact-ID-search candidate.

## Exact source bytes

Both files were fetched from the original `balbalbal-tech/jianxia2` repository at fixed revision `10997606fbcb870f23762487239e6a5fa9f7db72`. The GitHub Contents API returned the exact source path and previously recorded Git blob. No image generation, resizing, drawing or recompression was used.

- Map168 胭脂小筑: `Assets/OtherAssets/Texture/mapbound/168.png`, blob `db6608d0e41d54a8149050c3113a9996cadf6db9`; 33,218 bytes, 256×256 RGBA; SHA256 `e7b40fd55d17e8bcf9f9579d6b1309f4c22711fbbe42095be6f6b995df4d5a93`.
- Map170 洞房花烛: `Assets/OtherAssets/Texture/mapbound/170.png`, blob `5cc4e50fd80b2fa3a62adc0498c24796c39a9858`; 61,884 bytes, 512×256 RGBA; SHA256 `253211b369197a627b3a5c04a92a4e1bc3a06fd569efd26af836cd0f5092e5bf`.

The files now occupy the existing `client/assets/ui/source/worldmap/local/{sceneId}.png` path resolved by `OriginalWorldMapLocalMap.TexturePath`. The two new entries are in the same provenance manifest as the existing original images. Their stale rows were removed from the missing-resource report: 160 becomes **158**. Total materialized local images are now **31**, and all three profiles have 31 image/calibration pairs. This does not add navigation to profiles that do not already admit those maps.

## Existing behavior and boundaries

No C# code, map configuration, map bounds, logical dimensions, navigation artifact, permission or save rule changed. Original logical dimensions remain 1056×576 for map168 and 1075×716 for map170. They are intentionally not replaced with the PNG pixel sizes.

The existing detail builder returns early when its image is missing. Supplying the exact image makes its existing marker/zoom/view code reachable for those configured maps. On a current allowed map, this also makes the existing point/coordinate intent controls reachable; this is **not** merely a decorative change. The unchanged UI checks current/selected map, owner epoch, valid position, active generation and scope. The unchanged `New_ConfiguredWorldMain.WorldMapPoint.cs` consumer additionally checks connection, readiness, life, admitted world, modal/pending operations and exact map/epoch before issuing the existing authoritative `Move`. The existing server path/admission may still reject an unreachable coordinate. No click, move, transfer or gameplay request was executed by this resource task.

Maps168/170 remain NEW radius-zero point-agent experiments, not original native NavMesh restoration. Missing image recovery is not proof of collision, original NPC content, coordinate accuracy in an actual engine session or complete playability.

## Verification performed

- Exact Git blob, SHA256, file length, source revision/path and PNG header matched both downloaded files.
- Pillow verified and fully decoded both PNGs; RGBA dimensions, decoded-pixel hashes and nonempty bounds are recorded in `decode-results.json`. Both images were also visually inspected as original isometric interior maps.
- Standard-library source audit passed for all **33** materialized original images and all three **189-row** profiles. `coverage.json` records input pins, the current **158** missing-image set and separate native/experimental status. Both experimental maps now have image/calibration pairs; 16 other configured maps still lack calibration.
- **16** lightweight tests passed, including dedicated immutable upstream-blob checks for these two resources plus the prior malformed/corrupt-input tests.
- No .NET compilation, Godot/Host execution, Windows pixel acceptance, navigation test or live-save mutation occurred. The existing shared engine-lock uncertainty and resource guard were not bypassed or changed.

Reproduce the static checks with the two Python commands in the preceding audit README. The earlier audit report is a historical pre-materialization snapshot; use this report for the new resource state.
