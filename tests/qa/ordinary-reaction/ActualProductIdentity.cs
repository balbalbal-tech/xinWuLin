using Godot;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
namespace StaticCompositionQa;
internal static class ActualProductIdentity
{
    internal sealed record LoadedEvidence(string name,string location,string diskPath,string sha256,string mvid,string version);
    internal static LoadedEvidence ReadLoadedEvidence(Assembly assembly)
    {
        var name=assembly.GetName();string path=ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/"+name.Name+".dll");
        using var stream=File.OpenRead(path);using var pe=new PEReader(stream);var metadata=pe.GetMetadataReader();
        var definition=metadata.GetAssemblyDefinition();Guid diskMvid=metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
        if(metadata.GetString(definition.Name)!=name.Name||definition.Version!=name.Version||diskMvid!=assembly.ManifestModule.ModuleVersionId)
            throw new InvalidDataException("actual_loaded_disk_PE_identity_mismatch");
        return new(name.Name!,assembly.Location,path,Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))).ToLowerInvariant(),diskMvid.ToString(),definition.Version.ToString());
    }
}
