using Jianxia2.BusinessScripts;
using System.Text;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;


if(args.Length!=5)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
string navigation=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz");
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
string west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
var clock=new TestClock();
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:navigation,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true)),clock);
var clients=new List<MobileBootstrapClient>();int checks=0;long clientMs=0;
void Check(bool value,string name){if(!value)throw new Exception("ASSERT:"+name);checks++;}
MobileBootstrapClient NewClient(){var c=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true,monotonicMilliseconds:()=>clientMs);clients.Add(c);return c;}
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){clock.Advance(56);host.PollMobileBootstrapOnce();foreach(var c in clients)c.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label);Thread.Yield();}}
T Call<T>(MobileBootstrapClient c,ushort op,Versioned request)where T:Versioned
{string id=c.SendControl(op,request);T? value=null;Until(()=>{while(c.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control"+op);return value!;}
void Ready(MobileBootstrapClient c){Until(()=>c.Phase==MobileBootstrapPhase.Loading,"44");Check(c.CompleteMapLoad(c.ScopeEpoch),"45");Until(()=>c.Phase==MobileBootstrapPhase.InMap&&c.RepeatedPath is not null,"42 and56");}
string originals=Path.GetFullPath(args[3]),table=Path.GetFullPath(args[4]);
var handles=new List<(NewMobileRuntimeRegistry Registry,NewMobileRuntimeHandle Handle)>();
host.BeforeMobilePlayerPublishForTest=(r,h)=>handles.Add((r,h));
(MobileBootstrapClient Client,AuthResult Auth,uint Role) Create(string name,bool select,bool ready)
{
 var c=NewClient();Check(c.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"connect "+name);
 var auth=Call<AuthResult>(c,Op.AuthRegister,new AuthRequest{Username="a"+Guid.NewGuid().ToString("N")[..16],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"register "+name);
 var created=Call<AdventureCreateResult>(c,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name=name,AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"create "+name);
 if(select){Check(Call<ActionResult>(c,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"select "+name);if(ready)Ready(c);}
 return(c,auth,created.CharacterId);
}
void Fence(MobileBootstrapClient c)
{
 Until(()=>!c.NativeClock.Pending,"drain prior native clock exchange");
 long before=c.NativeClock.PongCount;clientMs+=1001;
 Until(()=>c.NativeClock.PongCount>before,"production native3/4 FIFO fence");
 Check(true,"actual facade native-clock FIFO fence");
}
void Reject<T>(Action action,string name)where T:Exception{try{action();throw new Exception(name);}catch(T){Check(true,name);}}
var held=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);var release=new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
try
{
 // Fourth announcement is independently executable as an exact source root,
 // but the original task table cannot reach it through the unimplemented prefix.
 Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
 var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
 var fourthTexts=new List<byte[]>();
 using(var fourthRoot=new New_ScheduledAnnouncementScripts(originals,raw=>fourthTexts.Add(raw),_=>throw new Exception("unexpected original Lua failure")))
  fourthRoot.Execute7eda68(404902687u,"main",ReadOnlyMemory<byte>.Empty,-1);
 Check(fourthTexts.Count==1&&gbk.GetString(fourthTexts[0]).Contains("冷香菱",StringComparison.Ordinal),"fourth exact original main executes only in independent byte-root provider test");
 New_ScheduledAnnouncementScripts? reentrant=null;
 reentrant=new(originals,_=>reentrant!.Execute7eda68(1962429649u,"main",ReadOnlyMemory<byte>.Empty,-1),_=>{});
 using(reentrant)
 {
  Reject<InvalidOperationException>(()=>reentrant.Execute7eda68(1962429649u,"main",ReadOnlyMemory<byte>.Empty,-1),"real main provider cannot reenter its active Lua owner");
  Reject<ObjectDisposedException>(()=>reentrant.Execute7eda68(1962429649u,"main",ReadOnlyMemory<byte>.Empty,-1),"provider reentrancy failure retires exact owner");
 }
 New_ScheduledAnnouncementScripts? disposeDuringCallback=null;
 disposeDuringCallback=new(originals,_=>disposeDuringCallback!.Dispose(),_=>{});
 using(disposeDuringCallback)
 {
  Reject<InvalidOperationException>(()=>disposeDuringCallback.Execute7eda68(1962429649u,"main",ReadOnlyMemory<byte>.Empty,-1),"real provider cannot dispose active Lua call");
  Reject<ObjectDisposedException>(()=>disposeDuringCallback.Execute7eda68(1962429649u,"main",ReadOnlyMemory<byte>.Empty,-1),"active disposal failure retires owner after unwinding");
 }
 host.StartAsync().GetAwaiter().GetResult();
 var first=Create("通告甲",true,true);var firstLease=handles[^1];
 var second=Create("通告乙",true,false);var secondLease=handles[^1];
 var loading=second;var authOnly=Create("通告丙",false,false);
 using(var driver=host.CreateScheduledAnnouncementTestDriver(originals,table))
 {
  Check(driver.Advance(4,59)==1,"exact original time table selects 04:59 source announcement");
  Until(()=>first.Client.SystemAnnouncements.Count==1,"actual original main to ready peer cache");
  string expected="--------------------------------\n      世界BOSS即将刷新，请关注世界通告   \n---------------------------------------";
  Check(first.Client.SystemAnnouncements[0]==expected,"original GBK source text arrives exact mobile UTF8");
  Fence(loading.Client);Fence(authOnly.Client);Check(loading.Client.SystemAnnouncements.Count==0&&authOnly.Client.SystemAnnouncements.Count==0,"not-ready and auth-only peers receive no announcement");
  Check(driver.Advance(4,59)==0,"same-minute source scheduler does not redispatch");Fence(first.Client);Check(first.Client.SystemAnnouncements.Count==1,"same-minute no duplicate wire delivery");
 }
 Ready(second.Client);
 using(var bothReady=host.CreateScheduledAnnouncementTestDriver(originals,table))Check(bothReady.Advance(4,59)==1,"actual original main broadcasts after both leases ready");
 Until(()=>first.Client.SystemAnnouncements.Count==2&&second.Client.SystemAnnouncements.Count==1,"two actual online ready players receive same original announcement");
 Check(first.Client.SystemAnnouncements[^1]==second.Client.SystemAnnouncements[0],"both ready players receive identical source text");
 // Hold actual old-connection writes, then retire its live player lease through
 // a genuine resume on a new TCP connection before releasing the writer.
 host.BeforeOutboundWriteForTest=(op,ct)=>{if(op!=75)return Task.CompletedTask;held.TrySetResult();return release.Task.WaitAsync(ct);};
 using(var transferDriver=host.CreateScheduledAnnouncementTestDriver(originals,table))Check(transferDriver.Advance(4,59)==1,"second independent test owner executes original main");
 Until(()=>held.Task.IsCompleted,"real announcement waiting before socket write");
 var replacement=NewClient();Check(replacement.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"replacement socket");
 Check(Call<AuthResult>(replacement,Op.AuthResume,new ResumeRequest{Token=first.Auth.Token}).Success,"actual resume retires announcement recipient lease");
 Reject<InvalidOperationException>(()=>firstLease.Registry.Capture(firstLease.Handle),"old player lease no longer live");
 Check(Call<ActionResult>(replacement,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=first.Role}).Success,"new selected lease");Ready(replacement);
 release.TrySetResult();host.BeforeOutboundWriteForTest=null;
 Until(()=>first.Client.Phase==MobileBootstrapPhase.Failed&&second.Client.SystemAnnouncements.Count==2,"replacement notification after stale announcement cancellation");
 Check(first.Client.Failure=="mobile_session_replaced"&&first.Client.SystemAnnouncements.Count==0,"replaced connection cannot expose old cache");Fence(replacement);Check(replacement.SystemAnnouncements.Count==0,"old queued announcement not rebound to replacement scope");
 second.Client.Disconnect();Until(()=>{try{secondLease.Registry.Capture(secondLease.Handle);return false;}catch(InvalidOperationException){return true;}},"disconnect retires live broadcast target");
 using(var freshDriver=host.CreateScheduledAnnouncementTestDriver(originals,table))Check(freshDriver.Advance(5,59)==1,"exact table selects second original announcement");
 Until(()=>replacement.SystemAnnouncements.Count==1,"new live owner receives subsequent source message");
 Check(replacement.SystemAnnouncements[0].Contains("超级世界BOSS",StringComparison.Ordinal)&&second.Client.SystemAnnouncements.Count==0,"disconnected peer excluded while live replacement receives");
 using(var third=host.CreateScheduledAnnouncementTestDriver(originals,table))
 {
  Check(third.Advance(14,1)==1,"first 14:01 row executes original battlefield announcement only");
  Until(()=>replacement.SystemAnnouncements.Count==2,"third original main delivery");Check(replacement.SystemAnnouncements[1].Contains("战  场  已  开  启",StringComparison.Ordinal),"third source text exact branch");
  Reject<NotSupportedException>(()=>third.Advance(14,1),"later same-minute unimplemented battle task rejects without skipping");
  Reject<ObjectDisposedException>(()=>third.Advance(14,1),"partially executed schedule owner retired");
  Check(replacement.SystemAnnouncements.Count==2,"already delivered first-row announcement is not rolled back");
 }
 using(var blocked=host.CreateScheduledAnnouncementTestDriver(originals,table))
 {
  Reject<NotSupportedException>(()=>blocked.Advance(14,18),"real CallBoss prefix blocks later fourth announcement");
  Reject<ObjectDisposedException>(()=>blocked.Advance(14,18),"unsupported task retires finite scheduler owner");
 }
 Fence(replacement);Check(replacement.SystemAnnouncements.Count==2,"failed unimplemented task cannot leak later announcement");
 Console.WriteLine($"FINALPASS {checks} original time-table/main/provider to actual mobile75 TCP checks");
}
finally{release.TrySetResult();foreach(var c in clients)c.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
