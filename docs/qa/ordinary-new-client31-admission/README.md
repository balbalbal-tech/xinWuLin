# New Client: eight-window 31-map admission regression

This is a new, evidence-only regression after the single-Mount manifest change. All eight windows use the same actual Client `947fd100…`, Client Shared `6aec6f1f…`, unchanged Host `9a1e58c4…` and Host Shared `6761fd6f…`. The previous `7f23b9ab…` 31-map matrix is preserved as older-binary evidence, not reused to claim this result.

The fresh run starts from the complete lawful map-1 record-245 terminal. Each subsequent independent window resumes the preceding complete Store terminal only after its audit passes. All eight Main, strict relay and complete-prefix Store gates pass: **894 Main checks, 31 Travel operations, 31 distinct maps (29 native + 2 explicitly NEW road experiments)**, ending back at map 1, epoch 96.

| Segment | Route | Main checks | Main seconds |
|---|---|---:|---:|
| 1 | 1 → 3 → 25 → 35 → 38 | 114 | 45.408 |
| 2 | 38 → 67 → 105 → 71 → 29 | 114 | 29.732 |
| 3 | 29 → 107 → 22 → 33 → 8 | 114 | 37.788 |
| 4 | 8 → 9 → 27 → 86 → 34 | 114 | 40.700 |
| 5 | 34 → 39 → 41 → 93 → 4 | 114 | 51.333 |
| 6 | 4 → 7 → 14 → 134 → 5 | 114 | 51.461 |
| 7 | 5 → 36 → 37 → 12 → 2 | 114 | 57.741 |
| 8 | 2 → 168 → 170 → 1 | 96 | 41.901 |

These are eight bounded windows, not one uninterrupted 356.064-second session. The original per-window 85-second Main and 90-second engine limits remain unchanged. Main time is separate from driver time and is not a loading-only benchmark.

## What was checked

The new matrix in `final/source-binary-map-matrix.json` links each actual admission to its raw joint-gate/replay hashes, probe and independent Store audit, with 11 current production source pins and 124 map/ground/rendering/navigation sidecar hashes. It checks actual map/resource identity, current map epoch, retained NPC/monster/source-portal counts, Main published health/pose readiness, read-only targets and actual Roster/health pagination. Health-page collection is keyed by `(map, epoch)` and the first received snapshot hash; it is combined with strict product Main readiness, **not** an assertion that the helper compares the exact currently published Main snapshot SHA string. Zero health rows still require one real empty health page.

Strict relay gates observe zero Attack, Revive, Inventory or task-mutation frames; the two observed guide-operation frames are decoded with the actual production codec as Read. The aggregate Store audit verifies the original complete prefix 0–245 and final chain 0–292, with exactly 16 legitimate Resume and 31 Travel records, no extra gameplay commits. Previously carried targets remain unchanged; map 3 legitimately initializes its 164 target rows on this chain. Final player state is HP 100, life 2, health revision 6, level 1, 70 earned / 0 spent.

Unlike the old multi-branch matrix, these eight windows form a single serially continued lineage covering all 31 maps. They remain separate process windows with normal reconnect/Resume, not one continuous connection. Map 1 is 新手村武林盟; map 25 is 泉州.

## Boundaries

- Admission and scoped state/pagination do not certify all-map combat, quests, loot, source-flag lifecycle behavior or original GS parity.
- Maps 168/170 retain explicit NEW point-road metadata, artifact and entry-policy checks. They are not recovered native navigation or original spawn proof.
- Retained source counts do not establish complete original GS spawn populations. The 930 possible NEW guide API edges were not all traversed.
- These are actual headless Main/node/state checks, not pixel-renderer acceptance. Renderer remains HOLD.
- Earlier Wulai contract-expectation failure, mixed-map-3 Catalog-positive failure, old map-35 death, old map-29 scrolling failure and old return1 strict-wire failure are not overwritten by new windows.
- Reclaimed files are explicitly approved regenerable asset copies after completed evidence gates, with receipts retained. Logs, source pins, original failures, raw results and Store evidence are not silently discarded. The assets summary does not turn an older Client failure into a PASS.

The 47 original safe files and their manifests are included unchanged, plus this README. No product source or raw saves/private role credentials are included. Publication itself makes no CI-pass or visual-acceptance claim.
