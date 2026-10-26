using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Reconstructed source-only reader. Original bytes are strict pins; only bounded
// configuration reads are allowed. No original GS binary, actor or dispatch.
internal static class GunsaoSourceConfig
{
    internal const int SourceId=2337, ClientId=11803, ManaCost=1;
    internal const string SourceSha256="fb77640abdaa522b42373d8d7652ed78c9e76a1e2977e20c658bd0aa29db17b0";
    internal const string FunctionsSha256="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    internal const string DamageVector="damage_life_monster,162,162,162,162,162,0,0,0,0,0,0,20,0,100,100";
    private static readonly string[] Categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_COST_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB","SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB"];
    internal static TumoSourceConfiguration Read(int sourceId,int level,ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var(f,s)=PrepareOriginal(sourceId,level,functions,script);
        using var reader=new PrivateReader(f,s);var records=new List<TumoSourceRecord>();
        for(int category=0;category<Categories.Length;category++)
        {
            bool terminated=false;
            for(int index=1;index<=reader.TerminatorIndex(category);index++)
            {
                byte[] value=reader.Query(category,index);
                if(value.Length==1&&value[0]==0){terminated=true;break;}
                if(value.Any(b=>b is <32 or >126))throw new InvalidDataException("gunsao_source_non_ascii");
                records.Add(new(Categories[category],index,Encoding.ASCII.GetString(value)));
            }
            if(!terminated)throw new InvalidDataException("gunsao_source_unterminated");
        }
        return Complete(sourceId,level,records);
    }
    // Nonexecuting existing L1 consumer; legacy Read retains its VM path.
    internal static TumoSourceConfiguration ReadOriginalLiteral(int sourceId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        var(f,s)=PrepareOriginal(sourceId,level,functions,script);
        int maximum=SourceSkillConfiguration.Current.Require(sourceId).MaxLevel
            ??throw new InvalidDataException("gunsao_source_level_domain");
        var records=SourceSkillLiteralReader.ReadLevel(f,s,level,maximum)
            .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToList();
        return Complete(sourceId,level,records);
    }
    private static (byte[] Helper,byte[] Script) PrepareOriginal(int sourceId,int level,
        ReadOnlySpan<byte> functions,ReadOnlySpan<byte> script)
    {
        if(sourceId!=SourceId||level!=1)throw new NotSupportedException("gunsao_source_L1_only");
        byte[] f=Require(functions,7016,FunctionsSha256),s=Require(script,1354,SourceSha256);
        return (f,s);
    }
    private static TumoSourceConfiguration Complete(int sourceId,int level,List<TumoSourceRecord> records)
    {
        var result=new TumoSourceConfiguration(sourceId,level,records.AsReadOnly(),ManaCost);
        Validate(result);return result;
    }
    internal static void Validate(TumoSourceConfiguration value)
    {
        TumoSourceRecord[] exact=[new(Categories[0],1,"skill_sub_skill1_probability,30"),new(Categories[0],2,"skill_sub_skill1_factor,20"),new(Categories[1],1,"cost_mana_point,1"),new(Categories[2],1,"missle_collide_npc_missle,0"),new(Categories[3],1,DamageVector)];
        if(value.SkillId!=SourceId||value.Level!=1||value.ManaPointCost!=ManaCost||value.Records is null||!value.Records.SequenceEqual(exact))throw new InvalidDataException("gunsao_exact_source_configuration");
    }
    // Explicit source-only finite fixture input. This is not an actor attribute
    // producer; a future ordinary adapter must supply its own captured witness.
    internal static int RawL1(Jianxia2.BusinessHost.Training.FactorStats value)
    {
        if(value!=new Jianxia2.BusinessHost.Training.FactorStats(10,10,10,10,10))throw new NotSupportedException("gunsao_explicit_five10_source_fixture_only");
        return Jianxia2.BusinessHost.Training.TrainingArithmetic.Factor(new(value,new(162,162,162,162,162,0,0,0,0),0,0,1));
    }
    private static byte[] Require(ReadOnlySpan<byte> value,int length,string hash)
    {
        if(value.Length!=length||!Convert.ToHexString(SHA256.HashData(value)).Equals(hash,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("gunsao_original_source_identity");
        return value.ToArray();
    }
    private sealed class PrivateReader : IDisposable
    {
        private readonly LuaVm vm;
        private int category, index, reads;
        private byte[]? reply;
        private bool running;
        internal PrivateReader(byte[] functions, byte[] script)
        {
            vm = new LuaVm(Transport, 2 * 1024 * 1024, 100000);
            try
            {
                var loaded = vm.Load(Chunks(functions, script));
                if (!loaded.Success) throw new InvalidDataException("gunsao_configuration_load:" + loaded.Error);
            }
            catch { vm.Dispose(); throw; }
        }
        internal int TerminatorIndex(int category)
        {
            if (category is < 0 or > 5) throw new InvalidOperationException("gunsao_configuration_category_domain");
            return 3; // Exact two BASE records, one row elsewhere, then terminator.
        }
        internal byte[] Query(int category, int index)
        {
            if (running || category is < 0 or > 5 || index < 1 || index > TerminatorIndex(category))
                throw new InvalidOperationException("gunsao_configuration_query_domain");
            this.category = category; this.index = index; reads = 0; reply = null; running = true;
            try
            {
                var result = vm.Run(1);
                if (!result.Success || reads != 3 || reply is null)
                    throw new InvalidDataException("gunsao_configuration_query:" + result.Error);
                return reply.ToArray();
            }
            finally { running = false; }
        }
        private HostReply Transport(HostCall call)
        {
            if (!running || call.Player != 1) throw new NotSupportedException("gunsao_configuration_no_gameplay_context");
            if (call.Operation == 1 && reply is null && call.A == reads + 1 && call.B == 0 && call.C == 0 && call.D == 0)
            {
                reads++;
                return new(call.A switch { 1 => category, 2 => index, 3 => 1, _ => throw new InvalidDataException("gunsao_configuration_argument_count") });
            }
            if (call.Operation == 4 && reads == 3 && reply is null && call.Message.Length is > 0 and <= 319)
            { reply = call.Message.ToArray(); return new(); }
            throw new NotSupportedException("gunsao_configuration_host_operation");
        }
        private static byte[] Chunks(byte[] functions, byte[] script)
        {
            // Compatibility for the original finite tables only. Exact original
            // chunks are inserted unchanged, with their one real Include resolved.
            const string prefix = "function getn(t) return #t end\nfunction floor(x) return (x // 1) | 0 end\n" +
                "function Include(p) if p ~= '\\\\script\\\\skill\\\\skillfunctions.lua' then MissingPinnedInclude() end\n";
            const string suffix = "\nlocal categories={'SKILL_LEVEL_BASE_ATTRIB','SKILL_LEVEL_COST_ATTRIB','SKILL_LEVEL_MISSLE_ATTRIB','SKILL_MAGIC_DAMAGE_ATTRIB','SKILL_MAGIC_STATE_ATTRIB','SKILL_MAGIC_IMME_ATTRIB'}\n" +
                "function OnDeath() local c=GetTask(1); local i=GetTask(2); local l=GetTask(3); local r=GetSkillLevelData(categories[c+1],i,l); if r == -1 then Msg2Player('\\0') else Msg2Player(r) end end\n";
            using var output = new MemoryStream();
            output.Write(Encoding.ASCII.GetBytes(prefix)); output.Write(functions);
            output.Write(Encoding.ASCII.GetBytes("\nend\n")); output.Write(script);
            output.Write(Encoding.ASCII.GetBytes(suffix)); return output.ToArray();
        }
        public void Dispose() => vm.Dispose();
    }
}
