using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using System.Xml.Linq;
string root=Path.GetFullPath(args[0]),project=Path.GetFullPath(args[1]),stem=Path.GetFullPath(args[2]);
string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
var inputs=XDocument.Load(project).Descendants("Compile").Where(e=>e.Attribute("Include") is not null)
    .Select(e=>Path.GetFullPath(Path.Combine(Path.GetDirectoryName(project)!,e.Attribute("Include")!.Value))).Distinct().ToDictionary(p=>p,p=>Hash(File.ReadAllBytes(p)));
using var fs=File.OpenRead(stem+".pdb");using var pp=MetadataReaderProvider.FromPortablePdbStream(fs);var reader=pp.GetMetadataReader();
using var af=File.OpenRead(stem+".dll");using var pe=new PEReader(af);var metadata=pe.GetMetadataReader();
var cvEntry=pe.ReadDebugDirectory().Single(e=>e.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);var id=reader.DebugMetadataHeader!.Id.ToArray();
if(cv.Guid!=new Guid(id.AsSpan(0,16))||cvEntry.Stamp!=BitConverter.ToUInt32(id,16))throw new Exception("assembly_pdb_mismatch");
var docs=new List<object>();var physical=new HashSet<string>();int virtualGenerated=0;
foreach(var h in reader.Documents)
{
    var d=reader.GetDocument(h);string path=reader.GetString(d.Name);var declared=Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant();
    if(!File.Exists(path)){if(!path.Contains("Godot.SourceGenerators"))throw new Exception("missing source "+path);virtualGenerated++;continue;}
    byte[] bytes=File.ReadAllBytes(path);string sha=Hash(bytes);var algorithm=reader.GetGuid(d.HashAlgorithm);
    string actual=algorithm==new Guid("8829d00f-11b8-4213-878b-770e8597ac16")?sha:Convert.ToHexString(SHA1.HashData(bytes)).ToLowerInvariant();
    if(declared!=actual)throw new Exception("source changed since build "+path);
    if(inputs.TryGetValue(path,out var expected)&&expected!=sha)throw new Exception("compiler input mismatch "+path);
    physical.Add(path);docs.Add(new{path=Path.GetRelativePath(root,path),sha256=sha,pdbMatches=true,explicitInput=inputs.ContainsKey(path)});
}
var missing=inputs.Keys.Where(p=>!physical.Contains(p)).ToArray();
if(missing.Any(p=>p.Contains("experimental-road-profile-integration-20261026/overlay")))throw new Exception("new overlay absent from PDB: "+string.Join(",",missing));
var asm=metadata.GetAssemblyDefinition();string name=metadata.GetString(asm.Name);
var refs=metadata.AssemblyReferences.Select(h=>metadata.GetString(metadata.GetAssemblyReference(h).Name)).ToArray();if(refs.Contains(name))throw new Exception("self_reference");
var friends=new List<string>();
foreach(var h in asm.GetCustomAttributes())
{
    var a=metadata.GetCustomAttribute(h);if(a.Constructor.Kind!=HandleKind.MemberReference)continue;var ctor=metadata.GetMemberReference((MemberReferenceHandle)a.Constructor);if(ctor.Parent.Kind!=HandleKind.TypeReference)continue;
    var type=metadata.GetTypeReference((TypeReferenceHandle)ctor.Parent);if(metadata.GetString(type.Name)!="InternalsVisibleToAttribute")continue;var b=metadata.GetBlobReader(a.Value);_=b.ReadUInt16();friends.Add(b.ReadSerializedString()!);
}
if(friends.Any(f=>f.Contains('/')||f.Contains('\\')))throw new Exception("invalid_friend_metadata");
var result=new{status="PASS",assembly=name,assemblySha256=Hash(File.ReadAllBytes(stem+".dll")),pdbSha256=Hash(File.ReadAllBytes(stem+".pdb")),assemblyPdbIdentityMatches=true,explicitInputs=inputs.Count,verifiedPhysicalDocuments=physical.Count,virtualGeneratedDocuments=virtualGenerated,allNewOverlayDocumentsVerified=true,explicitInputsWithoutSequencePointDocument=missing.Select(p=>Path.GetRelativePath(root,p)),sourceDocuments=docs,friendMetadata=friends};
File.WriteAllText(args[3],JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",assembly=name,explicitInputs=inputs.Count,verifiedPhysicalDocuments=physical.Count,virtualGeneratedDocuments=virtualGenerated,missingSequencePointDocuments=missing.Length}));
