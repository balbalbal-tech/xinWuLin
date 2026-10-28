# Standalone recovered ActiveAttack2 decision core (.NET 8)

This folder can be copied and built by itself. **It contains recovered decision
control flow, not a production game AI, an original GS executable, or a complete
replacement for GS.** No original binary, Lua, game data, engine, server, network
service or package dependency is required to build/run the pure tests.

## Build and run

Prerequisite: an installed **.NET 8 SDK**. Open a terminal in this copied folder:

```text
dotnet build tests/TraceCheck.csproj -c Release
dotnet run --project tests/TraceCheck.csproj -c Release --no-build --no-restore
```

These relative-path commands work as project commands on Windows, macOS and
Linux; the actual packaged verification was on Linux with SDK 8.0.415, not a
Windows runtime test. The output is one JSON object with:

```json
{"status":"PASS","scenarios":75,"checks":121,"strictNativeCalls":581}
```

The real output also includes all scenario names. The unchanged expected full
JSON is `tests/expected-result.json`. `dotnet build -c Release` at this folder's
root builds just the library. Build/run write only their normal local `bin/obj`
outputs; use a writable copy rather than a frozen evidence directory.

`global.json` accepts .NET8 feature-band SDK updates but does not download an SDK.
`NuGet.Config` clears all package sources, and each project explicitly selects it.
There are no PackageReference items. Framework packs come from the installed SDK.
Do not add a fake native adapter merely to make the library appear playable.

## What's included, byte-for-byte

The four library Compile inputs are unchanged from the verified Phase10 source:

| File | Responsibility |
|---|---|
| `src/ActiveAttack2Core.cs` | Ten recovered scheduling/decision methods |
| `src/NativeBoundaries.cs` | Actor/holder images, record values and36 mandatory native methods |
| `src/RecoveredAiScalarLeaves.cs` | Previously verified wrap32/timer/range arithmetic |
| `src/RecoveredAiCategoryLeaves.cs` | Previously verified category/wander arithmetic |

`tests/Program.cs` and `tests/ScriptedNative.cs` are the unchanged original75-case
pure suite. The fake accepts only exactly queued calls/results and fails on an
unplanned call, wrong order or unconsumed expectation. Its actor images and
callback values are hypothetical fixtures, not original runtime observations.

**The fake is not compiled into the library.** Both new project files use explicit
Compile whitelists. They set ImportDirectoryBuildProps/Targets/PackagesProps=false
**before** explicitly importing SDK props, so surrounding repository
Directory.Build.props/targets or Directory.Packages.props are not inherited.
This is build isolation, not a security sandbox against arbitrary CLI/MSBuild
overrides. Verification also places failing ancestor imports and unlisted C#
files around a copied folder and confirms they are not imported/compiled.

## Exact recovered scope

Only the **unchanged registry3 KActiveAttack2AI constructor/vtable image** is
specialized: tokens20=49,30=59,50=79,80=c9,A0=c1,B0=a1,C0=e1 and zero adjustors;
members60/70/90 are zero. It is not a generic mutable-policy interpreter, passive
AI, Escape9 execution, SMAI, or graph/script system. Constructor bytes are
evidence for that precondition, not a native object factory implemented here.

| Method | Original half-open FDE |
|---|---|
| Schedule58B392 |58b392..58b442|
| TickE09052 |e09052..e09b42|
| ResolveExistingTargetE0B0FA |e0b0fa..e0b1e7|
| ProactiveIndexE0A656 |e0a656..e0a6d9|
| TryAttackThenApproachE0B1E8 |e0b1e8..e0b279|
| SelectFourSlots58B442 |58b442..58b5d1|
| SelectAndRequestE09E1C |e09e1c..e0a2dd|
| ApproachOrEscapeE0B4D0 |e0b4d0..e0b727|
| IdleWanderE0AA56 |e0aa56..e0ab19|
| RandomSquare6412B4 |6412b4..641352|

Important original behavior is intentionally retained:

- Switching holder current AI does not replace the saved original receiver during
  the current invocation; subsequent dispatch observes the new holder pointer.
- Repeated pool/target/attribute/clock reads remain distinct. The selected weight
  is captured before each rand call; draws are not conventional cumulative weights.
- A rejected final search winner is not replaced by a runner-up. Rejected
  acquisition does not fall back to idle. Escape9 is not a return-home command.
- Null skill/type rejection can return1 and reset tick stamps without a cast.
  Skill-setting/registration/request results are deliberately ignored at the
  original call sites. A request is not proof of execution, arrival or damage.
- Arithmetic wraps where the original instructions wrap; strict/equality timer,
  distance and rectangle boundaries are not normalized into new gameplay rules.

## The36 external dependencies are still unimplemented

`native-boundary-map.json` is the unchanged complete per-method list of original
addresses, operands and exact missing evidence/adapter obligations. No method
has a default implementation. Groups include:

- global/frame and virtual dispatch; actual actor/holder identity and lifetime;
- baseline/current-strategy ownership; UID/region/pool and signed image getters;
- recursive attributes/flags and inner proactive region/relation search;
- world position/distance/approach geometry and current skill state/range;
- two distinct original-compatible RNG state families;
- command acceptance/execution, skill lookup/virtual properties/registration;
- boss override/ref state/text callbacks.

Incoming event/threat population, real factory ownership, full inner search,
navigation/skill effects, native timing and live network/Unity integration are
not supplied. No GS701→Unity11971, NPC199→2006–2009, or AI32→567–570 mapping is
claimed. Same-source-commit provenance does not establish a live data/build join.

Safe-model premises include valid storage/lifetimes, the fixed original receiver
image, native-compatible numeric representations/RNGs, and a NUL terminator
within the64-byte boss text buffer. The managed result APIs do not emulate
arbitrary nullable/aliased native output pointers: ordinary pinned selector
outputs are nonnull and RandomSquare outputs distinct. Native invalid-memory,
unterminated-buffer and exceptional FP behavior is not reproduced. The separate
Phase11 audit and Phase12 gap tests retain those limits; they are not required
to build this small folder and are not merged into its original75-case suite.

## Provenance and verification

`source-map.json` maps every unchanged copied file to its source path and SHA256,
and lists the original FDE hashes. `manifest.json` records every shipped file's
bytes/hash and distinguishes exact source copies from new packaging-only files.
`verification-result.json` records the isolated build, whitelist/import checks,
pure result comparison and unchanged prior-evidence hashes. No prior reports
must be materialized to build this directory; their paths are provenance only.

Original GS: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`, blob
`dc8bf07d56e203fba4999f2c08d2f87ad8c903cc`; derived ELF SHA256
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
No ELF, original full table, credential or runtime save is shipped.

The passing75-case result is an execution of **self-written pure recovery code
with injected boundaries**, never original GS/Lua execution or a formal
equivalence proof. This packaging changes no recovered source semantics and
does not connect the module to production.
