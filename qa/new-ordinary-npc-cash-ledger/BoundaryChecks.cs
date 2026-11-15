using System.Text.Json;
using System.Text.Json.Serialization;
using System.Security.Cryptography;
using Jianxia2.BusinessScripts;
// Pure producer-ledger value checks only. No service, Lua, Store or wallet runs.
internal static class Program
{
    private static int count;
    private static void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
    private static void Reject(Action action,string name){try{action();}catch(InvalidDataException){Check(true,name);return;}throw new Exception(name);}
    private static NpcCashHistory Copy(NpcCashHistory h)=>JsonSerializer.Deserialize<NpcCashHistory>(JsonSerializer.Serialize(h))!;
    private static readonly string AnchorHash=new('a',64),CallHash=new('b',64),OtherCall=new('c',64);
    private static int Main()
    {
        // Same options as the real service; actual old/new value type slices.
        var options=new JsonSerializerOptions{WriteIndented=true,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
        var oldActor=new Baseline.LearningActor{Id=5,Generation=2,Level=20,Map=100,X=1607,Y=2970,Revision=10,
            Skills=new(){{3,new(3,1,79,0)}},Economy=new(){Cash=3000,ForgetTask1941=0,Skill3Recipes=[]},
            Travel=new(){FightState=0,PartyId=null,InteractionDomain="owned-npc-only"}};
        foreach(bool optional in new[]{false,true})
        {
            oldActor.Potential=optional?42:null;
            if(optional){oldActor.Economy=null;oldActor.Travel=null;}
            byte[] before=JsonSerializer.SerializeToUtf8Bytes(oldActor,options);
            var current=JsonSerializer.Deserialize<LearningActor>(before,options)!;
            byte[] after=JsonSerializer.SerializeToUtf8Bytes(current,options);
            Check(current.CashHistory is null&&before.AsSpan().SequenceEqual(after),"old null actor byte identity "+optional);
            Check(SHA256.HashData(before).AsSpan().SequenceEqual(SHA256.HashData(after)),"old actor digest identity "+optional);
            Check(!System.Text.Encoding.UTF8.GetString(after).Contains("CashHistory"),"null ledger property omitted "+optional);
        }
        var h=NpcCashLedger.Anchor(5,2,10,3000,20,AnchorHash);NpcCashLedger.Validate(h,5,2,10);
        Check(h.Receipts.Count==0,"empty anchored producer ledger");
        var pay=NpcCashLedger.Prepare(h,5,2,10,3000,-500,20,"forget_now",CallHash);
        Check(h.Receipts.Count==0&&pay.Change.CashAfter==2500,"prepare does not mutate balance or ledger");
        h.Receipts.Add(pay);NpcCashLedger.Validate(h,5,2,11);
        var refund=NpcCashLedger.Prepare(h,5,2,11,2500,500,21,"forget_now",CallHash);
        h.Receipts.Add(refund);NpcCashLedger.Validate(h,5,2,12);
        Check(refund.Change.PreviousSha256==pay.Sha256&&refund.Change.CashAfter==3000,"distinct paired refund receipt");
        Reject(()=>NpcCashLedger.Prepare(h,5,2,12,3000,500,22,"forget_now",CallHash),"duplicate refund rejected");
        var onlyPay=Copy(h);onlyPay.Receipts.RemoveAt(1);
        Reject(()=>NpcCashLedger.Prepare(onlyPay,5,2,11,2500,500,21,"forget_now",OtherCall),"other invocation refund rejected");
        Reject(()=>NpcCashLedger.Prepare(onlyPay,5,2,11,2500,501,21,"forget_now",CallHash),"changed refund amount rejected");
        Reject(()=>NpcCashLedger.Prepare(onlyPay,5,2,11,2500,-1,20,"forget_now",OtherCall),"event reuse rejected");
        Reject(()=>NpcCashLedger.Validate(h,6,2,12),"different actor rejected");
        Reject(()=>NpcCashLedger.Validate(h,5,3,12),"different generation rejected");
        Reject(()=>NpcCashLedger.Validate(h,5,2,11),"receipt beyond actor revision rejected");
        Reject(()=>NpcCashLedger.Prepare(h,5,2,12,3000,-3001,22,"forget_now",OtherCall),"overdraw rejected");
        Reject(()=>NpcCashLedger.Prepare(h,5,2,12,3000,-1,22,"new_callback",OtherCall),"unbound callback rejected");
        var bad=Copy(h);bad.Receipts[0]=bad.Receipts[0] with{Change=bad.Receipts[0].Change with{CashAfter=0}};
        Reject(()=>NpcCashLedger.Validate(bad,5,2,12),"tampered amount rejected");
        bad=Copy(h);bad.Version=2;Reject(()=>NpcCashLedger.Validate(bad,5,2,12),"future ledger version rejected");
        // A task reward can intervene. This producer ledger deliberately does not
        // assert that it alone explains the full current actor cash balance.
        var afterReward=NpcCashLedger.Prepare(h,5,2,14,4000,-1000,28,"forget_now",OtherCall);
        h.Receipts.Add(afterReward);NpcCashLedger.Validate(h,5,2,15);
        Check(afterReward.Change.CashBefore==4000,"external cash producer remains distinguishable");
        var maximum=NpcCashLedger.Anchor(long.MaxValue,int.MaxValue,long.MaxValue-4,long.MaxValue,long.MaxValue-2,AnchorHash);
        int Size()=>JsonSerializer.SerializeToUtf8Bytes(new{Gameplay=new{Actors=new Dictionary<string,object>{{long.MaxValue.ToString(),new{CashHistory=maximum}}}}},new JsonSerializerOptions{WriteIndented=true}).Length;
        int beforeBytes=Size();
        maximum.Receipts.Add(NpcCashLedger.Prepare(maximum,long.MaxValue,int.MaxValue,long.MaxValue-4,long.MaxValue,-long.MaxValue,long.MaxValue-2,"forget_now",CallHash));
        maximum.Receipts.Add(NpcCashLedger.Prepare(maximum,long.MaxValue,int.MaxValue,long.MaxValue-3,0,long.MaxValue,long.MaxValue-1,"forget_now",CallHash));
        NpcCashLedger.Validate(maximum,long.MaxValue,int.MaxValue,long.MaxValue-2);
        Check(Size()-beforeBytes<NpcCashLedger.ReservedBytesPerEntry,"two maximal-width receipt reservation");
        Console.WriteLine("Pure value checks="+count+"; no real service or persistence execution.");return 0;
    }
}
