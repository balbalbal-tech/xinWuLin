using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW hash-only transport cache. Preparation never changes an admitted cursor.
// Both domains and the complete view publish together after every admission gate.
internal sealed class CombatTestWorldSyncBuffer
{
    internal sealed record Owner(long Connection, CombatTestViewBinding View);
    internal sealed record Candidate(Owner Owner, CombatTestState State, CombatTestWorldSyncReply Metadata);
    private Candidate? _admitted;
    private bool _cacheReady;
    internal bool Recovering { get; private set; }
    internal bool Failed { get; private set; }
    internal void Clear() { _admitted=null;_cacheReady=false;Recovering=Failed=false; }
    internal void DropCachedRows() => _cacheReady=false;
    internal bool Recover()
    {
        _cacheReady=false;
        if(Recovering){Failed=true;return false;}
        Recovering=true;return true;
    }
    internal CombatTestWorldSyncRequest Request(Owner owner)
    {
        var old=_cacheReady&&_admitted?.Owner==owner?_admitted:null;
        return new(){KnownCombatEpoch=old?.State.Combat?.Epoch??"",InventoryHash=old?.Metadata.Inventory.Hash??"",MonsterHash=old?.Metadata.Monsters.Hash??""};
    }
    private static bool SameScope(CombatTestState a,CombatTestState b)=>a.CharacterId==b.CharacterId&&a.Generation==b.Generation&&a.Map==b.Map&&
        a.PolicyId==b.PolicyId&&a.ItemCatalogSha256==b.ItemCatalogSha256&&a.CombatApproachReach==b.CombatApproachReach&&
        (a.Combat is null&&b.Combat is null || a.Combat is {} x&&b.Combat is {} y&&x.PolicyId==y.PolicyId&&x.Epoch==y.Epoch&&
        x.RulesSha256==y.RulesSha256&&x.SourceCatalogSha256==y.SourceCatalogSha256&&x.DeploymentId==y.DeploymentId&&x.GsMap==y.GsMap&&x.ClientMap==y.ClientMap);
    internal bool TryPrepare(Owner owner,CombatTestReply reply,out Candidate candidate)
    {
        candidate=null!;
        if(Failed||!CombatTestApproachReachContract.ValidReply(reply)||reply.State is not{} state||state.Items is null||state.Combat is {Monsters:null}||!reply.Saved||!reply.SkillsDetached||!CombatTestWorldSyncCodec.ValidMetadata(reply.WorldSync)||
            owner.Connection<=0||owner.View.AuthenticationEpoch<=0||owner.View.ViewEpoch<=0||
            state.CharacterId!=owner.View.CharacterId||state.Generation!=owner.View.CharacterGeneration||state.Map!=owner.View.GsMap)return false;
        var meta=reply.WorldSync!;
        var old=_admitted?.Owner==owner?_admitted:null;
        bool unchanged=meta.Inventory.Mode=="unchanged"||meta.Monsters.Mode=="unchanged";
        if(unchanged&&(!reply.Accepted||reply.RequestOpcode!=CombatTestOp.StateRequest||Recovering||!_cacheReady||old is null||!SameScope(old.State,state)))return false;
        if(meta.Inventory.Mode=="unchanged")
        {
            if(state.Items.Count!=0||meta.Inventory.Hash!=old!.Metadata.Inventory.Hash||meta.Inventory.Count!=old.State.Items.Count)return false;
            state=state with{Items=old.State.Items};
        }
        if(meta.Monsters.Mode=="unchanged")
        {
            if((state.Combat?.Monsters.Count??0)!=0||meta.Monsters.Hash!=old!.Metadata.Monsters.Hash||meta.Monsters.Count!=(old.State.Combat?.Monsters.Count??0))return false;
            if(state.Combat is{} combat)state=state with{Combat=combat with{Monsters=old.State.Combat!.Monsters}};
        }
        if(!CombatTestEnvelope.Valid(state,true)||!CombatTestItemGate.ValidInventory(state)||
            meta.Inventory.Count!=state.Items.Count||meta.Monsters.Count!=(state.Combat?.Monsters.Count??0)||
            meta.Inventory.Hash!=CombatTestWorldSyncCodec.InventoryHash(state)||meta.Monsters.Hash!=CombatTestWorldSyncCodec.MonsterHash(state))return false;
        if(old is not null&&(state.Revision<old.State.Revision||state.ActorRevision<old.State.ActorRevision||state.PlayerRevision<old.State.PlayerRevision))return false;
        // Reuse the exact original projection rules, without publishing either
        // projection, rather than weakening them for cache references.
        var equipment=new CombatTestEquipmentProjection();
        var v=owner.View;var binding=new CombatTestEquipmentBinding(v.AuthenticationEpoch,v.ViewEpoch,v.CharacterId,v.CharacterGeneration,v.MovementSession,v.MapEpoch,v.GsMap,v.ClientMap);
        if(!equipment.Bind(binding)||old is not null&&!equipment.TryApply(binding,old.State,true)||!equipment.TryApply(binding,state,true))return false;
        if(state.Map==105)
        {
            var monsters=new CombatTestMonsterProjection();
            if(!monsters.Bind(v)||old is not null&&!monsters.TryApply(v,old.State)||!monsters.TryApply(v,state))return false;
        }
        // Own immutable array containers, including for snapshot inputs supplied
        // by tests/callers. Records inside are immutable protocol rows.
        state=state with{Items=Array.AsReadOnly(state.Items.ToArray()),Combat=state.Combat is{} c?c with{Monsters=Array.AsReadOnly(c.Monsters.ToArray())}:null};
        candidate=new(owner,state,meta);return true;
    }
    internal void Commit(Candidate candidate,bool reusable=true){_admitted=candidate;_cacheReady=reusable;Recovering=false;}
}
