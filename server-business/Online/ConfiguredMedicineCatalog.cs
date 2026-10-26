using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed record ConfiguredMedicineDefinition(MobileMedicineExecution Execution,ImmediateMedicineDefinition Source,uint ClientType);
internal static class ConfiguredMedicineCatalog
{
 private sealed record Archive(string Sha256,string File);
 private sealed record Index(int Version,bool Enabled,string ActivePolicySha256,Archive[] Policies);
 private sealed record Policy(int Version,int Genre,int Detail,int Particular,string Effect,string Mechanism,int LifetimeClaims,int Quantity,
  uint ClientType,string SourceSha256,string SourceFile,string SourceKind);
 private static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
 internal static string DirectoryPath=>MobileMedicineDefinitionRegistry.DirectoryPath;
 private static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 private static byte[] Read(string name,int limit)
 {
  if(string.IsNullOrWhiteSpace(name)||Path.GetFileName(name)!=name)throw new InvalidDataException("configured_medicine_path");
  return MedicineConfigurationBytes.Read(Path.Combine(DirectoryPath,name),limit,"configured_medicine_size");
 }
 private static Index ReadIndex()
 {
  var i=JsonSerializer.Deserialize<Index>(MedicineConfigurationJson.RequireUniqueProperties(Read("configured-supply.v3.json",65536),"configured_medicine_duplicate_field"),Json)??throw new InvalidDataException("configured_medicine_index");
  if(i.Version!=3||i.Policies is not{Length:>=1 and<=64}||i.Policies.Any(p=>p is null||!MobileRootMedicineContract.Hash(p.Sha256)||p.Sha256!=p.Sha256.ToLowerInvariant()||Path.GetFileName(p.File)!=p.File)||
   i.Policies.Select(p=>p.Sha256).Distinct().Count()!=i.Policies.Length||!i.Policies.Any(p=>p.Sha256==i.ActivePolicySha256))throw new InvalidDataException("configured_medicine_index_shape");return i;
 }
 internal static IEnumerable<ConfiguredMedicineDefinition> ArchivedDefinitions()
 {var i=ReadIndex();return i.Policies.Select(p=>ReadPolicy(i,p.Sha256));}
 internal static bool Enabled=>ReadIndex().Enabled;
 internal static ConfiguredMedicineDefinition Active()
 {var i=ReadIndex();return ReadPolicy(i,i.ActivePolicySha256);}
 internal static ConfiguredMedicineDefinition Archived(string policySha)=>ReadPolicy(ReadIndex(),policySha);
 private static ConfiguredMedicineDefinition ReadPolicy(Index i,string policySha)
 {
  var a=i.Policies.SingleOrDefault(x=>x.Sha256==policySha)??throw new InvalidDataException("configured_medicine_policy_archive_missing");var bytes=Read(a.File,65536);
  if(Hash(bytes)!=policySha)throw new InvalidDataException("configured_medicine_policy_hash");
  var p=JsonSerializer.Deserialize<Policy>(MedicineConfigurationJson.RequireUniqueProperties(bytes,"configured_medicine_duplicate_field"),Json)??throw new InvalidDataException("configured_medicine_policy");
  if(p.Version!=3||p.Genre!=1||p.Detail!=0||p.Particular<1||p.Effect is not("life_percent" or "mana_percent")||p.Mechanism!=MobileRootMedicineV3Contract.Mechanism||
   !MobileRootMedicineContract.Hash(p.SourceSha256)||p.SourceSha256!=p.SourceSha256.ToLowerInvariant()||string.IsNullOrEmpty(p.SourceFile)||!p.SourceFile.EndsWith(".txt",StringComparison.Ordinal)||
   p.LifetimeClaims!=1||p.Quantity!=1||p.ClientType is<900000 or>999999||p.SourceKind is not("GS" or "NEW")||p.SourceKind=="GS"&&p.SourceSha256!=MobileMedicineSource.Sha256)
   throw new InvalidDataException("configured_medicine_policy_unsupported");
  if(MobileMedicineDefinitionRegistry.Active().Any(d=>d.Genre==p.Genre&&d.Detail==p.Detail&&d.Particular==p.Particular))throw new InvalidDataException("configured_medicine_aliases_reserved_legacy_definition");
  var raw=Read(p.SourceFile,1048576);var cat=MobileImmediateMedicineCatalog.ParseVerified(raw,p.SourceSha256);
  var def=cat.Require(p.Genre,p.Detail,p.Particular,p.Effect=="life_percent"?ImmediateMedicineEffect.LifePercent:ImmediateMedicineEffect.ManaPercent);
  Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
  string decoded=enc.GetString(raw);if(!enc.GetBytes(decoded).AsSpan().SequenceEqual(raw))throw new InvalidDataException("configured_medicine_noncanonical_gbk");
  var lines=decoded.Replace("\r\n","\n",StringComparison.Ordinal).Split('\n').Where(x=>x.Length>0).ToArray();var original=Read("usable.txt",1048576);
  if(Hash(original)!=MobileMedicineSource.Sha256||lines.Length!=481||lines.Any(x=>x.Split('\t').Length!=30)||lines[0]!=enc.GetString(original).Split('\n')[0].TrimEnd('\r'))throw new InvalidDataException("configured_medicine_full_original_columns");
  var row=lines.Single(x=>{var c=x.Split('\t');return c[1]==p.Genre.ToString(System.Globalization.CultureInfo.InvariantCulture)&&c[2]==p.Detail.ToString(System.Globalization.CultureInfo.InvariantCulture)&&c[3]==p.Particular.ToString(System.Globalization.CultureInfo.InvariantCulture);});
  if(def.Name.Length is<1 or>128||def.Name.Any(char.IsControl)||def.Weight is<0 or>1000000)throw new InvalidDataException("configured_medicine_inventory_metadata");
  var d=new MobileMedicineExecution(p.Genre,p.Detail,p.Particular,p.Effect,def.Percent,MobileRootMedicineV2Contract.Formula,p.SourceKind,p.SourceSha256,Hash(enc.GetBytes(row)),105,110,"")
  {MechanismSignature=MobileRootMedicineV3Contract.Mechanism,AuthorizationSha256=policySha};d=d with{DefinitionSha256=MobileRootMedicineV3Contract.Digest(d)};
  if(!MobileRootMedicineV3Contract.Valid(d))throw new InvalidDataException("configured_medicine_descriptor");return new(d,def,p.ClientType);
 }
 internal static MobileMedicineExecution Legacy(MobileMedicineExecution d,string policySha)
 {
  if(!MobileRootMedicineV2Contract.Valid(d))throw new InvalidDataException("configured_medicine_legacy_descriptor");
  var v=d with{MechanismSignature=MobileRootMedicineV3Contract.Mechanism,AuthorizationSha256=policySha};return v with{DefinitionSha256=MobileRootMedicineV3Contract.Digest(v)};
 }
 internal static void VerifyLegacy(MobileMedicineExecution d)
 {
  if(!MobileRootMedicineV3Contract.Valid(d))throw new InvalidDataException("configured_medicine_legacy_execution");
  _=Archived(d.AuthorizationSha256!);var v=d with{MechanismSignature=null,AuthorizationSha256=null};v=v with{DefinitionSha256=MobileRootMedicineV2Contract.Digest(v)};MobileMedicineDefinitionRegistry.VerifyArchived(v);
 }
}
