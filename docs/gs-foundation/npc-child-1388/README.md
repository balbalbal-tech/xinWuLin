# NPC +1388 and +144c constructor prerequisites

This finite component holds the next two source-ordered prerequisites: `NPC+0x1388 → 0x5d7bbe` at call site `0x5a9030`, followed by `NPC+0x144c → 0x5da9e8` at `0x5a9042`. The complete normal closure consists of four function bodies, two direct local calls, and four BYTE stores. It reaches no global/object reads, allocator, external callback, native import, script or destructor.

No exact function/type symbols identify these four entries. Names remain address-qualified or describe the already-published raw FIFO adapter. Nearby disassembler symbol annotations are not names for these functions.

## +1388: only two bytes are established

`0x5d7bbe` calls `0x5d758e(this+0xb8)`. The latter writes:

- At `0x5d759a`: BYTE subobject+1=0, hence child+0xb9 (NPC+0x1441)
- At `0x5d75a2`: BYTE subobject+4=0, hence child+0xbc (NPC+0x1444)

Both widths are one byte, not DWORDs. The bounded represented prefix `[0,0xbd)` has 189 bytes: only those two are known zero; **187 remain source-unknown**. This is not a recovered native sizeof. In particular, the helper's relative +0/+2/+3 and all preceding child bytes are not inferred zero.

`Recovered_NpcChild1388.Recovered_ConstructAt5d7bbe()` owns this state. Reads enforce bounds and return nullable observations; copies are caller-owned. The component exports no inferred counter, notification, flag meaning, arbitrary reset, or domain type.

## +144c: reuse the real raw FIFO, preserve constructor unknowns

`0x5da9e8` calls `0x5dab2a(this)`, which writes count BYTE +0x78=0 at `0x5dab36`, then head BYTE +0x79=0 at `0x5dab3e`. It does not initialize the five 24-byte slots. The represented `[0,0x7a)` prefix therefore has **120 source-unknown bytes** and two known zero cursor bytes.

`Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8()` owns the existing `Recovered_RawNpcCommandQueue`, constructs it privately, and calls its proved clear-cursor operation before publication. There is no caller-supplied queue or mutation window. The existing FIFO code is reused unchanged; no duplicate queue algorithm or arbitrary empty substitute is created.

Two views are deliberately separate:

- `OwnedRawQueue` is the actual usable local storage adapter. Its managed inactive slots initially contain NEW CLR zeros. Store, peek, pop, clear, full and wrap behavior remain the published FIFO implementation. Raw storage never grants admission or execution authority
- `Recovered_CopyConstructorByteObservations()` is an immutable **historical source-constructor snapshot**. It is not a live source-knownness tracker. All 120 slot bytes remain unknown in this snapshot after later append/pop/reset, and its two cursor observations still describe the original constructor moment

The existing physical-slot inspection API reports NEW managed backing values, including stale/inactive slots. Those values are never converted into source-constructor observations. A real append can write known managed command values, and pop can clear the first word, without rewriting history or implying that the original constructor initialized those slots.

The existing NEW guards retain their signed source-cursor-domain restrictions: count 0..5 and head 0..4. The original constructor's two unconditional zero writes are represented by the privately created adapter's clear operation; no claim is made that the source constructor itself had the adapter's corruption guard. Tests deliberately corrupt only test instances to verify that store/peek/pop/clear still reject invalid cursors.

## Source-order pair and preservation

`Recovered_NpcChildren1388And144c.Recovered_ConstructSourceOrder()` retains independent +1388 state and an independently owned FIFO construction component. It supplies only these two prerequisites; it is not an NPC initialization facade or pool readiness grant.

The source argument-building instruction blocks are pinned along with the four helper bodies. All writes stay within the appropriate local prefix:

- +1388's last store ends at NPC+0x1445; the seven bytes before the next child at +144c are not represented or silently zeroed
- +144c's last store ends at NPC+0x14c6; the later gap through the next child at +14d8 is likewise outside this prefix

These two calls do not touch earlier Character, attribute, +ef8, +1228 or +1240 siblings. The checker derives their complete write sets through symbolic local addresses and exact store widths. It does not infer preservation across other still-unclosed NPC calls, move the later NPC reset earlier, or claim full object size/layout.

## Validation and provenance

Debug and Release each pass **11 scenarios / 565,846 assertions**, with zero warnings/errors. The static suite passes **15/15**. The unchanged original FIFO regression passes **11/464,067**. The new module compiles exactly one production C# file.

The new tests compare exact source writes/calls, check every unknown byte, output ownership, bounds, independent instances, live FIFO full/wrap/order behavior, immutable constructor knowledge across append/pop/reset, retained corruption guards, 3,000 seeded queue mutations and 1,000 repeated +1388 constructions. Static tests reject changed bytes/operands, unknown callees, wider stores and nonlocal reads; verify all unknown observations across 256 byte patterns; and check unchanged dependency/test hashes.

`evidence/source-manifest.json` records the integration baseline and exact hashes of the unchanged FIFO, its original regression tests, source contract and ELF reader. **No existing source file or test assertion is modified in this slice.** The prior shared factory additions are neither referenced nor changed.

Static verification reads the pinned ELF and decodes instructions, then performs finite symbolic address/write-set analysis. It never executes original GS/native/library/Lua code. No worlddb, player state, credentials or deployment globals are used. There is no network, admission/execution, scheduler, heartbeat, or pool connection.

## Reproduction

From an integrated repository root using .NET 8:

```sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
dotnet build tests/GsFoundation.NpcChild1388/GsFoundation.NpcChild1388.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1 --verbosity quiet
dotnet runtime/gs-foundation/npc-child-1388/bin/tests/Release/net8.0/GsFoundation.NpcChild1388.Tests.dll
python3 tools/gs_npc_child_1388/verify_elf.py
python3 tests/GsFoundation.NpcChild1388/test_elf_verifier.py
```

Isolated staging sets `-p:GsFoundationDependenciesRoot="$PUBLISHED_REPO/server/GS"` for the managed build, `GS_NETWORK_VERIFIER="$PUBLISHED_REPO/tools/gs_network/verify_elf.py"` for the verifier, and `GS_DEPENDENCY_ROOT="$PUBLISHED_REPO"` for the static tests. The unchanged `tests/GsFoundation.ActorCommands` project is the FIFO regression. Generated files stay under `runtime`, outside the server source glob.
