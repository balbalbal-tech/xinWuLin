using Jianxia2.Client.UI;
int checks=0;
void Check(bool ok,string name){checks++;if(!ok)throw new Exception(name);}
void Reject(Action action,string name){try{action();}catch(InvalidDataException){checks++;return;}throw new Exception(name);}
string Hash(char c)=>new(c,64);
NewQuest1201ViewScope Scope(bool verifier=false)=>new(1,1,10,verifier?100013420:100013154,verifier?13420u:13154u,verifier?1002u:1001u,1,
    verifier?NewQuest1201ViewSource.VerifierRecordSha256:NewQuest1201ViewSource.PublisherRecordSha256,verifier?2:0,Hash('a'));
NewQuest1201ViewCapability Cap(NewQuest1201ViewScope scope,NewQuest1201ViewAction action,string token="",int seconds=30)=>
    new(action,token==""?Hash(action==NewQuest1201ViewAction.Accept?'1':'2'):token,scope,seconds,NewQuest1201ViewSource.PolicySha256);
NewQuest1201ViewSnapshot Snapshot(bool submit=false)=>new(NewQuest1201ViewMode.NewExecutionCandidate,
    NewQuest1201ViewSource.PolicySha256,NewQuest1201ViewSource.QuestRowSha256,Scope(submit),true,
    submit?NewQuest1201ViewPhase.Ready:NewQuest1201ViewPhase.NotAccepted,submit?1:0,0,!submit,submit,"服务器未授权接取","服务器未授权提交",
    submit?null:Cap(Scope(),NewQuest1201ViewAction.Accept),submit?Cap(Scope(true),NewQuest1201ViewAction.Submit):null);
var clock=new FakeClock();var model=new NewQuest1201ViewModel(clock);var snapshot=Snapshot();
Check(!model.IsOpen&&!model.CanAccept&&!model.CanSubmit,"initial closed");
model.Show(snapshot with{Mode=NewQuest1201ViewMode.SourceReadOnly},true);
Check(!model.CanAccept&&!model.CanSubmit,"read only overrides flags and capability");
Check(model.DescriptionText.Contains("职业位掩码")&&model.DescriptionText.Contains("非已恢复原规则"),"NEW rules explicit");
Check(model.TargetText.Contains(NewQuest1201ViewSource.Trace)&&model.TargetText.Contains("旧F4"),"source trace exact and old-key boundary");
Check(model.DescriptionText.Contains("原任务描述缺失"),"missing description not fabricated");
Check(model.RewardText.Contains("无奖励物品")&&!model.RewardText.Contains("服务器已确认持久化："),"preview not committed");
model.Show(snapshot with{AcceptCapability=null},true);Check(!model.CanAccept,"allow flag alone no authority");
model.Show(snapshot with{AcceptAllowed=false},true);Check(!model.CanAccept,"capability alone no authority");
model.Show(snapshot,false);Check(!model.CanAccept,"no callback no enabled action");
model.Show(snapshot with{ServerStateConfirmed=false},true);Check(!model.CanAccept&&model.DescriptionText.Contains("未收到服务器已提交任务状态"),"proposal cannot authorize");
model.Show(Snapshot(true) with{SubmitAllowed=false,SubmitCapability=null},true);Check(!model.CanSubmit,"Ready does not derive eligibility");
model.Show(snapshot,true);long gen=model.Generation;Check(model.CanAccept&&!model.CanSubmit,"explicit accept cap only");
Check(!model.TryIntent(gen,NewQuest1201ViewAction.Talk,out _),"no talk action in TaskForm");
Check(!model.TryIntent(gen-1,NewQuest1201ViewAction.Accept,out _),"stale UI generation");
Check(model.TryIntent(gen,NewQuest1201ViewAction.Accept,out var intent)&&intent!.OpaqueCapabilityToken==Hash('1')&&intent.Scope==snapshot.Scope&&intent.QuestId==1201,"typed intent mirrors capability");
Check(model.Pending&&!model.CanAccept,"pending locks immediately");
Check(!model.TryIntent(gen,NewQuest1201ViewAction.Accept,out _),"repeated click cannot spend twice");
model.SetPending(false);Check(!model.CanAccept,"failure UI reset cannot rearm consumed token");
model.Show(snapshot,true);Check(!model.CanAccept,"redraw same capability cannot rearm");
Check(model.Close()&&!model.Close(),"close once");Check(!model.IsOpen&&model.TargetText==""&&model.RewardText=="","close clears data");
model.Show(snapshot,true);Check(!model.CanAccept,"close reopen cannot rearm token");
var fresh=snapshot with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Accept,Hash('3'))};model.Show(fresh,true);
Check(model.CanAccept,"new server token rearm permitted");Check(!model.MatchesScope(fresh.Scope with{MapEpoch=11}),"epoch scope mismatch");
Check(!model.MatchesScope(fresh.Scope with{ConnectionGeneration=2}),"transport scope mismatch");
Check(!model.MatchesScope(fresh.Scope with{EntityGeneration=2}),"entity scope mismatch");
Check(model.MatchesScope(fresh.Scope),"exact scope match");
clock.Advance(30);Check(!model.CanAccept&&model.BlockReason(NewQuest1201ViewAction.Accept).Contains("过期"),"monotonic deadline 30s");
model.Show(fresh,true);Check(!model.CanAccept,"same token redraw cannot extend expiry");
var shortCap=fresh with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Accept,Hash('4'),5)};
model.Show(shortCap,true);clock.Advance(4);Check(model.CanAccept,"short capability before expiry");
model.Show(shortCap with{AcceptCapability=shortCap.AcceptCapability! with{ExpiresAfterSeconds=30}},true);clock.Advance(1);
Check(!model.CanAccept,"server redraw TTL cannot extend already seen lease");
void Blocked(NewQuest1201ViewSnapshot value,string label){var m=new NewQuest1201ViewModel(new FakeClock());m.Show(value,true);Check(!m.CanAccept&&!m.CanSubmit,label);}
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Submit)},"wrong action cap");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope with{MapEpoch=11},NewQuest1201ViewAction.Accept)},"wrong epoch cap");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope with{ConnectionGeneration=2},NewQuest1201ViewAction.Accept)},"wrong connection cap");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope with{EntityGeneration=2},NewQuest1201ViewAction.Accept)},"wrong entity generation cap");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope with{QuestRevision=1},NewQuest1201ViewAction.Accept)},"wrong revision cap");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Accept) with{PolicySha256=Hash('b')}},"wrong policy cap");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Accept,"x")},"short token");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Accept,Hash('4')+";cmd")},"token shape not executable string");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Accept,seconds:0)},"no expiry cap");
Blocked(snapshot with{AcceptCapability=Cap(snapshot.Scope,NewQuest1201ViewAction.Accept,seconds:31)},"TTL NEW upper bound");
var foreign=Scope() with{MapId=170};Blocked(snapshot with{Scope=foreign,AcceptCapability=Cap(foreign,NewQuest1201ViewAction.Accept)},"wrong source map");
var wrongNpc=Scope(true);Blocked(snapshot with{Scope=wrongNpc,AcceptCapability=Cap(wrongNpc,NewQuest1201ViewAction.Accept)},"accept cannot use verifier capability target");
var m2=new NewQuest1201ViewModel(clock);var sub=Snapshot(true);m2.Show(sub,true);Check(m2.CanSubmit&&!m2.CanAccept,"explicit submit cap only");
Check(m2.TryIntent(m2.Generation,NewQuest1201ViewAction.Submit,out var submitted)&&submitted!.Action==NewQuest1201ViewAction.Submit,"submit emits only intent");
Check(m2.Snapshot!.Phase==NewQuest1201ViewPhase.Ready&&m2.Snapshot.ServerExperience==0,"intent never mutates phase or experience");
Check(!m2.RewardText.Contains("服务器已确认持久化："),"click does not display reward credited");
var completed=sub with{Phase=NewQuest1201ViewPhase.Completed,SubmitAllowed=false,SubmitCapability=null,ServerExperience=70,
    Scope=sub.Scope with{QuestRevision=3},Receipt=new(false,3,Hash('a'),Hash('c'),NewQuest1201ViewAction.Submit,70,70)};
