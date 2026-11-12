using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;
internal static class LoadedIdentity
{
    internal static void Write(string path)
    {
        for (int attempt = 0; attempt < 4; attempt++)
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();
            var rows = assemblies.OrderBy(a => a.FullName, StringComparer.Ordinal).Select(a => new {
                fullName = a.FullName, dynamicAssembly = a.IsDynamic, mvid = a.ManifestModule.ModuleVersionId.ToString("D"),
                path = a.Location, bytes = new FileInfo(a.Location).Length,
                sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant()
            }).ToArray();
            var bytes = JsonSerializer.SerializeToUtf8Bytes(rows);
            if (!assemblies.ToHashSet().SetEquals(AppDomain.CurrentDomain.GetAssemblies())) continue;
            using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            stream.Write(bytes); return;
        }
        throw new InvalidOperationException("loaded_assembly_snapshot_unstable");
    }
}
