using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.Shared;

public sealed class SourceSpawnDescriptorException(string code) : ArgumentException(code);

/// <summary>Digest of bytes actually supplied. The path/revision label is not repository authentication.</summary>
public sealed class SourceSpawnFileDigest
{
    public string VirtualPath { get; }
    public string Sha256 { get; }
    public long ByteCount { get; }
    private SourceSpawnFileDigest(string path, string sha, long length)
    { VirtualPath = path; Sha256 = sha; ByteCount = length; }
    public static SourceSpawnFileDigest Capture(string path, ReadOnlySpan<byte> bytes, string? expectedSha256 = null)
    {
        SourceSpawnIdentity.RequireText(path, "source_path");
        string sha = SourceSpawnIdentity.Sha(bytes);
        if (expectedSha256 is not null && sha != SourceSpawnIdentity.Hex(expectedSha256, 64, "source_sha256"))
            throw new SourceSpawnDescriptorException("source_sha256_mismatch");
        return new(path, sha, bytes.Length);
    }
}

/// <summary>Immutable map-scoped source manifest. No runtime map/UID, population or activation is implied.</summary>
public sealed class SourceSpawnMapIdentity
{
    public const string MissingNpcSortsZeroProfile="GS-native-existing-main-missing-npcsorts-zero-v1";
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public string? ReadCompatibilityProfile { get; }
    public string RevisionSha1 { get; }
    public int SourceGsMapId { get; }
    public string MapStem { get; }
    public IReadOnlyList<SourceSpawnFileDigest> Files { get; }
    public string IdentitySha256 { get; }
    public SourceSpawnMapIdentity(string revisionSha1, int sourceGsMapId, string mapStem,
        IEnumerable<SourceSpawnFileDigest> files,string? readCompatibilityProfile=null)
    {
        if(readCompatibilityProfile is not (null or MissingNpcSortsZeroProfile))
            throw new SourceSpawnDescriptorException("source_reader_compatibility_profile");
        ReadCompatibilityProfile=readCompatibilityProfile;
        RevisionSha1 = SourceSpawnIdentity.Hex(revisionSha1, 40, "revision_sha1");
        if (sourceGsMapId < 0) throw new SourceSpawnDescriptorException("source_map_id");
        SourceSpawnIdentity.RequireText(mapStem, "map_stem");
        ArgumentNullException.ThrowIfNull(files);
        var copy = files.ToArray();
        if (copy.Length is < 1 or > 10010 || copy.Any(f => f is null))
            throw new SourceSpawnDescriptorException("source_manifest_files");
        if (copy.Select(f => f.VirtualPath).Distinct(StringComparer.Ordinal).Count() != copy.Length)
            throw new SourceSpawnDescriptorException("duplicate_source_path");
        Array.Sort(copy, (a, b) => StringComparer.Ordinal.Compare(a.VirtualPath, b.VirtualPath));
        SourceGsMapId = sourceGsMapId; MapStem = mapStem; Files = Array.AsReadOnly(copy);
        IdentitySha256 = SourceSpawnIdentity.Digest(w => {
            if(ReadCompatibilityProfile is null)w.Write("source-map-v1");
            else {w.Write("source-map-reader-v2");w.Write(ReadCompatibilityProfile);}
            w.Write(RevisionSha1); w.Write(SourceGsMapId); w.Write(MapStem);
            w.Write(copy.Length);
            foreach (var file in copy) { w.Write(file.VirtualPath); w.Write(file.Sha256); w.Write(file.ByteCount); }
        });
    }
    internal void RequireFile(SourceSpawnFileDigest file)
    {
        ArgumentNullException.ThrowIfNull(file);
        if (!Files.Any(f => f.VirtualPath == file.VirtualPath && f.Sha256 == file.Sha256 && f.ByteCount == file.ByteCount))
            throw new SourceSpawnDescriptorException("foreign_source_file");
    }
}

public enum SourceSpawnPointKind { CandidateAnchor, PlacementCandidate }
public readonly record struct SourceNativePoint(int X, int Y);

/// <summary>
/// Source-native authority, never a MobileConfiguredSpawn or an active NPC. CandidateAnchor has no attempt.
/// PlacementCandidate records a caller-provided attempt, not proof of native selection/terrain success.
/// Source/template fields must come from a validated catalog. A template hash is NOT an instance UID.
/// </summary>
public sealed class SourceNativeSpawnDescriptor
{
    public SourceSpawnMapIdentity Map { get; }
    public string SourceTemplateKey { get; }
    public uint SourceTemplateLookupHash { get; }
    public SourceSpawnFileDigest TemplateTable { get; }
    public int TemplatePhysicalLine { get; }
    public string TemplateRowSha256 { get; } // Exact row bytes excluding CRLF, like the source catalog.
    public SourceSpawnFileDigest SpawnDat { get; }
    public int IniSortIndex { get; }
    public int DatRecordIndex { get; }
    public int DatRecordOffset { get; }
    public string DatRecordSha256 { get; }
    public int AnchorIndex { get; }
    public int AnchorFileOffset { get; }
    public SourceNativePoint AnchorNative { get; }
    public int? AttemptIndex { get; }
    public SourceSpawnPointKind Kind { get; }
    public SourceNativePoint Native { get; }
    public SourceNativeGridCoordinates Grid { get; }
    /// <summary>Same map/source/sort/attempt/anchor origin, independent of the reported native point.</summary>
    public string OriginIdentitySha256 { get; }
    /// <summary>Includes exact anchor and position int32s. Any coordinate change creates a different identity.</summary>
    public string IdentitySha256 { get; }
    public bool Activatable => false;

