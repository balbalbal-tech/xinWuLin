using System.Text.Json;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
using Jianxia2.BusinessScripts;
int checks=0;
void Check(bool ok,string label){if(!ok)throw new Exception(label);checks++;}
string Failure(Action f){try{f();return "none";}catch(Exception e){return e.GetType().Name+":"+e.Message;}}
foreach(int stage in new[]{177,179})
foreach(int level in Enumerable.Range(1,stage==177?7:1))
foreach(int modifier in new[]{-1000,-1,0,1,23,100,1000})
foreach(bool available in new[]{false,true})
foreach(uint seed in Enumerable.Range(0,256).Select(i=>(uint)(0x010d00|i)).Concat(new uint[]{0,0xffffff,0xff0000,0x010180,0x7f80ff}))
{
 var source=stage==177?LuohanSource.Row(177,level):PlayableSkillRegistry.Row(179,level);
 var p=new LuohanQaProfile{SubAttribute9f=modifier,SubAdd105=modifier/3,SubAddE3=-2,SubRecordSigned16=7,SubByteBonus=3,Child178Available=available};
 var expected=PinnedLuohanSubSelection.Resolve(source,p,seed);var actual=LuohanSubSelection.Resolve(source,p,seed);
 Check(JsonSerializer.Serialize(actual)==JsonSerializer.Serialize(expected),"complete pinned trace equivalence");
}
foreach(uint state in new uint[]{0,0xffffff,0x010d07,0x7f80ff,0xff00ff,0x00ff80})
{
 int a=(int)(state&255);if(a>=128)a-=256;int b=(int)(state>>8&255),c=(int)(state>>16&255);
 var actual=SubSkillSelection.Draw(state);int expected=(((a*b+50)*c+b)%256+256)%256%100;
 Check(actual.Draw==expected&&((actual.Seed>>16)&255)==(c==255?1:c+1),"signed-byte wrap independent");
}
foreach(var v in new[]{(Seed:0x010000u,P:8,Order:50,First:0,Second:(int?)50,Next:0x040000u,Selected:177),
 (Seed:0x020000u,P:100,Order:0,First:50,Second:(int?)null,Next:0x040000u,Selected:178),
 (Seed:0x010000u,P:100,Order:50,First:0,Second:(int?)50,Next:0x040000u,Selected:178),
 (Seed:0xff0000u,P:8,Order:6,First:50,Second:(int?)0,Next:0x030000u,Selected:177),
 (Seed:0x010180u,P:25,Order:79,First:1,Second:(int?)23,Next:0x040180u,Selected:178)})
{
 var r=LuohanSubSelection.Resolve(LuohanSource.Row(177,1),new(){SubAdd105=v.P},v.Seed);
 Check(r.OrderDraw==v.Order&&r.FirstDraw==v.First&&r.SecondDraw==v.Second&&r.SeedAfter==v.Next&&r.SelectedSkill==v.Selected,"retained five-vector provenance not new native proof");
}
foreach(int invalid in new[]{35,178,180,-1})
{
 var row=LuohanSource.Row(177,1) with{SkillId=invalid};
 Check(Failure(()=>LuohanSubSelection.Resolve(row,new(),0))==Failure(()=>PinnedLuohanSubSelection.Resolve(row,new(),0)),"unchanged owner rejection");
}
Check(Failure(()=>LuohanSubSelection.Draw(0x1000000))==Failure(()=>PinnedLuohanSubSelection.Draw(0x1000000)),"unchanged RNG rejection");
Check(SubSkillSelection.Probability(30,20,new(50,0,0,0,0))==40,"factor20 changes probability not damage");
Check(SubSkillSelection.Probability(30,20,new(-51,0,0,0,0))==20,"truncation toward zero");
foreach(int same in new[]{0,-1,2376})
 Check(Failure(()=>SubSkillSelection.Resolve(same,same,30,20,new(),true,1)).StartsWith("InvalidDataException"),"new primitive domain");
