# Observed missile movement substep

The new C# component recovers the branch and displacement slice of e250ba, including its post-position-update result conversion. This is the actual helper called after the active-callback vertical update. It is **not** an integrated runtime tick: external calls remain explicit observations, and no ownership, region mutation, collision or clock is synthesized.

## Preserved source behavior

- Template field+20==2 bypasses terrain and collision observations.
- Otherwise the terrain helper's low byte1 or3 yields native return2 before any collision or displacement.
- A nonzero collision-check argument requires the collision helper's low byte. Any nonzero collision result yields return1. This happens even when the requested step is0.
- Step0 and nonzero raw movement byte+24 returns0 without a position update. In contrast, movement byte0 reaches the position-update boundary with zero deltas.
- Signed movement byte1..3 uses wrapped32(field+a8 × step) and wrapped32(field+a4 × step). Other signed byte values produce zero deltas, not an exception.
- The position helper return is tested through XOR1 and low-byte test: exactly AL1 produces return0, any other AL produces return2. Noncanonical values are not casually treated as true.

Unknown required observations halt at a distinct boundary. Unused observations may remain absent, preserving branch order. Native return1 is not labeled a confirmed hit, and return2 is not proof an object was destroyed. Callers must establish the external helper's actual effects separately.

For695 moving children this supplies a real missing substep dependency, but does not derive initialized direction fields from static speed or angle. The outer caller may split speed into10-unit calls and a remainder, updates region membership between calls, and may exit on collision; none of those effects is replaced with a precomputed trajectory here. The previous vertical component is deliberately not automatically composed across these unobserved boundaries.

## Verification

Standalone checked-context .NET8 build:0 warnings/0 errors.82,183 checks pass, covering all256×256 terrain/collision byte combinations with zero step, all movement-byte values across signed multiplication boundaries, missing observations, bypass branches and all position-return bytes. Arithmetic oracle uses wide integer modulo32 independently.13 exact instruction-byte pins pass against committed disassembly; SHA256 is in source-check.json.

```sh
python3 tests/MissileMoveSubstep/check_source.py
dotnet build tests/MissileMoveSubstep/MissileMoveSubstep.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileMoveSubstep/bin/Release/net8.0/MissileMoveSubstep.dll
```

Only new component/tests/docs files are added. No frozen operation, Host/Client full build, original binary, Lua or gameplay execution. No runtime entry consumes this component yet.
