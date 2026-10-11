# GS2359 / GS2360 / GS2458: actual field105 batch

A fresh isolated real-Host session passed 649 game assertions and all six execution stages. There were 10 CombatTest commands and 3 ordinary movement requests during the test combat phase. Registration and character creation are outside that count. Both processes exited zero; natural child release was confirmed at 2026-10-11 13:52:59.468656 UTC.

## Observed results

- GS2359, slot 0: Damage 50; white rabbit HP 50 → 0.
- GS2360, slot 1: Miss, damage 0; gray rabbit HP 104 → 104. Its actual retaliation reduced player HP by 1.
- GS2458, slot 2: Damage 498; black rabbit HP 2415 → 1917. Its actual retaliation reduced player HP by 1.
- MP 70 → 69 → 68 → 67 and stamina 100 → 99 → 98 → 97 before normal return restored resources.
- Each declared skill used one real original HUD Down and one actual cast. No Miss or unknown command was resent. Original Saved equipment confirmed sabre genre 0 / detail 3 / particular 2219 before the casts.
- Three separate approach movements stopped with actual Saved position evidence before selection and HUD input. The captured 82 gesture rows include 8 critical Down actions and 3 conditional target-selection Downs.
- Inventory remained 49 instances, 44 occupied bag slots and 5 equipped items, with 20 free bag slots. The sabre exchanged locations with the original sword. Each potion total remained 990; none was used.
- Normal return and logout completed. The owned Main, Adventure, Station and UI trees were observed freed. This is not a claim that every individual view was separately instrumented.

## Visual and gameplay scope

These three skills currently use the pinned 136-skill single-impact server proxy. No dedicated original action or effect is bound for them. The test checks visual receipt watermark advancement, no new original playback, and no replay of historical visual results. It does not establish original skill mechanics, damage parity, pixels or sound quality.

## Build and admission provenance

The actual Client DLL is 384169795f408530e3ea0d398254f37a34fbc846d49950f42979c0bfb98af5f0, MVID 6857db12-32d9-48d5-853f-16d20284941c. It was reused without rebuilding. The original compile/native32 coordinator result remains false because of its runtime-version formatting assertion. Independent audit b09f4a57 corrected that consumer interpretation. The new c03 manifest then passed its own zero-mutation admission, result 784b7789, before this real batch. These are separate records; the original failure is not overwritten. No prior GS39 or sword game result is inherited.

The two Client and fourteen Host metadata reports, their summaries, and complete input metadata were byte-identical before and after this session. Exact identities and report hashes are in IDENTITIES.json. The fourteen Host pairs include the live test harness.

## Stopped-save audit and reproduction

After normal dual-zero exit and natural child release, the narrow reader checked the same nine byte buffers: stopped save, operation fences, Client result, gestures, controller observations, manifest, coverage index, coverage data and item catalog. Each was hashed before and after consumption. Admission was independently pinned. CAST_AND_DURABLE_EVIDENCE.json contains sanitized results and SHA-256 identities. This is stopped-file reading, not a cold reconnect or a complete combat-ledger replay. Stamina evidence comes from actual Client Saved observations and the pinned server rule; the persistent combat event has no stamina field.

For a fresh reproduction, use the published sabre-roots-three manifest with its exact coverage and item inputs and the corresponding compiled batch executor. Perform zero-mutation admission first; create a new isolated test-mode Host save, start the original batch scene, and keep each accepted or unknown submitted input single-shot. Preserve all raw output privately, wait for normal return/logout and both process exits, then run the nine-buffer durable audit and before/after metadata checks. A new reproduction is a new result and does not replace this evidence.

The five files here omit accounts, character and operation identifiers, map epochs, raw saves, raw logs, machine paths and binaries. Independent audit counts are separate from the 649 game assertions.
