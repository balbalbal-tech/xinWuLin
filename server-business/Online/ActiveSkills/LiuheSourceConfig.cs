using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.Training;

namespace Jianxia2.BusinessHost.ActiveSkills;

// Configuration only. Legacy Read retains the VM API; the existing production
// parameter owner uses the nonexecuting ReadOriginalLiteral entry.
// This module has no ordinary ability registration, cast, state or RNG owner.
internal sealed record LiuheL1Parameters(TumoSourceConfiguration Configuration,
    FactorCoefficients Damage, int CapM, int PA, int PB, int PC, int PD, int PX);

internal static class LiuheSourceConfig
{
    internal const string SourceHash="a5d3fc78e3962a625fce3357971c9ed6225e639325852a0a714904863c278ed7";
    internal const string FunctionsHash="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    private static readonly string[] Categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_COST_ATTRIB",
        "SKILL_LEVEL_MISSLE_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB","SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB"];
    internal static LiuheL1Parameters Read(int skillId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var(f,s)=PrepareOriginal(skillId,level,functions,script);
        using var reader=new Reader(f,s);var records=new List<TumoSourceRecord>();
        for(int category=0;category<Categories.Length;category++)
        {
            bool terminated=false;
            for(int index=1;index<=4;index++)
            {
                byte[] result=reader.Query(category,index);
                if(result.Length==1&&result[0]==0){terminated=true;break;}
                if(result.Any(b=>b is <32 or >126))throw new InvalidDataException("liuhe_configuration_non_ascii");
                records.Add(new(Categories[category],index,Encoding.ASCII.GetString(result)));
            }
            if(!terminated)throw new InvalidDataException("liuhe_configuration_unterminated");
        }
        return Compile(skillId,level,records);
    }
    // Existing original-only L1 consumer; never constructs the legacy VM reader.
    internal static LiuheL1Parameters ReadOriginalLiteral(int skillId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var(f,s)=PrepareOriginal(skillId,level,functions,script);
        int maximum=SourceSkillConfiguration.Current.Require(skillId).MaxLevel
            ??throw new InvalidDataException("liuhe_source_level_domain");
        var records=SourceSkillLiteralReader.ReadLevel(f,s,level,maximum)
            .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToList();
        return Compile(skillId,level,records);
    }
    private static (byte[] Helper,byte[] Script) PrepareOriginal(int skillId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        if(skillId!=110)throw new NotSupportedException("liuhe_source110_only");
        if(level!=1)throw new NotSupportedException("liuhe_source_L1_only");
        var f=RequireBytes(functions,7016,FunctionsHash);var s=RequireBytes(script,1322,SourceHash);
        return (f,s);
    }
    private static LiuheL1Parameters Compile(int skillId,int level,List<TumoSourceRecord> records)
    {
        TumoSourceRecord[] expected=[
            new(Categories[0],1,"skill_sub_skill1_probability,0"),
            new(Categories[0],2,"skill_sub_skill1_factor,0"),
            new(Categories[0],3,"skill_effect_persist_time,1"),
            new(Categories[1],1,"cost_mana_point,5"),
            new(Categories[3],1,"damage_life,0,0,0,0,0,0,0,200,0,0,0,20,0,100,100"),
            new(Categories[4],1,"state_vertigo,0,0,0,0,0,0,0,0,0,0,0,0,0,100,15")];
        if(!records.SequenceEqual(expected))throw new InvalidDataException("liuhe_exact_L1_records");
        // Parse this root's verified full vector, including source M and all
        // probability coefficients. Never obtain damage from another resolver.
        int[] v=records.Single(r=>r.Category==Categories[3]).Value.Split(',').Skip(1)
            .Select(x=>int.Parse(x,NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture)).ToArray();
        return new(new(skillId,level,records.AsReadOnly(),5),
            new(v[0],v[1],v[2],v[3],v[4],v[5],v[7],v[8],v[9]),v[6],v[10],v[11],v[12],v[13],v[14]);
    }
    private static byte[] RequireBytes(ReadOnlySpan<byte> bytes,int length,string sha)
    {
        if(bytes.Length!=length||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(sha,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("liuhe_configuration_source_identity");
        return bytes.ToArray();
    }
    private sealed class Reader:IDisposable
    {
        private readonly LuaVm vm;
        private int category,index,reads;
        private byte[]? reply;
        private bool running;
        internal Reader(byte[] functions,byte[] script)
        {
            vm=new LuaVm(Transport,2*1024*1024,100000);
            try{var loaded=vm.Load(Chunk(functions,script));if(!loaded.Success)throw new InvalidDataException("liuhe_configuration_load:"+loaded.Error);}
            catch{vm.Dispose();throw;}
        }
        internal byte[] Query(int category,int index)
        {
            if(running||category is <0 or >5||index is <1 or >4)throw new InvalidOperationException("liuhe_query_domain");
            this.category=category;this.index=index;reads=0;reply=null;running=true;
            try{var r=vm.Run(1);if(!r.Success||reads!=3||reply is null)throw new InvalidDataException("liuhe_configuration_query:"+r.Error);return reply.ToArray();}
            finally{running=false;}
        }
        private HostReply Transport(HostCall call)
        {
            if(!running||call.Player!=1)throw new NotSupportedException("liuhe_no_gameplay_context");
            if(call.Operation==1&&reply is null&&call.A==reads+1&&call.B==0&&call.C==0&&call.D==0)
            {reads++;return new(call.A switch{1=>category,2=>index,3=>1,_=>throw new InvalidDataException("liuhe_argument_count")});}
            if(call.Operation==4&&reads==3&&reply is null&&call.Message.Length is >0 and <=319)
            {reply=call.Message.ToArray();return new();}
            throw new NotSupportedException("liuhe_configuration_host_operation");
        }
        private static byte[] Chunk(byte[] functions,byte[] script)
        {
            const string prefix="function getn(t) return #t end\nfunction floor(x) return (x // 1) | 0 end\n"+
                "function Include(p) if p ~= '\\\\script\\\\skill\\\\skillfunctions.lua' then MissingPinnedInclude() end\n";
            const string suffix="\nlocal categories={'SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB'}\n"+
                "function OnDeath() local c=GetTask(1); local i=GetTask(2); local l=GetTask(3); local r=GetSkillLevelData(categories[c+1],i,l); if r == -1 then Msg2Player('\\0') else Msg2Player(r) end end\n";
            using var output=new MemoryStream();output.Write(Encoding.ASCII.GetBytes(prefix));output.Write(functions);
            output.Write(Encoding.ASCII.GetBytes("\nend\n"));output.Write(script);output.Write(Encoding.ASCII.GetBytes(suffix));return output.ToArray();
        }
        public void Dispose()=>vm.Dispose();
    }
}
