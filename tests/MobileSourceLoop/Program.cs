using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.SourceFrameClock;
using Jianxia2.Server.GS.SourceLoop;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
if(args.Length!=3)throw new ArgumentException("source maps fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh output required");
int checks=0;
void Check(bool v,string label){if(!v)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Throws(Action a,string reason){try{a();throw new Exception("did not reject "+reason);}catch(InvalidOperationException e)when(e.Message==reason){Check(true,reason);}}
var observed=new ObservedClock{Now=new(100,0),Cpu=100};var clock=new New_BoundedSourceFrameClock(observed);var world=new ObservedWorld();
var core=new KCoreServerShell(clock,world,enableSourceBaselineReset:true,sourceGate:clock);core.Init();
Check(core.Breathe() is {Advanced:true,Frame:1,Timing:TimingModel.ObservedGsGate_NewDotNetSourceClock_BoundedDomain},"original gate enters existing core with exactly frame1");
Check(observed.CpuReads==0&&world.Calls==1&&ReferenceEquals(world.Clock,clock),"wall accept skips CPU and reuses one world/clock owner");
observed.Now=new(100,55000);Check(!core.Breathe().Advanced&&core.Frame==1&&observed.CpuReads==1,"55ms rejected without world dispatch");
observed.Now=new(100,56000);Check(core.Breathe().Frame==2&&world.Calls==2&&observed.CpuReads==1,"56ms accepted once without CPU history write");
observed.Cpu=1_000_100;Check(core.Breathe().Frame==3&&clock.Diagnostics.CpuForced==1,"actual gate CPU threshold advances same core once");
Check(world.Frames.SequenceEqual(new long[]{1,2,3}),"accepted frame sequence has no jump or duplicate world loop");
Check(core.Fidelity.CpuClockForcedAdvanceImplemented&&core.Fidelity.OriginalGettimeofdayBaselineBugImplemented&&!core.Fidelity.OriginalInt32OverflowEmulated,"source timer/CPU fidelity remains separate from restricted frame domain");
observed.NextWalls.Enqueue(new(101,500000));observed.NextWalls.Enqueue(new(102,800000));observed.Now=new(102,800000);core.ResetFrameBaseline();
Check(core.Frame==3&&core.FrameBaseline==3&&core.BaselineDiagnostics.TimerStopMilliseconds==1500,"existing reset retains frame and takes separate source stop/start observations");
Check(clock.ElapsedMilliseconds==800,"source baseline microsecond defect remains visible after reset");
Check(core.Breathe().Frame==4&&world.Frames[^1]==4,"post-reset catchup still advances only one core frame");
observed.Now=new(101,999000);Throws(()=>core.Breathe(),"source_loop_negative_elapsed_unsupported");Check(core.Frame==4&&world.Calls==4&&clock.Diagnostics.Failure=="source_loop_negative_elapsed_unsupported","unsupported negative elapsed stops before world mutation");
observed.Now=new(102,800000);Throws(()=>clock.Observe(uint.MaxValue,0),"source_loop_frame_domain_unsupported");Throws(()=>clock.Observe(int.MaxValue,0),"source_loop_frame_domain_unsupported");
Check(Recovered_SourceFrameClock.AcceptedFrameAt67B4D3(uint.MaxValue)==0,"pure source frame0 wrap stays independently represented");
var other=new New_BoundedSourceFrameClock(new ObservedClock());var mismatch=new KCoreServerShell(clock,world,sourceGate:other);Throws(mismatch.Init,"source_gate_clock_owner_mismatch");
var monotonic=new MonotonicClock();var old=new KCoreServerShell(monotonic,new ObservedWorld());old.Init();Check(old.Breathe().Frame==1&&!old.Breathe().Advanced&&old.Fidelity.Timing==TimingModel.ObservedGsGate_NewMonotonicClock_CheckedRange,"default core preserves previous monotonic path");
string projectionPath=Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"),east=Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),west=Path.Combine(root,MobileMapDefinition.Resolve(8).NavigationRelativePath);
string[] cli=["--mobile-bootstrap-profile",MobileBootstrapLaunch.EquipmentCrossMapProfile,"--mobile-bootstrap-projection",projectionPath,"--business-data",Path.Combine(root,"server-business/ModernLua/data/npc-learning"),"--maps",args[1],"--data-dir",output,"--adventure-navigation",east,"--mobile-navigation",west];
Check(MobileBootstrapLaunch.Parse(cli) is {EnableSourceLoop:false},"new scheduler CLI defaults off");Check(MobileBootstrapLaunch.Parse([..cli,"--mobile-source-loop","true"]) is {EnableSourceLoop:true},"strict explicit scheduler flag selects source-loop");
try{_ =MobileBootstrapLaunch.Parse([..cli,"--mobile-source-loop","True"]);throw new Exception("uppercase allowed");}catch(ArgumentException){Check(true,"scheduler flag rejects noncanonical boolean");}
var projection=MobileBootstrapLaunch.ReadProjection(projectionPath);MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotEquipmentCrossMapAdmission);
var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,AdventureNavigationPath:east,
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotEquipmentCrossMapAdmission,MobileNavigationPath:west,EnableBoundedPortalLifetimeTransfer:true,EnableSourceLoop:true)));
using var client=new MobileBootstrapClient(requireGodotPresentation:true,enableRepeatedPath:true,enableOrdinaryCreature:true,enableEquipmentCrossMap:true,enableNativeClock:true);
void Until(Func<bool> done,string label){long end=Environment.TickCount64+8000;while(true){client.Pump();if(done())return;if(Environment.TickCount64>end)throw new TimeoutException(label+":"+client.Phase+":"+client.Failure);Thread.Sleep(1);}}
T Call<T>(ushort op,Versioned request)where T:Versioned{string id=client.SendControl(op,request);T? value=null;Until(()=>{while(client.ControlReplies.TryDequeue(out var r))if(r.RequestId==id)value=(T)r.Value;return value is not null;},"control");return value!;}
try
{
 host.StartAsync().GetAwaiter().GetResult();Check(client.ConnectAsync("127.0.0.1",host.Port).GetAwaiter().GetResult(),"source-loop actual TCP transport");
 var auth=Call<AuthResult>(Op.AuthRegister,new AuthRequest{Username="clock"+Guid.NewGuid().ToString("N")[..12],Password=Guid.NewGuid().ToString("N")});Check(auth.Success,"unchanged client/auth protocol admitted");
 var created=Call<AdventureCreateResult>(AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="时钟甲",AppearanceId=1011,Gender="male",PolicyId=AdventureInitialPolicy.Id,PolicyVersion=AdventureInitialPolicy.Version});Check(created.Accepted&&created.Saved,"actual fresh role durable creation");
 Check(Call<ActionResult>(Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId}).Success,"actual selection under source-loop");Until(()=>client.Phase==MobileBootstrapPhase.Loading,"44");Check(client.CompleteMapLoad(client.ScopeEpoch),"actual45 map admission");Until(()=>client.Phase==MobileBootstrapPhase.InMap&&client.RepeatedPath is not null,"82/56");Check(client.Presentation.Hero is not null,"actual live owner presentation");
 Until(()=>client.NativeClock.PongCount>0&&!client.NativeClock.Pending,"native3/4");Check(client.NativeClock.PongCount>0,"unchanged writer delivers real3/4");
 var before=host.MobileSourceLoopDiagnostics;Until(()=>host.MobileSourceLoopDiagnostics.Gate!.WallAccepted>before.Gate!.WallAccepted,"next actual source frame");var after=host.MobileSourceLoopDiagnostics;
 Check(after.Enabled&&after.Gate is {Observations:>0,WallAccepted:>0,Failure:null},"production Host uses source gate observations");
 Check(after.Gate!.Rejected>0,"production idle polling records actual gate rejection");Console.WriteLine($"OBSERVED wall={after.Gate.WallAccepted} cpuForced={after.Gate.CpuForced} rejected={after.Gate.Rejected}");
}
finally{client.Dispose();host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Check(true,"production source-loop cancellation joins cleanly");Console.WriteLine($"FINALPASS {checks} bounded source Host checks; no skill clock or writer replacement");
sealed class ObservedClock:IExternal_SourceLoopClock{public Recovered_Timeval Now;public uint Cpu;public int CpuReads;public Queue<Recovered_Timeval> NextWalls=new();public Recovered_Timeval ReadWallTime()=>NextWalls.TryDequeue(out var v)?v:Now;public uint ReadCpuClockLow32(){CpuReads++;return Cpu;}}
sealed class ObservedWorld:ICoreWorldSet{public int Calls;public List<long> Frames=new();public IFrameClock? Clock;public void MsgLoop(FrameContext c){if(c.Frame<1||c.ElapsedMilliseconds<0)throw new Exception("world domain");}public void MainLoop(FrameContext c,IFrameClock clock){Calls++;Frames.Add(c.Frame);Clock=clock;}}
sealed class MonotonicClock:IFrameClock{public long ElapsedMilliseconds=>0;public long WallClockSeconds=>0;}
