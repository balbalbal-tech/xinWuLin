using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);
if(Directory.Exists(save))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();long ms=0;int checks=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNpcDialogue:true,enableNativeClock:true,monotonicMilliseconds:()=>ms);
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableNpcDialogueTest:true)),clock);
void Check(bool b,string label){if(!b)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
T Wait<T>(string id)where T:Versioned{T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
T Call<T>(ushort op,Versioned r)where T:Versioned=>Wait<T>(client.SendControl(op,r));
void Ready(uint id){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"real select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"ready NPC82");}
void FreshRequest(){Check(client.TryRequestNpcMain(out var sn),"new241 admitted after successful lifecycle ACK");Until(()=>client.NpcDialogue.CompletedSequence==sn,"new41");Check(client.NpcDialogue.Error==1&&client.NpcDialogue.Text=="mobile_dialogue_out_of_range","actual fresh241 explicit source admission response");}
await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
var credentials=new AuthRequest{Username="fence"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")};
var auth=Call<AuthResult>(Op.AuthRegister,credentials);Check(auth.Success,"real auth");
var role=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="屏障甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(role.Accepted&&role.Saved,"real role");Ready(role.CharacterId);

void Fence(){Until(()=>!client.NativeClock.Pending,"drain native clock");long n=client.NativeClock.PongCount;ms+=1001;Until(()=>client.NativeClock.PongCount>n,"native3/4 FIFO");}
void EnterTarget(){Until(()=>client.Phase==MobileBootstrapPhase.Loading,"portal44");Check(client.CompleteMapLoad(client.ScopeEpoch),"portal45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"portal Ready");Fence();}
void ApproachPortal()
{
 uint map=client.Presentation.Map!.InstanceGuid.MapId;var portal=MobileWalkPortal.ForMap(map);var nav=NavigationMesh.Load(map==8?west:navigation);var path=client.RepeatedPath!;path.SetNavigation(nav);Fence();
 var start=path.Motion.Position;var end=nav.Closest(new((float)portal.X,0,(float)portal.Z));
 var route=nav.FindPath(new(start.X,0,start.Z),end)??throw new Exception("portal route missing");
 // Stop on the actual final route three metres before the portal centre.
 // This is a movement destination only, never a canonical position assignment.
 double remaining=3;var trimmed=route.ToList();
 while(trimmed.Count>0)
 {
  var b=trimmed[^1];var a=trimmed.Count>1?trimmed[^2]:new Vec3(start.X,0,start.Z);
  double length=Math.Sqrt(Math.Pow(b.X-a.X,2)+Math.Pow(b.Z-a.Z,2));
  if(length<=remaining){remaining-=length;trimmed.RemoveAt(trimmed.Count-1);continue;}
  float fraction=(float)((length-remaining)/length);trimmed[^1]=new(a.X+(b.X-a.X)*fraction,0,a.Z+(b.Z-a.Z)*fraction);break;
 }
 foreach(var point in trimmed)
 {
  var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;
  Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 approach segment");
  Until(()=>{client.AdvanceRepeated(.056);return !path.Motion.Moving&&client.MovementWritesCompleted;},"approach path49 completion");Fence();
 }
 Check(client.Phase==MobileBootstrapPhase.InMap&&client.Presentation.Map!.InstanceGuid.MapId==map,"approach remains original map");
 var at=path.Motion.Position;Check(Math.Sqrt(Math.Pow(at.X-portal.X,2)+Math.Pow(at.Z-portal.Z,2))>2,"actual approach outside activation radius");
}
void FinalPortalStep(){var portal=MobileWalkPortal.ForMap(client.Presentation.Map!.InstanceGuid.MapId);Check(client.RequestRepeatedPath(new((float)portal.X,0,(float)portal.Z)),"actual final47 portal step");}
ApproachPortal();Check(client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"actual teacher still known near portal");
var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int once=0;
host.BeforeOutboundWriteForTest=(op,ct)=>{if(op==41&&Interlocked.Exchange(ref once,1)==0){blocked.TrySetResult();return release.Task.WaitAsync(ct);}return Task.CompletedTask;};
try{
 int old41=client.ObservedOpcodes.Count(x=>x==41);Check(client.TryRequestNpcMain(out _),"actual near-portal241");Until(()=>blocked.Task.IsCompleted,"old41 held at writer");
 FinalPortalStep();
 // Actual persisted map publication is the existing authoritative observation;
 // no fabricated map event or manual transfer is invoked.
 Until(()=>host.Store.State.MobileMetricRecords[role.CharacterId].WorldPolicy.Contains("10008",StringComparison.Ordinal),"real accepted Core portal commits map8");
 Check(client.ObservedOpcodes.Count(x=>x==41)==old41,"old41 not received before portal");release.TrySetResult();EnterTarget();
 Check(client.Presentation.Map!.InstanceGuid.MapId==8,"actual43/44 entered west");Check(client.ObservedOpcodes.Count(x=>x==41)==old41,"old41 actually dropped by retired writer authority");
 host.BeforeOutboundWriteForTest=null;
 ApproachPortal();FinalPortalStep();EnterTarget();Check(client.Presentation.Map!.InstanceGuid.MapId==25,"actual reverse portal returns east");
 Until(()=>client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"teacher discovered after return");FreshRequest();
 Console.WriteLine($"FINALPASS {checks} actual pending241 portal roundtrip fence checks");
}finally{release.TrySetResult();host.BeforeOutboundWriteForTest=null;}
