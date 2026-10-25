# Task snapshot completeness and missing producer

## Delivered boundary

`GsTaskSnapshotDiagnostics.Inspect` is a read-only pure diagnostic. It requires explicit signed32 values for all40 completion words3008–3047 before `HasAllCompletionWords` can be true; all40 active-slot words2968–3007 are reported separately. Missing and invalid values remain distinct unknowns, never implicit zero. Results are immutable snapshots, unrelated input keys are ignored, and input is never mutated. Even all80 present only proves structural coverage: not authoritative provenance, correct slot semantics, a fresh character, replay compatibility or eligibility. No runtime evaluator calls this helper; no catalog binding, save, initialization, wire, replay or admission gate changed.

Source constants come from pinned gtask_head: four blocks of ten active words (IDs, trigger counts, trigger states, extras) and forty completion words. Existing NEW profile supplies all40 active words but only bitmap3016, leaving39 explicit missing completion words. Supplying40 bitmap values alone does not claim complete active state. Negative TaskID support remains disabled where previously disabled.

## Native load producer traced, not assumed

See prior source-task-bitmap-contract for constructor/reset/getter evidence. This extension pins exact ELF function ranges and hashes against SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.

- Function0x51ed2c references diagnostic string `LoadDBPlayerInfo` and dispatches eleven stages. Raw relative jump table0x136bd20 proves stage3 reaches0x51f0e0 and calls task load0x522654 at0x51f0f2. Success advances stage and resets its progress; it is not a birth assertion.
- Function0x674478 reads player+0x87120 and passes that buffer to the dispatcher at0x67453e.
- The observed writer0x673f24 copies its external fourth argument into player+0x47120 at0x6742a6, then stores that pointer at player+0x87120 (instruction0x6742bc). Copy is verified through PLT0x44bfc8/GOT0x1e8ee88 relocation `memcpy@GLIBC_2.2.5`, not a guessed symbol. The input's first signed32 field supplies the copy length. This description is not a safe wire parser specification.
- Task loader passes restored entries through0x7e6c44; that adapter obtains metadata via0x7ed03c then calls0x7e6212. Constructor/reset zeros precede restored values and cannot replace them.

The first missing producer is now explicit: authoritative external creation/database record contents before this copy, including whether fresh and restored branches differ, plus complete post-load/default script writes. A displacement search located the observed pointer writer/read/reset, but is not an exhaustive alias proof. Constructor callsites are pinned; their existence does not establish a fresh-character branch. No original complete snapshot has been recovered, and no original executable ran.

## Login source trace

Raw source Git blobs and SHA256 verified in script-route-evidence.json. handle_event→main calls DR_OnPlayerLogin, gtask_support and check_cur_task_login_retask. gtask_support registers a talk trigger, not bitmap initialization. trigger_login conditionally resets scratch variables3346–3350,3378,2033 based on currently active tasks, not all40 bitmap words or active slots.

Followed the first daily-reset dependency: DR_OnPlayerLogin→DR_DailyReset→VET_reset_activity_taskIDs uses the active daily list entry VET_201012_03_FIRE_TIMES=2650; reset-date variable is2639. Two further daily-list entries are commented out. Other callbacks HBDayBegin/GT_dayBegin and the rest of the large login include/call graph are still unclosed; this is not a proof of no other task writes. newplayerhelp.lua is a conditional rescue/reward script using task250, not a proven creation initializer. Do not infer initialization from its name.

## Validation and next evidence

Actual Host Release build passed with0 warnings/errors;1211 pure checks cover every one-word omission, signed32 invalid boundaries, valid negative words, independent40-word/40-slot completeness and immutable results. No game/full regression/replay session executed. Changes are additive and unreachable from production task admission; shipping bindings/profile/save logic unchanged.

Next: trace the caller supplying0x673f24's external buffer and source create-record builder, then close login callback writes and explicit snapshot authority. Any eventual broadening still requires versioned save/profile identity, migration, cold replay and wire closure. Current missing values must never be zero-filled.

Bounded check: `dotnet run --project tools/source-task-configuration/snapshot-contract-check -c Release`.
