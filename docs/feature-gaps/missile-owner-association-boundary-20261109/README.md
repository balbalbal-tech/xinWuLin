# Native association containers are not the NEW receipt lifecycle

Scope: a source-to-implementation comparison at `b704b6387a3da9a52d03df49a9ece8aa82ee9cbc`. This is a documentation-only audit, not native execution, a component integration, or a successful ordinary-player test. No new original binary or script is copied. Existing pinned disassembly is reused.

## Source facts and line references

1. `docs/feature-gaps/missile-post-create-links-20261108/6b5190.asm`, lines 18–41 (addresses `6b51cd..6b5223`), reads the actual slot's skill pointer, skips a null pointer, obtains selector 0 through vslot 0x10, obtains a nested container at owner +0x2E0, and passes the input pool index to `4f5058`. This is a caster association, not a timestamp on a cast receipt.
2. `docs/feature-gaps/held-effect-association-producer-20261108/4f5058.asm`, lines 8–38 (`4f5068..4f50cb`), branches on the container's current end versus capacity end. The spare-capacity branch calls `4f7e1a` and advances the end by four bytes; the other branch calls `4f52e2` and `4f7e52`. The wrapper has no index search or duplicate comparison. Do not infer a unique set from its name or replace the calls with an idempotent `HashSet.Add`. This audit does **not** independently establish the deeper allocation/element-construction callees, duplicate behavior of every possible path, or failure guarantees.
3. `docs/feature-gaps/missile-post-create-links-20261108/6b5524.asm`, lines 21–50 (`6b556c..6b55d7`), instead obtains selector 0, calls `5d739c`, requires its result to be positive, constructs a mapped-key/index pair, and inserts it at owner +0x310 through `6bbac0`. It must not be collapsed into the raw skill-keyed +0x2E0 container. Insertion is not reciprocal release; teardown still needs its own verified call chain.

The source-pin files already recorded complete FDE verification against the pinned GS derivative SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. This audit reassembles the byte columns from the three existing text files, checks contiguous addresses, lengths, end addresses and those recorded byte hashes. It does not reread the ELF or re-prove FDE metadata.

## What the current implementation actually promises

- `server-business/Online/ActiveSkills/StationaryMissileLifecycle.cs:3–5` explicitly identifies a NEW accepted-Core clock and a **pure** lifecycle decision, excluding registration, authority, collision execution, child dispatch and state mutation. Lines 10–23 return Wait/Activate/ProbeCollision/Retire from frame inputs. No native pool index, caster container, or association removal is passed into this function. Its Retire result cannot by itself prove native teardown.
- `server-business/Online/MobileOrdinaryRootCastPolicy.cs:6–13` persists DispatchFrame, Origin, activation and retirement timestamps. Lines 39–47 dispatch to four bounded ordinary-weapon inspectors. Lines 48–50 interpret retirement/event completion within that receipt contract. Lines 111–118 validate a retirement frame/time pair against the inspector; they do not establish native +0x2E0/+0x310 container release.
- These are precise statements about the inspected methods and records, **not** a claim that every current combat implementation is absent or that no other method performs cleanup. In particular, the native pool/association proof cannot be inferred from successful bounded receipt validation.

## Porting gap and acceptance gate

Keep the existing NEW accepted-Core receipt policy intact until a separate, source-backed native association owner is admitted. Do not silently add a unique-set rule, fabricate removal callbacks, or reinterpret receipt retirement as pool-slot release.

Before claiming native parity, identify the actual allocation identity and both association producers and consumers; prove duplicate/index-reuse behavior, normal and exceptional release order, and behavior when the caster or world retires first. Then test those cases through the actual authorized ordinary-player owner, including stale cast/index reuse and repeated retirement. Pure helper tests can support that work but cannot replace this integration proof.

The untracked `npc-linked-tree-release-20261108` assembly draft was deliberately left unchanged and excluded: this audit has not established its source pins or its callers' connection to the two containers. No conclusions about that draft were imported.

## Validation

Run `python3 docs/feature-gaps/missile-owner-association-boundary-20261109/verify.py` from this checkout. The small read-only checker verifies the existing pinned bytes and explicit current-code boundaries and reports its exact scope. It does not compile, run Godot, invoke the original GS, or exercise player behavior.
