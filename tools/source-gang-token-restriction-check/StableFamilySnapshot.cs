using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;

// Compiled unchanged against the pre-change Host and the candidate Host.
// Every old ten-family raw, typed, numeric and serialized query output is covered.
internal static class StableFamilySnapshot
{
    internal static (int Rows,string Sha256) Read(SourceItemConfiguration config)
    {
        string[] families=["settings/item/weapon.txt","settings/item/cloth.txt","settings/item/cap.txt",
            "settings/item/shoe.txt","settings/item/ring.txt","settings/item/horse.txt","settings/item/ornament.txt",
            "settings/item/armory.txt","settings/item/book.txt","settings/item/left_pearl.txt"];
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
        return (rows,Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }
}
