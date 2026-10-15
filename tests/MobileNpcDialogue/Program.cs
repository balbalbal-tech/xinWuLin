using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using Recovered.GS.Configuration;
using System.Reflection;
using Jianxia2.BusinessScripts;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
    MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableNpcDialogueTest:true)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;long clientMs=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNpcDialogue:true,monotonicMilliseconds:()=>clientMs);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+string.Join(";",clients.Select(c=>$"{c.Phase}/{c.Failure}")));Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Fence(MobileBootstrapClient c){int n=c.ObservedOpcodes.Count(x=>x==Op.Pong);c.Connection.SendAsync(Op.Ping,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")}).GetAwaiter().GetResult();Until(()=>c.ObservedOpcodes.Count(x=>x==Op.Pong)>n,"pong");}
AuthResult Register(MobileBootstrapClient c){Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect");var a=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="p"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(a.Success,"auth");return a;}
uint Create(MobileBootstrapClient c,string name){var r=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(r.Accepted&&r.Saved,"create "+r.Code);return r.CharacterId;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42/Hero56");c.RepeatedPath!.SetNavigation(NavigationMesh.Load(c.Presentation.Map!.InstanceGuid.MapId==8?west:navigation));Fence(c);}
bool Select(MobileBootstrapClient c,uint id)=>Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=id}).Success;
var handles=new Dictionary<uint,(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();var epochs=new Dictionary<uint,uint>();uint epoch=0;
host.BeforeMobilePlayerPublishForTest=(r,h)=>{uint id=uint.Parse(h.Input.CharacterId);handles[id]=(r,h);epochs[id]=++epoch;};
void Step(){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();}
void WaitReply(MobileBootstrapClient c,ulong sequence)=>Until(()=>c.NpcDialogue.CompletedSequence==sequence,"RPC41 "+sequence);
void OpenMenu(MobileBootstrapClient c){Check(c.TryRequestNpcMain(out var sn),"production facade241 accepted");WaitReply(c,sn);}
void Reply(MobileBootstrapClient c,int index){Check(c.TryReplyNpc(index,out var sn),"production facade240 accepted");WaitReply(c,sn);}
void Walk(MobileBootstrapClient c,uint id,Vector3f destination)
{
 var h=handles[id];var point=h.Registry.CaptureMetric(h.Handle).State.Position;var nav=NavigationMesh.Load(navigation);
 var route=nav.FindPath(new((float)point.X,0,(float)point.Z),nav.Closest(new(destination.X,destination.Y,destination.Z)))??throw new Exception("NPC route missing");
 foreach(var target in route)
 {
  point=h.Registry.CaptureMetric(h.Handle).State.Position;
  var packet=MobileWorldCodec.EncodeWalkRequest(new(epochs[id],new((float)point.X,0,(float)point.Z),new(0,0,1),new(target.X,0,target.Z),0,0,Array.Empty<Vector3f>()));
  c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(packet.Opcode,packet.Payload)).GetAwaiter().GetResult();Fence(c);
  Until(()=>!h.Registry.CaptureMetric(h.Handle).State.Moving&&MetricPoint.Distance(h.Registry.CaptureMetric(h.Handle).State.Position,new(target.X,target.Z))<.001,"walk to NPC");
 }
}
void CodecReject(Action action,string name){bool bad=false;try{action();}catch(ProtocolException){bad=true;}Check(bad,name);}
var req=MobileWorldCodec.EncodeNpcMainRequest(new(ObjGuid.Create(24860,10),ulong.MaxValue));Check(req.Payload.Length==16&&MobileWorldCodec.DecodeNpcMainRequest(req).Sequence==ulong.MaxValue,"241 full GUID and tailU64");
CodecReject(()=>MobileWorldCodec.DecodeNpcMainRequest(new(241,req.Payload[..15])),"241 short");CodecReject(()=>MobileWorldCodec.DecodeNpcMainRequest(new(241,req.Payload.Concat(new byte[]{0}).ToArray())),"241 trailing");
var reply=MobileWorldCodec.EncodeNpcReplyRequest(new(-1,5));Check(reply.Payload.Length==12,"240 original signed index");CodecReject(()=>MobileWorldCodec.DecodeNpcReplyRequest(new(240,reply.Payload.Concat(new byte[]{0,0}).ToArray())),"240 InputForm outside subset");
var rpc=MobileWorldCodec.DecodeRpcResponse(MobileWorldCodec.EncodeRpcResponse(new([1,2,3],ulong.MaxValue,int.MinValue,true)));Check(rpc.Body.SequenceEqual(new byte[]{1,2,3})&&rpc.Sequence==ulong.MaxValue&&rpc.Error==int.MinValue&&rpc.EndOfResponse,"41 tail preserves body/fullSN/error");
CodecReject(()=>MobileWorldCodec.DecodeRpcResponse(new(41,new byte[12])),"41 short");
foreach(ushort op in new ushort[]{228,229,230}){var command=new NpcMenuCommand(op,"李丰收你好",op==228?7:0);Check(MobileWorldCodec.DecodeNpcMenuCommand(MobileWorldCodec.EncodeNpcMenuCommand(command))==command,"UTF8 menu"+op);}
CodecReject(()=>MobileWorldCodec.DecodeNpcMenuCommand(new(229,new byte[]{1,0,0,0,0,0,0,0,0})),"TextID outside subset");CodecReject(()=>MobileWorldCodec.DecodeNpcMenuCommand(new(238,[])),"Ex outside subset");CodecReject(()=>MobileWorldCodec.EncodeNpcMenuCommand(new(242,"x")),"empty command no fields");CodecReject(()=>MobileWorldCodec.EncodeNpcMenuCommand(new(229,"x",1)),"nonbutton no order");
Check(!new MobileBootstrapOptions(projection).EnableNpcDialogueTest,"default endpoint disabled");
// Production client strict scope parser: unsolicited menu/unknown41 are rejected.
var isolated=NewClient();var receive=typeof(MobileBootstrapClient).GetMethod("HandleWorld",BindingFlags.NonPublic|BindingFlags.Instance)!;
void ClientReject(Jianxia2.MobileWorldProtocol.Packet p,string label){bool bad=false;try{receive.Invoke(isolated,new object[]{p});}catch(TargetInvocationException e)when(e.InnerException is InvalidDataException){bad=true;}Check(bad,label);}
ClientReject(MobileWorldCodec.EncodeNpcMenuCommand(new(229,"unsolicited")),"unrequested menu rejected");ClientReject(MobileWorldCodec.EncodeRpcResponse(new([],123,0,true)),"unknown41 rejected");
ClientReject(MobileWorldCodec.EncodeRpcResponse(new([1],123,0,true)),"single-completion body rejected");
ClientReject(MobileWorldCodec.EncodeRpcResponse(new([],123,0,false)),"streaming completion rejected");
try
{
 host.StartAsync().GetAwaiter().GetResult();var c=NewClient();Register(c);uint id=Create(c,"对话甲");Check(Select(c,id),"select");Ready(c);
 Until(()=>c.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"real24860 82");
 OpenMenu(c);Check(c.NpcDialogue.Error==1&&c.NpcDialogue.Text=="mobile_dialogue_out_of_range"&&c.NpcDialogue.Options.Count==0,"far actual241 returns explicit reason41");
 Walk(c,id,new(125.55599975585938f,0,52.40060043334961f));
 var arrived=handles[id].Registry.CaptureMetric(handles[id].Handle);
 Check(handles[id].Registry.InspectMetricQueue(handles[id].Handle).CurrentToken is not null,"completed walk retains source current token");
 var stop=MobileWorldCodec.EncodeStopRequest(new(epochs[id],new((float)arrived.State.Position.X,0,(float)arrived.State.Position.Z),new(0,0,1),false));
 c.Connection.SendPacketAsync(new Jianxia2.Shared.Packet(stop.Opcode,stop.Payload)).GetAwaiter().GetResult();Fence(c);
 OpenMenu(c);Check(c.NpcDialogue.Error==0&&c.NpcDialogue.Name=="李丰收"&&c.NpcDialogue.Options.Count==4,"actual Lua main pure-text menu through Pump");
 Check(c.NpcDialogue.Options.Select(x=>x.Index).SequenceEqual(new[]{0,1,2,3})&&c.NpcDialogue.Options.Select(x=>x.Order).SequenceEqual(new[]{0,1,2,3}),"issued index order preserved");
 Check(c.TryRequestNpcMain(out var timedOut),"timeout request A sent");clientMs+=5000;c.Pump();
 Check(c.NpcDialogue.Error==1&&!c.NpcDialogue.Pending&&!c.TryRequestNpcMain(out _),"timeout bars new request until exact old completion");
 Fence(c);Check(!c.NpcDialogue.Active&&c.NpcDialogue.Options.Count==0,"late A menu and41 do not restore contents");
 OpenMenu(c);Check(c.NpcDialogue.Error==0&&c.NpcDialogue.Options.Count==4,"new B after old completion has only fresh menu");
 long ar=host.Store.State.Gameplay.Actors[id].Revision;for(int i=0;i<5;i++)Step();Check(host.Store.State.Gameplay.Actors[id].Revision==ar,"idle menu owner survives");
 Reply(c,1);Check(c.NpcDialogue.Error==0&&!string.IsNullOrEmpty(c.NpcDialogue.Text),"actual Info callback text through RPC240");
 OpenMenu(c);Reply(c,0);Check(c.NpcDialogue.Error==0&&!string.IsNullOrEmpty(c.NpcDialogue.Text),"real low-level learning callback gives source text");
 OpenMenu(c);Reply(c,c.NpcDialogue.Options.Count-1);Check(c.NpcDialogue.Error==0&&c.NpcDialogue.Options.Count==0,"actual exit clears issued menu");
 OpenMenu(c);var pos=handles[id].Registry.CaptureMetric(handles[id].Handle).State.Position;
 Walk(c,id,new((float)(pos.X+.1),0,(float)pos.Z));Reply(c,1);Check(c.NpcDialogue.Error==1,"movement invalidates issued Lua options");
 OpenMenu(c);Check(c.NpcDialogue.Error==0,"new menu after move");var retired=c.NpcDialogue.CompletedSequence!.Value;
 var result=Call<ActionResult>(c,Op.CharacterLeave,new EmptyRequest{RequestId=Guid.NewGuid().ToString("N")});Check(result.Success&&!c.NpcDialogue.Active&&c.NpcDialogue.Options.Count==0,"leave retires actual dialogue owner");
 // Late response for the exact retired request is harmless; unknown SN is not.
 receive.Invoke(c,new object[]{MobileWorldCodec.EncodeRpcResponse(new([],retired,0,true))});
 Check(!c.NpcDialogue.Active&&c.NpcDialogue.Options.Count==0,"retired late41 does not revive menu");
 Check(Select(c,id),"reselect");Ready(c);Until(()=>c.OrdinaryScope?.Registry.FindController(ObjGuid.Create(24860,10)) is not null,"reselected teacher82");OpenMenu(c);Check(c.NpcDialogue.Error==0,"new selection owns a fresh menu");
 // Current Host retirement seam targets primary24849 only. This is a precise
 // production receiver test of source83 for24860, not a new server expiry claim.
 receive.Invoke(c,new object[]{MobileWorldCodec.EncodeRemoveObject(ObjGuid.Create(24860,10))});
 Check(c.OrdinaryScope!.Registry.FindController(ObjGuid.Create(24860,10)) is null&&!c.NpcDialogue.Active&&!c.TryReplyNpc(0,out _),"production83 reducer invalidates client owner and reply");
 Check(host.Store.State.Characters[id].AuthorizedBusinessNpcs.Count==0,"no synthetic legacy contact grant");
 Console.WriteLine($"PASS {checks} actual NPC RPC/Lua/client lifecycle checks");
}
finally{foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
// Independent actual fixed-Lua owner verifies unsupported transfer is stopped
// before callback, without changing an online player's level/skills for a test.
using(var service=new NpcLearningService(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output+"-subset",new[]{new LearningActorSeed(1,1,20,100,new[]{new LifeSkill(3,1,79,0)}),new LearningActorSeed(2,1,20,100,Array.Empty<LifeSkill>())},clock))
{
 var actor=new ActorToken(1,1);var opened=service.Open(actor,NpcLearningService.LiFengShou.Token);var view=opened.Dialogue!;var before=service.Snapshot();int calls=0;service.BeforeHostCall=_=>calls++;string originalActor=System.Text.Json.JsonSerializer.Serialize(before.Actors[1]);
 var refusal=service.ChooseMobileTest(actor,NpcLearningService.LiFengShou.Token,view.Session,view.Revision,view.Options[2].Token);
 Check(refusal.Code=="mobile_test_callback_unsupported"&&!refusal.ScriptSucceeded&&service.Snapshot().NextSequence==before.NextSequence,"transfer menu entry rejected before actual Lua side effects");
 Check(calls==0&&System.Text.Json.JsonSerializer.Serialize(service.Snapshot().Actors[1])==originalActor,"denied callback makes no host call and leaves full actor unchanged");
 service.BeforeHostCall=null;
 var learner=new ActorToken(2,1);var main=service.Open(learner,NpcLearningService.LiFengShou.Token).Dialogue!;
 var confirm=service.ChooseMobileTest(learner,NpcLearningService.LiFengShou.Token,main.Session,main.Revision,main.Options[0].Token).Dialogue!;
 var learned=service.ChooseMobileTest(learner,NpcLearningService.LiFengShou.Token,confirm.Session,confirm.Revision,confirm.Options[0].Token);
 Check(learned.ScriptSucceeded&&learned.Saved&&service.Snapshot().Actors[2].Skills.TryGetValue(3,out var skill)&&skill.Level==1,"actual permitted Lua learning callback persists skill3");
}
Console.WriteLine($"FINAL PASS {checks}");
