# Root weapon extension implementation handoff (2026-10-20 UTC)

## Historical pure-proposal design, superseded operational status

This section records the first proposal, before component validation and ordinary integration. It is not the current acceptance report. See [catalog21 ordinary integration](../player-root-stick-spear/INTEGRATION_STATUS.md) for real NPC supply, wholecommit, capability and cast coverage.

Production candidate: `allskills-weapons-v3/overlay/server-business/Online/BusinessStore.MobileRootWeaponExtension.cs`.

No passing integration result was claimed at this design stage. Later component tests and real ordinary TCP acceptance are separately recorded; the proposal itself is not evidence of a successful disk transaction or network receipt.

Implemented finite pure proposal helper:
- Nullable `StoredTumoWeaponOwner.RootWeaponExtension`; original owner declaration needs `partial`.
- Exact source8/1009/GS(0,5,29)/weight50 and source9/1006/GS(0,6,97)/weight20; both durability70, magic0, separate `NewInputs` production calls.
- Immutable grant wrapper includes operation/hash, character/generation, accepted time, committed-time watermark, owner/player before-after revisions, unchanged actor revision, both complete instance snapshots and historical initial slots.
- Exact old/medicine/extension membership truth table, retained medicine4..7 holes, Next10 for any extension state.
- Full identifier helper retains cross-Guid/Serial conflicts and exhausted medicine grant rows when caller supplies them. No ToHashSet before collision validation.
- StageGrant builds an isolated inventory clone and replacement of the same owner. It does not modify input inventory or owner, persist, publish, or authorize NPC scope.
- Replay returns existing receipt without new seed creation, increased revisions, or new proposal. Caller must suppress publication on Replayed.
- Extension validation checks profile/source/rebuild/template/identity/time/revision/current source shape and immutable receipt equality. Generic AdventureCreationService validation remains required and is called by StageGrant.

## Exact method contracts for integration

`StageGrant(owner, inventory, request, completeIdentifiers, medicineGranted, heldMedicineInstances)` returns `MobileRootWeaponGrantProposal(Owner, Inventory, PlayerRevision, Receipt, Replayed)`.

`request` fields in order:
`Character, Generation, OperationId, RequestHash, AcceptedMs, CreatedMs, PlayerRevision, ActorRevision, ExpectedOwnerRevision, ExpectedPlayerRevision, CommittedTimeHighWatermark`.

The public owner must validate Root eligibility, actual NPC/menu/session/generation scope, saved state, pending weapon/medicine/support/cast exclusion, full existing state and incoming request hashes. The helper intentionally cannot infer these from metadata. Fresh creation must likewise call this only within the existing uncommitted creation proposal, not login/load/state.

Within the EXISTING prepared whole transition's stage callback, get the owner and player from `next`, call the helper, and on non-replay assign exactly:

    next.MobileTumoWeapons![id] = proposal.Owner;
    next.AdventurePlayers[id].Inventory = proposal.Inventory;
    next.AdventurePlayers[id].Revision = proposal.PlayerRevision;

Then run whole-state Validate(next) and the original whole commit/publication/recovery path. Do not save or send packet102 inside this helper; do not invent a second owner or increment actor/metric revisions unless the enclosing transaction actually owns those changes. The receipt records the accepted unchanged actor revision for this inventory-only proposal.

CommittedTimeHighWatermark must be derived by the public owner, not accepted from the client. At minimum max of creation; old core weapon grant times; MaximumAcceptedMs; every cast EndedMs/impact ResolvedMs/followup ResolvedMs; Root medicine grant/use times; Root enemy counter/death/revive times; support accepted/ended times; and any additional already-committed public NPC/action event relevant to the current scope. Persisting the accepted watermark does not independently prove the caller derived it correctly. On cold load validate the whole state and historical receipts; do not compare historical extension acceptance to later events.

## Exact public hooks (not applied)

1. `BusinessStore.MobileTumoEquipment.cs`: replace `internal sealed record StoredTumoWeaponOwner` with `internal sealed partial record StoredTumoWeaponOwner`.
2. Append to `Instances` after old Item/Glove/Staff yields:

    foreach(var item in MobileRootWeaponExtensionPolicy.Instances(owner)) yield return item;

3. In `ValidatePlayer`, preserve the existing owner version/policy checks and all three original ValidateItem calls. Replace the current `count/rootMedicine/medicineCount` membership block for dual Root only with:

    bool rootMedicine = dual && MobileRootMedicinePolicy.HasMedicine(state,id);
    if(dual)
    {
        MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(owner, inventory, rootMedicine,
            MobileRootMedicinePolicy.Items(state,id).Select(i=>i.SourceInstanceId));
        MobileRootWeaponExtensionPolicy.ValidateExtension(owner, inventory, player.CharacterGeneration,
            player.CreatedUtc.ToUnixTimeMilliseconds(), player.Revision, actor.Revision);
    }

Retain the original exact single-blade inventory checks for !dual AND reject `owner.RootWeaponExtension is not null` in that branch. Do not route 8/9 through the old `ValidateItem` index1..3 routine. Existing Bag/Equipped/View/StageSwap then consume the actual expanded Instances enumeration.

4. `BusinessStore.MobileRootMedicine.cs:ValidateInventory`: replace only the old Next8/3+held/keys<=7 membership if with:

    MobileRootWeaponExtensionPolicy.ValidateInventoryMembership(
        MobileTumoEquipmentPolicy.Find(state,id) ?? throw new InvalidDataException("root_medicine_weapon_owner"),
        inventory, true, Items(state,id).Select(i=>i.SourceInstanceId));

