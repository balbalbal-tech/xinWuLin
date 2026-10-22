using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
internal static class RuntimeBindings
{
 [ModuleInitializer]
 internal static void Verify()
 {
  string manifest=Path.Combine(AppContext.BaseDirectory,"FINAL_BINARIES.json");
  if(!File.Exists(manifest))throw new InvalidDataException("final_binary_manifest_required");
  var expected=JsonSerializer.Deserialize<Dictionary<string,string>>(File.ReadAllBytes(manifest))!;
  string configurationManifest=Path.Combine(AppContext.BaseDirectory,"FINAL_CONFIGURATION.json");
  using var configuration=JsonDocument.Parse(File.ReadAllBytes(configurationManifest));
  string finalRoot=Environment.GetEnvironmentVariable("FINAL_SOURCE_ROOT")??throw new InvalidDataException("final_source_root_required");
  if(finalRoot!=configuration.RootElement.GetProperty("sourceRoot").GetString())throw new InvalidDataException("final_configuration_source_root");
  byte[] rootIdentityBytes=File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory,"ROOT_BUILD_IDENTITY.json"));
  if(Convert.ToHexString(SHA256.HashData(rootIdentityBytes)).ToLowerInvariant()!=configuration.RootElement.GetProperty("rootBuildIdentitySha256").GetString())throw new InvalidDataException("authoritative_root_build_identity");
  using var rootIdentity=JsonDocument.Parse(rootIdentityBytes);
  if(rootIdentity.RootElement.GetProperty("status").GetString()!="PASS"||rootIdentity.RootElement.GetProperty("sourceInventorySha256").GetString()!=configuration.RootElement.GetProperty("sourceInventorySha256").GetString())throw new InvalidDataException("authoritative_root_build_source_identity");
  foreach(var row in rootIdentity.RootElement.GetProperty("coreBinaries").EnumerateArray())
   if(!expected.TryGetValue(Path.GetFileName(row.GetProperty("path").GetString()!),out var actual)||actual!=row.GetProperty("sha256").GetString())throw new InvalidDataException("authoritative_root_core_binary");
  Console.WriteLine("RUNTIME_ROOT_BUILD "+JsonSerializer.Serialize(new{Sha256=configuration.RootElement.GetProperty("rootBuildIdentitySha256").GetString(),SourceInventorySha256=configuration.RootElement.GetProperty("sourceInventorySha256").GetString()}));
  string configurationSha=configuration.RootElement.GetProperty("costSha256").GetString()!;
  var loaded=Jianxia2.Shared.MobileSkillRuntimeConfiguration.Current;
  if(loaded.Rows.Count!=9||loaded.SourceProfile!="original-gs"||loaded.Identity.ToLowerInvariant()!=configurationSha||Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(finalRoot,Jianxia2.Shared.MobileSkillRuntimeConfiguration.RelativePath)))).ToLowerInvariant()!=configurationSha)throw new InvalidDataException("final_nine_cost_configuration_identity");
  Console.WriteLine("RUNTIME_CONFIGURATION "+JsonSerializer.Serialize(new{loaded.Identity,Rows=loaded.Rows.Count,loaded.SourceProfile,loaded.ConfigurationPath}));
  foreach(var name in new[]{"Jianxia2.BusinessHost","Jianxia2.Client","Jianxia2.Shared"})
  {
   var a=Assembly.Load(name);string dll=a.Location,pdb=Path.ChangeExtension(dll,".pdb");
   string hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(dll))).ToLowerInvariant();
   if(!expected.TryGetValue(Path.GetFileName(dll),out var wanted)||hash!=wanted)throw new InvalidDataException("final_dll_identity_"+name);
   using var pe=new PEReader(File.OpenRead(dll));var entry=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(entry);
   using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));var id=new BlobContentId(provider.GetMetadataReader().DebugMetadataHeader!.Id);
   if(cv.Guid!=id.Guid||entry.Stamp!=id.Stamp)throw new InvalidDataException("final_pdb_identity_"+name);
   string pdbhash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(pdb))).ToLowerInvariant();
   if(!expected.TryGetValue(Path.GetFileName(pdb),out var pw)||pw!=pdbhash)throw new InvalidDataException("final_pdb_hash_"+name);
   var reader=provider.GetMetadataReader();int checkedDocuments=0;var sourceChecksums=new List<object>();var generatedDocuments=new List<object>();
   string sourceRoot=Environment.GetEnvironmentVariable("FINAL_SOURCE_ROOT")??throw new InvalidDataException("final_source_root_required");
   foreach(var handle in reader.Documents)
   {
    var document=reader.GetDocument(handle);string path=reader.GetString(document.Name);if(!path.StartsWith(sourceRoot+Path.DirectorySeparatorChar,StringComparison.Ordinal))continue;
    if(!File.Exists(path)){if(path.Contains("/obj/Debug/Godot.SourceGenerators/",StringComparison.Ordinal)&&path.EndsWith(".generated.cs",StringComparison.Ordinal)){generatedDocuments.Add(new{Path=path,PdbChecksum=Convert.ToHexString(reader.GetBlobBytes(document.Hash)).ToLowerInvariant(),Status="virtual-generator-document-not-on-disk; covered-by-final-DLL-PDB-identity"});continue;}throw new InvalidDataException("final_source_missing:"+path);}
    var algorithm=reader.GetGuid(document.HashAlgorithm);byte[] bytes=File.ReadAllBytes(path);
    byte[] actual=algorithm==new Guid("8829d00f-11b8-4213-878b-770e8597ac16")?SHA256.HashData(bytes):algorithm==new Guid("ff1816ec-aa5e-4d10-87f7-6f4963833460")?SHA1.HashData(bytes):throw new InvalidDataException("final_source_checksum_algorithm");
    if(!actual.AsSpan().SequenceEqual(reader.GetBlobBytes(document.Hash)))throw new InvalidDataException("final_source_pdb_mismatch:"+path);
    checkedDocuments++;sourceChecksums.Add(new{Path=path,Checksum=Convert.ToHexString(actual).ToLowerInvariant()});
   }
   if(checkedDocuments==0)throw new InvalidDataException("final_source_no_binding:"+name);
   File.WriteAllText(Path.Combine(AppContext.BaseDirectory,name+".source-binding.json"),JsonSerializer.Serialize(new{Dll=dll,Sha256=hash,Documents=checkedDocuments,Sources=sourceChecksums,VirtualGeneratedDocuments=generatedDocuments},new JsonSerializerOptions{WriteIndented=true}));
   Console.WriteLine("RUNTIME_BINDING "+JsonSerializer.Serialize(new{Name=name,Dll=dll,Sha256=hash,Pdb=pdb,PdbSha256=pdbhash,CodeView=cv.Guid,PdbStamp=id.Stamp}));
  }
 }
}
