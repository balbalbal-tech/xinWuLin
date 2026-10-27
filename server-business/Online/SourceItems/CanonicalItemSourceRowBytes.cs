using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.SourceItems;

// Canonical CRLF-terminated row text for existing consumers; no expected-byte/hash admission.
// This is source evidence only; no tuple/capability admission occurs here.
internal static class CanonicalItemSourceRowBytes
{
    internal static byte[] ReadCrLfSlice(SourceItemConfiguration configuration,string sourcePath,int physicalLine,int expectedBytes,string expectedSha256)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if(physicalLine<1)throw Bad("budget");
        var row=configuration.RequireOrigin(sourcePath,physicalLine);
        var cells=row.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()).ToArray();
        if(cells.Any(c=>c is null||c.IndexOfAny(['\0','\r','\n','\t'])>=0))throw Bad("cells");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        byte[] raw;
        try{raw=encoding.GetBytes(string.Join("\t",cells));}
        catch(EncoderFallbackException e){throw new InvalidDataException("canonical_item_row_encoding",e);}
        if(raw.Length>65534)throw Bad("budget");
        var result=new byte[raw.Length+2];raw.CopyTo(result,0);result[^2]=13;result[^1]=10;
        return result;
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Bad(string reason)=>new("canonical_item_row_"+reason);
}
