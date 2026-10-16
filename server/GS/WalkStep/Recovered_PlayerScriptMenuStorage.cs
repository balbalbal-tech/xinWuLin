namespace Jianxia2.Server.GS.WalkStep;

// Finite scalar closure only: current record, three saved records, ring cursor,
// and the actual owning Player address. No Say/selection/execution API is granted.
internal sealed partial class Recovered_PlayerScriptMenuStorage
{
    internal const int PlayerOffset=0x875a8;
    internal const int RecordBytes=0x2588;
    internal const int SavedOffset=RecordBytes;
    internal const int SavedAndCursorBytes=0x709c;
    internal const int KnownPrefixBytes=0x9624;
    internal const int OwnerOffset=0x9628;
    private readonly byte[] records=new byte[KnownPrefixBytes];
    private readonly ulong playerAddress;
    internal Recovered_PlayerScriptMenuStorage(ulong actualPlayerAddress)
    {
        if(actualPlayerAddress==0)throw new ArgumentOutOfRangeException(nameof(actualPlayerAddress));
        // 4F367A -> 4F2B54 zeroes current record; 4F4378 constructs three
        // zeroed records and cursor0. Array zeroes represent exactly those bytes.
        // Padding +9624..27 is deliberately absent, not a known-zero field.
        playerAddress=actualPlayerAddress; // 4D9B65 -> A6FF56, QWORD M+9628.
    }
    internal uint ReadCurrentScriptId()=>System.Buffers.Binary.BinaryPrimitives.ReadUInt32LittleEndian(records.AsSpan(0,4));
    internal void WriteCurrentScriptId(uint value)=>System.Buffers.Binary.BinaryPrimitives.WriteUInt32LittleEndian(records.AsSpan(0,4),value);
    internal void ResetSavedAtA6ff2c()=>Array.Clear(records,SavedOffset,SavedAndCursorBytes);
    internal bool TryReadByte(int playerOffset,out byte value)
    {
        int relative=playerOffset-PlayerOffset;
        if(relative>=0 && relative<KnownPrefixBytes){value=records[relative];return true;}
        if(relative>=OwnerOffset && relative<OwnerOffset+8)
        {value=unchecked((byte)(playerAddress>>(8*(relative-OwnerOffset))));return true;}
        value=0;return false;
    }
}
