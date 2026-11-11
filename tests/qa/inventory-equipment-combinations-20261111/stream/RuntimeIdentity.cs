using System.IO.Compression;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
internal static class RuntimeIdentity
{
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Require(bool value,string why){if(!value)throw new InvalidDataException("tier2_identity:"+why);}
    internal static void Verify(string[] args,string harness,params Type[] clientTypes)
    {
        Require(args.Length==5,"argv");
        using var document=JsonDocument.Parse(File.ReadAllBytes(args[0]));var root=document.RootElement;
        var actualHarness=Assembly.GetExecutingAssembly();var shared=typeof(NewTrainingEquipmentProtocol).Assembly;
        Require(actualHarness.GetName().Name==harness&&shared.GetName().Name=="Jianxia2.Shared","assembly_names");
        Require(typeof(FrameCodec).Assembly==shared&&typeof(WireJson).Assembly==shared&&typeof(NewConfiguredManualLevelProtocol).Assembly==shared,"real_shared_owners");
        foreach(var t in clientTypes)Require(t.Assembly==actualHarness,"actual_client_type_owner:"+t.FullName);
        var receipts=new List<object>();
        foreach(var spec in root.GetProperty("assemblies").EnumerateArray())
        {
            Assembly assembly=spec.GetProperty("role").GetString()=="shared"?shared:actualHarness;
            string path=Path.GetFullPath(assembly.Location),pdbPath=Path.ChangeExtension(path,".pdb");
            Require(path==spec.GetProperty("path").GetString(),"loaded_path");
            byte[] peBytes=File.ReadAllBytes(path),pdbBytes=File.ReadAllBytes(pdbPath);
            Require(Hash(peBytes)==spec.GetProperty("sha256").GetString()&&Hash(pdbBytes)==spec.GetProperty("pdb_sha256").GetString(),"pe_pdb_sha");
            using var pe=new PEReader(new MemoryStream(peBytes,false));var metadata=pe.GetMetadataReader();
            Guid mvid=metadata.GetGuid(metadata.GetModuleDefinition().Mvid);Require(mvid==assembly.ManifestModule.ModuleVersionId,"loaded_mvid");
            using var provider=MetadataReaderProvider.FromPortablePdbStream(new MemoryStream(pdbBytes,false));var pdb=provider.GetMetadataReader();
            var codeView=pe.ReadDebugDirectory().Where(x=>x.Type==DebugDirectoryEntryType.CodeView).ToArray();Guid pdbGuid=new(pdb.DebugMetadataHeader!.Id.AsSpan(0,16));
            Require(codeView.Length==1&&pe.ReadCodeViewDebugDirectoryData(codeView[0]).Guid==pdbGuid,"codeview_matches_pdb");
            var expected=spec.GetProperty("sources").EnumerateArray().ToDictionary(x=>x.GetProperty("path").GetString()!,x=>x.GetProperty("sha256").GetString()!,StringComparer.Ordinal);
            var matched=new HashSet<string>(StringComparer.Ordinal);var sourceProof=new List<object>();
            Guid sha256=new("8829d00f-11b8-4213-878b-770e8597ac16"),embeddedKind=new("0e8a571b-6926-466e-b4ad-8ab04611f5fe");
            foreach(var handle in pdb.Documents)
            {
                var doc=pdb.GetDocument(handle);string name=Path.GetFullPath(pdb.GetString(doc.Name));
                Require(expected.TryGetValue(name,out string? expectedHash),"unexpected_pdb_document:"+name);
                Require(pdb.GetGuid(doc.HashAlgorithm)==sha256&&Convert.ToHexString(pdb.GetBlobBytes(doc.Hash)).ToLowerInvariant()==expectedHash,"pdb_document_sha");
                Require(Hash(File.ReadAllBytes(name))==expectedHash,"source_unchanged");
                var embedded=pdb.GetCustomDebugInformation(handle).Select(x=>pdb.GetCustomDebugInformation(x)).Where(x=>pdb.GetGuid(x.Kind)==embeddedKind).ToArray();
                Require(embedded.Length==1,"one_embedded_source_per_explicit_input");
                byte[] blob=pdb.GetBlobBytes(embedded[0].Value);Require(blob.Length>=4,"embedded_source_header");
                int length=System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(blob);
                byte[] bytes;
                if(length==0)bytes=blob[4..];else{Require(length>0&&length<=2*1024*1024,"embedded_source_size");using var input=new MemoryStream(blob,4,blob.Length-4,false);using var deflate=new DeflateStream(input,CompressionMode.Decompress);using var output=new MemoryStream();deflate.CopyTo(output);bytes=output.ToArray();Require(bytes.Length==length,"embedded_source_length");}
                Require(Hash(bytes)==expectedHash,"actual_pdb_embedded_bytes");matched.Add(name);sourceProof.Add(new{path=name,sha256=expectedHash,embeddedBytes=bytes.Length});
            }
            Require(matched.SetEquals(expected.Keys),"every_explicit_source_in_actual_pdb");
            var resourceRows=spec.GetProperty("resources").EnumerateArray().ToArray();
            Require(assembly.GetManifestResourceNames().Order().SequenceEqual(resourceRows.Select(x=>x.GetProperty("logical_name").GetString()!).Order()),"exact_resource_inventory");
            foreach(var row in resourceRows)
            {
                using var input=assembly.GetManifestResourceStream(row.GetProperty("logical_name").GetString()!);Require(input is not null,"resource_missing");using var output=new MemoryStream();input!.CopyTo(output);Require(Hash(output.ToArray())==row.GetProperty("sha256").GetString(),"actual_resource_hash");
            }
            if(assembly==shared)
            {
                Require(assembly.GetName().Version==new Version(1,0,0,0),"production_version");
                Require(assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion=="1.0.0","explicit_not_git_generated_version");
            }
            Require(assembly.GetCustomAttribute<System.Runtime.Versioning.TargetFrameworkAttribute>()?.FrameworkName==".NETCoreApp,Version=v8.0","tfm");
            receipts.Add(new{path,sha256=Hash(peBytes),pdbSha256=Hash(pdbBytes),mvid,pdbGuid,sources=sourceProof,resources=resourceRows.Select(x=>new{logicalName=x.GetProperty("logical_name").GetString(),sha256=x.GetProperty("sha256").GetString()}).ToArray()});
        }
        foreach(var content in root.GetProperty("content").EnumerateArray())Require(Hash(File.ReadAllBytes(content.GetProperty("path").GetString()!))==content.GetProperty("sha256").GetString(),"copied_content");
        string core=Path.GetFullPath(typeof(object).Assembly.Location);Require(core==root.GetProperty("corelib_path").GetString()&&Hash(File.ReadAllBytes(core))==root.GetProperty("corelib_sha256").GetString()&&Environment.Version.ToString()==root.GetProperty("runtime_version").GetString(),"pinned_runtime");
        File.WriteAllText(args[1],JsonSerializer.Serialize(new{harness,assemblies=receipts,runtimeVersion=Environment.Version.ToString(),runtimeCore=core,mainHostGodotStoreOrTcpExercised=false,realGameConnectionOwnedStreamInScope=true},new JsonSerializerOptions{WriteIndented=true})+"\n");
    }
}
