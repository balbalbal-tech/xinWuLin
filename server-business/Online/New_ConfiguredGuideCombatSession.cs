using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.NewWorldCombat;
using XinWuLin.NewWorldCombatHostBridge;
using XinWuLin.NewWorldGuide1203.HostBridge;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One serialized Host session. Core is the ONLY HP/death/respawn producer; population lifecycle hooks are not called.
public sealed class NewConfiguredGuideCombatSession:INewConfiguredCombatSession
{
    private readonly NewConfiguredGuideWorldSave save;private readonly Func<NewConfiguredWorldPosition> position;
    private readonly ConfiguredGuideCombatJournal journal;private readonly WorldCombatCore core;private readonly WorldCombatCore.OwnerHandle owner;
    private readonly object hostGate;private long lastRequest;
    public bool IsFaulted=>core.IsFaulted||save.IsFaulted;
    public NewConfiguredGuideCombatSession(NewConfiguredGuideWorldSave save,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,Func<NewConfiguredWorldPosition> position,TimeProvider? time=null,object? serializedGate=null)
    {
        hostGate=serializedGate??new object();this.save=save;this.position=position;var state=save.Aggregate.Read();var p=position();
        journal=new(hostGate,save.Aggregate,save.OwnerLease??throw new InvalidOperationException("combat_auth_owner"),()=>new(true,state.CharacterId,p.MapEpoch,true,NewConfiguredQuest1201Save.Stored(position())),state.CharacterId,p.MapEpoch);
        var geometry=new ConfiguredWorldHitGeometry(catalog,position);
        lock(hostGate)
        {
            if(state.Combat is null)
            {
                save.Commit(p);
                var roster=population.GetMap(1).Where(e=>e.IsMonster&&e.PrototypeId==1087).Select(e=>new RuntimeMonsterObservation(e.EntityId,e.SourceId,e.ClientMapId,e.PrototypeId,e.Role,e.SourceTable,e.SourceRecordSha256,e.X,e.Y,e.Z,1,true)).ToArray();
                core=WorldCombatCore.CreateFresh(save.Registry,roster,p.MapEpoch,state.CharacterId,journal,geometry,time);
            }
            else core=WorldCombatCore.RestoreCommitted(save.Registry,state.CharacterId,p.MapEpoch,journal,geometry,time);
            owner=core.BindAuthenticatedOwner(state.CharacterId);RefreshOwner();
        }
    }
    private void RefreshOwner(){var p=position();if(!core.UpdateOwner(owner,p.ClientMapId,p.MapEpoch,p.Revision,p.X,p.Z,true)&&!core.RefreshOwnerPose(owner,p.ClientMapId,p.MapEpoch,p.Revision,p.X,p.Z,true))throw new InvalidOperationException("combat_owner_pose_fence");}
    public NewConfiguredCombatResult Attack(NewConfiguredCombatAttack request)
    {
        lock(hostGate)
        {
            var p=position();if(request.Version!=1||request.RequestSequence<=lastRequest||request.RequestSequence<=0)return Result(request,"Rejected:request");lastRequest=request.RequestSequence;
            if(request.MapEpoch!=p.MapEpoch||request.WorldRevision!=p.Revision)return Result(request,"Rejected:scope");
            save.Commit(p);RefreshOwner();var outcome=core.Attack(owner,new(request.RequestSequence,request.MapEpoch,request.WorldRevision,request.EntityId,request.Generation,request.TargetRevision));
            return Result(request,outcome.Code);
        }
    }
    private NewConfiguredCombatResult Result(NewConfiguredCombatAttack r,string code)
    {var p=position();return new(1,r.RequestSequence,p.MapEpoch,p.Revision,code,core.Snapshot().Revision,core.Checkpoint);}
    public bool Tick()
    {
        lock(hostGate)
        {
            var p=position();var outcome=core.Tick(p.MapEpoch);return outcome.Code=="Committed";
        }
    }
    public NewConfiguredCombatHealthPage[] Health()
    {
        lock(hostGate)
        {
            if(IsFaulted)throw new InvalidOperationException("combat_faulted_no_success_view");
            return CombatHealthProjection.BuildCommittedView(core.Snapshot(),core.Checkpoint).Select(p=>new NewConfiguredCombatHealthPage(p.Version,p.CombatInstanceId,p.MapEpoch,p.CombatRevision,p.RegistrySha256,p.SnapshotSha256,p.Page,p.Pages,p.Rows.Select(r=>new NewConfiguredCombatHealthRow(r.EntityId,r.Generation,r.LifeId,r.TargetRevision,r.Hp,r.MaxHp)).ToArray())).ToArray();
        }
    }
    public NewConfiguredEntityState[] ProjectRoster(NewConfiguredEntityState[] source)
    {
        lock(hostGate)
        {
            var state=core.Snapshot();var targets=state.Targets.ToDictionary(t=>t.Identity.EntityId);var result=source.Select(s=>
            {
                if(!targets.TryGetValue(s.Entity.EntityId,out var target))return s;
                var e=s.Entity;var identity=target.Identity;
                if(!e.IsMonster||e.SourceTable!=identity.SourceTable||e.SourceId!=identity.SpawnId||e.PrototypeId!=identity.PrototypeId||e.ClientMapId!=identity.MapId||e.SourceRecordSha256!=identity.BinarySpawnRowSha256)throw new InvalidDataException("combat_roster_source_collision");
                return new NewConfiguredEntityState(e,target.Generation,target.Hp>0);
            }).ToArray();if(result.Count(s=>targets.ContainsKey(s.Entity.EntityId))!=210)throw new InvalidDataException("combat_roster_incomplete");return result;
        }
    }
    public void Dispose(){lock(hostGate){core.Dispose();journal.Dispose();}}
}
