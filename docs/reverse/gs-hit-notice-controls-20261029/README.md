# Original GS hit-record and notice controls

This independent research package contains five recovered C# controls and their already executed pure tests. **It is not the game's production AI, not the NEW default reactive-facing implementation, and not a verified end-to-end original notification chain.** Original GS machine code was only read/disassembled, never executed or emulated.

| Control | Original address | Actual groups / checks |
|---|---|---:|
| Weighted three-slot selection | 5E1F5C | 20 / 25 |
| Invalid participant retirement | 5E1DB8 | 15 / 20 |
| Fixed KActiveAttack2 target assignment | E09C58 | 12 / 24 |
| Attack-notice admission/control | 58BA7E | 14 / 23 |
| AI slot8 event/member routing | E08D96 | 13 / 26 |

Product sources under `src/` and each `Program.cs` are byte-identical to successful actual compilations. Each control was tested separately. `actual-control-results.json` records exact source/test hashes, original results and scope; `QA.md` explains limitations and preserved failures.

## Reproduce

Requires an installed .NET 8 SDK. From this directory:

```text
dotnet run --project tests/selector/WeightedTargetCheck.csproj -c Release
dotnet run --project tests/retirement/RetirementCheck.csproj -c Release
dotnet run --project tests/handler/HitTargetCheck.csproj -c Release
dotnet run --project tests/notice/NoticeGateCheck.csproj -c Release
dotnet run --project tests/router/EventRouterCheck.csproj -c Release
```

The explicit projects use only repository-relative sources, no package references, an empty NuGet source list, and disabled ancestor build imports. The handler links the single shared selector source instead of copying it. **The relative project layout was statically checked but not executed again solely for packaging.** The table describes actual prior source/test executions, not an additional fresh-checkout build result. No original executable is needed by these tests.

## Original evidence and boundaries

`evidence/original-spans.json` pins the original 26,589,960-byte ELF (SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`) and the instruction ranges underlying each port. The assembly listings are exact evidence copies; nearest exported symbol names printed by objdump are not authoritative function names. The original binary is not distributed here.

Memory, pool ownership, live class/lifetime, virtual dispatch, relation predicates, UID/index and clocks are required interfaces, not invented default successes. The handler specializes a known KActiveAttack2 path; routing arbitrary strategies to it is not allowed by this evidence. Original numeric Distance/FP/MXCSR semantics remain unresolved and required; this package supplies no numeric floating-point replacement.

No map/spawn restrictions, combat balance, inventory, save format, server/client startup behavior, production dispatch or NPC permissions are changed by these independent files.
