using System.Security.Cryptography;
namespace Recovered.GS.Configuration;

/// NEW fixed startup owner for the two original KChatCtrl fields. It neither
/// increments a Player task nor establishes a qualified Player update visit.
public sealed class New_FixedChatControllerConfiguration
{
    public const ulong SourceObjectAddress=0x33af7e0;
    public const ulong SourceGotAddress=0x1e8bc38;
    public const string SourceSha256="3495982a8c3528b65fc5b5c4db05a3bb9fddaac8a2ca8f0fe763b2af6a7347fb";
    public int TaskValue {get;}
    public int IntervalFrames {get;}
    private New_FixedChatControllerConfiguration(byte[] bytes)
    {
        // 9e67bc initializes two DWORDs to zero. 9e67e6 subsequently loads
        // [World] TaskValue first, Interval second, both with default0.
        var ini=new KIniFile(bytes);
        TaskValue=ini.Recovered_GetInteger("World"u8,"TaskValue"u8,0).Value;
        int interval=ini.Recovered_GetInteger("World"u8,"Interval"u8,0).Value;
        IntervalFrames=unchecked(interval*18); // 9e68ab..9e68c1 low32 shift/add
    }
    public static New_FixedChatControllerConfiguration Load()
    {
        // NEW finite input policy: only the verified original resource. Unlike
        // the original missing-file branch, missing/corrupt packaging is fatal.
        using var source=typeof(New_FixedChatControllerConfiguration).Assembly
            .GetManifestResourceStream("Jianxia2.GS.Configuration.chatctrl.ini")
            ??throw new InvalidDataException("chatctrl_resource_missing");
        using var output=new MemoryStream();source.CopyTo(output);var bytes=output.ToArray();
        if(bytes.Length!=36||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(SourceSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("chatctrl_resource_identity");
        return new(bytes);
    }
    // Exact field view for a future qualified memory composition. Never treat
    // unspecified fields/addresses as zero or dereference the object as a pointer.
    public uint ReadField32(int offset)=>offset switch
    {0=>unchecked((uint)TaskValue),4=>unchecked((uint)IntervalFrames),_=>throw new ArgumentOutOfRangeException(nameof(offset))};
}
