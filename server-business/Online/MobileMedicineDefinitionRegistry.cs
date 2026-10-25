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
        if(new FileInfo(path).Length is<1 or>65536)throw new InvalidDataException("medicine_execution_index_length");
        var index=JsonSerializer.Deserialize<Index>(MedicineConfigurationJson.RequireUniqueProperties(File.ReadAllBytes(path),"medicine_execution_duplicate_field"),Json)??throw new InvalidDataException("medicine_execution_index");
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
        string path=Path.Combine(DirectoryPath,entry.File);if(new FileInfo(path).Length is<1 or>1048576)throw new InvalidDataException("medicine_execution_source_length");
        var bytes=File.ReadAllBytes(path);var catalog=MobileImmediateMedicineCatalog.ParseVerified(bytes,sha);
        var def=catalog.Require(1,0,particular,particular==42?ImmediateMedicineEffect.LifePercent:ImmediateMedicineEffect.ManaPercent);
        // Preserve full original bytes and hash the actual full row, not a field projection.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var enc=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var rawRows=new List<byte[]>();int start=0;
        for(int at=0;at<=bytes.Length;at++)if(at==bytes.Length||bytes[at]==10)
        {int length=at-start;if(length>0&&bytes[start+length-1]==13)length--;rawRows.Add(bytes.AsSpan(start,length).ToArray());start=at+1;}
        var original=File.ReadAllBytes(Path.Combine(DirectoryPath,"usable.txt"));
        if(Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant()!=MobileMedicineSource.Sha256)throw new InvalidDataException("medicine_legacy_source_sha");
        int end=Array.IndexOf(original,(byte)10);if(end<0)throw new InvalidDataException("medicine_source_header");
        if(original[end-1]==13)end--;
        if(!rawRows[0].AsSpan().SequenceEqual(original.AsSpan(0,end))||rawRows.Count(x=>x.Length>0)!=481||
            rawRows.Where(x=>x.Length>0).Any(x=>enc.GetString(x).Split('\t').Length!=30))throw new InvalidDataException("medicine_complete_source_shape");
        var row=rawRows.Single(raw=>{var c=enc.GetString(raw).Split('\t');return c.Length==30&&c[1]=="1"&&c[2]=="0"&&c[3]==particular.ToString(System.Globalization.CultureInfo.InvariantCulture);});
        var d=new MobileMedicineExecution(1,0,particular,particular==42?"life_percent":"mana_percent",def.Percent,MobileRootMedicineV2Contract.Formula,entry.Kind,sha,
            Convert.ToHexString(SHA256.HashData(row)).ToLowerInvariant(),105,110,"");
        return d with{DefinitionSha256=MobileRootMedicineV2Contract.Digest(d)};
    }
}
