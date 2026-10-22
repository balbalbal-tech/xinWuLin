using System.Collections;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet = Jianxia2.Shared.Packet;
using Jianxia2.Client.Networking.MobileBootstrap;
internal static class V3NegativeChecks
{
 static string Json<T>(T s)=>JsonSerializer.Serialize(s,BusinessStore.Json);
 static OnlineState Clone(OnlineState s)=>JsonSerializer.Deserialize<OnlineState>(Json(s),BusinessStore.Json)!;
 internal static void Run(OnlineState state,uint id,ConfiguredMedicineGrantV3 grant,MobileRootMedicineState before,MobileRootMedicineState configured,Action<bool,string> check)
 {
  var owner=state.MobileMetricRecords[id].RootMedicine!;long now=MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id)+1;
  void Bad(Action<OnlineState> change,string label){var s=Clone(state);change(s);bool failed=false;try{BusinessStore.Validate(s);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){failed=true;}check(failed,label);}
  void Reject(Action<OnlineState> action,string label){var s=Clone(state);string prior=Json(s);bool failed=false;try{action(s);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){failed=true;}check(failed&&prior==Json(s),label+" no mutation");}
  var replay=Clone(state);string replayBefore=Json(replay);check(MobileRootMedicinePolicy.StageConfiguredSupply(replay,id,owner.Generation,grant.OperationId,grant.RequestHash,now,1,1,grant.MovementSession,grant.MapId)==grant&&replayBefore==Json(replay),"consumed grant exact replay never reissues item");
  Reject(s=>MobileRootMedicinePolicy.StageConfiguredSupply(s,id,owner.Generation,ConfiguredWeaponCatalog.Hash("new-claim"),grant.RequestHash,now,s.AdventurePlayers[id].Revision,owner.Revision,grant.MovementSession,grant.MapId),"lifetime grant cannot repeat after consumption");
  Reject(s=>MobileRootMedicinePolicy.StageConfiguredSupply(s,id,owner.Generation,grant.OperationId,ConfiguredWeaponCatalog.Hash("changed-request"),now,1,1,grant.MovementSession,grant.MapId),"conflicting grant replay rejected");
  var oldItem=MobileRootMedicinePolicy.Items(state,id).First(i=>i.SourceInstanceId==4);
  Reject(s=>MobileRootMedicinePolicy.StageUseV2(s,id,owner.Generation,ConfiguredWeaponCatalog.Hash("delayed-v2-permit"),ConfiguredWeaponCatalog.Hash("delayed-v2-request"),now,before.Revision,oldItem,1,105,66,110,before.MovementSession,before.MapId,MobileMedicineDefinitionRegistry.For(4)),"pregrant v2 permit cannot append after grant boundary");
  Reject(s=>MobileRootMedicinePolicy.StageUseV3(s,id,owner.Generation,ConfiguredWeaponCatalog.Hash("full-v3-use"),ConfiguredWeaponCatalog.Hash("full-v3-request"),now,owner.Revision,oldItem,105,105,110,110,grant.MovementSession,grant.MapId,MobileRootMedicinePolicy.Execution3(s,id,oldItem)),"full v3 use rejected atomically");
  Reject(s=>MobileRootMedicinePolicy.StageUseV3(s,id,owner.Generation+1,ConfiguredWeaponCatalog.Hash("wrong-generation"),grant.RequestHash,now,owner.Revision,oldItem,105,105,110,110,grant.MovementSession,grant.MapId,MobileRootMedicinePolicy.Execution3(s,id,oldItem)),"wrong generation rejected");
  Bad(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=owner with{Version=2}},"v3 cannot relabel owner as legacy");
  Bad(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=owner with{ConfiguredV3=null}},"v3 missing lifetime ledger rejected");
  Bad(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=owner with{ConfiguredV3=owner.ConfiguredV3! with{LegacySha256=new string('0',64)}}},"frozen legacy digest tamper rejected");
  Bad(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=owner with{ConfiguredV3=owner.ConfiguredV3! with{Grant=grant with{CharacterId=id+1}}}},"grant foreign owner rejected");
  Bad(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=owner with{ConfiguredV3=owner.ConfiguredV3! with{Grant=grant with{Item=grant.Item with{SourceInstanceId=10}}}}},"weapon and consumed medicine ID collision rejected");
  Bad(s=>s.AdventurePlayers[id].Inventory.NextInstanceId=11,"exhausted medicine highwater cannot rewind");
  Bad(s=>s.AdventurePlayers[id].Inventory.NextInstanceId=13,"orphan highwater increment rejected");
  Bad(s=>{var g=owner.ConfiguredV3!.Uses[0];s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=owner with{ConfiguredV3=owner.ConfiguredV3 with{Uses=[g,g,..owner.ConfiguredV3.Uses.Skip(1)]}}};},"duplicate use cannot consume lifetime item twice");
  var altered=grant.Execution with{Percent=grant.Execution.Percent==66?67:66};altered=altered with{DefinitionSha256=MobileRootMedicineV3Contract.Digest(altered)};
  Bad(s=>s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=owner with{ConfiguredV3=owner.ConfiguredV3! with{Grant=grant with{Execution=altered}}}},"self-consistent percent without trusted archive rejected");
  check(!MobileRootMedicineV3Contract.StateValid(configured with{ExecutionPhase="legacy",ConfiguredGrant=null,ExecutionEpoch=0}),"grant clearing plus phase spoof rejects owner3");
  check(!MobileRootMedicineV3Contract.Monotonic(configured,before with{StateSequence=configured.StateSequence+1}),"higher sequence does not authorize phase rollback");
  check(!MobileRootMedicineV2Contract.IsStateValid(configured with{PolicyId=MobileRootMedicineV2Contract.PolicyId,PolicyVersion=2}),"v2 cannot smuggle v3 grant or phase");
 }
 internal static void Client(MobileBootstrapClient client,MobileRootMedicineState legacy,MobileRootMedicineState configured,Action<bool,string> check)
 {
  const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;var type=typeof(MobileBootstrapClient);var validate=type.GetMethod("ValidateRootMedicineState",flags)!;
  string Before()=>Json(client.RootMedicine)+Json(client.EquipmentState!.Items)+Json(type.GetField("_rootMedicineWire",flags)!.GetValue(client));
  void Bad(MobileRootMedicineState state,string label){string before=Before();bool failed=false;try{validate.Invoke(client,[state with{StateSequence=configured.StateSequence+1},false]);}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){failed=true;}check(failed&&before==Before(),label+" leaves accepted client state unchanged");}
  Bad(legacy,"delayed legacy view after configured grant");Bad(configured with{ConfiguredGrant=null},"cap3 fifth stack without grant");
  var g=configured.ConfiguredGrant!;var foreign=g.Item with{WireGuid=g.Item.WireGuid+1};Bad(configured with{ConfiguredGrant=g with{Item=foreign},Items=configured.Items.Select(i=>i.SourceInstanceId==g.Item.SourceInstanceId?foreign:i).ToArray()},"cap3 forged fifth wire identity");
  var collision=g.Item with{SourceInstanceId=10};Bad(configured with{ConfiguredGrant=g with{Item=collision},Items=configured.Items.Select(i=>i.SourceInstanceId==g.Item.SourceInstanceId?collision:i).ToArray()},"cap3 medicine cannot claim equipment instance10");
  var duplicate=g.Item with{Slot=configured.Items.First(i=>i.SourceInstanceId!=g.Item.SourceInstanceId).Slot};
  var duplicateView=configured with{ConfiguredGrant=g with{Item=duplicate},Items=configured.Items.Select(i=>i.SourceInstanceId==g.Item.SourceInstanceId?duplicate:i).ToArray()};
  check(!MobileRootMedicineV3Contract.StateValid(duplicateView),"state union rejects configured/ordinary medicine slot collision");
  foreach(bool dynamicFirst in new[]{true,false})
  {
   using var cold=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
   var t=typeof(MobileBootstrapClient);const BindingFlags f=BindingFlags.Instance|BindingFlags.NonPublic;
   t.GetField("_selectingCharacter",f)!.SetValue(cold,configured.CharacterId);t.GetField("_rootMedicineVersion",f)!.SetValue(cold,3);t.GetField("_rootMedicineAccepted",f)!.SetValue(cold,true);
   var ordered=dynamicFirst?duplicateView.Items.OrderByDescending(i=>i.SourceInstanceId):duplicateView.Items.OrderBy(i=>i.SourceInstanceId);var body=new HeroCreateBody();
   body.Hero.Inventory.Bag=ordered.Select(i=>new ItemInSlot{Slot=i.Slot,Item=new(){Guid=i.WireGuid,SerialNumber=i.SerialNumber,TypeId=i.DisplayTypeId,Count=i.Count,Owner=configured.CharacterId,Creator=configured.CharacterId,Status=0}}).ToList();
   bool rejectedCold=false;try{t.GetMethod("ExtractRootMedicineInventory",f)!.Invoke(cold,[new ObjGuid(configured.CharacterId),body]);}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){rejectedCold=true;}
   check(rejectedCold,"cold union slot collision rejects dynamic-first="+dynamicFirst);
  }
  var equipment=client.EquipmentState!;bool rejected=false;try{equipment.SetRootMedicineSlots(configured.Items.Select(i=>i.Slot));}catch(InvalidDataException){rejected=true;}check(rejected,"cap2 slot guard rejects five stacks");
  uint occupied=equipment.Items.First(i=>i.Storage==1).Slot;rejected=false;try{equipment.SetRootMedicineSlots(configured.Items.Take(4).Select(i=>i.Slot).Append(occupied),true);}catch(InvalidDataException){rejected=true;}check(rejected,"cap3 five slot allowance still rejects equipment collision");
 }
 internal static void Authentication(BusinessServer host,string save,string username,string password,string token,Action<bool,string> check)
 {
  const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;var tickets=(IDictionary)typeof(BusinessServer).GetField("_tickets",flags)!.GetValue(host)!;
  string Tickets()=>string.Join(";",tickets.Keys.Cast<string>().Order().Select(k=>k+":"+Json(tickets[k])));
  void Reject(ushort op,Versioned request,string code,string label){string accounts=Json(host.Store.State.Accounts),prior=Tickets();byte[] disk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));using var peer=new RawSession(host);var result=peer.Call(op,request,Op.AuthResult).Json<AuthResult>();check(!result.Success&&result.Error==code,label+" controlled rejection");check(accounts==Json(host.Store.State.Accounts)&&prior==Tickets()&&disk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),label+" accounts tickets disk unchanged");}
  AuthRequest Login(string user,int version)=>new(){RequestId=Guid.NewGuid().ToString("N"),Username=user,Password=password,BladeRootEndurance=true,BladeRootMedicine=true,RootMedicineMaxVersion=version,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true};
  Reject(Op.AuthRegister,Login("items262badcap",4),"root_medicine_version","bad cap register");
  Reject(Op.AuthLogin,Login(username,2),"root_medicine_v3_required","old client login owner3");
  Reject(Op.AuthResume,new ResumeRequest{RequestId=Guid.NewGuid().ToString("N"),Token=token,BladeRootEndurance=true,BladeRootMedicine=true,RootMedicineMaxVersion=2,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true},"root_medicine_v3_required","old client resume owner3");
 }
}
internal sealed class RawSession:IDisposable
{
 readonly BusinessServer host;readonly TcpClient tcp=new();readonly CancellationTokenSource timeout=new(TimeSpan.FromSeconds(20));
 internal RawSession(BusinessServer h){host=h;tcp.Connect("127.0.0.1",h.Port);}
 internal Packet Call(ushort op,Versioned value,ushort expected){var stream=tcp.GetStream();FrameCodec.WriteAsync(stream,op,JsonSerializer.SerializeToUtf8Bytes(value,value.GetType(),new JsonSerializerOptions(JsonSerializerDefaults.Web)),timeout.Token).GetAwaiter().GetResult();while(true){var pending=FrameCodec.ReadAsync(stream,timeout.Token);while(!pending.IsCompleted){host.PollMobileBootstrapOnce();Thread.Sleep(1);}var packet=pending.GetAwaiter().GetResult()??throw new IOException("closed");if(packet.Opcode==expected)return packet;}}
 public void Dispose(){tcp.Dispose();timeout.Dispose();}
}
