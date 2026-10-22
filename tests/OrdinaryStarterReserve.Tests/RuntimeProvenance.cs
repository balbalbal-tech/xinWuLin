// TEST-ONLY observation. No production change and no substitute business algorithm.
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text.Json;
internal static class RuntimeProvenance
{
    private static string configPath = "", receiptPath = "";
    [ModuleInitializer]
    internal static void Register()
    {
        configPath = Environment.GetEnvironmentVariable("RESERVE_PROVENANCE_CONFIG") ?? throw new InvalidDataException("provenance_config_required");
        receiptPath = Environment.GetEnvironmentVariable("RESERVE_PROVENANCE_RECEIPT") ?? throw new InvalidDataException("provenance_receipt_required");
        AppDomain.CurrentDomain.ProcessExit += (_, _) => Record();
    }
    private static void Record()
    {
        var errors = new List<string>(); var loaded = new List<object>();
        try
        {
            using var document = JsonDocument.Parse(File.ReadAllBytes(configPath));
            var root = document.RootElement;
            string runtimeRoot = Path.GetFullPath(root.GetProperty("runtimeRoot").GetString()!);
            string frameworkRoot = Path.GetFullPath(root.GetProperty("frameworkRoot").GetString()!);
            var expected = root.GetProperty("assemblies").EnumerateArray().ToDictionary(x => x.GetProperty("name").GetString()!, StringComparer.Ordinal);
            var seen = new HashSet<string>(StringComparer.Ordinal);
            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies().OrderBy(x => x.GetName().Name, StringComparer.Ordinal))
            {
                string name = assembly.GetName().Name ?? "";
                if (assembly.IsDynamic) { errors.Add("unexpected_dynamic_assembly:" + name); continue; }
                string location = Path.GetFullPath(assembly.Location);
                if (expected.TryGetValue(name, out var pin))
                {
                    string wanted = Path.Combine(runtimeRoot, name + ".dll");
                    string hash = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(location))).ToLowerInvariant();
                    if (!StringComparer.Ordinal.Equals(location, wanted)) errors.Add("loaded_path:" + name);
                    if (hash != pin.GetProperty("sha256").GetString()) errors.Add("loaded_hash:" + name);
                    seen.Add(name);
                    loaded.Add(new { name, location, sha256 = hash, mvid = assembly.ManifestModule.ModuleVersionId, kind = "pinned_actual_binary" });
                }
                else
                {
                    if (!location.StartsWith(frameworkRoot + Path.DirectorySeparatorChar, StringComparison.Ordinal)) errors.Add("unrecognized_loaded_assembly:" + name + ":" + location);
                    loaded.Add(new { name, location, mvid = assembly.ManifestModule.ModuleVersionId, kind = "dotnet_framework" });
                }
            }
            foreach (string required in new[] { "Jianxia2.BusinessHost", "Jianxia2.BusinessHost.Tests" })
                if (!seen.Contains(required)) errors.Add("required_actual_assembly_not_loaded:" + required);
        }
        catch (Exception e) { errors.Add(e.ToString()); }
        try
        {
            using var output = new FileStream(receiptPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
            JsonSerializer.Serialize(output, new { success = errors.Count == 0, actualLoadedProductionAndFixture = loaded, errors }, new JsonSerializerOptions { WriteIndented = true });
        }
        catch { Environment.ExitCode = 86; return; }
        if (errors.Count != 0) Environment.ExitCode = 85;
    }
}
