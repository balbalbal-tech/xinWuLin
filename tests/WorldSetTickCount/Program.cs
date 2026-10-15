using Jianxia2.Server.GS.WorldSetTickCount;
using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
int checks=0;void Check(bool x){if(!x)throw new Exception("check"+(checks+1));checks++;}
uint Elapsed(Recovered_Timeval before,Recovered_Timeval now)=>new Recovered_OwnedTickCount(new Sequence(before,now)).ReadElapsed();
Check(Elapsed(new(10,100000),new(11,600000))==1500);
Check(Elapsed(new(10,800000),new(11,100000))==300);
Check(Elapsed(new(10,800000),new(9,700000))==unchecked((uint)-1100));
Check(Elapsed(new(0,0),new(4294968,0))==704);
Check(Elapsed(new(10,800000),new(10,799999))==uint.MaxValue); // borrow then signed seconds*1000 +999
var log=new List<string>();var memory=new Memory(log);var external=new Callback(()=>{log.Add("time");return new(2,300);});
Check(Recovered_WorldSetTickCount.Read4f2fdc(memory,external)==999);
Check(string.Join(",",log)=="got,time,micro1,micro2,seconds");
log.Clear();memory=new(log);try{Recovered_WorldSetTickCount.Read4f2fdc(memory,new Callback(()=>throw new InvalidOperationException("missing")));throw new Exception("accepted");}catch(InvalidOperationException){Check(log.SequenceEqual(new[]{"got"}));}
var clock=new Clock();clock.Now=DateTimeOffset.UnixEpoch.AddTicks(-1);
var adapter=new New_TimeProviderGetTimeOfDay(clock);var t=adapter.GetTimeOfDay44b548();Check(t.Seconds==-1&&t.Microseconds==999999);
clock.Now=DateTimeOffset.UnixEpoch.AddSeconds(10).AddTicks(8000000);var owned=new Recovered_OwnedTickCount(adapter);
clock.Now=DateTimeOffset.UnixEpoch.AddSeconds(11).AddTicks(1000000);Check(owned.ReadElapsed()==300);
clock.Now=DateTimeOffset.UnixEpoch.AddSeconds(9).AddTicks(7000000);Check(owned.ReadElapsed()==unchecked((uint)-1100));
Console.WriteLine($"PASS {checks} WorldSet CTickCount checks");
sealed class Sequence(params Recovered_Timeval[] values):IExternal_TickGetTimeOfDay {int next;public Recovered_Timeval GetTimeOfDay44b548()=>values[next++];}
sealed class Callback(Func<Recovered_Timeval> call):IExternal_TickGetTimeOfDay {public Recovered_Timeval GetTimeOfDay44b548()=>call();}
sealed class Clock:TimeProvider {public DateTimeOffset Now;public override DateTimeOffset GetUtcNow()=>Now;public override long GetTimestamp()=>throw new Exception("monotonic clock forbidden");}
sealed class Memory(List<string> log):IExternal_PlayerCallbackMemory
{
 int count;
 public ulong Read64(ulong address)
 {
  if(address==Recovered_WorldSetTickCount.InstanceGot){log.Add("got");return 0x1000;}
  if(address==0x1008){count++;log.Add("micro"+count);return count==1?500u:400u;}
  if(address==0x1000){log.Add("seconds");return 1;}
  throw new InvalidOperationException("unknown");
 }
 public uint Read32(ulong a)=>throw new Exception();public void Write32(ulong a,uint v)=>throw new Exception();
}
