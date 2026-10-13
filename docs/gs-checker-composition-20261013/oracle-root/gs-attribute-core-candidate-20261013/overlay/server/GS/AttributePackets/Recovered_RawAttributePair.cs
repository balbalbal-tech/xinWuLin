namespace Jianxia2.Server.GS.AttributePackets;

/// <summary>
/// Raw WORD pair at checker+0x1a8+4*i, copied by 0x64c262.
/// No business signedness or complete property enumeration is inferred.
/// This managed value is not a native struct mapper or a wire transport frame.
/// </summary>
public readonly record struct Recovered_RawAttributePair(ushort RawType, ushort RawValue);
