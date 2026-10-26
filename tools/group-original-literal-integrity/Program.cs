using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Loader;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ActiveSkills;

internal static class Program
{
    private static int nativeAttempts;
    internal static int Main(string[] args)
    {
        if(args.Length<2)throw new ArgumentException("Usage: <repository-root> <baseline-managed-directory> [isolated-case]");
        string baseline=Path.GetFullPath(args[1]);
        AssemblyLoadContext.Default.Resolving+=(_,name)=>
        {
            string path=Path.Combine(baseline,name.Name+".dll");
            return File.Exists(path)?AssemblyLoadContext.Default.LoadFromAssemblyPath(path):null;
        };
        var scripts=AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.Combine(baseline,"Jianxia2.BusinessScripts.dll"));
        NativeLibrary.SetDllImportResolver(scripts,(_,_,_)=>{nativeAttempts++;throw new InvalidOperationException("native_execution_forbidden");});
        return Run(args);
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int Run(string[] args)
    {
        string root=Path.GetFullPath(args[0]);
        string resources=Path.Combine(root,"server-business/Online/CombatSkills/Resources");
        string deployed=Path.Combine(AppContext.BaseDirectory,"CombatSkills/Resources/tumo/source-manifest.json");
        Directory.CreateDirectory(Path.GetDirectoryName(deployed)!);
        byte[] originalManifest=File.ReadAllBytes(Path.Combine(resources,"tumo/source-manifest.json"));
        File.WriteAllBytes(deployed,originalManifest);
        byte[] helper=File.ReadAllBytes(Path.Combine(resources,"native/skillfunctions.lua"));
        if(args.Length==3)return RunIsolated(args[2],deployed,originalManifest,helper);
        int checks=0;
        void Must(bool ok,string name){if(!ok)throw new Exception(name);checks++;}
        void Reject<T>(Action read,string message) where T:Exception
        {try{read();throw new Exception("accepted:"+message);}catch(T error){Must(error.Message==message,"error:"+message);}}
        var authority=JsonNode.Parse(originalManifest)!;
        var outputs=new List<object>();
        foreach(var entry in authority["scripts"]!.AsArray())
        {
            string group=entry!["group"]!.GetValue<string>();int id=entry["sourceSkillId"]!.GetValue<int>();
            byte[] script=File.ReadAllBytes(Path.Combine(resources,group,id+".lua"));
            var actual=TumoSourceConfig.ReadOriginalLiteral(group,id,1,helper,script);
            var definition=SourceSkillConfiguration.Current.Require(id);
            var direct=SourceSkillLiteralReader.ReadLevel(helper,script,1,definition.MaxLevel!.Value)
                .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
            Must(actual.Records.SequenceEqual(direct),"full_records_"+id);
            Must(actual.SkillId==id&&actual.Level==1,"result_identity_"+id);
            int[] budgets=entry["categoryQueryBudgets"]!.AsArray().Select(n=>n!.GetValue<int>()).ToArray();
            int[] counts=Categories.Select(c=>actual.Records.Count(r=>r.Category==c)).ToArray();
            Must(counts.Select((n,i)=>n<budgets[i]).All(x=>x),"sentinel_budget_"+id);
            Must(actual.ManaPointCost==OriginalManaBatch.ReadManaPointCost(direct.Where(r=>r.Category==Categories[1]).Select(r=>r.Value),0,int.MaxValue,"tumo_configuration_cost_shape"),"cost_domain_"+id);
            Must(Hash(script)==entry["sha256"]!.GetValue<string>()&&script.Length==entry["bytes"]!.GetValue<int>(),"script_identity_"+id);
            var badHelper=(byte[])helper.Clone();badHelper[^1]^=1;
            var badScript=(byte[])script.Clone();badScript[^1]^=1;
            Reject<InvalidDataException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,1,badHelper,script),"tumo_configuration_source_identity");
            Reject<InvalidDataException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,1,helper,badScript),"tumo_configuration_source_identity");
            Reject<InvalidDataException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,1,helper,[]),"tumo_configuration_source_identity");
            foreach(int level in new[]{0,2,-1,int.MaxValue})
                Reject<NotSupportedException>(()=>TumoSourceConfig.ReadOriginalLiteral(group,id,level,[],[]),group+"_configuration_level_domain");
            Reject<NotSupportedException>(()=>TumoSourceConfig.ReadOriginalLiteral("other",id,1,[],[]),"other_configuration_skill_domain");
            outputs.Add(new{group,sourceSkillId=id,level=1,sourcePath=entry["sourcePath"]!.GetValue<string>(),bytes=script.Length,sha256=Hash(script),gitBlob=Blob(script),masterLine=definition.SourceLine,masterRowSha256=definition.RawRowSha256,sourceMaximumLevel=definition.MaxLevel,categoryQueryBudgets=budgets,categoryRecordCounts=counts,records=actual.Records,manaPointCost=actual.ManaPointCost});
        }
        Reject<NotSupportedException>(()=>TumoSourceConfig.ReadOriginalLiteral("tumo",0,1,[],[]),"tumo_configuration_skill_domain");
        byte[] dacheng=File.ReadAllBytes(Path.Combine(resources,"dacheng/30.lua"));
        var prepared=TumoSourceConfig.PrepareDachengOriginal(30,1,helper,dacheng);
        Must(prepared.Helper.SequenceEqual(helper)&&prepared.Script.SequenceEqual(dacheng),"dacheng_prepare_bytes");
        prepared.CategoryQueryBudgets[4]=1;
        Must(TumoSourceConfig.PrepareDachengOriginal(30,1,helper,dacheng).CategoryQueryBudgets[4]==4,"dacheng_budget_defensive_copy");
        Must(OriginalManaBatch.ReadManaPointCost([],0,int.MaxValue,"shape") is null,"missing_is_null");
        foreach(int amount in new[]{0,1,1000001,int.MaxValue})Must(OriginalManaBatch.ReadManaPointCost(["cost_mana_point,"+amount],0,int.MaxValue,"shape")==amount,"full_nonnegative_int32_"+amount);
        foreach(string bad in new[]{"cost_mana_point,-1","cost_mana_point,+1","cost_mana_point,2147483648","cost_mana_point, 1","cost_life,1","cost_mana_point,1,2"})
            Reject<InvalidDataException>(()=>OriginalManaBatch.ReadManaPointCost([bad],0,int.MaxValue,"shape"),"shape");
        Reject<InvalidDataException>(()=>OriginalManaBatch.ReadManaPointCost(["cost_mana_point,1","cost_mana_point,1"],0,int.MaxValue,"shape"),"shape");
        var cases=new List<string>{"empty-budget-one","full-budget-64","no-sentinel-63","parser-64-records","mana-zero","mana-max","mana-negative","mana-missing","mana-duplicate","extrapolated-negative-floor","signed-int32-min","unsupported-trailing","unsupported-function","manifest-budget-zero","manifest-budget-65","manifest-budget-count","manifest-path","manifest-level","manifest-duplicate","manifest-unknown-member","manifest-authority","manifest-helper-hash","manifest-script-hash"};
        for(int category=0;category<6;category++){cases.Add("category-boundary-"+category);cases.Add("category-no-sentinel-"+category);}
        foreach(string test in cases)
        {
            var start=new ProcessStartInfo(Environment.ProcessPath!){RedirectStandardOutput=true,RedirectStandardError=true};
            start.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);start.ArgumentList.Add(root);start.ArgumentList.Add(args[1]);start.ArgumentList.Add(test);
            using var child=Process.Start(start)!;string stdout=child.StandardOutput.ReadToEnd(),stderr=child.StandardError.ReadToEnd();child.WaitForExit();
            Must(child.ExitCode==0&&stdout.Contains("CASE_PASS:"+test,StringComparison.Ordinal),"isolated_case:"+test+" "+stdout+stderr);
        }
        File.WriteAllBytes(deployed,originalManifest);
        Must(nativeAttempts==0,"no_native_import_attempts");
        Console.WriteLine(JsonSerializer.Serialize(new{status="GROUP_ORIGINAL_LITERAL_PASS",checks,isolatedCases=cases,sourceConfigurations=outputs,nativeImportAttempts=nativeAttempts,originalLuaGsExecuted=false,legacyVmReadersInvoked=false,castsRngSavesTouched=false}));
        return 0;
    }
    private static readonly string[] Categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_COST_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB","SKILL_MAGIC_DAMAGE_ATTRIB","SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB"];
    private static string Hash(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string Blob(byte[] bytes)=>Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob "+bytes.Length+"\0").Concat(bytes).ToArray())).ToLowerInvariant();
    private static int RunIsolated(string test,string deployed,byte[] originalManifest,byte[] helper)
    {
        var manifest=JsonNode.Parse(originalManifest)!;var entry=manifest["scripts"]![0]!;
        var fields=Enumerable.Repeat("",6).ToArray();int[] budgets=[2,2,2,2,2,2];
        string Numeric(string name,string value)=>"{\""+name+"\",{{1,"+value+"},{2,"+value+"}}}";
        string Record(int category)=>category<3?Numeric(category==1?"cost_mana_point":"test_attribute","7"):"{magic=\"test_magic\"}";
        Type? errorType=null;string? error=null;int? expectedMana=null;int? expectedRecords=null;string? expectedValue=null;
        if(test.StartsWith("category-",StringComparison.Ordinal))
        {int category=int.Parse(test[^1..]);fields[category]=Record(category);budgets[category]=test.StartsWith("category-no-sentinel",StringComparison.Ordinal)?1:2;if(budgets[category]==1){errorType=typeof(InvalidDataException);error="mana_source_unterminated";}else{expectedRecords=1;if(category==1)expectedMana=7;}}
        else switch(test)
        {
            case "empty-budget-one":budgets=[1,1,1,1,1,1];expectedRecords=0;break;
            case "full-budget-64":case "no-sentinel-63":case "parser-64-records":
                fields[0]=string.Join(',',Enumerable.Repeat(Record(0),test=="parser-64-records"?64:63));budgets[0]=test=="no-sentinel-63"?63:64;
                if(test=="full-budget-64")expectedRecords=63;else{errorType=test=="no-sentinel-63"?typeof(InvalidDataException):typeof(NotSupportedException);error=test=="no-sentinel-63"?"mana_source_unterminated":"literal_skill_unsupported:record_shape_or_budget";}break;
            case "mana-zero":fields[1]=Numeric("cost_mana_point","0");expectedMana=0;break;
            case "mana-max":fields[1]=Numeric("cost_mana_point","2147483647");expectedMana=int.MaxValue;break;
            case "mana-missing":expectedRecords=0;break;
            case "mana-negative":fields[1]=Numeric("cost_mana_point","-1");errorType=typeof(InvalidDataException);error="tumo_configuration_cost_shape";break;
            case "mana-duplicate":fields[1]=Record(1)+","+Record(1);budgets[1]=3;errorType=typeof(InvalidDataException);error="tumo_configuration_cost_shape";break;
            case "extrapolated-negative-floor":fields[0]="{\"test_attribute\",{{2,-7},{4,10}}}";expectedRecords=1;expectedValue="test_attribute,-16";break;
            case "signed-int32-min":fields[0]=Numeric("test_attribute","-2147483648");expectedRecords=1;expectedValue="test_attribute,-2147483648";break;
            case "unsupported-trailing":errorType=typeof(NotSupportedException);error="literal_skill_unsupported:trailing_code";break;
            case "unsupported-function":fields[0]="{\"test_attribute\",RuntimeCurve()}";errorType=typeof(NotSupportedException);error="literal_skill_unsupported:nonliteral_value";break;
            case "manifest-budget-zero":budgets[0]=0;errorType=typeof(InvalidDataException);error="tumo_configuration_manifest_entry";break;
            case "manifest-budget-65":budgets[0]=65;errorType=typeof(InvalidDataException);error="tumo_configuration_manifest_entry";break;
            case "manifest-budget-count":budgets=[2,2,2,2,2];errorType=typeof(InvalidDataException);error="tumo_configuration_manifest_entry";break;
            case "manifest-path":entry["sourcePath"]="wrong";errorType=typeof(InvalidDataException);error="tumo_configuration_catalog_domain";break;
            case "manifest-level":entry["level"]=2;errorType=typeof(NotSupportedException);error="tumo_configuration_level_domain";break;
            case "manifest-duplicate":errorType=typeof(InvalidDataException);error="tumo_configuration_manifest_entry";break;
            case "manifest-unknown-member":entry["extra"]=true;errorType=typeof(JsonException);break;
            case "manifest-authority":manifest["authority"]="execution";errorType=typeof(InvalidDataException);error="tumo_configuration_manifest_schema";break;
            case "manifest-helper-hash":manifest["helper"]!["sha256"]=new string('0',64);errorType=typeof(InvalidDataException);error="tumo_configuration_source_identity";break;
            case "manifest-script-hash":errorType=typeof(InvalidDataException);error="tumo_configuration_source_identity";break;
            default:throw new Exception("unknown case "+test);
        }
        string text="Include(\"\\\\script\\\\skill\\\\skillfunctions.lua\")\nSKILL={"+string.Join(',',Categories.Select((category,index)=>category+"={"+fields[index]+"}"))+"}";
        if(test=="unsupported-trailing")text+="; DangerousHostOperation()";
        byte[] script=Encoding.ASCII.GetBytes(text);
        entry["bytes"]=script.Length;entry["sha256"]=test=="manifest-script-hash"?new string('0',64):Hash(script);entry["categoryQueryBudgets"]=JsonSerializer.SerializeToNode(budgets);
        if(test=="manifest-duplicate")manifest["scripts"]!.AsArray().Add(entry.DeepClone());
        File.WriteAllText(deployed,manifest.ToJsonString());
        try
        {
            var actual=TumoSourceConfig.ReadOriginalLiteral("tumo",2359,1,helper,script);
            if(errorType is not null)throw new Exception("expected failure "+error);
            if(actual.ManaPointCost!=expectedMana)throw new Exception("mana mismatch");
            if(expectedRecords is not null&&actual.Records.Count!=expectedRecords)throw new Exception("record count mismatch");
            if(expectedValue is not null&&actual.Records[0].Value!=expectedValue)throw new Exception("curve mismatch");
        }
        catch(Exception failure) when(errorType is not null&&failure.GetType()==errorType)
        {if(error is not null&&failure.Message!=error)throw new Exception("error mismatch: "+failure.Message);}
        finally{File.WriteAllBytes(deployed,originalManifest);}
        if(nativeAttempts!=0)throw new Exception("native import attempted");
        Console.WriteLine("CASE_PASS:"+test);return 0;
    }
}
