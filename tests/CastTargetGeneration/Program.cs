using Jianxia2.Shared;

var rules=Fixture.QuietRules with
{
    Spawn=new(0,0,0),
    MonsterSpawns=[new(2,0,0)],
    MonsterHp=1,
    MonsterRespawnMs=1000,
    MonsterAggroRange=0,
    MonsterAttackRange=0,
    MonsterAttack=0,
    SpawnSafeRadius=0,
};
await using var fixture=new Fixture(rules);
await fixture.Start();
await using var peer=await fixture.Peer();
await peer.Register("generation_"+Guid.NewGuid().ToString("N")[..12]);
uint character=await peer.Create("GenerationTest");
var state=await peer.Select(character);
var target=state.Monsters.Single();
Check.Equal((uint)1,target.Generation,"initial target generation is explicit");

Check.Success(await peer.Action(Op.Cast,new CastRequest{SkillId="strike",TargetId=target.Id,TargetGeneration=target.Generation}),"first-life cast accepted");
var defeated=await peer.Fresh(s=>s.Monsters.Single(m=>m.Id==target.Id).Dead);
Check.Equal((uint)1,defeated.Monsters.Single().Generation,"death retains the current life generation");

var respawned=await peer.Fresh(s=>s.Monsters.SingleOrDefault(m=>m.Id==target.Id) is {Dead:false,Generation:2},timeoutMs:7000);
var replacement=respawned.Monsters.Single(m=>m.Id==target.Id);
Check.Equal(target.MaxHp,replacement.Hp,"respawn restores hit points");
Check.Error(await peer.Action(Op.Cast,new CastRequest{SkillId="strike",TargetId=target.Id,TargetGeneration=target.Generation}),"target_generation_mismatch","stale life cast is rejected");
Check.Equal(replacement.Hp,peer.Latest!.Monsters.Single(m=>m.Id==target.Id).Hp,"rejected stale cast does not damage replacement life");

Check.Success(await peer.Action(Op.Cast,new CastRequest{SkillId="strike",TargetId=target.Id,TargetGeneration=replacement.Generation}),"current-life cast accepted");
var defeatedAgain=await peer.Fresh(s=>s.Monsters.Single(m=>m.Id==target.Id).Dead);
Check.Equal((uint)2,defeatedAgain.Monsters.Single().Generation,"current-life cast affects generation two");

Console.WriteLine($"PASS cast target generation over real TCP ({Check.Assertions} assertions)");
