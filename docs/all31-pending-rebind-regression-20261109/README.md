# Pending attack snapshot rebind regression

Test-only follow-up. No production code changed. No 701, original script/ELF,
chase/return implementation or previously denied source publication is involved.

The fixture compiles the CURRENT actual NewAll31CombatClientState and unchanged
NewConfiguredBasicAttackSelection sources. Registry implementation comes from the
already built, read-only Jianxia2.Client.dll; protocol types come from its matching
Jianxia2.Shared.dll. Both DLLs, actual state/selector/map-registry source and original
registry data are SHA256-pinned in inputs.json. References use Private=false and a
bounded assembly resolver for that verified directory, so no dependency DLL is copied.
CS0436 is suppressed solely because compiled current state/selector types intentionally
supersede same-named old types in the registry dependency assembly.

The original fixed registry validates normally and supplies map36's930 real target IDs,
30 pages and actual respawn eligibility. Snapshot envelopes, authenticated scopes,
initial roster and HP values are deliberately synthetic test inputs. This does not
claim a real Host authorized generation2, a live server roundtrip, full Main execution,
or validation of the whole client assembly. No production API or check is bypassed.

## Missing composition now covered

Previously reviewed tools/All31Client/tests and the ordinary-training-damage health
bridge covered ordered paging, normal map retirement and individual health/receipt
faults, but not this combined transition:

- Publish the complete initial map, issue an actual state attack, accept its Committed
  result, and receive only the first of30 health pages. Old published HP must remain
  and no second attack may issue while waiting.
- Bind a new connection owner, with both unchanged and changed map-epoch variants.
  Pending receipt and partial pages retire; current selection clears. Reversed old
  owner residual pages and stale result packets must not mutate the new waiting owner.
- Deliver page1 before page0 for the NEW owner. The actual validator rejects and
  retires the state; a subsequent page0 cannot revive it without explicit Bind.
- After explicit Bind, publish all30 pages for the SAME entity ID with a new lifetime.
  New HP is ready only after complete publication. Previous target selection stays
  cleared. A newly issued explicit attack uses generation2 and a monotonic request
  sequence. A prior result cannot finish it, nor can late old-owner pages displace it.

304 assertions passed. No independent production defect was established, so no
speculative repair was added.

## Execution and resource limits

The first command compiled successfully but dotnet run forwarded -m:1 to the program,
whose strict two-argument contract rejected it before any state assertion. This is not
a production failure or a passed first run. The failed guard result is preserved.

One corrected invocation used the already compiled DLL with exactly two arguments.
It passed under the unchanged shared runtime.lock and120s/1024MiB-group/768MiB-process
guard in0.75seconds, peak81992KiB. No guard bypass or higher budget was used. Total
measured disk increment434176bytes stays below1MiB; free after2457755648bytes exceeds
2GiB. Actual build output contains only the small Regression executable/DLL/PDB and
runtime metadata, not copied Client/Shared assemblies.

This test/evidence commit remains local. It is outside the previously approved exact
fb8eb6698 publication endpoint and is not pushed through another path or destination.
