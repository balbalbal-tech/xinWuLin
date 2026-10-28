# Original GS AI: hit-candidate feedback and three-entry targeting ledger

This adds to Phase 1/2 without changing the frozen Phase 1 snapshot. Same
SHA-pinned ELF `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
No original GS, Lua, APK, engine or Host execution. No production binding.

## Concrete closed loop

```text
region frame -> missile e236ae
  state1 -> e2494c at e23a9a
    substep e250ba -> candidate scan e2525c
    scan success -> e27224, write state2
      if signed global frame >= object+cc -> e25d96
        filtered candidate -> 58ba7e(candidate+ef8, source) at e2664c
          relation value exactly8, current AI present, owner not action5/6
          current AI vslot8 at58bc98
            KActiveAttack2AI -> e08d96(event0, original source, owner, ...)
              owner+f20 = current frame
              member+20 = {token49, adjustor0} -> vslot48 -> e09c58
                three-entry choice 5e1f5c(owner+1240)
                write owner target UID+efc and index+f00
                update frame/counter fields +f20/+f60/+f68
        LATER -> receiver5b4484 at one of four callsites
          after many gates -> 5b5dfc at5b535f (possible second pair5b53b1)
```

This closes a second original target-input route, beyond periodic active search.
The AI notification precedes the receiver/effect routine: it is **not proof that
HP was reduced**, and target updates must not be conditioned on a made-up damage
success result. Conversely, allocating a missile or broadcasting it is not a
hit. `e250ba` returns distinct continue/state2/exit results; state2 entry may
still skip candidate application due to its frame gate. Entire candidate
traversal, receiver gates and damage/effect formulas remain partial/unknown.

Complete local control flow is written for `e250ba`, `e27224`, `e275c4`,
`58ba7e`, `e08d96`, `e09c58`, `5e1f5c`, `5e1db8` in
`RECOVERED_HIT_FEEDBACK.pseudo.cpp`. Opaque callees are explicit. The excerpt
from `e25d96` and tail from `5e0a46` are explicitly **not whole functions**.

## A real original name, not an inferred C++ type

ELF data at `1e97a00` contains the exact pair:

- string pointer `1467656` -> `GetWhoHitNpcMost\0`;
- function pointer `9de8f2`; its call at `9de98b` invokes `5e1f5c` on actor+1240.

`verify_phase3.py` checks both QWORDs, literal bytes and decoded direct call.
This is a native static name/function-table entry, not a claim that its
registration or Lua wrapper was executed. It names the query, not a recovered
DWARF class/field declaration. No Hatred/Threat enum was invented.

The query examines exactly three entries:

| Relative to actor+1240 | Observed use |
|---|---|
| +78 +4*i | signed actor pool index |
| +84 +4*i | signed accumulated value |
| +90 +4*i | last update frame |
| +9c +2*i | signed WORD score modifier |
| +a8 | owner pointer used by cleaner |

Score is `wrap32(value * (signed16(modifier) + 100)) / 100`, signed division
toward zero. Only positive indexes and scores strictly greater than the current
best (initially0) win. Ties retain the earliest slot. Arithmetic wraps **before**
division. A high raw value can wrap negative and lose; the reconstruction does
not silently replace native arithmetic with wide/saturating arithmetic.

`e09c58` starts with the event source, then uses the winning ledger index if its
pool lookup is nonnull. If that lookup fails, it keeps the source, not the
second-highest ledger entry. The leaf does not perform a separate UID check on
the ledger winner. Existing target resolution in the later periodic tick still
has its separate filters. `58ba7e`'s representative resolution uses v10 before
v8, whereas `e08d96` uses v8 before v10; they must not be collapsed into one
helper with guessed equivalent behavior.

## Native ledger retention quirks

Tail `5e15ca..5e172f`, after earlier `5e0a46` gates/side effects:

- Existing source index: add amount with DWORD wrap, refresh frame, update
  modifier only if old signed WORD < incoming signed DWORD, then narrow WORD.
- New source: use the **last** empty slot. Store index/value/frame, **do not
  store the incoming modifier**. A stale modifier is retained.
- Full table: return0; no eviction of the weakest entry, even for a huge amount.
- Comparisons use the original source index, not the representative just
  recorded separately at block+0 by earlier branches.

Cleaner `5e1db8` clears index/value when a positive-index entry is missing,
in a different world, action5/6, signed wrapped elapsed frame >270, or the
opaque `4ca0a4` result is negative or >800. Equality270/800 is retained.
Units of the latter result are not asserted. Timestamp and modifier are not
cleared. `5e20d2` clears index/value/frame but not modifier; `5e2022` additionally
zeros the modifier array. Cleaner is not called by the choice leaf itself.
This cut verifies caller `5e17bb`; raw candidate `5b0ff1` is not promoted to a
verified decoded edge yet.

Thus selection is neither simply "last hitter" nor an unlimited threat map.
The native `GetWhoHitNpcMost` name does not by itself prove that the value's
units are final applied HP damage; upstream effect calculation remains open.

## Evidence and pure tests

`verify_phase3.py` independently checks packed-to-derived provenance through
the existing verifier, all expanded asm bytes and fresh FDE boundaries,
24 new direct instruction edges, two original AI vtable slots, constructor
member token/adjustor and the original query name/function pair.

At this cut: **178 bounded functions, 145941 native code bytes compared**.
These counts include prior phases and pinned-but-not-fully-recovered functions;
they are not claims of 178 fully translated functions.

`RecoveredHitFeedbackLeaves.cs` adds only pure score/choice/counter/record-tail/
expiry leaves, outside production globs. The isolated harness passes **414201
assertions cumulatively**, including the previous phases. They compare our own
translations against arithmetic/instruction-form oracles and boundary vectors.
**This is not the original program running**, not behavior observed on live
actors and not an authenticated native-vs-Unity integration test.

## Remaining boundaries

- No DWARF in this derived ELF; type/enum declarations still unavailable.
- Runtime Lua-level loading, missile template199 data and the final native
  skill effect/HP path are not reconstructed here.
- No authenticated GS701 -> Unity11971 or NPC-name-hash -> Unity2006–2009 join.
  Phase2's native packet/loader evidence remains valid and does not establish
  an external gateway/client mapping. Do not transplant this into production
  or describe the current self-written AI as original restoration.
