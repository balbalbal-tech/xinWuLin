using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
var source=File.ReadAllBytes(args[0]);var table=GsNpcTemplateCatalog.Parse(source);int checks=0;
void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
void Reject(Action action){checks++;try{action();}catch(Exception e)when(e is InvalidDataException or JsonException or InvalidOperationException or FormatException){return;}throw new Exception("expected rejection");}
byte[] Config(uint id,uint model,string key)=>JsonSerializer.SerializeToUtf8Bytes(new{schema="NEW-ordinary-gs-display-adapters-v1",bindings=new[]{new{prototypeId=id,modelId=model,gsTemplateKey=key,mechanism="gs-base-life-v1"}}});
var combat=New_CanonicalCreatureState.TemplateContracts.Single(x=>x.Template.PrototypeId==1183).Template;
var normal=OrdinaryGsTemplateAdapters.Parse(Config(1183,4058,"无赖"),table);
var binding=normal.Resolve(combat)!;
Check(binding.BaseHp==144&&binding.Source.Cells.Count==54,"full GS life and complete row");
Check(OrdinaryGsTemplateAdapters.InitialHp(binding,MobileBladeRootEnduranceContract.StandardHealth)==144,"legacy source equality");
Check(OrdinaryGsTemplateAdapters.InitialHp(binding,MobileBladeRootEnduranceContract.TargetHealth)==1440,"explicit NEW endurance multiplier");
Reject(()=>OrdinaryGsTemplateAdapters.InitialHp(binding with{BaseHp=145},MobileBladeRootEnduranceContract.StandardHealth));
Reject(()=>OrdinaryGsTemplateAdapters.InitialHp(null,MobileBladeRootEnduranceContract.StandardHealth));
var visual=New_CanonicalCreatureState.TemplateContracts.Single(x=>x.Template.PrototypeId==1116).Template;
// These are explicitly NEW TEST display bindings, not claims that a wild elder is an original rabbit.
// Same production constructor, different configuration only, actual native-backed resource snapshots.
foreach(var key in new[]{"无赖","小灰兔","小白兔"})
{
    var isolated=Path.Combine(Path.GetTempPath(),"ordinary-gs-test-"+Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(Path.Combine(isolated,"CombatTestMap/Resources"));Directory.CreateDirectory(Path.Combine(isolated,"Adventure/Resources"));
    File.WriteAllBytes(Path.Combine(isolated,"CombatTestMap/Resources/npcs.original.txt"),source);
    File.WriteAllBytes(Path.Combine(isolated,"Adventure/Resources/ordinary-gs-template-adapters-v1.json"),Config(1116,4075,key));
    var adapters=OrdinaryGsTemplateAdapters.Load(isolated);var expected=int.Parse(table.RequireUniqueSpawnTemplate(key).Cells[4]);
    using var npc=new New_CanonicalCreatureState(visual,InstGuid.Create(1,25,1),new object(),TimeProvider.System,0,0,0,gsAdapters:adapters);
    var snapshot=npc.Capture();Check(snapshot.ResourceState.Hp==expected&&snapshot.ResourceState.MaxHp==expected,"actual ordinary GS HP "+key);
    Check(snapshot.Configuration==visual&&snapshot.Live&&snapshot.Guid.Uid==visual.SpawnId,"display/identity preserved "+key);
    Check(npc.GsSourceAttributes!.Source.Cells.SequenceEqual(table.RequireUniqueSpawnTemplate(key).Cells),"54 fields retained "+key);
    Check(npc.CombatTargetHealth is null,"noncombat cannot activate legacy battle "+key);
    File.WriteAllBytes(Path.Combine(isolated,"CombatTestMap/Resources/npcs.original.txt"),source[..^1]);
    Reject(()=>OrdinaryGsTemplateAdapters.Load(isolated));
}
using(var fallback=new New_CanonicalCreatureState(visual,InstGuid.Create(1,25,1),new object(),TimeProvider.System,0,0,0))Check(fallback.Capture().ResourceState.Hp==100,"unmapped NEW legacy fallback unchanged");
Reject(()=>new New_CanonicalCreatureState(combat,InstGuid.Create(1,8,1),new object(),TimeProvider.System,0,0,0));
Reject(()=>normal.Resolve(combat with{ModelId=4075}));
foreach(var key in new[]{"","missing-template",null!})Reject(()=>OrdinaryGsTemplateAdapters.Parse(Config(1116,4075,key),table));
Reject(()=>OrdinaryGsTemplateAdapters.Parse(Config(1116,4058,"无赖"),table));
Reject(()=>OrdinaryGsTemplateAdapters.Parse(Config(999999,4075,"无赖"),table));
var json=Encoding.UTF8.GetString(Config(1116,4075,"无赖"));
var entry=JsonDocument.Parse(json).RootElement.GetProperty("bindings")[0].GetRawText();
Reject(()=>OrdinaryGsTemplateAdapters.Parse(Encoding.UTF8.GetBytes("{\"schema\":\"NEW-ordinary-gs-display-adapters-v1\",\"bindings\":["+entry+","+entry+"]}"),table));
Reject(()=>OrdinaryGsTemplateAdapters.Parse(Encoding.UTF8.GetBytes(json.Replace("\"schema\":","\"schema\":\"duplicate\",\"schema\":")),table));
Reject(()=>OrdinaryGsTemplateAdapters.Parse(Encoding.UTF8.GetBytes(json.Replace("gs-base-life-v1","unknown-ai")),table));
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936);var lines=gbk.GetString(source).Split("\r\n");
var duplicate=GsNpcTemplateCatalog.Parse(gbk.GetBytes(gbk.GetString(source)+lines[47]+"\r\n"));
Reject(()=>OrdinaryGsTemplateAdapters.Parse(Config(1116,4075,"无赖"),duplicate));
foreach(var hp in new[]{"","0","-1","1.0","01","2147483648","1000001"})
{
    var modified=lines.ToArray();var cells=modified[47].Split('\t');cells[4]=hp;modified[47]=string.Join('\t',cells);
    Reject(()=>OrdinaryGsTemplateAdapters.Parse(Config(1116,4075,"无赖"),GsNpcTemplateCatalog.Parse(gbk.GetBytes(string.Join("\r\n",modified)))));
}
var load=OrdinaryGsTemplateAdapters.Load(AppContext.BaseDirectory);Check(load.Resolve(combat)!.BaseHp==144,"actual verified resource loader");
Console.WriteLine($"PASS {checks} checks, GS configuration -> actual ordinary native-backed instance HP; combat remains legacy sealed");
