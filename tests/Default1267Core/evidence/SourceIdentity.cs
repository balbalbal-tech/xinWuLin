using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text.Json;
static class SourceIdentity
{
 static void Check(bool value,string label){if(!value)throw new InvalidDataException(label);}
 static string Hash(byte[] b)=>Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
 static string HashFile(string p)=>Hash(File.ReadAllBytes(p));
 internal static void Verify()
 {
  string file=Environment.GetEnvironmentVariable("DEFAULT1267_BUILD_IDENTITY")??throw new InvalidDataException("missing_identity");
  using var doc=JsonDocument.Parse(File.ReadAllBytes(file));var rows=doc.RootElement.GetProperty("assemblies");var report=new List<object>();
  foreach(var row in rows.EnumerateArray())
  {
   string path=row.GetProperty("path").GetString()!,project=row.GetProperty("project").GetString()!;
   var a=AssemblyLoadContext.Default.LoadFromAssemblyPath(path);Check(Path.GetFullPath(a.Location)==Path.GetFullPath(path),"actual_loaded_path");
   using var pe=new PEReader(File.OpenRead(path));var md=pe.GetMetadataReader();var mvid=md.GetGuid(md.GetModuleDefinition().Mvid);Check(mvid==a.ManifestModule.ModuleVersionId,"loaded_mvid_matches_PE");
   string pdb=Path.ChangeExtension(path,".pdb");using var ps=File.OpenRead(pdb);using var provider=MetadataReaderProvider.FromPortablePdbStream(ps);var reader=provider.GetMetadataReader();var id=reader.DebugMetadataHeader!.Id;
   var cvEntry=pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.CodeView);var cv=pe.ReadCodeViewDebugDirectoryData(cvEntry);Check(cv.Guid==new Guid(id.AsSpan(0,16))&&cv.Age==1&&cvEntry.Stamp==System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16,4)),"PE_PDB_GUID_age_stamp");
   var sum=pe.ReadPdbChecksumDebugDirectoryData(pe.ReadDebugDirectory().Single(x=>x.Type==DebugDirectoryEntryType.PdbChecksum));var normalized=File.ReadAllBytes(pdb);normalized.AsSpan(reader.DebugMetadataHeader.IdStartOffset,20).Clear();Check(sum.AlgorithmName=="SHA256"&&sum.Checksum.SequenceEqual(SHA256.HashData(normalized)),"PE_normalized_PDB_checksum");
   var documents=new Dictionary<string,string>(StringComparer.Ordinal);foreach(var h in reader.Documents){var d=reader.GetDocument(h);Check(reader.GetGuid(d.HashAlgorithm)==new Guid("8829d00f-11b8-4213-878b-770e8597ac16"),"document_SHA256");documents.Add(Path.GetFullPath(reader.GetString(d.Name)),Convert.ToHexString(reader.GetBlobBytes(d.Hash)).ToLowerInvariant());}
   var sources=row.GetProperty("sources").EnumerateObject().ToDictionary(x=>x.Name,x=>x.Value.GetString()!,StringComparer.Ordinal);
   string generated=row.GetProperty("generatedRoot").GetString()!;string[] names=[project+".GlobalUsings.g.cs",project+".AssemblyInfo.cs",".NETCoreApp,Version=v8.0.AssemblyAttributes.cs"];var generatedPaths=names.Select(x=>Path.Combine(generated,x)).ToArray();
   Check(new HashSet<string>(sources.Keys.Concat(generatedPaths),StringComparer.Ordinal).SetEquals(documents.Keys),"exact_source_and_generated_PDB_set");
   foreach(var p in sources)Check(HashFile(p.Key)==p.Value&&documents[p.Key]==p.Value,"pinned_source_bytes_PDB");foreach(string p in generatedPaths)Check(HashFile(p)==documents[p],"generated_PDB_bytes");
   var resources=row.GetProperty("resources").EnumerateArray().ToArray();Check(new HashSet<string>(a.GetManifestResourceNames(),StringComparer.Ordinal).SetEquals(resources.Select(x=>x.GetProperty("name").GetString()!)),"exact_resource_set");
   foreach(var r in resources){string name=r.GetProperty("name").GetString()!,sha=r.GetProperty("sha256").GetString()!;Check(HashFile(r.GetProperty("path").GetString()!)==sha,"pinned_resource_source");using var stream=a.GetManifestResourceStream(name)??throw new InvalidDataException("missing_resource");using var b=new MemoryStream();stream.CopyTo(b);Check(Hash(b.ToArray())==sha,"loaded_embedded_resource_bytes");}
   report.Add(new{assembly=a.GetName().Name,path,peSha256=HashFile(path),pdbSha256=HashFile(pdb),mvid,documents,resourceCount=resources.Length});
  }
  string output=Environment.GetEnvironmentVariable("DEFAULT1267_IDENTITY_REPORT")??throw new InvalidDataException("missing_identity_output");File.WriteAllText(output,JsonSerializer.Serialize(report));Console.WriteLine("STRICT_SOURCE_PE_PDB_RESOURCE_IDENTITIES_PASS "+report.Count);
 }
}
