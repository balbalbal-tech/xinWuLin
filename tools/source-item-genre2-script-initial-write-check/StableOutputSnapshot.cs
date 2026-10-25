using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.SourceItems;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.SourceEvidence;

// Compiled unchanged against the pre-change Host and the candidate Host.
// Every old eleven-family raw, typed, numeric and serialized query output is covered.
internal static class StableOutputSnapshot
{
    internal sealed record Snapshot(int RestrictionRows, string RestrictionSha256, int DeclarationRows, string DeclarationSha256, int PreludeRows, string PreludeSha256, int BaseScalarRows, string BaseScalarSha256, int ConsumableSelections, int StaticProfiles, int NewNoStateProfiles, string ConsumableSelectionSha256, string ConsumableOutputSha256, int UsableRows, string UsableSha256);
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
        string preludeHash=Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        var scalars=SourceNativeItemBaseScalarInitialWriteConfiguration.Current;
        foreach(var row in scalars.Rows) hash.AppendData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(row)+"\n"));
        string scalarHash=Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        var usable=SourceNativeItemUsableInitialWriteConfiguration.Current;
        foreach(var row in usable.Rows) hash.AppendData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(row)+"\n"));
        string usableHash=Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
        var selection=ConfiguredConsumableCatalog.Registry;
        var source=GsFullItemCatalog.LoadCanonical(ConfiguredCombatTestItemCatalog.Embedded("ConfiguredEquipment.SourceTables"),
            ConfiguredCombatTestItemCatalog.CanonicalSourceManifestSha256,config.Document,SourceItemConfiguration.TrustedRawSha256);
        var actual=ConfiguredConsumableCatalog.VerifySources(selection,source);
        if(actual.Count!=5||!actual.SequenceEqual(selection.Definitions))throw new InvalidDataException("five_consumer_definition_parity");
        hash.AppendData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new{selection,actual})));
        return new(rows,restrictions,declarations.Rows.Count,native,prelude.Rows.Count,preludeHash,
            scalars.Rows.Count,scalarHash,actual.Count,selection.Entries.Count(e=>e.Profile==ConfiguredConsumableCatalog.Profile),
            selection.Entries.Count(e=>e.Profile==ConfiguredConsumableCatalog.NoStateProfile),selection.Identity,
            Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant(),usable.Rows.Count,usableHash);
    }
}
