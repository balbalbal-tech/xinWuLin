# 5ACA52 command producer — request/queue effects, not execution success

Independent .NET 8 companion for the original **656-byte producer FDE**
`5ACA52..5ACCE2`, signed-byte queue metadata wrappers, and the small helpers it
uses. This restores bounded call/read/write control flow. It is **not** a command
consumer, movement/skill executor, damage implementation or production adapter.
No frozen core/package is modified or automatically connected.

The original validation callee `5ACCE2` remains **required**, not `true` by
default. So do the action-23 effect, skill-manager lookup and two resolved virtual
calls. No original GS, Lua or other original binary is executed or emulated.

## A rejected request can leave EAX=1

At `5ACAB1`, the validation gate is called. If it returns EAX=0, `5ACAB8 SETE AL`
sets AL=1, then `5ACABD` jumps to the rejection epilogue via `5ACCD7`. No later
instruction on that path changes EAX: **a rejected request leaves EAX=1**.
This exact instruction path is pinned in `source-map.json`.

Therefore native EAX/nonzero, or an AI caller's own return 1, must not be called
"command executed successfully." The ordinary caller at `E0B711` calls the
producer and then writes its **own** result 1 at `E0B716`, ignoring the producer's
register residue. This is pinned as a small caller slice.

The managed `Request5ACA52` is a **void side-effect projection**. That is not a
claim that DWARF or an original C++ return signature was recovered. No success
boolean, acceptance event, rollback, consumption or damage guarantee is added.

## Source and bounded coverage

