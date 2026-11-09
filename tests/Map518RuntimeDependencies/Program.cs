using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
int checks=0;
void Check(bool b,string why){checks++;if(!b)throw new Exception(why);}
object Inspect(string path,string expected,string ns,string name,string[] present,string[] absent)
{
 var bytes=File.ReadAllBytes(path);string sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();Check(sha==expected,"verified artifact digest");
 using var pe=new PEReader(new MemoryStream(bytes));var reader=pe.GetMetadataReader();
 var matches=reader.TypeDefinitions.Select(h=>reader.GetTypeDefinition(h)).Where(t=>reader.GetString(t.Namespace)==ns&&reader.GetString(t.Name)==name).ToArray();Check(matches.Length==1,"exact metadata type");
 var type=matches[0];var methods=type.GetMethods().Select(h=>reader.GetString(reader.GetMethodDefinition(h).Name)).Distinct().OrderBy(x=>x).ToArray();
 var properties=type.GetProperties().Select(h=>reader.GetString(reader.GetPropertyDefinition(h).Name)).OrderBy(x=>x).ToArray();
 foreach(string member in present)Check(methods.Contains(member)||properties.Contains(member),"baseline member "+member);
 foreach(string member in absent)Check(!methods.Contains(member)&&!properties.Contains(member),"old artifact cannot implement "+member);
 return new{file=Path.GetFileName(path),sha256=sha,assembly=reader.GetString(reader.GetAssemblyDefinition().Name),mvid=reader.GetGuid(reader.GetModuleDefinition().Mvid),type=ns+"."+name,methods,properties,absentMembers=absent};
}
string host="/workspace/scratch/82170c2f696a/cloud-build-validation-20261108/source/server-business/Online/bin/Release/net8.0/Jianxia2.BusinessHost.dll";
string client="/workspace/scratch/82170c2f696a/map-zoom-center-20261108/tests/WorldMapInputReview/.godot/mono/temp/bin/Debug/Jianxia2.Client.dll";
var artifacts=new[]{
 Inspect(host,"9a563c34657eff7dd46b8fcf36e5cb5bad6f617175cbc5270f2550f69d3060be","Jianxia2.BusinessHost.ConfiguredWorld","NewConfiguredWorldCatalog",new[]{"Compile","Load","IdentitySha256"},new[]{"CompileWithSourceContracts","LoadWithSourceContracts","MapSourceContractIdentity"}),
 Inspect(client,"09980b2db14ba79fce3ed092ca97ba3c30e2eaf62d7e540ddd03bca26ebde672","Jianxia2.Client.Business","NewConfiguredWorldClientOptions",new[]{"Parse","Configuration"},new[]{"SourceContracts"})};
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_METADATA_AUDIT_NOT_RUNTIME_CLOSURE",checks,artifacts,oldBinariesSuitableForNewFullStartup=false},new JsonSerializerOptions{WriteIndented=true}));
