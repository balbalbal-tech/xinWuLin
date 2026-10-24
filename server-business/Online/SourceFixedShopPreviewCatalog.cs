using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed record SourceFixedShopPreviewFile(string Path,string Sha256);
public sealed record SourceFixedShopPreviewBinding(string OriginIdentitySha256,string ScriptVirtualPath,
    SourceFixedShopPreviewFile Script,int SaleArgument);
public sealed record SourceFixedShopPreviewConfiguration(int Version,string SourceRevisionSha1,string NativeSemantics,
    SourceFixedShopPreviewFile BuySell,SourceFixedShopPreviewFile Goods,SourceFixedShopPreviewBinding[] Bindings);
public sealed record SourceFixedShopPreviewBlocked(string OriginIdentitySha256,string Reason);

/// <summary>Immutable source-only offers. No allocation, Lua, transaction or live target authority.</summary>
public sealed class SourceFixedShopPreviewCatalog
{
    public const string Semantics="GS-ecc28850-static-sale-index-v1";
    public const string TerminalReturnSemantics="GS-ecc28850-static-sale-terminal-return-v2";
    private const string BuySellSha="73d8b0c48bccb5b234cd17662d1b84452055e29e61c159e862cf982780a32bee";
    private const string GoodsSha="b368949e7c9bbfacaea258cc0ee4f74e9c11e5fe7130548892f29516d4535a56";
    private const string Revision="5988037fa7f800370581c30c23d3b12a37655a9c";
    private readonly Dictionary<string,SourceFixedShopPreviewOffer[]> offers;
    private readonly SourceFixedShopPreviewCapability[] capabilities;
    public SourceFixedShopPreviewIdentity Identity {get;}
    public IReadOnlyList<SourceFixedShopPreviewBlocked> Blocked {get;}
    public SourceFixedShopPreviewPublicContract PublicContract=>new(Identity,capabilities.ToArray());
    public SourceFixedShopPreviewOffer[] Offers(string origin)=>offers.TryGetValue(origin,out var value)?value.ToArray():throw Bad("origin_not_admitted");
    public SourceFixedShopPreviewCapability? Capability(string origin)=>capabilities.SingleOrDefault(c=>c.OriginIdentitySha256==origin);
    private SourceFixedShopPreviewCatalog(SourceFixedShopPreviewIdentity identity,SourceFixedShopPreviewCapability[] caps,
        Dictionary<string,SourceFixedShopPreviewOffer[]> values,List<SourceFixedShopPreviewBlocked> blocked)
    {Identity=identity;capabilities=caps;offers=values;Blocked=blocked.AsReadOnly();}

