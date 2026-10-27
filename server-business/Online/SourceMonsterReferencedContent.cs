using Jianxia2.Shared.ConfiguredWorld;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jianxia2.BusinessHost;

// Historical enum member spelling retained for ABI. VerifiedContent means bounded/decoded
// observed content only; not original-repository authentication or executable behavior.
public enum SourceMonsterReferenceContentStatus { NotReferenced, ContentNotInBundle, VerifiedContentUnsupportedExecution }
public enum SourceMonsterContentDecoding { GbkText, OpaqueBytes }
public sealed record SourceMonsterReferencedFile(string RawReference, string SourceRepositoryPath,
    int Bytes, string Sha256, string GitBlobSha1, string ContentBase64,
    SourceMonsterContentDecoding Decoding, string? GbkText)
{
    public bool RuntimeEnabled => false;
    public byte[] CopyRawBytes() => Convert.FromBase64String(ContentBase64);
}
public sealed record SourceMonsterReferenceContentResult(string SourceKey, string RawReference,
    SourceMonsterReferenceContentStatus Status, SourceMonsterReferencedFile? Content)
{
    public bool RuntimeEnabled => false;
    public string UnsupportedReason => "referenced_content_is_not_executable_ai_script_or_drop_policy";
}

/// <summary>Bounded source bytes, not script execution, INI evaluation, drops or runtime admission.</summary>
public sealed class SourceMonsterReferencedContent
{
    public const int MaximumBundleBytes = 1024 * 1024;
    public const int MaximumFileBytes = 128 * 1024;
    public const string EvidenceRevision = "5988037fa7f800370581c30c23d3b12a37655a9c";
    private readonly ReadOnlyDictionary<string, SourceMonsterReferencedFile> files;
    public IReadOnlyDictionary<string, SourceMonsterReferencedFile> Files => files;
    // Actual owned outer input bytes, diagnostic only; no preset artifact certification.
    public string BundleSha256 { get; }
    public string SourceRevisionSha1 => EvidenceRevision;
    public bool RuntimeEnabled => false;
    private SourceMonsterReferencedContent(string hash, Dictionary<string, SourceMonsterReferencedFile> rows)
    { BundleSha256 = hash; files = new(rows); }

    public static SourceMonsterReferencedContent Load(string absolutePath, string expectedSha256)
    {
        if(!Path.IsPathFullyQualified(absolutePath)) throw Bad("absolute_path");
        return Parse(SourceSingleMapPopulationPreparation.ReadPortableRegularFile(absolutePath, MaximumBundleBytes), expectedSha256);
    }

