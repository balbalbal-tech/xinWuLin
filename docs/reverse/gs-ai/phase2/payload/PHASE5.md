# Bounded ordinary-effect tail and actor cleanup cadence

This is an addendum, not a full recovery of the32422-byte ordinary-effect
function `5c5d52`. Ten instruction-aligned slices retain2549 code bytes
(overlap included) from it and the18793-byte actor maintenance function
`5afb1a`. A single FDE is decoded in memory to establish instruction alignment;
no full-function disassembly is retained. Each slice has its exact range, bytes,
hash, source FDE range/hash and focus instruction in `evidence/phase5-*-pins.json`.
`verify_phase5.py` independently decodes from the FDE start and compares them.

## Ordinary-effect write/record sequence

`RECOVERED_EFFECT_TAIL.pseudo.cpp` contains explicitly bounded excerpts:

- Incoming RDI is the target, incoming RCX the source. `5c5e0e..13` obtains
  source pool index. The local ledger modifier starts0 at `5c605b`.
- Current effect records have stride72. The observed dispatch loads type at
  record+3c and value at+44. Exact38-entry jump table `13879a4` maps case30
  to `5cc5a5`, which assigns the value to the local ledger modifier. This is
  not given a made-up enum name or assumed to be a monster-level multiplier.
- The late loop uses attributes `{2,15,17}`. Positive local amounts call
  `60abe0` at `5cca06` first, then attributeF3 side effects. Only loop index0
  records amount/source/modifier into `5e0a46`, at `5ccbd3`.
- The subsequent packet opcode is `0x35+i`. UID and the local amount are
  written each iteration; byte9 is written only for index0. For1/2, it may
  retain a prior/uninitialized stack value. No invented zero initialization.
- A separate source-side branch calls `60abe0` at `5ccf1d`, then records
  `5e0a46` at `5ccf4a`, with modifier0. Its reachability and amount derivation
  remain unknown; it is not generalized into a fabricated reflection rule.

Thus the original ordinary path has a concrete ledger-write endpoint after
the attribute write request. Phase3's earlier missile AI notification and this
later recording are separate events. Nested/indirect callbacks remain unknown;
there is no claim that no further AI notifications can occur.

## Cleanup timing is not expiry timing

The actor frame's action member call is at `5aaad8`. If actor+1448 flag80 is
clear, `5aaaf4` calls `5afb1a`. A reached branch there calls `5e1db8` at
`5b0ff1` only when the signed global frame `%180 == 0`.

The cleaner's independent stale-entry test is signed wrapped elapsed `>270`,
not180 and not `>=270`. These are native frames, not declared seconds. Earlier
maintenance conditions remain partial, so this is a conditional call site,
not a claim that every actor is always cleaned every180 frames.

## Reproducibility and remaining stop boundary

This cut verifies185 full bounded FDE pins/149466 native bytes from prior
phases plus the10 slices/2549 bytes and8 new decoded call edges. It does not
count slices as complete functions. The isolated pure harness passes450209
cumulative assertions, including a signed multiply-high /180 oracle. No
original GS/Lua/APK, Host or engine was executed.

All requested original-AI lanes now have inspectable evidence: ownership and
tick, acquisition and chase/escape, skill decision, command queue consumption,
real move/action and skill-generation entries, native wire encoding, and
hit/record/retarget feedback. Completeness is local, not global: unknown native
callees, effect calculations, runtime level records and callbacks remain
explicit. Obtaining a real701 damage value or a Unity11971/2006–2009 join would
require missing authenticated runtime/build/data mappings; names or pure tests
cannot supply them. No integration into the currently self-written production
AI is justified by this artifact alone.

For publication outside this scratch layout, set `GS_AI_INPUT_DIR` to the
already-authorized input directory containing the pinned packed/derived files,
transport manifest and cached `frames.txt`. Verifiers do not fetch inputs.
Publish only self-written sources, bounded pins and manifests, not that input
directory or `tests/bin`, `tests/obj`, `tests/home`, `__pycache__`.
