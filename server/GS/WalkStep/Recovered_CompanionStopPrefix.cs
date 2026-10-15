namespace Jianxia2.Server.GS.WalkStep;

// Each call reads the current actual owner. Unknown data must throw.
public interface IExternal_CompanionStopPrefix
{
    uint ReadNpc32(int offset);
    ulong ResolvePlayer4d4f3c(int index);
    byte ReadPlayer8(ulong player,int offset);
    uint ReadPlayer32(ulong player,int offset);
}
public enum Recovered_CompanionStopPrefixOutcome
{ NonPlayer, SentinelFF, SignedSlotAboveThree, DifferentSourceIdentity, NeedsActiveCompanion }

public static class Recovered_CompanionStopPrefix
{
    // 5B628A..5B62FD only. A normal return is NOT action0 or stop completion.
    public static Recovered_CompanionStopPrefixOutcome ReadAt5b628a(IExternal_CompanionStopPrefix source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if((source.ReadNpc32(0x138)&0x200)==0)return Recovered_CompanionStopPrefixOutcome.NonPlayer;
        // 5FFB94 repeats the flags test, then resolves the actual Player pool.
        ulong player=(source.ReadNpc32(0x138)&0x200)==0?0:
            source.ResolvePlayer4d4f3c(unchecked((int)source.ReadNpc32(0x13c)));
        if(player==0)throw new InvalidOperationException("Original companion prefix would dereference a null Player.");
        if(source.ReadPlayer8(player,0x5b2c)==0xff)return Recovered_CompanionStopPrefixOutcome.SentinelFF;
        if(unchecked((sbyte)source.ReadPlayer8(player,0x5b2c))>3)return Recovered_CompanionStopPrefixOutcome.SignedSlotAboveThree;
        uint identity=source.ReadPlayer32(player,0x5b24);
        if(identity!=source.ReadNpc32(8))return Recovered_CompanionStopPrefixOutcome.DifferentSourceIdentity;
        return Recovered_CompanionStopPrefixOutcome.NeedsActiveCompanion;
    }
}
