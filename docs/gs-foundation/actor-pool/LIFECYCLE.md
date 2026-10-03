# Original actor identity, creation and release boundaries

This is a static contract, not additional runtime implementation. Source is the pinned ELF in the accompanying manifest. Addresses denote original code; descriptive roles are not recovered method symbols.

## Names and base initialization

Original vtable symbols and relocation chains establish `KPlayer : KCoreObject` and `KNpc : KCharacter : KCoreObject`, as already documented in [actor-heartbeat](../actor-heartbeat/README.md). Player is not an NPC subclass.

`0x4d9010` (Player constructor-like code) calls `0x4f3376` directly. `0x5a8f9c` (NPC constructor-like code) calls `0x5ff9f8`, which calls `0x4f3376`. The base block writes the KCoreObject vtable and calls `0xd854ce` on `this+0x10`. It has no direct writes to `+8` or `+0xc`; default identity/index must not be inferred from it. Full parent/subobject construction and exception rollback have not been translated.

`0x4b9eca` reads core DWORD+8. `0x4dcef4` and `0x4d48bc` read core DWORD+0xc on the observed player/NPC usages. `0x4d4878` stores DWORD+8. Original property/method names remain unknown.

## NPC creation: reservation precedes full initialization

Bounded caller `0x4ca9f6`:

1. `0x4caa2c -> 0x4d5220 -> 0x4d5f80`: reserve index, obtain constructed NPC pointer. Zero result follows the failure/log path
2. `0x4caaa6 -> 0x5ae3ee`: write allocated index to `+0xc`, `+0x108`; call opaque `0x5e9e48` on NPC+0x118; then write index to `+0x14d8`
3. `0x4caab2 -> 0x4cbb32 -> 0x4b3b5e`: advance identity counter at global+0x12ef0c using the exact wrapping arithmetic in README
4. `0x4caac2 -> 0x4d4878`: write returned identity into NPC+8
5. Read identity, access global+0x12a880 mapping and store the allocated NPC index
6. `0x4cab1a -> 0x5ad3f6` and further template/world/attribute work. These can fail; no complete creation success, rollback or live-world registration is claimed by local index reservation

Identity is not derived from the local pool index. The module intentionally keeps counter arithmetic separate from its index allocator, rather than consuming identity on a missing-block observation or inventing an entity factory.

## Player creation and association

Bounded caller `0x4cb2f2`:

1. `0x4cb325 -> 0x4d52d2 -> 0x4d60ca`: reserve Player index and obtain constructed pointer
2. `0x4cb372 -> 0x4dacd6`: opaque reset/initialization, not represented by an empty-success callback
3. `0x4cb383 -> 0x4dcf06`: copy Player index to `+0xc`, `+0x5f60`, `+0x5fb8`
4. Unrestored caller-data setup followed by `0x4cb3f0 -> 0x4ca9f6` to create the associated NPC. No caller data or runtime credential values are read or exported by this slice
5. If NPC creation returns a pointer, `0x4cb40b -> 0x4b9eca` reads its identity; `0x4cb41b -> 0x4d4878` writes that **same identity** to Player+8
6. `0x4cb43d -> 0x4dcef4` reads Player index; `0x4cb44d -> 0x4d48a2` writes it to NPC+0x13c
7. `0x4cb45d -> 0x4d48bc` reads NPC index; `0x4cb462` stores it in Player+0x178. `0x4cb470` stores NPC pointer in Player+0x180
8. Further attributes/state remain opaque. Failure at NPC creation follows Player cleanup `0x4db5de`, then releases Player index via `0x4d5136`; the managed index helper cannot substitute for this whole procedure

Thus a future instance key needs at least a pool/type and index plus a lifetime guard. Source identity alone is neither a globally unique object key nor a server-authorized ownership assertion. NEW local pool/generation handles in this module do not authenticate anything.

## Raw lookup, active membership and cleanup order

`0x4bb42e` and `0x4d4f3c` accept signed `0 <= index < total`, then return pointerTable[index]. They do not inspect the dense membership map. Pointer slots in a constructed block remain assigned after index release.

Index-only release `0x4d5000` (NPC) / `0x4d5136` (Player):

- Require signed index>0 and index<total
- Compute block=index/stride, local=index%stride
- `0xf6132e` checks local>0, local<stride, inverse[local]>0 and inverse[local]<=used
- Inactive/reserved local 0 fails with 0 and no permutation change
- `0xf6108e` swaps final active index into removed position if needed, adjusts inverse entries, decrements used
- A block becoming empty updates pool+0x14; this helper returns 1. It does not reset the actor, remove world links, clear pointer slots or prove destructor completion

NPC higher-level removal `0x4ca324` checks index bounds and pointer. Conditional region/world notifications precede:

1. Read identity and remove its mapping at global+0x12a880 (`0x4ca4e7 -> 0x4d4fda`)
2. `0x4ca4f3 -> 0x5a998c`, a large reset with opaque calls; it clears source identity+8 at `0x5a9ae3`
3. `0x4ca50e -> 0x4d5000`, finally releases the NPC index

Player higher-level removal `0x4ca520` first checks player/NPC association and executes opaque world, event, name/account map and counter work. It caches associated NPC index at `0x4ca7a0`, then:

1. `0x4ca7b0 -> 0x4db5de`, large Player cleanup. Observed stores include Player+0x178=0/+0x180=null, index+0xc=0, and identity+8=0 through `0x4dbadd -> 0x4d4878`
2. `0x4ca7cb -> 0x4d5136`, release Player index
3. `0x4ca7df -> 0x4ca324`, clean up the cached associated NPC

Pool destruction/reinitialization is another boundary: NPC `0x4bc6b4` destroys the per-block index-helper array, then iterates object-block teardown `0x4bdd5c`, frees the pointer table and zeros pool fields. Player uses analogous `0x4bba96`/`0x4bd930`. Object destructors and all external effects are unsupported. The maintained module exposes no fake full reset/unload API.

## Delayed deletion

The already-audited world command 1001 selects `0x6dcfa9`. It looks up queued arg 1 through the NPC pointer table, reads current identity+8, compares to queued arg 2 at `0x6dcfec`, and on equality calls opaque higher-level removal `0x4ca324` at `0x6dd00b`.

The native gate does not first test pointer nonnull and does not test active membership. Equality may be true at zero or after identity-counter recurrence. Its purpose must not be exaggerated into a complete stale-reference or authentication guarantee. The maintained comparison's null guard is explicitly NEW; equal only returns `WouldReachUnrestoredCleanup`, never “Deleted”. No automatic delayed-delete queue is integrated here.

## Unsupported dependencies

Actual Player/NPC constructors, subobject initialization, block object allocation/destruction failure handling, template/script/attribute/world setup, all association transaction rollback, source identity seeding/persistence, identity map implementation, full actor/Player cleanup, block reclamation scheduling, authenticated caller facts and heartbeat integration remain unsupported. No dummy object, default identity, fake role or empty-success callback fills these gaps.
