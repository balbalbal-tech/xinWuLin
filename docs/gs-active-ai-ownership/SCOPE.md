# Registry-owned AI and detached EF8 dispatch projection

## Recovered ownership chain

The original strategies are **registry-owned shared objects**. They are not
allocated and destroyed for each NPC. This module represents only registry slot 3,
the table-5 `KActiveAttack2AI` strategy, and five fields in detached EF8 projections.
It reuses the published ActiveEnemySearch strategy descriptor and does not repeat
the pure candidate-search implementation.

- `554678` clears the 24-slot registry. `554718` allocates a `d0`-byte strategy,
  calls `dfcec0`, stores it at registry `+18` at `55494b`, then calls virtual `+18`
  with `(0,3)` at `554976`. `e0b932` changes strategy `+08` from constructor `-1`
  to registry ID 3. `4f2eee` returns this same slot pointer, without cloning or refcounting.
- `e08b78/dfcec0` initialize member bytes `+10..cf` and the seven token/adjustor
  pairs. Padding `+0c..0f` is not initialized. The vtable symbol starts at `1c25ac0`;
  the stored vptr/address point is `1c25ad0`, **16 bytes after the symbol start**.
  The managed scalar image does not serialize a fabricated CLR/native vptr.
- `58b1bc` calls the old current strategy's virtual `+30`, then stores current
  EF8 `+a8`; it writes baseline `+b0` only when its third argument is nonzero.
  For this class virtual `+30` resolves to `55adb6`, a return-zero no-op. It is
  neither a destructor nor a reference-count release, including same-pointer assignment.
- `58b248` switches only when registry ID is 0..23 and current is nonnull; it
  preserves baseline. `58b2a4` reinstalls baseline through the same setter.
- Actual registry cleanup is `55469c → 5546b6`: iterate slots 0..23, call raw
  `delete[]` for each nonnull entry at `5546ef`, then set that slot null at `5546fe`.
  It does not invoke a strategy virtual destructor or clear EF8 borrowers.

`Recovered_Table5RegistryOwner` owns one managed projection and opaque shared
handle. Multiple `Recovered_Ef8DetachedBinding` instances borrow that same handle.
Clearing or disposing one detached binding never releases it. Registry release
invalidates the allocation; retained borrowed pointers stay observable but their
dereference is refused by an explicitly NEW lifetime guard. Other registry slots
are **unrepresented**, not assumed null. Cross-registry handles are rejected.

The source virtual `+20` leaf `e0b96c` is callable on a live owned handle: selector
0 reads its actual initialized scalar `+08`; other selectors return -1. A wrong or
dead owner returns unknown, not a fabricated scalar. Copies of scalar observations
are defensive and grant neither a native pointer nor a lifetime extension.

## Tick contract and unsupported boundary

The five represented EF8 fields are stamp `+00`, interval `+1c`, borrowed current
`+a8`, borrowed baseline `+b0`, and owner `+b8`. Their original reset/assignment
sites are pinned. Constructing this detached projection is not the complete EF8
constructor/reset and does not allocate the original deque payloads.

`58b392` reads the source frame **twice**. The first read tests the unsigned,
wrapped predicate `(frame - stamp) > interval`; equality is not due. A signed-short
template interval is sign-extended into the 32-bit field without a NEW clamp.
If due, and current and owner are both nonnull, virtual `+10` is called with
`this=current strategy` and the NPC owner as its argument. Only after normal return
does the routine read the frame again and write that second value to the stamp.
The due null-current/null-owner branch also writes the second frame and returns 1.

This module resolves the table-5 virtual call to `e09052` but returns **Unsupported
at `58b41b`**. It never marks the callback completed, invokes an arbitrary delegate
or advances the stamp across that unsupported boundary. Unknown frame observations
also stop without a stamp write. A not-due branch does not require the second read.

`DetachedAiNpcOwner` is deliberately a separate, newly created fixture identity.
It cannot bind to an actual held NPC, satisfy a pool/registration/lease check, or
authorize mutation of a live root. No Host, heartbeat bridge, source root image,
map, protocol, launch flag or save file is changed by this module.

Remaining live work includes the held-root/registry lifetime bridge, original
owner virtual `+10`, common-loop state (`f64`, target `efc/f00`, object `f04/f08`,
vision/timers and source config), real region/pool/relation/coordinate producers,
acquisition writes and the native command3 path. No NEW received-hit capture or
practice-Chase policy is substituted for those source operations.

## Validation scope

On 2026-10-17 the final focused build exited naturally 0 with zero warnings/errors;
the first fixture execution exited naturally 0 with **54 checks passed**. Two
earlier build logs are retained: the fixture's custom assertion did not establish
nullable flow for C#; the first repair command used a wrong relative path, so the
second build repeated that unchanged error. The only code repair establishes an
explicit nonnull local in the fixture. Production code and the four dependency
files were unchanged. Exact input/log hashes accompany the validation receipt.

The fixture covers shared lifetime, constructor scalar knownness, vptr address-point
distinction, borrow/install/clear/baseline behavior, foreign/stale guards, exact call
arguments, two frame reads, unsigned wrap and no stamp on an unsupported callback.
It does not execute the original ELF, a real NPC callback, Host/TCP, or GUI gameplay.

`SOURCE_PINS.json` pins the original byte ranges and the unchanged four-file
ActiveEnemySearch dependency. The ELF was inspected statically only.
