using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

// Metadata-only, never Assembly.Load: records NEW disk identities and validates embedded source closure.
internal static class IdentityVerifier
{
 public sealed record Pin(string Path,long Bytes,string Sha256);
 public sealed record Plan(string ProjectRoot,string GeneratedRoot,string Component,string Pdb,string InputIdentity,string Output,
  Pin[] Sources,Pin[] References,string[] ModulePaths,string SharedPdb,string[] ExpectedScriptPaths);
 static void Need(bool value,string name){if(!value)throw new InvalidDataException(name);}
 static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
 static Pin FilePin(string p)=>new(Path.GetFullPath(p),new FileInfo(p).Length,Sha(File.ReadAllBytes(p)));
 static void Check(Pin p){Need(FilePin(p.Path)==p,"pinned input changed: "+p.Path);}
 static byte[] Embedded(MetadataReader md,DocumentHandle document)
 {
  var guid=new Guid("0e8a571b-6926-466e-b4ad-8ab04611f5fe");
  var entries=md.GetCustomDebugInformation(document).Select(md.GetCustomDebugInformation).Where(x=>md.GetGuid(x.Kind)==guid).ToArray();
  Need(entries.Length==1,"one embedded-source entry per document");
  byte[] b=md.GetBlobBytes(entries[0].Value);Need(b.Length>=4,"embedded source header");
  int expected=BitConverter.ToInt32(b,0);Need(expected>=0&&expected<=1048576,"bounded embedded source");
  if(expected==0)return b[4..];
  using var input=new MemoryStream(b,4,b.Length-4);using var inflater=new DeflateStream(input,CompressionMode.Decompress);using var output=new MemoryStream();
  byte[] buffer=new byte[8192];int n;
  while((n=inflater.Read(buffer,0,buffer.Length))>0){Need(output.Length+n<=expected,"embedded source expands beyond bound");output.Write(buffer,0,n);}
  Need(output.Length==expected,"embedded source exact decompressed length");return output.ToArray();
 }
 static object Module(string path)
 {
  using var stream=File.OpenRead(path);using var pe=new PEReader(stream);var md=pe.GetMetadataReader();
  var definition=md.GetAssemblyDefinition();var resources=new List<object>();
  foreach(var h in md.ManifestResources)
  {
   var r=md.GetManifestResource(h);Need(r.Implementation.IsNil,"no external resources");
   var block=pe.GetSectionData(pe.PEHeaders.CorHeader!.ResourcesDirectory.RelativeVirtualAddress+(int)r.Offset);
   var reader=block.GetReader();int length=reader.ReadInt32();Need(length>=0&&length<=16777216,"bounded module resource");
   byte[] raw=reader.ReadBytes(length);resources.Add(new{Name=md.GetString(r.Name),Bytes=raw.LongLength,Sha256=Sha(raw)});
  }
  return new{Name=md.GetString(definition.Name),FullName=AssemblyName.GetAssemblyName(path).FullName,
   Mvid=md.GetGuid(md.GetModuleDefinition().Mvid).ToString("D"),Disk=FilePin(path),Resources=resources};
 }
 public static int Main(string[] args)
 {
  try
  {
   Need(args.Length==1,"one verifier plan");var p=JsonSerializer.Deserialize<Plan>(File.ReadAllBytes(args[0]))??throw new InvalidDataException("plan");
   Need(p.Sources.Length==35&&p.References.Length==165,"35 source165 reference closure");
   foreach(var pin in p.Sources.Concat(p.References))Check(pin);
   var generated=Directory.GetFiles(p.GeneratedRoot,"*.cs",SearchOption.AllDirectories).OrderBy(x=>x,StringComparer.Ordinal).ToArray();
   Need(generated.Length is >0 and <=256 && generated.Sum(x=>new FileInfo(x).Length)<=2097152,"bounded newly generated source inventory");
   var candidates=p.Sources.Select(x=>x.Path).Concat(generated).Select(x=>new{Path=x,Bytes=File.ReadAllBytes(x)}).ToArray();
   Need(candidates.Length==35+generated.Length,"original35 plus actual new generated source inventory");
   using var peStream=File.OpenRead(p.Component);using var pe=new PEReader(peStream);var meta=pe.GetMetadataReader();
   Need(meta.GetString(meta.GetAssemblyDefinition().Name)=="TrainingReadoutAgreement","fresh component name");
   var references=meta.AssemblyReferences.Select(h=>{var a=meta.GetAssemblyReference(h);return new{Name=meta.GetString(a.Name),Version=a.Version.ToString()};}).ToArray();
   Need(references.Count(x=>x.Name=="GodotSharp")==1&&references.Count(x=>x.Name=="Jianxia2.Shared")==1&&!references.Any(x=>x.Name=="GodotSharpEditor"),"real Release API and Shared reference closure");
   var allowed=p.References.Select(x=>Path.GetFileNameWithoutExtension(x.Path)).ToHashSet(StringComparer.Ordinal);
   Need(references.All(x=>allowed.Contains(x.Name)),"no unexpected assembly references");
   var debug=pe.ReadDebugDirectory();Need(debug.Count(x=>x.Type==DebugDirectoryEntryType.CodeView)==1,"one CodeView linkage");
   var code=pe.ReadCodeViewDebugDirectoryData(debug.Single(x=>x.Type==DebugDirectoryEntryType.CodeView));
   using var pdbStream=File.OpenRead(p.Pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(pdbStream);var pdb=provider.GetMetadataReader();
   var id=pdb.DebugMetadataHeader!.Id.ToArray();Need(id.Length==20&&new Guid(id.AsSpan(0,16))==code.Guid&&code.Age==1,"fresh PE/PDB guid linkage");
   Need(debug.Single(x=>x.Type==DebugDirectoryEntryType.CodeView).Stamp==BitConverter.ToUInt32(id,16),"PE/PDB timestamp linkage");
   var matched=new HashSet<string>(StringComparer.Ordinal);var documentNames=new HashSet<string>(StringComparer.Ordinal);var documents=new List<object>();int originals=0;
   foreach(var h in pdb.Documents)
   {
    var doc=pdb.GetDocument(h);var bytes=Embedded(pdb,h);var name=pdb.GetString(doc.Name);
    Need(documentNames.Add(name),"unique PDB document name");
    string kind;string file;var original=p.Sources.SingleOrDefault(x=>x.Path==name);
    if(original is not null){kind="input";file=original.Path;originals++;}
    else
    {
     kind="generated";
     Need(Path.IsPathFullyQualified(name)&&Path.GetFullPath(name).StartsWith(p.GeneratedRoot+Path.DirectorySeparatorChar,StringComparison.Ordinal),"generated document under exact bound generated output root");
     var matches=generated.Where(x=>name.Replace('\\','/').EndsWith("/"+Path.GetRelativePath(p.GeneratedRoot,x).Replace('\\','/'),StringComparison.Ordinal)).ToArray();
     Need(matches.Length==1,"exact generated relative-path mapping: "+name);file=matches[0];
     Need(Path.GetFullPath(name)==Path.GetFullPath(file),"exact generated absolute file identity");
    }
    Need(matched.Add(file)&&bytes.SequenceEqual(File.ReadAllBytes(file)),"unique exact embedded bytes source mapping: "+name);
    var algorithm=pdb.GetGuid(doc.HashAlgorithm);var sha256=new Guid("8829d00f-11b8-4213-878b-770e8597ac16");var sha1=new Guid("ff1816ec-aa5e-4d10-87f7-6f4963833460");
    Need(algorithm==sha256||(kind=="generated"&&algorithm==sha1),"input SHA256 or official generated SHA1/SHA256 only");
    byte[] actualChecksum=algorithm==sha256?SHA256.HashData(bytes):SHA1.HashData(bytes);
    Need(pdb.GetBlobBytes(doc.Hash).SequenceEqual(actualChecksum),"actual document checksum algorithm matches embedded and file bytes");
    documents.Add(new{Document=name,InputPath=file,Kind=kind,HashAlgorithm=algorithm.ToString("D"),DocumentChecksum=Convert.ToHexString(actualChecksum).ToLowerInvariant(),Bytes=bytes.LongLength,Sha256=Sha(bytes)});
   }
   Need(originals==35&&documents.Count==35+generated.Length&&matched.SetEquals(candidates.Select(x=>x.Path)),"exact actual PDB embedded original/generated closure");
   string generatedText=string.Join("\n",generated.Select(File.ReadAllText));
   foreach(var script in p.ExpectedScriptPaths)Need(generatedText.Contains("\""+script+"\"",StringComparison.Ordinal),"generated ScriptPath: "+script);
   Need(!generatedText.Contains(p.ProjectRoot,StringComparison.Ordinal),"no absolute project path in generated script registration source");
   var rh=meta.ManifestResources.Select(h=>meta.GetManifestResource(h)).ToArray();
   Need(rh.Length==1&&meta.GetString(rh[0].Name)=="TrainingReadoutAgreement.InputIdentity"&&rh[0].Implementation.IsNil,"fresh InputIdentity resource only");
   var rb=pe.GetSectionData(pe.PEHeaders.CorHeader!.ResourcesDirectory.RelativeVirtualAddress+(int)rh[0].Offset).GetReader();
   var embeddedIdentity=rb.ReadBytes(rb.ReadInt32());Need(embeddedIdentity.SequenceEqual(File.ReadAllBytes(p.InputIdentity)),"embedded fresh identity exact bytes");
   var modules=p.ModulePaths.Select(Module).ToArray();Need(modules.Length==5,"new5module identity records");
   using var sharedPdbStream=File.OpenRead(p.SharedPdb);using var sharedProvider=MetadataReaderProvider.FromPortablePdbStream(sharedPdbStream);var sharedPdb=sharedProvider.GetMetadataReader();
   Need(sharedPdb.Documents.Count==272,"fresh Shared actual272 PDB documents, not historical271");
   var sharedPath=p.References.Single(x=>Path.GetFileName(x.Path)=="Jianxia2.Shared.dll").Path;
   using var sharedStream=File.OpenRead(sharedPath);using var sharedPe=new PEReader(sharedStream);var sharedMd=sharedPe.GetMetadataReader();
   Need(sharedMd.ManifestResources.Count==11,"fresh Shared11resource closure");
   var sharedDebug=sharedPe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var sharedCode=sharedPe.ReadCodeViewDebugDirectoryData(sharedDebug);
   var sharedId=sharedPdb.DebugMetadataHeader!.Id.ToArray();Need(sharedId.Length==20&&new Guid(sharedId.AsSpan(0,16))==sharedCode.Guid&&sharedCode.Age==1&&sharedDebug.Stamp==BitConverter.ToUInt32(sharedId,16),"fresh Shared PE/PDB linkage");
   var result=new{status="METADATA_VERIFIED_NEW_COMPILE_NOT_NATIVE",component=FilePin(p.Component),pdb=FilePin(p.Pdb),componentMvid=meta.GetGuid(meta.GetModuleDefinition().Mvid).ToString("D"),
    pePdbGuid=code.Guid,sourceClosureVerified=true,sourceDocumentCount=originals,generatedDocumentCount=generated.Length,documents,generated=generated.Select(FilePin).ToArray(),references,modules,sharedPdb=FilePin(p.SharedPdb),sharedPdbDocuments=sharedPdb.Documents.Count,inputIdentity=FilePin(p.InputIdentity),nativeRun=false,businessCasesRun=0};
   using var output=new FileStream(p.Output,FileMode.CreateNew,FileAccess.Write,FileShare.None);JsonSerializer.Serialize(output,result,new JsonSerializerOptions{WriteIndented=true});output.Flush(true);
   Console.WriteLine($"METADATA_VERIFIED fresh TrainingReadoutAgreement: {originals} inputs, {generated.Length} actual generated, {documents.Count} embedded documents; exact new generated inventory, no historical count reuse; native not run");return 0;
  }
  catch(Exception e){Console.Error.WriteLine("METADATA_FAILURE "+e.GetType().Name+": "+e.Message);return 1;}
 }
}
