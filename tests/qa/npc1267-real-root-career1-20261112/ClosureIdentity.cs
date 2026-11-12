using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;
namespace Npc1267RealRoot;

// Metadata/load proof only. Build verification mode never calls a Store factory or executes a game/Host.
internal static class ClosureIdentity
{
    private static string Hash(byte[] b) => Convert.ToHexString(SHA256.HashData(b)).ToLowerInvariant();
    private static void Require(bool ok, string code) { if (!ok) throw new InvalidDataException("closure_identity_" + code); }
    private const string Win32Name = "Microsoft.Win32.Primitives";
    private const string Win32Token = "b03f5f7f11d50a3a";
    private const string Win32ReferenceHash = "6ad3125a88d64f37a3501804b8a34976bd3a966d38e97282b332abe8e02eb234";
    private const string Win32RuntimeHash = "b0245e8a8b77d292617cae12be4c750fb3aa6409b95bb2448cfb794b2e247ba3";
    private static bool ExactWin32Identity(AssemblyName value) => value.Name == Win32Name &&
        value.Version?.ToString() == "8.0.0.0" && string.IsNullOrEmpty(value.CultureName) &&
        Convert.ToHexString(value.GetPublicKeyToken() ?? Array.Empty<byte>()).ToLowerInvariant() == Win32Token;
    private static object VerifyExactWin32(string owner, AssemblyName dependency, string core, JsonElement root)
    {
        Require(owner == "QuestStoreDurability" && ExactWin32Identity(dependency), "exact_win32_reference_identity_and_owner");
        var pin = root.GetProperty("exact_framework_dependency");
        Require(pin.GetProperty("declaring_assembly").GetString() == owner && pin.GetProperty("name").GetString() == Win32Name &&
            pin.GetProperty("version").GetString() == "8.0.0.0" && pin.GetProperty("culture").GetString() == "neutral" &&
            pin.GetProperty("public_key_token").GetString() == Win32Token, "exact_win32_manifest_identity");
        string runtimeDirectory = Path.GetDirectoryName(core)!;
        string sdkRoot = Path.GetFullPath(Path.Combine(runtimeDirectory, "..", "..", ".."));
        string runtimePath = Path.Combine(runtimeDirectory, Win32Name + ".dll");
        string referencePath = Path.Combine(sdkRoot, "packs", "Microsoft.NETCore.App.Ref", "8.0.34", "ref", "net8.0", Win32Name + ".dll");
        Require(pin.GetProperty("runtime_path").GetString() == runtimePath && pin.GetProperty("reference_path").GetString() == referencePath &&
            pin.GetProperty("runtime_sha256").GetString() == Win32RuntimeHash && pin.GetProperty("reference_sha256").GetString() == Win32ReferenceHash &&
            pin.GetProperty("runtime_bytes").GetInt64() == 5120 && pin.GetProperty("reference_bytes").GetInt64() == 16208, "exact_win32_fixed_paths_hashes");
        byte[] referenceBytes = File.ReadAllBytes(referencePath), runtimeBytes = File.ReadAllBytes(runtimePath);
        Require(referenceBytes.Length == 16208 && Hash(referenceBytes) == Win32ReferenceHash &&
            ExactWin32Identity(AssemblyName.GetAssemblyName(referencePath)), "exact_win32_official_reference_file");
        Require(runtimeBytes.Length == 5120 && Hash(runtimeBytes) == Win32RuntimeHash &&
            ExactWin32Identity(AssemblyName.GetAssemblyName(runtimePath)), "exact_win32_official_runtime_file");
        var actual = Assembly.Load(dependency);
        using var pe = new PEReader(new MemoryStream(runtimeBytes, false)); var metadata = pe.GetMetadataReader();
        Guid expectedMvid = metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
        Require(actual.Location == runtimePath && ExactWin32Identity(actual.GetName()) &&
            actual.ManifestModule.ModuleVersionId == expectedMvid && Hash(File.ReadAllBytes(actual.Location)) == Win32RuntimeHash, "exact_win32_actual_loaded_identity");
        return new { name = Win32Name, declaringAssembly = owner, version = "8.0.0.0", culture = "neutral", publicKeyToken = Win32Token,
            path = actual.Location, sha256 = Win32RuntimeHash, mvid = expectedMvid, referencePath, referenceSha256 = Win32ReferenceHash };
    }
    internal static void Verify(string manifestPath, string outputPath)
    {
        Require(Path.IsPathFullyQualified(manifestPath) && Path.IsPathFullyQualified(outputPath) && !File.Exists(outputPath), "fresh_absolute_paths");
        using var manifest = JsonDocument.Parse(File.ReadAllBytes(manifestPath)); var root = manifest.RootElement;
        string core = Path.GetFullPath(typeof(object).Assembly.Location);
        Require(core == root.GetProperty("corelib_path").GetString() && Hash(File.ReadAllBytes(core)) == root.GetProperty("corelib_sha256").GetString(), "corelib");
        Require(Environment.Version.ToString() == root.GetProperty("runtime_version").GetString(), "runtime_version");
        var declarations = root.GetProperty("assemblies").EnumerateArray().ToArray();
        Require(declarations.Length == 11 && declarations.Select(x => x.GetProperty("name").GetString()).Distinct().Count() == 11, "ten_libraries_plus_one_fixture");
        var knownNames = declarations.ToDictionary(x => x.GetProperty("name").GetString()!, StringComparer.Ordinal);
        var proofs = new List<object>(); var knownPaths = new HashSet<string>(StringComparer.Ordinal);
        int exactFrameworkDependencies = 0;
        foreach (var row in declarations)
        {
            string path = row.GetProperty("path").GetString()!, name = row.GetProperty("name").GetString()!;
            Require(Path.IsPathFullyQualified(path) && Path.GetFullPath(path) == path, "canonical_pe_path");
            byte[] bytes = File.ReadAllBytes(path), pdbBytes = File.ReadAllBytes(Path.ChangeExtension(path, ".pdb"));
            Require(Hash(bytes) == row.GetProperty("sha256").GetString() && Hash(pdbBytes) == row.GetProperty("pdb_sha256").GetString(), "pe_pdb_hash");
            var loaded = name == "Npc1267RealRootChecks" ? Assembly.GetExecutingAssembly() : Assembly.LoadFrom(path);
            Require(loaded.Location == path && loaded.GetName().Name == name && loaded.GetName().Version?.ToString() == "1.0.0.0", "actual_loaded_assembly");
            knownPaths.Add(path);
            using var pe = new PEReader(new MemoryStream(bytes, false)); var metadata = pe.GetMetadataReader();
            Guid mvid = metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
            Require(loaded.ManifestModule.ModuleVersionId == mvid, "loaded_mvid");
            using var provider = MetadataReaderProvider.FromPortablePdbStream(new MemoryStream(pdbBytes, false)); var pdb = provider.GetMetadataReader();
            byte[] id = pdb.DebugMetadataHeader!.Id.ToArray();
            var debug = pe.ReadDebugDirectory().Where(x => x.Type == DebugDirectoryEntryType.CodeView).ToArray();
            Require(id.Length == 20 && debug.Length == 1 && pe.ReadCodeViewDebugDirectoryData(debug[0]).Guid == new Guid(id.AsSpan(0, 16)) &&
                pe.ReadCodeViewDebugDirectoryData(debug[0]).Age == 1 && debug[0].Stamp == System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(id.AsSpan(16, 4)), "portable_pdb_identity");
            var documents = new Dictionary<string, string>(StringComparer.Ordinal); Guid algorithm = new("8829d00f-11b8-4213-878b-770e8597ac16");
            foreach (var h in pdb.Documents)
            {
                var d = pdb.GetDocument(h); Require(pdb.GetGuid(d.HashAlgorithm) == algorithm, "pdb_hash_algorithm");
                documents.Add(Path.GetFullPath(pdb.GetString(d.Name)), Convert.ToHexString(pdb.GetBlobBytes(d.Hash)).ToLowerInvariant());
            }
            var sources = row.GetProperty("sources").EnumerateArray().ToArray();
            var sourceMap = sources.ToDictionary(x => x.GetProperty("path").GetString()!, x => x.GetProperty("sha256").GetString()!, StringComparer.Ordinal);
            foreach (var d in documents) Require(sourceMap.TryGetValue(d.Key, out var expected) && expected == d.Value, "pdb_document_source");
            var sourceProof = new List<object>();
            var expectedResources = new HashSet<string>(StringComparer.Ordinal);
            Require(documents.Keys.ToHashSet(StringComparer.Ordinal).SetEquals(sourceMap.Keys), "exact_pdb_document_inventory");
            var embeddedKind = new Guid("0e8a571b-6926-466e-b4ad-8ab04611f5fe");
            foreach (var s in sources)
            {
                string source = s.GetProperty("path").GetString()!, expected = s.GetProperty("sha256").GetString()!;
                Require(Hash(File.ReadAllBytes(source)) == expected, "source_bytes");
                string? resource = s.TryGetProperty("resource", out var resourceField) ? resourceField.GetString() : null;
                if (resource is not null)
                {
                    expectedResources.Add(resource);
                    using var stream = loaded.GetManifestResourceStream(resource); Require(stream is not null, "source_resource_missing");
                    using var b = new MemoryStream(); stream!.CopyTo(b); Require(Hash(b.ToArray()) == expected, "source_resource_bytes");
                }
                else
                {
                    var handle = pdb.Documents.Single(h => Path.GetFullPath(pdb.GetString(pdb.GetDocument(h).Name)) == source);
                    var entries = pdb.GetCustomDebugInformation(handle).Select(h => pdb.GetCustomDebugInformation(h))
                        .Where(x => pdb.GetGuid(x.Kind) == embeddedKind).ToArray();
                    Require(entries.Length == 1, "one_embedded_source");
                    byte[] blob = pdb.GetBlobBytes(entries[0].Value); Require(blob.Length >= 4, "embedded_header");
                    int length = System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(blob);
                    byte[] decoded;
                    if (length == 0) decoded = blob[4..];
                    else
                    {
                        Require(length > 0 && length <= 2 * 1024 * 1024, "embedded_budget");
                        using var input = new MemoryStream(blob, 4, blob.Length - 4, false);
                        using var inflate = new System.IO.Compression.DeflateStream(input, System.IO.Compression.CompressionMode.Decompress);
                        using var output = new MemoryStream(); inflate.CopyTo(output); decoded = output.ToArray();
                        Require(decoded.Length == length, "embedded_length");
                    }
                    Require(Hash(decoded) == expected, "actual_embedded_source_bytes");
                }
                sourceProof.Add(new { path = source, sha256 = expected, pdbDocumentPresent = true, resource, embedded = resource is null });
            }
            var resourceProof = new List<object>();
            foreach (var r in row.GetProperty("resources").EnumerateArray())
            {
                string resource = r.GetProperty("logical_name").GetString()!, expected = r.GetProperty("sha256").GetString()!;
                expectedResources.Add(resource); using var stream = loaded.GetManifestResourceStream(resource); Require(stream is not null, "original_resource_missing");
                using var b = new MemoryStream(); stream!.CopyTo(b); Require(Hash(b.ToArray()) == expected, "original_resource_hash");
                resourceProof.Add(new { logicalName = resource, sha256 = expected });
            }
            Require(expectedResources.SetEquals(loaded.GetManifestResourceNames()), "resource_inventory");
            var dependencies = new List<object>();
            foreach (var dep in loaded.GetReferencedAssemblies())
            {
                if (knownNames.TryGetValue(dep.Name!, out var target))
                {
                    Require(dep.Version?.ToString() == "1.0.0.0", "dependency_assembly_version");
                    var dependency = Assembly.Load(dep);
                    Require(dependency.Location == target.GetProperty("path").GetString() && Hash(File.ReadAllBytes(dependency.Location)) == target.GetProperty("sha256").GetString(), "dependency_loaded_pe");
                    dependencies.Add(new { name = dep.Name, path = dependency.Location, sha256 = Hash(File.ReadAllBytes(dependency.Location)) });
                }
                else if (dep.Name == Win32Name)
                {
                    dependencies.Add(VerifyExactWin32(name, dep, core, root));
                    exactFrameworkDependencies++;
                }
                else Require(dep.Name is not null && (dep.Name == "netstandard" || dep.Name == "Microsoft.CSharp" || dep.Name.StartsWith("System.", StringComparison.Ordinal)), "unreviewed_dependency");
            }
            proofs.Add(new { name, path, sha256 = Hash(bytes), pdbSha256 = Hash(pdbBytes), mvid,
                portablePdbGuid = new Guid(id.AsSpan(0,16)), sources = sourceProof, resources = resourceProof, dependencies });
        }
        Require(typeof(XinWuLin.All31ManualLevel.Persistence.FreshCombatQuestStore).Assembly.Location == knownNames["All31ManualLevelAggregate"].GetProperty("path").GetString(), "actual_store_owner");
        Require(typeof(XinWuLin.All31Combat.WorldCombatCore).Assembly.Location == knownNames["All31Combat"].GetProperty("path").GetString(), "actual_core_owner");
        Require(typeof(Jianxia2.Shared.ConfiguredWorld.NewGuide1206BindingInput).Assembly.Location == knownNames["Jianxia2.Shared"].GetProperty("path").GetString(), "actual_shared_owner");
        Require(knownNames["Jianxia2.Shared"].GetProperty("sources").GetArrayLength() == 271, "current_shared269_plus_two_semantic_sources");
        Require(typeof(Jianxia2.Shared.ConfiguredWorld.NewDefault1267Agreement).Assembly.Location == knownNames["Jianxia2.Shared"].GetProperty("path").GetString(), "actual_schema22_shared_owner");
        foreach (var item in root.GetProperty("content").EnumerateArray())
            Require(Hash(File.ReadAllBytes(item.GetProperty("path").GetString()!)) == item.GetProperty("sha256").GetString(), "content_copy");
        string frameworkDirectory = Path.GetDirectoryName(core)! + Path.DirectorySeparatorChar;
        foreach (var a in AppDomain.CurrentDomain.GetAssemblies())
            if (!a.IsDynamic && a.Location.Length > 0) Require(knownPaths.Contains(a.Location) || a.Location.StartsWith(frameworkDirectory, StringComparison.Ordinal), "loaded_outside_pinned_runtime_or_closure");
        Require(exactFrameworkDependencies == 1, "exact_win32_dependency_checked_once");
        File.WriteAllText(outputPath, JsonSerializer.Serialize(new { kind = "actual-loaded-source-resource-pe-pdb-identity-v1", runtime = Environment.Version.ToString(),
            corelib = core, corelibSha256 = Hash(File.ReadAllBytes(core)), assemblies = proofs, exactFrameworkDependencies, applicationAssemblies = 10, instrumentationAssemblies = 1, storeFlowExecutedByIdentityVerifier = false },
            new JsonSerializerOptions { WriteIndented = true }) + "\n");
    }
}
