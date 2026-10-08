using System.Text.Json;
using Jianxia2.Shared;

if(args.Length!=3)throw new ArgumentException("usage: integration-tests repository-root verified-maps fresh-report");
string root=Path.GetFullPath(args[0]), maps=Path.GetFullPath(args[1]), report=Path.GetFullPath(args[2]);
if(Directory.Exists(report))throw new InvalidOperationException("fresh_report_required");
Directory.CreateDirectory(report);
string temporary=Path.Combine(Path.GetTempPath(),"city-skill-composition-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
if(!OperatingSystem.IsWindows())File.SetUnixFileMode(temporary,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
int assertions=0,movementTicks=0;
void Check(bool value,string name){assertions++;if(!value)throw new InvalidOperationException("composition:"+name);}
async Task<StarterStoryReply> Story(CompositeWire wire)=>
    (await wire.Call(StarterStoryOp.StateRequest,new EmptyRequest())).Json<StarterStoryReply>();
async Task<CombatSkillState> Skill(CompositeWire wire)=>
    (await wire.Call(CombatSkillOp.StateRequest,new EmptyRequest())).Json<CombatSkillState>();
async Task Walk(CompositeFixture fixture,CompositeWire wire,string key)
{
    var world=await CompositeFixture.World(wire);Check(world.Npcs.Count==11,"both features keep full city catalog");
    var target=world.Npcs.Single(n=>n.Key==key).Position;
    var movement=await CompositeFixture.State(wire);
    var reply=(await wire.Call(AdventureMovementOp.Move,CompositeFixture.Move(movement,target))).Json<AdventureMovementReply>();
    Check(reply.Accepted,"ordinary player move accepted");movement=reply.State!;
    for(int n=0;movement.Moving&&n<1000;n++){movement=await fixture.Step(wire,movement);movementTicks++;}
    Check(!movement.Moving&&(await CompositeFixture.World(wire)).Npcs.Single(n=>n.Key==key).CanContact,"server movement reaches real contact");
}
var ordinaryAuth=CompositeFixture.Credentials();
var passiveAuth=CompositeFixture.Credentials() with {Username="qa1228_"+Guid.NewGuid().ToString("N")[..12]};
uint ordinaryId=0,passiveId=0;int savedHp=0;long passiveExperience=0,passiveCash=0;
try
{
    await using(var fixture=new CompositeFixture(root,maps,temporary))
    {
        await fixture.Host.StartAsync();
        await using var ordinary=await fixture.Register(ordinaryAuth);
        var ordinaryCreated=await CompositeFixture.Create(ordinary,CompositeFixture.Intent("普通旅客"));
        Check(ordinaryCreated.Accepted,"normal actor created through authenticated protocol");ordinaryId=ordinaryCreated.CharacterId;
        await CompositeFixture.Select(ordinary,ordinaryId);
        await using var passive=await fixture.Register(passiveAuth);
        var passiveCreated=await CompositeFixture.Create(passive,CompositeFixture.Intent("隔离技能验收"));
        Check(passiveCreated.Accepted,"separate QA actor initially created normally");passiveId=passiveCreated.CharacterId;
        await CompositeFixture.Select(passive,passiveId);
        // Only the second actor receives the existing explicit QA profile.
        // This test checks composition; it does not prove ordinary acquisition.
        string setupId=Guid.NewGuid().ToString("N");
        fixture.Host.BeforeHandle=packet=>
        {
            if(packet.Opcode!=Op.Ping||packet.Json<EmptyRequest>().RequestId!=setupId)return;
            fixture.Host.CombatSkills!.PrepareIsolatedQa(passiveId,1223,53,5000000,5000000);
            fixture.Host.BeforeHandle=null;
        };
        await passive.Call(Op.Ping,new EmptyRequest{RequestId=setupId});
        var start=await Skill(passive);Check(start.Hp==10&&start.Quote!.CanLearn,"explicit QA profile admitted");
        var learned=(await passive.Call(CombatSkillOp.LearnOrUpgrade,new CombatSkillRequest{ExpectedRevision=start.Revision})).Json<CombatSkillReply>();
        Check(learned.Accepted&&learned.Saved&&learned.State!.PassiveActive,"QA learning commits with city enabled");
        Check(learned.State!.Experience==4910000&&learned.State.Cash==4955000,"exact source tuition");
        passiveExperience=learned.State.Experience;passiveCash=learned.State.Cash!.Value;
        var unadmitted=await Skill(ordinary);
        Check(!unadmitted.Enabled&&unadmitted.Learned.Count==0&&unadmitted.Sect==0&&unadmitted.Route==0,"ordinary actor receives no school or skill");
        var denied=(await ordinary.Call(CombatSkillOp.LearnOrUpgrade,new CombatSkillRequest{ExpectedRevision=unadmitted.Revision})).Json<CombatSkillReply>();
        Check(!denied.Accepted&&denied.Code=="combat_profile_not_admitted","ordinary actor cannot borrow other QA ownership");

        await Walk(fixture,ordinary,"yesou");
        var before=await Story(ordinary);
        var opened=(await ordinary.Call(StarterStoryOp.Open,new StarterStoryOpenRequest{NpcKey="yesou",ExpectedRevision=before.State!.Revision})).Json<StarterStoryReply>();
        Check(opened.Accepted&&opened.Menu is not null,"real source quest NPC dialogue context");
        var accepted=(await ordinary.Call(StarterStoryOp.Accept,new StarterStoryTaskRequest{TaskId=261,Session=opened.Menu!.Session,ExpectedRevision=opened.State!.Revision})).Json<StarterStoryReply>();
        Check(accepted.Accepted&&accepted.Saved,"ordinary quest accept with separate active passive");
        var completed=(await ordinary.Call(StarterStoryOp.Finish,new StarterStoryTaskRequest{TaskId=261,Session=accepted.Menu!.Session,ExpectedRevision=accepted.State!.Revision})).Json<StarterStoryReply>();
        Check(completed.Accepted&&completed.Saved&&completed.State!.Experience==10&&completed.State.Cash==0,"quest grant affects only ordinary actor");
        Check(completed.State!.Tasks.Single(t=>t.TaskId==261).Completed,"original first quest committed");
        fixture.Clock.Advance(TimeSpan.FromSeconds(11));
        CombatSkillState healed=await Skill(passive);
        for(int n=0;healed.Hp==10&&n<80;n++){await Task.Delay(100);healed=await Skill(passive);}
        Check(healed.Hp>10&&healed.Hp<=healed.MaxHp,"shared scheduler heals only the admitted owner");
        Check(healed.Experience==passiveExperience&&healed.Cash==passiveCash,"quest reward does not change skill owner's economy");
        Check(healed.PointContribution==25&&healed.PercentContribution==1,"quest save does not duplicate passive aggregate");
        var ordinaryAfter=await Story(ordinary);
        Check(ordinaryAfter.State!.Experience==10&&ordinaryAfter.State.Cash==0,"passive checkpoint preserves ordinary quest reward");
        Check((await Skill(ordinary)).Hp==unadmitted.Hp,"passive does not heal ordinary actor");
    }
    // Read only the saved public gameplay values, never write/import a checkpoint.
    using(var disk=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(temporary,"business-world.json"))))
        savedHp=disk.RootElement.GetProperty("AdventurePlayers").GetProperty(passiveId.ToString()).GetProperty("Hp").GetInt32();
    await using(var reopened=new CompositeFixture(root,maps,temporary))
    {
        await reopened.Host.StartAsync();
        await using var ordinary=await reopened.Login(ordinaryAuth);await CompositeFixture.Select(ordinary,ordinaryId);
        await using var passive=await reopened.Login(passiveAuth);await CompositeFixture.Select(passive,passiveId);
        var quest=await Story(ordinary);var skill=await Skill(passive);
        Check(quest.State!.Tasks.Single(t=>t.TaskId==261).Completed&&quest.State.Experience==10&&quest.State.Cash==0,"cold reopen retains ordinary reward and completion");
        Check(skill.Hp==savedHp&&skill.Experience==passiveExperience&&skill.Cash==passiveCash,"cold reopen retains actual saved HP and separate tuition");
        Check(skill.Learned.Single(x=>x.Id==1228).BaseLevel==1&&skill.PointContribution==25&&skill.PercentContribution==1,"cold reopen does not relearn or reapply");
        Check(!(await Skill(ordinary)).Enabled,"cold reopen does not admit ordinary character");
        Check((await CompositeFixture.World(ordinary)).Npcs.Count==11,"both-enabled cold host retains city NPC catalog");
    }
}
finally{Directory.Delete(temporary,true);}
var result=new{passed=true,assertions,movementTicks,scope="Real TCP composition with both optional services enabled; ordinary actor stays normal, second actor explicitly isolated QA",ordinaryActorWasImported=false,privateStateRemoved=!Directory.Exists(temporary),originalGsExecuted=false,godotExecuted=false};
File.WriteAllText(Path.Combine(report,"report.json"),JsonSerializer.Serialize(result,new JsonSerializerOptions{WriteIndented=true}));
Console.WriteLine(JsonSerializer.Serialize(result));
