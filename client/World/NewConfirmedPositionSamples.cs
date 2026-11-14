namespace Jianxia2.Client.World;
// Received authority samples only; neither a predicted route nor navigation permission.
internal sealed class NewConfirmedPositionSamples
{
 internal const int Capacity=128;
 internal readonly record struct Point(double X,double Z);
 private readonly List<Point> points=new();
 internal IReadOnlyList<Point> Points=>points;
 internal void Clear()=>points.Clear();
 internal bool Add(double x,double z)
 {
  if(!double.IsFinite(x)||!double.IsFinite(z)||Math.Abs(x)>100000||Math.Abs(z)>100000)return false;
  if(points.Count>0){var p=points[^1];double dx=x-p.X,dz=z-p.Z;if(dx*dx+dz*dz<.25*.25)return false;}
  if(points.Count==Capacity)points.RemoveAt(0);
  points.Add(new(x,z));return true;
 }
}
