using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Shared.SourceWorld;

// Independent fixed-record identity. SourceInventorySha256 is the full source
// map identity (SourceTypedFixedPlan.Template.Map.IdentitySha256), NOT a manifest hash.
public sealed record SourceFixedIdentity(int Version, string Profile, string SourceInventorySha256,
    string FixedPlanSha256, string VisualCatalogSha256, string InitializationPolicySha256,
    string ProjectionSha256, string NavigationSha256);
public sealed record SourceFixedInitialization(string Profile, int InternalLevel, int InternalHp,
    int InternalKind, int InternalHpRecoveryGate,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? HpSourceRule = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? LevelSourceRule = null);
public sealed record SourceFixedWireTemplate(int Ordinal, string FixedTemplateIdentitySha256,
    uint NativeTemplateLookupHash, string VisualDescriptorId, uint PrototypeId, uint ModelId,
    int? SourceKind, int? SourceLevel, int? SourceHp, SourceFixedInitialization Initialization,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? VisualBindingKind = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? MappedVisualIdentitySha256 = null,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] string? FallbackPolicySha256 = null);
public sealed record SourceFixedWireInstance(int Ordinal, uint RuntimeUid, int TemplateOrdinal, long Generation,
    string OriginKind, string OriginIdentitySha256, string RegionVirtualPath, string RegionSha256,
    int RecordIndex, int RecordOffset, string RecordSha256, string RecordDisplayName,
    int NativeX, int NativeY, float X, float Y, float Z, byte NativeDirection64);
public sealed record SourceFixedPublicContract(SourceFixedIdentity Identity, SourceFixedWireTemplate[] Templates);
public sealed record SourceFixedRosterBegin(int Version, SourceFixedIdentity Identity, string WorldEpoch,
    long SelectionEpoch, ulong InstanceRaw, int InstanceCount, int ChunkCount, string RosterSha256,
    SourceFixedWireTemplate[] Templates);
public sealed record SourceFixedRosterChunk(int Version, string WorldEpoch, long SelectionEpoch,
    ulong InstanceRaw, int Sequence, SourceFixedWireInstance[] Instances);
public sealed record SourceFixedRosterCommit(int Version, string WorldEpoch, long SelectionEpoch,
    ulong InstanceRaw, int InstanceCount, int ChunkCount, string RosterSha256);

