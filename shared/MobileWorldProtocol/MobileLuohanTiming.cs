namespace Jianxia2.MobileWorldProtocol;

// Original mobile11069 presentation durations. The chosen accepted-Unix-ms
// schedule is a NEW adapter, independent of existing35 damage400/900ms and
// independent of original GS BurstTime or native missile-visit clocks.
public readonly record struct MobileLuohanStageTiming(ushort Opcode,long DueUnixMs,uint AnimationTimeMs);
public static class MobileLuohanTiming
{
    public const uint DisplaySkillId=11069;
    public const uint ChantMilliseconds=0;
    public const uint ChannelMilliseconds=166;
    public const uint CastMilliseconds=300;
    public const uint CleanupMilliseconds=0;
    public const string WorldDbSha256="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
    public static MobileLuohanStageTiming Stage(ushort opcode,long acceptedUnixMs)
    {
        if(acceptedUnixMs<0)throw new ArgumentOutOfRangeException(nameof(acceptedUnixMs));
        return opcode switch
        {
            193=>new(193,acceptedUnixMs,ChantMilliseconds),
            194=>new(194,acceptedUnixMs,ChannelMilliseconds),
            195=>new(195,checked(acceptedUnixMs+ChannelMilliseconds),CastMilliseconds),
            _=>throw new ProtocolException("luohan_timing_stage_domain")
        };
    }
}