Retain all original per-stack remaining quantities, initial medicine slots, exhausted removal, and unique placement checks.

5. `StageSupply`, replace old precondition Next4/count3 with membership validation using actual owner, `false`, and an empty medicine list. Replace `inventory.NextInstanceId=8` with:

    inventory.NextInstanceId=MobileRootWeaponExtensionPolicy.NextInstanceId(
        MobileTumoEquipmentPolicy.Find(next,id) ?? throw new InvalidDataException("root_medicine_weapon_owner"), true);

This supports medicine after extension without moving or renumbering existing items. Keep medicine source, quantity, use receipts and Publish validation untouched.

6. Complete identity universe at each global check and StageGrant call using:

    MobileRootWeaponExtensionPolicy.CompleteIdentifiers(
        MobileWeaponSupplyPolicy.AllIdentifiers(state),
        state.MobileMetricRecords.Values.Where(m=>m.RootMedicine is not null)
            .SelectMany(m=>m.RootMedicine!.Grant.Items)
            .Select(i=>new MobileWeaponWireIdentity(i.WireGuid,i.SerialNumber)));

Medicine serial property was verified as `SerialNumber` in shared/MobileRootMedicineProtocol.cs. Include every grant row, not Items(state,id), because Items omits exhausted stacks. The first argument must still exclude medicine to avoid self-double-counting. In RootMedicine.Validate, replace its HashSet initialization with a single full CompleteIdentifiers validation and REMOVE the later per-grant allWire.Add loop; otherwise the same owner collides with itself. Keep all medicine own-shape and receipt checks. In global equipment Validate, use the same full union instead of the incomplete AllIdentifiers check. Do not silently deduplicate owner records.

## Remaining before claims of completion

- Compile the production candidate against a narrow source fixture or a controlled integration snapshot; fix any compile errors. None was compiled.
- Generate fixture source slices: exact original owner/instance/grant models plus partial modifier; exact inventory/item models; exact Resolve/NewInputs/TimeSeconds and rebuild hash; exact generic ValidateInventory; actual recovered EquipmentAttackSource.cs; actual shared weapon catalogs.
- Build only this standalone fixture using SDK `/workspace/scratch/82170c2f696a/recovered-tools/dotnet/dotnet` and `DOTNET_CLI_HOME=/tmp/indra-dotnet-home`. Existing Host DLLs alone cannot compile a partial owner extension across assemblies; either use the source fixture or a new full assembly once the parent's build lock permits. Do not duplicate types from the referenced Host assembly.
- Run the test matrix in `overlay/tests/RootWeaponInventoryExtension/README.md`.
- Public hooks need their own review/batch. Current catalog coordinator explicitly excludes these from batch2.
- Client acceptance of complete3 or complete5 catalog, runtime102 pending-request authorization, ordinary NPC explicit grant, learning/level60 domain, stick/spear attack snapshots and real TCP whole-save recovery remain outside this module. Do not claim the user's current character can receive/use these yet.

## Parent review additions after the initial handoff

The proposal now has64 passing narrow checks. The original handoff's “not compiled” status describes its initial handoff only; it is retained for provenance. Latest production candidate additionally validates this character's four medicine wire identities even when all stacks are exhausted.

The public `MobileTumoEquipmentPolicy.Definition` switch must also receive exact8/9 cases. Appending Instances alone is NOT sufficient because `StageSwap`, view and source validation call Definition:

    8 => RootExtraDefinition(id, 8),
    9 => RootExtraDefinition(id, 9),

The helper inside the SAME public policy may be:

    private static ItemDefinition RootExtraDefinition(uint id,int index)
    {
        var d=MobileRootWeaponExtensionPolicy.Definition(index);
        return new(d.Type,d.WireGuid(id),d.SourceInstanceId,d.Detail,d.Particular,
            d.Weight,d.Name,MobileRootWeaponExtensionPolicy.InitialGrant,d.Template);
    }

Do not route new items through the old ValidateItem routine with its original initial-grant assumptions. Preserve all original core validation and call ValidateExtension for the new pair.

Future ordinary source capture hook after all current admission checks:

    var owner=MobileTumoEquipmentPolicy.Find(state,id)!;
    var spec=RootWeaponCombatArithmetic.Specification(sourceSkill);
    var item=MobileRootWeaponExtensionPolicy.Instances(owner)
        .Single(i=>i.Type==spec.Type);
    // Must already prove actual Equipment[2] == spec.Instance, plus all scope.
    var snapshot=RootWeaponCombatArithmetic.CapturePreparedSource(
        sourceSkill,id,item,owner.Revision);

Cold validation must reconstruct this exact source snapshot from the owner's immutable item, not current equipment; call ValidateHistoricalSnapshot with the current reconstructed source. Selected-current-life impact uses Resolve(source,snapshot,hp,probabilitySeed,externalSeed,health,acceptedDachengGrant). Do not treat this helper as ownership proof or replace old three-weapon snapshots.

Fixed finite common registration proposal: GS116→11806, Unity item1009/source8/GS mask32, stages0/333/366/0, tail701ms; GS722→11026, item1006/source9/GS mask64, stages0/267/833/433, tail1534ms. Both sourceMP3. Admission, named resource operation, NEW cooldown and no-original-multihit disclaimer must be explicit in the public descriptor. No common file is patched by this overlay.

Public client hooks remain the exact3-or5 initial membership, type/wire mapping, slot2 versus wire10, qualification/observer417 and bounded runtime102 request receipt. Public NPC/wholeCommit integration and matching client capability are pending. Existing original187/188/193/194/195/176/197 formats are not changed or guessed.
