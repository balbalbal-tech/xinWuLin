# Conditional active missile vertical update

New standalone C# component executes the actual e24b13–e24b6e arithmetic leaf retained in `docs/reverse/gs-ai/phase2/payload/evidence/e2494c.asm`. It does not edit or enter any frozen actor, chase or skill-cache path.

Inputs preserve raw native fields: signed DWORD+0c, BYTE+14 and BYTE+15. At an already-established entry to this leaf:

1. If BYTE+14 is zero, skip **all** writes, including the clamp and subtraction. A supplied negative DWORD+0c remains negative here.
2. Otherwise sign-extend BYTE+14, add to DWORD+0c with int32 wraparound, and clamp a negative result to0.
3. Subtract BYTE+15 from BYTE+14 with byte wraparound. Do not clamp or widen the stored result. BYTE+15 is unchanged.

The result includes whether fields+0c/+14 were written. This preserves the zero-speed no-write case instead of presenting equal values as proof of a native write. No mutation of a real object occurs.

## Relevance and exclusions

The695 child resource rows declare negative vertical speeds−60/−36/−18 and height180, making vertical movement a concrete missing dependency. The tests include conditional tuples with these numbers, reaching0 after3/5/10 **calls to this arithmetic leaf**, but do not claim actual ticks, initialized byte values, acceleration defaults, collisions or lifespan. In particular, blank ZAcceleration is not proof BYTE+15 is0.

Entry is conditional: the original active callback has earlier lifetime, template and owner checks that can retire the object before this code. Later horizontal motion, collisions, lifetime callbacks, age increments and state changes are outside this component. The source dispatcher must not call it merely because a static skill row exists. Form1 coordinates and this component are not combined into a simulated695 cast.

## Verification

Small standalone .NET8 build in checked context:0 warnings/0 errors. **1,441,796 checks** pass: every256×256 combination of the two bytes at11 signed-DWORD boundaries, each compared against an independent wide-integer modulo oracle, plus three conditional descent sequences and explicit zero-byte no-write behavior. Ten exact source instruction-byte pins pass; the retained assembly SHA256 is recorded.

```sh
python3 tests/MissileVerticalStep/check_source.py
dotnet build tests/MissileVerticalStep/MissileVerticalStep.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/MissileVerticalStep/bin/Release/net8.0/MissileVerticalStep.dll
```

No full Host/Client build, original binary, Lua or gameplay validation ran. Not connected to a runtime entry point; no native pointer, allocation, clock, collision or attack capability is exposed.
