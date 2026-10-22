using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
if(args.Length==5&&args[0]=="--cold"){ColdChecks.Run(args[1],args[2],args[3],args[4]);return;}
if(args.Length is<4 or>5)throw new ArgumentException("source maps private-synthetic-fixture fresh-output [percent]");
string root=Path.GetFullPath(args[0]),fixture=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);int percent=args.Length==5?int.Parse(args[4]):66;
if(Directory.Exists(output))throw new IOException("fresh-output-required");Directory.CreateDirectory(output);
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
string Json<T>(T value)=>JsonSerializer.Serialize(value,BusinessStore.Json);OnlineState Clone(OnlineState s)=>JsonSerializer.Deserialize<OnlineState>(Json(s),BusinessStore.Json)!;
byte[] original=File.ReadAllBytes(Path.Combine(fixture,"business-world.json"));var state=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;
uint id=state.MobileMetricRecords.Single(x=>x.Value.RootMedicine?.Uses.Count==2).Key;string username=state.Characters[id].Account,password=Guid.NewGuid().ToString("N");var credentials=PasswordCredentials.Create(password);state.Accounts[username].Salt=credentials.Salt;state.Accounts[username].PasswordHash=credentials.Hash;
var player=state.AdventurePlayers[id];var weapon=state.MobileTumoWeapons![id];long high=MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id);
string Hash(string s)=>ConfiguredWeaponCatalog.Hash(s);
// Pure synthetic setup grants the existing reserved 8/9 through their actual policy, not hand-written inventory.
var oldRequest=new MobileRootWeaponGrantRequest(id,player.CharacterGeneration,Hash("262-legacy-root"),Hash("262-legacy-root-request"),high+1,player.CreatedUtc.ToUnixTimeMilliseconds(),player.Revision,state.Gameplay.Actors[id].Revision,weapon.Revision,player.Revision,high);
var oldGrant=MobileRootWeaponExtensionPolicy.StageGrant(weapon,player.Inventory,oldRequest,MobileRootWeaponExtensionPolicy.CompleteIdentifiers(MobileWeaponSupplyPolicy.AllIdentifiers(state),MobileRootWeaponExtensionPolicy.AllMedicineGrantIdentities(state)),true,MobileRootMedicinePolicy.Items(state,id).Select(i=>i.SourceInstanceId));
state.MobileTumoWeapons[id]=oldGrant.Owner;player.Inventory=oldGrant.Inventory;player.Revision=oldGrant.PlayerRevision;
string key="gs-0-3-10005-base-blade-v1";var approval=ConfiguredWeaponGrantApproval.Authorize(id,player.CharacterGeneration,key,new HashSet<uint>{id},new HashSet<string>{key},2);
var firstWeapon=ConfiguredWeaponPolicy.StageGrant(state,approval,Hash("262-weapon-before"),Hash("262-weapon-request-before"),high+2);
Check(firstWeapon.Instance.SourceInstanceId==10,"existing configured weapon allocates10 after reserved8/9");
var metric=state.MobileMetricRecords[id];state.MobileMetricRecords[id]=metric with{Resources=metric.Resources with{Hp=1,Mp=0}};player.Hp=1;BusinessStore.Validate(state);
string save=Path.Combine(output,"save");Directory.CreateDirectory(save);File.WriteAllBytes(Path.Combine(save,"business-world.json"),JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));File.Copy(Path.Combine(fixture,"mobile-bootstrap-save.json"),Path.Combine(save,"mobile-bootstrap-save.json"));
string dir=ConfiguredMedicineCatalog.DirectoryPath,indexPath=Path.Combine(dir,"configured-supply.v3.json");byte[] originalIndex=File.ReadAllBytes(indexPath);var index=JsonNode.Parse(originalIndex)!;
byte[] source=File.ReadAllBytes(Path.Combine(dir,"usable.txt"));Check(Convert.ToHexString(SHA256.HashData(source)).ToLowerInvariant()==MobileMedicineSource.Sha256,"full original usable source anchor");
if(percent!=66)
{
 Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);var rows=enc.GetString(source).Split('\n');int changed=0;
 for(int i=0;i<rows.Length;i++){string ending=rows[i].EndsWith('\r')?"\r":"";var c=rows[i].TrimEnd('\r').Split('\t');if(c.Length==30&&c[1]=="1"&&c[2]=="0"&&c[3]=="422"){c[8]=c[12]=percent.ToString();rows[i]=string.Join('\t',c)+ending;changed++;}}
 Check(changed==1,"configuration mutation preserves full row and all other identities");var bytes=enc.GetBytes(string.Join('\n',rows));string sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(dir,"NEW-test-usable262.txt"),bytes);
 var policy=JsonNode.Parse(File.ReadAllBytes(Path.Combine(dir,"NEW-single-percent-policy.v3.json")))!;policy["SourceKind"]="NEW";policy["SourceSha256"]=sha;policy["SourceFile"]="NEW-test-usable262.txt";
 byte[] pb=Encoding.UTF8.GetBytes(policy.ToJsonString());string ph=Convert.ToHexString(SHA256.HashData(pb)).ToLowerInvariant();File.WriteAllBytes(Path.Combine(dir,"NEW-test-policy262.json"),pb);index["Policies"]!.AsArray().Add(new JsonObject{["Sha256"]=ph,["File"]="NEW-test-policy262.json"});index["ActivePolicySha256"]=ph;
}
index["Enabled"]=true;File.WriteAllText(indexPath,index.ToJsonString());
var clock=new TestClock();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id)+10000));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
MobileBootstrapOptions Options()=>MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])!;
BusinessServer Host()=>new(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:Options()),clock);
var host=Host();long ms=0;bool advance=true;using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>ms);
void Until(Func<bool> done,string label){long deadline=Environment.TickCount64+25000;while(true){if(advance)clock.Advance(5);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(client.Phase==MobileBootstrapPhase.Failed||Environment.TickCount64>deadline)throw new Exception(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":"+client.RootMedicine.Error);Thread.Sleep(1);}}
T Call<T>(ushort op,Versioned req)where T:Versioned{string rid=client.SendControl(op,req);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==rid)value=(T)r.Value;return value is not null;},"control");return value!;}
void Medicine(Func<bool> action,string label){Check(action(),label+" submitted");Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error,label);Check(client.RootMedicine.State==MobileMedicineLoadState.Ready&&client.RootMedicine.Error=="",label+" confirmed:"+client.RootMedicine.Error);}
MobileRootMedicineReply AwaitServerReply(string requestId)
{
 var field=typeof(BusinessServer).GetField("_mobileRootMedicineSessions",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!;long deadline=Environment.TickCount64+10000;
 while(Environment.TickCount64<deadline){host.PollMobileBootstrapOnce();var sessions=(System.Collections.IDictionary)field.GetValue(host)!;foreach(var session in sessions.Values){var requests=(System.Collections.IDictionary)session!.GetType().GetField("Requests",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)!.GetValue(session)!;if(requests.Contains(requestId))return ((string Hash,MobileRootMedicineReply Reply))requests[requestId]! is var result?result.Reply:throw new Exception();}Thread.Sleep(1);}throw new Exception("server interleaving timeout");
}
MobileRootMedicineRequest RawRequest(MobileRootMedicineState view,string action,MobileRootMedicineItem? item=null)=>new(){RequestId=Guid.NewGuid().ToString("N"),Action=action,CharacterId=id,Generation=view.Generation,MovementSession=view.MovementSession,MapId=view.MapId,ExpectedMedicineRevision=view.Revision,ExpectedPlayerRevision=view.PlayerRevision,ExecutionVersion=3,DefinitionSha256=action=="configured-supply"?view.ConfiguredOffer!.DefinitionSha256:view.ExecutionDefinitions!.Single(d=>MobileRootMedicineV2Contract.Matches(d,item)).DefinitionSha256,Item=item};
AuthResult Reconnect(string label,int consumed)
{
 client.Disconnect();host.PollMobileBootstrapOnce();host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=Host();host.StartAsync().GetAwaiter().GetResult();
 Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),label+" cold TCP connects");var a=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(a.Success&&a.RootMedicineSelectedVersion==3,label+" owner3 negotiates cap3");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,label+" full equipment view selection");Until(()=>client.Phase==MobileBootstrapPhase.Loading,label+" map44");Check(client.CompleteMapLoad(client.ScopeEpoch),label+" map45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,label+" map82");Until(()=>!client.NativeClock.Pending,label+" clock idle");long pong=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>pong,label+" clock fence");Medicine(client.TryRequestRootMedicineState,label+" restored view");
 Check(client.RootMedicine.Value is{ExecutionOwnerVersion:3,ExecutionPhase:"configured",CanSupplyConfigured:false} value&&value.ConfiguredUsed==consumed&&value.ConfiguredGrant is not null&&value.Items.Count(i=>i.SourceInstanceId>=10)==1-consumed,label+" lifetime and epoch never downgrade");
 Check(client.EquipmentState!.Items.Any(i=>i.Guid==firstWeapon.Instance.Guid)&&client.EquipmentState.Items.All(i=>i.Guid!=MobileRootMedicineV3Contract.Wire(id)),label+" equipment keeps proven weapon10 and excludes only proven medicine11");return a;
}
try
{
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP connected");var auth=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.RootMedicineSelectedVersion==3,"explicit cap3 negotiation");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"mixed existing inventory selected");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");Check(client.CompleteMapLoad(client.ScopeEpoch),"map45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"map82");Until(()=>!client.NativeClock.Pending,"clock idle");long pong=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>pong,"clock fence");
 Medicine(client.TryRequestRootMedicineState,"initial v3 view");Check(client.RootMedicine.Value is{ExecutionPhase:"legacy",ExecutionOwnerVersion:1,ExecutionEpoch:0,ConfiguredGrant:null,CanSupplyConfigured:true},"explicit pregrant owner1 phase without changing saved owner");
 var beforePending=client.RootMedicine.Value!;string pendingState=Json(host.Store.State);byte[] pendingDisk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));
 Check(client.TryUseRootMedicine(beforePending.Items.Single(i=>i.SourceInstanceId==6)),"legacy MP permit queued over TCP");Check(!client.TrySupplyConfiguredRootMedicine(),"client refuses overlapping grant while use pending");
 var pendingGrant=RawRequest(beforePending,"configured-supply");client.Connection.SendAsync(MobileRootMedicineContract.Request,pendingGrant).GetAwaiter().GetResult();var pendingRejected=AwaitServerReply(pendingGrant.RequestId);
 Check(!pendingRejected.Accepted&&pendingRejected.Code==MobileRootMedicineContract.PendingError&&pendingState==Json(host.Store.State)&&pendingDisk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"real TCP grant during unconsumed old permit rejected without mutation");
 Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.State==MobileMedicineLoadState.Ready,"legacy MP completes after rejected overlap");Check(client.RootMedicine.Value is{ExecutionPhase:"legacy",ExecutionOwnerVersion:2,ExecutionEpoch:0,Mp:66},"pregrant uses exact v2 interpreter");
 var beforeGrant=client.RootMedicine.Value!;string frozen=Json(host.Store.State.MobileMetricRecords[id].RootMedicine);var oldWeaponLedger=host.Store.State.MobileTumoWeapons![id].ConfiguredEquipmentV2!;
 Check(client.TrySupplyConfiguredRootMedicine(),"NEW single lifetime grant submitted");var delayedUse=RawRequest(beforeGrant,"use",beforeGrant.Items.Single(i=>i.SourceInstanceId==4));client.Connection.SendAsync(MobileRootMedicineContract.Request,delayedUse).GetAwaiter().GetResult();var delayedRejected=AwaitServerReply(delayedUse.RequestId);
 Check(!delayedRejected.Accepted&&delayedRejected.Code==MobileRootMedicineContract.StaleError&&host.Store.State.MobileMetricRecords[id].RootMedicine!.ConfiguredV3!.Uses.Count==0,"real TCP delayed legacy request cannot append after configured grant");
 Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.State==MobileMedicineLoadState.Ready,"NEW single lifetime grant confirmed");var owner=host.Store.State.MobileMetricRecords[id].RootMedicine!;var grant=owner.ConfiguredV3!.Grant;var configured=client.RootMedicine.Value!;
 Check(grant.Item.SourceInstanceId==11&&owner.Version==3&&owner.ConfiguredV3.LegacyVersion==2&&configured.ExecutionEpoch==grant.RevisionAfter,"new grant11 atomically activates persistent owner3 epoch");
 Check(Json(owner with{Version=2,Revision=owner.ConfiguredV3.LegacyRevision,ConfiguredV3=null})==frozen,"old v1/v2 bytes and boundary digest unchanged");
 Check(host.Store.State.AdventurePlayers[id].Inventory.NextInstanceId==12&&host.Store.State.MobileTumoWeapons[id].ConfiguredEquipmentV2==oldWeaponLedger,"medicine advances global allocator without rewriting weapon ledger");
 Check(configured.ConfiguredGrant==grant&&grant.Name=="观音莲"&&grant.MaximumStack==999&&grant.SourceGrade==3&&grant.SourceCooldown==18&&grant.SourceEffect==199,"GS metadata retained separately from NEW1 permission");
 Check(!MobileRootMedicineV3Contract.Monotonic(configured,beforeGrant),"delayed legacy view cannot downgrade phase");
 Check(!MobileRootMedicineV3Contract.StateValid(configured with{ConfiguredGrant=null}),"cleared grant cannot imply legacy interpretation");
 string afterGrantState=Json(host.Store.State);byte[] afterGrantDisk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));long hpBeforeLate88=client.Presentation.CurrentHp!.Value,mpBeforeLate88=client.Presentation.CurrentMp!.Value;
 var lateOld88=MobileWorldCodec.EncodeItemUse(new(1,beforeGrant.Items.Single(i=>i.SourceInstanceId==6).Slot,1));client.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(lateOld88.Opcode,lateOld88.Payload)).GetAwaiter().GetResult();Until(()=>client.SystemAnnouncements.Contains("root_medicine_authorization_required"),"late old88 rejected after grant");
 Check(afterGrantState==Json(host.Store.State)&&afterGrantDisk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json")))&&client.Presentation.CurrentHp==hpBeforeLate88&&client.Presentation.CurrentMp==mpBeforeLate88,"late old88 cannot consume inventory or restore resources");Medicine(client.TryRequestRootMedicineState,"Registry view after rejected late88");Check(client.RootMedicine.Value!.Hp==hpBeforeLate88&&client.RootMedicine.Value.Mp==mpBeforeLate88,"native Registry unchanged after late88");configured=client.RootMedicine.Value!;
 V3NegativeChecks.Client(client,beforeGrant,configured,Check);
 auth=Reconnect("held configured medicine",0);
 index["Enabled"]=false;File.WriteAllText(indexPath,index.ToJsonString());
 Medicine(()=>client.TryUseRootMedicine(grant.Item),"new configured percent use");owner=host.Store.State.MobileMetricRecords[id].RootMedicine!;var used=owner.ConfiguredV3!.Uses.Single();int expected=1+105*percent/100;
 Check(used.Execution!.Percent==percent&&used.HpAfter==expected&&client.Presentation.CurrentHp==expected&&client.RootMedicine.Value!.Hp==expected,"StageUse TCP Registry85 client receipt percent"+percent);
 Check(client.RootMedicine.Value is{ExecutionPhase:"configured",ExecutionOwnerVersion:3,ConfiguredUsed:1,CanSupplyConfigured:false}&&owner.ConfiguredV3.Grant==grant&&!host.Store.State.AdventurePlayers[id].Inventory.Items.ContainsKey(11),"consumption retains lifetime grant and phase, removes only owned instance");
 auth=Reconnect("exhausted disabled configured medicine",1);
 Medicine(()=>client.TryUseRootMedicine(client.RootMedicine.Value!.Items.Single(i=>i.SourceInstanceId==4)),"old HP instance through v3 unified ledger");
 Medicine(()=>client.TryUseRootMedicine(client.RootMedicine.Value!.Items.Single(i=>i.SourceInstanceId==6)),"old MP instance through v3 unified ledger");
 Check(client.Presentation.CurrentHp==105&&client.Presentation.CurrentMp==110&&host.Store.State.MobileMetricRecords[id].RootMedicine!.ConfiguredV3!.Uses.Count==3,"legacy and dynamic effects share one new sequence with old maxima");
 string full=Json(host.Store.State);byte[] fullDisk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));Check(!client.TryUseRootMedicine(client.RootMedicine.Value!.Items.Single(i=>i.SourceInstanceId==4))&&full==Json(host.Store.State)&&fullDisk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"full resource rejection leaves live and disk unchanged");
 V3NegativeChecks.Run(host.Store.State,id,grant,beforeGrant,configured,Check);
 V3NegativeChecks.Authentication(host,save,username,password,auth.Token!,Check);
 var union=Clone(host.Store.State);var secondWeapon=ConfiguredWeaponPolicy.StageGrant(union,approval,Hash("262-weapon-after"),Hash("262-weapon-request-after"),MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(union,id)+1);BusinessStore.Validate(union);
 Check(secondWeapon.Instance.SourceInstanceId==12&&union.AdventurePlayers[id].Inventory.NextInstanceId==13&&union.MobileTumoWeapons![id].ConfiguredEquipmentV2!.NextInstanceId==13,"weapon after exhausted medicine allocates12 never reuses11");
 Check(union.AdventurePlayers[id].Inventory.Items.Keys.Order().SequenceEqual(new long[]{1,2,3,4,5,6,7,8,9,10,12}),"whole legacy plus dynamic inventory membership preserved");
 string committed=Json(host.Store.State);host.DisposeAsync().AsTask().GetAwaiter().GetResult();host=Host();Check(Json(host.Store.State)==committed,"actual Host cold read preserves v1/v2/v3 and consumed grant");BusinessStore.Validate(host.Store.State);host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 var start=new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};foreach(string a in new[]{System.Reflection.Assembly.GetExecutingAssembly().Location,"--cold",root,args[1],save,Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(committed)))})start.ArgumentList.Add(a);
 using(var process=System.Diagnostics.Process.Start(start)!){string stdout=process.StandardOutput.ReadToEnd(),stderr=process.StandardError.ReadToEnd();process.WaitForExit();Check(process.ExitCode==0&&stdout.Contains("PASS distinct-process"),"separate process cold validates v3:"+stderr);}
 Check(original.SequenceEqual(File.ReadAllBytes(Path.Combine(fixture,"business-world.json")))&&source.SequenceEqual(File.ReadAllBytes(Path.Combine(dir,"usable.txt"))),"synthetic input and full original source bytes unchanged");
 Console.WriteLine($"FINALPASS ConfiguredMedicineV3Tcp {checks} percent={percent}; no original GS cooldown or formula equivalence claim");
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();File.WriteAllBytes(indexPath,originalIndex);}
