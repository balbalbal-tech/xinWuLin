using Jianxia2.Server.GS.CheckerRouting;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception($"check{checks}");}
var pool=new Recovered_LoadedPlayerPool(6,3,new ulong[]{0,101,102,0,201,202});
Check(pool.EmptyLoadedBlocks==2&&pool.Next(0)==0&&pool.Find(3)==0);
var reset=new Reset();Check(pool.AcquireAndReset(reset,out var p)==1&&p==101);
Check(reset.Events.SequenceEqual(new[]{"reset101","index101:1"})&&pool.EmptyLoadedBlocks==1);
Check(pool.Acquire(out p)==2&&p==102);
Check(pool.Acquire(out p)==4&&p==201&&pool.EmptyLoadedBlocks==0);
Check(pool.Next(2)==4&&pool.Release(1)&&pool.Find(1)==101&&pool.Next(0)==2);
Check(pool.Acquire(out p)==1&&p==101); // Reuses backing, permutation end selected.
Check(!pool.Release(3)&&!pool.Release(0));
Check(pool.Release(1)&&pool.Release(2)&&pool.EmptyLoadedBlocks==1);
reset.Fail=true;try{pool.AcquireAndReset(reset,out p);throw new Exception("did not throw");}catch(ApplicationException){Check(pool.Next(0)==2&&pool.EmptyLoadedBlocks==0&&reset.Events.Last()=="reset102");}
try{_ = new Recovered_LoadedPlayerPool(6,3,new ulong[]{0,101,102,0,0,0});throw new Exception("accepted unloaded");}catch(ArgumentException){Check(true);}
Console.WriteLine($"PASS {checks}");
sealed class Reset:IExternal_AcquiredPlayerReset
{
 public List<string> Events=new();public bool Fail;
 public void Reset4dacd6(ulong p){Events.Add($"reset{p}");if(Fail)throw new ApplicationException("fixture reset");}
 public void AssignIndex4dcf06(ulong p,int i)=>Events.Add($"index{p}:{i}");
}
