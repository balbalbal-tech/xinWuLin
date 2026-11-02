using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
using G=XinWuLin.GenericNewQuest;
if(args.Length!=2)throw new Exception("base config directory; new six config file");
byte[] Read(string f)=>File.ReadAllBytes(Path.Combine(args[0],f));
var input=NewGuide1206BindingInput.Compile(File.ReadAllBytes(args[1]),Read("npc-readonly-source.v1.json.gz"),Read("talk-family-source-dialogue.v1.json"),Read("talk-kill-source-dialogue.v1.json"));
G.Deployment Load(ReadOnlyMemory<byte> json,string sha){using var d=JsonDocument.Parse(json);return G.Deployment.Load(json.ToArray(),sha,d.RootElement.GetProperty("registrySha256").GetString()!);}
var full=Load(input.DeploymentJson,input.DeploymentIdentity);var four=Load(input.FourTaskPresentation.DeploymentJson,input.FourTaskPresentation.DeploymentIdentity);var b=new NewGuide1206Binding(input,full);
var checks=new List<string>();void Check(bool ok,string n){if(!ok)throw new Exception(n);checks.Add(n);}void Reject(Action a,string n){try{a();}catch(InvalidDataException){checks.Add(n);return;}throw new Exception("not rejected "+n);}
Check(b.QuestIds.SequenceEqual(new uint[]{1206,1209}),"exact two guide keys");
NewGuide1206Binding.RequireExtension(four,full);checks.Add("unchanged original four source hashes");
var talk=NewTalkFamilyBinding.CompileComposite(input.FourTaskPresentation,four).WithGuide1206(full);var kill=NewKillTaskBinding.CompileComposite(input.FourTaskPresentation,four).WithGuide1206(full);
Check(ReferenceEquals(talk.Deployment,full)&&ReferenceEquals(kill.Deployment,full)&&ReferenceEquals(b.Deployment,full),"single full deployment shared by three binders");
foreach(uint id in new uint[]{1206,1209}){
 var d=b.Get(id);Check(d.Quest.Id==id&&d.Quest.Experience==650,"selected quest source "+id);
 Check(d.Pages.Length==7&&d.Pages.Select(x=>x.QuestId).All(x=>x==id),"seven selected-quest pages "+id);
 Check(d.Pages.Select(x=>x.DialogueId).SequenceEqual(Enumerable.Range(0,7).Select(i=>id*1000+100+(uint)i)),"original continuous dialogue ids "+id);
 Check(d.Publisher.Identity.SpawnId==(id==1206?13421u:13422u),"selected publisher "+id);
 Check(b.RequireSourceNpc(id,d.Publisher.Identity)==d.Publisher,"own publisher admitted "+id);
 Reject(()=>b.RequireSourceNpc(id,b.Get(id==1206?1209u:1206u).Publisher.Identity),"other guide publisher denied "+id);
}
foreach(uint id in new uint[]{0,1204,1208,1210})Reject(()=>b.Get(id),"unreviewed guide denied "+id);
Reject(()=>new NewGuide1206Binding(input,four),"four-task deployment denied");
Reject(()=>NewGuide1206Binding.RequireExtension(full,full),"non-four baseline denied");
Check(b.Get(1206).Pages[0].TextSha256==b.Get(1209).Pages[0].TextSha256&&b.Get(1206).Pages[0].DialogueId!=b.Get(1209).Pages[0].DialogueId,"same text never aliases dialogue identity");
Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_SOURCE_LINKED_BINDER_ONLY",checks}));
