using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
for(int n=1;n<=64;n++)
{
 var q=new MissileWorldMessageSlice(n);
 for(int i=0;i<n;i++)Check(q.TryAppend(new(i,int.MinValue+i,int.MaxValue-i,-i)));
 Check(!q.TryAppend(default)&&q.Count==n);
 for(int i=0;i<n;i++){Check(q.TryPop(out var m)&&m==new WorldMessage(i,int.MinValue+i,int.MaxValue-i,-i));Check(q.Count==n-i-1&&q.RetiredMessageCount==i+1);}
 Check(!q.TryPop(out _)&&q.Count==0);
}
var images=Enumerable.Range(0,4).Select(_=>new byte[0x120]).ToArray();foreach(var b in images)BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c,4),-1);
var owner=MissileCreationSlice.FromFreshIndexInitialization(0,images);owner.BindRegionObservation(0,true);for(int i=1;i<4;i++)owner.CreateFromCoordinateObservation(new(0,0,0,0,0));
var queue=new MissileWorldMessageSlice(4);queue.TryAppend(new(0xfa1,1,777,888));
var first=queue.DispatchOne(owner,id=>{Check(queue.Count==0&&queue.RetiredMessageCount==1&&owner.ActiveCount==3);queue.TryAppend(new(0xfa1,2,0,0));return new(0,0);});
Check(first.Release==ReleaseBoundary.ReleasedFiniteObject&&owner.ActiveCount==2&&queue.Count==1);
Check(queue.DispatchOne(owner,_=>new(0,0)).Release==ReleaseBoundary.ReleasedFiniteObject&&owner.ActiveCount==1);
queue.TryAppend(new(0xfa1,3,0,0));Check(queue.DispatchOne(owner,_=>null).Release==ReleaseBoundary.TemplateObservationMissing);Check(queue.Count==0&&owner.ActiveCount==1);
queue.TryAppend(new(123,3,0,0));Check(queue.DispatchOne(owner,_=>throw new Exception("must not resolve")).Boundary==MessageDispatchBoundary.UnsupportedCommandConsumed&&queue.Count==0);
queue.TryAppend(new(0xfa1,3,0,0));bool thrown=false;try{queue.DispatchOne(owner,_=>throw new InvalidOperationException("observer failed"));}catch(InvalidOperationException){thrown=true;}Check(thrown&&queue.Count==0&&owner.ActiveCount==1);
Check(queue.DispatchOne(owner,_=>null).Boundary==MessageDispatchBoundary.Empty);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
