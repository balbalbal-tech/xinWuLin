# Drop consumer repetition, gates and shared RNG

This extends the recovered pure drop-row selector. **No actor death or item issuance is activated.** Source revision and exact byte hashes are in `evidence.json`. Addresses refer to the hash-verified data-only derived original ELF. Names assigned below are descriptive, not recovered stripped symbols.

## Direct caller chain

FDE `[0x5b6bfe,0x5b880c)` contains direct calls at 0x5b7c5f and 0x5b80b8 to consumer `[0x4cbe3a,0x4ccbcf)`. Both pass the caller's actor argument as RSI, literal zero as EDX and a selected local integer as ECX. The first call follows a byte-local XOR-1/test branch, with its alternative entering 0x5aca52 with ESI=9. The second has its own preceding branch. These snippets prove direct linkage, **not that every death is eligible**, nor the semantic names of their local flags. Full enclosing FDE hashes are retained; opening the drop gate requires closing all relevant predecessors and callbacks.

Consumer 0x4cbe3a has earlier conditional logic including actor bit 0x200 at +0x138, registry lookups, attribute reads and early returns. A path reaches the block at 0x4cc7ab. It resolves the ECX-provided identifier via 0x4d4f3c; when that lookup is nonnull and field +0x178 is positive, helper 0x53b5bc may replace the identifier, with zero falling back to the original. A second lookup obtains the pointer used by the iteration gate. Do not call this a proved ownership/party rule without closing the lookup/helper contracts.

## Repetition arithmetic: closed pure slice

At `[0x4cc84e,0x4cc8a8)`, actor DWORD +0x1220 is decomposed:

- `lower = packed & 0xffff` (0..65535).
- `upper = packed >> 16` using **arithmetic**, not logical, shift (-32768..32767).
- If `upper > lower`, consume one original RNG draw with bound `upper-lower`, then count=`lower+draw` (upper exclusive).
- Otherwise count=`lower`, without consuming an RNG draw.

`SourceMonsterDropRepetition.Calculate` reproduces this arithmetic with explicit supplied RNG state and reports whether it consumed a draw. It accepts native packed storage; it does not interpret the text of NPC column 38 or claim that any packed value is admitted configuration. In particular, assuming both packed halves unsigned is wrong.

This block runs **before** the actor +0x1218 drop pointer is tested and before recipient gating. An integration that skips the count RNG draw because no item can be issued would change the shared stream. A count of zero does not enter the loop. Each iteration increments even when its item-call gate is false.

## Per-iteration call gate: exact bits, unknown gameplay labels

At 0x4cc8c8, the resolved pointer must be nonnull. Helper 0xaaa0e8 receives pointer+0x6838 and returns 1 exactly when its DWORD +0 is nonzero **and unsigned DWORD +4 > 0x2a30**. Consumer calls the item wrapper only when that helper returns zero. This is raw field semantics, not an invented fatigue, subscription, permission or time policy. The threshold is an observed operand, not a configurable NEW rule.

When admitted by those local gates, 0x4cc932 calls 0x77a4dc with actor field +0x74, two outputs of helper 0x5ffc8a, the actor's +0x1218 drop pointer and the resolved identifier. Placement, allocation and rollback contracts remain unclosed. Additional branches later in the same consumer call the wrapper for a separate table and place pre-existing entries; those paths are not generalized by the pure repetition module.

## RNG ownership: not a per-NPC stream

Setter `[0xf628b4,0xf628c6)` writes the shared DWORD at 0x1e9cda0; getter `[0xf62943,0xf6294f)` reads it. Startup sequence 0x4b04ee calls imported `time`, calls `srand` separately, and seeds this GS state with low32 of that time via 0x4b0500. Thus libc `rand` and this GS LCG are distinct states, even when seeded alike.

This is not immutable startup state: static xrefs include save/reseed/restore patterns. The included 0xc47e87–0xc47eed slice reads the global state, optionally initializes an object's +0xf0 from an LCG draw, reseeds from that object, draws, stores its updated object state and restores the saved global state. Other seed callsites exist (including 0xe32c92). Thread/interleaving ownership and script-call policy remain unresolved. The pure modules intentionally do not seed, synchronize or mutate any process-global RNG.

## Validation and remaining gate

The exact new production source plus the preceding selector source compile with checked arithmetic, zero warnings/errors and no stubs. The arithmetic checker covers 125 vectors across signed upper halves, zero/equal/reversed bounds, 65535 lower half and five edge states. No native code, actor simulation, gameplay, listener or item transaction ran.

Before runtime integration: prove the enclosing eligibility/control-flow contracts, original column-to-packed-field conversion, identifier/ownership callbacks, RNG state sequencing, item allocation/placement/rollback and replay/save behavior. Until then this is a reusable source arithmetic module, not a death reward implementation.
