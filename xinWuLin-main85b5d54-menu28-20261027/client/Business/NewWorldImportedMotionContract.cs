namespace Jianxia2.Client.Business;
// Exact Godot4.6.3 AppendFromBuffer import of pinned Wulai source. Source99 channels != runtime tracks.
public static class NewWorldImportedMotionContract
{
 public sealed record Track(int Kind,string Path,int Keys);
 private static readonly Track[] Hurt = {
  new(1,"monster_10019/monster_100192/Bip001",31),
  new(2,"monster_10019/monster_100192/Bip001",31),
  new(1,"monster_10019/monster_100192/Bip001/Bip001 Footsteps",31),
  new(2,"monster_10019/monster_100192/Bip001/Bip001 Footsteps",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Neck",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Clavicle",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Clavicle",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L UpperArm",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Forearm",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Clavicle",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Clavicle",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R UpperArm",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Forearm",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Head",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Thigh",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Calf",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Foot",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Thigh",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Calf",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Foot",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Prop1",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Prop2",31)
 };
 private static readonly Track[] Death = {
  new(1,"monster_10019/monster_100192/Bip001",31),
  new(2,"monster_10019/monster_100192/Bip001",31),
  new(1,"monster_10019/monster_100192/Bip001/Bip001 Footsteps",31),
  new(2,"monster_10019/monster_100192/Bip001/Bip001 Footsteps",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Spine",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Spine",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Spine1",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Spine1",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Clavicle",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L UpperArm",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Forearm",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Clavicle",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R UpperArm",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Forearm",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Head",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Thigh",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Thigh",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Calf",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Foot",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Thigh",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Thigh",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Calf",31),
  new(2,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Foot",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Prop1",31),
  new(1,"monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Prop2",31)
 };
 public static IReadOnlyList<Track> Expected(string clip)=>clip switch{"hurt"=>Array.AsReadOnly(Hurt),"death"=>Array.AsReadOnly(Death),_=>Array.Empty<Track>()};
 public static bool Validate(string clip,double length,IReadOnlyList<Track> actual,IReadOnlyList<double[]> times)
 {
  var expected=Expected(clip);
  if(expected.Count==0||length!=1d||actual.Count!=expected.Count||times.Count!=expected.Count)return false;
  for(int i=0;i<expected.Count;i++)
  {
   if(actual[i]!=expected[i]||times[i].Length!=31)return false;
   for(int k=0;k<31;k++)if(!double.IsFinite(times[i][k])||Math.Abs(times[i][k]-k/30d)>0.000001)return false;
  }
  return true;
 }
}
