using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.SourceComponents;

// Proof-carrying fixed source projection, not a generic INI loader or live global singleton.
public sealed class DamageRefreshBaseSettings
{
    private DamageRefreshBaseSettings() { }
    public static DamageRefreshBaseSettings FromFixedSuccessfulLoad(ReadOnlySpan<byte> source)
    {
        byte[] header=Encoding.ASCII.GetBytes($"blob {source.Length}\0");
        byte[] blob=new byte[header.Length+source.Length];header.CopyTo(blob,0);source.CopyTo(blob.AsSpan(header.Length));
        if(Convert.ToHexString(SHA1.HashData(blob)).ToLowerInvariant()!="ca6cc4d142ec05e42b1287c4857b6dca71f17cc0")
            throw new ArgumentException("Requires the exact original player_setting.ini; failed or different loads have no fixed-source values.",nameof(source));
        return new();
    }
    public int ReadGlobal(int offset)=>offset switch
    {
        0x639f0=>5, // loader this = global+28; this+639C8 = Walk
        0x639f4=>14, // this+639CC = Run
        _=>throw new ArgumentOutOfRangeException(nameof(offset))
    };
}