    /// <summary>Explicit bounded bundle set. No discovery, name fallback or duplicate winner selection.</summary>
    public static SourceMonsterReferencedContent LoadIndex(string absoluteIndexPath,string expectedSha256)
    {
        if(!Path.IsPathFullyQualified(absoluteIndexPath))throw Bad("absolute_index_path");
        byte[] bytes=SourceSingleMapPopulationPreparation.ReadPortableRegularFile(absoluteIndexPath,64*1024);
        using var document=JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(bytes),new JsonDocumentOptions{MaxDepth=8});
        var root=document.RootElement;Keys(root,"schemaVersion","sourceRevisionSha1","sourceFileCount","bundles");
        if(root.GetProperty("schemaVersion").GetInt32()!=1||Text(root,"sourceRevisionSha1")!=EvidenceRevision)throw Bad("index_identity");
        int expectedCount=root.GetProperty("sourceFileCount").GetInt32();
        var bundles=root.GetProperty("bundles");
        if(expectedCount is <1 or >4096||bundles.ValueKind!=JsonValueKind.Array||bundles.GetArrayLength() is <1 or >64)throw Bad("index_count");
        string directory=Path.GetDirectoryName(Path.GetFullPath(absoluteIndexPath))!;
        var names=new HashSet<string>(StringComparer.Ordinal);
        var combined=new Dictionary<string,SourceMonsterReferencedFile>(StringComparer.Ordinal);
        long encoded=0,decoded=0;
        foreach(var entry in bundles.EnumerateArray())
        {
            Keys(entry,"path","bytes","sha256");
            string name=Text(entry,"path"),sha=Text(entry,"sha256");Hex(sha,64);
            int length=entry.GetProperty("bytes").GetInt32();
            if(name.Length is <1 or >128||name.Contains("..",StringComparison.Ordinal)||
                name.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c is not ('-' or '_' or '.'))||
                !name.EndsWith(".json",StringComparison.Ordinal)||!names.Add(name)||length is <1 or >MaximumBundleBytes)throw Bad("index_bundle_entry");
            byte[] input=SourceSingleMapPopulationPreparation.ReadPortableRegularFile(Path.Combine(directory,name),MaximumBundleBytes);
            encoded=checked(encoded+input.Length);if(encoded>16*1024*1024)throw Bad("index_encoded_budget");
            var bundle=Parse(input,sha);
            foreach(var file in bundle.Files.Values)
            {
                decoded=checked(decoded+file.Bytes);
                if(decoded>16*1024*1024||combined.Count>=4096)throw Bad("index_decoded_budget");
                if(!combined.TryAdd(file.RawReference,file))throw Bad("duplicate_reference_across_bundles");
            }
        }
        if(combined.Count!=expectedCount)throw Bad("index_file_count");
        return new(Hash(bytes),combined);
    }

    public static SourceMonsterReferencedContent Parse(byte[] bytes, string expectedSha256)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if(bytes.Length is <1 or >MaximumBundleBytes) throw Bad("bundle_budget");
        byte[] ownedRaw=bytes.ToArray();
        byte[] owned=NewConfiguredJsonInput.Snapshot(ownedRaw);
        using var document=JsonDocument.Parse(owned,new JsonDocumentOptions{MaxDepth=8});
        var root=document.RootElement; Keys(root,"schemaVersion","sourceRevisionSha1","files");
        if(root.GetProperty("schemaVersion").GetInt32()!=1 || Text(root,"sourceRevisionSha1")!=EvidenceRevision) throw Bad("bundle_identity");
        var entries=root.GetProperty("files");
        if(entries.ValueKind!=JsonValueKind.Array || entries.GetArrayLength() is <1 or >256) throw Bad("file_count");
        var rows=new Dictionary<string,SourceMonsterReferencedFile>(StringComparer.Ordinal);
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        int total=0;
        foreach(var entry in entries.EnumerateArray())
        {
            Keys(entry,"rawReference","sourceRepositoryPath","bytes","sha256","gitBlobSha1","contentBase64");
            string reference=Text(entry,"rawReference"),path=Text(entry,"sourceRepositoryPath");
            if(path.Length is <1 or >512 || path.Any(c=>char.IsControl(c)||c is '\\' or ':') ||
                path.Split('/').Any(p=>p is "" or "." or "..") || reference!="\\"+path.Replace('/','\\')) throw Bad("exact_reference_path");
            int length=entry.GetProperty("bytes").GetInt32();
            if(length is <1 or >MaximumFileBytes) throw Bad("file_budget");
            string sha=Text(entry,"sha256"),blob=Text(entry,"gitBlobSha1"),base64=Text(entry,"contentBase64");
            Hex(sha,64);Hex(blob,40);
            if(base64.Length>4*((MaximumFileBytes+2)/3)) throw Bad("base64_budget");
            byte[] raw=Convert.FromBase64String(base64);
            if(raw.Length is <1 or >MaximumFileBytes || Convert.ToBase64String(raw)!=base64) throw Bad("file_encoding_or_budget");
            total=checked(total+raw.Length);if(total>MaximumBundleBytes)throw Bad("decoded_budget");
            using var git=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            git.AppendData(Encoding.ASCII.GetBytes("blob "+raw.Length.ToString(CultureInfo.InvariantCulture)+"\0"));git.AppendData(raw);
            string actualBlob=Convert.ToHexString(git.GetHashAndReset()).ToLowerInvariant();
            string? text=null;var decoding=SourceMonsterContentDecoding.OpaqueBytes;
            try { text=gbk.GetString(raw);if(!gbk.GetBytes(text).AsSpan().SequenceEqual(raw))text=null; }
            catch(DecoderFallbackException) { }
            catch(EncoderFallbackException) { }
            if(text is not null)decoding=SourceMonsterContentDecoding.GbkText;
            if(!rows.TryAdd(reference,new(reference,path,raw.Length,Hash(raw),actualBlob,base64,decoding,text))) throw Bad("duplicate_reference");
        }
        return new(Hash(ownedRaw),rows);
    }

    public SourceMonsterReferenceContentResult ReadTemplateReference(SourceMonsterConfiguration configuration,
        string sourceRowId,int sourceColumn)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if(configuration.SourceRevisionSha1!=SourceRevisionSha1) throw Bad("foreign_revision");
        if(sourceColumn is not (37 or 46 or 52)) throw Bad("unsupported_reference_column");
        var field=configuration.ReadBehavior(sourceRowId).Fields[sourceColumn];
        if(field.RawValue.Length==0) return new(field.SourceKey,field.RawValue,SourceMonsterReferenceContentStatus.NotReferenced,null);
        return files.TryGetValue(field.RawValue,out var file)
            ? new(field.SourceKey,field.RawValue,SourceMonsterReferenceContentStatus.VerifiedContentUnsupportedExecution,file)
            : new(field.SourceKey,field.RawValue,SourceMonsterReferenceContentStatus.ContentNotInBundle,null);
    }
    private static string Text(JsonElement value,string key)=>value.GetProperty(key).GetString()??throw Bad("null_string");
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Hex(string? value,int length)
    {if(value is null||value.Length!=length||value.Any(c=>c is not (>= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("hash_syntax");}
    private static void Keys(JsonElement value,params string[] expected)
    {
        if(value.ValueKind!=JsonValueKind.Object)throw Bad("object_expected");
        string[] keys=value.EnumerateObject().Select(p=>p.Name).ToArray();
        if(keys.Length!=expected.Length||keys.Distinct(StringComparer.Ordinal).Count()!=keys.Length||!keys.ToHashSet(StringComparer.Ordinal).SetEquals(expected))throw Bad("object_keys");
    }
    private static InvalidDataException Bad(string reason)=>new("source_monster_referenced_content_"+reason);
}
