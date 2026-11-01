# Final 31-map admission evidence (no product changes)

This evidence-only release preserves seven single-map windows and the final 1 → 25 → 1 read-only window. The per-map matrix in `final25/final31-source-binary-matrix.json` identifies the actual successful Main episode, exact Client/Host/Shared binary hashes and independent Store audit hash for each of the 31 selected runtime maps. All 31 primary episodes use the same final product binaries. Older map-25 evidence is not substituted for the new final-binary test. This is a multi-window, multi-branch coverage union, not a claim that one character traversed all 31 maps in the final chain: the final record-243 chain contains 30 durable map hashes and 5,924 targets, excludes map 3, and the matrix cites map 3 from its separate legitimate same-binary `player-revive-continuation-01` branch.

## Scope and measurements

| Single window | Main checks | Main seconds | Health rows / pages |
|---|---:|---:|---:|
| 5 | 37 | 35.320 | 814 / 26 |
| 36 | 37 | 53.313 | 930 / 30 |
| 37 | 37 | 45.265 | 214 / 7 |
| 12 | 37 | 26.976 | 0 / 1 empty page |
| 2 | 37 | 21.092 | 0 / 1 empty page |
| 168 | 40 | 19.652 | 0 / 1 empty page |
| 170 | 40 | 17.804 | 0 / 1 empty page |

Each single window resumes the complete preceding legitimate Store terminal, performs one guide Travel and no combat, and has an independent complete-prefix/root audit. The sequence advances durable records 215 → 236 through two Resume records and one Travel per window, with permitted first-map genesis records; retained prior target states, player life and the 70 earned / 0 spent ledger remain unchanged. Empty health snapshots still require a real empty page, not zero packets.

The final window passes 58 Main checks in 33.960 seconds (driver 50.65 seconds), with two Travel operations, map 25 at epoch 55 and return to map 1 at epoch 56. Map 1 is 新手村武林盟; map 25 is 泉州. The exact production codec decodes both actual 63022 frames as Read (operation/action/target zero, empty token), with original-byte hashes retained. No Attack, Revive or Inventory request occurs. Store records 239 → 243 contain two Resume and two Travel records, no new target genesis or task/reward mutation. Final state is HP 100, life 2, level 1, 70 earned / 0 spent. Decoder observation preserves forwarded bytes but is not a latency-neutral performance benchmark.

## Failures remain failures

The earlier 170 → 1 window passes Main (37 checks / 22.920 seconds) and Store validation but **fails its strict wire allowlist**: its observer recorded opcode 63022 without the operation. That operation remains unrecorded; neither Store silence nor the subsequent successful codec-enabled window backfills it. Its committed terminal is a legitimate continuation source, not evidence of a whole-window PASS. The original failure record and restoration receipt for mistakenly selected cleanup assets remain in `final25/`; all 20,728 affected assets were restored with size/SHA verification and zero missing files.

Earlier map-35 actual death/failed return and map-29 insufficient-scroll failures are also retained in their published evidence. Successful, separately identified lawful continuations supply primary admission evidence for those maps; they do not rewrite the failures. The final window's auxiliary first-health collector is keyed by map **and epoch**; older map-only helper counts must not be generalized to independent full wire counts for every return epoch. Actual product admission continues to require current-owner published snapshots.

## What is not certified

- This is actual headless Main admission and scoped snapshot evidence for **29 native source maps plus 2 explicitly NEW road experiments (168/170)**. Road adapters are not recovered original native navigation.
- 189 source configurations, 31 selected runtime maps and 930 NEW guide API edges are different scopes. API edge availability does not prove every edge was traversed.
- Retained catalog counts are not verified original GS full NPC/spawn totals. Original unknown counts remain unknown.
- Admission does not establish combat, quests, all lifecycle behavior, non-empty inventory behavior, visual fidelity or pixel-renderer acceptance on all maps. Renderer remains HOLD.
- Main seconds, driver elapsed time and build time remain separate. Original budget receipts, the isolated codec-helper compile failure/retry and QA warnings are preserved; no new product build or CI success is claimed by publication.

All original evidence JSON files are included byte-for-byte, with their original manifests. This release contains no product source, raw saves, account/role identifiers or capability/token values.
