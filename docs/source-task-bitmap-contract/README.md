# Source task completion bitmap: mapping is not initialization

No new task activation, save conversion, state initialization, negative TaskID predicate, wire payload, receipt or shipping binding change. New pure `GsTaskCompletionBitmap` and catalog `CompletionBitmapBindings` expose the source mapping and explicit unknowns only. Existing admission word gate remains unchanged.

## Pinned source contract

Original GS commit `5988037fa7f800370581c30c23d3b12a37655a9c`; exact raw-source hashes and native function bytes are in `native-bitmap-contract.json`. `source-excerpts.json` preserves line numbers and decoding provenance. Lua's 40-element `tGtTaskID` array is exactly 3008 through 3047. Task ID maps to `3008 + (id-1)/31`, ordinal `(id-1)%31+1`, mask `1u << (ordinal-1)`, for IDs 1 through 1240 only. No implicit extension to ID1780 or to all1272 rows. AddTask clears the completion bit; successful DeleteTask marks it, unsuccessful completion clears it, only when the task occupied an active slot. Mapping does not substitute for those transition conditions.

Native registered GetBit/SetBit pairs are verified against ELF bytes. GetBit converts to signed32 and extracts one-based bit ordinals1..32; source task mapping uses only1..31. SetBit sets only for value1, otherwise clears. The pure observer requires an explicit signed32 word; missing, out-of-range values and out-of-domain task IDs remain distinct unknowns, never false authorizing a negative predicate. The caller remains responsible for state authority/completeness; a dictionary is not proof of it.

## Initialization evidence and limits

Static parent constructor at0x4d9010 calls task constructor at0x4d9224 on member+0x68f8. Task constructor/init/reset ranges are pinned; reset zeros 0x40000 bytes (65536 signed32 slots), auxiliary0x800 bytes and flags. Separate task-load route0x522654 resets when its progress is zero and then restores records; this is direct evidence that constructor zero is not the final loaded player state. Analysis labels are descriptive, not recovered original symbol names. Disassembly removes objdump nearest-symbol annotations to avoid false names. No original binary executed.

Neither this bounded trace nor taskid_status metadata establishes full fresh-character creation, startup scripts or login defaults. The current NEW onboarding policy deliberately initializes only44 keys, including bitmap word3016. Metadata AccessCode/RecycleVersion zeros are not character values. Sparse saved-state omissions therefore stay unknown.

The immutable view covers all1272 effective main rows:971 mapped,301 outside the pinned array,31 in the declared fresh profile word. Its profile flag describes only the declared NEW fresh key set, not any actual saved actor. Source origins/physical line provenance remain attached. Mapping does not claim task-wide support.

## Required closure before broadening

- Trace authoritative fresh creation/login/default-script writes and native restore routing to completion.
- Define profile key-set and identity change, explicit saved-state migration/versioning and complete-word ownership; never synthesize missing saved words from constructor evidence.
- Close cold replay reconstruction, receipts and client/wire state representation for any newly owned words.
- Resolve301 task rows outside this source array from additional authoritative version/script evidence rather than extrapolation.
- Keep existing NPC/action/leaf/profile gates and TaskID active-state semantics intact.

## Verification

Actual Host Release build:0 warnings/errors. Pure mapping/observation plus read-only configuration checks:8695 passed, covering every mapped cell, signed boundaries, absent words, invalid words and immutable projection. No game/server/replay session executed. Default catalog identity, definitions261/262/263 and every denial are byte-identical to the pre-change baseline, SHA256 `fef1898f5c9218efc80b11edd1e036e9747f7776ff3a9cf1ddc71576a7ea877c`.

Run bounded check: `dotnet run --project tools/source-task-configuration/bitmap-contract-check -c Release -- server-business/Online/StarterStory/Resources /tmp/bitmap-view.json /tmp/bitmap-config.json` (requires source-item resources copied by Host build). Native evidence is static; it does not require ELF execution.
