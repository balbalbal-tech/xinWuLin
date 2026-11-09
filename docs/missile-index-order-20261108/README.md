# Owned missile index order transitions

New C# component actually owns forward/inverse index arrays and mutates them using verified f61386/f611be/f6108e transitions. This is an index-management component, **not** the native missile pool, constructor, destructor or an allocation capability. Construction clones an explicitly supplied valid permutation with reserved index0 and an active count; native initialization and capacity production are not inferred.

## Source behavior

- f61386 reads the entry at activeCount+1 or returns0 when full. Argument0 does not reserve it; any nonzero argument increments count.69ba00's creation path uses0.
- f611be ignores already-active IDs. Otherwise count increments, and the selected ID swaps into the active boundary with both reverse positions updated.
- f6108e ignores inactive IDs. An active ID swaps with the active tail, both reverse positions update, then count decrements. It is **not** a free-stack push. Reuse order depends on these swaps.
- Invalid IDs return a diagnostic boundary in this API; the original logging function is not executed.

These writes are performed on the component's held arrays, with copies returned for inspection. NEW safety domain: canonical permutation, count in range, stable single-threaded access and maximum65536 entries. Corrupt original tables, pointer replacement, overflowed count and native logging are not emulated.

The original creation chain peeks, converts/validates coordinates, writes object identity, adds region membership, and only then commits the index. A failed peek-stage setup does not automatically need Release: no reservation occurred. Complete creation/release integration must also bind actual object state, callbacks, region lists and failure lifetimes. Merely composing this component with a body reset would not supply those dependencies.

## Verification

Standalone .NET8 checked-context build:0 warnings/0 errors.126,728 checks pass, exhaustively testing all120 permutations of five nonzero IDs, every active count, invalid/valid ID and commit/release choice, all resulting inverse mappings, peeking/consuming and input isolation. Separate cases cover malformed permutations, full zero-capacity pool and observable recycle order. Oracle uses a copied list and independent swap/count logic.

Source evidence from research commits `c2b080a44a4951df395cbf573dd68af5e5116593` and `06da7e1b35ec893b82567cbefd5d5014f1eecbff` is retained for three functions. This lane independently checked the full derived ELF SHA256, FDE boundaries and all711 bytes. Original provenance remains gs@5988037fa7f800370581c30c23d3b12a37655a9c, SO2GameSvrD blob dc8bf07d56e203fba4999f2c08d2f87ad8c903cc. No original executable was run or committed.

```sh
dotnet build tests/MissileIndexOrder/MissileIndexOrder.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileIndexOrder/bin/Release/net8.0/MissileIndexOrder.dll
python3 tests/MissileIndexOrder/check_source.py /path/to/authorized/derived.data
```

Only new files; no frozen operation, full Host/Client build, Lua or gameplay. Not connected to a runtime entry point. Actual native initial permutation/capacity and full object-lifecycle integration remain unimplemented here.
