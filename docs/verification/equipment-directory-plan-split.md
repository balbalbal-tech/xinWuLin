# Equipment definition directory / bounded default grant plan, first slice

This slice does not expand player issuance. The default v1 selection remains byte-for-byte the existing 28 entries, weight2745, with its existing action, source statistics, level gates and grant limit32. Inventory remains64 cells, maximumWeight100000. No original GS gameplay, unidentified visual model, client pagination or arbitrary interactive multi-select is claimed.

## Runtime separation

`ConfiguredEquipmentDirectory.Current` loads an immutable directory index. It hash-checks three embedded v1 chunks, parses each through the unchanged formal `ParseSelection` (32/32/23 entries), rejects cross-chunk tuple/runtime-key collisions, and exposes a sorted immutable87-definition lookup and bounded page API. `ConfiguredCombatTestItemCatalog` verifies all chunks against the pinned six source tables before item mutations. No numeric derivation is copied.

The existing `configured-equipment.v1.json` is now explicitly the separate default grant plan referenced by resource ID and SHA in the directory index. Its28 definitions and presentation bindings must match the full directory. Its limit is still1..32. Catalog.Registry supplies this bounded plan; Policy's general definition lookup consumes the full directory, whereas grant action lookup consumes only the plan. No compatibility registry or old-hash migration is introduced. This change does not require a ledger schema change because the active grant plan and its exact identity remain unchanged.

Directory index schema1 has `authority`, `pageSize`, `chunks[]` (resource/SHA), `defaultPlan` (resource/SHA), and `presentation.newFallbackDetails`. All fields are required; unknown and duplicate JSON fields fail. Page size1..32 is independent of grant size; deployed value12 produces8 pages. Chunks are1..128, each still1..32 and <=1MiB through the existing parser. The index itself is <=1MiB. Resource references are assembly-embedded identifiers, not filesystem paths. Complete validation precedes publication of the singleton snapshot; there is no hot reload.

Presentation is explicit and separate:3 registered bindings,25 existing NEW type5/14 fallbacks,59 unproven type0/1/2 entries. The fallback configuration cannot authorize unsupported types: it can only select the two already implemented type5/14 fallbacks. Source models remain null where unproven. The59 extra logical definitions are not grant eligible. Future presentation support requires its own evidence and implementation, not adding a config integer.

Policy admission enforces plan membership plus presentation in grant, equip and persisted-item Matches/Validate. Forging old28 metadata around a logical-only definition must not put it in a usable bag. The existing full-batch capacity/weight checks and private-proposal adoption remain unchanged, including whole-request refusal rather than partial issue.

## Scope and client boundary

No client or wire leaf is changed. At pin5796748803e88989d5baa368e1bdab805bd65e6f, `client/UI/GameUi.CombatTestNpc.cs` renders every supplied Menu entry with scrolling; `client/Business/CombatTestEnvelope.cs` bounds configured equipment menu entries with MaximumSelections32 and enforces65531 payload bytes. Both were read from the pinned remote source. Current service Menu remains the28-entry default plan, so those transport bounds remain valid. The production directory page API is not connected to client UI in this slice. Real directory browsing requires a later bounded protocol/selector slice, not enlarging Menu bounds.

## Verification expectations

- Formal source scan already established2738 numeric weapon rows ->87 admitted logical entries, not2738 usable equipment.2648 unsupported-field rows,2 known-visual conflicts and1 preexisting-catalog collision stay rejected.
- Dedicated Directory tests exercise actual production lookup/plan gates, all pages, malformed configuration and source identity, cross-chunk duplicates, missing plan members, unknown fallback rejection, actual Service default28 grant, and59 forged inventory/history/equip refusals with no mutation.
- Existing Catalog, Policy and Service tests are rerun against this Host, including save/reopen, swap, high-level rejection, wrong-weapon consumption gates and full-bag atomic rejection.
- The local build starts from the independently reconstructed equipment Host closure, with affected production leaves and Host csproj pinned to5796748. It is not a complete rebuild of all concurrent feature lanes. Root cumulative-main integration must independently compile/review the combined source.
- No GS source tables, binaries, generated saves or scratch probe output belong in the publication payload. The included definition chunks contain the same canonical row evidence format as existing selections.

Final local results: Directory701, Catalog93, Policy1334, actual Service/Store1161 PASS. Host final build0 warnings/0 errors. Portable PDB checks matched Host585, Directory6, Catalog11, Policy4 and Service6 physical source documents with zero mismatches and valid PE CodeView/deterministic PDB SHA linkage. Default selection SHA remains23b8eefcc3eb7164549fbb817cb465a26c5a1b35c4d48bdc54e7edea8ef83d61.

Dedicated runner arguments: item resource root, production repository root, fresh-save parent. Existing Service arguments: fresh-save parent, production repository root, item resource root. Every Service fixture uses a newly generated directory and does not open a user save. Policy takes item resource root. Catalog takes original item resource root plus an isolated deployed item-resource directory because its negative tests temporarily mutate that deployed copy.
