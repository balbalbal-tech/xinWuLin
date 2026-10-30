using System.Text.Json;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.All31ManualLevel.Authority;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
int count=0;void Check(string name,bool ok){if(!ok)throw new Exception(name);Console.WriteLine($"PASS {++count} {name}");}
void Reject<T>(string name,Action a)where T:Exception{try{a();}catch(T){Check(name,true);return;}throw new Exception("accepted "+name);}
string config=args[0],dir=args[1];Check("fresh test directory",!Directory.Exists(dir));Directory.CreateDirectory(dir);
var policy=PinnedPolicy.Load(File.ReadAllBytes(Path.Combine(config,"quest1201-new-policy.v1.json")));var registry=All31Registry.LoadFile(Path.Combine(config,"all31-monster-registry.v1.json"));var bytes=File.ReadAllBytes(Path.Combine(config,"talk-family-source-deployment.v1.json"));using var doc=JsonDocument.Parse(bytes);var deployment=G.Deployment.Load(bytes,G.Policy.HashText(System.Text.Encoding.UTF8.GetString(bytes)),doc.RootElement.GetProperty("registrySha256").GetString()!);
foreach(int schema in new[]{11,12}){
 var pos=new QuestWorldPosition(1,1,1,0,0,0);var store=schema==11?FreshCombatQuestStore.CreateOrdinaryPlayerLife(Path.Combine(dir,"schema11"),policy,pos,registry):FreshCombatQuestStore.CreateOrdinaryGeneric(Path.Combine(dir,"schema12"),policy,pos,registry,deployment,OrdinaryGenericFreshCreationPolicy.Create());
 var before=store.Read();Check($"schema{schema} physical identity",store.StorageSchemaVersion==schema&&store.StorageProfileId==FreshCombatQuestStore.OrdinaryPlayerLifeProfile);
 var lease=store.BindAuthenticatedOwner(before.CharacterId);Func<ManualLevelHostContext?> ctx=()=>new(before.CharacterId,1,true,true,pos);
 if(schema==11)Reject<ArgumentException>("normal session rejects physical schema11",()=>{using var s=new ManualLevelSession(new object(),store,lease,ctx,before.CharacterId,1,normalGeneric:true);});
 else{using var s=new ManualLevelSession(new object(),store,lease,ctx,before.CharacterId,1,normalGeneric:true);Check("normal session accepts validated schema12",!s.IsFaulted);}
 Check($"schema{schema} identity/session no root publication",store.Read().AggregateSha256==before.AggregateSha256&&Directory.GetFiles(Path.Combine(dir,"schema"+schema),"commit-*.json").Length==1);
 store.Dispose();Reject<ObjectDisposedException>($"schema{schema} disposed schema getter",()=>{_ =store.StorageSchemaVersion;});Reject<ObjectDisposedException>($"schema{schema} disposed profile getter",()=>{_=store.StorageProfileId;});
}
Console.WriteLine($"PASS TOTAL {count} PURE_ACTUAL_STORE_HOST_CONSTRUCTOR_NO_TCP_NO_LEVEL_REWARD");
