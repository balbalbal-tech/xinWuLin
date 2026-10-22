using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Shared;
public static class ConfiguredWeaponViewValidation
{
 private static bool Hash(string? s)=>s is{Length:64}&&s.All(c=>c is>='0' and<='9' or>='a' and<='f');
 public static string DefinitionHash(string key,ConfiguredWeaponSourceBindingV3? binding=null)
 {
  using var doc=JsonDocument.Parse(ConfiguredEquipmentManifest.Json);var root=doc.RootElement;
  if(binding is not null&&(binding.Version!=3||!Hash(binding.SourceSha256)||!Hash(binding.RowSha256)||binding.SourceSha256==root.GetProperty("sourceSha256").GetString()))throw new InvalidDataException("configured_view_source_binding");
  var t=root.GetProperty("templates").EnumerateArray().Single(x=>x.GetProperty("key").GetString()==key);
  var shape=new {Key=t.GetProperty("key").GetString(),ClientType=t.GetProperty("clientType").GetUInt32(),Genre=t.GetProperty("genre").GetInt32(),Detail=t.GetProperty("detail").GetInt32(),Particular=t.GetProperty("particular").GetInt32(),RowSha256=binding?.RowSha256??t.GetProperty("rowSha256").GetString(),Mechanism=t.GetProperty("mechanism").GetString(),VisualAlias=t.GetProperty("visualAlias").GetUInt32(),CombatEnabled=t.GetProperty("combatEnabled").GetBoolean()};
  return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes((binding?.SourceSha256??root.GetProperty("sourceSha256").GetString())+"|"+JsonSerializer.Serialize(shape)))).ToLowerInvariant();
 }
 public static void Validate(ConfiguredWeaponViewV2 view,uint character,bool allowV3=false)
 {
  if(view is null||!(view.Version==2&&view.CapabilitySha256==ConfiguredEquipmentManifest.Sha256||allowV3&&view.Version==3&&view.CapabilitySha256==ConfiguredWeaponCombatContract.Sha256)||view.Character!=character||character==0||view.Generation<1||view.Revision<1||view.Items is not{Count:>0 and<=64}||view.Items.Any(x=>x is null))throw new InvalidDataException("configured_view_owner");
  if(view.Version==2?view.Items.Any(i=>i.SourceBinding is not null):!view.Items.Any(i=>i.SourceBinding is not null))throw new InvalidDataException("configured_view_source_version");
  if(view.Items.Select(x=>x.Instance).Distinct().Count()!=view.Items.Count||view.Items.Select(x=>x.Guid).Distinct().Count()!=view.Items.Count||view.Items.Select(x=>x.Serial).Distinct().Count()!=view.Items.Count)throw new InvalidDataException("configured_view_duplicate");
  foreach(var item in view.Items)
  {
   var d=ConfiguredWeaponDefinitions.FindType(item.Type);
   if(d is null||d.Key!=item.TemplateKey||DefinitionHash(d.Key,item.SourceBinding)!=item.DefinitionSha256||item.Name!=d.Name||item.Detail!=d.Detail||item.Particular!=d.Particular||item.VisualAlias!=d.VisualAlias||item.CombatEnabled||
      !ConfiguredWeaponDefinitions.ValidWire(item.Type,item.Guid)||item.Serial!=item.Guid||item.Instance is<10 or>int.MaxValue||item.Generation!=1||item.BagSlot is< -1 or>63||
      item.Weight is<0 or>1_000_000||item.RequiredLevel is<1 or>99||item.Durability is<0 or>65535||item.PhysicalPacked<0||item.MagicPacked<0)throw new InvalidDataException("configured_view_item");
  }
 }
}
