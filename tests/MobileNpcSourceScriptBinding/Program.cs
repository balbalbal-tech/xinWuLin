using System.Reflection;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
foreach(var bad in new[]{(3,4),(2,5)})
{bool rejected=false;try{using var pool=new NewMobileRuntimeRegistry.SharedPlayerPool(bad.Item1,bad.Item2);}catch(ArgumentOutOfRangeException){rejected=true;}Check(rejected,"bounded Player2/ordinary4 capacity limits");}
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string nav=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileOrdinaryMapEntries Entries(BusinessServer h)=>(MobileOrdinaryMapEntries)typeof(BusinessServer).GetField("_mobileOrdinaryMaps",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(h)!;
foreach(bool enabled in new[]{false,true})
{
 string path=Path.Combine(output,enabled?"bounded":"legacy");MobileBootstrapLaunch.PrepareSaveDirectory(path,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
 var options=new MobileBootstrapOptions(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath),EnableBoundedPortalLifetimeTransfer:enabled);
 var clock=new TestClock();var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),path,args[1],0,AdventureNavigationPath:nav,MobileBootstrap:options),clock);
 var clients=new List<MobileBootstrapClient>();var handles=new List<(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
 host.BeforeMobilePlayerPublishForTest=(r,h)=>handles.Add((r,h));
 void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
 T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned{string id=c.SendControl(op,request);T? result=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)result=(T)r.Value;return result is not null;},"control");return result!;}
 var entries=Entries(host);var east=entries.ForMap(25).ToArray();var west=entries.ForMap(8).ToArray();
 Check(east.Length==(enabled?3:2)&&west.Length==1,"actual profile selected NPC count");
 Check(east[0].Creature.Guid.Uid==24849&&east[1].Creature.Guid.Uid==24848&&west[0].Creature.Guid.Uid==45132,"three original UID values unchanged");
 Check(east.Take(2).Concat(west).All(e=>e.SourceScript is null),"other NPC source script remains unbound");
 var learning=enabled?east.Single(e=>e.Creature.Guid.Uid==24860):null;
 if(learning is not null){var source=learning.SourceScript!;Check(source.ScriptId==0x4d26ea8f&&ReferenceEquals(source,learning.SourceScript),"actual root script ID and stable binding object");bool repeated=false;try{learning.Creature.BindFixedLearningSourceScript();}catch(InvalidOperationException){repeated=true;}Check(repeated,"duplicate binding rejected");Check(source.TemplateName=="村中少年"&&source.SourceMap==100&&source.SourceScriptX==1607&&source.SourceScriptY==2970,"original autoexec creation metadata");Check(source.ScriptPath==@"\script\中原二区\成都\npc\收耕学习.lua"&&ReferenceEquals(source.CreationIdentity,learning.CreationIdentity),"source script bound to exact actual creation");Check(((Recovered_NpcFreshConstruction)learning.Creature.InspectProjectedState().RootLifetime).CurrentIndexAt0c==4,"new actual pool fourth ordinary reservation");}
 try
 {
  host.StartAsync().GetAwaiter().GetResult();
  for(int i=0;i<2;i++)
  {
   var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);
   Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"auth");
   var create=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="Learning"+i,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(create.Accepted&&create.Saved,"actual create");
   Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=create.CharacterId}).Success,"select");Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.OrdinaryScope?.Registry.Count==(enabled?3:2),"actual82");
   Check(c.OrdinaryScope!.Entries.Select(e=>e.Guid.Uid).Order().SequenceEqual(east.Select(e=>e.Creature.Guid.Uid).Order()),"paired actual82 only selected real UIDs");
   if(enabled){var received=c.OrdinaryScope.Registry.FindController(ObjGuid.Create(24860,10))!;var body=(CreatureCreateBody)received.Snapshot().Body;Check(body.Unit.CharPrototypeId==1449&&body.Locatable.ModelId==4134&&body.Creature.NameOverride=="李丰收","actual82 original presentation identity");
    var isolated=new New_OrdinaryRenderScope(c.OrdinaryScope.Hero,c.OrdinaryScope.Instance,3,OrdinaryAdmissionPolicy.CanonicalCreatureV1,crossMapEntries:true);
    var packet=MobileWorldCodec.EncodeCreateObject(new(ObjGuid.Create(24860,10),body),isolated.Hero);isolated.Receive(packet);var old=isolated.Registry.FindController(ObjGuid.Create(24860,10))!;
    isolated.Receive(MobileWorldCodec.EncodeRemoveObject(old.Guid));isolated.Receive(packet);Check(!ReferenceEquals(old.CreationIdentity,isolated.Registry.FindController(old.Guid)!.CreationIdentity),"source real82 replay after83 has new exact creation");
    var western=new New_OrdinaryRenderScope(isolated.Hero,InstGuid.Create(1,8,1),1,OrdinaryAdmissionPolicy.CanonicalCreatureV1,allowWestCreature:true,crossMapEntries:true);Check(western.AllowsCreature(ObjGuid.Create(45132,10))&&!western.AllowsCreature(ObjGuid.Create(24860,10)),"map8 strict original single NPC table");
   }
  }
  if(enabled){Check(handles.Count==2,"two actual players");for(int i=0;i<2;i++){var (r,h)=handles[i];var b=r.InspectPlayerBacking(h);Check(b.PlayerPoolIndex==i+1&&b.NpcPoolIndex==i+5,"separate Player2 and NPC6 indices");var npc=(Recovered_NpcFreshConstruction)b.NpcLifetime;Check(npc.CurrentIdentityAt08>=0x40000000,"avatar sourceUID high domain unchanged");Check(r.InspectActualNpcPoolRoot(0) is null&&ReferenceEquals(r.InspectActualNpcPoolRoot(4),learning!.Creature.InspectProjectedState().RootLifetime),"actual shared lookup fourth ordinary/null0");}}
 }
 finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 if(learning is not null){bool retired=false;try{_ = learning.SourceScript;}catch(ObjectDisposedException){retired=true;}Check(retired,"retired actual root cannot lend source binding");}
 Check(east.All(e=>!e.Creature.Capture().Live)&&west.All(e=>!e.Creature.Capture().Live),"terminal real NPC retirement");
}
Console.WriteLine($"PASS {checks} actual LiFengShou entry, paired82, profile and shared-pool checks");