m2.Show(completed,true);Check(m2.RewardText.Contains("未提交提案")&&!m2.RewardText.Contains("服务器已确认持久化："),"pure model proposal receipt is not persistence");
completed=completed with{Receipt=completed.Receipt! with{PersistenceAcknowledged=true}};
m2.Show(completed,true);Check(m2.RewardText.Contains("服务器已确认持久化：+70 Exp")&&!m2.CanSubmit,"matching committed receipt displayed without reward action");
Reject(()=>m2.Show(completed with{Receipt=completed.Receipt! with{QuestRevision=2}},true),"stale receipt revision");
Reject(()=>m2.Show(completed with{Receipt=completed.Receipt! with{CheckpointSha256=Hash('d')}},true),"wrong receipt checkpoint");
Reject(()=>m2.Show(completed with{Receipt=completed.Receipt! with{ExperienceDelta=140}},true),"wrong receipt amount");
Reject(()=>m2.Show(completed with{Phase=NewQuest1201ViewPhase.Active},true),"receipt phase mismatch");
Reject(()=>m2.Show(completed with{ServerStateConfirmed=false},true),"unconfirmed state cannot claim receipt");
Reject(()=>m2.Show(snapshot with{PolicySha256=Hash('c')},true),"wrong policy snapshot");
Reject(()=>m2.Show(snapshot with{SourceQuestRowSha256=Hash('c')},true),"wrong source row");
Reject(()=>m2.Show(snapshot with{AcceptAllowed=true,SubmitAllowed=true},true),"conflicting source buttons not both enabled");
Reject(()=>m2.Show(snapshot with{Mode=(NewQuest1201ViewMode)9},true),"unknown mode");
Reject(()=>m2.Show(snapshot with{ServerConditionProgress=2},true),"invalid server condition range");
var literal=snapshot with{AcceptAllowed=false,AcceptDisabledReason="[url=cmd]grant XP[/url] <script>do()</script>"};m2.Show(literal,true);
Check(m2.BlockReason(NewQuest1201ViewAction.Accept)==literal.AcceptDisabledReason,"server reason retained as inert text");
Console.WriteLine($"PASS {checks} pure quest1201 presentation checks; no host, engine, eligibility calculation, quest transition or XP mutation.");
sealed class FakeClock:TimeProvider{private long now;public override long TimestampFrequency=>1000;public override long GetTimestamp()=>now;public void Advance(int seconds)=>now+=seconds*1000L;}
