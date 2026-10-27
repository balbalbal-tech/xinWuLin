using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.All31Combat.Persistence;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
var policy=PinnedPolicy.Load(File.ReadAllBytes(args[0]));var registry=All31Registry.LoadFile(args[1]);var root=Path.GetFullPath(args[2]);Directory.CreateDirectory(root);var results=new List<object>();int failed=0,assertions=0;
void Check(bool b,string message){assertions++;if(!b)throw new Exception(message);}
foreach(var mode in new[]{"clean","valid-orphan","corrupt-orphan","context-changed","wrong-generation"}){
 string directory=Path.Combine(root,mode);try{
 using(var store=FreshCombatQuestStore.Create(directory,policy,new(1,1,1,0,0,0),registry)){
 var initial=store.Read();var lease=store.BindAuthenticatedOwner(initial.CharacterId);var ctx=new TrustedCombatContext(initial.CharacterId,1,new(1,2,2,0,0,0),true);var journal=store.PrepareMapEntry(lease,initial,()=>ctx,new Geometry());var map=CombatMapRegistry.ForMap(registry,1);
 var state=new CombatSnapshot(NewCombatPolicy.Id,Guid.NewGuid().ToString("N"),1,map.RuntimeMapId,2,0,initial.CharacterId,All31Registry.FileSha256,map.SubsetSha256,-1,map.Monsters.Values.OrderBy(m=>m.EntityId).Select(m=>new TargetState(m,1,1,100,null)).ToImmutableArray());
 var p=new CombatMutation("Genesis",Guid.NewGuid().ToString("N"),"",0,NewCombatPolicy.Hash(state),state,null,0,null,null,0,"");p=p with{MutationSha256=NewCombatPolicy.Hash(p)};
 var bytes=JsonSerializer.SerializeToUtf8Bytes(p,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase});var sha=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();if(mode.Contains("orphan"))File.WriteAllBytes(Path.Combine(directory,$"map-{sha}.json"),mode=="valid-orphan"?bytes:[0,1,2,3]);
 if(mode=="context-changed")ctx=ctx with{Position=ctx.Position with{X=1}};
 if(mode=="wrong-generation")ctx=ctx with{ConnectionGeneration=2};
 var ack=journal.Commit(p);bool success=mode is "clean" or "valid-orphan";Check((ack.Status==JournalStatus.Committed)==success,"ack must match actual valid durable publication");
 if(success){Check(store.Read().Maps.Count==1&&store.Read().Position==ctx.Position,"same commit world and partition");Check(store.Read().TotalExperience==0,"genesis must not reward");Check(journal.Commit(p).Status==JournalStatus.Rejected,"duplicate genesis rejected");}
 }
 using(var reopened=FreshCombatQuestStore.Open(directory,policy,registry)){bool success=mode is "clean" or "valid-orphan";Check(reopened.Read().Maps.Count==(success?1:0),"reopen preserves publication outcome");Check(reopened.Read().Position.MapEpoch==(success?2:1),"world fence atomic with map");Check(reopened.Read().TotalExperience==0,"reopen no reward");if(success){var s=reopened.Read();var lease=reopened.BindAuthenticatedOwner(s.CharacterId);var c=new TrustedCombatContext(s.CharacterId,1,new(2,3,3,0,0,0),true);bool rejected=false;try{reopened.PrepareMapEntry(lease,s,()=>c,new Geometry());}catch(InvalidOperationException){rejected=true;}Check(rejected,"reopened connection cannot reuse generation");c=c with{ConnectionGeneration=2};using var next=reopened.PrepareMapEntry(lease,s,()=>c,new Geometry());Check(reopened.Read().Maps.Count==1,"prepare alone does not publish map");}}
 results.Add(new{mode,status="PASS"});}catch(Exception e){failed++;results.Add(new{mode,status="FAIL",error=e.ToString()});}
}
Console.WriteLine(JsonSerializer.Serialize(new{status=failed==0?"PASS":"FAIL",assertions,failed,checks=results},new JsonSerializerOptions{WriteIndented=true}));return failed==0?0:1;
sealed class Geometry:IServerHitGeometry{public bool Admits(HitSegment s)=>true;}
