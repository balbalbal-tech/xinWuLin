using System.Reflection;
using System.Net;
using System.Net.Sockets;
using System.Runtime.ExceptionServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.Networking.MobileBootstrap;

int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception("FAIL "+label);checks++;Console.WriteLine("PASS "+label);}
object? Call(MobileBootstrapClient c,string name,params object?[] args){try{return typeof(MobileBootstrapClient).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(c,args);}catch(TargetInvocationException e)when(e.InnerException is not null){ExceptionDispatchInfo.Capture(e.InnerException).Throw();throw;}}
FieldInfo Field(string name)=>typeof(MobileBootstrapClient).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)!;
void Set(MobileBootstrapClient c,string name,object? value)=>Field(name).SetValue(c,value);
object? Get(MobileBootstrapClient c,string name)=>Field(name).GetValue(c);
FieldInfo[] CapabilityFields()=>typeof(MobileBootstrapClient).GetFields(BindingFlags.Instance|BindingFlags.NonPublic).Where(f=>f.Name.EndsWith("Accepted",StringComparison.Ordinal)&&f.FieldType==typeof(bool)&&f.Name is not("_selectionAccepted" or "_testSupplyAccepted" or "_preparationCombatAccepted")).ToArray();
Dictionary<string,object?> Snapshot(MobileBootstrapClient c)=>CapabilityFields().Concat(new[]{Field("_acceptedRootCatalogVersion"),Field("_rootMedicineVersion"),Field("_taskFlowIdentity"),Field("_taskFlowDomain"),Field("_gsNpcHealthDomain"),Field("_configuredEquipmentView")}).ToDictionary(f=>f.Name,f=>f.GetValue(c));
bool Same(MobileBootstrapClient c,Dictionary<string,object?> snapshot)=>snapshot.All(x=>Equals(Get(c,x.Key),x.Value));
void Reject(Action action,string code){try{action();throw new Exception("expected rejection "+code);}catch(InvalidDataException e){Check(e.Message==code,"reject_"+code);}}
AuthResult Basic(string id="auth")=>new(){RequestId=id,Success=true,RuntimeMode=MobileBootstrapClient.ExpectedRuntimeMode,Username="fixture",Token="fixture-not-a-real-token"};
MobileBootstrapClient Root()=>new(requireGodotPresentation:true,monotonicMilliseconds:()=>0,enableRepeatedPath:true,enableNativeClock:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableMultiCornerPath:true,enableBladeRootCombat:true);
AuthResult RootReply(int version)=>Basic() with{RuntimeMode=MobileBladeRootCombatContract.RuntimeMode,BladeRootCombatAccepted=true,MultiCornerPathAccepted=true,PlayerRootCatalogVersion=version,BladeRootMedicineAccepted=true,RootMedicineSelectedVersion=2,ConfiguredEquipmentSha256=ConfiguredEquipmentManifest.Sha256};

// Pure preflight sees the old state but must never publish any of its decisions.
using(var c=new MobileBootstrapClient()){
 foreach(var f in CapabilityFields())f.SetValue(c,true);
 Set(c,"_acceptedRootCatalogVersion",45);Set(c,"_rootMedicineVersion",2);Set(c,"_taskFlowIdentity",new string('a',64));
 var before=Snapshot(c);long epoch=c.ScopeEpoch,generation=c.AuthenticationGeneration;
 Reject(()=>Call(c,"PreflightAuthentication",Basic() with{ConfiguredEquipmentSha256=new string('f',64)}),"configured_equipment_auth_reply");
 Check(Same(c,before)&&c.ScopeEpoch==epoch&&c.AuthenticationGeneration==generation,"late_equipment_failure_publishes_no_partial_decision_or_scope_retirement");
 Reject(()=>Call(c,"PreflightAuthentication",Basic() with{TaskFlowCatalogIdentity=new string('a',64)}),"mobile_task_flow_authentication");
 Check(Same(c,before),"task_domain_failure_preserves_all_old_capability_fields");
 Reject(()=>Call(c,"PreflightAuthentication",Basic() with{RootMedicineSelectedVersion=2}),"root_medicine_unrequested_version");
 Check(Same(c,before),"medicine_failure_preserves_all_old_capability_fields");
 Reject(()=>Call(c,"PreflightAuthentication",Basic() with{GsNpcHealthAcceptedVersion=2}),"mobile_gs_npc_health_not_accepted");
 Check(Same(c,before),"npc_failure_preserves_all_old_capability_fields");
 Call(c,"ResetAuthenticationCapabilities");
 Check(CapabilityFields().All(f=>!(bool)f.GetValue(c)!)&&(int)Get(c,"_rootMedicineVersion")! ==1&&Get(c,"_taskFlowIdentity") is null&&c.AcceptedTaskFlowVersion==0,"explicit_auth_reset_clears_every_auth_bool_and_task_identity");
}
using(var c=Root()){
 foreach(int version in new[]{44,45,46}){
  var before=Snapshot(c);var decision=Call(c,"PreflightAuthentication",RootReply(version));
  Check(Same(c,before),"catalog_"+version+"_pure_preflight");
  Call(c,"CommitAuthentication",decision);
  Check((bool)Get(c,"_bladeRootCombatAccepted")!&&(bool)Get(c,"_rootMedicineAccepted")!&&(int)Get(c,"_rootMedicineVersion")! ==2&&(bool)Get(c,"_configuredEquipmentAccepted")!,"catalog_"+version+"_commits_matching_root_domains");
  Check((int)Get(c,"_acceptedRootCatalogVersion")! ==version,"committed_exact_catalog");
  Call(c,"ValidateAuthenticatedRootCatalog",version);
  foreach(int wrong in new[]{44,45,46}.Where(v=>v!=version))Reject(()=>Call(c,"ValidateAuthenticatedRootCatalog",wrong),MobilePlayerRootExtensionContract.UpgradeError);
  Call(c,"RetireScope");
  Check((int)Get(c,"_acceptedRootCatalogVersion")! ==version,"normal_map_retire_preserves_auth_catalog");
  Call(c,"ResetAuthenticationCapabilities");
  Check((int)Get(c,"_acceptedRootCatalogVersion")! ==0,"auth_reset_clears_catalog");
  Reject(()=>Call(c,"ValidateAuthenticatedRootCatalog",version),MobilePlayerRootExtensionContract.UpgradeError);
 }
 Reject(()=>Call(c,"PreflightAuthentication",RootReply(43)),MobilePlayerRootExtensionContract.UpgradeError);
 Check(MobileBladeManaV2Contract.AcceptsClientCatalog(true,false,44)&&!MobileBladeManaV2Contract.AcceptsClientCatalog(true,true,44)&&MobileBladeManaV2Contract.AcceptsClientCatalog(true,true,45),"server_v1_accepts44_v2_requires45");
}

