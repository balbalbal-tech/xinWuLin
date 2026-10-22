using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Shared;
internal static class SourceRegistryChecks
{
 internal static void Run(string output,Action<bool,string> check)
 {
  string original=Path.Combine(AppContext.BaseDirectory,"CombatTestItems/Resources/original/settings/item/weapon.txt");byte[] raw=File.ReadAllBytes(original);
  string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
  var row=GsWeaponSourceCatalog.Shipping.Require(0,3,10005);string[] lines=Encoding.Latin1.GetString(raw).Split("\r\n");var cells=lines[row.PhysicalLine-1].Split('\t');cells[9]="200;400";lines[row.PhysicalLine-1]=string.Join('\t',cells);byte[] changed=Encoding.Latin1.GetBytes(string.Join("\r\n",lines));string sha=Hash(changed),rowSha=Hash(Encoding.Latin1.GetBytes(lines[row.PhysicalLine-1]));
  string directory=Path.Combine(output,"source-registry-cases");Directory.CreateDirectory(Path.Combine(directory,"tables"));File.WriteAllBytes(Path.Combine(directory,"tables",sha+".txt"),changed);
  var template=ConfiguredWeaponCatalog.Shipping.Require("gs-0-3-10005-base-blade-v1") with{RowSha256=rowSha};
  var entry=new ConfiguredWeaponRegisteredSource(sha,MobileWeaponSourceTemplates.SourceSha256,"NEW-full-GS-physical-cell9-derivative","tables/"+sha+".txt",true,[template]);
  var options=new JsonSerializerOptions(JsonSerializerDefaults.Web);string file=Path.Combine(directory,"registry.json");
  void Write(params ConfiguredWeaponRegisteredSource[] entries)=>File.WriteAllText(file,JsonSerializer.Serialize(new ConfiguredWeaponSourceRegistryDocument(3,entries),options));
  void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or InvalidOperationException){rejected=true;}check(rejected,label);}
  Write(entry);var registry=ConfiguredWeaponSourceRegistry.Load(directory);var binding=registry.GrantBinding(sha,template.Key);var catalog=registry.Resolve(binding,template.Key);
  check(catalog.SourceSha256==sha&&catalog.FullSource.Require(0,3,10005).Cells[9]=="200;400"&&catalog.FullSource.Rows.Count==GsWeaponSourceCatalog.Shipping.Rows.Count,"production registry retains full source and changed physical cell");
  check(catalog.DefinitionHash(template.Key)==ConfiguredWeaponViewValidation.DefinitionHash(template.Key,binding),"server and shared current source identity agree");
  check(registry.Offer.Bindings.Single().Binding==binding,"registry source offer binds exact full source and row");
  Write(entry with{GrantEnabled=false});var disabled=ConfiguredWeaponSourceRegistry.Load(directory);Reject(()=>disabled.GrantBinding(sha,template.Key),"registered interpretation does not authorize disabled grant");
  Write(entry,entry);Reject(()=>ConfiguredWeaponSourceRegistry.Load(directory),"duplicate registered source rejected");
  Write(entry with{Path="../weapon.txt"});Reject(()=>ConfiguredWeaponSourceRegistry.Load(directory),"source path traversal rejected");
  Write(entry with{Templates=[template with{VisualAlias=1009}]});Reject(()=>ConfiguredWeaponSourceRegistry.Load(directory),"source registration cannot silently change visual mapping");
  Write(entry);string json=File.ReadAllText(file);File.WriteAllText(file,json.Replace("\"grantEnabled\":true","\"grantEnabled\":true,\"grantEnabled\":true"));Reject(()=>ConfiguredWeaponSourceRegistry.Load(directory),"nested duplicate registry key rejected");
  Write(entry);File.WriteAllBytes(Path.Combine(directory,"tables",sha+".txt"),raw);Reject(()=>ConfiguredWeaponSourceRegistry.Load(directory),"full source byte digest mismatch rejected");
  // A correctly rehashed source still cannot change eligibility fields.
  cells[14]="2";lines[row.PhysicalLine-1]=string.Join('\t',cells);byte[] unauthorized=Encoding.Latin1.GetBytes(string.Join("\r\n",lines));string otherSha=Hash(unauthorized);File.WriteAllBytes(Path.Combine(directory,"tables",otherSha+".txt"),unauthorized);
  Write(entry with{SourceSha256=otherSha,Path="tables/"+otherSha+".txt",Templates=[template with{RowSha256=Hash(Encoding.Latin1.GetBytes(lines[row.PhysicalLine-1]))}]});
  Reject(()=>ConfiguredWeaponSourceRegistry.Load(directory),"correctly rehashed table cannot alter level eligibility");
  check(Hash(File.ReadAllBytes(original))==MobileWeaponSourceTemplates.SourceSha256,"original full source remains unchanged");
 }
}
