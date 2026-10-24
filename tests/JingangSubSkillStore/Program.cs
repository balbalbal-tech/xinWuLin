using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
using Jianxia2.MobileMetric;
using Jianxia2.MobileWorldRegions;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.GS;
using Jianxia2.Server.GS.WalkStep;
if(args.Length!=3)throw new ArgumentException("checkout maps_s.pak fresh-output");
string root=Path.GetFullPath(args[0]),output=Path.GetFullPath(args[2]);
if(Directory.Exists(output))throw new IOException("fresh-only output");Directory.CreateDirectory(output);
int checks=0;void Check(bool p,string label){if(!p)throw new Exception(label);checks++;Console.WriteLine("PASS "+label);}
void Reject(Action f,string label){try{f();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException or NotSupportedException or JsonException){Check(true,label+": "+e.Message);return;}throw new Exception("NOT REJECTED "+label);}
using(var stream=File.OpenRead(Path.ChangeExtension(typeof(BusinessStore).Assembly.Location,".pdb")))
using(var provider=System.Reflection.Metadata.MetadataReaderProvider.FromPortablePdbStream(stream))
{var reader=provider.GetMetadataReader();foreach(var handle in reader.Documents){var d=reader.GetDocument(handle);string path=reader.GetString(d.Name);if(!reader.GetBlobBytes(d.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))throw new Exception("PDB mismatch "+path);}Check(true,"all Host PDB source checksums exact before execution");}
string Json<T>(T x)=>JsonSerializer.Serialize(x,BusinessStore.Json);OnlineState Clone(OnlineState s)=>JsonSerializer.Deserialize<OnlineState>(Json(s),BusinessStore.Json)!;
string Hash(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
const string epoch="ABCDEF0123456789ABCDEF0123456789";const uint id=1;long now=1792796400000;
var navs=new Dictionary<uint,MetricNavigation>();foreach(uint m in new uint[]{25,8}){var map=MobileMapDefinition.Resolve(m,true);navs[m]=MetricNavigation.Load(Path.Combine(root,map.NavigationRelativePath),map);}
byte[] pakBytes=File.ReadAllBytes(args[1]);Check(Convert.ToHexString(SHA256.HashData(pakBytes)).ToLowerInvariant()==TransferWorldCatalog.PackageSha256,"exact original map package bytes, data only");
var pak=new Recovered_KapkArchive(pakBytes);byte[] Read(byte[] path){if(!pak.TryFind(path,out var e))throw new Exception("pak leaf");return pak.Extract(e);}
var mapList=Read("\\maps\\map_list.ini"u8.ToArray());var wor=Read(Convert.FromHexString("5C6D6170735CBDADC4CFC7F85CC8AAD6DDB8AECEF72E776F72"));
using var worlds=New_MobileWorldRegionSet.Load(mapList,"[WorldList]\nWorld_105=1\n"u8.ToArray(),1,[1],[new(navs[8],wor)]);
var world=worlds.FindBySourceMapId(105)!;var projection=New_MobileSourcePointProjection.CreateFiniteNewPolicy(world);
using var playerPool=new NewMobileRuntimeRegistry.SharedPlayerPool(2);
using var playerRegistry=playerPool.CreateRegistry(navs[8],2);
BusinessStore Open(string path,bool enabled=true)=>new(path,WantedLifecycleWorlds.Default.Append(105).ToHashSet(),freshMobileNavigation:navs[8],portalNavigations:navs,bladeRootEnduranceEnabled:true,jingangSubSkillProfile:enabled);
New_CanonicalCreatureState Creature(){var t=New_CanonicalCreatureState.RequireTemplateContract(8,28732).Template;var point=projection.Classify(navs[8],new(t.X,t.Z))!;return new(t,InstGuid.Create(1,8,1),world,TimeProvider.System,point.ClassifiedNativeX,point.ClassifiedNativeY,New_CanonicalCreatureState.CombatDirection(t),playerRegistry:playerRegistry,sourceProjection:projection,targetHealth:MobileBladeRootEnduranceContract.TargetHealth);}
StoredMobileTumoCast Last(OnlineState s)=>s.MobileTumoCasts![id].Casts[^1];
void Publish(BusinessStore b,OnlineState n){b.State.AdventurePlayers[id].Revision=n.AdventurePlayers[id].Revision;b.State.Gameplay.Actors[id].Revision=n.Gameplay.Actors[id].Revision;b.State.MobileMetricRecords[id]=n.MobileMetricRecords[id];b.State.MobileTumoCasts=n.MobileTumoCasts;b.State.MobileBladeRootCombats=n.MobileBladeRootCombats;b.State.MobileDachengPassives=n.MobileDachengPassives;b.State.MobileAggregatedQi=n.MobileAggregatedQi;b.State.MobileAggregatedQiExtensions=n.MobileAggregatedQiExtensions;b.State.MobileAggregatedQiRecovery=n.MobileAggregatedQiRecovery;}
void Commit(BusinessStore b,OnlineState n)=>b.CommitMobileTumoCastProposal(n,()=>Publish(b,n),()=>{});
StoredMobileTumoCast Accept(OnlineState s,int source,string operation){var d=BladeRootEnduranceDefinitions.For(46).Single(x=>x.SourceSkillId==source);var m=s.MobileMetricRecords[id];return MobileTumoDemoPolicy.StageAccept(s,id,1,Hash(operation),Hash("request:"+operation),(uint)s.MobileTumoCasts![id].NextSequence,now,m.Resources.Mp,m.Resources.MaxMp,77,d,epoch,28732,aggregatedQiMovementSession:epoch,aggregatedQiPublicationComplete:true);}
StoredMobileBladeRootImpact Hit(OnlineState s,New_CanonicalCreatureState npc,long elapsed=866){var c=Last(s);var v=npc.Capture();return c.SourceSkillId==2376?MobileBladeRootCombatPolicy.StageJingangCleanupImpact(s,id,1,c.Sequence,now+elapsed,200,epoch,77,v.Revision,(int)v.ResourceState.Hp,28732,elapsed):MobileBladeRootCombatPolicy.StageImpact(s,id,1,c.Sequence,now+133,100,epoch,77,v.Revision,(int)v.ResourceState.Hp,28732);}
void End(BusinessStore b,bool cancel=false){var n=Clone(b.State);var c=Last(n);MobileTumoDemoPolicy.StageEnd(n,id,c.Sequence,now+1000,cancel,cancel?"test_cancel":"root_combat_complete");Commit(b,n);now+=5000;}
void Create(BusinessStore b,string tag)
{
  var credential=PasswordCredentials.Create("NEW ephemeral component test password");b.State.Accounts.Add("testowner",new(){Username="testowner",Salt=credential.Salt,PasswordHash=credential.Hash});b.Save();
  var nonce=AdventureInitialPolicy.Digest("new-"+tag);b.CreateAdventurePlayer("testowner",AdventureInitialPolicy.CreationKey("testowner",nonce),nonce,AdventureInitialPolicy.RequestDigest("测试角色",1011,"male"),"测试角色",1011,"male",DateTimeOffset.FromUnixTimeMilliseconds(now),(_,_)=>()=>{});
  var glove=MobileTumoEquipmentPolicy.Bag(b.State,id).Single(x=>x.Item.TypeId==MobileLuohanWeaponCatalog.Type);
  b.CommitMobileTumoEquipment(id,1,s=>MobileTumoEquipmentPolicy.StageSwap(s,id,glove.Slot,uint.MaxValue,true),()=>{});Check(MobileTumoEquipmentPolicy.View(b.State,id).Type==1005,"actual fresh creation + durable glove swap");
}
foreach(int desired in new[]{2376,2380})
{
 string dir=Path.Combine(output,"selected-"+desired);using(var b=Open(dir))
 {
  Create(b,desired.ToString());
  // Legal resource origin: current cost-profile Meihua primary adds one to initial1.
  var n=Clone(b.State);Accept(n,2374,"earn-"+desired);Commit(b,n);
  using(var npc=Creature()){var before=npc.Capture();var lease=npc.PrepareCombatHealth(before.CreationIdentity,before.Revision);n=Clone(b.State);var impact=Hit(n,npc);Commit(b,n);Check(npc.ApplyCombatDamage(lease,impact.Trace.Damage)==impact.Trace.HpAfter,"real Meihua primary commit then canonical HP");}
  End(b);Check(b.State.MobileAggregatedQiRecovery![id].Current==2,"legitimate initial1 plus actual primary gain1");
  // Find an accepted request identity yielding each branch. No source, actor,
  // modifier, RNG receipt or cost input is rewritten to force the branch.
  StoredMobileTumoCast? accepted=null;
  for(int candidate=0;candidate<10000;candidate++){n=Clone(b.State);var c=Accept(n,2376,$"branch-{desired}-{candidate}");if(MobileSubSkillProfile.Selection(c).SelectedSkill==desired){accepted=c;break;}}
  Check(accepted is not null,"request-bound seed reaches branch "+desired);Commit(b,n);
  Check(b.State.MobileAggregatedQiRecovery[id].Current==0&&Last(b.State).RootImpact is null&&Last(b.State).SubSkillSelection is null,"cost2 once, no acceptance selection damage");
  var saved=Json(b.State);n=Clone(b.State);var c0=Last(n);var d0=MobileTumoDemoPolicy.DefinitionFor(n,c0);var replay=MobileTumoDemoPolicy.StageAccept(n,id,1,c0.OperationId,c0.RequestHash,c0.Serial,0,0,0,77,d0,epoch,28732,aggregatedQiMovementSession:epoch,aggregatedQiPublicationComplete:true);Check(replay==c0&&Json(n)==saved,"same acceptance replay no cost RNG mutation");
  using(var npc=Creature())
  {
   foreach(long early in new long[]{0,266,865}){n=Clone(b.State);Reject(()=>Hit(n,npc,early),"early cleanup "+early);Check(Json(n)==saved,"early no mutation");}
   var before=npc.Capture();var lease=npc.PrepareCombatHealth(before.CreationIdentity,before.Revision);n=Clone(b.State);var impact=Hit(n,npc);Commit(b,n);
   Check(impact.Trace.SourceSkillId==desired&&Last(b.State).SubSkillSelection!.SelectedSkill==desired,"real cleanup selected replacement dispatch "+desired);
   Check(npc.ApplyCombatDamage(lease,impact.Trace.Damage)==impact.Trace.HpAfter&&npc.Capture().ResourceState.Hp==impact.Trace.HpAfter,"one canonical HP deduction after durable replacement");
   Reject(()=>npc.ApplyCombatDamage(lease,impact.Trace.Damage),"canonical lease cannot double hit");
   n=Clone(b.State);Reject(()=>Hit(n,npc),"duplicate cleanup denied");Check(b.State.MobileAggregatedQiRecovery[id].Current==0,"cleanup no extra cost");
   if(desired==2380)Check(impact.Trace.RawFactor==175&&impact.Trace.DrawCount==2&&impact.Trace.HitDraw.Draw==-1,"child350 five10 UseAR0 bypass, factor/critical only");
  }
  End(b);BusinessStore.Validate(b.State);Check(true,"full store validate final branch "+desired);
 }
 byte[] bytes=File.ReadAllBytes(Path.Combine(dir,"business-world.json"));using(var cold=Open(dir))Check(Last(cold.State).SubSkillSelection!.SelectedSkill==desired&&File.ReadAllBytes(Path.Combine(dir,"business-world.json")).SequenceEqual(bytes),"actual cold constructor replay no rewrite");
 Reject(()=>{using var wrong=Open(dir,false);},"cold profile capability omission");
 foreach(string mutation in new[]{"missing-stamp","seed","modifier","definition","selection","world","world-missing","missing-zero","null-zero","accepted-target","unknown-state"})
 {
  var j=JsonNode.Parse(bytes)!;var c=j["MobileTumoCasts"]!["1"]!["Casts"]!.AsArray().Last()!;
  switch(mutation){case "missing-stamp":c.AsObject().Remove("SubSkillAcceptance");break;case "seed":c["SubSkillAcceptance"]!["Seed"]=0x1000000;break;case "modifier":c["SubSkillAcceptance"]!["Modifiers"]!["Attribute9f"]=1;break;case "definition":c["SubSkillAcceptance"]!["ExecutionDefinitionSha256"]="bad";break;case "selection":c["SubSkillSelection"]!["SeedAfter"]=0;break;case "world":j["SubSkillProfile"]!["Sha256"]="bad";break;case "world-missing":j.AsObject().Remove("SubSkillProfile");break;case "missing-zero":c["SubSkillAcceptance"]!["Modifiers"]!.AsObject().Remove("ByteBonus");break;case "null-zero":c["SubSkillAcceptance"]!["Modifiers"]!["Attribute9f"]=null;break;case "accepted-target":c["TargetCreation"]=78;break;case "unknown-state":c["SubSkillAcceptance"]!["Modifiers"]!["UnknownState"]=1;break;}
  string bad=Path.Combine(output,$"bad-{desired}-{mutation}");Directory.CreateDirectory(bad);var corrupt=JsonSerializer.SerializeToUtf8Bytes(j);File.WriteAllBytes(Path.Combine(bad,"business-world.json"),corrupt);Reject(()=>{using var cold=Open(bad);},"cold reject "+mutation);Check(File.ReadAllBytes(Path.Combine(bad,"business-world.json")).SequenceEqual(corrupt),"cold rejection no rewrite");
 }
}
foreach(bool cancel in new[]{false,true})
{
 string dir=Path.Combine(output,cancel?"new-cancel":"old-default");using(var b=Open(dir,cancel))
 {
  Create(b,cancel?"cancel":"default");var n=Clone(b.State);Accept(n,2374,"extra-earn-"+cancel);Commit(b,n);
  using(var npc=Creature()){n=Clone(b.State);Hit(n,npc);Commit(b,n);}End(b);
  n=Clone(b.State);Accept(n,2376,"extra-jingang-"+cancel);Commit(b,n);
  var before=b.State.MobileBladeRootCombats![id];
  if(cancel){End(b,true);Check(Last(b.State).SubSkillAcceptance is not null&&Last(b.State).SubSkillSelection is null&&Last(b.State).RootImpact is null&&b.State.MobileBladeRootCombats[id]==before&&b.State.MobileAggregatedQiRecovery![id].Current==0,"cancel keeps paid cost2, no selection or damage RNG");}
  else
  {
   using(var npc=Creature())
   {
    var c=Last(b.State);var expected=JingangRootCombatArithmetic.Resolve(c.JingangSnapshot!,true,MobileBladeRootEnduranceContract.TargetHealth.MaxHp,before.ProbabilitySeed,before.ExternalSeed!.Value,MobileBladeRootEnduranceContract.TargetHealth,c.DachengPassive).Combat;
    n=Clone(b.State);var impact=Hit(n,npc);Commit(b,n);Check(impact.Trace==expected&&Last(b.State).SubSkillAcceptance is null&&Last(b.State).SubSkillSelection is null,"default old2376 exact original arithmetic and absent new fields");
   }
   End(b);
  }
 }
 using(var cold=Open(dir,cancel)){BusinessStore.Validate(cold.State);Check(true,"cold "+(cancel?"cancel":"old default"));}
 Reject(()=>{using var wrong=Open(dir,!cancel);},"existing world cannot change profile");
}
MobileSubSkillProfile.RequireHandshake(true,MobileSubSkillProfile.Hash);MobileSubSkillProfile.RequireHandshake(false,null);Check(true,"handshake exact old/new profiles");Reject(()=>MobileSubSkillProfile.RequireHandshake(true,null),"old client rejects new profile");Reject(()=>MobileSubSkillProfile.RequireHandshake(false,MobileSubSkillProfile.Hash),"new hash rejects old profile");
using(var defaultWorld=Open(Path.Combine(output,"old-default"),false))
{
 var s=Clone(defaultWorld.State);var original=Last(s);var selected=JsonSerializer.Deserialize<OnlineState>(File.ReadAllBytes(Path.Combine(output,"selected-2380","business-world.json")),BusinessStore.Json)!;
 s.MobileTumoCasts![id]=s.MobileTumoCasts[id] with{Casts=[..s.MobileTumoCasts[id].Casts.Take(s.MobileTumoCasts[id].Casts.Count-1),original with{SubSkillAcceptance=Last(selected).SubSkillAcceptance}]};
 Reject(()=>BusinessStore.Validate(s),"old world rejects foreign profile stamp");
 var stateWithUnsupportedLedger=Clone(selected);stateWithUnsupportedLedger.MobileMetricRecords[id]=stateWithUnsupportedLedger.MobileMetricRecords[id] with{SelfSupport=new("unsupported","unsupported",id,1,[])};Reject(()=>MobileSubSkillProfile.Validate(stateWithUnsupportedLedger),"existing unsupported state ledger is not treated as zero");
 var snap=Last(selected).JingangSnapshot!;Reject(()=>FiniteNpcSubSkillArithmetic.Resolve(FiniteNpcSubSkillArithmetic.JingangChild with{Skill=2366},snap,true,100,1,MobileBladeRootEnduranceContract.TargetHealth,Last(selected).DachengPassive),"unadmitted child graph rejected");
 Reject(()=>FiniteNpcSubSkillArithmetic.Resolve(FiniteNpcSubSkillArithmetic.JingangChild,snap,false,100,1,MobileBladeRootEnduranceContract.TargetHealth,Last(selected).DachengPassive),"non-NPC target rejected");
 Reject(()=>FiniteNpcSubSkillArithmetic.Resolve(FiniteNpcSubSkillArithmetic.JingangChild with{Probability=99},snap,true,100,1,MobileBladeRootEnduranceContract.TargetHealth,Last(selected).DachengPassive),"unsupported descriptor probability rejected");
 Reject(()=>FiniteNpcSubSkillArithmetic.Resolve(FiniteNpcSubSkillArithmetic.JingangChild with{UseAr=true},snap,true,100,1,MobileBladeRootEnduranceContract.TargetHealth,Last(selected).DachengPassive),"unsupported descriptor AR rejected");
}
foreach(var assembly in new[]{typeof(BusinessStore).Assembly,System.Reflection.Assembly.GetExecutingAssembly()})
{
 using var stream=File.OpenRead(Path.ChangeExtension(assembly.Location,".pdb"));using var provider=System.Reflection.Metadata.MetadataReaderProvider.FromPortablePdbStream(stream);var reader=provider.GetMetadataReader();int docs=0;
 foreach(var handle in reader.Documents){var d=reader.GetDocument(handle);string path=reader.GetString(d.Name);if(!reader.GetBlobBytes(d.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))))throw new Exception("PDB mismatch "+path);docs++;}Check(true,"final PDB "+assembly.GetName().Name+" documents="+docs);
}
Console.WriteLine("JINGANG_SUBSKILL_STORE_PASS "+checks);
