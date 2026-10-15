using System.Security.Cryptography;
namespace Jianxia2.BusinessScripts;

// Exact dependency-free YP player root at fixed GS commit5988037.
// Source availability is not watcher registration or permission to run a handler.
public sealed class VerifiedYpPlayerEntries(string directory)
{
    public const string ModulePath=@"\script\missions\yp\vn\player_login.lua";
    public bool Contains(string path)=>string.Equals(path,ModulePath,StringComparison.Ordinal);
    public byte[] Read(string path)
    {
        if(!Contains(path))throw new NotSupportedException("yp_player_source_unlisted");
        using var stream=new FileStream(Path.Combine(directory,"player_login.lua"),FileMode.Open,FileAccess.Read,FileShare.Read);
        byte[] buffer=new byte[222];int count=0;
        while(count<buffer.Length){int n=stream.Read(buffer.AsSpan(count));if(n==0)break;count+=n;}
        if(count!=221)throw new InvalidDataException("yp_player_source_size");
        byte[] bytes=buffer.AsSpan(0,count).ToArray();
        if(!Convert.ToHexString(SHA256.HashData(bytes)).Equals("ddd2c61ca2d691daa9c579b2703470b9234079cc816d65d3ac7bff7f29c4dd81",StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("yp_player_source_identity");
        return bytes;
    }
}
