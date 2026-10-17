# Original 701/L2 normalization and an exclusively owned finite cache

## Delivered boundary

`NewOwnedSkill701Cache.NewCreateUnpublished701Only()` creates an isolated, opt-in owner. `NewGetOriginal(701, 2, out view)` runs the actual recovered constructor, canonical table loading, existing bounded modern-Lua adapter executing the exact original GBK scripts, normalization, loaded write and cache admission. A later hit returns the same borrowed identity without repeating Lua or range adjustment. Other IDs/levels return `UnsupportedDomain` before allocation.

This restores an ordinary-skill cache slice, with NEW managed ownership and containers. It does not replace the original global SkillManager or claim its complete layout, script-object cache, class/name/category maps, player-local alternatives, unrelated script hooks or full initialization. The input producer scans the canonical original table only to derive the ID/index mapping and the exact metadata words needed here. Metadata for other skills cannot be used to instantiate them. NPC `+0x14d8`, AI weights, skill selection, command3 and live scenes remain outside this batch. Loaded=1 means this finite original KSkill load completed; it does not mean gameplay is enabled.

## Real metadata producer and index

The resource is the same SHA-checked 470,245-byte original `skills.txt` used by the prior loader. `0x6bee55..0x6bee61` derives `+0x3b8=table rows-1`; records at manager `+0xc8` use `(rows)*0x4c` allocation (`0x6beeac`) and constructor `0x6ca4b6`. The `+0xd0` pointer-array allocation has the same row count and is zeroed (`0x6bef17/0x6bef4e`). Known constructor words are initialized; unwritten name padding and unrelated fields are not exposed as recovered values.

The loop starts at physical row2 (`0x6bef53`) and includes the final table row (`0x6bfb50`). ID uses default-1 (`0x6befa7`), Type uses default-2 then signed remainder100 (`0x6beff1..0x6bf019`). Only ID1..65535 and remainder Type-1..50 enter (`0x6bf01f..0x6bf04a`). Accepted index is old count+1; record `+0` receives physical row (`0x6bf10f`), `+0x24` receives Type (`0x6bf11b`, with -1 changed to0 at `0x6bf3a8`). Count increments at `0x6bf9f5`, and ID-map assignment at `0x6bfa28` has normal operator[] replacement behavior. `0x5d7476` returns mapped index or -1.

The exact table has 2,896 rows and 2,895 accepted records. ID701 maps to **index662**, physical **row663**. These numbers are computed, not used as a substitute index. `0x6bf259` writes `MaxLevel` (default20) to record `+0x2c`; `0x6bf2a8` writes `MaxExpandLevel`, defaulting to that just-read `+0x2c`, to `+0x30`. The original table has no MaxExpandLevel column, so its source cell status is0 and actual fallback is20. `0x5d71b8(...,true)` reads **+0x30**; it is not a direct MaxLevel getter.

The original initializer also updates other maps between these writes. Those independent outputs are not reproduced or exposed; this is a field/data-dependency slice, not a claim that the full original initializer returned. A separate full-manager caller remains unsupported.

## Exact normalization and admission order

The new private continuation receives the actual manager-input owner. It checks the held KSkill ID at+8 against the derived index and MaxExpandLevel. No caller may inject the limit or normalized value.

`0x69dbec` rejects level<=0 or level>the manager limit. It snapshots level `+0x9c`, clears it at `0x69dc8e`, then performs the original ordered conditional OR writes. The complete source bit map and PCs are in SOURCE_PINS. In the admitted 701/L2 path, original456 becomes **0x721c8** through the actual map. The damage record, probabilities, count and adjusted range remain those produced by the previous actual Lua run; none are hardcoded into this continuation.

The sequence is deliberately observable as distinct steps:

1. `0x69e64b`: normalization returns; loaded0, no cache entry.
2. `0x6a7144`: level loader returns after its `0x6a712e` call; loaded0, no cache entry.
3. `0x6aa828`: virtual+28 writes level `+0x98=1`.
4. `0x6aa82f`: virtual+28 returns1.
5. `0x6c064d`: only now does the caller store the actual held object in `cache[index]`.
6. `0x6c0677`: the same object identity is returned as a NEW read-only borrowed view.

The exact cache store instruction is `0x6c064d`; `0x6c0645` merely computes its address. Earlier stop documentation used that address-generation PC as shorthand for the admission site. This batch records both precisely.

A cache hit calls the recovered already-loaded virtual+28 path (`0x6c057b`, `0x6aa7e5/0x6aa82f`); it neither reruns the script nor reapplies +32. On a failed new load, the temporary object is disposed and no successful entry or borrowed view is published. The original failed virtual-load branch deletes at `0x6c066e`. Modern-Lua failures still use the documented NEW exception/latch behavior. No test fixture directly writes KSkill bytes or inserts a cache pointer.

## Borrowing and destruction

A borrowed view has no setter, loader, transfer or Dispose method. Every read and transcript copy revalidates the same private cached identity while holding the cache owner gate. The actual object is never returned to callers as an independent disposable owner.

Destruction follows the admitted portion of `0x6be2fc -> 0x6be614`: metadata array deletion/null (`0x6be65b/0x6be664`) precedes cached-object deletion (`0x6be716`), then entry null (`0x6be730`), then cache-array deletion/null (`0x6be771/0x6be77a`). The source loop is index0 while index<rows-1, not <=; the finite producer explicitly checks that701's index lies inside that exact range. No general last-slot cleanup behavior is invented. The private managed ID map is then dropped as an explicit NEW representation, not a recovered original tree-node layout. Owner locking and idempotent Dispose prevent stale reads or double deletion. All borrowed views fail after release.

## Validation

The first focused build on 2026-10-17 completed with **0 warnings and 0 errors** in 5.98 seconds. The new fixture completed **8 actual checks**, natural exit0. Production and fixture repairs: zero. Both original first-attempt logs and natural exit files are retained.

The actual compiled path derived row663/index662, 2,896 table rows and 2,895 admitted records, and missing-column status0 for MaxExpandLevel with source fallback20. It then used the same already-built Lua5.5.1 bridge to execute the original seven queries, wrote the actual damage record, normalized456→0x721c8, and observed loaded0 through normalization and level return, then loaded1 before cache admission. A cache hit returned the identical borrowed view with no Lua/range replay. Invalid ID/level produced no allocation or entry; a second owner stayed empty; source-ordered release invalidated reads, transcript and future loads and deleted the skill once.

All **29 actual source/project/resource inputs** matched the integrated tree before execution and were checked unchanged afterward. The existing native binary was independently SHA-checked and was not rebuilt. `VALIDATION_RESULTS.json`, `PRE_BUILD_INPUTS.json` and the four first-attempt log/exit files preserve actual input/result receipts. No Host, Godot, NPC installation or old matrix was run for this batch.