    public static SourceFixedShopPreviewCatalog Compile(SourceFixedShopPreviewConfiguration config,
        SourceFixedPopulationPlan population,SourceFixedPublicContract fixedContract)
    {
        if(config is null||population is null||fixedContract is null||config.SourceRevisionSha1!=Revision||
            !((config.Version==1&&config.NativeSemantics==Semantics)||(config.Version==2&&config.NativeSemantics==TerminalReturnSemantics))||config.Bindings is null||config.Bindings.Length>SourceFixedShopPreviewWire.MaximumCapabilities)
            throw Bad("configuration");
        SourceFixedWire.ValidatePublicContract(fixedContract);
        if(fixedContract.Identity.FixedPlanSha256!=population.IdentitySha256||
            fixedContract.Identity.SourceInventorySha256!=population.SourceInventorySha256||
            fixedContract.Identity.VisualCatalogSha256!=population.VisualCatalogSha256||
            fixedContract.Identity.InitializationPolicySha256!=population.InitializationPolicy?.IdentitySha256||
            fixedContract.Identity.ProjectionSha256!=population.ProjectionSha256||
            fixedContract.Identity.NavigationSha256!=population.NavigationSha256)throw Bad("fixed_contract_population");
        // This audited semantics profile covers these exact source tables, across all Sale rows.
        // A new binary/table revision needs its own reviewed profile, not a map/NPC special case.
        byte[] buy=Read(config.BuySell,BuySellSha,1024*1024),goods=Read(config.Goods,GoodsSha,1024*1024);
        var buyRows=Rows(buy);var goodsRows=Rows(goods);
        var bound=new HashSet<string>(StringComparer.Ordinal);var values=new Dictionary<string,SourceFixedShopPreviewOffer[]>(StringComparer.Ordinal);
        var caps=new List<SourceFixedShopPreviewCapability>();var blocked=new List<SourceFixedShopPreviewBlocked>();
        var sourceEvidence=new List<(string Origin,string Script,string Stock)>();
        foreach(var binding in config.Bindings)
        {
            if(binding is null)throw Bad("binding");Hash(binding.OriginIdentitySha256);
            if(!bound.Add(binding.OriginIdentitySha256))throw Bad("duplicate_origin");
            var source=population.Entries.SingleOrDefault(e=>e.Plan?.OriginIdentitySha256==binding.OriginIdentitySha256);
            if(source?.Plan is not {} plan)throw Bad("origin_missing");
            if(plan.Template.Map.RevisionSha1!=Revision||plan.Template.Map.IdentitySha256!=fixedContract.Identity.SourceInventorySha256)
                throw Bad("source_identity");
            string scriptPath=ScriptPath(plan.ScriptRawHex);
            if(scriptPath!=binding.ScriptVirtualPath)throw Bad("record_script_path");
            byte[] script=Read(binding.Script,null,65536);
            int actualSale=config.Version==1?LiteralSale(script):LiteralSaleV2(script);
            if(binding.SaleArgument!=actualSale||actualSale<1||actualSale>=buyRows.Length)throw Bad("sale_argument");
            byte[] stockRow=buyRows[actualSale];var cells=Cells(stockRow);if(cells.Length!=200)throw Bad("stock_width");
            var selected=new List<SourceFixedShopPreviewOffer>();
            for(int slot=0;slot<cells.Length;slot++)
            {
                if(cells[slot].Length==0)continue; // audited empty getter default -1
                int reference=Integer(cells[slot]);
                if(reference==-1)continue;
                if(reference<=0||reference>=goodsRows.Length)throw Bad("goods_reference_unsupported");
                byte[] row=goodsRows[reference];var fields=Cells(row);if(fields.Length!=11)throw Bad("goods_width");
                int quantity=fields[6].Length==0?1:Integer(fields[6]);
                selected.Add(new(slot,reference,Sha(row),Integer(fields[0]),Integer(fields[1]),Integer(fields[2]),Integer(fields[3]),
                    fields[4].Length==0?null:Integer(fields[4]),quantity,fields[6].Length==0,fields[10],null,null));
            }
            string stock=SourceWorldPlanningIdentity.Digest(w=>{w.Write(config.NativeSemantics);w.Write(BuySellSha);w.Write(GoodsSha);w.Write(actualSale);
                w.Write(Sha(stockRow));w.Write(selected.Count);foreach(var item in selected){w.Write(item.SourceSlot);w.Write(item.GoodsReference);w.Write(item.GoodsRowSha256);}});
            sourceEvidence.Add((binding.OriginIdentitySha256,Sha(script),stock));
            if(source.Preallocation is null){blocked.Add(new(binding.OriginIdentitySha256,source.Blocker));continue;}
            if(!fixedContract.Templates.Any(t=>t.FixedTemplateIdentitySha256==plan.Template.IdentitySha256))throw Bad("fixed_template_contract");
            caps.Add(new(binding.OriginIdentitySha256,Sha(script),stock,actualSale));values.Add(binding.OriginIdentitySha256,selected.ToArray());
        }
        string digest=SourceWorldPlanningIdentity.Digest(w=>{
            w.Write(SourceFixedShopPreviewWire.Profile);w.Write(Revision);w.Write(config.NativeSemantics);w.Write(BuySellSha);w.Write(GoodsSha);
            w.Write(fixedContract.Identity.FixedPlanSha256);w.Write(sourceEvidence.Count);
            foreach(var item in sourceEvidence.OrderBy(e=>e.Origin,StringComparer.Ordinal)){w.Write(item.Origin);w.Write(item.Script);w.Write(item.Stock);}
            w.Write(caps.Count);foreach(var cap in caps.OrderBy(c=>c.OriginIdentitySha256,StringComparer.Ordinal))w.Write(cap.OriginIdentitySha256);
            w.Write(blocked.Count);foreach(var b in blocked.OrderBy(b=>b.OriginIdentitySha256,StringComparer.Ordinal)){w.Write(b.OriginIdentitySha256);w.Write(b.Reason);}
        });
        var identity=new SourceFixedShopPreviewIdentity(1,SourceFixedShopPreviewWire.Profile,fixedContract.Identity,digest);
        var result=new SourceFixedShopPreviewCatalog(identity,caps.OrderBy(c=>c.OriginIdentitySha256,StringComparer.Ordinal).ToArray(),values,blocked);
        SourceFixedShopPreviewWire.Validate(result.PublicContract);
        foreach(var all in values.Values)foreach(var item in all)
            if(item.SourceColumn1<0||item.SourceColumn2<0||item.SourceColumn3<0||item.SourceColumn4<0||
                item.SourceLevel is <0||item.SourceQuantityParameter is <1 or >1_000_000||
                item.SourceAnnotation.Length>256||item.SourceAnnotation.Any(char.IsControl))throw Bad("unsupported_offer_fields");
        return result;
    }
    private static byte[] Read(SourceFixedShopPreviewFile file,string? required,int maximum)
    {
        if(file is null||!Path.IsPathFullyQualified(file.Path))throw Bad("absolute_file_required");Hash(file.Sha256);
        if(required is not null&&file.Sha256!=required)throw Bad("audited_source_pin");
        using var stream=File.OpenRead(file.Path);using var output=new MemoryStream();byte[] buffer=new byte[8192];int n;
        while((n=stream.Read(buffer,0,buffer.Length))>0){if(output.Length+n>maximum)throw Bad("source_bytes");output.Write(buffer,0,n);}
        byte[] bytes=output.ToArray();if(Sha(bytes)!=file.Sha256)throw Bad("source_hash");return bytes;
    }
    private static readonly Encoding Gbk=CreateEncoding();
    private static Encoding CreateEncoding(){Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);return Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);}
    private static byte[][] Rows(byte[] bytes)
    {
        // Audited inputs are exact CRLF tables; retain terminators in every row hash.
        var rows=new List<byte[]>();int start=0;
        for(int i=0;i<bytes.Length;i++)if(bytes[i]==10){if(i==0||bytes[i-1]!=13)throw Bad("table_line_endings");rows.Add(bytes.AsSpan(start,i+1-start).ToArray());start=i+1;}
        if(start!=bytes.Length)throw Bad("table_trailing_row");return rows.ToArray();
    }
    private static string[] Cells(byte[] row)=>Gbk.GetString(row.AsSpan(0,row.Length-2)).Split('\t');
    private static int Integer(string value)
    {if(value.Length==0||value.Any(c=>!(c is >= '0' and <= '9'||c=='-'))||!int.TryParse(value,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int n))throw Bad("integer");return n;}
    private static string ScriptPath(string hex)
    {
        byte[] bytes=Convert.FromHexString(hex);int zero=Array.IndexOf(bytes,(byte)0);
        if(zero>=0){if(bytes.AsSpan(zero).IndexOfAnyExcept((byte)0)>=0)throw Bad("script_hidden_suffix");bytes=bytes[..zero];}
        string path=Gbk.GetString(bytes);
        if(!path.StartsWith(@"\script\",StringComparison.Ordinal)||path.Contains('/')||path.Contains(':')||path.Any(char.IsControl)||
            path.Split('\\').Skip(1).Any(s=>s.Length==0||s is "." or ".."))throw Bad("script_path");return path;
    }
    private static int LiteralSale(byte[] bytes)
    {
        string text=Gbk.GetString(bytes);var retained=new StringBuilder();
        // Only line comments are admitted. Long comments/strings and other Lua forms are rejected.
        foreach(string line in text.Replace("\r\n","\n").Replace('\r','\n').Split('\n'))
        {int comment=line.IndexOf("--",StringComparison.Ordinal);if(comment>=0&&line.AsSpan(comment+2).StartsWith("["))throw Bad("unsupported_long_comment");retained.Append(comment<0?line:line[..comment]);retained.Append('\n');}
        var match=Regex.Match(retained.ToString(),@"\A[ \t\r\n\f\v]*function[ \t\r\n\f\v]+main[ \t\r\n\f\v]*\([ \t\r\n\f\v]*\)[ \t\r\n\f\v]*Sale[ \t\r\n\f\v]*\([ \t\r\n\f\v]*([1-9][0-9]*)[ \t\r\n\f\v]*\)[ \t\r\n\f\v]*;?[ \t\r\n\f\v]*end[ \t\r\n\f\v]*;?[ \t\r\n\f\v]*\z",RegexOptions.CultureInvariant|RegexOptions.NonBacktracking,TimeSpan.FromMilliseconds(100));
        if(!match.Success||!int.TryParse(match.Groups[1].Value,NumberStyles.None,CultureInfo.InvariantCulture,out int sale))throw Bad("unsupported_script_shape");return sale;
    }
    private static int LiteralSaleV2(byte[] bytes)
    {
        string text=Gbk.GetString(bytes);var retained=new StringBuilder();
        // Explicit v2 only: optionally one terminal bare return after Sale. Only line comments are admitted. Long comments/strings and other Lua forms are rejected.
        foreach(string line in text.Replace("\r\n","\n").Replace('\r','\n').Split('\n'))
        {int comment=line.IndexOf("--",StringComparison.Ordinal);if(comment>=0&&line.AsSpan(comment+2).StartsWith("["))throw Bad("unsupported_long_comment");retained.Append(comment<0?line:line[..comment]);retained.Append('\n');}
        var match=Regex.Match(retained.ToString(),@"\A[ \t\r\n\f\v]*function[ \t\r\n\f\v]+main[ \t\r\n\f\v]*\([ \t\r\n\f\v]*\)[ \t\r\n\f\v]*Sale[ \t\r\n\f\v]*\([ \t\r\n\f\v]*([1-9][0-9]*)[ \t\r\n\f\v]*\)[ \t\r\n\f\v]*;?[ \t\r\n\f\v]*(?:return(?:[ \t\r\n\f\v]+|[ \t\r\n\f\v]*;[ \t\r\n\f\v]*))?end[ \t\r\n\f\v]*;?[ \t\r\n\f\v]*\z",RegexOptions.CultureInvariant|RegexOptions.NonBacktracking,TimeSpan.FromMilliseconds(100));
        if(!match.Success||!int.TryParse(match.Groups[1].Value,NumberStyles.None,CultureInfo.InvariantCulture,out int sale))throw Bad("unsupported_script_shape");return sale;
    }
    private static void Hash(string value)=>_=SourceWorldPlanningIdentity.Hex(value,64,"preview_sha");
    private static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Bad(string code)=>new("fixed_shop_preview_source_"+code);
}
