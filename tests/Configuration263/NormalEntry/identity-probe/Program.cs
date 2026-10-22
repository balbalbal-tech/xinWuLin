using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
var rows=new List<object>();
foreach(string dir in args)foreach(string f in Directory.GetFiles(dir,"*.dll").Order()){
 string p=Path.ChangeExtension(f,".pdb");if(!File.Exists(p))continue;
 using var pe=new PEReader(File.OpenRead(f));if(!pe.HasMetadata)continue;var md=pe.GetMetadataReader();
 var entries=pe.ReadDebugDirectory().Where(x=>x.Type==DebugDirectoryEntryType.CodeView).ToArray();if(entries.Length!=1)continue;
 var entry=entries[0];var cv=pe.ReadCodeViewDebugDirectoryData(entry);
 using var provider=MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(p));var id=new BlobContentId(provider.GetMetadataReader().DebugMetadataHeader!.Id);
 if(cv.Guid!=id.Guid||entry.Stamp!=id.Stamp)throw new InvalidDataException("DLL_PDB_MISMATCH "+f);
 string Sha(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant();
 rows.Add(new{Path=f,Sha256=Sha(f),PdbSha256=Sha(p),Mvid=md.GetGuid(md.GetModuleDefinition().Mvid),PdbGuid=id.Guid,PdbStamp=id.Stamp});
}
Console.WriteLine(JsonSerializer.Serialize(rows,new JsonSerializerOptions{WriteIndented=true}));
