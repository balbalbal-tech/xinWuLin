using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

internal sealed partial class CombatTestCombatService
{
    private static bool Field(StoredCombatTestCombat combat)=>CombatTestDeployment.IsField(combat.DeploymentId);
    private static int DeploymentRank(string? id)=>id is null?0:id==CombatTestDeployment.HumanoidSeven?1:id==CombatTestDeployment.HumanoidField?2:id==CombatTestDeployment.HumanoidDense?3:-1;
    private static bool DeploymentFollows(string? before,string? after)=>DeploymentRank(after)>=0&&DeploymentRank(after)>=DeploymentRank(before);
    private static int NextFullGeneration(StoredCombatTestCombat? combat,string? nextDeployment)
    {
        int previous=combat is null?0:CombatTestDeployment.IsField(nextDeployment)?
            Math.Max(combat.SpawnGeneration,combat.Monsters.Values.Select(m=>m.Generation).DefaultIfEmpty(0).Max()):combat.SpawnGeneration;
        if(previous>=1_000_000)throw new InvalidDataException("combat_test_generation_capacity");
        return checked(previous+1);
    }
    private static void ObserveDeath(StoredCombatTestCombat combat,StoredCombatTestMonster monster,long unixMs)
    {
        if(!Field(combat)||monster.Hp!=0)return;
        long due=checked(unixMs+NewCombatTestMonsterFieldPolicy.Current.RespawnDelayMs);
        if(due>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())throw new InvalidDataException("combat_test_respawn_deadline_overflow");
        monster.RespawnDueUnixMs=due;
    }
    private static StoredCombatTestRespawnTarget[] Due(StoredCombatTestCombat combat,long now)=>combat.Monsters.Values
        .Where(m=>m.Hp==0&&m.RespawnDueUnixMs is long due&&due<=now).OrderBy(m=>m.EntityId)
        .Select(m=>new StoredCombatTestRespawnTarget(m.EntityId,m.Generation,m.Revision,m.RespawnDueUnixMs!.Value)).ToArray();
    internal static bool HasDueRespawn(OnlineState state,uint id,long now)=>
        state.AdventurePlayers.TryGetValue(id,out var p)&&p.Position.Map==105&&
        state.CombatTestWorld?.Players.GetValueOrDefault(id)?.Combat is{} c&&Field(c)&&
        c.Monsters.Values.Any(m=>m.Hp==0&&m.RespawnDueUnixMs is long due&&due<=now);
    private static string RespawnOperation(string world,uint id,int generation,StoredCombatTestRespawn row)=>AdventureInitialPolicy.Digest(
        "new-system-respawn|"+world+"|"+id.ToString(CultureInfo.InvariantCulture)+"|"+generation.ToString(CultureInfo.InvariantCulture)+"|"+
        row.Epoch+"|"+row.AfterReceiptCount.ToString(CultureInfo.InvariantCulture)+"|"+row.TestRevisionBefore.ToString(CultureInfo.InvariantCulture)+"|"+
        row.UnixMs.ToString(CultureInfo.InvariantCulture)+"|"+JsonSerializer.Serialize(row.Targets,BusinessStore.Json))[..32];
    internal string PrepareRespawn(OnlineState next,uint id,long now)
    {
        var world=next.CombatTestWorld!;var t=world.Players[id];var p=next.AdventurePlayers[id];var combat=t.Combat!;
        if(p.Position.Map!=105||!Field(combat)||combat.Respawns is null)return "combat_test_respawn_not_field";
        long previous=Math.Max(t.Receipts[^1].AcceptedUnixMs,Math.Max(combat.Respawns.LastOrDefault()?.UnixMs??0,combat.PopulationUpgrade?.UnixMs??0));
        if(now<previous||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())return "combat_test_clock_invalid";
        var due=Due(combat,now);if(due.Length==0)return "combat_test_respawn_not_due";
        if(combat.Respawns.Count>=CombatTestService.MaximumReceipts||t.Revision>=AdventureInitialPolicy.MaximumRevision-2||
            combat.LastEventId>AdventureInitialPolicy.MaximumRevision-due.Length||due.Any(x=>x.BeforeGeneration>=1_000_000||x.BeforeRevision>=AdventureInitialPolicy.MaximumRevision))
            return "combat_test_respawn_capacity";
        var row=new StoredCombatTestRespawn{AfterReceiptCount=t.Receipts.Count,UnixMs=now,Epoch=combat.Epoch,
            TestRevisionBefore=t.Revision,TestRevisionAfter=checked(t.Revision+1),Targets=due.ToList()};
        row.OperationId=RespawnOperation(world.WorldId,id,t.Generation,row);
        ApplyRespawnRow(combat,row,world.WorldId,id,t.Generation,p.Hp,t.Resources.Mana);
        combat.Respawns.Add(row);t.Revision=row.TestRevisionAfter;return "";
    }
    private void ApplyRespawnRow(StoredCombatTestCombat combat,StoredCombatTestRespawn row,string world,uint id,int generation,int hp,int mana)
    {
        if(!Field(combat)||row.Epoch!=combat.Epoch||row.OperationId!=RespawnOperation(world,id,generation,row)||
            !Due(combat,row.UnixMs).SequenceEqual(row.Targets)||row.Targets.Count<1||row.Targets.Count>CombatTestDeployment.Count(combat.DeploymentId)||
            combat.LastEventId>AdventureInitialPolicy.MaximumRevision-row.Targets.Count)
            throw new InvalidDataException("combat_test_respawn_replay");
        foreach(var target in row.Targets)
        {
            var m=combat.Monsters[target.EntityId];
            if(m.Generation>=1_000_000||m.Revision>=AdventureInitialPolicy.MaximumRevision)
                throw new InvalidDataException("combat_test_respawn_capacity");
            m.Generation=checked(m.Generation+1);m.Revision=checked(m.Revision+1);m.Hp=m.MaxHp;m.RespawnDueUnixMs=null;
            combat.Events.Add(new(++combat.LastEventId,row.OperationId,"Respawn",0,0,m.EntityId,m.Generation,0,0,m.MaxHp,hp,hp,mana,mana,row.UnixMs));
            while(combat.Events.Count>rules.RetainedEvents)combat.Events.RemoveAt(0);
        }
    }
}
