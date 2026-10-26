using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
if(args.Length!=4)throw new ArgumentException("pdb dll input-inventory output-directory");
string digest(byte[] raw)=>Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
void Write(string name, object value)=>File.WriteAllText(Path.Combine(args[3],name),JsonSerializer.Serialize(value,new JsonSerializerOptions{WriteIndented=true})+"\n");
using var expectedJson=JsonDocument.Parse(File.ReadAllText(args[2]));
var expected=expectedJson.RootElement.EnumerateArray().ToDictionary(x=>Path.GetFullPath(x.GetProperty("path").GetString()!),x=>x.GetProperty("sha256").GetString()!);
using var input=File.OpenRead(args[0]);using var provider=MetadataReaderProvider.FromPortablePdbStream(input);var reader=provider.GetMetadataReader();
var physical=new List<object>();var virtualGenerated=new List<object>();var included=new HashSet<string>();
foreach(var handle in reader.Documents)
{
 var doc=reader.GetDocument(handle);string path=reader.GetString(doc.Name);var algorithm=reader.GetGuid(doc.HashAlgorithm);var declared=Convert.ToHexString(reader.GetBlobBytes(doc.Hash)).ToLowerInvariant();
 if(!File.Exists(path))
 {
  if(!path.Contains("Godot.SourceGenerators"))throw new Exception("missing physical document "+path);
  virtualGenerated.Add(new{path,pdbHashAlgorithm=algorithm,pdbDeclaredHash=declared,independentlyReadFromDisk=false});continue;
 }
 var raw=File.ReadAllBytes(path);
 byte[] actual=algorithm==new Guid("8829d00f-11b8-4213-878b-770e8597ac16")?SHA256.HashData(raw):algorithm==new Guid("ff1816ec-aa5e-4d10-87f7-6f4963833460")?SHA1.HashData(raw):throw new Exception("unknown hash algorithm");
 if(!actual.AsSpan().SequenceEqual(reader.GetBlobBytes(doc.Hash)))throw new Exception("source mismatch "+path);
 var full=Path.GetFullPath(path);string hash=digest(raw);
 if(expected.TryGetValue(full,out var recorded)&&recorded!=hash)throw new Exception("inventory mismatch "+path);
 included.Add(full);physical.Add(new{path,sha256=hash,pdbHashAlgorithm=algorithm,explicitSourceInput=expected.ContainsKey(full)});
}
foreach(var source in expected.Keys)if(!included.Contains(source))throw new Exception("explicit input missing from PDB "+source);
using var stream=File.OpenRead(args[1]);using var pe=new PEReader(stream);var metadata=pe.GetMetadataReader();var definition=metadata.GetAssemblyDefinition();
var pdbId=reader.DebugMetadataHeader!.Id.ToArray();var pdbGuid=new Guid(pdbId.AsSpan(0,16));uint pdbStamp=BitConverter.ToUInt32(pdbId,16);
var codeViews=pe.ReadDebugDirectory().Where(x=>x.Type==DebugDirectoryEntryType.CodeView).ToArray();
if(codeViews.Length!=1)throw new Exception("expected one CodeView identity");var codeView=pe.ReadCodeViewDebugDirectoryData(codeViews[0]);
if(codeView.Guid!=pdbGuid||codeViews[0].Stamp!=pdbStamp||codeView.Age!=1)throw new Exception("assembly/PDB identity mismatch");
string self=metadata.GetString(definition.Name);var refs=metadata.AssemblyReferences.Select(x=>metadata.GetString(metadata.GetAssemblyReference(x).Name)).ToArray();
if(refs.Contains(self))throw new Exception("self assembly reference");
var friends=new List<string>();
foreach(var h in definition.GetCustomAttributes())
{
 var a=metadata.GetCustomAttribute(h);if(a.Constructor.Kind!=HandleKind.MemberReference)continue;
 var ctor=metadata.GetMemberReference((MemberReferenceHandle)a.Constructor);if(ctor.Parent.Kind!=HandleKind.TypeReference)continue;
 var type=metadata.GetTypeReference((TypeReferenceHandle)ctor.Parent);
 if(metadata.GetString(type.Name)!="InternalsVisibleToAttribute")continue;
 var blob=metadata.GetBlobReader(a.Value);if(blob.ReadUInt16()!=1)throw new Exception("invalid attribute");friends.Add(blob.ReadSerializedString()??throw new Exception("null friend"));
}
if(!friends.SequenceEqual(new[]{"Jianxia2.BusinessHost.Tests"}))throw new Exception("verification-only friend metadata changed");
Write("pdb-physical-documents.json",physical);Write("pdb-virtual-generated-documents.json",virtualGenerated);
var result=new{status="PASS",assembly=self,assemblyPdbIdentityMatches=true,pdbGuid,pdbStamp,explicitInputs=expected.Count,verifiedPhysicalDocuments=physical.Count,physicalCompilerGeneratedDocuments=physical.Count-expected.Count,virtualGodotGeneratedDocuments=virtualGenerated.Count,virtualGeneratedHashesIndependentlyVerified=false,mismatches=0,allExplicitInputsIncluded=true,noOldSelfAssemblyReference=true,assemblyReferences=refs,verificationOnlyFriendMetadata=friends,clientNotDistributionBinary=true};
Write("client-pdb-summary.json",result);Console.WriteLine(JsonSerializer.Serialize(result));
