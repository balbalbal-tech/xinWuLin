using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence.Durability;
static class Program
{
 static int checks;
 static void Check(string label,bool value){if(!value)throw new Exception(label);Console.WriteLine($"PASS {++checks} {label}");}
 static void Reject(string label,Action action){try{action();}catch(Exception ex)when(ex is InvalidDataException or IOException or InvalidOperationException or ArgumentException){Check(label,true);return;}throw new Exception("unexpected acceptance: "+label);}
 static string Credential()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 static string Tree(string root)=>string.Join("\n",Directory.GetFiles(root,"*",SearchOption.AllDirectories).Where(p=>!p.EndsWith(".lease")).Order().Select(p=>Path.GetRelativePath(root,p)+":"+Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(p)))));
 static void Main(string[] args)
 {
  string stage=Path.GetFullPath(args[0]),fresh=Path.GetFullPath(args[1]),maps=Path.GetFullPath(args[2]);Check("fresh test roots",!Directory.Exists(fresh));Directory.CreateDirectory(fresh);QuestStoreDurability.SyncDirectory(Path.GetDirectoryName(fresh)!);
  string config=Path.Combine(stage,"config/new-configured-world"),policy=Path.Combine(config,"quest1201-new-policy.v1.json"),registry=Path.Combine(config,"all31-monster-registry.v1.json");
  var startup=NewDefaultGenericQuestStartup.Load(config,Path.Combine(config,"npc-readonly-source.v1.json.gz"));
  var catalog=NewConfiguredWorldCatalog.Load(Path.Combine(stage,"config/configured-world/maps.NEW168-170.v1.json"),maps,NewConfiguredWorldNavigationUse.IsolatedMap168And170PointRoadTest,true);
  var population=NewConfiguredPopulationCatalog.Load(Path.Combine(config,"population.packed.v1.json"),true);
  var factory=new ObservingFactory(new NewOrdinaryCharacterWorldRootFactory(catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup));
  Reject("missing parent requires trusted bootstrap",()=>{using var bad=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(fresh,"missing-parent","child"),factory,Credential());});Check("missing parent created no directories",!Directory.Exists(Path.Combine(fresh,"missing-parent")));
  Check("component response version can carry rejected future input",new NewCharacterDirectoryListing("test",0,[],2).Version==2&&new NewCharacterCreationOutcome("NotFound","test",0,Guid.NewGuid(),null,2).Version==2);
  string root=Path.Combine(fresh,"normal"),credential=Credential();Guid op=Guid.NewGuid();NewCharacterDirectoryRow row;
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(root,factory,credential))
  {
   string before=Tree(root);Reject("invalid credential rejects",()=>directory.Authenticate(Credential()));Check("invalid authentication has zero writes",Tree(root)==before);
   var manager=directory.Authenticate(credential);Check("new directory empty",directory.List(manager).Rows.Length==0);
   Reject("invalid name no journal/root",()=>directory.PrepareCreate(manager,0,Guid.NewGuid()," 张三",1));
   Reject("unsupported career no journal/root",()=>directory.PrepareCreate(manager,0,Guid.NewGuid(),"张三",3));Check("invalid creation has zero writes",Tree(root)==before);
   Reject("future directory revision",()=>directory.PrepareCreate(manager,1,op,"张三",2));
   var stale=directory.PrepareCreate(manager,0,Guid.NewGuid(),"旧请求",1);var permit=directory.PrepareCreate(manager,0,op,"张三",2);
   Reject("superseded permit rejected",()=>directory.ConfirmCreate(manager,stale));
   var result=directory.ConfirmCreate(manager,permit);row=result.Character!;
   Check("actual root receipt committed",result.State=="Committed"&&result.Revision==2&&row.Name=="张三"&&row.Career==2&&row.NamePolicyId==NewOrdinaryCharacterDirectoryContract.NamePolicyId);
   string committed=Tree(root);Check("same issued permit duplicate returns exact receipt",directory.ConfirmCreate(manager,permit)==result&&Tree(root)==committed);
   Reject("same operation different payload",()=>directory.PrepareCreate(manager,2,op,"李四",2));Check("payload conflict zero writes",Tree(root)==committed);
   Check("one child root only",Directory.GetDirectories(Path.Combine(root,"characters")).Length==1);
   using(var actual=new NewConfiguredManualLevelWorldSave(Path.Combine(root,"characters",row.SlotId),catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.CreateNamed("张三",2)))
   {var s=actual.Aggregate.Read();Check("actual committed named Genesis career and initial gameplay state",s.Name=="张三"&&s.Quest.Genesis.Name=="张三"&&s.Quest.Genesis.CareerEnum==2&&s.CharacterId==row.CharacterId&&s.TotalExperience==0&&s.DerivedLevel==1&&s.PlayerLife!.Hp==100&&s.Inventory.Count==0&&s.GenericRoot is null);}
   Reject("foreign path is not slot",()=>directory.Select(manager,2,"../escape"));Reject("old list cannot select",()=>directory.Select(manager,0,row.SlotId));
   var h1=directory.Select(manager,2,row.SlotId);var h2=directory.Select(manager,2,row.SlotId);Reject("replaced selected handle cannot open",()=>directory.OpenGameplay(manager,h1));
   var game=directory.OpenGameplay(manager,h2);using(game)
   {Check("selected actual root descriptor",game.Descriptor.CharacterId==row.CharacterId);Check("wrapper exposes exact factory WorldSave not a second root",ReferenceEquals(game.WorldSave,factory.LastOpened)&&game.WorldSave.Aggregate.Read().CharacterId==row.CharacterId);Reject("active game blocks second selection",()=>directory.Select(manager,2,row.SlotId));Reject("active game blocks auth replacement",()=>directory.Authenticate(credential));Reject("active game blocks creation",()=>directory.PrepareCreate(manager,2,Guid.NewGuid(),"另侠客",1));Reject("directory cannot close active root",()=>directory.Dispose());Reject("physical root cannot concurrently open",()=>factory.Open(Path.Combine(root,"characters",row.SlotId),OrdinaryGenericFreshCreationPolicy.CreateNamed("张三",2)));}
   Reject("closed wrapper cannot expose retired WorldSave",()=>{_=game.WorldSave;});game.Dispose();
   Reject("disposed gameplay handle cannot reopen",()=>directory.OpenGameplay(manager,h2));
   var nextManager=directory.Authenticate(credential);Reject("old management lease retired",()=>directory.List(manager));
   Check("select inspect does not mutate gameplay root",Tree(root)==committed);
   var replay=directory.PrepareCreate(nextManager,2,op,"张三",2);Check("reauth same operation receipt no second root",directory.ConfirmCreate(nextManager,replay)==result&&Tree(root)==committed);
   Reject("same directory second process lease",()=>{using var second=NewOrdinaryCharacterDirectory.Open(root,factory);});
  }
  using(var cold=NewOrdinaryCharacterDirectory.Open(root,factory))
  {var owner=cold.Authenticate(credential);Check("cold directory exact row and receipt",cold.List(owner).Rows.Single()==row&&cold.Outcome(owner,op).Character==row);using var game=cold.OpenGameplay(owner,cold.Select(owner,2,row.SlotId));Check("cold selected actual root same character",game.Descriptor.CharacterId==row.CharacterId);}
  // Preserve the prior unnamed WorldSave wrapper literally, not merely semantically.
  foreach(int career in new[]{1,2})
  {
   string dir=Path.Combine(fresh,"unnamed"+career);
   using(var save=new NewConfiguredManualLevelWorldSave(dir,catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create(career)))
   {
    string old=JsonSerializer.Serialize(new{version=2,schemaVersion=12,profile=FreshCombatQuestStore.OrdinaryPlayerLifeProfile,durabilityContract=QuestStoreDurability.ContractId,policySha256=save.Policy.Sha256,registryIdentity=NewConfiguredJsonInput.SemanticIdentity(File.ReadAllBytes(registry),32),catalogIdentity=catalog.IdentitySha256,populationIdentity=population.IdentitySha256,npcSourceIdentity=startup.NpcSource.IdentitySha256,genericBindingIdentity=startup.Identity,creation=new{Career=career}})+"\n";
    Check("unnamed wrapper old bytes exact career "+career,File.ReadAllBytes(Path.Combine(dir,NewConfiguredManualLevelWorldSave.Marker)).SequenceEqual(Encoding.UTF8.GetBytes(old)));
   }
   Reject("named cannot relabel old wrapper "+career,()=>{using var save=new NewConfiguredManualLevelWorldSave(dir,catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.CreateNamed("新侠客",career));});
  }
  string namedDefault=Path.Combine(fresh,"named-default");factory.Create(namedDefault,OrdinaryGenericFreshCreationPolicy.CreateNamed("新侠客"));using(var marker=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(namedDefault,NewConfiguredManualLevelWorldSave.Marker))))Check("named default text still wrapper version3",marker.RootElement.GetProperty("version").GetInt32()==3);
  Reject("old factory cannot relabel named default text",()=>{using var save=new NewConfiguredManualLevelWorldSave(namedDefault,catalog,25,policy,registry,population.IdentitySha256,startup.NpcSource.IdentitySha256,startup,OrdinaryGenericFreshCreationPolicy.Create());});
  foreach(var scenario in Enum.GetValues<NewCharacterDirectoryFaultPoint>().Select(p=>(Point:p,Occurrence:1,Label:p.ToString())).Append((Point:NewCharacterDirectoryFaultPoint.AfterSnapshotRename,Occurrence:2,Label:"ReceiptRenameBeforeSync")))
  {
   var point=scenario.Point;string label=scenario.Label;string dir=Path.Combine(fresh,"fault-"+label),key=Credential();Guid operation=Guid.NewGuid();bool armed=false;int renames=0;string? priorChild=null,priorTree=null;
   using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(dir,factory,key,faults:p=>{if(armed&&p==NewCharacterDirectoryFaultPoint.AfterSnapshotRename)renames++;if(armed&&p==point&&(p!=NewCharacterDirectoryFaultPoint.AfterSnapshotRename||renames==scenario.Occurrence))throw new IOException("injected_directory_boundary");}))
   {
    var owner=directory.Authenticate(key);var permit=directory.PrepareCreate(owner,0,operation,"故障侠客",1);armed=true;
    Reject("injected boundary "+label,()=>directory.ConfirmCreate(owner,permit));
    Reject("write fault requires cold reopen "+label,()=>directory.Recover(owner,operation));
    Reject("unknown cannot mint unrelated request "+label,()=>directory.PrepareCreate(owner,directory.List(owner).Revision,Guid.NewGuid(),"另一个",1));
   }
   priorChild=Directory.GetDirectories(Path.Combine(dir,"characters")).SingleOrDefault();if(priorChild is not null)priorTree=Tree(priorChild);
   using(var cold=NewOrdinaryCharacterDirectory.Open(dir,factory))
   {
    var owner=cold.Authenticate(key);string pendingTree=Tree(dir);Reject("cold same operation different payload "+label,()=>cold.PrepareCreate(owner,cold.List(owner).Revision,operation,"冒名",2));Check("cold payload conflict zero writes "+label,Tree(dir)==pendingTree);var outcome=cold.Recover(owner,operation);
    if(outcome.State=="Pending")outcome=cold.ConfirmCreate(owner,cold.PrepareCreate(owner,cold.List(owner).Revision,operation,"故障侠客",1));
    if(priorTree is not null)Check("existing complete root byte exact across recovery "+label,Tree(priorChild!)==priorTree);
    Check("cold recovery committed same operation "+label,outcome.State=="Committed"&&outcome.OperationId==operation&&cold.List(owner).Rows.Length==1);
    string hash=Tree(dir);Check("repeat receipt has no writes "+label,cold.Recover(owner,operation)==outcome&&Tree(dir)==hash);
    Check("crash retry exactly one actual root "+label,Directory.GetDirectories(Path.Combine(dir,"characters")).Length==1);
    using var session=cold.OpenGameplay(owner,cold.Select(owner,cold.List(owner).Revision,outcome.Character!.SlotId));Check("crash recovered actual Genesis identity "+label,session.Descriptor.Name=="故障侠客"&&session.Descriptor.CharacterId==outcome.Character.CharacterId);
   }
  }
  string partial=Path.Combine(fresh,"partial"),partialKey=Credential();Guid partialOp=Guid.NewGuid();
  var broken=new PartialFactory(factory);
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(partial,broken,partialKey))
  {var owner=directory.Authenticate(partialKey);Reject("controlled incomplete directory creation fault",()=>directory.ConfirmCreate(owner,directory.PrepareCreate(owner,0,partialOp,"待修复",1)));}
  using(var directory=NewOrdinaryCharacterDirectory.Open(partial,factory))
  {var owner=directory.Authenticate(partialKey);string before=Tree(partial);Reject("incomplete child never rebuilt or reset",()=>directory.Recover(owner,partialOp));Check("incomplete root preserved unchanged",Tree(partial)==before);}
  Console.WriteLine($"CHARACTER_DIRECTORY_COMPONENT {checks} PASS; actual WorldSave roots; no RPC/default startup/shared world.");
 }
 sealed class ObservingFactory(INewCharacterRootFactory inner):INewCharacterRootFactory
 {
  public NewConfiguredManualLevelWorldSave? LastOpened{get;private set;}
  public string Identity=>inner.Identity;
  public NewCharacterRootDescriptor Create(string path,OrdinaryGenericFreshCreationPolicy creation)=>inner.Create(path,creation);
  public NewCharacterRootDescriptor Inspect(string path,OrdinaryGenericFreshCreationPolicy creation)=>inner.Inspect(path,creation);
  public INewCharacterRootSession Open(string path,OrdinaryGenericFreshCreationPolicy creation){var value=inner.Open(path,creation);LastOpened=value.WorldSave;return value;}
 }
 sealed class PartialFactory(INewCharacterRootFactory inner):INewCharacterRootFactory
 {
  public string Identity=>inner.Identity;
  public NewCharacterRootDescriptor Create(string path,OrdinaryGenericFreshCreationPolicy creation){Directory.CreateDirectory(path);File.WriteAllText(Path.Combine(path,"incomplete-evidence.txt"),"simulated interrupted creation before a complete WorldSave marker");throw new IOException("partial_root_injected");}
  public NewCharacterRootDescriptor Inspect(string path,OrdinaryGenericFreshCreationPolicy creation)=>inner.Inspect(path,creation);
  public INewCharacterRootSession Open(string path,OrdinaryGenericFreshCreationPolicy creation)=>inner.Open(path,creation);
 }
}