// V1 wire extension omission. Full baseline byte-golden comparisons remain part
// of the individual lane legacy-reader suites; these assertions cover composition.
foreach(object value in new object[]{new AuthRequest(),new ResumeRequest(),new AuthResult()}){
 var bytes=WireJson.Encode(value);using var json=JsonDocument.Parse(bytes);
 string[] extensions={"rootMedicineMaxVersion","rootMedicineSelectedVersion","gsNpcHealthVersion","gsNpcHealthAcceptedVersion","gsNpcHealthDomainV2","configuredEquipmentSha256","taskFlowVersion","taskFlowVersionAccepted","taskFlowCatalogIdentity","taskFlowExperienceDomain"};
 Check(extensions.All(k=>!json.RootElement.TryGetProperty(k,out _)),value.GetType().Name+"_v1_omits_all_five_lane_extensions");
}

int legacyIndex=Array.IndexOf(args,"--legacy-shared");
if(legacyIndex>=0&&legacyIndex+1<args.Length){
 string legacyPath=Path.GetFullPath(args[legacyIndex+1]);
 Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(legacyPath))).Equals("20d445cc4b77ec6897b91ebf88fae5b786abf526bbbaba6e24ecbbcba2981363",StringComparison.OrdinalIgnoreCase),"trusted_260_reference_sha256");
 var legacyContext=new AssemblyLoadContext("verified-260-wire-reference",isCollectible:true);
 try{
  var assembly=legacyContext.LoadFromAssemblyPath(legacyPath);
  var encoder=assembly.GetType("Jianxia2.Shared.WireJson")!.GetMethod("Encode")!;
  foreach(object current in new object[]{new AuthRequest(),new ResumeRequest(),new AuthResult()}){
   var type=assembly.GetType(current.GetType().FullName!)!;
   byte[] legacy=(byte[])encoder.MakeGenericMethod(type).Invoke(null,new[]{Activator.CreateInstance(type)})!;
   Check(legacy.SequenceEqual(WireJson.Encode(current)),current.GetType().Name+"_exact_default_v1_bytes_equal_260_assembly");
  }
 }finally{legacyContext.Unload();}
}else Console.WriteLine("NOT_RUN exact 260 byte reference: pass --legacy-shared verified-260/Jianxia2.Shared.dll");

