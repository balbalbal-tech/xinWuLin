using GsAiStaticRecovery.Position;
using GsAiStaticRecovery.Direction;
namespace GsAiStaticRecovery.NavigationProbe;
public interface IProbeMemory:IDirectionMemory {IPositionActorImage RequirePositionActor(ulong address);}
public interface IProbeNative {
 int Angle516D81(int fromX,int fromY,int toX,int toY);
 byte WorldFlag6D9C9E(ulong worldAddress,int x,int y);
}
// Predicate only, no actual walk command/path planner/actor movement supplied.
public sealed class NavigationProbe(IProbeMemory memory,IPositionRoots roots,IProbeNative native) {
 readonly PositionCore position=new(roots);readonly DirectionTable direction=new(memory);
 public int Probe5EA968(ulong member,int targetX,int targetY,int rejectedFlag) {
  _=unchecked(memory.ReadU64(member)+0x70UL); // original unused captured owner+70
  ulong owner=memory.ReadU64(member);
  Position32 start=position.PositionValue5FFC8A(memory.RequirePositionActor(owner));
  int angle=native.Angle516D81(start.X,start.Y,targetX,targetY);
  int remaining=100,distance=0;
  while(remaining>0) {
   distance=unchecked(distance+31);
   int dx=unchecked(direction.Direction5D787E(angle,64)*distance)>>10;
   int dy=unchecked(direction.Direction5D7854(angle,64)*distance)>>10;
   int x=unchecked(start.X+dx),y=unchecked(start.Y+dy);
   ulong worldRoot=memory.ReadU64(0x1e8df68UL);
   ulong worldBase=memory.ReadU64(worldRoot);
   ulong freshOwner=memory.ReadU64(member);
   int worldIndex=memory.ReadI32(unchecked(freshOwner+0x74UL));
   ulong world=unchecked(worldBase+(ulong)((long)worldIndex*0xc70L));
   if(native.WorldFlag6D9C9E(world,x,y)==rejectedFlag)return 0;
   if(Outside5EA5F0(member,x,y,targetX,targetY,31)==0)break;
   remaining--;
  }
  return remaining>0?1:0;
 }
 // Original unused receiver; signed comparison of wrap32 products and sum.
 public static int Outside5EA5F0(ulong receiver,int x,int y,int targetX,int targetY,int threshold) {
  int dx=unchecked(x-targetX),dy=unchecked(y-targetY);
  return unchecked(dx*dx+dy*dy)>=unchecked(threshold*threshold)?1:0;
 }
}
