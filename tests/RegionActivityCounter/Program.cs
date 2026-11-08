using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
foreach(int value in Enumerable.Range(-1024,4096).Concat(new[]{int.MinValue,int.MaxValue,int.MaxValue-1}))
{
 var add=new RegionActivityCounter(value);add.ApplyAddAt5d6e20();Check(add.Field1f80==(value<=18?19:unchecked(value+1)));
 var remove=new RegionActivityCounter(value);Check(remove.ApplyRemoveAt5d6e60()==(value>18));Check(remove.Field1f80==(value>18?value-1:value));
 var tail=new RegionActivityCounter(value);var result=tail.ApplyReachedTailAt6cee74();
 Check(tail.Field1f80==(value>0&&value<=18?value-1:value));
 Check(result==(value==1?ActivityTailBoundary.ZeroCleanupBoundary:value>1&&value<=18?ActivityTailBoundary.Decremented:ActivityTailBoundary.NoWrite));
 Check(new RegionActivityCounter(value).AllowsMissileCreation==(value!=0));
}
byte[][] images=Enumerable.Range(0,4).Select(_=>new byte[0x120]).ToArray();foreach(var b in images)BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c,4),-1);
var owner=MissileCreationSlice.FromFreshIndexInitialization(0,images);var activity=new RegionActivityCounter(0);owner.BindRegionActivity(2,activity);
Check(owner.CreateFromCoordinateObservation(new(2,0,0,0,0)).Boundary==CreationBoundary.NativeRejectedRegion);
activity.ApplyAddAt5d6e20();Check(activity.Field1f80==19);Check(owner.CreateFromCoordinateObservation(new(2,0,0,0,0)).CandidateIndex==1);
Check(activity.ApplyReachedTailAt6cee74()==ActivityTailBoundary.NoWrite);Check(activity.ApplyRemoveAt5d6e60());
for(int i=18;i>1;i--)Check(activity.ApplyReachedTailAt6cee74()==ActivityTailBoundary.Decremented);
Check(activity.ApplyReachedTailAt6cee74()==ActivityTailBoundary.ZeroCleanupBoundary);
Check(owner.ActiveCount==1&&owner.Members(2).SequenceEqual(new[]{1})); // zero is not synchronous release
Check(owner.CreateFromCoordinateObservation(new(2,0,0,0,0)).Boundary==CreationBoundary.NativeRejectedRegion&&owner.PeekFree()==2);
activity.ApplyAddAt5d6e20();Check(owner.CreateFromCoordinateObservation(new(2,0,0,0,0)).CandidateIndex==2);
Check(owner.ReleaseOwned(1,new(0,0))==ReleaseBoundary.ReleasedFiniteObject);
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