// Real production receive loop over TCP; tests do not call HandleControl to
// bypass its Pump exception handling or its success publication boundary.
await using(var h=await Harness.Create()){
 string id=h.Client.SendControl(Op.AuthLogin,new AuthRequest{Username="fixture",Password="test-only-password"});
 await h.ReadRequest();
 foreach(var f in CapabilityFields())f.SetValue(h.Client,true);
 Set(h.Client,"_acceptedRootCatalogVersion",46);Set(h.Client,"_taskFlowIdentity",new string('a',64));Set(h.Client,"_rootMedicineVersion",2);
 Set(h.Client,"_selectingCharacter",7u);Set(h.Client,"_selectionAccepted",true);
 var hero=ObjGuid.Create(7,11);var map=InstGuid.Create(1,8,1);
 var oldScope=new New_OrdinaryRenderScope(hero,map,2,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true,allowCombatNpc:true);
 Set(h.Client,"<OrdinaryScope>k__BackingField",oldScope);
 Set(h.Client,"<EnteredMap>k__BackingField",new PlayerEnterMap(hero,map,default,new(0,0,1)));
 var ownerType=typeof(MobileBootstrapClient).GetNestedType("SelectedWorldOwner",BindingFlags.NonPublic)!;
 Set(h.Client,"_worldOwner",Activator.CreateInstance(ownerType,h.Client.InstanceId,h.Client.ConnectionGeneration,h.Client.AuthenticationGeneration,hero));
 long generation=h.Client.AuthenticationGeneration;
 await h.Send(Basic(id) with{ConfiguredEquipmentSha256=new string('f',64)});
 await h.PumpUntil(()=>h.Client.Phase==MobileBootstrapPhase.Failed);
 Check(h.Client.Failure=="configured_equipment_auth_reply","pump_late_domain_failure_is_exact");
 Check(h.Client.ControlReplies.Count==0&&h.Client.AuthenticationGeneration==generation,"failed_reply_not_published_or_success_generation_incremented");
 Check(CapabilityFields().All(f=>!(bool)f.GetValue(h.Client)!)&&h.Client.AcceptedTaskFlowVersion==0&&(int)Get(h.Client,"_rootMedicineVersion")! ==1,"pump_fail_clears_all_auth_capabilities");
 Check(Get(h.Client,"_worldOwner") is null&&(uint)Get(h.Client,"_selectingCharacter")! ==0&&!(bool)Get(h.Client,"_selectionAccepted")!&&h.Client.OrdinaryScope is null&&h.Client.EquipmentState is null&&h.Client.EnteredMap is null&&h.Client.HeroAttributes is null,"pump_fail_clears_world_selection_and_projection_owners");
 h.Client.Pump();Check(h.Client.ControlReplies.Count==0,"failed_pump_cannot_publish_late_success");
}
await using(var h=await Harness.Create()){
 string id=h.Client.SendControl(Op.AuthLogin,new AuthRequest{Username="fixture",Password="test-only-password"});await h.ReadRequest();
 long generation=h.Client.AuthenticationGeneration,scope=h.Client.ScopeEpoch;
 await h.Send(Basic(id));await h.PumpUntil(()=>h.Client.ControlReplies.Count==1);
 Check(h.Client.Phase==MobileBootstrapPhase.Authenticated&&h.Client.AuthenticationGeneration==generation+1&&h.Client.ScopeEpoch==scope+1,"success_commits_one_generation_and_one_scope_retirement");
 Check(h.Client.ControlReplies.TryDequeue(out var published)&&published.Value is AuthResult{Success:true,Token:"fixture-not-a-real-token"},"token_only_visible_in_verified_success_reply");
 await h.Send(Basic(id));await Task.Delay(30);h.Client.Pump();
 Check(h.Client.ControlReplies.Count==0&&h.Client.AuthenticationGeneration==generation+1&&h.Client.ScopeEpoch==scope+1,"duplicate_late_auth_cannot_recommit_or_republish");
 Set(h.Client,"_taskFlowIdentity",new string('a',64));Set(h.Client,"_acceptedRootCatalogVersion",46);Set(h.Client,"_starter261Accepted",true);Set(h.Client,"_configuredEquipmentAccepted",true);
 h.Client.SendControl(Op.Logout,new EmptyRequest());
 Check(CapabilityFields().All(f=>!(bool)f.GetValue(h.Client)!)&&Get(h.Client,"_taskFlowIdentity") is null&&(int)Get(h.Client,"_acceptedRootCatalogVersion")! ==0,"logout_resets_auth_independently_of_scope");
 h.Client.Disconnect();Check(CapabilityFields().All(f=>!(bool)f.GetValue(h.Client)!),"disconnect_resets_auth");
}
Console.WriteLine("FINALPASS SkillCostDomainClientAuthentication "+checks);

sealed class Harness:IAsyncDisposable{
 public MobileBootstrapClient Client{get;}=new(monotonicMilliseconds:()=>0);
 private readonly TcpListener listener=new(IPAddress.Loopback,0);private TcpClient peer=null!;
 public static async Task<Harness>Create(){var h=new Harness();h.listener.Start();var accept=h.listener.AcceptTcpClientAsync();if(!await h.Client.ConnectAsync("127.0.0.1",((IPEndPoint)h.listener.LocalEndpoint).Port))throw new IOException("connect");h.peer=await accept;return h;}
 public async Task ReadRequest(){using var timeout=new CancellationTokenSource(3000);if(await FrameCodec.ReadAsync(peer.GetStream(),timeout.Token) is null)throw new IOException("closed");}
 public Task Send(AuthResult value)=>FrameCodec.WriteJsonAsync(peer.GetStream(),Op.AuthResult,value);
 public async Task PumpUntil(Func<bool>ready){var until=DateTime.UtcNow.AddSeconds(3);while(!ready()&&DateTime.UtcNow<until){Client.Pump();await Task.Delay(5);}if(!ready())throw new TimeoutException("pump:"+Client.Phase+":"+Client.Failure);}
 public ValueTask DisposeAsync(){Client.Dispose();peer.Dispose();listener.Stop();return ValueTask.CompletedTask;}
}
