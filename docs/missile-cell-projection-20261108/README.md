# Missile local-cell projection and composed check

New C# component recovers e26cbe's normal-position arithmetic through e26eb3. The test executable compiles **both** the existing MissileMoveSubstep and this new component and feeds the former's actual displacement result into the latter using explicit synthetic observations. This is component-to-component integration, not gameplay or a live object write.

## Native branch order and arithmetic

A negative signed region+90 returns0 before virtual selector0x21 is needed. Missing selector observation stops. Nonzero selector enters the alternative relative-position branch, which is not implemented here. With selector0, zero deltas return1 without copying/writing coordinates.

Nonzero displacement copies current region/cells and adds deltas to signed32 fractions with wraparound. Each axis receives **at most one** carry:
- Negative fraction: decrement cell, add32768.
- Fraction strictly greater than32768: increment cell, subtract32768.
- Exactly32768 remains32768 in the same cell.

Cell arithmetic also wraps32. This is not Euclidean modulo, repeated normalization, or a clamp; very large deltas can leave fractions outside the usual range. Output is the original function's **local proposal**, not a committed missile position. The source proceeds into neighbor/region resolution and later writes; this component stops before those operations. Failed future resolution must not be reported as a successful move.

## Verification

Standalone .NET8 checked-context build0 warnings/0 errors.1,220 checks pass, including signed boundaries with independent wide-integer wrap oracle, both carry directions, exact32768, single-carry behavior, branch precedence and composed move-substep→local-position calculations.12 exact instruction-byte pins match retained e26cbe disassembly; SHA256 recorded.

```sh
python3 tests/MissileCellProjection/check_source.py
dotnet build tests/MissileCellProjection/MissileCellProjection.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileCellProjection/bin/Release/net8.0/MissileCellProjection.dll
```

Only new files are added. Frozen runtime paths are untouched. No Host/Client full build, original binary, Lua, region lookup, native callback or gameplay validation. The components remain unconnected to runtime entry points. Next integration prerequisite is authentic region topology and field-commit behavior, not blindly applying these local results to a world actor.
