using System.Diagnostics;
using System.Text.Json.Nodes;
using Jianxia2.Server;
using Jianxia2.Shared;

string root=Path.GetFullPath(args.FirstOrDefault()??".");
var tests=new (string Name,Func<Task> Run)[]{("baseline and unchanged compiler provenance over real TCP",Baseline), ("NEW field provenance, actual reward and bounded wire data",Edited), ("tampered, missing and mixed manifest fail closed",InvalidManifest)};
int failed=0;foreach(var test in tests){try{await test.Run();Console.WriteLine("PASS "+test.Name);}catch(Exception ex){failed++;Console.WriteLine("FAIL "+test.Name+": "+ex);}}
Console.WriteLine($"RESULT {tests.Length-failed}/{tests.Length} scenarios, {Check.Assertions} assertions");return failed==0?0:1;
ServerOptions Configure(ServerOptions o,string data)=>o with{UnityRuntime=true,UnityDataDirectory=data,CatalogPath=Path.Combine(root,"client/assets/maps/catalog.json")};
async Task Python(params string[] args)
{
    var start=new ProcessStartInfo("python"){UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=root};foreach(string a in args)start.ArgumentList.Add(a);
    using var process=Process.Start(start)??throw new Exception("Python could not start");var output=process.StandardOutput.ReadToEndAsync();var error=process.StandardError.ReadToEndAsync();await process.WaitForExitAsync();string stdout=await output,stderr=await error;if(process.ExitCode!=0)throw new Exception($"Config compiler failed {process.ExitCode}: {stderr}{stdout}");
}
async Task<string> Build(Fixture f,bool edited=false,bool many=false)
{
    string config=Path.Combine(f.Root,"config"),output=Path.Combine(f.Root,"generated");
    await Python("tools/compile_config_tables.py","init","--config",config);
    if(edited)await Python("-c","""
import csv,sys
from pathlib import Path
root=Path(sys.argv[1])
for table,idkey,id,field,value in [('npcs','charTypeId','1116','name','NEW测试长老'),('quests','questTypeID','1201','rewardExp','77')]:
 p=root/(table+'.csv')
 with p.open(encoding='utf-8',newline='') as f:
  r=csv.DictReader(f);cols=r.fieldnames;rows=list(r)
 for row in rows:
  if row[idkey]==id:row.update({field:value,'origin':'NEW','reason':'Synthetic isolated provenance TCP test'})
 if sys.argv[2]=='many' and table=='npcs':
  for row in rows[:35]:row.update(name=row['name']+'NEW',origin='NEW',reason='Synthetic bounded metadata fixture')
 with p.open('w',encoding='utf-8',newline='') as f:
  w=csv.DictWriter(f,fieldnames=cols,lineterminator='\n');w.writeheader();w.writerows(rows)
""",config,many?"many":"few");
    await Python("tools/compile_config_tables.py","compile","--config",config,"--output",output);return output;
}
async Task CheckWire(Fixture f,string username,string authority,int? changed=null)
{
    await f.Start();await using var p=await f.Peer();var auth=await p.Register(username);
    Check.Equal("unity-source",auth.RuntimeMode,"mode stays separate from value authority");Check.True(auth.Configuration!=null,"auth reports configuration before selecting character");var config=auth.Configuration!;
    Check.Equal(authority,config.ValueAuthority,"actual value authority");Check.Equal("10997606fbcb870f23762487239e6a5fa9f7db72",config.SourceCommit,"pinned original extraction source");
    if(changed is int count)Check.Equal(count,config.ChangedFieldCount,"field-level edit count");
    uint id=await p.Create("ProvenanceRole");var s=await p.Select(id);Check.Equal(config.ConfigSha256,s.Configuration!.ConfigSha256,"auth and world use same config hash");Check.Equal(config.ValueAuthority,s.Configuration.ValueAuthority,"auth and world same authority");
    Check.True(WireJson.Encode(s).Length<FrameCodec.MaxPayload,"bounded configuration metadata fits actual frame");
}
async Task Baseline()
{
    await using(var f=new Fixture()){f.ConfigureOptions=o=>Configure(o,Path.Combine(root,"server/data"));await CheckWire(f,"provenance_baseline","Unity-unmodified",0);}
    await using(var f=new Fixture()){string generated=await Build(f);f.ConfigureOptions=o=>Configure(o,generated);await CheckWire(f,"provenance_unchanged","Unity-unmodified",0);}
}
async Task Edited()
{
    await using(var f=new Fixture(new(){TickSeconds=.05f,MoveSpeed=30,MonsterSpawns=[]}))
    {
        string generated=await Build(f,true);f.ConfigureOptions=o=>Configure(o,generated);await f.Start();await using var p=await f.Peer();var auth=await p.Register("provenance_edited");var provenance=auth.Configuration!;
        Check.Equal("NEW-over-Unity",provenance.ValueAuthority,"edited values explicitly NEW");Check.Equal(2,provenance.ChangedFieldCount,"exact two edited fields");Check.Equal(64,provenance.ConfigSha256.Length,"config identity");Check.Equal(64,provenance.ManifestSha256.Length,"exact verified manifest identity");
        Check.True(provenance.FieldOrigins.Any(x=>x.Table=="npcs"&&x.Id==1116&&x.Field=="name"&&x.Origin=="NEW"),"NPC name NEW field reported");Check.True(provenance.FieldOrigins.Any(x=>x.Table=="quests"&&x.Id==1201&&x.Field=="rewardExp"),"quest reward NEW field reported");Check.True(!provenance.FieldOriginsTruncated,"complete small change list");
        uint id=await p.Create("NewConfiguredRole");await p.Select(id);
        async Task WalkNpc(uint npc){var s=await p.Fresh();var pos=s.Npcs.Single(x=>x.Id==npc).Position;Check.Success(await p.Action(Op.Move,new MoveRequest{Target=pos}),"walk original source NPC");await p.Fresh(s=>s.Players.Single(x=>x.Id==id).Position==pos);}
        await WalkNpc(13154);Check.Success(await p.Action(Op.Quest,new QuestRequest{QuestId="1201",Action="accept",NpcId=13154}),"accept configured quest");await WalkNpc(13420);var dialogue=(await p.Request(Op.Interact,new InteractRequest{NpcId=13420})).Json<NpcDialogue>();Check.Success(await p.Action(Op.Quest,new QuestRequest{QuestId="1201",Action="talk",NpcId=13420,DialogueToken=dialogue.DialogueToken}),"original callback still required");Check.Success(await p.Action(Op.Quest,new QuestRequest{QuestId="1201",Action="claim",NpcId=13420}),"claim configured NEW reward");
        var rewarded=await p.Fresh();Check.Equal(77L,rewarded.Players.Single(x=>x.Id==id).NativeExperience,"actual NEW77 reward consumed");Check.Equal("NEW-over-Unity",rewarded.Configuration!.ValueAuthority,"edited reward never labeled unmodified");
        Check.Success(await p.Action(Op.Move,new MoveRequest{Target=new(-21.231700897216797f,0,-29.521089553833008f)}),"return original birth for inspection travel");await p.Fresh(s=>!s.Players.Single(x=>x.Id==id).Moving);Check.Success(await p.Action(Op.Travel,new TravelRequest{MapId=10025}),"inspect source25/client10025");
        var world=await p.Fresh(s=>s.MapId==10025);Check.Equal("NEW测试长老",world.Npcs.Single(x=>x.Id==24849).Name,"actual NEW NPC name consumed");Check.Equal(provenance.ConfigSha256,world.Configuration!.ConfigSha256,"same provenance across maps");
    }
    await using(var f=new Fixture())
    {
        string generated=await Build(f,true,true);f.ConfigureOptions=o=>Configure(o,generated);await f.Start();await using var p=await f.Peer();var auth=await p.Register("provenance_bounded");Check.True(auth.Configuration!.ChangedFieldCount>32,"large authored change set");Check.Equal(32,auth.Configuration.FieldOrigins.Count,"bounded origin details");Check.True(auth.Configuration.FieldOriginsTruncated,"does not claim a complete truncated list");
        uint id=await p.Create("BoundedConfigRole");var s=await p.Select(id);Check.True(WireJson.Encode(s).Length<FrameCodec.MaxPayload,"bounded native provenance snapshot");
    }
}
async Task InvalidManifest()
{
    await using var f=new Fixture();string generated=await Build(f,true),manifestPath=Path.Combine(generated,"config-manifest.json");byte[] manifest=File.ReadAllBytes(manifestPath);string npcPath=Path.Combine(generated,"unity_npcs.json");byte[] npc=File.ReadAllBytes(npcPath);
    async Task Rejected(string label)=>await Check.Throws<InvalidDataException>(()=>{_ = new GameServer(Configure(new(){DataDirectory=Path.Combine(f.Root,"invalid-save")},generated));return Task.CompletedTask;},label);
    File.AppendAllText(npcPath,"\n");await Rejected("manual output byte edit refused");File.WriteAllBytes(npcPath,npc);
    var edited=JsonNode.Parse(manifest)!;edited["baseline"]!["files"]!["unity_roles.json"]=new string('0',64);File.WriteAllText(manifestPath,edited.ToJsonString());await Rejected("forged baseline refused");
    edited=JsonNode.Parse(manifest)!;edited["configSha256"]=new string('a',64);File.WriteAllText(manifestPath,edited.ToJsonString());await Rejected("mixed config header and file provenance refused");
    edited=JsonNode.Parse(manifest)!;edited["valueAuthority"]="Unity-unmodified";File.WriteAllText(manifestPath,edited.ToJsonString());await Rejected("edited source cannot pretend to be unmodified");
    edited=JsonNode.Parse(manifest)!;edited["outputs"]!.AsObject().Remove("unity_items.json");File.WriteAllText(manifestPath,edited.ToJsonString());await Rejected("incomplete output set refused");
    edited=JsonNode.Parse(manifest)!;edited["outputs"]!["../outside.json"]=new string('a',64);File.WriteAllText(manifestPath,edited.ToJsonString());await Rejected("unlisted path never read");
    File.WriteAllBytes(manifestPath,manifest);File.Move(manifestPath,manifestPath+".removed");await Rejected("edited runtime directory requires manifest");
}
