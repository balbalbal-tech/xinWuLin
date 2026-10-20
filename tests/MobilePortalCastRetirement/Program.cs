using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.Shared;
if(args.Length==0)throw new ArgumentException("copied save fixture files required");
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
foreach(string file in args)
{
    byte[] original=File.ReadAllBytes(file);
    var state=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)
        ??throw new InvalidDataException("fixture state missing");
    var castLedgers=state.MobileTumoCasts??throw new InvalidDataException("fixture cast ledgers missing");
    uint id=castLedgers.First(k=>k.Value.Casts.Count>0).Key;
    var ledger=castLedgers[id];var old=ledger.Casts.Last();
    var pending=old with{Status="pending",EndedMs=0,Reason=""};
    castLedgers[id]=ledger with{Casts=[..ledger.Casts.Take(ledger.Casts.Count-1),pending]};
    // No server, listeners, original GS execution or filesystem writer is created.
    var store=(BusinessStore)RuntimeHelpers.GetUninitializedObject(typeof(BusinessStore));
    typeof(BusinessStore).GetProperty("State",BindingFlags.Instance|BindingFlags.NonPublic)!.SetValue(store,state);
    string before=Json(state);var target=MobileMapDefinition.Resolve(25,true);var arrival=new MetricPoint(40,40);
    var abandoned=store.PrepareMobilePortal(id,target,arrival,0);
    Check(Json(state)==before,"proposal creation/abort leaves live pending receipt, resources and map unchanged");
    var ended=abandoned.Proposal.MobileTumoCasts![id].Casts.Last();
    Check(ended.Status=="cancelled"&&ended.Reason=="accepted_portal_departure","portal proposal cancels exact root before source scope disappears");
    Check(Json(ended with{Status=pending.Status,EndedMs=pending.EndedMs,Reason=pending.Reason})==Json(pending),"all original receipt, impact, cost and cooldown fields retained");
    Check(ended.EndedMs>=pending.AcceptedMs&&ended.EndedMs>=(pending.RootImpact?.ResolvedMs??0)&&ended.EndedMs>=(pending.OrdinaryMissile?.RetiredMs??0),"clock rollback cannot end before committed lifecycle");
    Check(abandoned.Proposal.MobileMetricRecords[id].Revision==state.MobileMetricRecords[id].Revision+2&&abandoned.Proposal.AdventurePlayers[id].Revision==state.AdventurePlayers[id].Revision+2,"cancellation and map revisions both preserved");
    string durable=Json(abandoned.Proposal);
    abandoned.Publish();
    Check(Json(state)==durable,"published live state exactly equals atomic durable portal proposal");
    var reloaded=JsonSerializer.Deserialize<OnlineState>(durable,BusinessStore.Json)!;
    Check(reloaded.MobileTumoCasts![id].Casts.Last().Status=="cancelled","restart snapshot retains terminal status without next owner tick");
    string castAfter=Json(state.MobileTumoCasts);var second=store.PrepareMobilePortal(id,MobileMapDefinition.Resolve(8,true),new MetricPoint(30,30),0);
    second.Publish();
    Check(Json(state.MobileTumoCasts)==castAfter,"later transfer cannot cancel or charge terminal root twice");
    Check(File.ReadAllBytes(file).SequenceEqual(original),"fixture bytes unchanged");
}
Console.WriteLine("PORTAL_CAST_RETIREMENT_FINALPASS "+checks);
