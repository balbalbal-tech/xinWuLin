using System.Text.Json;
using XinWuLin.All31SourceMonsters;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Complete Unity prototype visual/movement source, not a map/spawn admission list.
// NEW first increment: only living combat monsters able to move and not source-direction-locked react.
public static class NewConfiguredOrdinaryReactionSource
{
 public sealed record Row(uint PrototypeId,uint ModelId,bool JoinCombat,bool Undead,bool KeepDirection,double RunSpeed,bool StaticBody);
 static readonly Lazy<IReadOnlyDictionary<uint,Row>> Source=new(()=>{
  using var stream=typeof(NewConfiguredOrdinaryReactionSource).Assembly.GetManifestResourceStream("Jianxia2.OrdinaryReaction.Source")??throw new InvalidDataException("ordinary_reaction_source_missing");
  return Parse(stream);
 });
 public static IReadOnlyDictionary<uint,Row> Parse(Stream stream)
 {
  var rows=JsonSerializer.Deserialize<Row[]>(stream,new JsonSerializerOptions(JsonSerializerDefaults.Web))??throw new InvalidDataException("ordinary_reaction_source_shape");
  var result=new Dictionary<uint,Row>();
  foreach(var r in rows)if(!double.IsFinite(r.RunSpeed)||r.RunSpeed<0||!result.TryAdd(r.PrototypeId,r))throw new InvalidDataException("ordinary_reaction_source_row");
  return result;
 }
 public static bool Eligible(MonsterRow r)=>Source.Value.TryGetValue(r.PrototypeId,out var source)&&Eligible(r,source);
 public static bool Eligible(MonsterRow r,Row s)=>r.Role=="Monster"&&r.SourceTable=="creature_spawn"&&r.PrototypeId==s.PrototypeId&&r.ModelId==s.ModelId&&r.SourceJoinCombat&&!r.SourceUndead&&s.JoinCombat&&!s.Undead&&!s.KeepDirection&&!s.StaticBody&&s.RunSpeed>0;
 public static bool TryDirection(double targetX,double targetZ,double ownerX,double ownerZ,out double x,out double z)
 {
  x=z=0;if(!double.IsFinite(targetX)||!double.IsFinite(targetZ)||!double.IsFinite(ownerX)||!double.IsFinite(ownerZ))return false;
  double dx=ownerX-targetX,dz=ownerZ-targetZ,len=Math.Sqrt(dx*dx+dz*dz);
  if(!double.IsFinite(len)||len<=1e-9)return false;x=dx/len;z=dz/len;return true;
 }
}
