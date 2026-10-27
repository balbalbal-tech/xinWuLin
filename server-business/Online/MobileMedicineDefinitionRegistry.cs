using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

// This deployment-owned index is an integrity/configuration boundary, not an inventory permission.
internal static class MobileMedicineDefinitionRegistry
{
    private sealed record Entry(string Sha256,string File,string Kind);
    private sealed record Index(int Version,string ActiveSourceSha256,Entry[] Sources);
    private static readonly JsonSerializerOptions Json=new(){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow};
    internal static string DirectoryPath=>Path.Combine(AppContext.BaseDirectory,"MobileMedicine","Resources");
    private static Index ReadIndex()
    {
        var path=Path.Combine(DirectoryPath,"execution-profiles.v2.json");
        var bytes=MedicineConfigurationBytes.Read(path,65536,"medicine_execution_index_length");
        var index=JsonSerializer.Deserialize<Index>(MedicineConfigurationJson.RequireUniqueProperties(bytes,"medicine_execution_duplicate_field"),Json)??throw new InvalidDataException("medicine_execution_index");
        if(index.Version!=2||index.Sources is not{Length:>=1 and<=64}||index.Sources.Any(x=>x is null||!MobileRootMedicineContract.Hash(x.Sha256)||x.Sha256!=x.Sha256.ToLowerInvariant()||
            x.Kind is not("GS" or "NEW")||string.IsNullOrEmpty(x.File)||Path.GetFileName(x.File)!=x.File||!x.File.EndsWith(".txt",StringComparison.Ordinal)||
            x.Kind=="GS"&&x.Sha256!=MobileMedicineSource.Sha256)||index.Sources.Select(x=>x.Sha256).Distinct().Count()!=index.Sources.Length||
            !index.Sources.Any(x=>x.Sha256==index.ActiveSourceSha256))throw new InvalidDataException("medicine_execution_index_shape");
        return index;
    }
    internal static MobileMedicineExecution[] Active(){var i=ReadIndex();return new[]{Read(i,i.ActiveSourceSha256,42),Read(i,i.ActiveSourceSha256,45)};}
    internal static MobileMedicineExecution For(long instance)=>Active().Single(d=>d.Particular==(MobileRootMedicineContract.IsHp(instance)?42:45));
    internal static void VerifyArchived(MobileMedicineExecution d)
    {
        if(!MobileRootMedicineV2Contract.Valid(d)||Read(ReadIndex(),d.SourceSha256,d.Particular)!=d)throw new InvalidDataException("medicine_execution_archive_mismatch");
    }
    private static MobileMedicineExecution Read(Index index,string sha,int particular)
    {
        var entry=index.Sources.SingleOrDefault(x=>x.Sha256==sha)??throw new InvalidDataException("medicine_execution_archive_missing");
        string path=Path.Combine(DirectoryPath,entry.File);
        var bytes=MedicineConfigurationBytes.Read(path,1048576,"medicine_execution_source_length");var catalog=MobileImmediateMedicineCatalog.ParseVerified(bytes,sha);
        var def=catalog.Require(1,0,particular,particular==42?ImmediateMedicineEffect.LifePercent:ImmediateMedicineEffect.ManaPercent);
        // Canonical semantic row bytes preserve existing GBK row receipts across LF/CRLF/BOM.
        // The archive SHA is a deployment ID, not an attestation of the raw source file.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var rows=ResourceAssetBytes.Text(bytes,enc).Split('\n').Where(x=>x.Length>0).ToArray();
        var original=MedicineConfigurationBytes.Read(Path.Combine(DirectoryPath,"usable.txt"),1048576,"medicine_legacy_source_size");
        var originalRows=ResourceAssetBytes.Text(original,enc).Split('\n');
        if(rows.Length!=481||rows.Any(x=>x.Split('\t').Length!=30)||rows[0]!=originalRows[0])throw new InvalidDataException("medicine_complete_source_shape");
        var row=enc.GetBytes(rows.Single(raw=>{var c=raw.Split('\t');return c[1]=="1"&&c[2]=="0"&&c[3]==particular.ToString(System.Globalization.CultureInfo.InvariantCulture);}));
        var d=new MobileMedicineExecution(1,0,particular,particular==42?"life_percent":"mana_percent",def.Percent,MobileRootMedicineV2Contract.Formula,entry.Kind,sha,
            Convert.ToHexString(SHA256.HashData(row)).ToLowerInvariant(),105,110,"");
        return d with{DefinitionSha256=MobileRootMedicineV2Contract.Digest(d)};
    }
}
