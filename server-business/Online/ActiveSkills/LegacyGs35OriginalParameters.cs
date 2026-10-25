using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Only the existing legacy GS35/L1 primary QA live consumer. Replay remains a
// fixed receipt witness, and no runtime cost profile supplies these parameters.
internal sealed record LegacyGs35L1Parameters(SourceDamageLifeParameters Damage,int FetterProbability);
internal static class LegacyGs35OriginalParameters
{
    internal const string MasterSha256="6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5";
    internal const string HelperSha256="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    internal const string ScriptSha256="43cf934188f3603fe8d9838f789fdb1d48466772c3b33ac7d168eda96c1ed734";
    internal const string MasterRowSha256="511932b598df73cbe062a26b31a39919cfe1057d0421c6f131e41bb28359cea6";
    private static readonly Lazy<LegacyGs35L1Parameters> current=new(Load);
    internal static LegacyGs35L1Parameters Current=>current.Value;
    // Bridge only an already completed successful original load. IsValueCreated
    // is false during initialization or after failure, so this cannot start IO.
    internal static LegacyGs35L1Parameters? Prepared=>current.IsValueCreated?current.Value:null;
    private static LegacyGs35L1Parameters Load()
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return Read(35,1,ReadExact(Path.Combine(root,"native","skills.txt"),470245),
            ReadExact(Path.Combine(root,"native","skillfunctions.lua"),7016),
            ReadExact(Path.Combine(root,"legacy-gs35","35.lua"),1319));
    }
    private static byte[] ReadExact(string path,int length)
    {
        using var stream=File.OpenRead(path);
        if(stream.Length!=length)throw new InvalidDataException("legacy_gs35_original_source_length");
        var bytes=new byte[length];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("legacy_gs35_original_source_length");
        return bytes;
    }
    internal static LegacyGs35L1Parameters Read(int sourceId,int level,ReadOnlySpan<byte> master,
        ReadOnlySpan<byte> helper,ReadOnlySpan<byte> script)
    {
        if(sourceId!=35||level!=1)throw new NotSupportedException("legacy_gs35_original_L1_only");
        byte[] m=Require(master,470245,MasterSha256),h=Require(helper,7016,HelperSha256),s=Require(script,1319,ScriptSha256);
        string[] rows=Encoding.Latin1.GetString(m).Split("\r\n",StringSplitOptions.None);
        if(rows.Length<=34||Convert.ToHexString(SHA256.HashData(Encoding.Latin1.GetBytes(rows[34]))).ToLowerInvariant()!=MasterRowSha256)
            throw new InvalidDataException("legacy_gs35_original_master_row");
        string[] cells=rows[34].Split('\t');
        if(cells.Length!=61||cells[0]!="35"||cells[2]!="7"||cells[5]!="7"||cells[7]!="1")
            throw new InvalidDataException("legacy_gs35_original_master_domain");
        return Compile(SourceSkillLiteralReader.ReadLevel(h,s,1,7));
    }
    internal static LegacyGs35L1Parameters Compile(IReadOnlyList<(string Category,int Index,string Value)> records)
    {
        ArgumentNullException.ThrowIfNull(records);
        (string Category,int Index,string Value)[] expected=[
            ("SKILL_LEVEL_BASE_ATTRIB",1,"skill_burst_time,12"),
            ("SKILL_LEVEL_BASE_ATTRIB",2,"skill_effect_persist_time,2"),
            ("SKILL_LEVEL_BASE_ATTRIB",3,"skill_nextskill_wait_time,9"),
            ("SKILL_LEVEL_MISSLE_ATTRIB",1,"skill_missle_num,1"),
            ("SKILL_MAGIC_DAMAGE_ATTRIB",1,"damage_life,0,0,0,0,0,0,0,95,0,0,0,20,0,100,100"),
            ("SKILL_MAGIC_STATE_ATTRIB",1,"state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,25")];
        var owned=records.ToArray();
        if(!owned.SequenceEqual(expected))throw new InvalidDataException("legacy_gs35_original_exact_configuration");
        var damage=SourceDamageLifeParameters.Parse(new(owned[4].Category,owned[4].Index,owned[4].Value));
        var fetter=SourceMagicVectorParameters.Parse(owned[5].Value,"state_fetter");
        // The closed full-vector equality proves all omitted coefficients/caps
        // remain exactly the old domain. Z1/persist2 are witnesses, not new rules.
        return new(damage,fetter.Factors[14]);
    }
    private static byte[] Require(ReadOnlySpan<byte> bytes,int length,string sha256)
    {
        if(bytes.Length!=length||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=sha256)
            throw new InvalidDataException("legacy_gs35_original_source_identity");
        return bytes.ToArray();
    }
}
