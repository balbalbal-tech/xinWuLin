namespace GsAiStaticRecovery.Angle;
public interface IAngleMemory {ulong ReadU64(ulong address);int ReadI32(ulong address);}
public interface IAngleDistance {int Distance506118(int fromX,int fromY,int toX,int toY);}
// Required original distance and real table storage; not an Atan2 replacement.
public sealed class AngleTable(IAngleMemory memory,IAngleDistance distance) {
 public int Angle516D81(int fromX,int fromY,int toX,int toY) {
  int best=-1;
  if(fromX==toX&&fromY==toY)return -1;
  int length=distance.Distance506118(fromX,fromY,toX,toY);
  if(length==0)return -1;
  int deltaY=unchecked(toY-fromY);
  int ratio=unchecked(deltaY<<10)/length;
  for(int i=0;i<=31;i++) {if(ReadSin(i)<ratio)break;best=i;}
  if(ReadSin(best)!=ratio) {
   int low=unchecked(ReadSin(best)-ratio);
   int high=unchecked(ratio-ReadSin((long)best+1));
   if(low>high)best=unchecked(best+1);
  }
  if(unchecked(toX-fromX)>=0&&best!=0)best=unchecked(64-best);
  return best;
 }
 int ReadSin(long index) {ulong root=memory.ReadU64(0x1e8a8b0UL);ulong table=memory.ReadU64(root);return memory.ReadI32(unchecked(table+(ulong)(index*4)));}
}
