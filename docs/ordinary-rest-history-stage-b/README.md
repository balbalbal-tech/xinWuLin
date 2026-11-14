# Ordinary rest: internal history/service stage B

**Not enabled and not yet a player-usable rest feature.** Both Stage A `not_enabled` guards remain in the actual creation service/store. No rest opcode, public creation offer, or UI action is enabled here. Existing v2 characters, including those who have never crafted, are not migrated or silently adopted.

## Production scope

15 source files integrate an explicitly NEW same-root rest proposal into ordinary crafting history and its consumers. A future exactly paired fresh-creation marker selects v3. Old v2 keeps its null-rest branch and original stamina calculation. Rest is NEW10 seconds, up to20 stamina, cap100 and a bounded64-entry ledger; this is not an interpretation of original timing/recovery units. The original strength/energy recovery fields do not establish the algorithm used here.

The service derives observations from admitted owner/session, character generation, position, activity, revisions and server clocks. Start/cancel operation IDs and full request hashes are distinct from crafting IDs. Craft/rest are mutually exclusive. Completion or interruption derives from the exact stored pending record. Inventory/crafting stamina, rest receipt and revisions remain in one proposal; durable commit precedes publication. Unknown handoff outcomes fail closed. Existing v2 crafting error behavior is not changed.

Resource validation replays real crafting debits/refunds together with rest credits, preserving raw rest-list ordering and same-epoch monotonic terminal bounds. A non-final pending record is rejected rather than hidden by sorting. Second-lesson/rabbit history consumers preserve creation identity and rest prefixes/revision events. Storage, headgear, task283/task293 and faction travel retain their original authority while recognizing rest pending state.

The terminal reservation compares a maximal record at the actual persisted nesting depth, not an isolated record. Two existing positive Int64 revision tokens require at most19+19 bytes, and stamina0..100 at most3;64 conservatively exceeds that41-byte total. The synthetic wide-record serialization checks establish this bound, **not** a demonstrated legal-transaction overflow or a running-store exploit.

## Evidence and limits

Final checks exercise17 nonempty pure assertions using the actual resource adapter, model, ledger, DTOs and JSON requirements. The supplied `Checks.Outer.cs` has declarative outer domain placeholders and a matching serializer-options subset; it does not execute the real Store. Its duplicate System.IO import warning is retained. No claimed full-root authentication or persistence test is inferred from these fixtures.

The separate compile-only graph used all896 actual Online source files in the specified base+B+published Patrol composition, plus actual OriginalManaBatch, implicit usings and assembly metadata. It covers all changed B services and history consumers without replacing them with facades. Shared was independently compiled from271 baseline project sources plus implicit usings/metadata, with real `Jianxia2.Shared` assembly identity/version.59 older external API DLLs are fixed references, not newly rebuilt source proof. Embedded resources and content-copy steps are outside this type check. Output was never loaded or run.

The initial full Host attempt used an inherited library target and correctly failed on real top-level Program.cs (`CS8805`). The retry retained Program.cs and used the actual executable target and checked arithmetic. This was a compiler-setting correction, not a production-source fix. Existing `CS0649` warning and `CS9236` info remain. The project normally treats warnings as errors; this explicit type check is not that project acceptance or a full solution build.

Older narrow-graph diagnostics and the earlier uncovered ordering/reservation cases were retained locally; final evidence is summarized in `verification.json`. SDKs, DLLs, bulk source copies and repeated log snapshots are intentionally absent from this package.

## Pure-check source inputs

Compile the two supplied check files separately with .NET8 references and these real repository files (not the complete application):

- `server-business/Online/OrdinaryCrafting/OrdinaryCraftingModels.cs`
- `server-business/Online/OrdinaryCrafting/OrdinaryRestModel.cs`
- `server-business/Online/OrdinaryCrafting/OrdinaryRestLedger.cs`
- `server-business/Online/OrdinaryCrafting/OrdinaryCraftingRestHistory.cs`
- `server-business/Online/Adventure/AdventurePlayerState.cs`
- `server-business/Online/Adventure/OrdinaryRestCreationManifest.cs`
- `server-business/Online/Adventure/AdventureInitialPolicy.cs`
- `shared/OrdinaryCraftingProtocol.cs`

These deterministic checks do not require starting Store/Main/Auth. Actual clock/owner transitions, save failure/recovery, new creation, native UI and network acceptance remain unverified. A later complete wire/UI/capability stage is required before enabling the new creation intent or advertising rest as usable.
