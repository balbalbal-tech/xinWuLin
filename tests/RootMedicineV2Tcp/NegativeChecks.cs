using System.Collections;
using System.Net.Sockets;
using System.Reflection;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal static class NegativeChecks
{
 const BindingFlags Private=BindingFlags.Instance|BindingFlags.NonPublic;
 static string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);
 static OnlineState Clone(OnlineState s)=>JsonSerializer.Deserialize<OnlineState>(Json(s),BusinessStore.Json)!;
 internal static void ClientAuthentication(Action<bool,string> check)
 {
  using var client=new Jianxia2.Client.Networking.MobileBootstrap.MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true);
  var t=client.GetType();var version=t.GetField("_rootMedicineVersion",Private)!;var accepted=t.GetField("_rootMedicineAccepted",Private)!;
  var preflight=t.GetMethod("PreflightRootMedicineAuthentication",Private)!;var commit=t.GetMethod("CommitRootMedicineAuthentication",Private)!;
  version.SetValue(client,1);accepted.SetValue(client,false);
  bool Unchanged()=>Equals(version.GetValue(client),1)&&Equals(accepted.GetValue(client),false);
  var auth=new AuthResult{Success=true,BladeRootMedicineAccepted=true,RootMedicineSelectedVersion=2};
  object decision=preflight.Invoke(client,[auth])!;
  check(Unchanged(),"client medicine preflight has no version or accepted mutation");
  // A later feature rejects. The shared dispatcher must discard every decision without committing.
  try{if(!auth.TaskValueNotificationsAccepted)throw new InvalidDataException("test_later_feature_reject");commit.Invoke(client,[decision]);}catch(InvalidDataException){}
  check(Unchanged(),"client later feature rejection without commit leaves medicine unchanged");
  bool rejected=false;try{preflight.Invoke(client,[auth with{RootMedicineSelectedVersion=4}]);}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){rejected=true;}
  check(rejected&&Unchanged(),"client invalid medicine decision leaves state unchanged");
  commit.Invoke(client,[decision]);check(Equals(version.GetValue(client),2)&&Equals(accepted.GetValue(client),true),"client explicit medicine commit publishes validated decision");
 }
 internal static void Store(OnlineState state,uint id,MobileRootMedicineState view,Action<bool,string> check)
 {
  var owner=state.MobileMetricRecords[id].RootMedicine!;var use=owner.ExecutionV2!.Uses[0];
  void Bad(Func<StoredMobileRootMedicine,StoredMobileRootMedicine> change,string label){var s=Clone(state);s.MobileMetricRecords[id]=s.MobileMetricRecords[id] with{RootMedicine=change(s.MobileMetricRecords[id].RootMedicine!)};bool failed=false;try{BusinessStore.Validate(s);}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){failed=true;}check(failed,label);}
  check(!MobileRootMedicineV2Contract.AnyUse(use with{Execution=null}),"v2 missing descriptor rejected");
  check(!MobileRootMedicineV2Contract.AnyUse(owner.Uses[0] with{Execution=use.Execution}),"v1 receipt cannot smuggle descriptor");
  check(!MobileRootMedicineV2Contract.AnyState(view with{PolicyVersion=1,PolicyId=MobileRootMedicineContract.PolicyId}),"v1 state cannot smuggle descriptor");
  foreach(var d in new[]{use.Execution! with{Percent=0},use.Execution! with{Percent=101},use.Execution! with{MaxHp=106},use.Execution! with{Effect="script"},use.Execution! with{SourceKind="client"}})check(!MobileRootMedicineV2Contract.Valid(d with{DefinitionSha256=MobileRootMedicineV2Contract.Digest(d)}),"unsupported descriptor rejected");
  Bad(o=>o with{ExecutionV2=null},"v2 envelope cannot silently downgrade");
  Bad(o=>o with{Version=1},"v1 cannot contain v2 ledger");
  Bad(o=>o with{ExecutionV2=o.ExecutionV2! with{LegacyRevision=o.ExecutionV2!.LegacyRevision+1}},"legacy boundary tamper rejected");
  Bad(o=>o with{ExecutionV2=o.ExecutionV2! with{LegacySha256=new string('0',64)}},"legacy digest tamper rejected");
  Bad(o=>o with{ExecutionV2=o.ExecutionV2! with{Uses=[use with{Execution=null},o.ExecutionV2!.Uses[1]]}},"persisted missing descriptor rejected");
  var forged=use.Execution! with{Percent=60};forged=forged with{DefinitionSha256=MobileRootMedicineV2Contract.Digest(forged)};
  Bad(o=>o with{ExecutionV2=o.ExecutionV2! with{Uses=[use with{Execution=forged,HpAfter=64},o.ExecutionV2!.Uses[1]]}},"self-consistent unarchived definition rejected");
  var s=Clone(state);var m=s.MobileMetricRecords[id];var item=MobileRootMedicinePolicy.Items(s,id).First();var d0=MobileMedicineDefinitionRegistry.For(item.SourceInstanceId);long now=MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(s,id)+1;
  void NoMutation(Action action,string label){string before=Json(s);bool fail=false;try{action();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or ArgumentException){fail=true;}check(fail&&before==Json(s),label);}
  MobileRootMedicineUseReceipt Stage(long revision,int hp,MobileRootMedicineItem i,MobileMedicineExecution d)=>MobileRootMedicinePolicy.StageUseV2(s,id,checked((int)m.CharacterGeneration),new string('a',64),new string('b',64),now,revision,i,hp,105,m.Resources.Mp,110,use.MovementSession,use.MapId,d);
  NoMutation(()=>Stage(owner.Revision-1,m.Resources.Hp,item,d0),"stale revision atomic rejection");
  NoMutation(()=>Stage(owner.Revision,m.Resources.Hp-1,item,d0),"stale HP atomic rejection");
  NoMutation(()=>Stage(owner.Revision,m.Resources.Hp,item with{SourceInstanceId=9004},d0),"ungranted instance atomic rejection");
  NoMutation(()=>Stage(owner.Revision,m.Resources.Hp,item,forged),"forged trusted execution atomic rejection");
  string beforeReplay=Json(s);var replay=MobileRootMedicinePolicy.StageUseV2(s,id,checked((int)m.CharacterGeneration),use.OperationId,use.RequestHash,now,0,item,0,105,0,110,use.MovementSession,use.MapId,d0);check(replay==use&&Json(s)==beforeReplay,"v2 replay no double consumption");
  NoMutation(()=>MobileRootMedicinePolicy.StageUseV2(s,id,checked((int)m.CharacterGeneration),use.OperationId,new string('c',64),now,0,item,0,105,0,110,use.MovementSession,use.MapId,d0),"replay hash conflict atomic rejection");
  NoMutation(()=>MobileRootMedicinePolicy.StageUse(s,id,checked((int)m.CharacterGeneration),new string('d',64),new string('e',64),now,owner.Revision,item,m.Resources.Hp,105,m.Resources.Mp,110,use.MovementSession,use.MapId),"legacy command cannot mutate v2 owner");
  s.MobileMetricRecords[id]=m with{Resources=m.Resources with{Hp=105,Mp=110}};s.AdventurePlayers[id].Hp=105;m=s.MobileMetricRecords[id];BusinessStore.Validate(s);
  NoMutation(()=>Stage(owner.Revision,105,item,d0),"full actual player resource rejects without mutation");
 }
 private static AuthResult Raw(BusinessServer host,ushort op,Versioned request)
  {
   using var tcp=new TcpClient();tcp.Connect("127.0.0.1",host.Port);using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(15));var stream=tcp.GetStream();FrameCodec.WriteAsync(stream,op,JsonSerializer.SerializeToUtf8Bytes(request,request.GetType(),new JsonSerializerOptions(JsonSerializerDefaults.Web)),timeout.Token).GetAwaiter().GetResult();
   while(true){var read=FrameCodec.ReadAsync(stream,timeout.Token);while(!read.IsCompleted){host.PollMobileBootstrapOnce();Thread.Sleep(1);}var packet=read.GetAwaiter().GetResult()??throw new IOException("auth closed");if(packet.Opcode==Op.AuthResult)return packet.Json<AuthResult>();}
  }
 internal static void LegacyAdmission(BusinessServer host,string username,string password,Action<bool,string> check)
 {
  var request=new AuthRequest{RequestId=Guid.NewGuid().ToString("N"),Username=username,Password=password,BladeRootEndurance=true,BladeRootMedicine=true,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true};
  var result=Raw(host,Op.AuthLogin,request);check(result.Success&&result.BladeRootMedicineAccepted&&result.RootMedicineSelectedVersion==0,"old capability remains admitted for original v1 owner");
  check(!System.Text.Encoding.UTF8.GetString(WireJson.Encode(result)).Contains("rootMedicineSelectedVersion",StringComparison.Ordinal),"legacy AuthResult omits added default member");
 }
 internal static void Authentication(BusinessServer host,TestClock clock,string save,string username,string password,string token,Action<bool,string> check)
 {
  var tickets=(IDictionary)typeof(BusinessServer).GetField("_tickets",Private)!.GetValue(host)!;
  var ticketType=tickets.GetType().GetGenericArguments()[1];tickets.Add("NEW-test-expired-ticket",Activator.CreateInstance(ticketType,BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic,null,[username,0L],null)!);
  string Tickets()=>string.Join(";",tickets.Keys.Cast<string>().Select(k=>k+":"+ticketType.GetField("Expires",Private)!.GetValue(tickets[k])+":"+ticketType.GetField("Revoked",Private)!.GetValue(tickets[k])).Order());
  AuthRequest Login(int max,string user)=>new(){RequestId=Guid.NewGuid().ToString("N"),Username=user,Password=password,BladeRootEndurance=true,BladeRootMedicine=true,RootMedicineMaxVersion=max,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true};
  void Reject(ushort op,Versioned request,string error,string label){string accounts=Json(host.Store.State.Accounts),ticketsBefore=Tickets();byte[] disk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));var r=Raw(host,op,request);check(!r.Success&&r.Error==error&&r.RootMedicineSelectedVersion==0,label+" controlled failure");check(accounts==Json(host.Store.State.Accounts),label+" accounts unchanged");check(ticketsBefore==Tickets(),label+" tickets unchanged");check(disk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),label+" disk unchanged");}
  Reject(Op.AuthRegister,Login(4,"new261reject"),"root_medicine_version","register unsupported version");
  Reject(Op.AuthLogin,Login(4,username),"root_medicine_version","login unsupported version");
  Reject(Op.AuthLogin,Login(0,username),"root_medicine_v2_required","old client migrated owner");
  Reject(Op.AuthResume,new ResumeRequest{RequestId=Guid.NewGuid().ToString("N"),Token=token,BladeRootEndurance=true,BladeRootMedicine=true,RootMedicineMaxVersion=0,PlayerRootCatalogVersion=MobileBladeRootCombatContract.ActionCatalogVersion,MultiCornerPath=true},"root_medicine_v2_required","old resume migrated owner");
  check(tickets.Contains("NEW-test-expired-ticket"),"version failure occurs before expired-ticket cleanup");tickets.Remove("NEW-test-expired-ticket");
 }
}
