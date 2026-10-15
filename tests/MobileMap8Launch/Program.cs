using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),maps=Path.GetFullPath(args[1]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");Directory.CreateDirectory(output);
int checks=0;void Check(bool v,string name){checks++;if(!v)throw new Exception("ASSERT:"+name);}
void Reject(Action a,string name){try{a();}catch(InvalidDataException){Check(true,name);return;}throw new Exception("ASSERT: not rejected "+name);}
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
string east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
Check(NewMobileMetricProfile.HashFor(MobileMapDefinition.Default,true)==NewMobileRepeatedMetricProfile.Hash,"default policy hash unchanged");
Check(NewMobileMetricProfile.HashFor(MobileMapDefinition.Resolve(8),true)!=NewMobileRepeatedMetricProfile.Hash,"map8 independent policy hash");
foreach(uint mapId in new uint[]{25,8})
{
 var map=MobileMapDefinition.Resolve(mapId);var audience=MobileBootstrapAudience.GodotCanonicalCreatureRepeatedAdmission;
 string save=Path.Combine(output,"map"+mapId);MobileBootstrapLaunch.PrepareSaveDirectory(save,audience,mapId);
 Reject(()=>MobileBootstrapLaunch.PrepareSaveDirectory(save,audience,mapId==8?25u:8u),"opposite map save marker refused");
 var clock=new TestClock();
 BusinessServerOptions Options()=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,maps,0,AdventureNavigationPath:east,
  MobileBootstrap:new(projection,Audience:audience,MobileMapId:mapId,MobileNavigationPath:mapId==8?west:null));
 var host=new BusinessServer(Options(),clock);
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,monotonicMilliseconds:()=>0);
 NewMobileRuntimeRegistry? registry=null;NewMobileRuntimeHandle? handle=null;
 host.BeforeMobilePlayerPublishForTest=(r,h)=>{registry=r;handle=h;};
 void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
 T Call<T>(ushort op,Versioned req)where T:Versioned {string id=client.SendControl(op,req);T? result=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var reply))if(reply.RequestId==id)result=(T)reply.Value;return result is not null;},"control"+op);return result!;}
 void Fence(){int n=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"fence");}
 void Frame(){clock.Advance(56);host.PollMobileBootstrapOnce();Fence();}
 uint id=0;MetricPoint saved=default;
 try
 {
  host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");
  Check(Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="m"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"auth");
  var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="地图测试",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
  Check(created.Accepted&&created.Saved,"creation:"+created.Code);id=created.CharacterId;
  Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"selection");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");
  Check(client.Presentation.Map!.InstanceGuid.MapId==mapId&&client.Presentation.Map.ResourceMapId==map.ResourceMapId,"44 actual map bundle");
  Check(client.CompleteMapLoad(client.ScopeEpoch),"45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Hero is not null&&client.RepeatedPath is not null,"42/Hero");Fence();
  var initial=registry!.CaptureMetric(handle!);Check(initial.WorldPolicy==map.WorldPolicy,"runtime world policy");
  if(mapId==8)Check(initial.State.Position==new MetricPoint(map.SpawnX,map.SpawnZ),"map8 canonical spawn");
  var nav=NavigationMesh.Load(mapId==8?west:east);client.RepeatedPath!.SetNavigation(nav);
  Until(()=>client.RepeatedPath.CanClick,"speed56");
  var origin=initial.State.Position;Vector3f? target=null;
  foreach(double dx in new[]{.5,-.5,0})foreach(double dz in new[]{0,.5,-.5})
  {if(dx==0&&dz==0)continue;var p=new Vector3f((float)(origin.X+dx),0,(float)(origin.Z+dz));if(nav.ContainsSegment(new((float)origin.X,0,(float)origin.Z),new(p.X,0,p.Z))){target=p;break;}}
  Check(target is not null&&client.RequestRepeatedPath(target.Value),"real walk request");Fence();
  for(int i=0;i<12;i++)Frame();var moved=registry.CaptureMetric(handle!);Check(moved.State.Position!=origin,"server metric moved");
  Check(MobileMetricStorePolicy.Mirror(moved.State.Position,map).Map==map.SourceGsMapId,"selected business world mirror");
  if(mapId==8)Check(client.ObservedOpcodes.Count(x=>x==82)==1&&client.Presentation.Npcs.Count==0&&client.OrdinaryScope is null,"map8 only Hero no25NPC");
  saved=moved.State.Position;Check(Call<ActionResult>(Op.CharacterLeave,new EmptyRequest()).Success,"leave checkpoint");
 }
 finally{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 using(var doc=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(save,"business-world.json"))))
 {var record=doc.RootElement.GetProperty("MobileMetricRecords").GetProperty(id.ToString());Check(record.GetProperty("WorldPolicy").GetString()==map.WorldPolicy,"durable world policy");}
 var reopened=new BusinessServer(Options(),clock);reopened.DisposeAsync().AsTask().GetAwaiter().GetResult();Check(true,"same bundle reopen");
 if(mapId==8)Reject(()=>{var wrong=new BusinessServer(Options() with {MobileBootstrap=new(projection,Audience:audience)},clock);wrong.DisposeAsync().AsTask().GetAwaiter().GetResult();},"map8 state rejects map25 host even without marker helper");
}
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,scope="real TCP map25/map8 creation44/45/42/Hero/repeated movement/save reopen; no full renderer or runtime cross-map travel"}));
