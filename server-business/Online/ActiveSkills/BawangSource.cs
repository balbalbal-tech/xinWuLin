// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
using System.Globalization;
using System.Text;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Source facts, not ordinary admission or authority. GS Type1 and DamageType0
// remain independent; NEW settlement must never rename the original Type field.
internal static class BawangSource
{
    internal const int SkillId=107, DisplaySkillId=11793, Level=1;
    internal const int GsType=1, GsDamageType=0, GsSeries=7, GsFaction=10, GsRoute=11;
    internal const int WeaponMask=1, UseAr=1, ManaCost=4, ChildSkillId=236;
    internal const int ChildProbability=0, ChildFactor=0, RawPersistTime=1;
    internal const int MissileId=61, RawMissileWait=12, MissileCount=1;
    internal const int RawCastInterval=18, RawInterruptRate=-55, RawUseRange=96;
    internal const string RootSha256=BawangSourceConfig.SourceHash;
    internal const string SkillsSha256="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string DamageVector="damage_life,0,0,0,0,0,0,0,180,0,0,0,20,0,100,100";
    internal const string StateVector="state_vertigo,0,0,0,0,0,0,0,0,0,0,0,0,0,100,15";
    internal const string Boundary="Pinned L1 source data only: actual normal attack X180 is not flat180; MP4. No ordinary admission, control/vertigo owner, child236, missile61, PVP or AOE authority here. Child probability0 does not consume a speculative proc draw.";
    private static readonly Lazy<TumoSourceConfiguration> Verified=new(()=>ValidateSource(Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources")));
    private static readonly Lazy<SourceDamageLifeParameters> Damage=new(()=>SourceDamageLifeParameters.Parse(Verified.Value.Records.Single(r=>r.Category=="SKILL_MAGIC_DAMAGE_ATTRIB")));
    internal static SourceDamageLifeParameters Parameters=>Damage.Value;
    internal static void ValidateSource()=>_=Verified.Value;
    internal static TumoSourceConfiguration ValidateSource(string resourceRoot)
    {
        byte[] script=SourceAssetBytes.ReadBounded(Path.Combine(resourceRoot,"bawang","107.lua"),262144);
        byte[] functions=SourceAssetBytes.ReadBounded(Path.Combine(resourceRoot,"native","skillfunctions.lua"),65536);
        byte[] skills=SourceAssetBytes.ReadBounded(Path.Combine(resourceRoot,"native","skills.txt"),1048576);
        RequireSkills(skills);
        return BawangSourceConfig.ReadOriginalLiteral(SkillId,Level,functions,script);
    }
    internal static void RequireSkills(ReadOnlySpan<byte> bytes)
    {
        SourceAssetBytes.Require(bytes, 1048576, "skill_table_size");
        // Numeric columns and the source-script path are validated semantically.
        // Chinese row text is not converted through a lossy UTF8 decoder.
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var rows=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback)
            .GetString(SourceAssetBytes.WithoutBom(bytes)).Split('\n',StringSplitOptions.RemoveEmptyEntries).Select(x=>x.TrimEnd('\r').Split('\t')).ToArray();
        var header=rows[0];
        var found=rows.Skip(1).Where(x=>x.Length>0 && x[0]=="107").ToArray();
        if(found.Length!=1)throw new InvalidDataException("bawang_exact_source_row");
        var row=found[0];
        string Get(string key) { int i=Array.IndexOf(header,key); if(i<0||i>=row.Length)throw new InvalidDataException("bawang_skills_column");return row[i]; }
        var expected=new Dictionary<string,string>(StringComparer.Ordinal) {
            ["ID"]="107",["Name"]="霸王拳",["MaxLevel"]="5",["Faction"]="10",["Route"]="11",
            ["Type"]="1",["DamageType"]="0",["Series"]="7",["TargetType"]="2",["WeaponLimit"]="1",["UseAR"]="1",
            ["MissleID"]="61",["MissleWaitTime"]="12",["MissleNum"]="1",["SubSkill1ID"]="236",["SubSkill2ID"]="",
            ["NextSkillID"]="",["FollowingSkillID"]="",["ValidObject"]="456",["UseRange"]="96",["EffectRadius"]="1",
            ["DefaultAttrib1"]="skill_cast_interval",["DefaultValue1"]="18",["DefaultAttrib2"]="skill_interrupt_rate",["DefaultValue2"]="-55",
            ["LvlSetScript"]="\\script\\skill\\丐帮净衣\\霸王拳.lua"
        };
        if(expected.Any(x=>Get(x.Key)!=x.Value))throw new InvalidDataException("bawang_exact_original_row_values");
    }
}
