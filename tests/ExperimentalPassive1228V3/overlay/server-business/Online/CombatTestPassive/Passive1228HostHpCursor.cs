using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTestItems;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// This cursor is called INSIDE the original combat ledger replay. It reads the
// separately captured Host source stream, never a PassiveEntry or ActualHeal.
// Original RNG/damage/potion validation brackets every command in Before/After.
// The final result is inaccessible until the original ledger has also completed.
internal sealed class Passive1228HostHpCursor
{
    private readonly StoredPassive1228HostSourceLedger source;
    private readonly StoredCombatTestPlayer test;
    private readonly Passive1228HostNavigationReplay navigation;
    private readonly StoredAdventurePlayer inventoryPlayer;
    private readonly string finalInventorySha;
    private readonly List<PassiveProposal> proposals=[];
    private readonly List<Passive1228SourceFact> facts=[];
    private PassiveState state;
    private Passive1228HostCanonical host;
    private int next;
    private Passive1228HostSourceRecord? pending;
    private bool initialJoined, allSourcesConsumed, originalLedgerComplete;
    internal Passive1228HostHpCursor(StoredPassive1228HostSourceLedger raw,StoredCombatTestPlayer actual,StoredAdventurePlayer player,AdventureMapCatalog maps)
    {
        source=Passive1228HostSourceLedger.ReadBounded(Passive1228HostSourceLedger.Encode(raw));
        inventoryPlayer=JsonSerializer.Deserialize<StoredAdventurePlayer>(JsonSerializer.SerializeToUtf8Bytes(player,BusinessStore.Json),BusinessStore.Json)!;
        finalInventorySha=Passive1228HostSourceLedger.Digest(player.Inventory);
        inventoryPlayer.Inventory=JsonSerializer.Deserialize<StoredAdventureInventory>(JsonSerializer.SerializeToUtf8Bytes(source.InitialInventory,BusinessStore.Json),BusinessStore.Json)!;
        CombatTestItemPolicy.ValidatePlayer(inventoryPlayer,actual,source.Initial.Context.Level);
        Need(CombatTestItemPolicy.EquippedStats(inventoryPlayer).WeaponType==source.Initial.Context.WeaponType,"initial_equipment_source");
        test=actual;host=source.Initial;navigation=new(maps,host);state=SelectedPassive1228.Begin(host.Context,source.InitialAcceptedFrame);
        Need(host.Context.CombatReceiptCount is >0 && host.Context.CombatReceiptCount<=test.Receipts.Count,"anchor_receipts");
    }
    internal int BeforeReceipt(long ordinal,int hp,int maxHp,int map)
    {
        Need(!allSourcesConsumed&&pending is null,"cursor_order");
        if(ordinal<=source.Initial.Context.CombatReceiptCount)return hp;
        Need(initialJoined,"initial_receipt_not_joined");
        Need(hp==host.Context.Hp&&maxHp==host.Context.MaxHp&&map==host.Context.Map,"original_hp_interval_start");
        ConsumeNonCommands();
        Need(next<source.Records.Count,"missing_command_source");
        var r=source.Records[next];var q=r.Command;
        Need(r.Kind==Passive1228HostSourceKind.CombatCommand&&q is not null&&q.ReceiptIndex==ordinal,"command_source_order");
        Need(ordinal>0&&ordinal<=test.Receipts.Count,"command_receipt_index");var receipt=test.Receipts[checked((int)ordinal-1)];
        Need(q.OperationId==receipt.OperationId&&q.Action==receipt.Action&&
            q.ReceiptSha256==Passive1228HostSourceLedger.Digest(receipt)&&
            r.Before.Context.CombatReceiptCount==ordinal-1&&r.After.Context.CombatReceiptCount==ordinal&&
            r.After.Context.ActorRevision==receipt.ActorRevision&&r.After.Context.PlayerRevision==receipt.PlayerRevision,
            "actual_receipt_join");
        Need(q.Action is "cast-skill" or "travel-out" or "travel-return" or "equip" or "unequip","command_source_not_implemented");
        var intent=q.Intent;
        Need(intent.Action==q.Action&&intent.OperationId==q.OperationId&&intent.Generation==test.Generation&&
            intent.ExpectedActorRevision==r.Before.Context.ActorRevision&&intent.ExpectedPlayerRevision==r.Before.Context.PlayerRevision&&
            intent.ExpectedActorRevision==receipt.ActorRevision-1&&intent.ExpectedPlayerRevision==receipt.PlayerRevision-1&&
            intent.ExpectedTestRevision==receipt.TestRevision-1&&AdventureInitialPolicy.Digest(JsonSerializer.Serialize(intent,BusinessStore.Json))==receipt.IntentSha256,
            "actual_intent_join");
        var resolution=test.Combat?.Resolutions.SingleOrDefault(x=>x.Intent.OperationId==receipt.OperationId);
        if(q.Action is "equip" or "unequip")
        {
            Need(intent.EquipmentSlot==2&&resolution is null&&q.ResolutionSha256 is null&&q.ItemChangeSha256 is not null,"item_source_join");
            var beforeInventory=JsonSerializer.Deserialize<StoredAdventureInventory>(JsonSerializer.SerializeToUtf8Bytes(inventoryPlayer.Inventory,BusinessStore.Json),BusinessStore.Json)!;
            Need(CombatTestItemPolicy.ReplayEquipment(inventoryPlayer.Inventory,state.Context.Level,state.Context.Hp,intent) is null,"original_item_replay_rejected");
            Need(q.ItemChangeSha256==Passive1228HostSourceLedger.Digest(new{Before=beforeInventory,After=inventoryPlayer.Inventory}),"original_item_delta_mismatch");
        }
        else
        {
            Need(resolution is not null&&q.ResolutionSha256==Passive1228HostSourceLedger.Digest(resolution)&&q.ItemChangeSha256 is null&&
                Passive1228HostSourceLedger.Digest(resolution.Intent)==Passive1228HostSourceLedger.Digest(intent)&&
                resolution.Equipment.OrderBy(x=>x.Key).SequenceEqual(inventoryPlayer.Inventory.Equipment.OrderBy(x=>x.Key)),"actual_resolution_join");
        }
        Need(r.Before.Context.WeaponType==state.Context.WeaponType&&r.After.Context.WeaponType==CombatTestItemPolicy.EquippedStats(inventoryPlayer).WeaponType,
            "actual_equipment_context");
        Need(r.Before==host&&(r.Before.Context==state.Context||state.Retired&&q.Action=="travel-return")&&maxHp==state.Context.MaxHp&&map==state.Context.Map,
            "command_before_context");
        // The previous original command's hp is the start of the source interval;
        // each clock step was independently recomputed by ConsumeNonCommands.
        pending=r;
        return state.Context.Hp;
    }
    internal void AfterReceipt(long ordinal,int hp,int maxHp,int map)
    {
        if(ordinal<source.Initial.Context.CombatReceiptCount)return;
        if(ordinal==source.Initial.Context.CombatReceiptCount)
        {
            Need(!initialJoined&&hp==host.Context.Hp&&maxHp==host.Context.MaxHp&&map==host.Context.Map,"initial_original_hp_join");
            initialJoined=true;return;
        }
        var r=pending;Need(r is not null&&r.Command!.ReceiptIndex==ordinal,"pending_command");
        Need(hp==r.After.Context.Hp&&maxHp==r.After.Context.MaxHp&&map==r.After.Context.Map,"original_command_hp_after");
        PassiveBoundaryKind kind=r.Command!.Action switch
        {"cast-skill"=>PassiveBoundaryKind.Cast,"travel-out"=>PassiveBoundaryKind.TravelOut,"travel-return"=>PassiveBoundaryKind.TravelReturn,"equip"=>PassiveBoundaryKind.Equip,"unequip"=>PassiveBoundaryKind.Unequip,_=>throw new InvalidDataException("passive1228_hp_command_kind")};
        AddBoundary(r,kind);pending=null;next++;
    }
    internal int FinishHp(int hp,int maxHp,int map)
    {
        Need(initialJoined&&pending is null&&!allSourcesConsumed,"finish_order");
        Need(hp==host.Context.Hp&&maxHp==host.Context.MaxHp&&map==host.Context.Map,"tail_original_hp_start");
        ConsumeNonCommands();Need(next==source.Records.Count,"unconsumed_command_source");
        Need(Passive1228HostSourceLedger.Digest(inventoryPlayer.Inventory)==finalInventorySha,"final_original_inventory_join");
        allSourcesConsumed=true;return state.Context.Hp;
    }
    internal void OriginalLedgerCompleted()
    {Need(allSourcesConsumed&&pending is null&&!originalLedgerComplete,"original_ledger_completion_order");originalLedgerComplete=true;}
    internal (PassiveState State,StoredPassive1228AuthorityWindow Window,IReadOnlyList<PassiveProposal> Proposals) ReadVerifiedProjection()
    {
        Need(originalLedgerComplete,"original_combat_ledger_not_completed");
        var last=source.Records.Count==0?null:source.Records[^1];
        var window=new StoredPassive1228AuthorityWindow(Passive1228AuthorityWindow.SchemaVersion,
            CombatTestPassive1228Journal.WorldPolicy,SelectedPassive1228.PolicyId,SelectedPassive1228.SourceLuaSha256,
            CombatTestPassive1228Journal.CatalogSha256,source.WindowId,
            new(source.InitialCommitRevision,source.InitialAcceptedFrame,0,source.Initial.Context,source.Initial),
            new(last?.CommitRevision??source.InitialCommitRevision,last?.AcceptedFrame??source.InitialAcceptedFrame,
                source.Records.Count,state.Context,host),facts);
        Need(state.Sequence<SelectedPassive1228.NormalEntryLimit||!host.Movement.Moving,"capacity_saved_route_must_be_stopped");
        Passive1228AuthorityWindow.Validate(window);
        return(state,window,proposals.AsReadOnly());
    }
    private void ConsumeNonCommands()
    {
        while(next<source.Records.Count&&source.Records[next].Kind!=Passive1228HostSourceKind.CombatCommand)
        {
            var r=source.Records[next];Need(r.Before==host,"source_host_before");
            switch(r.Kind)
            {
                case Passive1228HostSourceKind.AcceptedClock:
                    Need(r.Before.Context==state.Context&&!state.Retired&&state.Context.Online,"clock_owner");
                    while(SelectedPassive1228.NextTickFrame(state)<=r.AcceptedFrame)
                    {var p=SelectedPassive1228.Tick(state,state.Context.Owner,state.Context.MapEpoch,SelectedPassive1228.NextTickFrame(state));Add(p);}
                    Need(r.After.Context==state.Context&&r.Before.AuthenticationSession==r.After.AuthenticationSession&&
                        r.Before.Movement==r.After.Movement,"clock_actual_canonical");
                    facts.Add(new(Reference(r,"accepted-clock"),Passive1228SourceFactKind.ClockCheckpoint,null,null,null,null,null,null));
                    break;
                case Passive1228HostSourceKind.NpcSelection:
                    Need(r.Before.Context==state.Context&&r.Npc is not null,"selection_source");
                    var before=state.Context;Add(SelectedPassive1228.Select(state,state.Context.Owner,state.Context.MapEpoch,r.Npc.Selection,r.AcceptedFrame));
                    Need(r.After.Context==state.Context,"selection_actual_canonical");
                    facts.Add(new(Reference(r,"npc-select"),Passive1228SourceFactKind.Selection,r.Npc.Selection,null,before,state.Context,r.Before,r.After));
                    break;
                case Passive1228HostSourceKind.CapacityStop:
                    Need(state.Sequence==SelectedPassive1228.NormalEntryLimit-1&&r.AcceptedFrame<SelectedPassive1228.NextTickFrame(state),
                        "capacity_stop_budget_before_due");
                    navigation.Apply(r);AddBoundary(r,PassiveBoundaryKind.Move);break;
                case Passive1228HostSourceKind.MovementAdmission:
                case Passive1228HostSourceKind.MovementCheckpoint:
                case Passive1228HostSourceKind.MovementRouteCompletion:
                    navigation.Apply(r);AddBoundary(r,PassiveBoundaryKind.Move);break;
                case Passive1228HostSourceKind.Lifecycle:
                    Need(r.Lifecycle is not null,"lifecycle_source");AddBoundary(r,r.Lifecycle.Kind);break;
                default:throw new InvalidDataException("passive1228_hp_unknown_source_kind");
            }
            host=r.After;next++;
        }
    }
    private void AddBoundary(Passive1228HostSourceRecord r,PassiveBoundaryKind kind)
    {
        var before=state.Context;bool hostOnly=state.Retired&&kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire;
        if(!hostOnly&&!(state.Retired&&kind==PassiveBoundaryKind.TravelReturn))Need(r.Before.Context==before,"boundary_canonical_before");
        var p=SelectedPassive1228.ObserveBoundary(state,state.Context.Owner,state.Context.MapEpoch,new(kind,before,r.After.Context),r.AcceptedFrame);
        Add(p);Need(hostOnly?p.Replay:state.Context==r.After.Context,"boundary_actual_canonical");
        facts.Add(new(Reference(r,kind==PassiveBoundaryKind.Move?"saved-movement":kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire?"lifecycle":"combat-test-command"),
            hostOnly?Passive1228SourceFactKind.HostOnlyLifecycle:Passive1228SourceFactKind.Boundary,null,kind,before,state.Context,r.Before,r.After));
        if(kind!=PassiveBoundaryKind.Move)navigation.Observe(r);
        host=r.After;
    }
    private void Add(PassiveProposal p){proposals.Add(p);state=p.State;}
    private static Passive1228SourceReference Reference(Passive1228HostSourceRecord r,string domain)=>
        new(r.Ordinal,r.CommitRevision,r.AcceptedFrame,domain,r.SourceId,Passive1228HostSourceLedger.Digest(r));
    private static void Need([DoesNotReturnIf(false)]bool okay,string code)
    {if(!okay)throw new InvalidDataException("passive1228_hp_"+code);}
}
