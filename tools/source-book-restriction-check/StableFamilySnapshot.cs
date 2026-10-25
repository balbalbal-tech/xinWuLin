using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;

// Also compiled unchanged into an isolated friend probe against the pre-book
// Host assembly. Only immutable source configuration and its evidence are read.
internal static class StableFamilySnapshot
{
    internal static (int Rows,string Sha256) Read(SourceItemConfiguration config)
    {
        string[] families=["settings/item/weapon.txt","settings/item/cloth.txt","settings/item/cap.txt",
            "settings/item/shoe.txt","settings/item/ring.txt","settings/item/horse.txt","settings/item/ornament.txt","settings/item/armory.txt"];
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
                var e=view.Equipment??throw new InvalidDataException("stable_family_missing_evidence");
                string text=JsonSerializer.Serialize(new {path,line,key,sourceSha=view.Source.SourceSha256,sourceBlob=view.Source.GitBlob,
                    view.Source.RawRowSha256,rawConfiguration=view.Source.RawConfiguration,
                    completeness=view.Completeness.ToString(),ordinal=(int)view.Completeness,
                    serializedQuery=JsonSerializer.Serialize(view),
                    e.RawSex,e.RawBody,e.RawRoute,e.NativeSex,e.NativeBody,e.NativeRoute,
                    numeric=e.NumericEvidence.Select(n=>new {n.RawText,kind=n.Kind.ToString(),n.Value}).ToArray()});
                hash.AppendData(Encoding.UTF8.GetBytes(text+"\n"));rows++;
            }
        }
        return (rows,Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant());
    }
}
