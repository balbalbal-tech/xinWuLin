namespace Jianxia2.Client.UI;
// NEW window-only read-only coordinates. Not persistent favorites or gameplay targets.
public sealed class WorldMapPlaceNotes
{
 public sealed record Note(long Id,uint Map,string Name,double X,double Z);
 private readonly List<Note> items=new();private object? catalog;private long owner;private uint currentMap;private long nextId;
 public IReadOnlyList<Note> Items=>items.AsReadOnly();
 public void Clear(){items.Clear();catalog=null;}
 public void Bind(object source,long ownerEpoch,uint current)
 {if(!ReferenceEquals(catalog,source)||owner!=ownerEpoch||currentMap!=current){Clear();catalog=source;owner=ownerEpoch;currentMap=current;}}
 public bool TryAdd(object source,long ownerEpoch,uint current,uint map,string name,double x,double z,out string reason)
 {
  reason="便签范围已失效。";if(!ReferenceEquals(catalog,source)||owner!=ownerEpoch||currentMap!=current)return false;
  name=name.Trim();reason="名称须为 1–24 个字符，不能含控制字符。";
  if(name.Length is <1 or >24||name.Any(char.IsControl))return false;
  reason="地图或坐标无效。";if(map==0||!double.IsFinite(x)||!double.IsFinite(z))return false;
  reason="该地图坐标已在便签中；未重复添加。";if(items.Any(n=>n.Map==map&&n.X==x&&n.Z==z))return false;
  reason="本窗口最多 8 个地点；请先删除一项。";if(items.Count>=8)return false;
  items.Add(new(++nextId,map,name,x,z));reason="已加入本窗口只读便签；关闭窗口后清空。";return true;
 }
 public bool TryRename(object source,long ownerEpoch,uint current,Note note,string name,out string reason)
 {
  reason="便签范围已失效。";if(!ReferenceEquals(catalog,source)||owner!=ownerEpoch||currentMap!=current)return false;
  int i=items.FindIndex(n=>ReferenceEquals(n,note));if(i<0)return false;
  name=name.Trim();reason="名称须为 1–24 个字符，不能含控制字符。";
  if(name.Length is <1 or >24||name.Any(char.IsControl))return false;
  // Replacement invalidates every callback holding the previous row, even for an unchanged name.
  items[i]=note with{Name=name};reason="已修改本窗口便签名称；坐标不变。";return true;
 }
 public bool Contains(Note note)=>items.Any(n=>ReferenceEquals(n,note));
 public bool Remove(Note note){int i=items.FindIndex(n=>ReferenceEquals(n,note));if(i<0)return false;items.RemoveAt(i);return true;}
 // Atomically replace only this map's notes after validating the entire imported value set.
 public bool TryImport(object source,long ownerEpoch,uint current,IReadOnlyList<WorldMapSavedNote> values,Func<uint,double,double,bool> allowed)
 {
  if(!ReferenceEquals(catalog,source)||owner!=ownerEpoch||currentMap!=current||values.Count>8)return false;
  var replacement=values.Select(n=>new WorldMapSavedNote(n.Name,n.X,n.Z)).ToArray();
  var positions=new HashSet<(double,double)>();
  if(replacement.Any(n=>string.IsNullOrWhiteSpace(n.Name)||n.Name.Length>24||n.Name!=n.Name.Trim()||n.Name.Any(char.IsControl)||
   !double.IsFinite(n.X)||!double.IsFinite(n.Z)||Math.Abs(n.X)>100000||Math.Abs(n.Z)>100000||!positions.Add((n.X,n.Z))||!allowed(current,n.X,n.Z)))return false;
  var retained=items.Where(n=>n.Map!=current).ToList();
  if(retained.Count+replacement.Length>8)return false;
  retained.AddRange(replacement.Select(n=>new Note(++nextId,current,n.Name,n.X,n.Z)));
  items.Clear();items.AddRange(retained);return true;
 }
}
