namespace Jianxia2.Client.Business;
// Exact Godot4.6.3 source-preserving import: original Wulai 33 nodes × TRS.
// SourceModelLoader GenerateScene(..., false, false) retains constant channels.
// Hurt and death share this topology, but their original values remain distinct.
public static class NewWorldImportedMotionContract
{
 public sealed record Track(int Kind,string Path,int Keys);
 private static readonly string[] Nodes = {
  "monster_10019/monster_100192/Bip001",
  "monster_10019/monster_100192/Bip001/Bip001 Footsteps",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Pelvis",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Spine",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Spine1",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Neck",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Clavicle",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L UpperArm",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Forearm",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Hand",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Finger0",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Finger01",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Finger1",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Finger11",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Clavicle",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R UpperArm",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Forearm",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Hand",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Finger0",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Finger01",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Finger1",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Finger11",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Head",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Thigh",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Calf",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Foot",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 L Toe0",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Thigh",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Calf",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Foot",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 R Toe0",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Prop1",
  "monster_10019/monster_100192/Bip001/Skeleton3D:Bip001 Prop2",
 };
 private static readonly Track[] Full = Nodes.SelectMany(path=>new[]{new Track(1,path,31),new Track(2,path,31),new Track(3,path,31)}).ToArray();
 public static IReadOnlyList<Track> Expected(string clip)=>clip is "hurt" or "death"?Array.AsReadOnly(Full):Array.Empty<Track>();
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
