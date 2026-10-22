using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;
if(args.Length==2&&args[0]=="--v1-wire"){V1WireChecks.Print(JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(args[1]),BusinessStore.Json)!);return;}
if(args.Length==5&&args[0]=="--cold"){ColdHostChecks.Run(args[1],args[2],args[3],args[4]);return;}
if(args.Length!=4)throw new ArgumentException("source maps historical-generated-fixture-directory fresh-output");
string root=Path.GetFullPath(args[0]),fixture=Path.GetFullPath(args[2]),output=Path.GetFullPath(args[3]);
if(Directory.Exists(output))throw new IOException("fresh-output-required");Directory.CreateDirectory(output);
int checks=0;void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
NegativeChecks.ClientAuthentication(Check);
string fixturePath=Path.Combine(fixture,"business-world.json");byte[] original=File.ReadAllBytes(fixturePath);
var state=JsonSerializer.Deserialize<OnlineState>(original,BusinessStore.Json)!;
uint id=state.MobileMetricRecords.Single(p=>p.Value.RootMedicine?.Uses.Count==2).Key;
string legacy=JsonSerializer.Serialize(state.MobileMetricRecords[id].RootMedicine,BusinessStore.Json);
string username=state.Characters[id].Account,password=Guid.NewGuid().ToString("N");var credentials=PasswordCredentials.Create(password);
state.Accounts[username].Salt=credentials.Salt;state.Accounts[username].PasswordHash=credentials.Hash;
// Explicit NEW test initial condition, only a private generated-fixture clone. No production player domain change.
var m=state.MobileMetricRecords[id];state.MobileMetricRecords[id]=m with{Resources=m.Resources with{Hp=1,Mp=0}};state.AdventurePlayers[id].Hp=1;
BusinessStore.Validate(state);
string save=Path.Combine(output,"save");Directory.CreateDirectory(save);
File.WriteAllBytes(Path.Combine(save,"business-world.json"),JsonSerializer.SerializeToUtf8Bytes(state,BusinessStore.Json));
File.Copy(Path.Combine(fixture,"mobile-bootstrap-save.json"),Path.Combine(save,"mobile-bootstrap-save.json"));
string sourceDir=MobileMedicineDefinitionRegistry.DirectoryPath,indexPath=Path.Combine(sourceDir,"execution-profiles.v2.json");byte[] originalIndex=File.ReadAllBytes(indexPath);
byte[] source=File.ReadAllBytes(Path.Combine(sourceDir,"usable.txt"));Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
var rows=enc.GetString(source).Split('\n');foreach(string tuple in new[]{"42","45"})for(int i=0;i<rows.Length;i++){string ending=rows[i].EndsWith('\r')?"\r":"";var c=rows[i].TrimEnd('\r').Split('\t');if(c.Length==30&&c[1]=="1"&&c[2]=="0"&&c[3]==tuple){c[8]=c[12]=tuple=="42"?"61":"62";rows[i]=string.Join('\t',c)+ending;}}
byte[] changed=enc.GetBytes(string.Join('\n',rows));string sha=Convert.ToHexString(SHA256.HashData(changed)).ToLowerInvariant();string changedPath=Path.Combine(sourceDir,"NEW-test-percent.txt");File.WriteAllBytes(changedPath,changed);
File.WriteAllText(indexPath,JsonSerializer.Serialize(new{Version=2,ActiveSourceSha256=sha,Sources=new[]{new{Sha256=MobileMedicineSource.Sha256,File="usable.txt",Kind="GS"},new{Sha256=sha,File="NEW-test-percent.txt",Kind="NEW"}}}));
var clock=new TestClock();clock.SetUtc(DateTimeOffset.FromUnixTimeMilliseconds(MobileRootWeaponExtensionPolicy.CommittedTimeHighWatermark(state,id)+10000));
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),business=Path.Combine(root,"server-business/ModernLua/data/npc-learning");
MobileBootstrapOptions Options()=>MobileBootstrapLaunch.Parse(["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),"--business-data",business,"--maps",args[1],"--data-dir",save,"--adventure-navigation",east,"--mobile-navigation",west,"--mobile-bounded-portal-lifetime","true","--mobile-multicorner-path","true","--mobile-blade-root-endurance","true"])!;
BusinessServer Host()=>new(new(business,save,args[1],0,AdventureNavigationPath:east,MobileBootstrap:Options()),clock);
var host=Host();long ms=0;bool advanceClock=true;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,enableMultiCornerPath:true,enableBladeRootEndurance:true,monotonicMilliseconds:()=>ms);
void Until(Func<bool> done,string label){long deadline=Environment.TickCount64+20000;while(true){if(advanceClock)clock.Advance(5);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>deadline)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure+":"+host.MobileAdmissionDiagnostics.LastFailure+":"+client.RootMedicine.Error);Thread.Sleep(1);}}
T Call<T>(ushort op,Versioned request)where T:Versioned{string requestId=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==requestId)value=(T)r.Value;return value is not null;},"control");return value!;}
void Medicine(Func<bool> action,string label){Check(action(),label+"-submitted");Until(()=>!client.RootMedicine.Pending&&client.RootMedicine.State is MobileMedicineLoadState.Ready or MobileMedicineLoadState.Error,label);Check(client.RootMedicine.State==MobileMedicineLoadState.Ready,label+"-confirmed:"+client.RootMedicine.Error);}
try
{
 Check(MobileMedicineDefinitionRegistry.Active().Select(x=>x.Percent).SequenceEqual(new[]{61,62}),"full-row NEW configuration loaded without consumer code edits");
 host.StartAsync().GetAwaiter().GetResult();NegativeChecks.LegacyAdmission(host,username,password,Check);Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"actual TCP connected");
 var auth=Call<AuthResult>(Op.AuthLogin,new AuthRequest{Username=username,Password=password});Check(auth.Success&&auth.RootMedicineSelectedVersion==2,"server negotiated execution v2");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"saved role selected");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"map44");Check(client.CompleteMapLoad(client.ScopeEpoch),"map45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"map82");
 Until(()=>!client.NativeClock.Pending,"clock idle");long pong=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>pong,"clock fence");
 Medicine(client.TryRequestRootMedicineState,"initial medicine state");Check(client.RootMedicine.Value is{PolicyVersion:2,Hp:1,Mp:0},"actual initial resources and v2 state");
 var hp=client.RootMedicine.Value!.Items.Single(x=>x.SourceInstanceId==4);Medicine(()=>client.TryUseRootMedicine(hp),"HP61 TCP use");
 var first=host.Store.State.MobileMetricRecords[id].RootMedicine!;Check(first.Version==2&&first.ExecutionV2!.Uses.Single().HpAfter==65&&first.ExecutionV2.Uses.Single().Execution!.Percent==61,"StageUse and receipt use61 not old63");
 Check(client.Presentation.CurrentHp==65&&client.Presentation.CurrentMp==0&&client.RootMedicine.Value!.Hp==65,"Registry85 and real client agree65");
 var mp=client.RootMedicine.Value!.Items.Single(x=>x.SourceInstanceId==6);Medicine(()=>client.TryUseRootMedicine(mp),"MP62 TCP use");
 var owner=host.Store.State.MobileMetricRecords[id].RootMedicine!;Check(owner.ExecutionV2!.Uses.Last().MpAfter==68&&client.Presentation.CurrentMp==68,"actual mana68 not old66");
 Check(JsonSerializer.Serialize(owner with{Version=1,Revision=owner.ExecutionV2.LegacyRevision,ExecutionV2=null},BusinessStore.Json)==legacy,"legacy record bytes reconstructed exactly unchanged");
 Check(owner.Uses.Count==2&&owner.ExecutionV2.Uses.Count==2&&MobileRootMedicinePolicy.HpUsed(host.Store.State,id)==2&&MobileRootMedicinePolicy.MpUsed(host.Store.State,id)==2,"both ledgers share quota and inventory projection");
 // Activation may change, but an already-issued permit may not borrow the new effect.
 byte[] configuredIndex=File.ReadAllBytes(indexPath),beforeRejectedDisk=File.ReadAllBytes(Path.Combine(save,"business-world.json"));string beforeRejectedState=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);bool switched=false;
 advanceClock=false;host.BeforeOutboundWriteForTest=(op,cancellation)=>{if(op==MobileRootMedicineContract.Reply&&!switched){switched=true;File.WriteAllText(indexPath,JsonSerializer.Serialize(new{Version=2,ActiveSourceSha256=MobileMedicineSource.Sha256,Sources=new[]{new{Sha256=MobileMedicineSource.Sha256,File="usable.txt",Kind="GS"},new{Sha256=sha,File="NEW-test-percent.txt",Kind="NEW"}}}));}return Task.CompletedTask;};
 Check(client.TryUseRootMedicine(client.RootMedicine.Value!.Items.Single(x=>x.SourceInstanceId==4)),"captured epoch use submitted");Until(()=>!client.RootMedicine.Pending,"stale execution epoch");
 Check(switched&&client.RootMedicine.Error=="root_medicine_execution_changed","actual88 rejects changed trusted activation after authorization");
 Check(beforeRejectedState==JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)&&beforeRejectedDisk.SequenceEqual(File.ReadAllBytes(Path.Combine(save,"business-world.json"))),"epoch failure leaves whole live and disk state untouched");
 host.BeforeOutboundWriteForTest=null;File.WriteAllBytes(indexPath,configuredIndex);advanceClock=true;Medicine(client.TryRequestRootMedicineState,"restore configured execution state");
 NegativeChecks.Store(host.Store.State,id,client.RootMedicine.Value!,Check);
 NegativeChecks.Authentication(host,clock,save,username,password,auth.Token!,Check);
 string committed=JsonSerializer.Serialize(host.Store.State,BusinessStore.Json);host.DisposeAsync().AsTask().GetAwaiter().GetResult();
 host=Host();Check(JsonSerializer.Serialize(host.Store.State,BusinessStore.Json)==committed,"cold Host reconstructs mixed ledger without rewriting history");
 BusinessStore.Validate(host.Store.State);Check(host.Store.State.MobileMetricRecords[id].Resources is{Hp:65,Mp:68},"cold saved resources65/68");
 host.DisposeAsync().AsTask().GetAwaiter().GetResult(); // Release the exclusive save lock before another process opens it.
 var start=new System.Diagnostics.ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true,UseShellExecute=false};
 foreach(string argument in new[]{System.Reflection.Assembly.GetExecutingAssembly().Location,"--cold",root,args[1],save,Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(committed)))})start.ArgumentList.Add(argument);
 using(var process=System.Diagnostics.Process.Start(start)!){string stdout=process.StandardOutput.ReadToEnd(),stderr=process.StandardError.ReadToEnd();process.WaitForExit();if(process.ExitCode!=0)throw new Exception("cold child: "+stderr);Check(stdout.Contains("PASS distinct-process actual Host"),"distinct OS process actual Host cold read");}
 Check(original.SequenceEqual(File.ReadAllBytes(fixturePath)),"original generated fixture never written");
 Console.WriteLine($"FINALPASS RootMedicineV2Tcp {checks}; actual StageUse TCP Registry client receipt cold Host; source fixture remains private");
}
finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();File.WriteAllBytes(indexPath,originalIndex);}
