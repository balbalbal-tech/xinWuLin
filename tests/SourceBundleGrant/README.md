# SourceBundleGrant isolated integration candidate

This console integration test verifies the NEW raw-four source-item grant capability for original GS prize253, `2,96,1,1`, named `新手上衣包`. It does not activate original tasks264–267, open a bundle, execute an original binary or native script, add item-use/drop behavior, expand quantity, start a listener, or touch an existing player save.

The test creates a fresh output directory, copies the pinned task resource closure there, and writes an explicitly classified NEW `task-content-overrides.json`. NEW tasks250 and251 are based on the original261 main-row shape, use its NPC pair, acceptance action241, reserves and terminal flags, and configure finish actions243&253. Accept/finish prerequisites are empty only in this isolated NEW configuration. No shipping main-row override is installed.

## Genuine producer and replay

A real `BusinessStore.CreateAdventurePlayer` produces the fresh character. The only successful task-history producer is `StarterStoryService.Accept` / `Finish`. The only position setup uses the existing metric commit path. No completion bit, successful grant receipt, or inventory item is fabricated to establish success.

The suite checks:

- The exact pre-change policy fixture recomputes historical policy284802d3… and catalogc4bf4ba1… under the new binary, with the same task source rows, runtime modes and bindings. The changed identity is therefore causally attributed to the new source capability policy, not accepted by copying an observed hash.
- Shipping enabled task set remains exactly261,262,263; original264–267 stay fail-closed.
- Original whole-table identity and physical row5597 of `settings/item/other.txt`; the existing empty physical line7849 is skipped without renumbering later rows.
- The two parsed NEW tasks share original prize253 but produce different singleton instances, exact raw-four receipts, expected EXP20, ordered accept/finish history, and the ordinary shared allocator.
- A fault injected before durable replace for each task finish leaves memory and disk byte-identical, then a normal retry succeeds exactly once.
- Grant-only capability and bag projections have `CanEquip=false`, `CanUse=false`, and no combat stats. The actual equipment service rejects both items without mutation.
- Cold reopen retains the genuine history and inventory. Hot and cold duplicate finish attempts are denied without mutation.
- Independent corrupt-save cases reject altered raw arguments, padded raw11, count, source receipt, action/task identity, old policy/catalog identities, missing receipt, and forced equipment location. Rejection never rewrites the supplied corrupt save.
- Action parser, trusted-policy parser and wire binding reject malformed counts, truncated/padded arguments, noncanonical numbers, and unsupported shapes. Original raw11 equipment remains admitted.

Negative tests deliberately corrupt clones only after the genuine successful producer history exists. They are never substitutes for an accept/finish success fixture.

## Build and run

From repository root, with .NET8 available:

```sh
dotnet build tests/SourceBundleGrant/SourceBundleGrant.csproj -m:1 /p:UseSharedCompilation=false
dotnet tests/SourceBundleGrant/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll "$PWD" "$PWD/tests/SourceBundleGrant/run-fresh"
```

The output directory must not already exist. The project reference is relative to the test directory: `../../server-business/Online/Jianxia2.BusinessHost.csproj`.

When the host and its dependencies were just built serially in the same checkout, `/p:BuildProjectReferences=false` may be added to the test build to avoid a second production build. All referenced output resources must still be copied; in particular the pinned `other.txt` is linked from the existing CityTour source resource by the host project.

`result.json` reports transaction behavior, source/capability, parser, source-document and PDB-GUID verification separately. `symbols.json` verifies the PE/PDB GUID and every SHA256 source document for the host, shared contract and test assembly. Source/PDB checks are not counted as behavior checks.
