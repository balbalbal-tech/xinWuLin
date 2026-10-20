using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
internal static class RootWeaponProofTests
{
 internal static void Run(OnlineState source,uint id)
 {
  int count=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);Console.WriteLine("PASS VIEW_PROOF "+label);count++;}
  var method=typeof(BusinessServer).GetMethod("RootWeaponSemanticFingerprint",BindingFlags.Static|BindingFlags.NonPublic)!;
  string Fingerprint(OnlineState s)=>(string)method.Invoke(null,[s,id,null])!;
  string initial=Fingerprint(source);string document=JsonSerializer.Serialize(source,BusinessStore.Json);
  OnlineState Clone()=>JsonSerializer.Deserialize<OnlineState>(document,BusinessStore.Json)!;
  void Changed(Action<OnlineState> mutation,string label){var changed=Clone();mutation(changed);Check(Fingerprint(changed)!=initial,label);}
  var bookkeeping=Clone();bookkeeping.AdventurePlayers[id].Revision++;bookkeeping.MobileMetricRecords[id]=bookkeeping.MobileMetricRecords[id] with{Revision=bookkeeping.MobileMetricRecords[id].Revision+1};
  Check(Fingerprint(bookkeeping)==initial,"only two top-level bookkeeping revisions normalize");
  Changed(s=>s.AdventurePlayers[id].Hp--,"HP owner change rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Hp=104}},"runtime HP rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Mp=99}},"MP change rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Third=1}},"third resource rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Word18B4=1}},"status word rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Counter18D4=s.MobileMetricRecords[id].Resources.Counter18D4+1}},"counter18D4 is NOT ignored without real source step");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Idle18C4=s.MobileMetricRecords[id].Resources.Idle18C4+1}},"idle18C4 is NOT ignored without real source step");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Counter18B0=s.MobileMetricRecords[id].Resources.Counter18B0+1}},"counter18B0 is NOT ignored without real source step");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{Resources=s.MobileMetricRecords[id].Resources with{Counter18CC=s.MobileMetricRecords[id].Resources.Counter18CC+1}},"counter18CC is NOT ignored without real source step");
  Changed(s=>s.AdventurePlayers[id].Tasks[999]=1,"unrelated player task change rejects");
  Changed(s=>s.AdventurePlayers[id].Inventory.MaximumWeight++,"inventory other field rejects");
  Changed(s=>s.AdventurePlayers[id].Inventory.BagSlots.Reverse(),"equipment placement change rejects");
  Changed(s=>s.Gameplay.Actors[id].Revision++,"actor business revision rejects");
  Changed(s=>s.MobileTumoWeapons![id]=s.MobileTumoWeapons[id] with{Revision=s.MobileTumoWeapons[id].Revision+1},"weapon revision rejects");
  Changed(s=>s.MobileTumoCasts![id]=s.MobileTumoCasts[id] with{Gas=9},"gas change rejects");
  Changed(s=>s.MobileBladeRootCombats![id]=s.MobileBladeRootCombats[id] with{ProbabilitySeed=s.MobileBladeRootCombats[id].ProbabilitySeed+1},"RNG change rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{XBits=MobileMetricStorePolicy.Bits(MobileMetricStorePolicy.Point(s.MobileMetricRecords[id]).X+.1)},"position change rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{FacingXBits=MobileMetricStorePolicy.Bits(.3)},"facing change rejects");
  Changed(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{SelfSupport=new("changed","changed",id,1,[])},"new auxiliary-state ledger rejects");
  var unknown=JsonNode.Parse(document)!;unknown["AdventurePlayers"]![id.ToString()]!["unknownFutureField"]=1;
  try{_=JsonSerializer.Deserialize<OnlineState>(unknown.ToJsonString(),BusinessStore.Json);throw new Exception("unknown field ignored");}
  catch(JsonException){Check(true,"unknown incoming serialized fields fail closed");}
  Console.WriteLine("VIEWPROOFFINALPASS "+count);
 }
}
