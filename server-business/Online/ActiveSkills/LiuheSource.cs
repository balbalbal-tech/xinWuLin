// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Text;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Exact source facts only. In particular Type1 is NOT a settlement branch name.
internal static class LiuheSource
{
    internal const int SkillId=110,DisplaySkillId=11798,Level=1,ManaCost=5;
    internal const int GsType=1,GsDamageType=0,GsSeries=7,GsFaction=10,GsRoute=11;
    internal const int WeaponMask=1,UseAr=1,ChildSkillId=239,ChildProbability=0,ChildFactor=0;
    internal const int RawPersistTime=1,VertigoProbability=15,MissileId=67,RawMissileWait=12;
    internal const int RawCastInterval=36,RawInterruptRate=-55,RawUseRange=160;
    internal const string SkillsHash="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string ChildHash="63e0a4b9c2ef73c595d26aedb26d4da5570a38bd227e6d7c2a0cd27b5f27f37e";
    internal const string SourceBoundary="GS MP5/X200/E0; Unity export E100 and childX250 conflict with GS childX230/E0. No hybrid. Original interval36 is not milliseconds. Child239 at L1 probability0/factor0, no dispatch or speculative proc draw. Vertigo, sector, missile67, Go and ordinary permission remain disabled.";
    private static readonly Lazy<LiuheL1Parameters> Configuration=new(()=>Load(Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources")));
    internal static LiuheL1Parameters Parameters=>Configuration.Value;
    internal static void ValidateSource()=>_=Parameters;
    internal static LiuheL1Parameters Load(string resources)
    {
        byte[] skills=SourceAssetBytes.ReadBounded(Path.Combine(resources,"native","skills.txt"),1048576);RequireSkills(skills);
        return LiuheSourceConfig.ReadOriginalLiteral(SkillId,Level,
            SourceAssetBytes.ReadBounded(Path.Combine(resources,"native","skillfunctions.lua"),65536),
            SourceAssetBytes.ReadBounded(Path.Combine(resources,"liuhe","110.lua"),262144));
    }
    internal static void RequireSkills(ReadOnlySpan<byte> bytes)
    {
        SourceAssetBytes.Require(bytes, 1048576, "skill_table_size");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var rows=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(SourceAssetBytes.WithoutBom(bytes))
            .Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(s=>s.TrimEnd('\r').Split('\t')).ToArray();
        var header=rows[0];var matched=rows.Skip(1).Where(r=>r[0]=="110").ToArray();
        if(matched.Length!=1)throw new InvalidDataException("liuhe_unique_source_row");
        string Get(string key){int i=Array.IndexOf(header,key);if(i<0||i>=matched[0].Length)throw new InvalidDataException("liuhe_source_column");return matched[0][i];}
        Dictionary<string,string> expected=new(StringComparer.Ordinal){
            ["ID"]="110",["Name"]="六合拳法",["MaxLevel"]="6",["Faction"]="10",["Route"]="11",
            ["Type"]="1",["DamageType"]="0",["Series"]="7",["TargetType"]="2",["WeaponLimit"]="1",["UseAR"]="1",
            ["MissleID"]="67",["MissleWaitTime"]="12",["MissleNum"]="1",["SubSkill1ID"]="239",["SubSkill2ID"]="",
            ["NextSkillID"]="",["FollowingSkillID"]="",["ValidObject"]="456",["UseRange"]="160",["EffectRadius"]="1",
            ["BurstTime"]="18",["BurstSpeed"]="100",["DefaultAttrib1"]="skill_cast_interval",["DefaultValue1"]="36",
            ["DefaultAttrib2"]="skill_interrupt_rate",["DefaultValue2"]="-55",["LvlSetScript"]="\\script\\skill\\丐帮净衣\\六合拳法.lua"};
        if(expected.Any(p=>Get(p.Key)!=p.Value))throw new InvalidDataException("liuhe_original_row_values");
    }
}
