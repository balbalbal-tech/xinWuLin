using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.SourceItems;

// Exact CRLF-terminated row slices for consumers with independent pinned row identities.
// This is source evidence only; no tuple/capability admission occurs here.
internal static class CanonicalItemSourceRowBytes
{
    internal static byte[] ReadCrLfSlice(SourceItemConfiguration configuration,string sourcePath,int physicalLine,int expectedBytes,string expectedSha256)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if(physicalLine<1||expectedBytes is <2 or >65536)throw Bad("budget");
        var row=configuration.RequireOrigin(sourcePath,physicalLine);
        var cells=row.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()).ToArray();
        if(cells.Any(c=>c is null||c.IndexOfAny(['\0','\r','\n','\t'])>=0))throw Bad("cells");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        byte[] raw;
        try{raw=encoding.GetBytes(string.Join("\t",cells));}
        catch(EncoderFallbackException e){throw new InvalidDataException("canonical_item_row_encoding",e);}
        if(raw.Length!=expectedBytes-2||Hash(raw)!=row.GetProperty("rawRowSha256").GetString())throw Bad("raw_identity");
        var result=new byte[expectedBytes];raw.CopyTo(result,0);result[^2]=13;result[^1]=10;
        if(Hash(result)!=expectedSha256)throw Bad("slice_identity");
        return result;
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Bad(string reason)=>new("canonical_item_row_"+reason);
}