// Real current production service consumer, no BusinessServer/socket/listener.
// Uses explicit existing isolated-QA entry, then actual cast/transition/validation.
foreach(var testCase in new[]{(Add:0,Admit:true),(Add:100,Admit:true),(Add:100,Admit:false)})
{
 int add=testCase.Add;
 const uint id=1;var clock=new FixedClock();var state=new OnlineState();
 state.Characters[id]=new(id,"qa35_selector","selector","test","isolated selector consumer",[]);
 state.AdventurePlayers[id]=AdventureInitialPolicy.NewPlayer(id,clock.GetUtcNow(),AdventureInitialPolicy.AppearanceId,"male");
 state.AdventurePlayers[id].Inventory.Items.Clear();
 state.Gameplay.Actors[id]=new LearningActor{Id=id,Generation=1,Level=1,Revision=1,Map=100,X=1450,Y=2805};
 int saves=0;var service=new ActiveSkillService(state,()=>saves++,clock,1);
 service.PrepareWholeQa(id,1,new(){SubAdd105=add,TargetMaxHp=10000,Admit178=testCase.Admit},1,0x010180);
 var s=service.Snapshot(id);var req=new ActiveSkillCastRequest{CastSequence=s.NextCastSequence,ExpectedRevision=s.Revision,CasterGeneration=s.Generation,
  TargetId=s.Target!.EntityId,TargetGeneration=s.Target.Generation,TargetRevision=s.Target.Revision,SkillId=35,SkillLevel=1};
 var reply=service.Cast(id,req);Check(reply.Accepted,"real service Cast accepted");
 var owner=state.ActiveSkills[id];var cast=owner.Whole!.Casts.Single();var child=cast.Slots.Single(x=>x.RequestedSkill==177);
 foreach(var slot in cast.Slots.OrderBy(x=>x.DueMs).ToArray())
  ActiveSkillService.AdvanceWholeTransition(state,id,owner,slot.DueMs,true);
 Check(child.Sub is not null&&child.StageSkill==(add==100?178:177),"real production dispatch selected source");
 Check(testCase.Admit?child.Impact is not null&&child.Status=="resolved":child.Impact is null&&child.Status=="rejected"&&cast.TerminalReason=="child_target_rejected","real selected child admission; no fallback damage");
 Check(owner.Target.Hp==10000-cast.Slots.Sum(x=>x.Impact?.Damage?.Damage??0),"canonical isolated target HP equals selected result");
 ActiveSkillService.Validate(state);Check(true,"production history validation");
 var cold=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.Serialize(state,BusinessStore.Json),BusinessStore.Json)!;
 ActiveSkillService.Validate(cold);Check(cold.ActiveSkills[id].Whole!.Casts.Single().Slots.Single(x=>x.RequestedSkill==177).Sub==child.Sub,"cold JSON validated exact selection");
 var coldChild=cold.ActiveSkills[id].Whole!.Casts.Single().Slots.Single(x=>x.RequestedSkill==177);
 coldChild.Sub=coldChild.Sub! with{SeedAfter=coldChild.Sub!.SeedAfter^1};
 Check(Failure(()=>ActiveSkillService.Validate(cold)).StartsWith("InvalidDataException"),"cold selection tamper rejected");
 uint before=owner.Whole.ByteSeed;int hp=owner.Target.Hp;var replay=service.Cast(id,req);
 Check(replay.Accepted&&replay.WasReplay&&owner.Whole.ByteSeed==before&&owner.Target.Hp==hp,"real replay no RNG or HP");
 Check(saves>=2,"production service save callbacks");
}
foreach(var assembly in new[]{typeof(SubSkillSelection).Assembly,System.Reflection.Assembly.GetExecutingAssembly()})
{
 using var pdb=File.OpenRead(Path.ChangeExtension(assembly.Location,".pdb"));using var provider=MetadataReaderProvider.FromPortablePdbStream(pdb);var reader=provider.GetMetadataReader();int docs=0;
 foreach(var handle in reader.Documents){var doc=reader.GetDocument(handle);string path=reader.GetString(doc.Name);Check(File.Exists(path)&&reader.GetBlobBytes(doc.Hash).SequenceEqual(SHA256.HashData(File.ReadAllBytes(path))),"PDB exact source");docs++;}
 Console.WriteLine($"PDB {assembly.GetName().Name} {docs}");
}
Console.WriteLine($"PASS {checks} subskill checks; real isolated service Cast/transition/HP/history/cold JSON/replay; no socket or original GS.");
sealed class FixedClock:TimeProvider
{
 public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(1792796400000);
}
