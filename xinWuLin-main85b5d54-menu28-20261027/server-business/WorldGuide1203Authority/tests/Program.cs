using System.Text.Json;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;
using XinWuLin.NewWorldGuide1203.Aggregate;
using XinWuLin.NewGuide1203.Authority;
if(args.Length<3)return 64;
var policy=PinnedPolicy.Load(File.ReadAllBytes(args[0]));var registry=VerifiedMonsterRegistry.Load(File.ReadAllBytes(args[1]));var root=Path.GetFullPath(args[2]);Directory.CreateDirectory(root);int checks=0;
void Check(bool x,string label){if(!x)throw new Exception(label);checks++;}
string PathFor()=>Path.Combine(root,Guid.NewGuid().ToString("N"));
void Complete1202(Fixture f){f.Activate();f.Start();for(int i=0;i<3;i++){f.Select(i);f.Time.Advance(750);f.Kill();}f.Move(policy.Verifier.Position);var s=f.Store.Read();var a=f.Store.PrepareQuest1202Submit(f.Lease,s,f.Activation());f.Store.SubmitQuest1202(f.Lease,s,a);}
TrustedGuideNpc Npc(uint entity,long epoch=2)=>new(entity,entity==100013420?13420u:13548u,entity==100013420?1002u:1067u,"Npc","creature_spawn",entity==100013420?"4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4":"67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94",1,epoch,1,true);
var req=new GuideRequest(1,2,3,GuideOperation.Open,GuideAction.Accept,100013420,Guid.Empty);var wire=GuideWire.Encode(req);Check(GuideWire.TryDecode(wire,out var parsed)&&parsed==req,"exact wire roundtrip");
for(int n=0;n<wire.Length;n++)Check(!GuideWire.TryDecode(wire.AsSpan(0,n),out _),"wire truncate");Check(!GuideWire.TryDecode(wire.Concat(new byte[]{0}).ToArray(),out _),"wire trailing");
foreach(var mutate in new Action<byte[]>[]{b=>b[24]=255,b=>b[25]=255,b=>Array.Clear(b,0,8),b=>Array.Clear(b,8,8),b=>Array.Clear(b,16,8),b=>b[26]=0,b=>b[30]=1}){var b=wire.ToArray();mutate(b);Check(!GuideWire.TryDecode(b,out _),"wire invalid field");}
using(var f=new Fixture(PathFor(),policy,registry,true)) {
 object gate=new();bool authed=true;long connection=1;TrustedGuideNpc? npc=null;long rid=0;
 GuideHostContext Context()=>new(f.Store.Read().CharacterId,connection,authed,true,1,f.Store.Read().Position);
 TrustedGuideNpc? Lookup(uint e)=>npc??Npc(e);
 using var session=new GuideSession(gate,f.Store,f.Lease,Context,Lookup,f.Store.Read().CharacterId,1);
 GuideReply Send(GuideOperation op,GuideAction a=GuideAction.Accept,Guid token=default){var p=f.Store.Read().Position;return session.HandlePayload(GuideWire.Encode(new(++rid,p.MapEpoch,p.Revision,op,a,op is GuideOperation.Read or GuideOperation.Cancel?0:a==GuideAction.Accept?100013420u:a==GuideAction.Submit?100013548u:0,token)));}
 Check(!Send(GuideOperation.Open).Accepted,"actual1202 notcompleted cannot accept");Complete1202(f);
 var s=f.Store.Read();Check(s.TotalExperience==270&&s.KillQuest.RewardReceipt is not null,"real prerequisite exists");
 var prompt=Send(GuideOperation.Open);Check(prompt.Accepted&&prompt.Prompt is{}&&prompt.Prompt.SourceTargetId==13420,"publisher scoped prompt");Check(f.Store.Read().AggregateSha256==s.AggregateSha256,"open no mutation");
 Check(Send(GuideOperation.Cancel).Accepted,"cancel");Check(!Send(GuideOperation.Confirm,token:prompt.Prompt!.Token).Accepted,"late confirm afterclose");
 prompt=Send(GuideOperation.Open);Check(!session.HandlePayload(new byte[1]).Accepted,"malformed cancels");Check(!Send(GuideOperation.Confirm,token:prompt.Prompt!.Token).Accepted,"malformed retired token");
 prompt=Send(GuideOperation.Open);var superseded=prompt;prompt=Send(GuideOperation.Open);Check(!Send(GuideOperation.Confirm,token:superseded.Prompt!.Token).Accepted,"superseded token");Check(!Send(GuideOperation.Confirm,token:prompt.Prompt!.Token).Accepted,"wrong confirm retires all");
 prompt=Send(GuideOperation.Open);f.Time.Advance(10000);Check(!Send(GuideOperation.Confirm,token:prompt.Prompt!.Token).Accepted,"actualstore10sec expiry");
 prompt=Send(GuideOperation.Open);session.Invalidate();f.Move(policy.Verifier.Position);Check(!Send(GuideOperation.Confirm,token:prompt.Prompt!.Token).Accepted,"movement retire");
 npc=Npc(100013420) with{Role="Monster"};Check(!Send(GuideOperation.Open).Accepted,"wrong NPC role");npc=Npc(100013420) with{SourceTable="staticobject_spawn"};Check(!Send(GuideOperation.Open).Accepted,"wrong NPC table");npc=Npc(100013420) with{BinarySpawnRowSha256=new string('a',64)};Check(!Send(GuideOperation.Open).Accepted,"wrong hash");npc=null;
 prompt=Send(GuideOperation.Open);npc=Npc(100013420) with{Generation=2};Check(!Send(GuideOperation.Confirm,token:prompt.Prompt!.Token).Accepted,"NPC generation changed");npc=null;
 prompt=Send(GuideOperation.Open);Check(Send(GuideOperation.Confirm,token:prompt.Prompt!.Token).Accepted,"actualstore Accept");Check(f.Store.Read().GuideQuest.Phase==GuideQuestPhase.Active,"active persisted");Check(!Send(GuideOperation.Confirm,token:prompt.Prompt.Token).Accepted,"accept replay");
 Check(!Send(GuideOperation.Open,GuideAction.Explore).Accepted,"remote Guide denied");session.Invalidate();f.Move(new(-34.79999923706055,0,-10.699999809265137));
 prompt=Send(GuideOperation.Open,GuideAction.Explore);Check(prompt.Prompt!.Notice==GuideSession.ExploreNotice&&prompt.Prompt.HashDomain=="CanonicalDecodedLandmarkRowSha256"&&prompt.Prompt.SourceTargetId==2,"Guide2 visibleNEWtypedsource");Check(f.Store.Read().GuideQuest.Phase==GuideQuestPhase.Active,"arrival/open notprogress");
 var read=Send(GuideOperation.Read);Check(read.Prompt is null&&read.Receipt is null&&read.View!.Phase==GuideQuestPhase.Active,"readonly no cap");
 Check(Send(GuideOperation.Confirm,GuideAction.Explore,prompt.Prompt.Token).Accepted,"actualstore Explore");Check(f.Store.Read().TotalExperience==270&&f.Store.Read().GuideQuest.ExplorationEvent is{} ,"explore noXP");
 session.Invalidate();f.Move(new(-27.14739990234375,0,0.3445959985256195));prompt=Send(GuideOperation.Open,GuideAction.Submit);Check(prompt.Prompt!.SourceTargetId==13548,"verifier distinct");var committed=Send(GuideOperation.Confirm,GuideAction.Submit,prompt.Prompt.Token);Check(committed.Accepted,"actualstore Submit");Check(committed.Receipt is{ExperienceDelta:650,Action:GuideAction.Submit}&&committed.Receipt.EventId==f.Store.Read().GuideQuest.RewardReceipt!.EventId,"current committed receipt only");Check(f.Store.Read().TotalExperience==920&&f.Store.Read().GuideQuest.RewardReceipt!.ExperienceDelta==650,"sameaggregate650");
 Check(!Send(GuideOperation.Confirm,GuideAction.Submit,prompt.Prompt.Token).Accepted,"submit replay");
 var position=f.Store.Read().Position;var replay=new GuideRequest(rid,position.MapEpoch,position.Revision,GuideOperation.Read,GuideAction.Accept,0,Guid.Empty);Check(!session.Handle(replay).Accepted,"requestid replay");
 authed=false;Check(!Send(GuideOperation.Read).Accepted,"disconnect");authed=true;connection=2;Check(!Send(GuideOperation.Read).Accepted,"oldsession on rebind");
}
// Adapter actual disk outcome uncertainty: fault every persistence boundary on the Submit path.
string ready=PathFor();using(var f=new Fixture(ready,policy,registry,true)){Complete1202(f);var ctx=new GuideWorldFence(f.Store.Read().Position,1,true);var a=f.Store.PrepareQuest1203Action(f.Lease,f.Store.Read(),GuideAction.Accept,ctx,Npc(100013420));f.Store.ConfirmQuest1203(f.Lease,f.Store.Read(),a,ctx,Npc(100013420));f.Move(new(-34.79999923706055,0,-10.699999809265137));ctx=new(f.Store.Read().Position,1,true);a=f.Store.PrepareQuest1203Action(f.Lease,f.Store.Read(),GuideAction.Explore,ctx);f.Store.ConfirmQuest1203(f.Lease,f.Store.Read(),a,ctx);f.Move(new(-27.14739990234375,0,0.3445959985256195));}
foreach(var point in Enum.GetValues<QuestStoreFaultPoint>()) {
 string path=PathFor();Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(ready))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
 using(var store=FreshCombatQuestStore.Open(path,policy,registry,new Fault(point))) {
 var s=store.Read();var lease=store.BindAuthenticatedOwner(s.CharacterId);var ctx=new GuideHostContext(s.CharacterId,1,true,true,1,s.Position);using var session=new GuideSession(new(),store,lease,()=>ctx,e=>Npc(e),s.CharacterId,1);
 var open=session.Handle(new(1,ctx.Position.MapEpoch,ctx.Position.Revision,GuideOperation.Open,GuideAction.Submit,100013548,Guid.Empty));Check(open.Accepted,"fault fixture prompt");var result=session.Handle(new(2,ctx.Position.MapEpoch,ctx.Position.Revision,GuideOperation.Confirm,GuideAction.Submit,100013548,open.Prompt!.Token));Check(!result.Accepted&&result.View is null&&result.Prompt is null&&result.Receipt is null,"unknown no success or receipt");Check(!session.Handle(new(3,ctx.Position.MapEpoch,ctx.Position.Revision,GuideOperation.Read,GuideAction.Accept,0,Guid.Empty)).Accepted,"fault closed");}
 using var reopened=FreshCombatQuestStore.Open(path,policy,registry);var value=reopened.Read();bool committed=point>=QuestStoreFaultPoint.AfterCommitPublish;Check(value.TotalExperience==(committed?920:270)&&value.GuideQuest.Phase==(committed?GuideQuestPhase.Completed:GuideQuestPhase.Ready),"real reopen atomic650");
}
{
 string path=PathFor();Directory.CreateDirectory(path);foreach(var file in Directory.GetFiles(ready))File.Copy(file,Path.Combine(path,Path.GetFileName(file)));
 TrustedGuideNpc activeNpc=Npc(100013548);
 using var store=FreshCombatQuestStore.Open(path,policy,registry,new CallbackFault(()=>activeNpc=activeNpc with{Generation=2}));
 var s=store.Read();var lease=store.BindAuthenticatedOwner(s.CharacterId);var ctx=new GuideHostContext(s.CharacterId,1,true,true,1,s.Position);using var session=new GuideSession(new(),store,lease,()=>ctx,_=>activeNpc,s.CharacterId,1);
 var open=session.Handle(new(1,ctx.Position.MapEpoch,ctx.Position.Revision,GuideOperation.Open,GuideAction.Submit,100013548,Guid.Empty));Check(open.Accepted,"callback fixture prompt");var r=session.Handle(new(2,ctx.Position.MapEpoch,ctx.Position.Revision,GuideOperation.Confirm,GuideAction.Submit,100013548,open.Prompt!.Token));
 Check(!r.Accepted&&r.Receipt is null&&r.Code=="commit_uncertain","NPC mutated during real disk commit no receipt");Check(store.Read().TotalExperience==920,"disk truth retained despite changed NPC");Check(!session.Handle(new(3,ctx.Position.MapEpoch,ctx.Position.Revision,GuideOperation.Read,GuideAction.Accept,0,Guid.Empty)).Accepted,"NPC callback uncertainty faultclosed");
}
// Read/Cancel during command interpolation must never persist a pose or retire1202 submit authority.
using(var f=new Fixture(PathFor(),policy,registry,true)) {
 f.Activate();f.Start();for(int i=0;i<3;i++){f.Select(i);f.Time.Advance(750);f.Kill();}f.Move(policy.Verifier.Position);
 var saved=f.Store.Read();var savedBytes=f.Store.ReadCommittedBytes();var submit1202=f.Store.PrepareQuest1202Submit(f.Lease,saved,f.Activation());
 var live=new GuideHostContext(saved.CharacterId,1,true,true,1,saved.Position with{X=saved.Position.X+0.7});
 using var session=new GuideSession(new(),f.Store,f.Lease,()=>live,e=>Npc(e),saved.CharacterId,1);long id=0;
 GuideReply Read(GuideOperation op=GuideOperation.Read)=>session.Handle(new(++id,live.Position.MapEpoch,live.Position.Revision,op,GuideAction.Accept,0,Guid.Empty));
 var reply=Read();Check(reply.Accepted&&reply.View!.StoreRevision==saved.StoreRevision&&reply.Prompt is null&&reply.Receipt is null,"same command interpolated Read returns persisted state");
 live=live with{Position=live.Position with{Revision=live.Position.Revision+1,X=live.Position.X+0.3}};reply=Read();Check(reply.Accepted&&reply.View!.AggregateSha256==saved.AggregateSha256,"next live command Read permits lagged persistent pose");
 reply=Read(GuideOperation.Cancel);Check(reply.Accepted&&reply.Prompt is null&&reply.Receipt is null,"moving Cancel readonly");Check(savedBytes.SequenceEqual(f.Store.ReadCommittedBytes()),"Read Cancel no disk/world/quest writes");
 live=live with{Position=live.Position with{Revision=saved.Position.Revision-1}};Check(!Read().Accepted,"future stored revision rejected");
 live=live with{Position=saved.Position with{MapEpoch=saved.Position.MapEpoch+1}};Check(!Read().Accepted,"wrong epoch Read rejected");
 live=live with{Position=saved.Position with{X=double.NaN}};Check(!Read().Accepted,"nonfinite live pose Read rejected");
 live=live with{Position=saved.Position with{MapId=2}};Check(!Read().Accepted,"wrong map Read rejected");
 live=live with{Position=saved.Position,CharacterId="foreign"};Check(!Read().Accepted,"wrong owner Read rejected");live=live with{CharacterId=saved.CharacterId};
 Check(savedBytes.SequenceEqual(f.Store.ReadCommittedBytes()),"all Read rejection paths unchanged disk");
 var done=f.Store.SubmitQuest1202(f.Lease,saved,submit1202);Check(done.TotalExperience==270,"Guide Read Cancel did not retire1202 submit capability");
}
using(var f=new Fixture(PathFor(),policy,registry,true)) {
 Complete1202(f);var saved=f.Store.Read();var live=new GuideHostContext(saved.CharacterId,1,true,true,1,saved.Position);using var session=new GuideSession(new(),f.Store,f.Lease,()=>live,e=>Npc(e),saved.CharacterId,1);
 var open=session.Handle(new(1,2,live.Position.Revision,GuideOperation.Open,GuideAction.Accept,100013420,Guid.Empty));Check(open.Accepted,"read preserve fixture open");
 live=live with{Position=live.Position with{X=live.Position.X+0.2}};var read=session.Handle(new(2,2,live.Position.Revision,GuideOperation.Read,GuideAction.Accept,0,Guid.Empty));Check(read.Accepted,"Read does not dismiss existing Guide prompt");
 Check(!session.Handle(new(3,2,live.Position.Revision,GuideOperation.Open,GuideAction.Accept,100013420,Guid.Empty)).Accepted,"Open still rejects nonpersisted interpolated pose");
 live=live with{Position=saved.Position};open=session.Handle(new(4,2,live.Position.Revision,GuideOperation.Open,GuideAction.Accept,100013420,Guid.Empty));
 live=live with{Position=live.Position with{X=live.Position.X+0.2}};read=session.Handle(new(5,2,live.Position.Revision,GuideOperation.Read,GuideAction.Accept,0,Guid.Empty));Check(read.Accepted,"Read pure capability observation");
 live=live with{Position=saved.Position};Check(session.Handle(new(6,2,live.Position.Revision,GuideOperation.Confirm,GuideAction.Accept,100013420,open.Prompt!.Token)).Accepted,"Read preserved Guide capability");
}
Console.WriteLine(JsonSerializer.Serialize(new{passed=checks,failed=0,actualDisk=true,actualHost=false,engine=false}));return 0;
sealed class Fault(QuestStoreFaultPoint point):IQuestStoreFaultInjector {public void Hit(QuestStoreFaultPoint actual){if(actual==point)throw new IOException("injected");}}

sealed class CallbackFault(Action callback):IQuestStoreFaultInjector {public void Hit(QuestStoreFaultPoint point){if(point==QuestStoreFaultPoint.AfterCommitPublish)callback();}}
