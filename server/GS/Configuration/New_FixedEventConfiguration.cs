using System.Security.Cryptography;
namespace Recovered.GS.Configuration;

// Finite immutable read owner for C3FB6E's verified plaintext table. This does
// not implement event execution, scripts, reload, or positive-player state.
public sealed class New_FixedEventConfiguration
{
    private readonly int[] _open;
    public int Count => _open.Length;
    public string SourceSha256 { get; }
    private New_FixedEventConfiguration(KTabFile table,string hash)
    {
        int count=table.Recovered_RowCount-1;
        if(count<=0)throw new InvalidDataException("event_configuration_no_data_rows");
        var values=new int[count];
        for(int i=0;i<count;i++)values[i]=table.Recovered_GetInteger(i+2,2,0).Value;
        _open=values;SourceSha256=hash;
    }
    public static New_FixedEventConfiguration LoadFixed(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        byte[] bytes=File.ReadAllBytes(path);
        string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if(bytes.Length!=21671||hash!="4fe7e06bbb6896677fb3b56c91d92fe50d8c0c70028634ce8fc62094bfc30f14")
            throw new InvalidDataException("event_configuration_fixed_source_identity");
        return new(new KTabFile(bytes,Recovered_TableInputForm.ConfirmedPlainBytes),hash);
    }
    // C40514: positional index, not lookup by the first-column ID. Native -1
    // means invalid and the E2E02E Lua wrapper publishes it as zero.
    public int GetOpen(int index)
    {
        if(index<=0||index>_open.Length)return 0;
        int result=_open[index-1];return result==-1?0:result;
    }
}
