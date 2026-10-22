# Source-bound stationary native roots (NEW isolated capability)

## Scope and API

This slice adds two production files only. It does not modify the old `NewOrdinaryNpcRuntime`, old 1183 fixture initializer, health/respawn guards, Host/Client, or source catalog activation status. It does not execute the original GS.

- `Jianxia2.Server.GS.Actors.SourceStationaryNativeSeed(uint sourceTemplateLookupHash, int nativeTemplateInitialLevel, int initialHp, int sourceKind, int hpRecoveryGate)` is immutable, native scalars only. The upstream canonical source contract is responsible for complete source-row/provenance validation. This carrier is not itself proof of source authenticity or map admission.
- `Jianxia2.Server.GS.WalkStep.NewSourceStationaryNpcRuntime.Create(uint runtimeUid, SourceStationaryNativeSeed seed, object privateShimOwner, int nativeX, int nativeY, sbyte direction, NewMobileRuntimeRegistry registry)` acquires an actual shared NPC-pool reservation, constructs a compact fresh root with its actual owner/FIFO/children, initializes and binds a held authority and one private occupancy shim. There is no private-slot fallback for an unbudgeted registry.
- `Inspect()` returns actual root/FIFO/owner lifetimes, pool index, source scalars, native point and explicitly named `PrivateShimLocation`/`PrivateShimWorld`. `ReadSamplingState()` reads actual fields but does not establish that any recipient received an 82 packet. `Continue(AcceptedCoreFrame)` runs only the existing bounded idle/maintenance closure. `Dispose()` clears actual private occupancy, invalidates held registration, releases the exact pool reservation and disposes child allocations.

Allocation, attachment to this private NEW shim, actual source-world membership, and client visibility are separate facts. Only the first two occur here. Private world slot100/region0/count1 is not original map105 or any of its255 regions. The registry supplies the actual budgeted allocation owner; its metric navigation is not used to invert or classify these authoritative native coordinates. There is no world insertion, original region-list node insertion, stable sampling subject registration, network create, display admission, or roster commit in this slice.

## Exact native bindings and NEW restrictions

| Field | Binding |
|---|---|
|+1380 DWORD|Original uint32 GBK-name lookup hash, original writer5ad46a. No display prototype.|
|+14d0 DWORD|Original column46/default1 HP-recovery gate, template+f0 to5ad59c. Any int32 preserved. Not a model/template identifier.|
|+d6 WORD|Original column40 initial level,5ad5f0. NEW explicitly accepts1..65535 and rejects narrowing/truncation.|
|+1808 and attributes1/2|Positive complete source template HP, original5ad727/5ad74e/5ad774. NEW bounded1..1,000,000. Attribute-owner and writer side-effect zeros come from actual verified fresh reset.|
|+15c|Only original kind0, from1-based column2, is supported. Kind3 herbs are rejected, not converted. 小黑兔 column4 is attack element5, not kind.|
|+74/+7c/+80/+84/+8c/+90|Private NEW shim location. Input is authoritative nonnegative int32 XY, decomposed exactly into512×1024 origin,16×32 cells and Q10 subcell offsets. Negative XY are explicitly unsupported, never clamped or round-tripped through floating point.|
|+148/+158, command records|Explicit NEW idle callback/action0, inactive commands, known fresh ownership.|
|+1220|Explicit NEW no-drop2. Death domain is not bound.|

The upper source contract retains source identity strings, unknown original fields, raw script/loot/AI/respawn data, and client visual/model descriptors. None is guessed into unknown native offsets. The source runtime has no health mutation, Basic, SkillDamage, movement, AI, drop, death or respawn API. Respawn delay remains its actual fresh value; retaining source metadata above does not enable original respawn.

The recovery gate remains inert only within the full existing fresh finite closure: recovery attributes zero, flags4000 off, f24 zero, verified empty effect containers and owner. Existing heartbeat preflights are unchanged. The old fixture's +14d0=1183 behavior is deliberately unchanged; in that finite zero-recovery domain it is not evidence of an online regeneration defect.

## Test coverage

`tests/SourceStationaryRoots` reads the complete pinned original template file and verifies five complete54-column GBK rows plus row SHA and native signed-byte name hash. One generic factory constructs 小白兔/小灰兔/小黑兔/无赖/小野猪 with HP50/104/2415/144/385 and level2/5/10/9/14.

The focused run passes194 checks, including:

- All source fields read from actual held roots, exact key/gate distinction, real FIFO/self/attribute owner, mirrored int32 pool indexes.
- Every byte/knownness/reference outside the explicit writer ranges preserved; level WORD neighbors unchanged; second initialization rejects without partial writes.
-360 accepted idle frames per source root including9/18/180/360 maintenance; unchanged HP, no death/AI binding, accepted-frame replay refusal.
- Native boundaries through int.MaxValue, exact full-width hash/level and every int32 gate extreme; invalid HP/level/kind/UID/facing/negative coordinates/null owners rejected.
-260 actual source roots simultaneously allocated, index256 verified; budget exhaustion, registry/pool close guards, foreign/wrong owner release refusals.
- Actual duplicate UID bind failure after construction/acquisition rolls back the slot. Released slot/UID reuse gets a distinct root lifetime; stale ABA reservation cannot retire it.
- All private occupancy planes, actual pool table and recovered child-allocation live ledgers clear on dispose. Old1183 initialization/180-frame maintenance unchanged.

The child ledger describes recovered logical child allocation only, not native allocation or managed total/RSS. Passing these tests is not source-map visibility, gameplay/AI, original255-region registration, network latency or native GS execution evidence.

Run the portable test project after applying this source delta to the frozen baseline. Arguments: navigation JSON.gz, complete `npcs.original.txt`, output evidence JSON. The separate delivery evidence includes a small focused build harness linking unchanged baseline module source and referencing frozen dependency DLLs; it rebuilds only NpcFreshConstruction/WalkStep and the new test, not Host/Client. Optional project properties select that harness. No GCHeapHardLimit override is used.

Earlier failed attempts are retained in evidence: two test compilation issues (sample-property names; non-transitive frozen DLL references), one incorrect test expectation that legacy+1380 was known0, and one incorrect test expectation treating+fb0 self-owner as an AI pointer. They were corrected in tests/harness only. No production guard was relaxed.