    public SourceNativeSpawnDescriptor(SourceSpawnMapIdentity map, string sourceTemplateKey, uint sourceTemplateLookupHash,
        SourceSpawnFileDigest templateTable, int templatePhysicalLine, string templateRowSha256,
        SourceSpawnFileDigest spawnDat, int iniSortIndex, int datRecordIndex, int datRecordOffset, string datRecordSha256,
        int anchorIndex, int anchorFileOffset, SourceNativePoint anchorNative, SourceSpawnPointKind kind,
        int? attemptIndex, SourceNativePoint native, string? expectedIdentitySha256 = null)
    {
        ArgumentNullException.ThrowIfNull(map); map.RequireFile(templateTable); map.RequireFile(spawnDat);
        SourceSpawnIdentity.RequireText(sourceTemplateKey, "source_template_key");
        if (templatePhysicalLine < 1 || iniSortIndex < 0 || datRecordIndex < 0 || datRecordOffset < 0 ||
            anchorIndex < 0 || anchorFileOffset < datRecordOffset || (long)anchorFileOffset + 8 > spawnDat.ByteCount)
            throw new SourceSpawnDescriptorException("source_record_indices");
        if (kind is not (SourceSpawnPointKind.CandidateAnchor or SourceSpawnPointKind.PlacementCandidate))
            throw new SourceSpawnDescriptorException("source_point_kind");
        if (kind == SourceSpawnPointKind.CandidateAnchor ? attemptIndex is not null || native != anchorNative : attemptIndex is null or < 0)
            throw new SourceSpawnDescriptorException("source_attempt_identity");
        Map = map; SourceTemplateKey = sourceTemplateKey; SourceTemplateLookupHash = sourceTemplateLookupHash;
        TemplateTable = templateTable; TemplatePhysicalLine = templatePhysicalLine;
        TemplateRowSha256 = SourceSpawnIdentity.Hex(templateRowSha256, 64, "template_row_sha256");
        SpawnDat = spawnDat; IniSortIndex = iniSortIndex; DatRecordIndex = datRecordIndex; DatRecordOffset = datRecordOffset;
        DatRecordSha256 = SourceSpawnIdentity.Hex(datRecordSha256, 64, "dat_record_sha256");
        AnchorIndex = anchorIndex; AnchorFileOffset = anchorFileOffset; AnchorNative = anchorNative;
        Kind = kind; AttemptIndex = attemptIndex; Native = native; Grid = SourceNativeGridCoordinates.From(native);
        OriginIdentitySha256 = SourceSpawnIdentity.Digest(w => {
            w.Write("source-spawn-origin-v1"); w.Write(map.IdentitySha256); w.Write(sourceTemplateKey); w.Write(sourceTemplateLookupHash);
            w.Write(templateTable.VirtualPath); w.Write(templateTable.Sha256); w.Write(templatePhysicalLine); w.Write(TemplateRowSha256);
            w.Write(spawnDat.VirtualPath); w.Write(spawnDat.Sha256); w.Write(iniSortIndex); w.Write(datRecordIndex);
            w.Write(datRecordOffset); w.Write(DatRecordSha256); w.Write(anchorIndex); w.Write(anchorFileOffset);
            w.Write((int)kind); w.Write(attemptIndex ?? -1);
        });
        IdentitySha256 = SourceSpawnIdentity.Digest(w => {
            w.Write("source-native-position-v1"); w.Write(OriginIdentitySha256);
            w.Write(anchorNative.X); w.Write(anchorNative.Y); w.Write(native.X); w.Write(native.Y);
        });
        if (expectedIdentitySha256 is not null && IdentitySha256 != SourceSpawnIdentity.Hex(expectedIdentitySha256, 64, "descriptor_sha256"))
            throw new SourceSpawnDescriptorException("source_coordinate_or_identity_changed");
    }
}

internal static class SourceSpawnIdentity
{
    internal static string Sha(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static string Digest(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream();
        using (var writer = new BinaryWriter(stream, new UTF8Encoding(false, true), true)) write(writer);
        return Sha(stream.ToArray());
    }
    internal static void RequireText(string? text, string code)
    {
        if (string.IsNullOrWhiteSpace(text) || text.Length > 4096 || text.Contains('\0')) throw new SourceSpawnDescriptorException(code);
        try { _ = new UTF8Encoding(false, true).GetByteCount(text); }
        catch (EncoderFallbackException) { throw new SourceSpawnDescriptorException(code); }
    }
    internal static string Hex(string? value, int length, string code)
    {
        if (value is null || value.Length != length || value.Any(c => !Uri.IsHexDigit(c)))
            throw new SourceSpawnDescriptorException(code);
        return value.ToLowerInvariant();
    }
}
