using System.Reflection;
using Jianxia2.Server.GS.Actors;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Jianxia2.MobileMetric;

if(args.Length is <3 or >4)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
bool vulnerable=args.Length==4&&args[3]=="--expect-vulnerable";
var clients=new List<MobileBootstrapClient>();int checks=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
void Step(){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();Thread.Yield();}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(!done()){Step();if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));}}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,monotonicMilliseconds:()=>0);clients.Add(c);return c;}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"healthy pong");}
uint Admit(MobileBootstrapClient c,string name)
{
 Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect "+name);
 Check(Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")}).Success,"auth "+name);
 var made=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});
 Check(made.Accepted&&made.Saved,"create "+name);
 Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=made.CharacterId}).Success,"select "+name);Ready(c);return made.CharacterId;
}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
var roots=new Dictionary<uint,object>();var epochs=new Dictionary<uint,uint>();uint epoch=0;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);var runtime=r.Inspect(h);if(roots.TryGetValue(id,out var old))Check(ReferenceEquals(old,runtime.RootLifetime),"healthy root retained across portal");roots[id]=runtime.RootLifetime;handles[id]=(r,h);epochs[id]=++epoch;};
var originalError=Console.Error;var diagnostics=new StringWriter();Console.SetError(TextWriter.Synchronized(diagnostics));
try
{
 host.StartAsync().GetAwaiter().GetResult();var first=NewClient();uint firstId=Admit(first,"FirstPeer");var last=NewClient();uint lastId=Admit(last,"LastPeer");
 Until(()=>first.RemotePlayerScope!.Registry.Count==1&&last.RemotePlayerScope!.Registry.Count==1,"mutual players");
 var survivor=last;
 var oldScopes=clients.Select(c=>(Ordinary:c.OrdinaryScope!,Remote:c.RemotePlayerScope!)).ToArray();
 var oldState=survivor.RepeatedPath!;
 var nav=NavigationMesh.Load(navigation);var start=oldState.Motion.Position;
 var destination=nav.Closest(new(start.X+3,0,start.Z));
 Check(survivor.RequestRepeatedPath(new(destination.X,0,destination.Z)),"real facade walk admitted before fault");
 var oldOperation=oldState.ActiveOperation!;Check(oldOperation is not null&&oldState.Motion.Moving,"old prediction active");
 Fence(survivor);Check(oldState.Motion.Moving&&ReferenceEquals(oldOperation,oldState.ActiveOperation),"prediction still active at fault boundary");
 string snapshot=Path.Combine(output,"business-world.json"),backup=snapshot+".preserved";
 byte[] original=[];long revision=host.Store.State.MobileEquipmentPreviews[firstId].Revision;
 var seen=clients.Select(c=>c.ObservedOpcodes.Count(x=>x is 99 or 101 or 106 or 417)).ToArray();
 int reached=0;string replaceStack="";host.BeforeHandle=packet=>{if(packet.Opcode!=98)return;host.BeforeHandle=null;host.Store.BeforeReplace=()=>{
  host.Store.BeforeReplace=null;reached++;replaceStack=Environment.StackTrace;original=File.ReadAllBytes(snapshot);
  // Real File.Move(temp,destination,true) must fail against a directory.
  // Keep the actual previous save intact; no synthetic exception is thrown.
  File.Move(snapshot,backup);Directory.CreateDirectory(snapshot);
 };};
 var equipment=first.EquipmentState!;
 Check(first.RequestEquipment(equipment,equipment.Items.Single(x=>x.Storage==1&&x.Slot==0)),"real equip request reaches store");
 Until(()=>host.UnpublishedRecoveryRequired,"real storage IOException sets latch");
 Check(replaceStack.Contains("CommitMobileEquipmentPreview"),"actual equipment commit reached file replacement");
 Check(reached==1&&Directory.Exists(snapshot)&&File.ReadAllBytes(backup).SequenceEqual(original),"actual replacement failure preserves prior snapshot bytes");
 Check(host.Store.State.MobileEquipmentPreviews[firstId].Revision==revision,"failed replace did not publish inventory");
 Directory.Delete(snapshot);File.Move(backup,snapshot);
 if(vulnerable)
 {
  Until(()=>first.Phase==MobileBootstrapPhase.Disconnected,"requesting peer EOF");
  long end=Environment.TickCount64+350;while(Environment.TickCount64<end){Step();Thread.Sleep(1);}
  Check(last.Phase==MobileBootstrapPhase.InMap&&last.Connection.Connected,"baseline observer still connected after global latch");
  Check(!oldState.IsRetired&&oldState.ActiveOperation is not null&&oldState.Motion.Moving,"baseline observer prediction remains active");
  Check(host.MobilePlayerLinkCount==1,"baseline observer lease stranded");
 }
 else
 {
 // No new walk, stop or keepalive is sent after the fault. EOF alone must retire both facades.
 Until(()=>clients.All(c=>c.Phase==MobileBootstrapPhase.Disconnected),"both clients observe EOF without new input");
 Until(()=>host.MobilePlayerLinkCount==0,"all player connections retired");
 Check(handles.Values.All(h=>!h.Registry.IsLive(h.Handle)),"both runtime handles revoked");
 Check(oldScopes.All(s=>!s.Ordinary.Registry.Active&&!s.Remote.Registry.Active),"old ordinary and remote registries retired");
 Check(oldState.IsRetired&&oldState.ActiveOperation is null&&!oldState.Motion.Moving,"existing prediction retired by EOF");
 var retired=oldState.Motion;oldState.Advance(oldOperation!,.125);
 Check(oldState.Motion==retired&&!oldState.TryComplete(oldOperation!)&&oldState.DrainActions().Count==0,"obsolete prediction callbacks cannot move or emit");
 foreach(var c in clients)
 {
  Check(c.RepeatedPath is null&&c.OnePath is null&&c.TransitionMotion is null,"facade movement references cleared");
  Check(c.Presentation.Map is null&&c.Presentation.Hero is null&&c.Presentation.Npcs.Count==0,"presentation emptied");
  Check(c.OrdinaryScope is null&&c.RemotePlayerScope is null&&c.HeroAttributes is null,"ordinary remote and hero scopes retired");
  Check(!c.RequestRepeatedPath(new(destination.X,0,destination.Z))&&!c.RequestRepeatedStop(),"disconnected facade refuses movement");
 }
 }
 Check(clients.Select((c,i)=>c.ObservedOpcodes.Count(x=>x is 99 or 101 or 106 or 417)==seen[i]).All(x=>x),"no equip ACK inventory swap or appearance publication after failed save");
 Check(host.UnpublishedRecoveryRequired,"cold-recovery latch remains sticky");
}
finally
{
 host.BeforeHandle=null;host.Store.BeforeReplace=null;
 foreach(var c in clients)c.Dispose();
 try{host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
 catch(InvalidOperationException error)when(host.UnpublishedRecoveryRequired&&error.Message=="ordinary_unpublished_snapshot_shutdown")
 {Console.WriteLine("EXPECTED cold-recovery shutdown refuses unpublished snapshot save");}
 finally{Console.SetError(originalError);Console.Error.Write(diagnostics.ToString());}
}
Console.WriteLine($"PASS {checks} equipment-fatal actual TCP assertions vulnerable={vulnerable}");
