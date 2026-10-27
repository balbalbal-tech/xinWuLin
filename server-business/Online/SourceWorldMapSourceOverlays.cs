using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.Server.GS.Files;

namespace Jianxia2.BusinessHost;

public sealed partial class SourceWorldStartup
{
    private const int MaximumMapOverlays=128;
    private const int MaximumMapOverlayBytes=16*1024*1024;
    private const long MaximumMapOverlayTotalBytes=64L*1024*1024;

    // Exact byte paths are retained for VFS lookup; only alias detection follows its ASCII-byte retry.
    private static string MapOverlayAlias(ReadOnlySpan<byte> path)
    {
        byte[] lower=path.ToArray();
        for(int i=0;i<lower.Length;i++)if(lower[i] is >=65 and <=90)lower[i]+=32;
        return Convert.ToHexString(lower);
    }
    private static Dictionary<string,string> AddMapSourceOverlays(SourceWorldLooseInput[]? inputs,bool explicitSourcePins,
        List<Recovered_LooseMemoryFile> loose)
    {
        var declared=new Dictionary<string,string>(StringComparer.Ordinal);
        if(inputs is null)return declared;
        if(!explicitSourcePins||inputs.Length is <1 or >MaximumMapOverlays||inputs.Any(x=>x is null))
            throw new InvalidDataException("source_map_overlay_configuration");
        var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var aliases=new HashSet<string>(StringComparer.Ordinal){MapOverlayAlias(gbk.GetBytes(@"\maps\map_list.ini"))};
        long total=0;
        foreach(var item in inputs)
        {
            string path=item.VirtualPath;
            if(path is null||!path.StartsWith(@"\maps\",StringComparison.Ordinal)||path.Length>1024||
                path.Contains('/')||path.Contains(':')||path.Any(char.IsControl)||
                path[1..].Split('\\').Any(p=>p.Length==0||p is "." or ".."))
                throw new InvalidDataException("source_map_overlay_virtual_path");
            byte[] virtualBytes=gbk.GetBytes(path);
            if(gbk.GetString(virtualBytes)!=path||!aliases.Add(MapOverlayAlias(virtualBytes)))
                throw new InvalidDataException("source_map_overlay_alias_or_encoding");
            if(!Path.IsPathFullyQualified(item.Path))throw new InvalidDataException("source_map_overlay_disk_path");
            byte[] bytes=ReadBounded(item.Path,MaximumMapOverlayBytes);
            if(item.Gzip)
            {
                using var input=new GZipStream(new MemoryStream(bytes),CompressionMode.Decompress);
                using var output=new MemoryStream();byte[] block=new byte[8192];int count;
                while((count=input.Read(block))>0)
                {
                    if(output.Length+count>MaximumMapOverlayBytes||total+output.Length+count>MaximumMapOverlayTotalBytes)
                        throw new InvalidDataException("source_map_overlay_decompressed_budget");
                    output.Write(block,0,count);
                }
                bytes=output.ToArray();
            }
            total=checked(total+bytes.Length);
            if(bytes.Length==0||total>MaximumMapOverlayTotalBytes)throw new InvalidDataException("source_map_overlay_total_budget");
            // Declared artifact hashes are metadata; the owned VFS snapshot is the evidence.
            string actualSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
            string id="observed-map-overlay/"+Convert.ToHexString(SHA256.HashData(virtualBytes)).ToLowerInvariant()+"/"+actualSha256;
            // The exact hashed snapshot is copied into the immutable VFS. No disk path is read again.
            loose.Add(new(virtualBytes,bytes,id));declared.Add(id,path);
        }
        return declared;
    }
}
