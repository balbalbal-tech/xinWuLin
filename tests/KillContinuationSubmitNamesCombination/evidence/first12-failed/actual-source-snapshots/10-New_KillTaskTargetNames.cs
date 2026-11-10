using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Read-only names from the already-loaded population projection, not kill eligibility.
// Scoped to one binding; no entity/source array is retained and no request is sent.
internal sealed class NewKillTaskTargetNames
{
 private readonly Dictionary<(uint Map,uint Prototype),string?> names=[];
 internal static NewKillTaskTargetNames From(IEnumerable<NewConfiguredEntity>? entities)
 {
  var result=new NewKillTaskTargetNames();
  if(entities is null)return result;
  foreach(var row in entities)
  {
   // Prototype IDs overlap across Monster and Portal records. Never merge roles.
   if(row.Role!="Monster"||row.ClientMapId==0||row.PrototypeId==0)continue;
   var key=(row.ClientMapId,row.PrototypeId);
   string? name=row.SourceTable=="creature_spawn"&&ValidName(row.Name)?row.Name:null;
   if(result.names.TryGetValue(key,out var previous))
   {if(!StringComparer.Ordinal.Equals(previous,name))result.names[key]=null;}
   else result.names.Add(key,name);
  }
  return result;
 }
 private static bool ValidName(string? name)=>!string.IsNullOrWhiteSpace(name)&&name.Length<=128&&name.All(c=>!char.IsControl(c));
 internal string Describe(uint map,uint prototype)=>names.TryGetValue((map,prototype),out var name)&&name is not null?$"{name}（原型 {prototype}）":$"原型 {prototype}";
}