Original source tree: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`,
`SO2GameSvrD` blob `dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`.
Derived ELF SHA256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
ELF64 little-endian x86-64. The ELF is not distributed.

| Native span | Bytes | Compiled projection |
|---|---:|---|
| `5ACA52..5ACCE2` | 656 | Request producer |
| `5DAA0C..5DAA8E` | 130 | Append metadata/address wrapper |
| `5DAB2A..5DAB44` | 26 | Clear count then head only |
| `5D74F8..5D758E` | 150 | Current-skill lookup wrapper |
| `4B9F08..4B9F1C` | 20 | Actor DWORD+13C index |
| `4D49B8..4D49DC` | 36 | Related-object DWORD+8720C mask predicate |
| `4B9EEE..4B9F07` | 25 | Actor DWORD+138 mask200 |
| `5CDF62..5CDF80` | 30 | Fresh global+1C to actor+18D8 |
| `4D4A8A..4D4A9E` | 20 | Fresh global+1C, unused receiver |

These are **9 newly compiled wrappers / 1,093 source bytes**, not a claim that
all arithmetic or native spans were first discovered in this phase. Prior
Phase2 already recovered queue scalar/pseudocode evidence.

Additionally, all **61 bytes** of `4D4F3C..4D4F79` equal the previously compiled
`4BB42E..4BB46B` pool lookup byte-for-byte. That identity, not a similar name,
permits reuse of the exact existing lookup under matching opaque storage
contracts. `4D4906..4D492A` action equality is also reused exactly. Including the
identity-alias source and two reused helper spans, source verification covers
**12 FDEs / 1,251 bytes / 30 conditional branches / 15 calls**, 86 critical
instructions, two caller slices totaling 22 bytes and three root relocations.

`reused-sources.json` records exact hashes/origins. No original type layout is
invented from nearest exported-symbol annotations; those misleading annotations
are removed from bounded asm. Related-object roles and flag meanings remain
opaque unless expressed directly by these instructions.

## Producer order

1. Read actor+1448; mask100000 rejects before any validation call.
2. Invoke required `5ACCE2(actor, command, p1, p2, p3, p4)`; zero rejects.
   It is not passed p5 or either byte argument. Its own 1,812-byte body is not
   expanded by this package. An arbitrary nonzero *injected* result exercises
   the caller's JZ semantics; it is not a claim about values the real callee
   actually produces.
3. Read actor+13C; load a fresh global root and `root+12A9E0` pool; perform the
   exact signed-bound pointer lookup. If a related object exists and
   `(object+8720C)&40000` is nonzero, reject unless command is 8 or 9.
4. For command2 and an observed actor+140==7, invoke the recovered current-skill
   wrapper. If nonnull, freshly resolve virtual+10 and invoke selector4. Only
   result20 proceeds. Then **freshly resolve virtual+18 before reading the
   signed byte level at actor+138A**; invoke selector66 with that level. If the
   result is negative, replace p4 from actor+1300. No gameplay type name or
   Unity skill identity is assigned to these numeric conditions.
5. Commands8/9 clear only queue count then head. Command2 separately makes a
   **fresh** action23 observation; if true, call required `5BB940` before
   allocation, ignoring its return. Its side effects are not repaired/undone if
   the queue is subsequently full.
6. Append using the exact metadata observation sequence below. Null allocation
   skips all record writes and tail stamps.
7. On a nonnull slot, write **six DWORDs in order**:
   `command,p1,p2,p3,possibly-replaced-p4,p5` at slot offsets `0,4,8,12,16,20`.
   P6/P7 are captured byte arguments in the native prologue, but never read
   again in this FDE and never written into this record.
8. Only after all six stores, test actor+138 mask200. If nonzero, freshly read
   actor+1448 and clear only bit80000. Do not reuse the initial flag value or
   add a second initial rejection check.
9. Read a fresh global root/+1C and write actor+18D8. Observe the world-set root
   at `5ACCB7` even though the following frame getter ignores its receiver.
   That getter separately reads another fresh global root/+1C, then the caller
   writes actor+18E4. Neither observation is cached into the other.

These are request-side effects only. The previously evidenced consumer/gate/pop/
dispatch chain is separate and is **not** implemented here. A queued record can
still be retained, popped, rejected or transformed later. No actual skill ID,
level, damage, network delivery or client display is certified by this producer.

## Five entries, six DWORDs, signed metadata and three count reads

Queue base is actor+144C. Five 24-byte records occupy offsets0..119. Metadata is
BYTE count at+78 and BYTE head at+79 (hex offsets120/121 decimal).

`Append5DAA0C` does this in source order:

1. Read signed count for `count>4`; if true, return null without reading head.
2. Read signed head.
3. Read signed count **again**; compute signed `(head+count)%5`, truncating
   remainder toward zero.
4. Read count **a third time**; wrap8 increment and write count.
5. Return the pure address `queue + signExtend(indexByte)*24`.

No negative-count/head guard, clamping, new ring repair, atomic reservation,
mutex or queue-empty-slot initialization is added. Valid five-entry operation
requires count0..5/head0..4 and valid backing storage. Negative/corrupt metadata
is supported only as the explicitly injected arithmetic/address projection;
it may address before the queue. This is not a valid-state gameplay guarantee
or equivalence for native faults/data races.

The exact frozen Phase2 `RecoveredCommandLeaves.AppendByteOffset` takes a
**stable snapshot**. It cannot replace this wrapper's three observations.
It is therefore compiled **only into the tests** for stable-state cross-checks,
not used as a production shortcut. For example, first count1/head1, second
count2, third count3 must choose offset72 and write count4; one snapshot of the
first count would choose offset48 and write count2. Tests also retain first4 /
second9 / third127 (accepted, increment wraps to -128) and negative offsets.
These injected observation sequences do not prove race-safe native behavior.

`Clear5DAB2A` writes count0, then head0. It does **not** erase record DWORDs.

## Current-skill wrapper, not the full current-skill subsystem

`CurrentSkill5D74F8` is a needed producer dependency, not the separate
`56D63C/56D652/56D66A` range-getter chain. It preserves up to **five fresh**
action reads comparing in order against `7,8,15,14,16`. No match returns null.
On a match it reads signed BYTE+138A **before** signed WORD+1388, then reads the
skill-manager root and calls required `6C0140(id,level,0,-1)`.

It neither validates levels itself nor supplies the manager's policy. Virtual
bindings are separately required; they are not inferred from registry numbers
or names. The producer's later virtual+18 call re-reads the signed level rather
than reusing the earlier manager-lookup argument.

## Unknown boundaries and support domain

`required-boundaries.json` enumerates **25 mandatory signatures**: 20 actual
storage/root/address observations and five unknown native boundaries:

- `Gate5ACCE2`: 1,812-byte validation callee;
- `Action23Effect5BB940`: 201-byte effect callee, return ignored;
- `Lookup6C0140`: 1,350-byte manager callee;
- actual virtual+10 and virtual+18 targets/effects.

Complete FDE hashes for the three direct unknown callees are pinned without
publishing or pretending to recover their bodies. No unknown interface has a
default implementation. The opaque queue/pool/world/skill images have no real
runtime data behind them in this package.

Ordinary domain: valid accessed storage, exact signed widths, stable pointer
identity/address forwarding, sufficient managed resources and ordinary private
by-value/local storage. No equivalence is claimed for arbitrary native callee-
stack aliases, asynchronous faults, memory races, invalid pointers, allocation
failure, arbitrary callback behavior or unbound native ABI return conventions.
Managed null exceptions in tests check only the ordered prefix, not native
signal/fault equivalence. Constructor diagnostics are not original branches.

## Reproduce in a copied standalone directory

With an existing .NET 8 SDK:

```sh
dotnet build tests/CommandCheck.csproj -c Release
dotnet run --project tests/CommandCheck.csproj -c Release --no-build
```

No original ELF, native helper, package download, engine, Host or network service
is needed for the pure tests. Projects use explicit Compile whitelists and an
empty NuGet source list. Ancestor `Directory.Build.props/targets` and
`Directory.Packages.props` imports are disabled before SDK imports. No fixed
machine path is compiled. `global.json` allows an installed .NET8 feature band.
Copy before building if retaining a frozen package: `bin/obj` are generated.
A writable `DOTNET_CLI_HOME` may be supplied if needed.

Test fake/storage/native implementations exist only in the test project and
reject every unscripted call. The library does not include them, or the snapshot
command scalar used by the test project. Scripted callee outcomes are deliberate
contract probes, not claims of reachable original runtime state or the complete
real callee behavior. No test runs original code or counts as an original game
execution.

Results: **25 producer cases + 7 current/clear cases, 260 checks, 695 strict
named-case boundary operations**. A separate **49-case stable snapshot grid**
contributes 196 of those checks and another 224 read/write/address operations.
The grid includes valid, full and signed-negative metadata projections; it is
not 49 real game queues. The named cases also cover full-queue short-circuit,
initial/gate/related rejection, command8/9 exceptions, changing metadata,
signed skill fields, distinct virtual-table reads, p4 override, effect-before-
append, six store ordering, independent frames, unused byte arguments, and an
invalid-storage managed prefix. Counts are not exhaustive equivalence claims.

An independent copied build under poisoned ancestor imports produced 0 warnings/
errors and byte-identical test JSON. `tests/build-receipt.json` records that run.

## Read-only source verification and delivery

With the separately authorized exact ELF and existing Python3/readelf/objdump:

```sh
python3 verify_source.py --elf /path/to/authorized-derived-ELF
```

The verifier reads/hash-checks/disassembles only. It verifies whole ELF SHA and
architecture, all 12 bounded FDEs and source bytes, every call/conditional branch,
critical instructions and boundary PCs, the rejected-gate EAX=1 path, pool61-byte
identity, reused file hashes, caller slices, original roots and three unexpanded
callee FDE hashes. No file is written unless `--output PATH` is explicit.

`manifest.json` maps published files to exact hashes/lengths and origins.
Original binaries, entire tables/configuration, runtime state, credentials,
build outputs, caches and machine-specific logs are not included. All 17 prior
frozen packages were checked read-only; see
`evidence/prior-freeze-integrity.json`. No production wiring or GS↔Unity mapping
is supplied. The bounded next dependency is the required validation gate,
not an assumption that requests already execute successfully.
