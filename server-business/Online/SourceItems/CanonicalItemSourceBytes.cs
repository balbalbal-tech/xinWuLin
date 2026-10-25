using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.SourceItems;

internal enum CanonicalItemSourceLineEnding { CarriageReturnLineFeed, LineFeed }

// Authenticated canonical configuration -> exact original bytes, not item admission.
// Consumers retain their own parsers, source pins and capability rules.
internal static class CanonicalItemSourceBytes
{
    internal static byte[] ReadTable(SourceItemConfiguration configuration,string sourcePath,string expectedSha256,int maximumBytes,
        CanonicalItemSourceLineEnding lineEnding=CanonicalItemSourceLineEnding.CarriageReturnLineFeed)
    {
        ArgumentNullException.ThrowIfNull(configuration);
        if(maximumBytes is <1 or >32*1024*1024)throw Bad("budget");
        // Exact caller-selected format, never automatic newline normalization.
        // Existing callers retain their original CRLF behavior.
        byte[] separator=lineEnding switch
        {
            CanonicalItemSourceLineEnding.CarriageReturnLineFeed => [13,10],
            CanonicalItemSourceLineEnding.LineFeed => [10],
            _ => throw Bad("line_ending")
        };
        var matches=configuration.Document.GetProperty("tables").EnumerateArray()
            .Where(t=>t.GetProperty("sourcePath").GetString()==sourcePath).ToArray();
        if(matches.Length!=1)throw Bad("table_missing_or_ambiguous");
        var table=matches[0];
        int length=table.GetProperty("bytes").GetInt32();
        if(length<1||length>maximumBytes||table.GetProperty("sha256").GetString()!=expectedSha256||
            table.GetProperty("status").GetString()!="raw-configuration-imported-no-capabilities"||
            table.GetProperty("format").GetString()!="tab-separated-physical-lines"||table.GetProperty("encoding").GetString()!="gb18030")
            throw Bad("table_identity");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        using var output=new MemoryStream(length);
        int line=0;
        foreach(var row in table.GetProperty("rows").EnumerateArray())
        {
            if(row.GetProperty("physicalLine").GetInt32()!=++line)throw Bad("physical_line");
            var cells=row.GetProperty("cells").EnumerateArray().Select(c=>c.GetString()).ToArray();
            if(cells.Any(c=>c is null||c.IndexOfAny(['\0','\r','\n','\t'])>=0))throw Bad("cells");
            byte[] raw;
            try{raw=encoding.GetBytes(string.Join("\t",cells));}
            catch(EncoderFallbackException e){throw new InvalidDataException("canonical_item_source_encoding",e);}
            if(Hash(raw)!=row.GetProperty("rawRowSha256").GetString())throw Bad("row_identity");
            if(output.Length+raw.Length+(line>1?separator.Length:0)>length)throw Bad("length");
            if(line>1)output.Write(separator);
            output.Write(raw);
        }
        // Only the explicitly selected separator is considered at the end. Exact
        // length, whole-file SHA256 and Git blob must still match.
        if(output.Length+separator.Length==length)output.Write(separator);
        byte[] bytes=output.ToArray();
        if(bytes.Length!=length||Hash(bytes)!=expectedSha256)throw Bad("source_identity");
        using var sha1=IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        sha1.AppendData(Encoding.ASCII.GetBytes(FormattableString.Invariant($"blob {bytes.Length}\0")));sha1.AppendData(bytes);
        if(Convert.ToHexString(sha1.GetHashAndReset()).ToLowerInvariant()!=table.GetProperty("gitBlob").GetString())throw Bad("source_blob");
        return bytes;
    }
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static InvalidDataException Bad(string reason)=>new("canonical_item_source_"+reason);
}
