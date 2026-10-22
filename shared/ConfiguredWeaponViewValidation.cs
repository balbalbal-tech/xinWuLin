using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Shared;
public static class ConfiguredWeaponViewValidation
{
 public static string DefinitionHash(string key)
 {
  using var doc=JsonDocument.Parse(ConfiguredEquipmentManifest.Json);var root=doc.RootElement;
  var t=root.GetProperty("templates").EnumerateArray().Single(x=>x.GetProperty("key").GetString()==key);
  var shape=new {Key=t.GetProperty("key").GetString(),ClientType=t.GetProperty("clientType").GetUInt32(),Genre=t.GetProperty("genre").GetInt32(),Detail=t.GetProperty("detail").GetInt32(),Particular=t.GetProperty("particular").GetInt32(),RowSha256=t.GetProperty("rowSha256").GetString(),Mechanism=t.GetProperty("mechanism").GetString(),VisualAlias=t.GetProperty("visualAlias").GetUInt32(),CombatEnabled=t.GetProperty("combatEnabled").GetBoolean()};
  return Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(root.GetProperty("sourceSha256").GetString()+"|"+JsonSerializer.Serialize(shape)))).ToLowerInvariant();
 }
 public static void Validate(ConfiguredWeaponViewV2 view,uint character)
 {
  if(view is null||view.Version!=2||view.CapabilitySha256!=ConfiguredEquipmentManifest.Sha256||view.Character!=character||character==0||view.Generation<1||view.Revision<1||view.Items is not{Count:>0 and<=64}||view.Items.Any(x=>x is null))throw new InvalidDataException("configured_view_owner");
  if(view.Items.Select(x=>x.Instance).Distinct().Count()!=view.Items.Count||view.Items.Select(x=>x.Guid).Distinct().Count()!=view.Items.Count||view.Items.Select(x=>x.Serial).Distinct().Count()!=view.Items.Count)throw new InvalidDataException("configured_view_duplicate");
  foreach(var item in view.Items)
  {
   var d=ConfiguredWeaponDefinitions.FindType(item.Type);
   if(d is null||d.Key!=item.TemplateKey||DefinitionHash(d.Key)!=item.DefinitionSha256||item.Name!=d.Name||item.Detail!=d.Detail||item.Particular!=d.Particular||item.VisualAlias!=d.VisualAlias||item.CombatEnabled||
      !ConfiguredWeaponDefinitions.ValidWire(item.Type,item.Guid)||item.Serial!=item.Guid||item.Instance is<10 or>int.MaxValue||item.Generation!=1||item.BagSlot is< -1 or>63||
      item.Weight is<0 or>1_000_000||item.RequiredLevel is<1 or>99||item.Durability is<0 or>65535||item.PhysicalPacked<0||item.MagicPacked<0)throw new InvalidDataException("configured_view_item");
  }
 }
}
