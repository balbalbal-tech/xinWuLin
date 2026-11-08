using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Client.Business;
string root=args[0],baseRoot=args[1],scratch=Path.Combine(Path.GetTempPath(),"map518-startup-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(scratch);int checks=0;
void Check(bool value,string why){checks++;if(!value)throw new Exception(why);}
void Reject(Action a){bool caught=false;try{a();}catch(Exception e)when(e is ArgumentException or InvalidDataException){caught=true;}Check(caught,"must reject");}
try
{
 var original=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(File.ReadAllBytes(Path.Combine(root,"config/configured-world/maps.v1.json")),NewConfiguredWorldContract.Json)!;
 var c=original with{Maps=original.Maps.Where(m=>m.ClientMapId is 1 or 518).ToArray()};
 string cfg=Path.Combine(scratch,"maps.json"),selection=Path.Combine(root,"tests/Map518SourceContract/selection.json"),pop=Path.Combine(baseRoot,"config/new-configured-world/population.packed.v1.json"),maps=Path.Combine(scratch,"assets/maps");
 File.WriteAllBytes(cfg,JsonSerializer.SerializeToUtf8Bytes(c,NewConfiguredWorldContract.Json));
 byte[] nav=File.ReadAllBytes(Path.Combine(baseRoot,"client/assets/maps/10001_wulingmeng/navigation.json.gz"));
 Directory.CreateDirectory(Path.Combine(maps,"10001_wulingmeng"));File.WriteAllBytes(Path.Combine(maps,"10001_wulingmeng/navigation.json.gz"),nav);
 string[] common={"--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config",cfg,"--configured-world-population",pop};
 var client=common.Concat(new[]{"--configured-world-token-file",Path.Combine(scratch,"not-read-token")}).ToArray();
 var server=common.Concat(new[]{"--configured-world-assets",scratch,"--data-dir",Path.Combine(scratch,"not-created-save")}).ToArray();
 string[] Opt(string[] a)=>a.Concat(new[]{NewConfiguredMapSourceContracts.LaunchOption,selection}).ToArray();
 Check(NewConfiguredWorldClientOptions.Parse(client).SourceContracts is null,"client default");Check(NewConfiguredWorldEntry.Parse(server).SourceContracts is null,"server default");
 var launch=NewConfiguredWorldEntry.Parse(Opt(server));Check(launch.SourceContracts==selection,"server selected");
 int reads=0;var input=NewConfiguredWorldClientInputs.Load(Opt(client),(row,name)=>{Check(row.ClientMapId==1&&name=="navigation.json.gz","only native-ready snapshot");reads++;return nav;});
 var catalog=NewConfiguredWorldCatalog.LoadWithSourceContracts(launch.Configuration,Path.Combine(launch.Assets,"assets/maps"),launch.SourceContracts!);
 Check(reads==1&&input.Options.SourceContracts==selection,"real client explicit inputs");Check(input.CatalogSha256==catalog.IdentitySha256,"real client/server startup agreement");
 var legacy=NewConfiguredWorldClientInputs.Load(client,(_,_)=>throw new Exception("legacy must not read navigation"));Check(legacy.CatalogSha256==NewConfiguredWorldCatalog.Load(cfg,maps).IdentitySha256,"legacy startup preserved");Check(legacy.CatalogSha256!=input.CatalogSha256,"one-sided opt-in rejected by existing join equality");
 var join=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"fixture","fixture",input.CatalogSha256,"");
 var decoded=JsonSerializer.Deserialize<NewConfiguredWorldJoinRequest>(JsonSerializer.SerializeToUtf8Bytes(join,NewConfiguredWorldContract.Json),NewConfiguredWorldContract.Json)!;
 Check(decoded.CatalogSha256==catalog.IdentitySha256,"existing join field carries selected identity");
 Reject(()=>catalog.RequirePlayable(518));Check(!Directory.Exists(Path.Combine(scratch,"not-created-save")),"no store created");
 foreach(var a in new[]{client,server})
 {
  bool isClient=ReferenceEquals(a,client);void Parse(string[] x){if(isClient)NewConfiguredWorldClientOptions.Parse(x);else NewConfiguredWorldEntry.Parse(x);}
  Reject(()=>Parse(Opt(a).Concat(new[]{NewConfiguredMapSourceContracts.LaunchOption,selection}).ToArray()));
  Reject(()=>Parse(a.Concat(new[]{NewConfiguredMapSourceContracts.LaunchOption,"relative.json"}).ToArray()));
  Reject(()=>Parse(Opt(a).Concat(new[]{NewConfiguredNpcReadProtocol.SourceOption,Path.Combine(scratch,"npc.json")}).ToArray()));
 }
 Console.WriteLine(JsonSerializer.Serialize(new{status="PASS_REAL_STARTUP_INPUTS_NO_HOST_OR_MAP_OPEN",checks,catalogIdentity=catalog.IdentitySha256,playableMaps=catalog.PlayableMaps.Select(x=>x.ClientMapId),mapOpened=false}));
}
finally{Directory.Delete(scratch,true);}
