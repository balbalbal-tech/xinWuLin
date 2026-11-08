# Form1 coordinate arithmetic component

New isolated C# component `components/Form1Coordinates/Form1Coordinates.cs` executes the positively recovered arithmetic and branch leaf at6a4197–6a4241. Its compiled tests use the production component source, not a rewrite. No existing runtime or frozen file is modified.

695 declares MisslesForm1, making this a concrete root-stage dependency. It does **not** recover child stages696–698, whose declarations select Form2, or the dynamic movement callbacks. The root's declared count1 is not substituted for virtual count/actor effects.

Inputs are explicit observations: virtual count, ordinal, origin, effective spacing, and the separate returns of5d787e(direction,64) /5d7854(direction,64). Unknown direction results stay unavailable. No trigonometric values, angle conventions, cell/world conversions or native defaults are invented.

The component reproduces two wrapping int32 multiplications, arithmetic right shift10, then wrapping origin addition. Negative X or Y skips that ordinal; zero is permitted. Reaching the signed count ends the loop before direction inputs are required. Negative ordinal is a NEW API-domain error because the original starts its counter at0. The separate spawn-result leaf preserves the source's <=0 immediate termination, not retry-next.

It stops at SpawnBoundary. This is neither an actual spawn nor permission to spawn. It does not call actor lookup, virtual count, direction helpers,6a4a92, native memory, scheduler, collision, state effects or packets. Callers must retain actual ownership and observe those operations independently. No child loop is run and no capability is granted.

## Verification

- Small standalone .NET8 checked-context build:0 warnings/0 errors.
-17,303 checks, including independent BigInteger masked-int32 arithmetic oracle over edge vectors, wraparound, negative arithmetic shifts, zero ordinal, unavailable inputs, signed loop termination and spawn failure.
-12 exact instruction-byte pins in the committed6a40fa assembly evidence pass; source file SHA256 is recorded. This checks the retained disassembly, not fresh binary execution.

Reproduce from repository root:

```sh
python3 tests/Form1Coordinates/check_source.py
dotnet build tests/Form1Coordinates/Form1Coordinates.csproj -c Release -m:1 -p:BuildInParallel=false -p:UseSharedCompilation=false
dotnet tests/Form1Coordinates/bin/Release/net8.0/Form1Coordinates.dll
```

No Host/Client build, Lua, original executable or gameplay test ran. No runtime entry point consumes this component yet. The remaining695 integration blockers are origin/target ownership, actual helper observations, allocator lifetime and callback clock; moving children additionally require Form2 distribution and movement/collision recovery. Source parameter binding alone is insufficient.
