namespace Jianxia2.MobileWorldProtocol;

// Original mobile11046 table timings, not a conversion from GS46 BurstTime19.
// The runtime adapter chooses a clock; this value module never executes a skill,
// grants damage, extends a target's lifetime, or supplies capability authority.
public readonly record struct MobileFuhuStageTiming(ushort Opcode,long DueUnixMs,uint AnimationTimeMs);
public static class MobileFuhuTiming
{
    public const uint DisplaySkillId=11046;
    public const uint ChantMilliseconds=633;
    public const uint ChannelMilliseconds=0;
    public const uint CastMilliseconds=433;
    public const uint CleanupMilliseconds=0;
    public const string WorldDbSha256="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
    public static MobileFuhuStageTiming Stage(ushort opcode,long acceptedUnixMs)
    {
        if(acceptedUnixMs<0)throw new ArgumentOutOfRangeException(nameof(acceptedUnixMs));
        return opcode switch
        {
            193=>new(193,acceptedUnixMs,ChantMilliseconds),
            194=>new(194,checked(acceptedUnixMs+ChantMilliseconds),ChannelMilliseconds),
            195=>new(195,checked(acceptedUnixMs+ChantMilliseconds+ChannelMilliseconds),CastMilliseconds),
            _=>throw new ProtocolException("fuhu_timing_stage_domain")
        };
    }
    // Original SpellExhibitionMgr.PlayUI threshold; zero stages create no bar.
    public static bool ShowsCastbar(uint animationTimeMs)=>animationTimeMs>=100;
}
