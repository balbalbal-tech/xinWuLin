using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.Headgear;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.OrdinaryStorage;
// NEW finite replay. A real withdrawal establishes the first known bag cell.
// Unrecorded ordinary weapon equip/unequip is not used as a location witness.
internal static class OrdinaryBagMoveReplay
{
    private const int Unknown=-1,Consumed=-2,Equipped=-3;
    internal sealed record ConsumptionVacancy(string RequestId,long InstanceId,long PlayerAfter,long ActorAfter,int Cell);
    private sealed record Event(long Revision,string Kind,long Instance,int Cell,int Box=0,OrdinaryBagMoveCommand? Move=null,string Batch="",OrdinaryBagEmptyMoveCommand? EmptyMove=null,OrdinaryBandageUse.BandageUseReceipt? BandageUse=null,OrdinaryLoafDiscard.LoafDiscardReceipt? LoafDiscard=null);
    internal static bool Movable(StoredAdventurePlayer p,long id)
    {
        var item=p.Inventory.Items.GetValueOrDefault(id)??p.NoviceHunting?.Completions.Values.SelectMany(c=>c.Consumed).SingleOrDefault(x=>x.InstanceId==id)??HeadgearPolicy.Consumed(p,id)??OrdinaryBandageDiscardPolicy.Consumed(p,id)??OrdinaryBandageUse.OrdinaryBandageUsePolicy.Consumed(p,id)??OrdinaryLoafDiscard.OrdinaryLoafDiscardPolicy.Consumed(p,id);
        return item is not null&&item.EquipmentSlot==0&&OrdinaryStoragePolicy.Admitted(p,item);
    }
    internal static HashSet<long> Ready(StoredAdventurePlayer p)=>Replay(p,false).Where(x=>x.Value>=0).Select(x=>x.Key).ToHashSet();
    internal static void Validate(StoredAdventurePlayer p)=>Replay(p,true);
    internal static IReadOnlyList<ConsumptionVacancy> ConsumptionVacancies(StoredAdventurePlayer p)
    {
        List<ConsumptionVacancy> witnesses=[];Replay(p,false,witnesses);return witnesses.AsReadOnly();
    }
    private static Dictionary<long,int> Replay(StoredAdventurePlayer p,bool verifyCurrent,List<ConsumptionVacancy>? capturedConsumptions=null)
    {
        var ledger=p.OrdinaryStorage;if(ledger is null)return [];
        List<ConsumptionVacancy> consumptionVacancies=capturedConsumptions??[];
        List<Event> events=[];
        foreach(var t in ledger.Receipts)events.Add(new(t.ExpectedPlayerRevision+1,t.Deposit?"deposit":"withdraw",t.InstanceId,t.BagSlot,t.StorageSlot));
        foreach(var m in ledger.BagMoves?.Receipts??[])events.Add(new(m.Command.ExpectedPlayerRevision+1,"move",m.Command.SourceInstance,m.Command.SourceCell,Move:m.Command));
        foreach(var m in ledger.EmptyMoves?.Receipts??[])events.Add(new(m.Command.ExpectedPlayerRevision+1,"empty-move",m.Command.SourceInstance,m.Command.SourceCell,EmptyMove:m.Command));
        foreach(var e in p.HeadgearFocus?.Receipts??[])events.Add(new(e.PlayerRevisionAfter,e.Command.Equip?"equip":"unequip",e.Command.InstanceId,e.BagCell));
        foreach(var c in p.NoviceHunting!.Completions.Values)
            foreach(var i in c.Consumed)events.Add(new(c.Revision,"consume",i.InstanceId,-1,Batch:"novice:"+c.Task));
        if(p.HeadgearUse is{} use)events.Add(new(use.ExpectedPlayerRevision+1,"consume",use.Consumed.InstanceId,use.BagCell,Batch:"headgear-use"));
        foreach(var u in p.BandageUses?.Receipts??[])events.Add(new(u.Command.ExpectedPlayerRevision+1,"consume",u.Command.InstanceId,u.Command.BagCell,Batch:"bandage-use:"+u.RequestId,BandageUse:u));
        foreach(var d in p.BandageDiscards?.Receipts??[])events.Add(new(d.Command.ExpectedPlayerRevision+1,"consume",d.Command.InstanceId,d.Command.BagCell,Batch:"bandage-discard:"+d.RequestId));
        foreach(var d in p.LoafDiscards?.Receipts??[])events.Add(new(checked(d.Command.ExpectedPlayerRevision+1),"consume",d.Command.InstanceId,d.Command.BagCell,Batch:"loaf-discard:"+d.RequestId,LoafDiscard:d));
        Dictionary<long,int> locations=[];
        void Require(bool value,string code){if(!value)throw new InvalidDataException("bag_move_replay_"+code);}
        void Empty(int cell,long except=0)=>Require(!locations.Any(x=>x.Key!=except&&x.Value==cell),"occupied_cell");
        long previous=0;string previousKind="",previousBatch="";
        foreach(var e in events.OrderBy(x=>x.Revision))
        {
            // One real mutation per revision. A quest can consume several items atomically.
            Require(e.Revision>0&&e.Revision<=p.Revision&&(e.Revision!=previous||e.Kind=="consume"&&previousKind=="consume"&&e.Batch==previousBatch),"event_revision");
            previous=e.Revision;previousKind=e.Kind;previousBatch=e.Batch;
            Require(e.Instance>0&&(e.Kind=="consume"?e.Cell is >=-1 and <64:e.Cell is >=0 and <64)&&e.Box is >=0 and <24,"event_shape");
            bool movable=Movable(p,e.Instance);int old=locations.GetValueOrDefault(e.Instance,Unknown);
            switch(e.Kind)
            {
                case "deposit":
                    Empty(e.Cell,e.Instance);
                    if(!movable)break;
                    Require(old==Unknown||old==e.Cell,"deposit_preimage");locations[e.Instance]=-100-e.Box;break;
                case "withdraw":
                    Empty(e.Cell,e.Instance);
                    if(!movable)break;
                    Require(old==-100-e.Box,"withdraw_preimage");locations[e.Instance]=e.Cell;break;
                case "equip":
                    Empty(e.Cell,e.Instance);
                    if(old==Unknown)break;
                    Require(old==e.Cell,"equip_preimage");locations[e.Instance]=Equipped;break;
                case "unequip":
                    Empty(e.Cell,e.Instance);
                    if(old==Unknown)break; // An equip without a prior withdrawal is not a new witness.
                    Require(old==Equipped,"unequip_preimage");locations[e.Instance]=e.Cell;break;
                case "consume":
                    if(old==Unknown)break;
                    Require(old>=0&&(e.Cell<0||old==e.Cell),"consume_preimage");
                    if(e.BandageUse is{} used)
                    {
                        // A receipt's self-reported cell is not a witness without the
                        // preceding withdrawal/location replay. Unknown never reaches here.
                        Require(old==used.Command.BagCell&&e.Instance==used.Command.InstanceId&&used.Consumed.InstanceId==e.Instance,"use_vacancy_identity");
                        consumptionVacancies.Add(new(used.RequestId,e.Instance,e.Revision,checked(used.Command.ExpectedActorRevision+1),old));
                    }
                    if(e.LoafDiscard is{} discarded)
                    {
                        // Only this owner's already-known location is a witness;
                        // the complete receipt/source remains the root validator's job.
                        Require(discarded.Command.Generation==p.CharacterGeneration&&old==discarded.Command.BagCell&&
                            e.Instance==discarded.Command.InstanceId&&discarded.Consumed.InstanceId==e.Instance&&
                            discarded.Consumed.Generation==discarded.Command.ItemGeneration,"loaf_vacancy_identity");
                        consumptionVacancies.Add(new(discarded.RequestId,e.Instance,e.Revision,checked(discarded.Command.ExpectedActorRevision+1),old));
                    }
                    locations[e.Instance]=Consumed;break;
                case "empty-move":
                    var empty=e.EmptyMove!;
                    Require(OrdinaryBagEmptyMoveRules.Shape(empty)&&empty.ExpectedPlayerRevision<e.Revision,"empty_move_shape_cut");
                    Require(movable&&old==empty.SourceCell,"empty_move_source_preimage");Empty(empty.SourceCell,empty.SourceInstance);
                    Require(OrdinaryBagEmptyMovePolicy.VacancyAt(p,empty.ExpectedPlayerRevision,empty.ExpectedActorRevision,empty.TargetCell,consumptionVacancies),"unwitnessed_empty_cell");
                    Empty(empty.TargetCell);locations[empty.SourceInstance]=empty.TargetCell;break;
                case "move":
                    var q=e.Move!;
                    Require(movable&&old==q.SourceCell,"source_preimage");Empty(q.SourceCell,q.SourceInstance);
                    Require(q.TargetInstance>0,"empty_target_unsupported");
                    Require(Movable(p,q.TargetInstance)&&locations.GetValueOrDefault(q.TargetInstance,Unknown)==q.TargetCell,"target_preimage");
                    Empty(q.TargetCell,q.TargetInstance);
                    locations[q.SourceInstance]=q.TargetCell;
                    locations[q.TargetInstance]=q.SourceCell;
                    break;
            }
        }
        if(verifyCurrent)
            foreach(var (id,location) in locations)
            {
                if(location>=0)Require(p.Inventory.BagSlots[location]==id,"final_bag");
                else if(location<=-100)Require(p.Inventory.StorageSlots?[-100-location]==id,"final_storage");
                else if(location==Equipped)Require(p.Inventory.Equipment.Values.Contains(id),"final_equipment");
                else if(location==Consumed)Require(!p.Inventory.Items.ContainsKey(id),"final_consumed");
            }
        return locations;
    }
}
