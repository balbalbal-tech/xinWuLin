using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
if(args.Length is <2 or >4)throw new ArgumentException("CONFIGURATION CLIENT_MAPS_DIRECTORY [PACKED_POPULATION] [CLIENT_ASSET_ROOT]");
int checks=0;
void Check(bool ok,string label){checks++;if(!ok)throw new Exception(label);}
void Reject(Action action,string label){bool rejected=false;try{action();}catch(Exception e)when(e is ArgumentException or InvalidDataException or IOException){rejected=true;}Check(rejected,label);}
var catalog=NewConfiguredWorldCatalog.Load(Path.GetFullPath(args[0]),Path.GetFullPath(args[1]));
var temporary=Path.Combine(Path.GetTempPath(),"configured-world-entry-check-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(temporary);
try
{
    string save=Path.Combine(temporary,"fresh");
    string[] valid=["--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config",Path.GetFullPath(args[0]),"--configured-world-assets",temporary,"--configured-world-population",Path.Combine(temporary,"population.json"),"--data-dir",save];
    string[] clientArgs=["--configured-world-profile",NewConfiguredWorldContract.Profile,"--configured-world-config",Path.GetFullPath(args[0]),"--configured-world-population",Path.Combine(temporary,"population.packed.json"),"--configured-world-token-file",Path.Combine(save,NewConfiguredWorldSave.TokenFile)];
    var clientLaunch=NewConfiguredWorldClientOptions.Parse(clientArgs);Check(clientLaunch.Port==9007,"client isolated port");
    Reject(()=>NewConfiguredWorldClientOptions.Parse(clientArgs.Concat(["--mobile-repeated-v1"]).ToArray()),"client mixed old mode refused");
    Reject(()=>NewConfiguredWorldClientOptions.Parse(clientArgs.Concat(["--configured-world-profile",NewConfiguredWorldContract.Profile]).ToArray()),"client duplicate profile refused");
    Reject(()=>NewConfiguredWorldClientOptions.Parse(clientArgs[..^1]),"client token missing value refused");
    if(args.Length>=3){var info=NewConfiguredWorldPopulationInfo.Load(Path.GetFullPath(args[2]));var authority=NewConfiguredPopulationCatalog.Load(Path.GetFullPath(args[2]));Check(info.IdentitySha256==authority.IdentitySha256,"client info matches server population identity");Check(info.Configuration.Entities.Length==authority.AllEntities.Count,"client world-map full population count");}
    var launch=NewConfiguredWorldEntry.Parse(valid);Check(launch.Port==9007&&launch.StartMap is null,"fresh defaults");
    Check(!NewConfiguredWorldEntry.Requested(["--mobile-bootstrap-profile","new-mobile-two-player-equipment-crossmap-v1"]),"old profile untouched");
    Reject(()=>NewConfiguredWorldEntry.Parse(valid.Concat(["--port","0"]).ToArray()),"port0 refused");
    Reject(()=>NewConfiguredWorldEntry.Parse(valid.Concat(["--port","9007","--port","9008"]).ToArray()),"duplicate refused");
    Reject(()=>NewConfiguredWorldEntry.Parse(valid.Concat(["--mobile-blade-root-endurance","true"]).ToArray()),"mixed old profile refused");
    Reject(()=>NewConfiguredWorldEntry.Parse(valid[..^1]),"missing value refused");
    var old=Path.Combine(temporary,"old");Directory.CreateDirectory(old);File.WriteAllText(Path.Combine(old,"old-character.json"),"do-not-touch");
    Reject(()=>{using var refused=new NewConfiguredWorldSave(old,catalog,catalog.PlayableMaps[0].ClientMapId);},"old save refused");
    Check(Directory.GetFiles(old).Length==1&&File.ReadAllText(Path.Combine(old,"old-character.json"))=="do-not-touch","old save unchanged");
    string token;
    using(var store=new NewConfiguredWorldSave(save,catalog,catalog.PlayableMaps[0].ClientMapId))
    {
        token=store.AccessToken;Check(token.Length==64&&store.Authorize(token)&&!store.Authorize(new string('x',64)),"local token");
        Reject(()=>{using var duplicate=new NewConfiguredWorldSave(save,catalog,catalog.PlayableMaps[0].ClientMapId);},"exclusive save lease");
        var next=catalog.Entry(catalog.PlayableMaps.Last().ClientMapId,2,2);store.Commit(next);Check(store.Position==next,"travel persisted");
        Reject(()=>store.Commit(catalog.Entry(catalog.PlayableMaps[0].ClientMapId,1,1)),"epoch rollback refused");
        Reject(()=>store.Commit(next with{X=99999,Z=99999}),"offmesh save refused");
    }
    var statePath=Path.Combine(save,NewConfiguredWorldSave.StateFile);
    var stored=JsonSerializer.Deserialize<NewConfiguredWorldSavedCharacter>(File.ReadAllBytes(statePath),NewConfiguredWorldContract.Json)!;
    stored.Inventory["NEW-test-retained-item"]=7;File.WriteAllBytes(statePath,JsonSerializer.SerializeToUtf8Bytes(stored,NewConfiguredWorldContract.Json));
    using(var resumed=new NewConfiguredWorldSave(save,catalog,catalog.PlayableMaps[0].ClientMapId))
    {Check(resumed.AccessToken==token,"resume same isolated owner");resumed.Commit(catalog.Entry(catalog.PlayableMaps[0].ClientMapId,3,3));}
    stored=JsonSerializer.Deserialize<NewConfiguredWorldSavedCharacter>(File.ReadAllBytes(statePath),NewConfiguredWorldContract.Json)!;
    Check(stored.Inventory["NEW-test-retained-item"]==7,"whole inventory retained");
    var changed=File.ReadAllText(Path.Combine(save,NewConfiguredWorldSave.Marker)).Replace(catalog.IdentitySha256,new string('0',64));File.WriteAllText(Path.Combine(save,NewConfiguredWorldSave.Marker),changed);
    Reject(()=>{using var wrong=new NewConfiguredWorldSave(save,catalog,catalog.PlayableMaps[0].ClientMapId);},"identity mismatch no migration");
    Check(NewConfiguredWorldAssetBudget.MaximumBytes("res://assets/maps/10035_tianboyangfu/map.json")==80*1024*1024,"map35 scoped budget");
    Check(NewConfiguredWorldAssetBudget.MaximumBytes("res://assets/maps/10035_tianboyangfu/rendering.json.gz")==8*1024*1024,"map35 rendering scoped budget");
    Check(NewConfiguredWorldAssetBudget.MaximumBytes("res://assets/maps/10025_quanzhou/map.json")==64*1024*1024,"other map cap unchanged");
    Check(NewConfiguredWorldAssetBudget.MaximumBytes("res://assets/maps/10025_quanzhou/rendering.json.gz")==4*1024*1024,"other rendering cap unchanged");
    Reject(()=>NewConfiguredWorldAssetBudget.Validate("res://assets/maps/10035_tianboyangfu/map.json",new byte[16]),"map35 replacement pin refused");
    Reject(()=>NewConfiguredWorldAssetBudget.MaximumBytes("res://assets/maps/../outside/map.json"),"asset traversal refused");
    if(args.Length==4)
    {
        string clientRoot=Path.GetFullPath(args[3]);
        Check(NewConfiguredWorldAssets.RequiredPresentation(clientRoot) is null,"mandatory actor/font closure present");
        foreach(var row in catalog.PlayableMaps)
        {
            string? missing=NewConfiguredWorldAssets.Missing(row,clientRoot);Check(missing is null,"actual NEW budget+four sidecars+PNG "+row.ClientMapId+":"+missing);
            string path=Path.Combine(clientRoot,"assets","maps",row.ResourceName,"ground.json.gz");
            using var ground=NewMapBundleIdentityContract.ParseSidecar(NewConfiguredWorldAssetBudget.Read(path,row.ResourceDirectory+"/ground.json.gz"));
            var sampler=SourceGroundSampler.FromJson(ground.RootElement);Check(sampler.ShapeCount>=0,"actual client ground parser "+row.ClientMapId);
        }
    }
    var guides=new NewConfiguredWorldTravel(catalog,[]).ForMap(catalog.PlayableMaps[0].ClientMapId).ToArray();
    var page=new NewConfiguredWorldRosterPage(1,0,1,[],guides.Take(24).ToArray(),catalog.PlayableMaps.Select(m=>m.ClientMapId).ToArray());
    Check(FrameCodec.EncodeJson(NewConfiguredWorldContract.Roster,page).Length<65535,"roster page fits frame");
    Console.WriteLine($"PASS {checks} NEW entry/save/option checks; no listener, engine or old save accessed");
}
finally{Directory.Delete(temporary,true);}
