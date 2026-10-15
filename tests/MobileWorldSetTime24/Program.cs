using Jianxia2.BusinessHost;
using Jianxia2.Server.GS.WorldSetTime24;
int checks=0;void Check(bool value,string label){if(!value)throw new Exception(label);checks++;}
bool Unknown(Func<uint> read){try{read();return false;}catch(InvalidOperationException e)when(e.Message=="worldset_time24_not_yet_sampled"){return true;}}
uint frame=1;int calls=0;long sample=0;bool fail=false;
var cache=new New_CachedWorldSetTime24(()=>frame,()=>{calls++;if(fail)throw new IOException("sample");return sample;});
Check(Unknown(cache.ReadCurrentRaw24),"no fabricated initial raw24");
Check(cache.SampleAtWorldSetPoint() is null&&calls==0&&Unknown(cache.ReadCurrentRaw24),"noneligible frame no time observation");
frame=16;sample=0x1_0000_0007;Check(cache.SampleAtWorldSetPoint()==sample&&cache.ReadCurrentRaw24()==7&&cache.LastFullTimeSample==sample,"full64 retained low32 stored");
frame=17;sample=123;Check(cache.SampleAtWorldSetPoint() is null&&calls==1&&cache.ReadCurrentRaw24()==7,"held cache not per-read UTC");
frame=32;sample=-1;Check(cache.SampleAtWorldSetPoint()==-1&&cache.ReadCurrentRaw24()==uint.MaxValue,"normal minus1 low32 retained");
Check(cache.SampleAtWorldSetPoint()==-1&&calls==3,"no invented repeated-frame dedup");
fail=true;bool threw=false;try{cache.SampleAtWorldSetPoint();}catch(IOException){threw=true;}Check(threw&&cache.ReadCurrentRaw24()==uint.MaxValue&&cache.LastFullTimeSample==-1,"exception preserves earlier sample");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);if(Directory.Exists(output))throw new IOException("fresh output required");
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
MobileBootstrapLaunch.PrepareSaveDirectory(output,MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission);
var time=new Clock();var host=new BusinessServer(new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),output,args[1],0,
 AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),
 MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroRepeatedAdmission)),time);
try{
 Check(Unknown(host.ReadMobileGlobalTime24),"Host owner unknown before real stage");host.StartAsync().GetAwaiter().GetResult();
 for(int i=1;i<=15;i++){time.Advance();host.PollMobileBootstrapOnce();}
 Check(host.MobileBootstrapDiagnostics.Accepted==15&&Unknown(host.ReadMobileGlobalTime24),"actual first15 accepted frames do not fabricate time24");
 time.Seconds=0x1_0000_0007;time.Advance();host.PollMobileBootstrapOnce();
 Check(host.MobileBootstrapDiagnostics.Accepted==16&&host.ReadMobileGlobalTime24()==7&&host.MobileGlobalTime24FullSample==time.Seconds,"actual core16 samples full seconds/low32");
 time.Seconds=200;long reads=time.UtcReads;for(int i=17;i<=31;i++){time.Advance();host.PollMobileBootstrapOnce();}
 Check(host.ReadMobileGlobalTime24()==7&&host.MobileGlobalTime24FullSample==0x1_0000_0007,"actual skipped frames preserve cache");
 Check(time.UtcReads==reads,"no wall samples on unqualified actual visits");
 time.Seconds=-1;time.Advance();host.PollMobileBootstrapOnce();
 Check(host.MobileBootstrapDiagnostics.Accepted==32&&host.ReadMobileGlobalTime24()==uint.MaxValue&&host.MobileGlobalTime24FullSample==-1,"actual core32 supports wall regression without clamp");
 for(int i=33;i<=47;i++){time.Advance();host.PollMobileBootstrapOnce();}
 time.Fail=true;time.Advance();threw=false;try{host.PollMobileBootstrapOnce();}catch(IOException){threw=true;}
 Check(threw&&host.ReadMobileGlobalTime24()==uint.MaxValue,"actual provider failure retains prior raw24 and propagates");
}finally{time.Fail=false;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
Console.WriteLine($"PASS {checks} actual Host time24 checks");
sealed class Clock:TimeProvider{
 long ticks;public long Seconds=1700000000,UtcReads;public bool Fail;
 public override long TimestampFrequency=>TimeSpan.TicksPerSecond;public override long GetTimestamp()=>ticks;
 public override DateTimeOffset GetUtcNow(){UtcReads++;if(Fail)throw new IOException("time_provider_failure");return DateTimeOffset.FromUnixTimeSeconds(Seconds);}
 public void Advance()=>ticks+=56*TimeSpan.TicksPerMillisecond;
 public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new Inert();
 sealed class Inert:ITimer{public bool Change(TimeSpan d,TimeSpan p)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
