using System.Collections.ObjectModel;
using System.Text.Json;

namespace Jianxia2.Candidates.FixedNpcDisplay;

/// <summary>Supplied by the trusted deployment entry, never obtained from the manifest being verified.</summary>
public sealed record ReviewedManifestIdentity(string ManifestSha256, string ProfileId);
public sealed record FixedNpcSourceWitnessPin(string Key, string Repository, string Commit,
    string Path, int ByteCount, string GitBlob, string Sha256);

/// <summary>Immutable, versioned data profile. No NPC name, resource ID or origin-specific behavior exists here.</summary>
public sealed class ReviewedSelectedBodyProfile
{
    public const string SchemaVersion = "NEW-fixed-npc-selected-body-manifest-v1";
    public const int MaximumManifestBytes = 512 * 1024, MaximumSourceFiles = 256;
    public string Id { get; }
    public string ManifestSha256 { get; }
    public IReadOnlyList<FixedNpcSourceWitnessPin> SourcePins { get; }
    public IReadOnlyList<FixedNpcVisualMapping> ConfiguredMappings { get; }
    internal IReadOnlyList<FixedNpcVisualEvidence> Descriptors { get; }
    private readonly IReadOnlyDictionary<string, FixedNpcSourceWitnessPin> resources;
    private ReviewedSelectedBodyProfile(string id, string manifestSha256, FixedNpcSourceWitnessPin[] pins,
        FixedNpcVisualEvidence[] descriptors, FixedNpcVisualMapping[] mappings,
        Dictionary<string, FixedNpcSourceWitnessPin> resources)
    {
        Id = id; ManifestSha256 = manifestSha256;
        SourcePins = System.Array.AsReadOnly(pins.ToArray()); Descriptors = System.Array.AsReadOnly(descriptors.ToArray());
        ConfiguredMappings = System.Array.AsReadOnly(mappings.ToArray());
        this.resources = new ReadOnlyDictionary<string, FixedNpcSourceWitnessPin>(new Dictionary<string, FixedNpcSourceWitnessPin>(resources, StringComparer.Ordinal));
    }
    internal bool MatchesConfiguredMapping(FixedNpcVisualMapping mapping) => ConfiguredMappings.Contains(mapping);
    internal IEnumerable<string> CheckSelectedBodyBytes(IReadOnlyDictionary<string, byte[]> files)
    {
        if (files.Keys.Any(x => !resources.ContainsKey(x))) yield return "real_unselected_resource_present";
        foreach (var (path, pin) in resources)
            if (files.TryGetValue(path, out var bytes) && FixedNpcDisplayBytes.Sha(bytes) != pin.Sha256)
                yield return "real_selected_sha256_mismatch:" + path;
    }
    public static ReviewedSelectedBodyProfile Parse(ReviewedManifestIdentity trustedIdentity, ReadOnlyMemory<byte> manifestBytes)
    {
        ArgumentNullException.ThrowIfNull(trustedIdentity);
        if (!FixedNpcDisplayBytes.IsHash(trustedIdentity.ManifestSha256,64) || !FixedNpcDisplayPlanner.ValidText(trustedIdentity.ProfileId,160))
            throw Bad("trusted_identity");
        if (manifestBytes.Length is < 1 or > MaximumManifestBytes) throw Bad("byte_budget");
        // Snapshot before hashing and parsing prevents caller mutation from separating the two reads.
        byte[] snapshot = manifestBytes.ToArray();
        if (FixedNpcDisplayBytes.Sha(snapshot) != trustedIdentity.ManifestSha256) throw Bad("trusted_sha256_mismatch");
        try
        {
            using var document = JsonDocument.Parse(snapshot, new JsonDocumentOptions { MaxDepth = 32 });
            var root = Object(document.RootElement,"schemaVersion","scope","profiles");
            if (Text(root,"schemaVersion",80) != SchemaVersion || Text(root,"scope",80) != "SelectedBodyOnlyOffline") throw Bad("schema_or_scope");
            var profiles = Array(root,"profiles",1,FixedNpcDisplayPlanner.MaximumDescriptors);
            var ids = new HashSet<string>(StringComparer.Ordinal); ReviewedSelectedBodyProfile? selected = null;
            foreach (var element in profiles)
            {
                var profile = ReadProfile(element,trustedIdentity.ManifestSha256);
                if (!ids.Add(profile.Id)) throw Bad("duplicate_profile");
                if (profile.Id == trustedIdentity.ProfileId) selected = profile;
            }
            return selected ?? throw Bad("profile_not_found");
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or ArgumentException or OverflowException)
        { throw Bad("structure"); }
    }
    private static ReviewedSelectedBodyProfile ReadProfile(JsonElement value,string manifestSha)
    {
        var root = Object(value,"id","sourceCompleteness","sourcePins","descriptors","mappings");
        string id = NewPolicy(root,"id");
        var limits = Object(root.GetProperty("sourceCompleteness"),"originalWorldDbReverified","fullPrefabAnimationCollectionComplete","historicalAttachmentsKnown");
        foreach (var item in limits.EnumerateObject()) if (item.Value.ValueKind != JsonValueKind.False) throw Bad("unsupported_completeness_claim");
        var pins = new List<FixedNpcSourceWitnessPin>(); var byKey = new Dictionary<string,FixedNpcSourceWitnessPin>(StringComparer.Ordinal);
        var origins = new HashSet<string>(StringComparer.Ordinal); long total = 0;
        foreach (var item in Array(root,"sourcePins",1,MaximumSourceFiles))
        {
            var p = Object(item,"key","repository","commit","path","byteCount","gitBlob","sha256");
            string key = Relative(Text(p,"key",512)), path = Relative(Text(p,"path",512)), repo = Text(p,"repository",160);
            if (repo.Split('/').Length != 2 || repo.Split('/').Any(x => x.Length == 0 || x is "." or "..") || repo.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '/' or '_' or '-' or '.'))) throw Bad("source_repository");
            string commit = Hash(p,"commit",40), gitBlob = Hash(p,"gitBlob",40), sha = Hash(p,"sha256",64);
            int bytes = Integer(p,"byteCount",1,FixedNpcDisplayPlanner.MaximumFileBytes);
            if ((total += bytes) > FixedNpcDisplayPlanner.MaximumResourceBytes) throw Bad("source_aggregate_budget");
            var pin = new FixedNpcSourceWitnessPin(key,repo,commit,path,bytes,gitBlob,sha);
            if (!byKey.TryAdd(key,pin) || !origins.Add(repo+"@"+commit+":"+path)) throw Bad("duplicate_source_pin");
            pins.Add(pin);
        }
        var visuals = new List<FixedNpcVisualEvidence>(); var descriptorIds = new HashSet<string>(StringComparer.Ordinal);
        var resources = new Dictionary<string,FixedNpcSourceWitnessPin>(StringComparer.Ordinal);
        foreach (var item in Array(root,"descriptors",1,FixedNpcDisplayPlanner.MaximumDescriptors))
        {
            var d = Object(item,"id","prototypeId","modelId","resourceName","scene","meshCount","materialCount","skinCount","animations","attachmentPolicy","bodyFiles");
            string descriptor = NewPolicy(d,"id"), resource = Text(d,"resourceName",160), scene = Resource(Text(d,"scene",263));
            if (!descriptorIds.Add(descriptor)) throw Bad("duplicate_descriptor");
            uint prototype = PositiveUInt(d,"prototypeId"), model = PositiveUInt(d,"modelId");
            var attachment = Object(d.GetProperty("attachmentPolicy"),"id","mode");
            string attachmentId = NewPolicy(attachment,"id");
            if (Text(attachment,"mode",80) != "ExplicitNewNone") throw Bad("unsupported_attachment_policy");
            var animationNames = Array(d,"animations",1,32).Select(x => ValueText(x,160)).ToArray();
            if (animationNames.Distinct(StringComparer.Ordinal).Count() != animationNames.Length || !animationNames.Contains("idle",StringComparer.Ordinal)) throw Bad("animation_set");
            var body = new List<FixedNpcResourcePin>(); var localPaths = new HashSet<string>(StringComparer.Ordinal);
            foreach (var file in Array(d,"bodyFiles",3,32))
            {
                var f = Object(file,"path","sourceKey"); string path = Resource(Text(f,"path",263)), key = Relative(Text(f,"sourceKey",512));
                if (!localPaths.Add(path)) throw Bad("duplicate_body_path");
                if (!byKey.TryGetValue(key,out var pin)) throw Bad("unknown_body_source");
                if (resources.TryGetValue(path,out var prior) && prior != pin) throw Bad("ambiguous_body_source");
                resources[path] = pin; body.Add(new(path,pin.GitBlob,pin.ByteCount));
            }
            if (!localPaths.Contains(scene)) throw Bad("scene_not_pinned");
            visuals.Add(new(descriptor,prototype,model,resource,scene,Integer(d,"meshCount",1,32),Integer(d,"materialCount",1,32),
                Integer(d,"skinCount",1,32),body.ToArray(),animationNames,[],attachmentPolicyId:attachmentId));
        }
        var mappings = new List<FixedNpcVisualMapping>(); var mappedOrigins = new HashSet<string>(StringComparer.Ordinal);
        foreach (var item in Array(root,"mappings",1,FixedNpcDisplayPlanner.MaximumInstances))
        {
            var m = Object(item,"originIdentitySha256","sourceTemplateIdentitySha256","descriptorId","policyId","rationale","placement");
            string origin = Hash(m,"originIdentitySha256",64), template = Hash(m,"sourceTemplateIdentitySha256",64), descriptor = Text(m,"descriptorId",160);
            if (!mappedOrigins.Add(origin)) throw Bad("duplicate_origin_mapping");
            if (!descriptorIds.Contains(descriptor)) throw Bad("unknown_mapping_descriptor");
            var p = Object(m.GetProperty("placement"),"policyId","rationale","x","y","z","headingDegrees","modelScale");
            var placement = new NewFixedNpcPlacement(NewPolicy(p,"policyId"),Text(p,"rationale",1024),
                Number(p,"x",-1000000,1000000),Number(p,"y",-1000000,1000000),Number(p,"z",-1000000,1000000),
                Number(p,"headingDegrees",0,360,upperExclusive:true),Number(p,"modelScale",0,100,lowerExclusive:true));
            mappings.Add(new(origin,template,descriptor,NewPolicy(m,"policyId"),Text(m,"rationale",1024),placement));
        }
        return new(id,manifestSha,pins.ToArray(),visuals.ToArray(),mappings.ToArray(),resources);
    }
    private static JsonElement Object(JsonElement value, params string[] keys)
    {
        if (value.ValueKind != JsonValueKind.Object) throw Bad("object_required");
        var allowed = keys.ToHashSet(StringComparer.Ordinal); var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var p in value.EnumerateObject()) if (!allowed.Contains(p.Name) || !seen.Add(p.Name)) throw Bad("unknown_or_duplicate_property");
        if (!seen.SetEquals(allowed)) throw Bad("missing_property");
        return value;
    }
    private static JsonElement[] Array(JsonElement value,string name,int minimum,int maximum)
    {
        var array = value.GetProperty(name);
        if (array.ValueKind != JsonValueKind.Array || array.GetArrayLength() < minimum || array.GetArrayLength() > maximum) throw Bad("collection_budget:"+name);
        return array.EnumerateArray().ToArray();
    }
    private static string ValueText(JsonElement value,int maximum)
    {
        if (value.ValueKind != JsonValueKind.String) throw Bad("string_required");
        string text = value.GetString()!;
        if (!FixedNpcDisplayPlanner.ValidText(text,maximum)) throw Bad("text_budget_or_encoding");
        return text;
    }
    private static string Text(JsonElement value,string name,int maximum) => ValueText(value.GetProperty(name),maximum);
    private static string NewPolicy(JsonElement value,string name)
    {
        string text=Text(value,name,160); if (!text.StartsWith("NEW-",StringComparison.Ordinal)) throw Bad("explicit_new_policy_required"); return text;
    }
    private static string Hash(JsonElement value,string name,int length)
    {
        string text=Text(value,name,length); if (!FixedNpcDisplayBytes.IsHash(text,length)) throw Bad("hash_format"); return text;
    }
    private static string Relative(string path)
    {
        if (path[0]=='/' || path.Any(c=>c is '\\' or ':' or '%' or '?' or '#') || path.Split('/').Any(x=>x.Length==0 || x is "." or "..")) throw Bad("source_relative_path");
        return path;
    }
    private static string Resource(string path) { FixedNpcDisplayPlanner.ResourcePath(path); return path; }
    private static int Integer(JsonElement value,string name,int minimum,int maximum)
    {
        int n=value.GetProperty(name).GetInt32(); if(n<minimum || n>maximum) throw Bad("integer_bounds:"+name); return n;
    }
    private static uint PositiveUInt(JsonElement value,string name)
    {
        uint n=value.GetProperty(name).GetUInt32(); if(n==0) throw Bad("positive_id:"+name); return n;
    }
    private static double Number(JsonElement value,string name,double minimum,double maximum,bool lowerExclusive=false,bool upperExclusive=false)
    {
        double n=value.GetProperty(name).GetDouble();
        if(!double.IsFinite(n) || n<minimum || n>maximum || (lowerExclusive && n==minimum) || (upperExclusive && n==maximum)) throw Bad("number_bounds:"+name);
        return n;
    }
    private static InvalidDataException Bad(string code) => FixedNpcDisplayPlanner.Bad("manifest_"+code);
}

