using System.Diagnostics;
using System.Security.Cryptography;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
SourceIdentity.Verify();
string repo=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]);
if(Directory.Exists(fresh)||File.Exists(fresh))throw new IOException("fresh_only");Directory.CreateDirectory(fresh);
int checks=0;void Check(string label,bool ok){if(!ok)throw new InvalidDataException(label);Console.WriteLine($"PASS {++checks} {label}");}
void Refused(string label,Func<bool> f){bool rejected;try{rejected=!f();}catch(InvalidDataException){rejected=true;}catch(ObjectDisposedException){rejected=true;}Check(label,rejected);}
string config=Path.Combine(repo,"config/new-configured-world");
var startup=NewDefaultGenericQuestStartup.LoadGuides1206And1209(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
var reviewed=NewGuide1267SourceBinding.Compile(File.ReadAllBytes(Path.Combine(repo,"config/reviewed-task-candidates/guide1267-1269-admission.v1.json")),File.ReadAllBytes(Path.Combine(config,"npc-readonly-source.v1.json.gz")));
var selector=new NewDefault1267WorldSelection(startup,reviewed);
var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(repo,"config/configured-world/maps.NEW168-170.v1.json"),Path.Combine(repo,"client/assets/maps"),NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
string policy=Path.Combine(config,"quest1201-new-policy.v1.json"),registry=Path.Combine(config,"all31-monster-registry.v1.json");
var factory=new NewDefault1267CharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,selector);
var oldFactory=new NewOrdinaryCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup);
Check("distinct factory identities",factory.Identity!=oldFactory.Identity);
string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
using var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(fresh,"selected22"),factory,credential);
using var oldDirectory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(fresh,"control14"),oldFactory,credential);
(NewCharacterManagementLease manager,NewCharacterDirectoryListing list,NewCharacterDirectoryRow row,INewCharacterRootSession game) Create(NewOrdinaryCharacterDirectory d,string name)
{
 var m=d.Authenticate(credential);var empty=d.List(m);var permit=d.PrepareCreate(m,empty.Revision,Guid.NewGuid(),name,3);d.ConfirmCreate(m,permit);var list=d.List(m);var row=list.Rows.Single();return(m,list,row,d.OpenGameplay(m,d.Select(m,list.Revision,row.SlotId)));
}
var a=Create(directory,"同根授权核验");var game=a.game;var save=game.WorldSave;
var b=Create(oldDirectory,"旧档对照核验");using var oldGame=b.game;var oldSave=oldGame.WorldSave;
string separate=Path.Combine(fresh,"unselected22");var separatePolicy=factory.CreatePolicy("另根授权核验",3);factory.Create(separate,separatePolicy);using var other=factory.Open(separate,separatePolicy);
using var stream=new MemoryStream();using var foreignStream=new MemoryStream();
NewOrdinaryCharacterSelectionAuthorization NewAuth()=>new(directory,a.manager,game,stream,a.list,a.row);
var auth=NewAuth();var initial=save.Aggregate.Read();long generation=save.ConnectionGeneration;
Check("real selected22 fresh unbound",save.Aggregate.IsDefault1267Profile&&save.OwnerLease is null&&initial.DerivedLevel==1&&initial.TotalExperience==0);
Check("real old14 null selector",oldSave.Default1267Selection is null&&!oldSave.Aggregate.IsDefault1267Profile&&oldSave.OwnerLease is null);
// Every call below uses the production authorization entry, not direct Consume.
// This process invokes sequentially: it preserves the actual Host auth->Bind gate,
// it does not claim to test arbitrary concurrent callers or transport authentication.
var gate=new object();bool Authorize(NewConfiguredManualLevelWorldSave target,NewOrdinaryCharacterSelectionAuthorization proof,Stream transport,string? id,string token){lock(gate)return target.AuthorizeDirectorySelection(proof,transport,id!,token);}
Check("wrong transport",!Authorize(save,auth,foreignStream,auth.Result.SelectionId,""));
Check("wrong selection",!Authorize(save,auth,stream,"foreign18-selection",""));
string actualToken=File.ReadAllText(Directory.GetFiles(Path.Combine(fresh,"selected22"),NewConfiguredManualLevelWorldSave.TokenFile,SearchOption.AllDirectories).Single()).Trim();
Check("22 actual root token route rejected",!save.Authorize(actualToken));
Check("token cannot replace selected handoff",!Authorize(save,auth,stream,auth.Result.SelectionId,actualToken));
Check("wrong actual22 save",!Authorize(other.WorldSave,auth,stream,auth.Result.SelectionId,""));
Check("wrong actual14 profile save",!Authorize(oldSave,auth,stream,auth.Result.SelectionId,""));
Check("rejects preserve unbound roots",save.OwnerLease is null&&other.WorldSave.OwnerLease is null&&oldSave.OwnerLease is null&&save.ConnectionGeneration==generation&&save.Aggregate.Read().AggregateSha256==initial.AggregateSha256);
Check("actual WorldSave same owner authorization",Authorize(save,auth,stream,auth.Result.SelectionId,""));var lease=save.OwnerLease;
Check("actual lease and session generation",lease is not null&&save.ConnectionGeneration==checked(initial.ConnectionGeneration+1));
Check("bind does not invent durable generation commit",save.Aggregate.Read().AggregateSha256==initial.AggregateSha256&&save.Aggregate.Read().ConnectionGeneration==initial.ConnectionGeneration);
Check("one use cannot rebind",!Authorize(save,auth,stream,auth.Result.SelectionId,"")&&ReferenceEquals(lease,save.OwnerLease));
var oldAuth=new NewOrdinaryCharacterSelectionAuthorization(oldDirectory,b.manager,oldGame,stream,b.list,b.row);var oldInitial=oldSave.Aggregate.Read();
Check("old14 selected route succeeds",Authorize(oldSave,oldAuth,stream,oldAuth.Result.SelectionId,"")&&oldSave.OwnerLease is not null&&oldSave.ConnectionGeneration==oldInitial.ConnectionGeneration+1);
string oldToken=File.ReadAllText(Directory.GetFiles(Path.Combine(fresh,"control14"),NewConfiguredManualLevelWorldSave.TokenFile,SearchOption.AllDirectories).Single()).Trim();Check("old14 existing token route remains",oldSave.Authorize(oldToken));
// Real Stopwatch timeout. No injected clock/backdating/field mutation.
var timeout=NewAuth();var wait=Stopwatch.StartNew();Thread.Sleep(TimeSpan.FromMilliseconds(15100));Check("real15s elapsed",wait.Elapsed>TimeSpan.FromSeconds(15));
Check("real expired selection rejected",!Authorize(save,timeout,stream,timeout.Result.SelectionId,"")&&ReferenceEquals(lease,save.OwnerLease));
var retired=NewAuth();game.Dispose();
Refused("retired gameplay authorization rejected",()=>Authorize(save,retired,stream,retired.Result.SelectionId,""));
var currentList=directory.List(a.manager);var replacement=directory.OpenGameplay(a.manager,directory.Select(a.manager,currentList.Revision,a.row.SlotId));var current=replacement.WorldSave;
Check("replacement starts unbound",current.OwnerLease is null);
Check("old handoff cannot bind replacement",!Authorize(current,retired,stream,retired.Result.SelectionId,""));
var replacementAuth=new NewOrdinaryCharacterSelectionAuthorization(directory,a.manager,replacement,stream,currentList,a.row);
Check("new selected owner still usable",Authorize(current,replacementAuth,stream,replacementAuth.Result.SelectionId,"")&&current.OwnerLease is not null);
var directoryRetired=new NewOrdinaryCharacterSelectionAuthorization(directory,a.manager,replacement,stream,currentList,a.row);replacement.Dispose();directory.Dispose();
Refused("retired directory authorization rejected",()=>Authorize(current,directoryRetired,stream,directoryRetired.Result.SelectionId,""));
Console.WriteLine($"WORLD_SAVE_ACTUAL_AUTHORIZATION_NO_NETWORK_HOST_PASS {checks}");
