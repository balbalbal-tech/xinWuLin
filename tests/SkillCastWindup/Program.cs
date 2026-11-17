using System.Diagnostics;
using Jianxia2.Shared;

var baseRules=Fixture.QuietRules;
var rules=baseRules with
{
    TickSeconds=.05f,
    Spawn=new(0,0,0),
    MonsterSpawns=[new(2,0,0)],
    MonsterHp=100,
    MonsterAttack=0,
    MonsterAggroRange=0,
    MonsterAttackRange=0,
    SpawnSafeRadius=0,
    Skills=baseRules.Skills.Select(s=>s.Id=="power"?s with{CastTimeMs=450,InterruptOnMove=false,RequiresLineOfSight=false}:s).ToList(),
};
await using var fixture=new Fixture(rules);
await fixture.Start();
await using var peer=await fixture.Peer();
await peer.Register("windup_"+Guid.NewGuid().ToString("N")[..12]);
uint character=await peer.Create("WindupTest");
var initial=await peer.Select(character);
var target=initial.Monsters.Single();
var timer=Stopwatch.StartNew();
Check.Success(await peer.Action(Op.Cast,new CastRequest{SkillId="power",TargetId=target.Id,TargetGeneration=target.Generation}),"power cast accepted");

var windup=await peer.Fresh(s=>s.Monsters.Single(m=>m.Id==target.Id).Hp==target.Hp&&
    s.Players.Single(p=>p.Id==character).Mp==initial.Players.Single(p=>p.Id==character).Mp-10&&
    s.Players.Single(p=>p.Id==character).Skills.Single(x=>x.Id=="power").ReadyAtUnixMs>s.ServerUnixMs);
Check.Equal(target.Hp,windup.Monsters.Single(m=>m.Id==target.Id).Hp,"target remains unharmed during wind-up");
Check.Equal(450,windup.Players.Single(p=>p.Id==character).Skills.Single(x=>x.Id=="power").CastTimeMs,"server exposes configured wind-up to the skill HUD");
Check.Error(await peer.Action(Op.Move,new MoveRequest{Target=new(3,0,0)}),"cast_in_progress","movement is locked during wind-up");
Check.Error(await peer.Action(Op.Cast,new CastRequest{SkillId="strike",TargetId=target.Id,TargetGeneration=target.Generation}),"cast_in_progress","second skill is rejected during wind-up");

var impact=await peer.Fresh(s=>s.Monsters.Single(m=>m.Id==target.Id).Hp<target.Hp,timeoutMs:4000);
Check.True(timer.ElapsedMilliseconds>=400,"damage applies only after the configured cast time");
Check.Equal(target.Generation,impact.Monsters.Single(m=>m.Id==target.Id).Generation,"impact remains bound to the accepted target life");
Check.Equal(initial.Players.Single(p=>p.Id==character).Mp-10,impact.Players.Single(p=>p.Id==character).Mp,"mana is spent when the cast is accepted");

var staleRules=rules with
{
    MonsterHp=1,
    MonsterRespawnMs=300,
    Skills=rules.Skills.Select(s=>s.Id=="power"?s with{CastTimeMs=1000}:s).ToList(),
};
await using var staleFixture=new Fixture(staleRules);
await staleFixture.Start();
await using var caster=await staleFixture.Peer();
await using var interrupter=await staleFixture.Peer();
await caster.Register("windup_c_"+Guid.NewGuid().ToString("N")[..10]);
await interrupter.Register("windup_i_"+Guid.NewGuid().ToString("N")[..10]);
uint casterId=await caster.Create("WindupCaster");
uint interrupterId=await interrupter.Create("WindupInterrupter");
var casterState=await caster.Select(casterId);
await interrupter.Select(interrupterId);
var firstLife=casterState.Monsters.Single();
var castStart=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
string castRequestId="windup-target-"+Guid.NewGuid().ToString("N");
await FrameCodec.WriteJsonAsync(caster.Stream,Op.Cast,new CastRequest{RequestId=castRequestId,SkillId="power",TargetId=firstLife.Id,TargetGeneration=firstLife.Generation});
var accepted=await caster.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==castRequestId);
Check.Success(accepted.Json<ActionResult>(),"long cast accepted for target life one");
Check.Success(await interrupter.Action(Op.Cast,new CastRequest{SkillId="strike",TargetId=firstLife.Id,TargetGeneration=firstLife.Generation}),"second player defeats target during wind-up");
await interrupter.Fresh(s=>s.Monsters.Single(m=>m.Id==firstLife.Id).Dead);
var newLife=await caster.Fresh(s=>s.Monsters.Single(m=>m.Id==firstLife.Id) is {Dead:false,Generation:2},timeoutMs:4000);
Check.Equal(firstLife.MaxHp,newLife.Monsters.Single(m=>m.Id==firstLife.Id).Hp,"respawn starts at full health before pending impact");
var fizzlePacket=await caster.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==castRequestId+"-impact",timeoutMs:4000);
Check.Error(fizzlePacket.Json<ActionResult>(),"target_generation_mismatch","server reports pending cast fizzle for replaced target life");
var afterImpactWindow=await caster.Fresh(s=>s.ServerUnixMs>=castStart+1300,timeoutMs:4000);
Check.Equal((uint)2,afterImpactWindow.Monsters.Single(m=>m.Id==firstLife.Id).Generation,"late cast does not hit a replacement target life");
Check.Equal(firstLife.MaxHp,afterImpactWindow.Monsters.Single(m=>m.Id==firstLife.Id).Hp,"replacement target remains unharmed by stale pending cast");

