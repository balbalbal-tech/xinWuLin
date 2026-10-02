using Jianxia2.Shared;

static class PublicPresentationTests
{
    public static async Task AppearanceWhitelistAndPublicActions()
    {
        await using(var f=new Fixture())
        {
            await f.Start();await using var p=await f.Peer();await p.Register("appearance");
            foreach(var(gender,appearance)in new (string,uint)[]{("male",1011),("male",1012),("female",2011),("female",2012)})
            {
                var packet=await p.Request(Op.CharacterCreate,new CharacterCreateRequest{Name="外观"+appearance,Gender=gender,AppearanceId=appearance});Check.Equal(Op.CharacterListResult,packet.Opcode,"Source appearance variant accepted");var created=packet.Json<CharacterListResult>().Characters.Single(x=>x.AppearanceId==appearance);var s=await p.Select(created.Id);Check.Equal(gender,Phase2.Self(s).Gender,"Gender preserved");Check.Equal(appearance,Phase2.Self(s).AppearanceId,"Source appearance preserved in world state");
            }
            foreach(var(gender,appearance)in new (string,uint)[]{("male",2011),("female",1011),("male",uint.MaxValue)})Check.Error(await p.Action(Op.CharacterCreate,new CharacterCreateRequest{Name="非法外观",Gender=gender,AppearanceId=appearance}),"invalid_appearance","Unresolvable or mismatched appearance rejected");
            Check.Equal(4,(await p.Request(Op.CharacterList,new EmptyRequest())).Json<CharacterListResult>().Characters.Count,"Invalid appearance never inserts character");
        }
        var rules=Fixture.QuietRules with{MonsterSpawns=[new(1,0,0)],MonsterHp=1000,MonsterAggroRange=2,MonsterAttackRange=2,MonsterMoveSpeed=0,MonsterAttack=10,MonsterAttackCooldownMs=60000};await using(var f=new Fixture(rules))
        {
            await f.Start();var(a,ai)=await Phase2.Character(f,"action_a","动作甲");var(b,bi)=await Phase2.Character(f,"action_b","动作乙");var s=await a.Fresh(x=>Phase2.Self(x).Hp<100);uint target=s.Monsters.Single().Id;Check.Success(await a.Action(Op.Cast,new CastRequest{TargetId=target}),"Public strike event fixture");var seen=await b.Fresh(x=>x.Players.Single(p=>p.Id==ai).LastAction=="strike");var actor=seen.Players.Single(p=>p.Id==ai);long strike=actor.LastActionSequence;Check.True(strike>0,"Remote successful action has sequence");Check.Equal(0,actor.Skills.Count,"Public animation action does not expose private skill state");Check.Error(await a.Action(Op.Cast,new CastRequest{TargetId=target}),"cooldown","Failed cast cannot publish animation action");actor=(await b.Fresh()).Players.Single(p=>p.Id==ai);Check.Equal(strike,actor.LastActionSequence,"Rejected cast leaves public action sequence unchanged");Check.Success(await a.Action(Op.Cast,new CastRequest{TargetId=target,SkillId="power"}),"Public power event fixture");actor=(await b.Fresh(x=>x.Players.Single(p=>p.Id==ai).LastAction=="power")).Players.Single(p=>p.Id==ai);Check.True(actor.LastActionSequence>strike,"Next successful action advances remote sequence");long power=actor.LastActionSequence;Check.Success(await a.Action(Op.Cast,new CastRequest{TargetId=ai,SkillId="heal"}),"Public heal event fixture");actor=(await b.Fresh(x=>x.Players.Single(p=>p.Id==ai).LastAction=="heal")).Players.Single(p=>p.Id==ai);Check.True(actor.LastActionSequence>power,"Healing action advances remote sequence");Check.Equal(100,actor.Hp,"Remote healing event accompanies actual healed state");Check.Equal(0,actor.Skills.Count,"Healing does not disclose skill ranks or cooldown collection");await a.DisposeAsync();await b.DisposeAsync();
        }
    }
}
