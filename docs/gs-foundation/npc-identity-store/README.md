# GS same-root identity store and counter/registry boundary

## Completed finite operation

The added `Recovered_NpcFreshConstruction.Recovered_StoreIdentityAt4d4878(uint sourceIdentityBits)`
applies the complete original `0x4d4878..0x4d488f` operation to the same held root:
one DWORD store at `0x4d488a`, root offset `+8`. It does not read the old identity,
call another function, branch on its value, advance a global counter or register a
mapping. The previous identity may be unknown. Every uint32 bit pattern, including
zero and counter-skipped residues such as `0x7ff`, is copied unchanged.

`CurrentIdentityAt08`, `ReadKnownDword(8)` and the root's owned current snapshots
immediately read the new value from the same authoritative store. All other 6700
bytes within the bounded `[0,0x1a30)` representation preserve knownness and values.
No native sizeof or complete allocation size is inferred from that prefix.

No exact dynamic method symbol is present at this entry. The source also uses it
for Player and other core-object stores. The implemented method is deliberately
named `Recovered_*`; it does not invent a native method name or a KNpc type check.

## Exact creation-call order

The observed nonzero-index path in `0x4ca9f6` is:

1. `0x4caaa6 -> 0x5ae3ee`: apply the allocated index to the returned actual NPC
2. `0x4caab2 -> 0x4cbb32 -> 0x4b3b5e`: obtain a stepped identity from the global counter
3. `0x4caac2 -> 0x4d4878`: store those returned bits into that NPC's `+8`
4. `0x4caace -> 0x4b9eca`: read the NPC's `+8` back into a local key
5. `0x4caaeb -> 0x4d4c58`: access the mapping at caller `this+0x12a880` using that key
6. Only after the mapping access returns, `0x4caaf3` writes the allocated int32 index
   through the returned mapped-value pointer
7. Template initialization occurs later, at `0x4cab1a -> 0x5ad3f6`, outside this slice

The new scalar API implements step 3 only. It is not a wrapper claiming that the
allocator, global step, mapping or template stages have run. Holding a local root,
index, pool handle or generation never automatically authorizes identity allocation
or proves registry membership.

## Seed: direct source evidence is 10000

The original code explicitly writes `0x2710` (10000) at `0x4b0945` to
`g_GlobalVariable+0x12ef0c`. The GOT load at `0x4b093e` resolves to `g_GlobalVariable`.
The ELF unwind FDE places the instruction inside `[0x4affe1,0x4b0efb)`.

This is a concrete constant write reached within a large normal initialization
path, not a runtime value observed from a live GS. That entire initializer remains
unclosed here. Its first call is `0x4afff1 -> 0xf6d736`; it also reaches an indirect
call at `0x4b013a` with the global object passed as an argument, followed by many
other subsystem and pool initialization steps before the seed store. The surrounding
unreviewed effects cannot be replaced with empty success.

Consequently this slice provides no default-seeded counter instance, no automatic
startup grant and no claim that startup has completed. Existing pure arithmetic
still requires an explicit observed current counter. An independently reconstructed
startup coordinator must eventually prove that it reached this write, and account
for subsequent counter use, before using a corresponding held counter value.
The source literal is evidence for that future boundary, not an implicit trusted
parameter to this new identity setter.

The fresh NPC's own `+8=0` comes from its separately proved reset. It is distinct
from the global counter seed. Neither value is derived from the pool index. The
cold-pool worker's pool-local `+0x14` counter is a third, separate state variable.

### Direct reference and writer inventory

A full executable-section literal-displacement scan and independent full objdump
instruction scan find seven direct accesses using exact displacement `0x12ef0c`:

- `0x4b0945`: explicit seed store =10000
- `0x4b3b6d`: current counter read
- `0x4b3b7d`: first increment store
- `0x4b3b8a`: read for the skip condition
- `0x4b3ba3`: read before conditional second increment
- `0x4b3bb3`: conditional second increment store
- `0x4b3bc0`: final counter read for return

The same scan records every decoded direct call to `0x4b3b5e`, `0x4cbb32` and
`0x4d4878`. The compact exact-PC/byte inventory is in `identity-contract.json`.
This is complete for those exact direct encodings, **not** a proof that no indirect
alias, pointer arithmetic, bulk memory operation or opaque host call can write the
same bytes. No global live-memory values are read or saved.

## Existing exact counter arithmetic stays separate