var cancelRules=rules with{Skills=rules.Skills.Select(s=>s.Id=="power"?s with{CastTimeMs=800,InterruptOnMove=true}:s).ToList()};
await using var cancelFixture=new Fixture(cancelRules);
await cancelFixture.Start();
await using var canceller=await cancelFixture.Peer();
await canceller.Register("windup_cancel_"+Guid.NewGuid().ToString("N")[..10]);
uint cancelCharacter=await canceller.Create("WindupCancel");
var cancelState=await canceller.Select(cancelCharacter);
var cancelTarget=cancelState.Monsters.Single();
long cancelStart=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
string cancelRequestId="windup-cancel-"+Guid.NewGuid().ToString("N");
await FrameCodec.WriteJsonAsync(canceller.Stream,Op.Cast,new CastRequest{RequestId=cancelRequestId,SkillId="power",TargetId=cancelTarget.Id,TargetGeneration=cancelTarget.Generation});
var cancelAccepted=await canceller.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==cancelRequestId);
Check.Success(cancelAccepted.Json<ActionResult>(),"interruptible cast accepted");
var cancelPending=await canceller.Fresh(s=>s.Players.Single(p=>p.Id==cancelCharacter).Skills.Single(x=>x.Id=="power").ReadyAtUnixMs>s.ServerUnixMs);
long paidCooldown=cancelPending.Players.Single(p=>p.Id==cancelCharacter).Skills.Single(x=>x.Id=="power").ReadyAtUnixMs;
Check.Success(await canceller.Action(Op.Move,new MoveRequest{Target=new(1,0,0)}),"valid movement interrupts wind-up and proceeds");
var interrupted=await canceller.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==cancelRequestId+"-impact",timeoutMs:3000);
Check.Error(interrupted.Json<ActionResult>(),"cast_interrupted","interruption is reported to the client");
var cancelledState=await canceller.Fresh(s=>s.ServerUnixMs>=cancelStart+1000,timeoutMs:4000);
Check.Equal(cancelTarget.Hp,cancelledState.Monsters.Single(m=>m.Id==cancelTarget.Id).Hp,"movement-cancelled power does not deal delayed damage");
Check.Equal(paidCooldown,cancelledState.Players.Single(p=>p.Id==cancelCharacter).Skills.Single(x=>x.Id=="power").ReadyAtUnixMs,"movement interruption does not refund the cooldown");

var damageRules=rules with
{
    MonsterAttack=2,
    MonsterAttackRange=2.5f,
    MonsterAggroRange=10,
    MonsterAttackCooldownMs=100,
    Skills=rules.Skills.Select(s=>s.Id=="power"?s with{CastTimeMs=1000,InterruptOnMove=false,InterruptOnDamage=true}:s).ToList(),
};
await using var damageFixture=new Fixture(damageRules);
await damageFixture.Start();
await using var damaged=await damageFixture.Peer();
await damaged.Register("windup_hit_"+Guid.NewGuid().ToString("N")[..10]);
uint damageCharacter=await damaged.Create("WindupDamage");
var damageInitial=await damaged.Select(damageCharacter);
var protectedTarget=damageInitial.Monsters.Single();
string damageRequestId="windup-hit-"+Guid.NewGuid().ToString("N");
await FrameCodec.WriteJsonAsync(damaged.Stream,Op.Cast,new CastRequest{RequestId=damageRequestId,SkillId="power",TargetId=protectedTarget.Id,TargetGeneration=protectedTarget.Generation});
var damageCastAccepted=await damaged.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==damageRequestId);
Check.Success(damageCastAccepted.Json<ActionResult>(),"damage-interruptible cast accepted");
var damageInterrupted=await damaged.Wait(p=>p.Opcode==Op.Result&&p.Json<ActionResult>().RequestId==damageRequestId+"-impact",timeoutMs:4000);
Check.Error(damageInterrupted.Json<ActionResult>(),"cast_interrupted_damage","positive monster damage interrupts power wind-up");
var damagedState=await damaged.Fresh(s=>s.Players.Single(p=>p.Id==damageCharacter).Hp<damageInitial.Players.Single(p=>p.Id==damageCharacter).Hp,timeoutMs:3000);
Check.Equal(protectedTarget.Hp,damagedState.Monsters.Single(m=>m.Id==protectedTarget.Id).Hp,"incoming damage interruption cancels outgoing delayed skill hit");
Check.True(damagedState.Players.Single(p=>p.Id==damageCharacter).Skills.Single(x=>x.Id=="power").ReadyAtUnixMs>damagedState.ServerUnixMs,"incoming damage interruption retains cooldown");
Console.WriteLine($"PASS configurable power wind-up over real TCP ({Check.Assertions} assertions)");