internal sealed class VerifiedSelectedBodyEvidence
{
    internal ReviewedSelectedBodyProfile Profile { get; }
    internal string IdentitySha256 { get; }
    private VerifiedSelectedBodyEvidence(ReviewedSelectedBodyProfile profile)
    {
        Profile=profile;
        IdentitySha256=FixedNpcDisplayBytes.Sha(JsonSerializer.SerializeToUtf8Bytes(new {
            profile.Id,profile.ManifestSha256,profile.SourcePins,profile.ConfiguredMappings,
            OriginalWorldDbReverified=false,FullPrefabAnimationCollectionComplete=false,Visuals=profile.Descriptors }));
    }
    internal static VerifiedSelectedBodyEvidence Verify(ReviewedSelectedBodyProfile profile,IReadOnlyDictionary<string,byte[]> sourceFiles)
    {
        ArgumentNullException.ThrowIfNull(profile); ArgumentNullException.ThrowIfNull(sourceFiles);
        if(sourceFiles.Count!=profile.SourcePins.Count) throw FixedNpcDisplayPlanner.Bad("real_source_file_set");
        var expected=profile.SourcePins.ToDictionary(x=>x.Key,StringComparer.Ordinal); var seen=new HashSet<string>(StringComparer.Ordinal);
        long total=0;int count=0;
        foreach(var(key,input) in sourceFiles)
        {
            if(++count>profile.SourcePins.Count || !expected.TryGetValue(key,out var pin) || !seen.Add(key)) throw FixedNpcDisplayPlanner.Bad("real_source_file_set");
            if(input is null || input.Length!=pin.ByteCount || input.Length>FixedNpcDisplayPlanner.MaximumFileBytes || (total+=input.Length)>FixedNpcDisplayPlanner.MaximumResourceBytes)
                throw FixedNpcDisplayPlanner.Bad("real_source_byte_budget:"+key);
            byte[] snapshot=input.ToArray();
            if(FixedNpcDisplayBytes.Sha(snapshot)!=pin.Sha256 || FixedNpcDisplayBytes.GitBlob(snapshot)!=pin.GitBlob) throw FixedNpcDisplayPlanner.Bad("real_source_pin_mismatch:"+key);
        }
        if(seen.Count!=expected.Count) throw FixedNpcDisplayPlanner.Bad("real_source_file_set");
        return new(profile);
    }
}
