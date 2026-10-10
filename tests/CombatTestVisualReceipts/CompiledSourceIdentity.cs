using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text.Json;

internal static class CompiledSourceIdentity
{
    internal static void Verify(string repository, Action<bool, string> check)
    {
        var assembly = Assembly.GetExecutingAssembly();
        string dll = assembly.Location, pdb = Path.ChangeExtension(dll, ".pdb");
        using var pe = new PEReader(File.OpenRead(dll));
        var metadata = pe.GetMetadataReader();
        var diskMvid = metadata.GetGuid(metadata.GetModuleDefinition().Mvid);
        check(diskMvid == assembly.ManifestModule.ModuleVersionId, "runtime_module_matches_disk_assembly");
        var debug = pe.ReadDebugDirectory().Where(e => e.Type == DebugDirectoryEntryType.CodeView).ToArray();
        check(debug.Length == 1, "one_portable_pdb_association");
        using var provider = MetadataReaderProvider.FromPortablePdbStream(File.OpenRead(pdb));
        var reader = provider.GetMetadataReader();
        var pdbHeader = reader.DebugMetadataHeader ?? throw new InvalidDataException("portable_pdb_header_missing");
        check(pe.ReadCodeViewDebugDirectoryData(debug[0]).Guid == new BlobContentId(pdbHeader.Id).Guid, "pdb_matches_disk_codeview_id");
        var documents = new Dictionary<string, string>();
        foreach (string relative in new[] { "client/Business/CombatTestMonsterProjection.cs", "client/SkillVisual/CombatTestVisualReceipts.cs", "tests/CombatTestVisualReceipts/Program.cs", "tests/CombatTestVisualReceipts/CompiledSourceIdentity.cs" })
        {
            string file = Path.GetFullPath(Path.Combine(repository, relative));
            var matches = reader.Documents.Select(h => reader.GetDocument(h)).Where(d =>
                Path.GetFullPath(reader.GetString(d.Name)) == file).ToArray();
            check(matches.Length == 1, "compiled_document_present_" + relative);
            var document = matches[0];
            check(reader.GetGuid(document.HashAlgorithm) == new Guid("8829d00f-11b8-4213-878b-770e8597ac16"), "sha256_document_algorithm_" + relative);
            byte[] actual = SHA256.HashData(File.ReadAllBytes(file));
            check(reader.GetBlobBytes(document.Hash).SequenceEqual(actual), "actual_compiled_source_bytes_" + relative);
            documents[relative] = Convert.ToHexString(actual).ToLowerInvariant();
        }
        string Sha(string file) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(file))).ToLowerInvariant();
        Console.WriteLine("COMPILED_IDENTITY " + JsonSerializer.Serialize(new
        { runtimeMvid = assembly.ManifestModule.ModuleVersionId, diskMvid, assemblySha256 = Sha(dll), pdbSha256 = Sha(pdb), documents }));
    }
}
