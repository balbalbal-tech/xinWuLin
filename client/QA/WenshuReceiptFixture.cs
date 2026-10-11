using Jianxia2.Client.Business;
using Jianxia2.Client.SkillVisual;
using Jianxia2.Shared;

namespace Jianxia2.Client.QA;

// Synthetic immutable protocol records, shared only by independent receipt/native QA.
// This helper does not issue commands, calculate hit rolls, or mutate a live scene/state.
internal static class WenshuReceiptFixture
{
    internal static readonly CombatTestViewBinding binding=new CombatTestViewBinding(1,1,10,1,"movement","map",105,10008);
    internal static readonly CombatTestMonsterSnapshot[] monsters=new[]{"小白兔","小灰兔","小黑兔","无赖","小野猪"}.Select((name,index)=>new CombatTestMonsterSnapshot
    {EntityId=105001+index,Generation=1,Revision=1,TemplateKey=name,Name=name,SourceKey="source"+index,ModelResource=CombatTestMonsterProjection.ModelForTemplate(name)!,Position=new Vec3{X=index,Y=0,Z=0},Level=1,Hp=100,MaxHp=100}).ToArray();
    internal static readonly CombatTestState baseline=new CombatTestState{CharacterId=10,Generation=1,ActorRevision=1,PlayerRevision=1,Revision=1,Enabled=true,Map=105,Hp=100,MaxHp=100,Mana=100,
        Combat=new CombatTestCombatSnapshot{Epoch=new string('c',32),RulesSha256=new string('a',64),SourceCatalogSha256=new string('b',64),GsMap=105,ClientMap=10008,Monsters=monsters,ServerTimeMs=1000}};
    internal static CombatTestActionRequest Command(int skill=39)=>new(){RequestId=new string('a',32),OperationId=new string('b',32),Action="cast-skill",Generation=1,ExpectedActorRevision=1,ExpectedPlayerRevision=1,ExpectedTestRevision=1,MovementSession="movement",CombatEpoch=baseline.Combat!.Epoch,SkillId=skill,SkillLevel=1,TargetId=105001,TargetGeneration=1,ExpectedTargetRevision=1};
    internal static CombatTestVisualReceipts Fresh(bool seed=true){var r=new CombatTestVisualReceipts();if(!r.Bind(binding)||seed&&!r.ObserveSnapshot(binding,baseline))throw new InvalidOperationException("fixture_seed");return r;}
    internal static CombatTestReply Reply(int skill=39,bool miss=false,bool lethal=false,bool retaliate=false,bool playerDeath=false)
    {
        var q=Command(skill);int hp=lethal?0:miss?100:75,playerHp=playerDeath?0:retaliate?90:100;var events=new List<CombatTestCombatEvent>();
        void Add(string kind,int damage,int before,int after,int pb=100,int pa=100)=>events.Add(new(events.Count+1,q.OperationId,kind,skill,1,105001,1,damage,before,after,pb,pa,100,99,1000));
        Add("Cast",0,100,100);Add(miss?"Miss":"Damage",miss?0:100-hp,100,hp);
        if(!miss)Add("Hurt",0,hp,hp);if(lethal)Add("Death",0,0,0);else if(retaliate||playerDeath)Add(playerDeath?"PlayerDeath":"Retaliation",100-playerHp,hp,hp,100,playerHp);
        Add("Completed",0,hp,hp,playerHp,playerHp);
        var state=baseline with{ActorRevision=2,PlayerRevision=2,Revision=2,Hp=playerHp,Mana=99,Combat=baseline.Combat! with{Monsters=monsters.Select((m,i)=>i==0?m with{Revision=2,Hp=hp,Lifecycle=lethal?"dead":"alive"}:m).ToArray(),Events=events,LastEventId=events.Count}};
        return new(){RequestId=q.RequestId,RequestOpcode=CombatTestOp.Command,Accepted=true,Saved=true,State=state};
    }
    internal static CombatTestReply Change(CombatTestReply r,Action<CombatTestCombatEvent[]> action){var state=r.State??throw new InvalidOperationException("fixture_state");var combat=state.Combat??throw new InvalidOperationException("fixture_combat");var e=combat.Events.ToArray();action(e);return r with{State=state with{Combat=combat with{Events=e}}};}
}
