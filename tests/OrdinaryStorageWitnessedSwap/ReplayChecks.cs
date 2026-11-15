using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryStorage;
static class Checks
{
    static int count;
    static void Check(bool b,string name){if(!b)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
    static OrdinaryBagMoveCommand Q(long revision,int source,int target,long a=1,long b=2)=>new(1,revision,revision,0,source,target,a,1,b,b==0?0:1);
    static StoredAdventurePlayer Pair()
    {
        var p=new StoredAdventurePlayer{Revision=7};p.Inventory.Items[1]=new(){InstanceId=1};p.Inventory.Items[2]=new(){InstanceId=2};
        p.OrdinaryStorage!.Receipts=[new(2,true,1,0,0),new(3,false,1,0,0),new(4,true,2,1,0),new(5,false,2,1,0)];
        p.OrdinaryStorage.BagMoves!.Receipts=[new(Q(6,0,1))];p.Inventory.BagSlots[1]=1;p.Inventory.BagSlots[0]=2;return p;
    }
    static bool Rejects(StoredAdventurePlayer p,string reason){try{OrdinaryBagMoveReplay.Validate(p);return false;}catch(InvalidDataException e){return e.Message.Contains(reason,StringComparison.Ordinal);}}
    static void Main()
    {
        var p=Pair();OrdinaryBagMoveReplay.Validate(p);Check(true,"legal witnessed pair swap");
        Check(!OrdinaryBagMoveRules.Shape(Q(6,0,1,1,0)),"empty target denied by actual Shared rule");
        p=Pair();p.Revision=8;p.OrdinaryStorage!.BagMoves!.Receipts.Add(new(Q(7,5,6) with {ExpectedMoveRevision=1}));p.Inventory.BagSlots[0]=p.Inventory.BagSlots[1]=0;p.Inventory.BagSlots[5]=2;p.Inventory.BagSlots[6]=1;
        Check(Rejects(p,"source_preimage"),"forged next source cell rejected");
        p=Pair();p.OrdinaryStorage!.Receipts.RemoveAt(3);Check(Rejects(p,"target_preimage"),"unwitnessed second item rejected");
        p=Pair();p.Revision=10;p.OrdinaryStorage!.Receipts.AddRange([new(7,true,1,1,0),new(8,false,1,4,0)]);p.OrdinaryStorage.BagMoves!.Receipts.Add(new(Q(9,4,0) with {ExpectedMoveRevision=1}));
        p.Inventory.BagSlots[1]=0;p.Inventory.BagSlots[0]=1;p.Inventory.BagSlots[4]=2;OrdinaryBagMoveReplay.Validate(p);Check(true,"real deposit withdrawal between swaps");
        p=Pair();p.Revision=8;var consumed=p.Inventory.Items[1];p.Inventory.Items.Remove(1);p.Inventory.BagSlots[1]=0;p.NoviceHunting!.Completions[282]=new(){Task=282,Revision=8,Consumed=[consumed]};
        OrdinaryBagMoveReplay.Validate(p);Check(true,"real task consumption after swap");
        p=Pair();p.Revision=8;p.NoviceHunting!.Completions[282]=new(){Task=282,Revision=8,Consumed=[p.Inventory.Items[2]]};p.HeadgearUse=new(){ExpectedPlayerRevision=7,BagCell=1,Consumed=p.Inventory.Items[1]};p.Inventory.Items.Clear();p.Inventory.BagSlots[0]=p.Inventory.BagSlots[1]=0;
        Check(Rejects(p,"event_revision"),"different consumers cannot share revision");
        p=Pair();p.Revision=10;p.HeadgearFocus=new(){Receipts=[new(8,new(1,true),1),new(9,new(1,false),4)]};p.OrdinaryStorage!.BagMoves!.Receipts.Add(new(Q(9,4,0) with {ExpectedMoveRevision=1}));p.Inventory.BagSlots[1]=0;p.Inventory.BagSlots[0]=1;p.Inventory.BagSlots[4]=2;
        OrdinaryBagMoveReplay.Validate(p);Check(true,"real headgear equip unequip between swaps");
        Console.WriteLine($"{count} checks; actual Replay plus explicit structural/source doubles only");
    }
}
