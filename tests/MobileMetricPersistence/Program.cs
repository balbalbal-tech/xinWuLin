using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.Actors;
using System.Reflection;
string root=args[0],run=args[1],idle=args[2],output=args[3];Directory.CreateDirectory(output);int checks=0;void Check(bool v,string s){checks++;if(!v)throw new Exception(s);}string Hash(string p)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)));
var projection=MobileBootstrapLaunch.ReadProjection(Path.Combine(root,"docs/mobile-bootstrap-godot/godot-static-projection.json"));
BusinessServerOptions Options(string save)=>new(Path.Combine(root,"server-business/ModernLua/data/npc-learning"),save,"/tmp/jianxia-runtime-dependencies-20261014/maps/maps_s.pak",0,AdventureNavigationPath:Path.Combine(root,"server-business/Online/Adventure/Resources/quanzhou-navigation.json.gz"),MobileBootstrap:new(projection,Audience:MobileBootstrapAudience.GodotSingleHeroMetricAdmission));
foreach(int offset in new[]{0,2})
{
 var point=new MetricPoint(MetricProjection.AnchorX+(offset+.5)*.32/65536,MetricProjection.AnchorZ);
 Check(MetricProjection.TryBusinessMirror(point,out var mirror)&&mirror.XQ16==1607L*65536+offset+1,"versioned half tie rounds away from zero rather than ToEven");
}
foreach(int frame in new[]{1,180})
{
 string path=Path.Combine(run,"failure-"+frame),file=Path.Combine(path,"business-world.json"),hash=Hash(file);await using var host=new BusinessServer(Options(path));var rec=host.Store.State.MobileMetricRecords.Values.Single();var node=JsonNode.Parse(File.ReadAllText(file))!["MobileMetricRecords"]!.AsObject().First().Value!;
 Check(rec.XBits==node["XBits"]!.GetValue<string>()&&rec.ZBits==node["ZBits"]!.GetValue<string>(),"failed save reload last durable canonical bits");Check(Hash(file)==hash,"reload leaves last durable unchanged");
}
string source=File.ReadAllText(Path.Combine(run,"private-save/business-world.json"));
foreach(string key in new[]{"PolicySha256","GlobalR","XBits","FacingXBits","missing-counter","Idle18C4","MaxMp","Hp"})
{
 var node=JsonNode.Parse(source)!;var rec=node["MobileMetricRecords"]!.AsObject().First().Value!;
 switch(key){case "PolicySha256":rec[key]="unknown";break;case "GlobalR":rec[key]=0;break;case "XBits":rec[key]="7ff8000000000000";break;case "FacingXBits":rec[key]="7ff0000000000000";break;case "missing-counter":rec["Resources"]!.AsObject().Remove("Counter18D4");break;case "Idle18C4":rec["Resources"]![key]=182;break;case "MaxMp":rec["Resources"]![key]=1000001;break;case "Hp":rec["Resources"]![key]=0;break;}
 string path=Path.Combine(output,key);Directory.CreateDirectory(path);string file=Path.Combine(path,"business-world.json");File.WriteAllText(file,node.ToJsonString());string hash=Hash(file);bool rejected=false;try{await using var host=new BusinessServer(Options(path));}catch(Exception e)when(e is InvalidDataException or System.Text.Json.JsonException){rejected=true;}Check(rejected&&Hash(file)==hash,"invalid persisted field refuses without rewrite "+key);
}
// Supporting store-level named migration of an actual previously authenticated idle save.
string migration=Path.Combine(output,"migration");Directory.CreateDirectory(migration);File.Copy(Path.Combine(idle,"private-save/business-world.json"),Path.Combine(migration,"business-world.json"));
await using(var host=new BusinessServer(Options(migration)))
{
 var before=host.Store.State.MobileRuntimeRecords.Values.First();uint id=before.CharacterId;var record=host.Store.EnrollMobileMetric(id);Check(record.Migration=="idle-fixed1e6-to-binary64-v1","named migration");Check(MobileMetricStorePolicy.Point(record)==MetricProjection.ImportInitialFixedMillion(before.MetricXMillionths,before.MetricZMillionths),"exact stored fixed1e6 import");Check(!host.Store.State.MobileRuntimeRecords.ContainsKey(id)&&host.Store.State.MobileMetricRecords.ContainsKey(id),"single combined branch after migration");Check(record.Resources.Hp==before.Hp&&record.Resources.Mp==before.Mp&&record.Resources.Third==before.ThirdResource,"migration resources preserved");
 var nav=MetricNavigation.Load(Options(migration).AdventureNavigationPath!);using var reg=new NewMobileRuntimeRegistry(nav);var pos=MobileMetricStorePolicy.Point(record);var mirror=MobileMetricStorePolicy.Mirror(pos);var h=reg.PrepareMetric(new("supporting-test",id.ToString(),record.CharacterGeneration,"test-peer",1,record.Resources.Hp,record.Resources.MaxHp,mirror.XQ16,mirror.YQ16),pos,MobileMetricStorePolicy.Facing(record),1,record.Resources.ToRuntime());reg.Publish(h);
 object Read(object o,string f)=>o.GetType().GetField(f,BindingFlags.Instance|BindingFlags.NonPublic|BindingFlags.Public)!.GetValue(o)!;var roots=(Array)Read(reg,"roots");var owner=(FiniteWalkAuthority)Read(roots.GetValue(1)!,"Authority");var prior=reg.Capture(h);
 foreach(Action forbidden in new Action[]{()=>owner.ContinueHeldFiniteHeartbeatAndApply(null!,null!),()=>owner.ContinueHeldPrefixAndApply(null!),()=>owner.Enqueue(new Recovered_RawNpcCommand(2,0,0,0,0,0)),()=>owner.Apply(null)}){bool no=false;try{forbidden();}catch(InvalidOperationException){no=true;}Check(no,"native authority entry unavailable in metric mode before source mutation");}
 Check(reg.Capture(h).RootRevision==prior.RootRevision&&reg.Capture(h).QueueMutationVersion==prior.QueueMutationVersion,"forbidden native calls did not stamp or pop");
}
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new{status="PASS",checks,scope="durable failure reload, invalid record refusal, supporting store-level named migration"}));
