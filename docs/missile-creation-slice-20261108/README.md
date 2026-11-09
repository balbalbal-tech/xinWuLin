# Finite held creation composition

New C# owner composes existing index order, region membership and real recovered intrusive-list operations with held byte images. Tests actually create finite managed objects, link their nodes and commit active indices. This is an explicitly NEW same-world/alias-key0 composition, **not** the original GS pool, complete695 spawning or a live game entry point.

## Verified creation order

The original6954a6 sequence is: peek via69ba00→f61386(this,0); coordinate output writes via6d9ade; validate resulting region and readiness; write+2C=index and+3C=world; call6cf16c to add membership; callf611be to commit the index. Alias maps are subsequently updated only for nonzero alias key, outside this component's domain.

The component begins from cloned explicit free-body snapshots and a valid index permutation. It does not fabricate the native constructor, capacity or initial array. Coordinates are supplied as **observed6d9ade output fields**, not inferred from display/world positions. Missing coordinates halt before mutation. A negative or known-not-ready region rejects after coordinate writes while leaving index uncommitted and node detached; the candidate remains available to the next distinct creation attempt. Missing region observations remain a distinct unavailable boundary, not native failure.

On the supported success path it writes held identity/world fields, executes actual intrusive-node insertion via the membership component, mirrors its count into the byte image, and only then commits the active index. Checkpoints capture those operations and count ordering. The managed node is a typed counterpart, not a pointer encoded into the byte image; native link pointers and pool aliases are not synthesized.

## Safety and limits

Only canonical free snapshots (+2C=-1,+114=0), explicit nonnegative world, and stable same-world observed region readiness are admitted. Binding a readiness observation does **not** activate a game region. Region publication/layout alone never implies+1F80 readiness. Owned arrays and snapshots are copied. Unexpected interruption during mutation makes this owner fail-stop; no automatic rollback/replay is claimed.

This slice offers no destruction or index reuse. Body reset, association cleanup, region removal and pool recycle must be coordinated before adding those capabilities. It does not connect the prior movement projections to a real tick, supply original coordinates, invoke Lua, issue packets or register695.

## Validation

Standalone .NET8 build plus actual IntrusiveLists dependency:0 warnings/0 errors.1,625 checks pass across failed coordinate/region paths, partial coordinate writes without reservation, repeated peeks, missing observations, explicit not-ready region rejection, nonidentity index order, same held-body identity fields, actual node order, append-before-index-commit checkpoints, pool exhaustion, snapshots isolated from callers and capacities2..40.

The four creating/index functions retained from research commit `c2b080a44a4951df395cbf573dd68af5e5116593` were independently checked against the authorized derived ELF SHA256, FDEs and1,151 bytes. Provenance: gs@5988037fa7f800370581c30c23d3b12a37655a9c, SO2GameSvrD blob dc8bf07d56e203fba4999f2c08d2f87ad8c903cc. No original executable was run or committed.

```sh
dotnet build tests/MissileCreationSlice/MissileCreationSlice.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileCreationSlice/bin/Release/net8.0/MissileCreationSlice.dll
python3 tests/MissileCreationSlice/check_source.py /path/to/authorized/derived.data
```

Only new files added. No frozen runtime path, full Host/Client build or gameplay test. Remaining integration prerequisites include authentic world/coordinate producers, actual region activation, complete destruction and original callbacks.
