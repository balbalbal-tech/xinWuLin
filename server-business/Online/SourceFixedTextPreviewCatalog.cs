using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Jianxia2.Shared.SourceWorld;
namespace Jianxia2.BusinessHost;

public sealed record SourceFixedTextPreviewFile(string Path,string Sha256);
public sealed record SourceFixedTextPreviewBinding(string OriginIdentitySha256,string ScriptVirtualPath,SourceFixedTextPreviewFile Script,string BodySha256);
public sealed record SourceFixedTextPreviewConfiguration(int Version,string SourceRevisionSha1,string Profile,SourceFixedTextPreviewBinding[] Bindings);
public sealed record SourceFixedTextPreviewBlocked(string OriginIdentitySha256,string Reason);

/// <summary>NEW literal text preview. No Lua, original Talk state, callback, task or transaction authority.</summary>
public sealed class SourceFixedTextPreviewCatalog
{
    public const string Profile="NEW-fixed-literal-text-preview-v1";
    private const string Revision="5988037fa7f800370581c30c23d3b12a37655a9c";
    private readonly Dictionary<string,string> bodies;
    private readonly SourceFixedTextPreviewCapability[] capabilities;
    public SourceFixedTextPreviewIdentity Identity {get;}
    public IReadOnlyList<SourceFixedTextPreviewBlocked> Blocked {get;}
    public SourceFixedTextPreviewPublicContract PublicContract=>new(Identity,capabilities.ToArray());
    public string Body(string origin)=>bodies.TryGetValue(origin,out var text)?text:throw Bad("origin_not_admitted");
    private SourceFixedTextPreviewCatalog(SourceFixedTextPreviewIdentity identity,SourceFixedTextPreviewCapability[] caps,Dictionary<string,string> values,List<SourceFixedTextPreviewBlocked> blocked)
    {Identity=identity;capabilities=caps;bodies=values;Blocked=blocked.AsReadOnly();}
    public static SourceFixedTextPreviewCatalog Compile(SourceFixedTextPreviewConfiguration config,SourceFixedPopulationPlan population,SourceFixedPublicContract fixedContract)
    {
        if(config is null||population is null||fixedContract is null||config.Version!=1||config.Profile!=Profile||config.SourceRevisionSha1!=Revision||
            config.Bindings is null||config.Bindings.Length is <1 or >SourceFixedTextPreviewWire.MaximumCapabilities)throw Bad("configuration");
        SourceFixedWire.ValidatePublicContract(fixedContract);
        if(fixedContract.Identity.FixedPlanSha256!=population.IdentitySha256||fixedContract.Identity.SourceInventorySha256!=population.SourceInventorySha256||
            fixedContract.Identity.VisualCatalogSha256!=population.VisualCatalogSha256||fixedContract.Identity.InitializationPolicySha256!=population.InitializationPolicy?.IdentitySha256||
            fixedContract.Identity.ProjectionSha256!=population.ProjectionSha256||fixedContract.Identity.NavigationSha256!=population.NavigationSha256)throw Bad("fixed_contract_population");
        var bound=new HashSet<string>(StringComparer.Ordinal);var values=new Dictionary<string,string>(StringComparer.Ordinal);
        var caps=new List<SourceFixedTextPreviewCapability>();var blocked=new List<SourceFixedTextPreviewBlocked>();
        var evidence=new List<(string Origin,string Path,string Script,string Body,bool Ready,string Blocker)>();
        foreach(var binding in config.Bindings)
        {
            if(binding is null)throw Bad("binding");Hash(binding.OriginIdentitySha256);Hash(binding.BodySha256);
            if(!bound.Add(binding.OriginIdentitySha256))throw Bad("duplicate_origin");
            var source=population.Entries.SingleOrDefault(e=>e.Plan?.OriginIdentitySha256==binding.OriginIdentitySha256);
            if(source?.Plan is not {} plan)throw Bad("origin_missing");
            if(plan.Template.Map.RevisionSha1!=Revision||plan.Template.Map.IdentitySha256!=fixedContract.Identity.SourceInventorySha256)throw Bad("source_identity");
            string path=ScriptPath(plan.ScriptRawHex);if(path!=binding.ScriptVirtualPath)throw Bad("record_script_path");
            byte[] raw=Read(binding.Script);string body=LiteralText(raw);string bodySha=Sha(Encoding.UTF8.GetBytes(body));
            if(bodySha!=binding.BodySha256)throw Bad("body_hash");
            evidence.Add((binding.OriginIdentitySha256,path,Sha(raw),bodySha,source.Preallocation is not null,source.Blocker));
            if(source.Preallocation is null){blocked.Add(new(binding.OriginIdentitySha256,source.Blocker));continue;}
            values.Add(binding.OriginIdentitySha256,body);caps.Add(new(binding.OriginIdentitySha256,Sha(raw),bodySha));
        }
        string digest=SourceWorldPlanningIdentity.Digest(w=>{w.Write(Profile);w.Write(Revision);w.Write(fixedContract.Identity.FixedPlanSha256);
            foreach(var row in evidence.OrderBy(x=>x.Origin,StringComparer.Ordinal)){w.Write(row.Origin);w.Write(row.Path);w.Write(row.Script);w.Write(row.Body);w.Write(row.Ready);w.Write(row.Blocker);}});
        var result=new SourceFixedTextPreviewCatalog(new(1,SourceFixedTextPreviewWire.Profile,fixedContract.Identity,digest),caps.OrderBy(c=>c.OriginIdentitySha256,StringComparer.Ordinal).ToArray(),values,blocked);
        SourceFixedTextPreviewWire.Validate(result.PublicContract);return result;
    }
    private static readonly Encoding Gbk=CreateEncoding();
    private static Encoding CreateEncoding(){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);}
    internal static string LiteralText(byte[] raw)
    {
        if(raw is null||raw.Length is <1 or >65536)throw Bad("source_bytes");
        string text;try{text=Gbk.GetString(raw);}catch(DecoderFallbackException){throw Bad("source_encoding");}
        // Entire main, exactly one literal Talk(1,"",body). No escapes, comments, Includes, return, expressions or other calls.
        var match=Regex.Match(text,"\\A[ \\t\\r\\n]*function[ \\t]+main[ \\t]*\\([ \\t]*\\)[ \\t\\r\\n]+Talk[ \\t]*\\([ \\t]*1[ \\t]*,[ \\t]*\"\"[ \\t]*,[ \\t]*\"(?<body>[^\"\\\\\\r\\n\\0]*)\"[ \\t]*\\)[ \\t]*;?[ \\t\\r\\n]+end[ \\t]*;?[ \\t\\r\\n]*\\z",RegexOptions.CultureInvariant|RegexOptions.NonBacktracking);
        if(!match.Success)throw Bad("unsupported_script_shape");string body=match.Groups["body"].Value;
        if(string.IsNullOrWhiteSpace(body)||body.Any(char.IsControl)||Gbk.GetByteCount(body)>2046||Encoding.UTF8.GetByteCount(body)>SourceFixedTextPreviewWire.MaximumBodyUtf8Bytes)throw Bad("body_domain");
        return body;
    }
    private static byte[] Read(SourceFixedTextPreviewFile file)
    {
        if(file is null||!Path.IsPathFullyQualified(file.Path))throw Bad("absolute_file_required");Hash(file.Sha256);
        using var input=File.OpenRead(file.Path);if(input.Length is <1 or >65536)throw Bad("source_bytes");
        var bytes=new byte[checked((int)input.Length)];input.ReadExactly(bytes);if(input.ReadByte()!=-1||Sha(bytes)!=file.Sha256)throw Bad("source_hash");return bytes;
    }
    private static string ScriptPath(string hex)
    {
        byte[] bytes=Convert.FromHexString(hex);int zero=Array.IndexOf(bytes,(byte)0);
        if(zero>=0){if(bytes.AsSpan(zero).IndexOfAnyExcept((byte)0)>=0)throw Bad("script_hidden_suffix");bytes=bytes[..zero];}
        string path=Gbk.GetString(bytes);
        if(!path.StartsWith(@"\script\",StringComparison.Ordinal)||path.Contains('/')||path.Contains(':')||path.Any(char.IsControl)||path.Split('\\').Skip(1).Any(s=>s.Length==0||s is "." or ".."))throw Bad("script_path");return path;
    }
    private static void Hash(string value){if(value is not{Length:64}||value.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("hash");}
    private static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Bad(string code)=>new("fixed_text_preview_"+code);
}
