using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
void W(byte[] b,int at,int n)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),n);
int R(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
var neighbors=new Dictionary<RegionNeighborKey,int>{{new(0,0x140),1},{new(1,0x130),0}};
for(int trial=0;trial<64;trial++)
{
 var images=Enumerable.Range(0,4).Select(_=>new byte[0x120]).ToArray();foreach(var b in images){W(b,0x2c,-1);b[0x24]=1;W(b,0xa8,32768);}
 var p=MissileCreationSlice.FromFreshIndexInitialization(0,images);p.BindRegionObservation(0,true);var target=new RegionActivityCounter(0);p.BindRegionActivity(1,target);
 p.CreateFromCoordinateObservation(new(0,15,2,100,200));var before=p.CopyBody(1);
 Check(p.MoveHeldWithBoundMigration(1,new(0,2),null,0,null,1,0,neighbors).Boundary==HeldMovementBoundary.MigrationObservationUnavailable);
 Check(p.CopyBody(1).SequenceEqual(before)&&p.Members(0).SequenceEqual(new[]{1})&&p.Members(1).Length==0);
 target.ApplyAddAt5d6e20();
 p.CreateFromCoordinateObservation(new(1,4,2,0,0));
 for(int cycle=0;cycle<20;cycle++)
 {
  int step=cycle%2==0?1:-1;int destination=cycle%2==0?1:0;
  var result=p.MoveHeldWithBoundMigration(1,new(0,2),null,0,null,step,0,neighbors);
  Check(result.Boundary==HeldMovementBoundary.PositionCommitted&&result.Position?.Region90==destination);
  Check(R(p.CopyBody(1),0x90)==destination&&R(p.CopyBody(1),0x114)==1&&p.ActiveCount==2);
  Check(p.Members(destination).Last()==1&&!p.Members(1-destination).Contains(1));
 }
 var queue=new MissileWorldMessageSlice(2);queue.TryAppend(new(0xfa1,1,0,0));Check(queue.DispatchOne(p,_=>new(0,0)).Release==ReleaseBoundary.ReleasedFiniteObject);
 Check(p.Members(0).Length==0&&p.Members(1).SequenceEqual(new[]{2})&&p.ActiveCount==1);
}
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
