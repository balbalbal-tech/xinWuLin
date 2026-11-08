using Jianxia2.SourceComponents;
using System.Buffers.Binary;
using System.Text.Json;
int checks=0;
void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
byte[][] Bodies(int n){var a=Enumerable.Range(0,n).Select(_=>new byte[0x120]).ToArray();foreach(var b in a)BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(0x2c,4),-1);return a;}
int Read(byte[] b,int o)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(o,4));
var inputs=Bodies(4);var c=new MissileCreationSlice(7,new[]{0,3,1,2},inputs);
c.BindRegionObservation(0,true);c.BindRegionObservation(1,false);
Check(c.CreateFromCoordinateObservation(null).Boundary==CreationBoundary.CoordinateObservationMissing);
Check(c.ActiveCount==0&&c.PeekFree()==3);
var failed=c.CreateFromCoordinateObservation(new(-1,4,5,6,7));
Check(failed.Boundary==CreationBoundary.NativeRejectedRegion&&c.ActiveCount==0&&c.PeekFree()==3);
Check(Read(c.CopyBody(3),0x94)==4&&Read(c.CopyBody(3),0x2c)==-1);
Check(c.CreateFromCoordinateObservation(new(9,1,2,3,4)).Boundary==CreationBoundary.RegionObservationMissing);
Check(c.CreateFromCoordinateObservation(new(1,1,2,3,4)).Boundary==CreationBoundary.NativeRejectedRegion);
Check(c.Members(0).Length==0&&c.Members(1).Length==0&&c.ActiveCount==0);
foreach(int expected in new[]{3,1,2})
{
 var r=c.CreateFromCoordinateObservation(new(0,1,2,3,4));
 Check(r==new CreationResult(CreationBoundary.CreatedFiniteObject,expected));
 Check(Read(c.CopyBody(expected),0x2c)==expected&&Read(c.CopyBody(expected),0x3c)==7&&Read(c.CopyBody(expected),0x114)==1);
 Check(c.Members(0).Last()==expected);
 var t=c.CopyCheckpoints();Check(t.Select(x=>x.SourcePc).SequenceEqual(new uint[]{0x6955f2,0x695701,0x695710,0x695721}));
 Check(t[2].ActiveCount==t[1].ActiveCount&&t[2].MembershipCount==1&&t[3].ActiveCount==t[2].ActiveCount+1);
}
Check(c.ActiveCount==3&&c.Members(0).SequenceEqual(new[]{3,1,2}));
Check(c.CreateFromCoordinateObservation(null).Boundary==CreationBoundary.PoolEmpty);
Check(inputs.All(b=>Read(b,0x2c)==-1&&Read(b,0x114)==0));
byte[] external=c.CopyBody(1);external[0x2c]=99;Check(Read(c.CopyBody(1),0x2c)==1);
for(int size=2;size<=40;size++)
{
 var pool=new MissileCreationSlice(0,Enumerable.Range(0,size).Reverse().SkipLast(1).Prepend(0).ToArray(),Bodies(size));pool.BindRegionObservation(0,true);
 for(int i=1;i<size;i++){Check(pool.CreateFromCoordinateObservation(new(0,0,0,0,0)).Boundary==CreationBoundary.CreatedFiniteObject);Check(pool.ActiveCount==i&&pool.Members(0).Length==i);}
 Check(pool.PeekFree()==0);
}
Console.WriteLine(JsonSerializer.Serialize(new{checks,passed=true,scope="held managed body/node/index composition, no real world activation or coordinate conversion"}));