/// <summary>Pure bounded codec. No authentication, runtime allocation, actor scope or world permission.</summary>
public static class SourceFixedWire
{
    public const int Version = 1;
    public const string Profile = "NEW-fixed-region-display-v1";
    public const int PresentationVersion = 2;
    public const string PresentationProfile = "NEW-fixed-region-presentation-v2";
    public const string InitializationProfile = "NEW-fixed-noncombat-display-v1";
    public const string SourceScalarInitializationProfile = "NEW-fixed-source-hp-level-display-v1";
    public const string Kind0PositiveInitializationProfile = "NEW-fixed-source-kind0-positive-scalars-display-v1";
    public const string SourceDefaultInitializationProfile = "NEW-fixed-source-default-scalars-display-v1";
    public static string HpDefaultRule(int? sourceHp) => sourceHp is null?"source-empty-loader0-nonpositive-hp1":
        sourceHp<=0?"source-nonpositive-hp1":"source-positive-hp";
    public static string LevelDefaultRule(int? sourceLevel) => sourceLevel is null?"source-empty-loader0-word0":"source-int32-nonwrapping-word";
    public const string FixedOriginKind = "FixedRegionRecord";
    public const ushort RosterBegin = 2980, RosterChunk = 2981, RosterCommit = 2982;
    public const int MaximumTemplates = 32, MaximumInstances = 1800, InstancesPerChunk = 16;
    public const int MaximumChunkCount = (MaximumInstances + InstancesPerChunk - 1) / InstancesPerChunk;
    public const int MaximumFramePayloadBytes = 32768, MaximumRosterPayloadBytes = 1024 * 1024;
    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = false,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        NumberHandling = JsonNumberHandling.Strict,
        MaxDepth = 16
    };

    // Codec guarantees structural JSON only. Call ValidateBegin/Chunk/Commit
    // against the negotiated expected identity and current scope before use.
    public static byte[] Encode<T>(T value)
    {
        MessageType<T>();
        if (value is null) throw Bad("null_message");
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(value, Json);
        if (bytes.Length is < 1 or > MaximumFramePayloadBytes) throw Bad("frame_bytes");
        return bytes;
    }
    public static T Decode<T>(ReadOnlySpan<byte> payload)
    {
        MessageType<T>();
        if (payload.Length is < 1 or > MaximumFramePayloadBytes) throw Bad("frame_bytes");
        try
        {
            byte[] bytes = payload.ToArray();
            using var document = JsonDocument.Parse(bytes, new JsonDocumentOptions { MaxDepth = 16 });
            Unique(document.RootElement);
            var value = JsonSerializer.Deserialize<T>(bytes, Json);
            if (value is null) throw Bad("null_message");
            using var canonical = JsonDocument.Parse(JsonSerializer.SerializeToUtf8Bytes(value, Json));
            SameShape(document.RootElement, canonical.RootElement);
            return value;
        }
        catch (Exception error) when (error is JsonException or ArgumentException or OverflowException)
        { throw new InvalidDataException("source_fixed_wire_json", error); }
    }
    public static int PayloadBudget<T>(T value) => Encode(value).Length;
    public static void ValidateIdentity(SourceFixedIdentity value)
    {
        if (value is null || !((value.Version == Version && value.Profile == Profile) ||
            (value.Version == PresentationVersion && value.Profile == PresentationProfile))) throw Bad("identity");
        Hash(value.SourceInventorySha256); Hash(value.FixedPlanSha256); Hash(value.VisualCatalogSha256);
        Hash(value.InitializationPolicySha256); Hash(value.ProjectionSha256); Hash(value.NavigationSha256);
    }
    public static void ValidatePublicContract(SourceFixedPublicContract value)
    {
        if (value is null) throw Bad("contract");
        ValidateIdentity(value.Identity); Templates(value.Templates, value.Identity); PayloadBudget(value);
    }
    public static void ValidateBegin(SourceFixedRosterBegin value, SourceFixedIdentity expected, ulong instanceRaw)
    {
        if (value is null) throw Bad("begin");
        ValidateIdentity(expected); ValidateIdentity(value.Identity);
        Scope(value.Version, value.WorldEpoch, value.SelectionEpoch, value.InstanceRaw);
        if (value.Identity != expected || value.InstanceRaw != instanceRaw ||
            value.InstanceCount is < 0 or > MaximumInstances ||
            value.ChunkCount != (value.InstanceCount + InstancesPerChunk - 1) / InstancesPerChunk)
            throw Bad("begin_scope_or_count");
        Hash(value.RosterSha256); Templates(value.Templates, value.Identity);
        if (value.InstanceCount > 0 && value.Templates.Length == 0) throw Bad("no_templates");
        PayloadBudget(value);
    }
    public static void ValidateChunk(SourceFixedRosterChunk value, SourceFixedRosterBegin begin, int expectedSequence)
    {
        if (value is null || begin is null) throw Bad("chunk");
        ValidateBegin(begin, begin.Identity, begin.InstanceRaw);
        SameScope(value.Version, value.WorldEpoch, value.SelectionEpoch, value.InstanceRaw, begin);
        if (value.Sequence != expectedSequence || value.Sequence < 0 || value.Sequence >= begin.ChunkCount ||
            value.Instances is null || value.Instances.Length != Math.Min(InstancesPerChunk, begin.InstanceCount - value.Sequence * InstancesPerChunk))
            throw Bad("chunk_order_or_count");
        var uids = new HashSet<uint>(); var origins = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < value.Instances.Length; i++)
        {
            var instance = value.Instances[i];
            Instance(instance, begin.Identity, begin.Templates.Length, value.Sequence * InstancesPerChunk + i);
            if (!uids.Add(instance.RuntimeUid) || !origins.Add(instance.OriginIdentitySha256)) throw Bad("duplicate_instance");
        }
        PayloadBudget(value);
    }
    public static void ValidateCommit(SourceFixedRosterCommit value, SourceFixedRosterBegin begin, int receivedChunks,
        IReadOnlyList<SourceFixedWireInstance> instances, long receivedPayloadBytes)
    {
        if (value is null || begin is null || instances is null) throw Bad("commit");
        // Caller tracks the actual raw payload sum, including this commit. Canonical
        // JSON alone cannot account for extra whitespace/escape encodings on the wire.
        if (receivedPayloadBytes is < 1 or > MaximumRosterPayloadBytes) throw Bad("received_roster_bytes");
        ValidateBegin(begin, begin.Identity, begin.InstanceRaw);
        SameScope(value.Version, value.WorldEpoch, value.SelectionEpoch, value.InstanceRaw, begin);
        if (value.InstanceCount != begin.InstanceCount || value.ChunkCount != begin.ChunkCount ||
            receivedChunks != begin.ChunkCount || instances.Count != begin.InstanceCount || value.RosterSha256 != begin.RosterSha256)
            throw Bad("commit_count");
        // Digest revalidates every template and instance, including cross-chunk
        // UID/origin uniqueness and absolute ordinals, not just chunk syntax.
        if (Digest(begin.Identity, begin.WorldEpoch, begin.SelectionEpoch, begin.InstanceRaw, begin.Templates, instances) != begin.RosterSha256)
            throw Bad("commit_digest");
        long bytes = PayloadBudget(begin) + PayloadBudget(value);
        for (int sequence = 0; sequence < begin.ChunkCount; sequence++)
        {
            var chunk = new SourceFixedRosterChunk(Version, begin.WorldEpoch, begin.SelectionEpoch, begin.InstanceRaw, sequence,
                instances.Skip(sequence * InstancesPerChunk).Take(InstancesPerChunk).ToArray());
            ValidateChunk(chunk, begin, sequence); bytes += PayloadBudget(chunk);
        }
        if (bytes > MaximumRosterPayloadBytes) throw Bad("roster_bytes");
    }
    public static string OriginIdentity(SourceFixedIdentity identity, string regionVirtualPath, string regionSha256,
        int recordIndex, int recordOffset, string recordSha256)
    {
        ValidateIdentity(identity); Text(regionVirtualPath, 512, false); Hash(regionSha256); Hash(recordSha256);
        if (recordIndex < 0 || recordOffset < 0 || !regionVirtualPath.StartsWith('\\')) throw Bad("origin");
        return HashBytes(w =>
        {
            w.Write("source-fixed-origin-v1"); w.Write(identity.SourceInventorySha256);
            w.Write(regionVirtualPath); w.Write(regionSha256); w.Write(recordIndex); w.Write(recordOffset); w.Write(recordSha256);
        });
    }
    public static string Digest(SourceFixedIdentity identity, string worldEpoch, long selectionEpoch, ulong instanceRaw,
        IReadOnlyList<SourceFixedWireTemplate> templates, IReadOnlyList<SourceFixedWireInstance> instances)
    {
        ValidateIdentity(identity); Scope(Version, worldEpoch, selectionEpoch, instanceRaw); Templates(templates, identity);
        if (instances is null || instances.Count > MaximumInstances) throw Bad("instance_count");
        var uids = new HashSet<uint>(); var origins = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < instances.Count; i++)
        {
            var v = instances[i]; Instance(v, identity, templates.Count, i);
            if (!uids.Add(v.RuntimeUid) || !origins.Add(v.OriginIdentitySha256)) throw Bad("duplicate_instance");
        }
        return HashBytes(w =>
        {
            w.Write("NEW-source-fixed-roster-v1"); w.Write(identity.Version); w.Write(identity.Profile);
            w.Write(identity.SourceInventorySha256); w.Write(identity.FixedPlanSha256); w.Write(identity.VisualCatalogSha256);
            w.Write(identity.InitializationPolicySha256); w.Write(identity.ProjectionSha256); w.Write(identity.NavigationSha256);
            w.Write(worldEpoch); w.Write(selectionEpoch); w.Write(instanceRaw); w.Write(templates.Count); w.Write(instances.Count);
            foreach (var t in templates)
            {
                w.Write(t.Ordinal); w.Write(t.FixedTemplateIdentitySha256); w.Write(t.NativeTemplateLookupHash);
                w.Write(t.VisualDescriptorId); w.Write(t.PrototypeId); w.Write(t.ModelId);
                Nullable(w, t.SourceKind); Nullable(w, t.SourceLevel); Nullable(w, t.SourceHp);
                var p = t.Initialization; w.Write(p.Profile); w.Write(p.InternalLevel); w.Write(p.InternalHp);
                w.Write(p.InternalKind); w.Write(p.InternalHpRecoveryGate);
                if(p.Profile==SourceDefaultInitializationProfile){w.Write(p.HpSourceRule!);w.Write(p.LevelSourceRule!);}
                if (identity.Version == PresentationVersion)
                {
                    w.Write("source-fixed-presentation-v2"); w.Write(t.VisualBindingKind!);
                    w.Write(t.MappedVisualIdentitySha256 ?? ""); w.Write(t.FallbackPolicySha256 ?? "");
                }
            }
            foreach (var v in instances)
            {
                w.Write(v.Ordinal); w.Write(v.RuntimeUid); w.Write(v.TemplateOrdinal); w.Write(v.Generation);
                w.Write(v.OriginKind); w.Write(v.OriginIdentitySha256); w.Write(v.RegionVirtualPath); w.Write(v.RegionSha256);
                w.Write(v.RecordIndex); w.Write(v.RecordOffset); w.Write(v.RecordSha256); w.Write(v.RecordDisplayName);
                w.Write(v.NativeX); w.Write(v.NativeY); w.Write(v.X); w.Write(v.Y); w.Write(v.Z); w.Write(v.NativeDirection64);
            }
        });
    }
    private static void Templates(IReadOnlyList<SourceFixedWireTemplate> values, SourceFixedIdentity identity)
    {
        if (values is null || values.Count > MaximumTemplates) throw Bad("templates");
        var ids = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < values.Count; i++)
        {
            var t = values[i];
            if (t is null || t.Ordinal != i || t.NativeTemplateLookupHash == 0 || t.PrototypeId == 0 || t.ModelId == 0 ||
                !ids.Add(t.FixedTemplateIdentitySha256)) throw Bad("template");
            Hash(t.FixedTemplateIdentitySha256); Text(t.VisualDescriptorId, 160, false);
            var p = t.Initialization;
            if (p is null || p.Profile is not (InitializationProfile or SourceScalarInitializationProfile or SourceDefaultInitializationProfile or Kind0PositiveInitializationProfile) ||
                p.InternalLevel < (p.Profile==SourceDefaultInitializationProfile?0:1) || p.InternalLevel > 65535 ||
                p.InternalHp is < 1 or > 1000000 || p.InternalKind != 0 || p.InternalHpRecoveryGate != 0)
                throw Bad("initialization");
            if(p.Profile!=SourceDefaultInitializationProfile&&(p.HpSourceRule is not null||p.LevelSourceRule is not null))throw Bad("unexpected_initialization_provenance");
            if(p.Profile==SourceDefaultInitializationProfile)
            {
                int level=t.SourceLevel??0,hp=t.SourceHp??0;
                if(t.SourceKind is not (3 or 6)||level is <0 or >65535||hp>1000000||
                    p.InternalLevel!=level||p.InternalHp!=(hp<=0?1:hp)||p.HpSourceRule!=HpDefaultRule(t.SourceHp)||
                    p.LevelSourceRule!=LevelDefaultRule(t.SourceLevel))throw Bad("source_default_initialization");
            }
            if((p.Profile is SourceScalarInitializationProfile or Kind0PositiveInitializationProfile)&&
                ((p.Profile==Kind0PositiveInitializationProfile?t.SourceKind!=0:t.SourceKind is not (3 or 6))||t.SourceLevel is not (>=1 and <=65535)||t.SourceHp is not (>=1 and <=1000000)||
                 p.InternalLevel!=t.SourceLevel||p.InternalHp!=t.SourceHp))throw Bad("source_scalar_initialization");
            if (identity.Version == Version)
            {
                if (t.VisualBindingKind is not null || t.MappedVisualIdentitySha256 is not null || t.FallbackPolicySha256 is not null)
                    throw Bad("legacy_presentation_fields");
            }
            else if (t.VisualBindingKind == "OriginMapped")
            {
                Hash(t.MappedVisualIdentitySha256!);
                if (t.FallbackPolicySha256 is not null) throw Bad("mapped_fallback_policy");
            }
            else if (t.VisualBindingKind == "UnmappedClientPlaceholder")
            {
                Hash(t.FallbackPolicySha256!);
                if (t.MappedVisualIdentitySha256 is not null) throw Bad("placeholder_mapped_identity");
            }
            else throw Bad("presentation_kind");
            // Nullable source ints deliberately retain their actual source domain.
        }
    }
    private static void Instance(SourceFixedWireInstance value, SourceFixedIdentity identity, int templateCount, int ordinal)
    {
        if (value is null || value.Ordinal != ordinal || value.RuntimeUid == 0 || value.TemplateOrdinal < 0 ||
            value.TemplateOrdinal >= templateCount || value.Generation < 1 || value.OriginKind != FixedOriginKind ||
            value.NativeX < 0 || value.NativeY < 0 || !float.IsFinite(value.X) || !float.IsFinite(value.Y) ||
            !float.IsFinite(value.Z) || value.Y != 0 || value.NativeDirection64 > 63) throw Bad("instance");
        Hash(value.OriginIdentitySha256); Text(value.RecordDisplayName, 32, true);
        if (value.OriginIdentitySha256 != OriginIdentity(identity, value.RegionVirtualPath, value.RegionSha256,
            value.RecordIndex, value.RecordOffset, value.RecordSha256)) throw Bad("origin_identity");
    }
    private static void SameScope(int version, string epoch, long selection, ulong instance, SourceFixedRosterBegin begin)
    {
        Scope(version, epoch, selection, instance);
        if (epoch != begin.WorldEpoch || selection != begin.SelectionEpoch || instance != begin.InstanceRaw) throw Bad("scope_mismatch");
    }
    private static void Scope(int version, string epoch, long selection, ulong instance)
    {
        if (version != Version || selection < 0 || instance == 0 || !Guid.TryParseExact(epoch, "N", out var id) || id == Guid.Empty)
            throw Bad("scope");
    }
    private static void Hash(string value)
    {
        if (value is not { Length: 64 } || value.Any(c => !(c is >= '0' and <= '9' or >= 'a' and <= 'f'))) throw Bad("hash");
    }
    private static void Text(string value, int maximum, bool allowEmpty)
    {
        if (value is null || value.Length > maximum || (!allowEmpty && string.IsNullOrWhiteSpace(value)) || value.Any(char.IsControl)) throw Bad("text");
        for (int i = 0; i < value.Length; i++)
            if (char.IsSurrogate(value[i]) && (!char.IsHighSurrogate(value[i]) || ++i >= value.Length || !char.IsLowSurrogate(value[i]))) throw Bad("unicode");
    }
    private static string HashBytes(Action<BinaryWriter> write)
    {
        using var stream = new MemoryStream(); using var writer = new BinaryWriter(stream, new UTF8Encoding(false, true), true);
        write(writer); writer.Flush(); if (stream.Length > MaximumRosterPayloadBytes) throw Bad("digest_bytes");
        return Convert.ToHexString(SHA256.HashData(stream.GetBuffer().AsSpan(0, checked((int)stream.Length)))).ToLowerInvariant();
    }
    private static void Nullable(BinaryWriter writer, int? value)
    { writer.Write(value.HasValue); if (value.HasValue) writer.Write(value.Value); }
    private static void MessageType<T>()
    {
        if (typeof(T) != typeof(SourceFixedPublicContract) && typeof(T) != typeof(SourceFixedRosterBegin) &&
            typeof(T) != typeof(SourceFixedRosterChunk) && typeof(T) != typeof(SourceFixedRosterCommit)) throw Bad("message_type");
    }
    private static void Unique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.Ordinal);
            foreach (var p in value.EnumerateObject()) { if (!names.Add(p.Name)) throw Bad("duplicate_member"); Unique(p.Value); }
        }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var element in value.EnumerateArray()) Unique(element);
    }
    private static void SameShape(JsonElement input, JsonElement canonical)
    {
        if (input.ValueKind != canonical.ValueKind) throw Bad("json_shape");
        if (input.ValueKind == JsonValueKind.Object)
        {
            if (input.EnumerateObject().Count() != canonical.EnumerateObject().Count()) throw Bad("missing_member");
            foreach (var p in canonical.EnumerateObject())
            { if (!input.TryGetProperty(p.Name, out var actual)) throw Bad("missing_member"); SameShape(actual, p.Value); }
        }
        else if (input.ValueKind == JsonValueKind.Array)
        {
            if (input.GetArrayLength() != canonical.GetArrayLength()) throw Bad("array_shape");
            for (int i = 0; i < input.GetArrayLength(); i++) SameShape(input[i], canonical[i]);
        }
    }
    private static InvalidDataException Bad(string reason) => new("source_fixed_wire_" + reason);
}
