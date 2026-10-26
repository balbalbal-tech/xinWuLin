using Jianxia2.Shared;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTestMap;
namespace Jianxia2.BusinessHost.CombatTest;

// Server observations are bounded replay INPUTS, not cryptographic evidence of
// historical player movement. The operation digest only detects inconsistency.
internal sealed class StoredCombatTestApproach
{
    [JsonRequired] public string PolicyId { get; set; } = CombatTestApproachRules.Identity;
    [JsonRequired] public int AfterReceiptCount { get; set; }
    [JsonRequired] public long UnixMs { get; set; }
    [JsonRequired] public string Epoch { get; set; } = "";
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long TestRevisionBefore { get; set; }
    [JsonRequired] public long TestRevisionAfter { get; set; }
    [JsonRequired] public long EntityId { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public long MonsterRevisionBefore { get; set; }
    [JsonRequired] public AdventurePosition From { get; set; }
    [JsonRequired] public AdventurePosition To { get; set; }
    [JsonRequired] public AdventurePosition ServerObservedOwner { get; set; }
}
internal sealed partial class CombatTestCombatService
{
    // This is only the geometry/source admission predicate. Exact current
    // position is additionally proven by ValidateLedger, never by nav alone.
    private bool PositionBound(StoredCombatTestCombat c,StoredCombatTestMonster m,AdventurePosition birth)=>
        rules.Approach is not{} policy?m.Position==birth:
        c.Moves is not null&&map.Navigation.Contains(m.Position)&&
        AdventureNavigation.Distance(CombatTestMapProfile.Project(birth),CombatTestMapProfile.Project(m.Position))<=policy.BirthTether;

    internal int ApproachIntervalMs=>rules.Approach?.IntervalMs??0;
    private static long LastSystemStamp(StoredCombatTestCombat c)=>Math.Max(c.Respawns?.LastOrDefault()?.UnixMs??0,
        Math.Max(c.PopulationUpgrade?.UnixMs??0,c.Moves?.LastOrDefault()?.UnixMs??0));
    private bool ApproachDue(StoredCombatTestCombat c,long now,long epochStarted)
    {
        if(rules.Approach is not{} policy||c.Moves is not{} moves||c.DeploymentId!=CombatTestDeployment.HumanoidDense)return false;
        long last=Math.Max(epochStarted,moves.LastOrDefault()?.UnixMs??0);
        return policy.AllowsStep(moves.Count,moves.Count(x=>x.Epoch==c.Epoch),now,last);
    }
    private (StoredCombatTestMonster Monster,AdventurePosition To)? SelectApproach(StoredCombatTestCombat c,AdventurePosition owner)
    {
        if(rules.Approach is not{} policy)return null;
        foreach(var m in c.Monsters.Values.OrderBy(m=>m.EntityId))
        {
            if(m.Hp<=0||m.RespawnDueUnixMs is not null||m.Revision>=AdventureInitialPolicy.MaximumRevision)continue;
            var birth=map.GetSpawnPlan(c.DeploymentId).Single(s=>s.Id==m.EntityId).Position;
            if(policy.TryStep(map.Navigation,birth,m.Position,owner,out var to))return(m,to);
        }
        return null;
    }
    internal bool HasDueApproach(OnlineState state,uint id,long now)
    {
        if(rules.Approach is null||!state.AdventurePlayers.TryGetValue(id,out var p)||p.Hp<=0||p.Position.Map!=105||
            state.CombatTestWorld?.Players.GetValueOrDefault(id) is not{} t||t.Combat is not{} c||
            t.Revision>=AdventureInitialPolicy.MaximumRevision-2)return false;
        long started=c.Resolutions.LastOrDefault(r=>r.Intent.Action=="travel-out"&&r.Intent.OperationId==c.Epoch)?.UnixMs??long.MaxValue;
        return ApproachDue(c,now,started)&&now>=Math.Max(t.Receipts[^1].AcceptedUnixMs,LastSystemStamp(c));
    }
    private static string ApproachOperation(string world,uint id,int generation,StoredCombatTestApproach row)
    {
        // OperationId is excluded to avoid a self-referential digest.
        return AdventureInitialPolicy.Digest(string.Join("|",CombatTestApproachRules.Identity,world,
            id.ToString(CultureInfo.InvariantCulture),generation.ToString(CultureInfo.InvariantCulture),
            JsonSerializer.Serialize(new{row.PolicyId,row.AfterReceiptCount,row.UnixMs,row.Epoch,row.TestRevisionBefore,row.TestRevisionAfter,
                row.EntityId,row.Generation,row.MonsterRevisionBefore,row.From,row.To,row.ServerObservedOwner},BusinessStore.Json)))[..32];
    }
    internal string PrepareApproach(OnlineState next,uint id,long now)
    {
        if(!HasDueApproach(next,id,now))return "combat_test_approach_not_due";
        var world=next.CombatTestWorld!;var t=world.Players[id];var c=t.Combat!;var p=next.AdventurePlayers[id];
        var selected=SelectApproach(c,p.Position);if(selected is not{} picked)return "combat_test_approach_no_segment";
        var row=new StoredCombatTestApproach{AfterReceiptCount=t.Receipts.Count,UnixMs=now,Epoch=c.Epoch,
            TestRevisionBefore=t.Revision,TestRevisionAfter=checked(t.Revision+1),EntityId=picked.Monster.EntityId,
            Generation=picked.Monster.Generation,MonsterRevisionBefore=picked.Monster.Revision,From=picked.Monster.Position,
            To=picked.To,ServerObservedOwner=p.Position};
        row.OperationId=ApproachOperation(world.WorldId,id,t.Generation,row);
        long started=c.Resolutions.Last(r=>r.Intent.Action=="travel-out"&&r.Intent.OperationId==c.Epoch).UnixMs;
        ApplyApproachRow(c,row,world.WorldId,id,t.Generation,p.Hp,started);
        t.Revision=row.TestRevisionAfter;return "";
    }
    private void ApplyApproachRow(StoredCombatTestCombat c,StoredCombatTestApproach row,string world,uint id,int generation,int hp,long epochStarted)
    {
        if(hp<=0||row.PolicyId!=CombatTestApproachRules.Identity||row.Epoch!=c.Epoch||
            row.OperationId!=ApproachOperation(world,id,generation,row)||!ApproachDue(c,row.UnixMs,epochStarted))
            throw new InvalidDataException("combat_test_approach_replay");
        var selected=SelectApproach(c,row.ServerObservedOwner);
        if(selected is not{} picked||picked.Monster.EntityId!=row.EntityId||picked.Monster.Generation!=row.Generation||
            picked.Monster.Revision!=row.MonsterRevisionBefore||picked.Monster.Position!=row.From||picked.To!=row.To)
            throw new InvalidDataException("combat_test_approach_segment_replay");
        picked.Monster.Position=row.To;picked.Monster.Revision=checked(picked.Monster.Revision+1);c.Moves!.Add(row);
    }
}
