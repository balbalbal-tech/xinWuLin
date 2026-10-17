namespace Jianxia2.Server.GS.NativeSkill701;

// Original integer-name reads, in source call order. Offsets for Level are relative to level*0x160.
internal readonly record struct Recovered_SkillIntegerBinding(string Key, int Offset, int DefaultValue, ulong CallPc);
internal static class Recovered_Skill701Bindings
{
    internal static readonly Recovered_SkillIntegerBinding[] Static =
    [
        new("ID", 0x8, 0, 0x6a5a19),
        new("Faction", 0xc, 0, 0x6a5a50),
        new("Route", 0x10, 0, 0x6a5a87),
        new("Series", 0x14, 0, 0x6a5abe),
        new("Type", 0x18, 0, 0x6a5af5),
        new("Style1", 0x20, 0, 0x6a5b92),
        new("Style2", 0x24, 0, 0x6a5bc9),
        new("DamageType", 0x28, 0, 0x6a5c00),
        new("MoveType", 0x2c, 0, 0x6a5c37),
        new("TargetType", 0x30, 0, 0x6a5c6e),
        new("WeaponLimit", 0x34, -1, 0x6a5ca5),
        new("HorseLimit", 0x38, 0, 0x6a5cdc),
        new("UseAR", 0x40, 1, 0x6a5d13),
        new("Retrusive", 0x44, 0, 0x6a5d4a),
        new("FormerSkillID", 0x4c, 0, 0x6a5d81),
        new("NextSkillID", 0x50, 0, 0x6a5db8),
        new("FollowingSkillID", 0x54, 0, 0x6a5def),
        new("FollowingSkillBurstMode", 0x58, 0, 0x6a5e26),
        new("FollowingSkillTargetType", 0x5c, 0, 0x6a5e5d),
        new("SubSkill1ID", 0x60, 0, 0x6a5e94),
        new("SubSkill2ID", 0x64, 0, 0x6a5ecb),
        new("PoisonFlag", 0x68, 0, 0x6a5f02),
        new("PoisonSeries", 0x6c, 0, 0x6a5f39),
        new("ExtraSeries", 0x70, 0, 0x6a5f70),
        new("MissleID", 0x74, 0, 0x6a5fa7),
        new("MisslesForm", 0x78, 0, 0x6a5fde),
        new("MissleReferenceFrame", 0x7c, 0, 0x6a6015),
        new("MissleGenerateOrder", 0x80, 0, 0x6a604c),
        new("MissleClientOnly", 0x84, 0, 0x6a6086),
        new("MissleStopWhenMove", 0x88, 0, 0x6a60c0),
        new("MissleRelativePosType", 0x8c, 0, 0x6a60fa),
        new("CastInLeftKey", 0x48, 0, 0x6a6131),
        new("PersistTimeEnhanceCoefficient", 0x90, 1000, 0x6a616b),
        new("PersistTimeUpperLimitSec", 0x94, 0, 0x6a61a5),
        new("SpecialStateLimit", 0x3c, 0, 0x6a61dc),
    ];
    internal static readonly Recovered_SkillIntegerBinding[] Level =
    [
        new("ValidObject", 0x9c, 0, 0x6a6299),
        new("UseRange", 0xa4, 0, 0x6a62ff),
        new("BurstTime", 0xd8, 0, 0x6a6365),
        new("BurstSpeed", 0xd0, 100, 0x6a63cb),
        new("AnkyloseTime", 0xdc, 0, 0x6a6431),
        new("AnkyloseSpeed", 0xd4, 100, 0x6a6497),
        new("NextSkillWaitTime", 0xec, 0, 0x6a64fd),
        new("MissleNum", 0x194, 0, 0x6a6563),
        new("MissleGenerateData", 0x198, 0, 0x6a65c9),
        new("MissleWaitTime", 0x19c, 0, 0x6a662f),
        new("CastInCity", 0xb8, 0, 0x6a6699),
    ];
}
