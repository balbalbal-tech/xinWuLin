using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
namespace Jianxia2.Client.QA;

// NEW evidence only. Bind the freshly built PE CodeView identity to its portable
// PDB, then bind the production document checksum to the exact recovered bytes.
internal static class RendererPortablePdbEvidence
{
    internal sealed record Evidence(string PdbSha256, string CodeViewGuid, uint CodeViewStamp,
        string PdbIdGuid, uint PdbIdStamp, string ProductionDocument, string DocumentSha256,
        bool PeLinked, bool ExactProductionBytes, string SourceIconsDocument, string SourceIconsSha256, bool ExactSourceIconsBytes);
    internal static Evidence Verify(string assemblyPath, string expectedProductionSha, string expectedSourceIconsSha)
    {
        string pdbPath = Path.ChangeExtension(assemblyPath, ".pdb");
        byte[] peBytes = File.ReadAllBytes(assemblyPath), pdbBytes = File.ReadAllBytes(pdbPath);
        using var peStream = new MemoryStream(peBytes, false);
        using var pe = new PEReader(peStream);
        var entries = pe.ReadDebugDirectory().Where(entry => entry.Type == DebugDirectoryEntryType.CodeView).ToArray();
        if (entries.Length != 1) throw new InvalidDataException("exactly_one_codeview_entry_required");
        var codeView = pe.ReadCodeViewDebugDirectoryData(entries[0]);
        using var pdbStream = new MemoryStream(pdbBytes, false);
        using var provider = MetadataReaderProvider.FromPortablePdbStream(pdbStream);
        var reader = provider.GetMetadataReader();
        var header = reader.DebugMetadataHeader ?? throw new InvalidDataException("portable_pdb_header_missing");
        var id = new BlobContentId(header.Id);
        bool linked = codeView.Age == 1 && codeView.Guid == id.Guid && entries[0].Stamp == id.Stamp;
        if (!linked) throw new InvalidDataException("portable_pdb_not_bound_to_fresh_pe");
        var docs = reader.Documents.Select(handle => reader.GetDocument(handle)).Where(doc =>
            reader.GetString(doc.Name).Replace('\\', '/').EndsWith("/client/UI/SourcePrefabView.cs", StringComparison.Ordinal)).ToArray();
        if (docs.Length != 1) throw new InvalidDataException("production_pdb_document_not_unique");
        var document = docs[0];
        if (reader.GetGuid(document.HashAlgorithm) != new Guid("8829d00f-11b8-4213-878b-770e8597ac16"))
            throw new InvalidDataException("production_pdb_document_must_use_sha256");
        string documentHash = Convert.ToHexString(reader.GetBlobBytes(document.Hash)).ToLowerInvariant();
        if (documentHash != expectedProductionSha) throw new InvalidDataException("compiled_production_source_hash_mismatch");
        var iconDocs = reader.Documents.Select(handle => reader.GetDocument(handle)).Where(doc =>
            reader.GetString(doc.Name).Replace('\\', '/').EndsWith("/client/UI/SourceIcons.cs", StringComparison.Ordinal)).ToArray();
        if (iconDocs.Length != 1) throw new InvalidDataException("source_icons_pdb_document_not_unique");
        var iconDocument = iconDocs[0];
        if (reader.GetGuid(iconDocument.HashAlgorithm) != new Guid("8829d00f-11b8-4213-878b-770e8597ac16"))
            throw new InvalidDataException("source_icons_pdb_document_must_use_sha256");
        string iconHash = Convert.ToHexString(reader.GetBlobBytes(iconDocument.Hash)).ToLowerInvariant();
        if (iconHash != expectedSourceIconsSha) throw new InvalidDataException("compiled_source_icons_dependency_hash_mismatch");
        return new(Convert.ToHexString(SHA256.HashData(pdbBytes)).ToLowerInvariant(), codeView.Guid.ToString("D"),
            entries[0].Stamp, id.Guid.ToString("D"), id.Stamp, reader.GetString(document.Name), documentHash, linked, true, reader.GetString(iconDocument.Name), iconHash, true);
    }
}
