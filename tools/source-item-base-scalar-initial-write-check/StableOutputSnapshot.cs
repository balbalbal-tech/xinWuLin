using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;

// Compiled unchanged against the pre-change Host and the candidate Host.
// Every old eleven-family raw, typed, numeric and serialized query output is covered.
internal static class StableOutputSnapshot
{
    internal sealed record Snapshot(int RestrictionRows, string RestrictionSha256, int DeclarationRows, string DeclarationSha256, int PreludeRows, string PreludeSha256);
    internal static Snapshot Read(SourceItemConfiguration config)
    {
        string[] families=["settings/item/weapon.txt","settings/item/cloth.txt","settings/item/cap.txt",
            "settings/item/shoe.txt","settings/item/ring.txt","settings/item/horse.txt","settings/item/ornament.txt",
            "settings/item/armory.txt","settings/item/book.txt","settings/item/left_pearl.txt","settings/item/gang_tokens.txt"];
        using var hash=IncrementalHash.CreateHash(HashAlgorithmName.SHA256);int rows=0;
        foreach(var table in config.Document.GetProperty("tables").EnumerateArray())
        {
            string path=table.GetProperty("sourcePath").GetString()!;
            if(!families.Contains(path,StringComparer.Ordinal))continue;
            foreach(var row in table.GetProperty("rows").EnumerateArray())
            {
                var k=row.GetProperty("sourceKey");if(k.ValueKind==JsonValueKind.Null)continue;
                int line=row.GetProperty("physicalLine").GetInt32();
                var key=new SourceItemKey(k.GetProperty("genre").GetInt32(),k.GetProperty("detail").GetInt32(),k.GetProperty("particular").GetInt32());
                var view=config.Restrictions.FindAll(key).Single(v=>v.Source.SourcePath==path&&v.Source.PhysicalLine==line);
                var e=view.Equipment;var b=view.Book;
                if((e is null)==(b is null))throw new InvalidDataException("stable_family_evidence_domain");
                string text=JsonSerializer.Serialize(new {path,line,key,sourceSha=view.Source.SourceSha256,sourceBlob=view.Source.GitBlob,
                    view.Source.RawRowSha256,rawConfiguration=view.Source.RawConfiguration,
                    completeness=view.Completeness.ToString(),ordinal=(int)view.Completeness,
                    serializedQuery=JsonSerializer.Serialize(view),
                    equipmentNumeric=e?.NumericEvidence.Select(n=>new {n.RawText,kind=n.Kind.ToString(),n.Value}).ToArray(),
                    bookNumeric=b is null?null:new {b.RouteEvidence.RawText,kind=b.RouteEvidence.Kind.ToString(),b.RouteEvidence.Value}});
                hash.AppendData(Encoding.UTF8.GetBytes(text+"\n"));rows++;
            }
        }
        string restrictions=Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        var declarations=SourceNativeItemTemplateKeyConfiguration.Current;
        foreach(var row in declarations.Rows) hash.AppendData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(row)+"\n"));
        string native=Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        var prelude=SourceNativeItemKeyPreludeV2.Read(declarations);
        foreach(var row in prelude.Rows) hash.AppendData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(row)+"\n"));
        return new(rows,restrictions,declarations.Rows.Count,native,prelude.Rows.Count,Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }
}
