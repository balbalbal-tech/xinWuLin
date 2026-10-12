using System.Globalization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

internal sealed partial class CombatTestCombatService
{
    internal static bool HasPopulationUpgrade(OnlineState state,uint id)=>
        state.AdventurePlayers.TryGetValue(id,out var p)&&p.Position.Map==105&&
        state.CombatTestWorld?.Players.GetValueOrDefault(id)?.Combat is{} c&&
        c.DeploymentId!=CombatTestDeployment.HumanoidDense&&CombatTestDeployment.Known(c.DeploymentId);
    private static int MaximumGeneration(StoredCombatTestCombat c)=>Math.Max(c.SpawnGeneration,c.Monsters.Values.Select(m=>m.Generation).DefaultIfEmpty(0).Max());
    private static string PopulationOperation(string world,uint id,int generation,StoredCombatTestPopulationUpgrade r)=>AdventureInitialPolicy.Digest(
        string.Join("|","new-system-population-v5",world,id.ToString(CultureInfo.InvariantCulture),generation.ToString(CultureInfo.InvariantCulture),
            r.Epoch,r.AfterReceiptCount.ToString(CultureInfo.InvariantCulture),r.TestRevisionBefore.ToString(CultureInfo.InvariantCulture),
            r.UnixMs.ToString(CultureInfo.InvariantCulture),r.BeforeDeployment??"legacy-five",r.BeforeMaximumGeneration.ToString(CultureInfo.InvariantCulture)))[..32];
    internal string PreparePopulationUpgrade(OnlineState next,uint id,long now)
    {
        if(!HasPopulationUpgrade(next,id))return "combat_test_population_current";
        var world=next.CombatTestWorld!;var t=world.Players[id];var c=t.Combat!;
        if(c.PopulationUpgrade is not null)return "combat_test_population_history_invalid";
        long previous=Math.Max(t.Receipts[^1].AcceptedUnixMs,c.Respawns?.LastOrDefault()?.UnixMs??0);
        if(now<previous||now>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds())return "combat_test_clock_invalid";
        if(t.Revision>=AdventureInitialPolicy.MaximumRevision-2||MaximumGeneration(c)>=1_000_000)
            return "combat_test_population_capacity";
        var row=new StoredCombatTestPopulationUpgrade{AfterReceiptCount=t.Receipts.Count,UnixMs=now,Epoch=c.Epoch,
            TestRevisionBefore=t.Revision,TestRevisionAfter=checked(t.Revision+1),BeforeDeployment=c.DeploymentId,BeforeMaximumGeneration=MaximumGeneration(c)};
        row.OperationId=PopulationOperation(world.WorldId,id,t.Generation,row);
        ApplyPopulationUpgrade(c,row,world.WorldId,id,t.Generation);
        c.PopulationUpgrade=row;t.Revision=row.TestRevisionAfter;return "";
    }
    private void ApplyPopulationUpgrade(StoredCombatTestCombat c,StoredCombatTestPopulationUpgrade row,string world,uint id,int generation)
    {
        if(c.DeploymentId==CombatTestDeployment.HumanoidDense||!CombatTestDeployment.Known(c.DeploymentId)||row.BeforeDeployment!=c.DeploymentId||
            row.BeforeMaximumGeneration!=MaximumGeneration(c)||row.Epoch!=c.Epoch||row.OperationId!=PopulationOperation(world,id,generation,row))
            throw new InvalidDataException("combat_test_population_replay");
        c.SpawnGeneration=NextFullGeneration(c,CombatTestDeployment.HumanoidDense);
        c.DeploymentId=CombatTestDeployment.HumanoidDense;c.Respawns??=[];
        // Retire old visual events because four IDs now identify humanoid lives.
        // LastEventId remains monotonic; historical resolutions are never erased.
        c.Events.Clear();Spawn(c);
    }
}
