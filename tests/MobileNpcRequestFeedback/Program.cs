using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),save=Path.GetFullPath(args[2]);
if(Directory.Exists(save))throw new IOException("fresh output required");
int checks=0;
void Check(bool value,string label){if(!value)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
var notices=new MobileNpcRequestFeedback();
var empty=new MobileNpcDialogueSnapshot(false,false,ObjGuid.Create(24860,10),null,null,[],null,null,null,false,0);
Check(notices.Observe(empty) is null,"idle snapshot does not invent a notice");
var waiting=empty with {Active=true,Pending=true,PendingSequence=1};
Check(notices.Observe(waiting)==MobileNpcRequestFeedback.Waiting,"actual pending status selects waiting text");
Check(Enumerable.Range(0,100).All(_=>notices.Observe(waiting) is null),"same pending sequence cannot flood notices");
var timeout=empty with {CompletedSequence=1,Error=1,AwaitingRetiredCompletion=true,RetiredSequence=1};
Check(notices.Observe(timeout)==MobileNpcRequestFeedback.TimedOut,"unknown timeout never claims request rejected or succeeded");
Check(Enumerable.Range(0,100).All(_=>notices.Observe(timeout) is null),"same retired sequence cannot flood notices");
Check(notices.Observe(empty with {AwaitingRetiredCompletion=true,RetiredSequence=2})==MobileNpcRequestFeedback.UnknownResult,"other retirement does not falsely claim timeout");
Check(notices.Observe(empty with {Active=true,CompletedSequence=3,Error=1,EndOfResponse=true,Text="mobile_dialogue_out_of_range"}) is null,"completed server refusal remains on original menu error path");
notices.Reset();Check(notices.Observe(waiting)==MobileNpcRequestFeedback.Waiting,"explicit owner/scope reset starts independent feedback state");notices.Reset();

var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
MobileBootstrapLaunch.PrepareSaveDirectory(save,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var clock=new TestClock();long ms=0;
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNpcDialogue:true,monotonicMilliseconds:()=>ms);
await using var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableNpcDialogueTest:true)),clock);
void Until(Func<bool> done,string label){long end=Environment.TickCount64+10000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Yield();}}
T Wait<T>(string id)where T:Versioned{T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
T Call<T>(ushort op,Versioned r)where T:Versioned=>Wait<T>(client.SendControl(op,r));
void Fence(){int count=client.ObservedOpcodes.Count(x=>x==Op.Pong);client.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>client.ObservedOpcodes.Count(x=>x==Op.Pong)>count,"real FIFO pong");}
void Ready(uint id){Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success,"real select");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"real45");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null&&client.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"ready NPC82");client.RepeatedPath!.SetNavigation(NavigationMesh.Load(navigation));Fence();}
void WalkToNpc()
{
 var path=client.RepeatedPath!;var position=path.Motion.Position;
 var target=client.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24860,10))!.Snapshot().Body.Locatable.Position;
 var nav=NavigationMesh.Load(navigation);
 var route=(nav.FindPath(new(position.X,0,position.Z),nav.Closest(new(target.X,0,target.Z)))??throw new Exception("actual NPC route missing")).ToList();
 double trim=1;while(trim>0&&route.Count>0){var b=route[^1];var a=route.Count>1?route[^2]:new Vec3(position.X,0,position.Z);double length=Math.Sqrt(Math.Pow(b.X-a.X,2)+Math.Pow(b.Z-a.Z,2));if(length<=trim){trim-=length;route.RemoveAt(route.Count-1);continue;}float factor=(float)((length-trim)/length);route[^1]=new(a.X+(b.X-a.X)*factor,0,a.Z+(b.Z-a.Z)*factor);break;}
 foreach(var point in route)
 {
  var current=path.Motion.Position;if(Math.Abs(current.X-point.X)<.001&&Math.Abs(current.Z-point.Z)<.001)continue;
  Check(client.RequestRepeatedPath(new(point.X,0,point.Z)),"actual47 navigation segment");Until(()=>client.MovementWritesCompleted,"47 writer");Fence();
  Until(()=>{client.AdvanceRepeated(.056);return !path.Motion.Moving&&client.MovementWritesCompleted;},"49 arrival");Fence();
 }
}
void OpenMenu()
{
 Check(client.TryRequestNpcMain(out var sn),"manual real241 admitted");Until(()=>client.NpcDialogue.CompletedSequence==sn,"new41");
 Check(client.NpcDialogue.Error==0&&client.NpcDialogue.Name=="李丰收"&&client.NpcDialogue.Options.Count==4,"actual original Lua menu open");
}
await host.StartAsync();Check(await client.ConnectAsync("127.0.0.1",host.Port),"actual TCP");
var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="npcnotice"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"real auth");
var role=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="对话提示甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(role.Accepted&&role.Saved,"fresh role");Ready(role.CharacterId);WalkToNpc();OpenMenu();
int handledWrites=0;bool handledLeave=false;
host.BeforeHandle=p=>{if(p.Opcode is 240 or 241)handledWrites++;if(p.Opcode==Op.CharacterLeave)handledLeave=true;};
foreach(bool leave in new[]{false,true})
{
 var blocked=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);int once=0;
 host.BeforeOutboundWriteForTest=(op,ct)=>{if(op==41&&Interlocked.Exchange(ref once,1)==0){blocked.TrySetResult();return release.Task.WaitAsync(ct);}return Task.CompletedTask;};
 try
 {
  int before41=client.ObservedOpcodes.Count(x=>x==41), beforeWrites=handledWrites;
  Check(client.TryReplyNpc(1,out var sn),"real Info option240 accepted after open dialogue");
  Check(notices.Observe(client.NpcDialogue)==MobileNpcRequestFeedback.Waiting,"actual option pending creates visible-feedback payload");
  Until(()=>blocked.Task.IsCompleted,"actual41 writer barrier");
  Check(handledWrites==beforeWrites+1&&!client.TryReplyNpc(1,out _),"pending repeated option cannot enqueue another request");
  ms+=5001;client.Pump();var timed=client.NpcDialogue;
  Check(!timed.Active&&!timed.Pending&&timed.AwaitingRetiredCompletion&&timed.RetiredSequence==sn,"actual timeout retires menu but exposes original completion fence");
  Check(notices.Observe(timed)==MobileNpcRequestFeedback.TimedOut,"actual timeout selects truthful result-unknown recovery text");
  Check(Enumerable.Range(0,100).All(_=>notices.Observe(client.NpcDialogue) is null),"per-frame and repeated-click observations remain one notice");
  Check(!client.TryRequestNpcMain(out _)&&!client.TryReplyNpc(1,out _)&&handledWrites==beforeWrites+1,"feedback leaves original re-request fence intact");
  string? leaveId=null;
  if(leave){leaveId=client.SendControl(Op.CharacterLeave,new EmptyRequest());Check(client.NpcDialogue.AwaitingRetiredCompletion,"leave initiation alone does not release fence");Until(()=>handledLeave,"actual leave handler");}
  release.TrySetResult();
  if(leave)
  {
   Check(Wait<ActionResult>(leaveId!).Success,"actual successful character-leave ACK");
   Check(client.ObservedOpcodes.Count(x=>x==41)==before41&&!client.NpcDialogue.AwaitingRetiredCompletion,"revoked old41 dropped; correlated leave ACK releases fence");
   notices.Reset();Ready(role.CharacterId);
  }
  else
  {
   Until(()=>client.ObservedOpcodes.Count(x=>x==41)>before41,"actual late same-sequence41");
   Check(!client.NpcDialogue.AwaitingRetiredCompletion&&!client.NpcDialogue.Active&&client.NpcDialogue.Options.Count==0,"late41 releases fence without reopening stale menu");
  }
  host.BeforeOutboundWriteForTest=null;Fence();
  Check(handledWrites==beforeWrites+1,"no background retry or duplicate option after recovery");
  OpenMenu();
 }
 finally{release.TrySetResult();host.BeforeOutboundWriteForTest=null;}
}
host.BeforeHandle=null;
Console.WriteLine($"FINALPASS {checks} finite NPC feedback checks including actual opened-menu option timeout and both recovery paths; no rendered UI acceptance");
