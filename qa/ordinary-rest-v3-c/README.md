# NEW ordinary-root explicit rest: opt-in C integration

This is a new bounded rule, not recovered original regeneration: a stationary,
alive, non-combat ordinary character may explicitly rest for10 seconds to gain
up to20 stamina, capped at100. At most64 rest attempts are recorded per fresh
character. Crafting remains two exact source-backed singleton recipes. There is
no medicine/healing, stacking, payment, cross-root authority or save migration.

The server defaults off. Existing v2 characters retain their original policy;
only a new, explicitly opted-in character with the paired durable creation
manifest gains v3. Creating that character uses new opcode2417, not optional
fields on legacy2002; an older server cannot silently create a legacy character.
The actual catalog must offer the exact identity and the user must check NEW.
OrdinaryCrafting2410/2413/2414 remain read/reply/change; Rest2415/2416 are explicit
start/cancel in the same existing client request lane.

## Existing entry points only
No-argument root server.bat/client.bat retain their Configured launcher command.
The first argument `ordinary` dispatches to the existing Run-Business scripts:

```
server.bat ordinary -Maps "D:\maps" -NativeLibrary "D:\native\business_lua.dll" -SaveDirectory "D:\saves\new-rest" -EnableOrdinaryRest
client.bat ordinary -Godot "D:\Godot\Godot_v4.6.3-stable_mono_win64.exe"
```

Paths are examples, not an assertion that resources exist. The new save folder
must not exist; subsequent launches require -Resume and the same Rest mode.
Existing markers are not rewritten or relabeled; partial failures are retained.
Ordinary dispatch cannot mix CombatTest/MobileBootstrap. Configured/Travel/Hit
entry behavior is not changed. These command lines were not executed here.

## Verification and exact limits

- Actual Shared275 and Online902 C# input graphs compiled successfully. These
  counts include auxiliary assembly/usings/linked inputs, not feature counts.
- Actual Client1605-input graph with official Godot API/generator compiled0 on
  retry. First attempt failed only with2516 CS0016 generator-output-directory
  errors. The retry created isolated generator directories without source edits.
- Original Shared/Online inputs use fixed external API assemblies; this was not
  a complete dependency/solution rebuild. Existing CS0649 and CS9236 diagnostics
  are retained, not promoted to clean warning-as-error acceptance.
- After those full graph compiles, only two final production files differ:
  OrdinaryCraftingService.Rest.cs has one comment correction; exact reverse
  replacement reproduces its compiled SHA. OrdinaryRestCreationAttempt.cs only
  adds strict rejection shape (zero character ID, null marker, not replay) and
  requires empty success code. Exact reverse replacement reproduces its compiled
  SHA. The final complete Attempt source was then independently compiled and run
  in the pure checks against the exact new Shared assembly. Do not describe this
  as a second complete Client build of the final predicates.
- Final pure compile/run0 covers both immutable attempt models, exact settlement,
  contradictory creation reply rejection, owner/nonce retirement, rest preview
  admission,10-second credit/cap and unknown-result barriers. No server persistence
  routine runs in this harness. Pure source files are included for reuse.
- Launcher checks are static: default Configured command bytes, raw %* forwarding,
  restricted ordinary mode and exclusive marker source checks. Windows parsing,
  PowerShell launch, real file races and crash recovery were not executed.

No real Store/Main/Auth/GS/host, native Godot, UI input or save-fault acceptance
was run. The rest sidebar geometry remains native-unverified. Final source review
found no remaining specific blocker in the reviewed creation/unknown/save chain;
that is not proof of real disk transactions or gameplay operation.

Client unknown barriers are in-memory and preserve exact requests across panel
and connection retirement within the process, not a persistent cross-process
retry journal. Server exact ID/hash receipts remain authoritative. A weak reply
never proves absence of a durable operation. New creation has a separate2417
opcode and no automatic2002 downgrade. New Rest mutations time out to explicit
same-request retry; old crafting automatic retry behavior is unchanged.

This package contains production sources, three small pure-check source files,
this explanation and compact actual results. It contains no SDK, application
binary, copied reference graph or duplicate source snapshots.
