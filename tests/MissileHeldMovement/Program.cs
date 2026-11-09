using Jianxia2.SourceComponents;
using System.Buffers.Binary;
int checks=0;void Check(bool b){checks++;if(!b)throw new Exception("check "+checks);}
void W(byte[] b,int at,int n)=>BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(at,4),n);
int R(byte[] b,int at)=>BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at,4));
var none=new Dictionary<RegionNeighborKey,int>();
MissileCreationSlice Pool(int dx,int dy,int cell=2){var images=Enumerable.Range(0,3).Select(_=>new byte[0x120]).ToArray();foreach(var b in images){W(b,0x2c,-1);b[0x24]=1;W(b,0xa8,dx);W(b,0xa4,dy);}var p=MissileCreationSlice.FromFreshIndexInitialization(0,images);p.BindRegionObservation(0,true);p.CreateFromCoordinateObservation(new(0,cell,2,100,200));return p;}
for(int delta=-90;delta<=90;delta++)
{
 var p=Pool(delta,delta);var q=new MissileWorldMessageSlice(3);var f=new MissileFramePhases(new[]{new FiniteWorldMessageBinding(q,p,_=>new(0,0))});Check(f.AdvanceMessages().Phase==FramePhase.UpdateBoundary);
 f.RunObservedUpdate(()=>{var r=p.MoveHeldSameRegion(1,new(0,2),null,0,null,1,0,none);Check(r.NativeSubstepReturn==0);Check(r.Boundary==(delta==0?HeldMovementBoundary.ProjectionBoundary:HeldMovementBoundary.PositionCommitted));q.TryAppend(new(0xfa1,1,0,0));});
 Check(R(p.CopyBody(1),0x9c)==100+delta&&R(p.CopyBody(1),0xa0)==200+delta);Check(p.ActiveCount==1&&q.Count==1);
 var next=new MissileFramePhases(new[]{new FiniteWorldMessageBinding(q,p,_=>new(0,0))});Check(next.AdvanceMessages().Dispatch?.Release==ReleaseBoundary.ReleasedFiniteObject);Check(p.ActiveCount==0&&q.Count==0);
}
var cross=Pool(40000,0,15);var original=cross.CopyBody(1);
Check(cross.MoveHeldSameRegion(1,new(0,2),null,0,null,1,0,none).Boundary==HeldMovementBoundary.NeighborBoundary);
Check(cross.MoveHeldSameRegion(1,new(0,2),null,0,null,1,0,new Dictionary<RegionNeighborKey,int>{{new(0,0x140),1}}).Boundary==HeldMovementBoundary.CrossRegionUnsupported);
Check(cross.CopyBody(1).SequenceEqual(original));
Check(cross.MoveHeldSameRegion(1,new(0,0),1,0,null,1,0,none).NativeSubstepReturn==2);
Check(cross.MoveHeldSameRegion(1,new(0,0),0,1,1,1,0,none).NativeSubstepReturn==1);
Check(cross.MoveHeldSameRegion(1,null,null,0,null,1,0,none).Boundary==HeldMovementBoundary.TemplateUnavailable);
Check(cross.CopyBody(1).SequenceEqual(original));
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{checks,passed=true,gameRuntimeHook=false}));
