using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using Godot;
namespace Jianxia2.Client.Business;

// QA-only identity evidence. Godot may load the managed DLL from bytes, leaving
// Assembly.Location empty. The actual loaded module MVID must match the PE file
// at the current project path before its hash can be reported as runtime evidence.
internal static class CombatTestRuntimeProducer
{
    internal readonly record struct Evidence(string Path, string Sha256, string Mvid, string DiskMvid, string LoadKind);
    internal static Evidence Capture(Assembly loaded)
    {
        string expected = System.IO.Path.GetFullPath(ProjectSettings.GlobalizePath("res://.godot/mono/temp/bin/Debug/Jianxia2.Client.dll"));
        string location = loaded.Location;
        string path = string.IsNullOrWhiteSpace(location) ? expected : System.IO.Path.GetFullPath(location);
        if (path != expected || !System.IO.File.Exists(path)) throw new InvalidOperationException("runtime_producer_project_path");
        byte[] bytes = System.IO.File.ReadAllBytes(path);
        using var stream = new MemoryStream(bytes, false);
        using var pe = new PEReader(stream);
        if (!pe.HasMetadata) throw new InvalidOperationException("runtime_producer_metadata_missing");
        var metadata = pe.GetMetadataReader();
        var definition = metadata.GetAssemblyDefinition();
        var mvid = metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
        if (metadata.GetString(definition.Name) != loaded.GetName().Name || definition.Version != loaded.GetName().Version || mvid != loaded.ManifestModule.ModuleVersionId)
            throw new InvalidOperationException("runtime_loaded_module_mvid_mismatch");
        return new(path, Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant(), loaded.ManifestModule.ModuleVersionId.ToString("D"), mvid.ToString("D"),
            string.IsNullOrWhiteSpace(location) ? "godot-byte-loaded-mvid-verified" : "assembly-location-mvid-verified");
    }
}