`0x4b3b5e` reads and writes global `+0x12ef0c`; its saved `this` argument is not used
to locate the counter. `0x4cbb32` passes `g_GlobalFunction` to it, but the counter is
still in `g_GlobalVariable`. The already published pure ActorPool helper remains
unchanged:

1. `n = (observedCounter + 1) mod 2^32`
2. If `((n + 1) mod 2^32 & 0x7ff) == 0`, increment `n` once more modulo `2^32`
3. Return `n`

This is not a skip-zero rule. An observed `0xffffffff` returns zero; `0xfffffffe`
also reaches zero by the conditional increment. A source observation of 10000
would produce 10001, but this slice does not fabricate that observation or mutate
the actual global counter. Counter arithmetic alone guarantees neither eternal
uniqueness nor registry availability. Player and its associated NPC can also share
the same raw identity, as previously established.

## Registry access remains a concrete gate

`0x4d4c58` is a tree-backed keyed access with conditional insertion, rather than a
constant pointer or an automatic success result:

- First search call: `0x4d4c77 -> 0x4d58ac -> 0x4d65dc`; that search is not implemented here
- `0x45d3a8` compares two DWORD keys with unsigned `setb`
- A required insertion path constructs a two-DWORD key/value pair through
  `0x4d4d08 -> 0x4d5902`, using a zero initial mapped value
- Conditional insertion: `0x4d4d1f -> 0x4d592e`, eventually calling `0x4d6656` at
  `0x4d5967`; node allocation/rebalancing/exception effects remain unclosed
- Iterator dereference at `0x4d58ec` adds `0x20`; `0x4d4d34` adds another four bytes
  to return the mapped int32 slot, which the caller then overwrites with the index

These facts establish the immediate data relationship and outstanding dependencies.
No registry container, guessed standard-library substitute, collision policy,
node allocation or insertion-success stub is implemented. The scalar setter does
not call this gate, so it cannot accidentally publish an identity mapping.

## API, lifetime and histories

Namespace: `Jianxia2.Server.GS.Actors`, in existing assembly `GsFoundation.NpcFreshConstruction`.

- `Recovered_StoreIdentityAt4d4878(uint sourceIdentityBits)` has one mandatory argument
- `CopyLastIdentityStoreObservation()` returns a nullable immutable value containing
  `SourceSite`, `Offset`, `Width`, and `SourceIdentityBits`
- No observation exists before the first explicit store. Storing zero creates a
  real observation; it is not confused with null or unknown
- Only the latest one-value observation is retained. Returned values cannot alter
  the root, and there is no unbounded log or fabricated generation counter
- The NEW live-root guard rejects a disposed root before changing bytes or history
- Caller serialization remains required; native thread-safety is not asserted

Constructor facts/history, generated initialization plan, index and heartbeat traces,
current owners, all tree/list/map/node/child identities, backing storage and accounting
remain unchanged. Historical constructor identity observations remain historical;
current identity reads use only the root's authoritative current store.

## Verification and reproduction

Baseline: `56a278ec60153bc6a62106082d301bf93f4ee311`.
One additive partial source file, no existing source edits. `source-manifest.json`
pins 69 source/project/resource dependencies and the unchanged regression inputs.

From an integrated repository with the existing SDK, Python3, objdump and readelf:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_DEPENDENCY_ROOT="$PWD"
python tools/gs_npc_identity_store/verify_elf.py
python tests/GsFoundation.NpcIdentityStore/test_elf_verifier.py
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
dotnet build tests/GsFoundation.NpcIdentityStore/GsFoundation.NpcIdentityStore.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/npc-identity-store/bin/tests/Release/net8.0/GsFoundation.NpcIdentityStore.Tests.dll
```

For isolated staging, set `GS_DEPENDENCY_ROOT` to the published target, run
`python tools/gs_npc_identity_store/prepare_dependencies.py --dependency-root "$GS_DEPENDENCY_ROOT"`,
then add `-p:GsFoundationDependenciesRoot="$PWD/runtime/gs-foundation/npc-identity-store/dependencies/server/GS"`
to the build command. Repeat with Debug. Target stays read-only; all test output
is under root `runtime`, and all tests are outside the server's recursive source glob.

The verifier performs static decoding, bounded argument/address/write-set analysis,
literal/direct-reference scans and FDE metadata checks. It never executes original
GS, native allocators/libraries, Lua or an emulator. No worlddb, actual player saves,
credentials, real global runtime values or network ports are used. See
`evidence/validation.txt` and the frozen `FILES.sha256` whitelist.
