using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestMap;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    private CombatTestMapCatalog? _combatTestMap;
    private CombatTestCombatService? _combatTestCombat;
    private CombatTestItemPolicy? _combatTestItems;
    private bool _combatTestReturning;
    private void InitializeCombatTest(BusinessServerOptions options)
    {
        if(!options.CombatTestEnabled)
        {
            if(_store.State.CombatTestWorld is not null)throw new InvalidDataException("combat_test_explicit_enable_required_for_loaded_save");
            return;
        }
        if(_adventureMaps is null||_adventureMovement is null||_combatTestMap is null)throw new InvalidDataException("combat_test_navigation_required");
        var rules=CombatTestCombatRules.Load(options.CombatTestRulesPath);
        _combatTestSkillRangeEnabled=options.CombatTestSkillRangeEnabled;
        _combatTestSkillRangeRules=rules;
        _combatTestCombat=new(_combatTestMap,rules);
        _combatTestItems=new(options.CombatTestItemRoot??Path.Combine(AppContext.BaseDirectory,CombatTestItemCatalog.ResourceRelativePath));
        _combatTest=new(_store,true,CombatTestAuthority,CombatTestContact,TravelSourcesSaved,_time,rules.Approach is null?null:rules.Sha256);
        _combatTest.SourcePrimaryAdmission=()=>_combatTestCombat.SourcePrimaryRulesCode;
        _store.ValidateCombatTestExtra=state=>
        {
            if(state.CombatTestWorld is null)return;
            foreach(uint id in state.CombatTestWorld.Players.Keys)
            {
                var p=state.AdventurePlayers[id];
                if(!_adventureMaps.BindingMatches(p)||!_adventureMaps.Contains(p.Position)||
                    state.CombatTestWorld.Players[id].Combat is{} combat&&!_adventureMaps.Contains(combat.ReturnPosition))
                    throw new InvalidDataException("combat_test_history_geometry_invalid");
                _combatTestCombat.Validate(state,id);
            }
        };
        _store.ValidateCombatTestExtra(_store.State);
        _combatTest.ApplyExtraCommand=(state,id,q,now)=>CombatTestItemPolicy.Handles(q.Action)?
            _combatTestItems.Apply(state,id,q.Action,q.ItemInstanceId,q.ItemGeneration,q.EquipmentSlot,q.OperationId,now,q.BagMove,q.EquipmentBagDrop):
            _combatTestCombat.Apply(state,id,q,now);
        _combatTest.PrepareExtraPublication=(next,id,q)=>
        {
            if(next.AdventurePlayers[id].Position.Map==_store.State.AdventurePlayers[id].Position.Map)return (()=>{},()=>{});
            return _npc.PrepareAdventureTransferMembership(new(id,next.Gameplay.Actors[id].Generation),next.AdventurePlayers[id].Position.Map);
        };
        _combatTest.DecorateSkill=(state,id,view)=>DecorateCombatTestSkill(state,id,view,rules);
        _combatTest.DecorateState=(state,id,view)=>view with
        {
            CombatApproachReach=CombatTestGuaranteedApproachReach(state,id,rules),
            Combat=_combatTestCombat.Snapshot(state,id,Now),Items=CombatTestItemPolicy.View(state,id,Now),
            EquippedWeaponType=CombatTestItemPolicy.EquippedStats(state.AdventurePlayers[id]).WeaponType,
            ItemCatalogSha256=CombatTestItemPolicy.CatalogSha256,CombatManaCost=rules.ManaCost,CombatStaminaCost=rules.StaminaCost,CombatCooldownMs=rules.CooldownMs,
            Menu=view.Map==105?[new("travel-return",view.Hp<=0?"复活回泉州（测试）":"返回泉州",true),new("reset-monsters","重置测试怪物",view.Hp>0)]:view.Menu
        };
    }
    // NEW conservative endpoint-planning hint. Only the already learned and
    // already executable catalog members contribute; an empty set grants nothing.
    internal static double? CombatTestGuaranteedApproachReach(OnlineState state,uint id,CombatTestCombatRules rules)
    {
        if(state.CombatTestWorld?.Players.GetValueOrDefault(id) is not{} test)return null;
        double minimum=double.PositiveInfinity;
        foreach(var (skillId,level) in test.Learned)
            if(level>0&&CombatTestCatalog.TryGet(skillId,out var skill)&&CombatTestCombatService.Executable(skill))
                minimum=Math.Min(minimum,rules.TargetRangeLimit(skill.UseRange));
        return minimum<.5?minimum:null;
    }
    // Shared by the actual Host skill-page callback and the service-chain regression.
    // This exact identity is presentation metadata, never a new execution capability.
    internal static CombatTestSkillSnapshot DecorateCombatTestSkill(OnlineState state,uint id,
        CombatTestSkillSnapshot view,CombatTestCombatRules rules)
    {
        var source=CombatTestCatalog.Single(view.SkillId);
        bool supported=CombatTestCombatService.Executable(source);
        return view with{Executable=supported,UnavailableCode=CombatTestCombatService.UnsupportedCode(source),CooldownMs=supported?rules.CooldownMs:null,
            ExecutionKind=supported?(state.CombatTestWorld?.Players.GetValueOrDefault(id)?.SourcePrimary is not null&&CombatTestSourcePrimaryPolicy.Supports(view.SkillId,view.Level)?CombatTestSourcePrimaryPolicy.ExecutionKind:view.SkillId==2439?"test-proxy-circle-pulse":"test-proxy-single-impact"):"unsupported",VisualCoverage=state.CombatTestWorld?.Players.GetValueOrDefault(id)?.SourcePrimary is not null&&CombatTestSourcePrimaryPolicy.Supports(view.SkillId,view.Level)?"unbound":supported&&view.SkillId==2423&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2451&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2336&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2328&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2360&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2440&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2438&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2439&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2429&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":supported&&view.SkillId==2452&&((state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male")||(state.AdventurePlayers[id].AppearanceId==10212&&state.AdventurePlayers[id].Gender=="female"))?"original-chant-channel-ready-go-hit-missile-empty":supported&&view.SkillId==41&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-chant-channel-damage-sound-ready-hit-empty-go-unbound":supported&&view.SkillId==25&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-chant-ready-channel-go-alias-unbound-hit-mesh-unbound":supported&&view.SkillId==2329&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-chant-channel-ready-go-hit-missile-empty":supported&&view.SkillId==2458&&((state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male")||(state.AdventurePlayers[id].AppearanceId==10212&&state.AdventurePlayers[id].Gender=="female"))?"original-chant-ready-go-hit-missile-sound-empty":supported&&view.SkillId==2359&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-chant-channel-ready-go-hit-missile-empty":supported&&view.SkillId==38&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-chant-ready-hit-damage-sound-go-unbound":supported&&view.SkillId==24&&((state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male")||(state.AdventurePlayers[id].AppearanceId==10212&&state.AdventurePlayers[id].Gender=="female"))?"original-chant-ready-channel-go-hit-unbound":supported&&view.SkillId==27&&state.AdventurePlayers[id].AppearanceId==1011&&state.AdventurePlayers[id].Gender=="male"?"original-chant-ready-go-hit-empty-missile-unbound":supported&&view.SkillId is 35 or 36&&state.AdventurePlayers[id].AppearanceId==AdventureInitialPolicy.AppearanceId&&state.AdventurePlayers[id].Gender=="male"?"original-main-stage-only":"unbound",
            SourceClientSkillId=view.SkillId==2423?11280:view.SkillId==2451?12076:view.SkillId==2336?11802:view.SkillId==2328?1034:view.SkillId==2360?11027:view.SkillId==2440?11393:view.SkillId==2438?11391:view.SkillId==2439?11392:view.SkillId==2429?11019:view.SkillId==2452?12077:view.SkillId==41?11075:view.SkillId==25?11040:view.SkillId==2329?11022:view.SkillId==2458?11926:view.SkillId==2359?1038:view.SkillId==24?11036:view.SkillId==27?11037:view.SkillId==35?11069:view.SkillId==36?11070:view.SkillId==38?11072:view.SkillId==39?11073:null};
    }
    private void CombatTestCommitted(Peer peer,uint id,int oldMap,long oldRevision)
    {
        var p=_store.State.AdventurePlayers[id];
        if(p.Position.Map!=oldMap)
        {
            _adventurePath?.Forget(id,peer.Id);_adventureMovement!.Unbind(id,peer.Id);_adventureMovement.Bind(id,peer.Id);
            InvalidateStarterSessions(peer);_ordinaryStorage?.Invalidate(peer.Id);_combatLessonContacts.Remove(peer.Id);
            BindTravelSelection(peer,id);peer.TravelMap=p.Position.Map==105?105:0;
        }
        else _adventureMovement!.ObserveStoppedRevision(id,peer.Id,p.CharacterGeneration,oldRevision,p.Revision,p.Position);
    }
    private string CombatTestTravelEpoch(StoredAdventurePlayer p)=>_store.State.CombatTestWorld?.Players.GetValueOrDefault(p.CharacterId)?.Combat is{} combat?
        AdventureInitialPolicy.Digest("combat-test-map-epoch:"+combat.Epoch):"initial";
    private bool CombatTestIsolated(Peer p)=>_store.State.CombatTestWorld is not null&&p.Character is uint id&&_store.State.AdventurePlayers.ContainsKey(id);
    private static bool CombatTestIsolationAllows(ushort op)=>CombatTestOpcode(op)||op is
        Op.Ping or Op.Logout or Op.CharacterLeave or Op.CharacterList or Op.CharacterSelect or Op.AuthLogin or Op.AuthResume or
        AdventureMovementOp.StateRequest or AdventureMovementOp.Move or AdventureMovementOp.Stop or
        PathMovementOp.Negotiate or PathMovementOp.Heartbeat or PathMovementOp.Intent or PathMovementOp.Stop or
        AdventureOp.WorldRequest or BusinessOp.StateRequest or BusinessOp.EventsRequest or FactionTravelOp.StateRequest or FactionTravelOp.Ready;
}
