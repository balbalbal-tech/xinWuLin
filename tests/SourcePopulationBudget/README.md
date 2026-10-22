# Explicit NEW population budget, capacity-only slice

This patch does not activate original map 105, construct source species/herbs in
the Host, change coordinates, add AI, or alter synchronization/protocol contracts.
The existing integer constructors and all existing callers retain their domain:
1–2 Players, 0–33 ordinary NPCs, at most 35 usable avatar/NPC indices plus slot 0.

## Narrow code change

- `NewMobilePopulationBudget.cs`: sealed immutable reference type, private
  constructor, checked count/byte accounting, bounded opt-in factory.
- `NewMobileRuntimeRegistry.SharedPlayerPool.cs`: preserve old integer entry;
  add an explicit budget entry and consume its validated lengths.
- `NewMobileRuntimeRegistry.AvatarNpcPool.cs`: allocate the same reservation table
  using the validated budget instead of a hard-coded 35 guard.
- This test directory only. No other production implementation changes.

No callers outside the dedicated tests use `CreateExplicit` or the new overload.
The budget is not an authenticated source manifest or an activation capability.
It cannot bypass the existing template, placement, whitelist, digest or profile
contracts. Enabling population remains separate work.

## Count meaning and exact geometry

`source-counts.json` is a small evidence extract pinned to GS commit
`5988037fa7f800370581c30c23d3b12a37655a9c`; it carries the INI and static-record
hashes, and hashes of its originating read-only audits.

- Original GS105 dynamic Number values: 85 + 100 + 1 + 85 + 80 = 351 attempted
  creations. Failed attempts advance too; 351 is not a promise of 351 live roots.
- Static GS105 records: ten distinct 藏红花 / 草药 records across nine regions,
  also attempted creations, not ten extra combat monsters. These are not the
  current NEW profile's five fixed objects; retaining those additionally would
  require an explicitly different budget.
- Capacity experiment: 351 + 10 = 361 ordinary reservations; two player avatars
  give 363 usable NPC indices and an array of 364. Index 0 stays invalid.
- Player Slots/Players/Reservations arrays remain length 3, with their own invalid
  slot 0. Registry root capacity remains 1–2. There is no unspecified spare slot.
- The per-ordinary-root private `[2]` shim is untouched; it is not population size.

The lifecycle fixtures deliberately construct generic stationary owned roots to
test capacity and identity. They do not pretend to instantiate the five original
species, herbs, original placement or scripts. No map is activated.

## Memory admission policy, not a physical memory guarantee

The opt-in caller must supply an explicit finite byte allowance. The NEW policy
caps it at 512 MiB, charges 1 MiB per NPC/avatar plus an additional 2 MiB per Player,
8 bytes per NPC/Player reference-table entry, and 4096 bytes of pool metadata.
It includes both sentinel array entries in that accounting. Legacy callers use
64 MiB and still independently retain the historical ordinary limit of 33.

For 351 + 10 + 2 this is exactly 384,834,472 admission-accounting bytes. One byte
less fails before any pool/backing arrays. Negative counts, invalid Player
capacity, over-large byte allowances, int addition/exclusive-bound overflow and
large counts that exceed the byte allowance are rejected. All count and byte
sums/products are checked. A default budget is null and rejected, not a zeroed
struct that bypasses construction; properties cannot be mutated after validation.

These constants are explicit engineering admission estimates, not measured
object sizes, total allocation limits, native allocator geometry or a hard RSS
cap. JIT/GC, map resources, network buffers and temporary frame/construction
allocations are outside this accounting. In particular, cumulative managed
allocation can exceed the allowance while retained live storage stays lower.
The tests report both rather than confusing them. Constructor child allocation
ledgers are reported as recovered logical bytes only, not actual native execution
or the complete managed object graph.

## Index and protocol boundary

The shared reservation table uses int indices. The held-root setup writes the
same int32 pattern at +0x0c, +0x108 and +0x14d8. Tests read back 256 and the last
usable index 363 without byte truncation. Resolve still rejects index 0 and the
exclusive upper bound; exact owner/root/token validation and the shared gate are
unchanged. The Player backing pool remains its original small domain.

No observed 33/35 native or wire width requires this limit. That is not proof of
full population compatibility: current roster/digest/UID whitelists, sender
backpressure, renderer/template domains, source terrain and placement, and
sampling cost are unchanged and are not tested here. There is no protocol edit.

## Tests and verification scope

The executable covers source-count metadata; old/default/nonshared geometry;
negative, null/default, immutable and overflow boundaries; exact/one-byte-short
memory allowance; real full-capacity root construction for old33, explicit34,
351+10 with Players first and last, and 85+10 with one Player; high int32 indices;
unbound reservations; ordinary/player +1 rejection; duplicate UID and real
post-acquire constructor failure rollback; foreign owner/wrong root/stale ABA
release rejection; same-UID new-root reuse; all-slot release and shutdown; and
player rollback when local root capacity is exhausted. Reflection is restricted
to the test executable for private reservation inspection and adversarial calls.
No production test-only hook was added.

Run the ordinary project in a complete integrated checkout:

```sh
dotnet run --project tests/SourcePopulationBudget/SourcePopulationBudget.csproj -- \
  server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz \
  /tmp/source-population-budget-metrics.json
```

For a focused read-only-baseline check, compile only the changed WalkStep module
against that baseline's already-built dependency DLLs:

```sh
python tests/SourcePopulationBudget/run_isolated.py \
  --baseline /path/to/verified/source \
  --work /tmp/source-population-budget-check \
  --dotnet /path/to/dotnet
```

The latter writes only its independent work directory, hashes exact source,
resource and dependency inputs, and retains numbered build/test logs and exits.
It is not a fresh full dependency, Host or client build. The root integrator
owns that complete build. No old GS program, Git operation or upload is used.

Actual failed local build attempts are retained in the delivery evidence: first,
raw DLL references did not flow transitively into a temporary test project;
second, the initial fixture omitted the required resource argument to
PrepareMetric. Both were corrected without changing production behavior. No
failed attempt was relabeled as a pass.
