using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Shared;
using LegacyPacket=Jianxia2.Shared.Packet;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private int _mobileTumoManaCost;
    private sealed class TumoSession(MobileSelection scope)
    {
        internal readonly MobileSelection Scope=scope;
        internal readonly string Token=Convert.ToHexString(RandomNumberGenerator.GetBytes(16));
        internal long StateSequence,MovementSerial;
        internal string LastAvailability="";
        internal TumoCast? Cast;
    }
    private sealed class TumoCast(MobilePlayerSenderLease lease,MobileOrdinaryMapEntry target,StoredMobileTumoCast receipt,MobileBladeActionDefinition definition,
        MobileSpellStage stage,long timestamp,long movementSerial)
    {
        internal readonly MobilePlayerSenderLease Lease=lease;
        internal readonly MobileOrdinaryMapEntry Target=target;
        internal readonly object TargetCreation=target.CreationIdentity;
        internal readonly StoredMobileTumoCast Receipt=receipt;
        internal readonly MobileBladeActionDefinition Definition=definition;
        internal readonly MobileSpellStage Stage=stage;
        internal readonly long Timestamp=timestamp,MovementSerial=movementSerial;
        internal long? WuyingFirstImpactTimestamp;
        internal WuyingThreeScheduleFence? WuyingAcceptedFence;
        internal LieyangTwoScheduleFence? LieyangAcceptedFence;
        internal bool CastSent;
        internal bool ChannelSent;
    }
    private readonly Dictionary<long,TumoSession> _mobileTumoSessions=[];
    private static void ValidateMobileTumoOptions(MobileBootstrapOptions o)
    {
        if(o.EnableTumoDemo)throw new ArgumentException(MobileBladeActionContract.LegacyReplacementError);
        if(new[]{o.EnableBladeActionDemo,o.EnableBladeRootCombat,o.EnableBladeRootField,o.EnableBladeRootEndurance}.Count(x=>x)>1)throw new ArgumentException("mobile_blade_action_profiles_mutually_exclusive");
        if(!o.EnableBladeActionDemo&&!o.EnableBladeRootCombat&&!o.EnableBladeRootField&&!o.EnableBladeRootEndurance)return;
        if(o.Audience!=MobileBootstrapAudience.GodotEquipmentCrossMapAdmission||o.MobileMapId!=25||
            !o.EnableBoundedPortalLifetimeTransfer||!o.EnableMultiCornerPath||o.EnableOwnerHpAdmission||o.NpcStopAfterSteps is not null||o.NpcFaceOwnerAfterStop)
            throw new ArgumentException("mobile_tumo_demo_fresh_bounded_equipment25_8_required");
        // Startup-only exact option exclusion. No old gameplay is enabled by
        // this independent action-demo capability.
        foreach(var p in typeof(MobileBootstrapOptions).GetProperties())
            if(p.PropertyType==typeof(bool)&&p.Name.StartsWith("Enable",StringComparison.Ordinal)&&
                p.Name is not(nameof(MobileBootstrapOptions.EnableBladeActionDemo) or nameof(MobileBootstrapOptions.EnableBladeRootCombat) or nameof(MobileBootstrapOptions.EnableBladeRootField) or nameof(MobileBootstrapOptions.EnableBladeRootEndurance) or nameof(MobileBootstrapOptions.EnableMultiCornerPath) or nameof(MobileBootstrapOptions.EnableBoundedPortalLifetimeTransfer))&&
                p.GetValue(o) is true)throw new ArgumentException("mobile_tumo_demo_other_capability:"+p.Name);
    }
    private void InitializeMobileTumoDemo()
    {
        if(!MobileTumoDemoEnabled)return;
        if(MobileBladeRootCombatEnabled){OrdinaryRootCombatArithmetic.ValidateSource();OrdinaryBladeRootCombatArithmetic.ValidateSource();OrdinaryGloveRootCombatArithmetic.ValidateSource();OrdinaryStaffRootCombatArithmetic.ValidateSource();MobileRootMedicinePolicy.ValidateSource();}
        var root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        if(MobileBladeRootEnduranceEnabled)BladeRootEnduranceDefinitions.ValidateOriginalSources(root);
        else if(MobileBladeRootCombatEnabled)BladeRootCombatDefinitions.ValidateOriginalSources(root);
        else BladeActionDefinitions.ValidateOriginalSources(root);
        _mobileTumoManaCost=BladeActionDefinitions.Tumo.ManaCost;
        if(_mobileTumoManaCost!=1||BladeActionDefinitions.Wubu.ManaCost!=_mobileTumoManaCost)
            throw new InvalidDataException("blade_action_source_mana_domain");
    }
    private TumoSession TumoSessionFor(Peer peer)
    {
        var scope=peer.MobileWorld??throw new InvalidOperationException("mobile_tumo_scope_missing");
        if(!_mobileTumoSessions.TryGetValue(peer.Id,out var session)||!ReferenceEquals(session.Scope,scope))
            _mobileTumoSessions[peer.Id]=session=new(scope);
        return session;
    }
    private bool TumoOwner(Peer peer,out MobileSelection scope,bool speed=false)
    {
        scope=peer.MobileWorld!;
        return MobileTumoDemoEnabled&&peer.TumoDemoAccepted&&peer.BladeRootCombatAccepted==MobileBladeRootCombatSingleEnabled&&peer.BladeRootFieldAccepted==MobileBladeRootFieldEnabled&&peer.BladeRootEnduranceAccepted==MobileBladeRootEnduranceEnabled&&_mobileTumoManaCost==1&&MobileAuthority(peer)&&
            scope is{Ready:true,Runtime:{} runtime,PlayerConnection:{} lease}&&(!speed||scope.SpeedReady)&&
            scope.Registry.IsLive(runtime)&&TryValidateMobilePlayerSender(lease,out var current)&&ReferenceEquals(current,peer)&&
            MobileTumoDemoPolicy.Eligible(_store.State,scope.Character);
    }
    private MobileOrdinaryMapEntry? KnownTumoTarget(MobileSelection scope,uint uid=28732)
    {
        if(!TumoTargetAllowed(uid)||scope.Map.MobileMapId!=8||_mobileOrdinaryMaps?.Find(8,uid) is not{} entry||
            entry.Instance!=scope.Instance||!ReferenceEquals(entry.PlayerRegistry,scope.Registry)||
            !scope.OrdinaryEntries.Contains(entry)||!scope.Knows(uid,entry.CreationIdentity))return null;
        var actual=entry.Creature.Capture();var root=entry.Creature.InspectRuntime();
        return (!MobileBladeRootEnduranceEnabled||entry.Creature.CombatTargetHealth==MobileBladeRootEnduranceContract.TargetHealth)&&actual.Live&&!actual.IsDead&&actual.ResourceState.Hp>0&&actual.Guid==ObjGuid.Create(uid,10)&&
            ReferenceEquals(actual.CreationIdentity,entry.CreationIdentity)&&root.Live&&!root.IsDead&&root.PoolResolvesSame?entry:null;
    }
    private bool TumoIdle(MobileSelection scope)
    {
        var actual=scope.Registry.CaptureMetric(scope.Runtime!);
        return actual.Resources.Hp>0&&!actual.State.Moving&&scope.Registry.IsMetricSpatialTransferReady(scope.Runtime!);
    }
    private string TumoStatus(Peer peer,MobileSelection scope,MobileTumoWeaponState weapon,MobileOrdinaryMapEntry? target,long now)
    {
        if(RootMedicinePending(peer)||(MobileSelfSupportBusy(peer)||MobileWuxiangPending(peer)))return "busy";
        if(!AllBusinessSaved)return "save_pending";
        if(!scope.SpeedReady)return "loading";
        if(_store.State.MobileTumoCasts![scope.Character] is{} ledger&&(ledger.Casts.Count>=MobileTumoDemoPolicy.MaximumCasts||ledger.Casts.LastOrDefault() is{Status:"pending"}))return "busy";
        if(MobileBladeRootCombatEnabled&&now<MobileTumoDemoPolicy.MaximumAcceptedMs(_store.State,scope.Character))return "clock_unavailable";
        if(scope.Map.MobileMapId!=8)return "wrong_map";
        if(!weapon.Known||!weapon.Approved)return "weapon_required";
        if(target is null)return "target_unavailable";
        if(!TumoIdle(scope))return "moving";
        int mp=scope.Registry.CaptureMetric(scope.Runtime!).Resources.Mp;
        if(MobileBladeRootCombatEnabled)
        {
            var definitions=MobileBladeRootEnduranceEnabled?BladeRootEnduranceDefinitions.All:BladeRootCombatDefinitions.All;
            var eligible=definitions.Where(d=>MobileLuohanRootContract.MatchesEquipment(d,weapon)).ToArray();
            if(eligible.Length==0)return "weapon_required";
        }
        else if(mp<_mobileTumoManaCost)return "mana_insufficient";
        return "ready";
    }
    private void PublishMobileTumoState(Peer peer,string requestId="",string code="",MobileBladeRootImpactWitness? impactWitness=null)
    {
        if(!TumoOwner(peer,out var scope))
        {if(requestId.Length!=0)Result(peer,MobileTumoDemoOp.StateRequest,requestId,false,"mobile_tumo_scope_unavailable");return;}
        var session=TumoSessionFor(peer);var id=scope.Character;var player=_store.State.AdventurePlayers[id];
        var actor=_store.State.Gameplay.Actors[id];var ledger=_store.State.MobileTumoCasts![id];
        var weapon=MobileTumoEquipmentPolicy.View(_store.State,id);var known=KnownTumoTargets(scope);var target=MobileBladeRootEnduranceEnabled?known.FirstOrDefault(t=>t.Subject.SourceNpcId==28732):known.FirstOrDefault();
        long now=Now; // One UTC snapshot for every definition deadline and state field.
        var definitions=(MobileBladeRootEnduranceEnabled?BladeRootEnduranceDefinitions.All:MobileBladeRootCombatEnabled?BladeRootCombatDefinitions.All:BladeActionDefinitions.All).ToArray();
        string status=TumoStatus(peer,scope,weapon,MobileBladeRootEnduranceEnabled&&peer.BladeRootEnduranceCampAccepted?known.FirstOrDefault():target,now);var pending=ledger.Casts.LastOrDefault() is{Status:"pending"} held?held:null;
        var view=new MobileTumoDemoState{RequestId=requestId,PolicyId=MobileBladeRootEnduranceEnabled?MobileBladeRootEnduranceContract.PolicyId:MobileBladeRootFieldEnabled?MobileBladeRootFieldContract.PolicyId:MobileBladeRootCombatEnabled?MobileBladeRootCombatContract.PolicyId:MobileBladeActionContract.PolicyId,Enabled=true,Saved=AllBusinessSaved,
            CharacterId=id,Generation=player.CharacterGeneration,MovementSession=session.Token,PositionRevision=actor.Revision,PlayerRevision=player.Revision,
            Revision=ledger.Revision,StateSequence=checked(++session.StateSequence),ServerTimeMs=now,MapId=checked((int)scope.Map.MobileMapId),
            ActionCatalogVersion=MobileBladeRootCombatEnabled?MobileBladeRootCombatContract.ActionCatalogVersion:MobileBladeActionContract.ActionCatalogVersion,Definitions=definitions,RootImpact=impactWitness,
            Cooldowns=MobileBladeRootCombatEnabled?definitions.Select(d=>new MobileBladeCooldownState(d.DefinitionId,MobileTumoDemoPolicy.ReadyAt(_store.State,id,d))).ToArray():null,
            CooldownClockValid=MobileBladeRootCombatEnabled?now>=MobileTumoDemoPolicy.MaximumAcceptedMs(_store.State,id):null,
            TargetHealth=MobileBladeRootEnduranceEnabled?MobileBladeRootEnduranceContract.TargetHealth:null,
            DachengPassive=MobileDachengPassivePolicy.Snapshot(_store.State,id),Gas=MobileTumoDemoPolicy.Gas(_store.State,id),
            GasSupplyPolicy=MobileBladeRootCombatEnabled?MobileBladeGasSupplyContract.Policy:null,
            AggregatedQi=MobileBladeRootCombatEnabled?MobileAggregatedQiRecoveryStorePolicy.View(_store.State,id):null,
            SelfSupport=MobileSelfSupportView(peer,now),Wuxiang=MobileWuxiangView(peer,now),Chanyuan=MobileChanyuanView(peer),
            BasicAttack=peer.BladeRootBasicAttackAccepted?new(MobileBladeBasicAttackContract.PolicyId,1,OrdinaryRootDefinitions.For(_store.State),RootBasicEmpty(scope),MobileTumoDemoPolicy.ReadyAt(_store.State,id,OrdinaryRootDefinitions.For(_store.State))):null,
            BladeBasicAttack=peer.BladeRootBladeBasicAttackAccepted?new(MobileBladeBladeBasicAttackContract.PolicyId,1,OrdinaryRootDefinitions.ForBlade(_store.State),OrdinaryBladeRootCombatArithmetic.IsEquipped(_store.State,id),MobileTumoDemoPolicy.ReadyAt(_store.State,id,OrdinaryRootDefinitions.ForBlade(_store.State))):null,
            GloveBasicAttack=peer.BladeRootGloveBasicAttackAccepted?new(MobileBladeGloveBasicAttackContract.PolicyId,1,OrdinaryRootDefinitions.ForGlove(_store.State),OrdinaryGloveRootCombatArithmetic.IsEquipped(_store.State,id),MobileTumoDemoPolicy.ReadyAt(_store.State,id,OrdinaryRootDefinitions.ForGlove(_store.State))):null,
            StaffBasicAttack=peer.BladeRootStaffBasicAttackAccepted?new(MobileBladeStaffBasicAttackContract.PolicyId,1,OrdinaryRootDefinitions.ForStaff(_store.State),OrdinaryStaffRootCombatArithmetic.IsEquipped(_store.State,id),MobileTumoDemoPolicy.ReadyAt(_store.State,id,OrdinaryRootDefinitions.ForStaff(_store.State))):null,
            PendingDefinitionId=pending?.DefinitionId??"",Weapon=weapon,
            Targets=MobileBladeRootFieldEnabled||MobileBladeRootEnduranceEnabled&&peer.BladeRootEnduranceCampAccepted?known.Select(t=>new MobileBladeRootFieldTarget(t.Subject.SourceNpcId,PracticeCreation(t.CreationIdentity))).ToArray():null,
            TargetUid=MobileBladeRootFieldEnabled?0u:28732u,TargetKnown=!MobileBladeRootFieldEnabled&&target is not null,TargetCreationGeneration=MobileBladeRootFieldEnabled||target is null?0:PracticeCreation(target.CreationIdentity),
            Available=status=="ready",Status=status,Code=code,NextCastSequence=ledger.NextSequence,
            PendingCastSerial=pending?.Serial??0,PendingCastInstance=pending is null?0:((ulong)id<<32)|checked((uint)pending.Sequence)};
        session.LastAvailability=TumoAvailability(status,weapon,known);
        Send(peer,MobileTumoDemoOp.State,view);
    }
    private string TumoAvailability(string status,MobileTumoWeaponState weapon,IReadOnlyList<MobileOrdinaryMapEntry> known)=>
        status+":"+weapon.InventoryRevision+":"+string.Join(",",known.Select(t=>t.Subject.SourceNpcId+"/"+PracticeCreation(t.CreationIdentity)));
    private T CommitTumo<T>(Peer peer,Func<OnlineState,T> stage,Action? validate=null)
    {
        if(!AllBusinessSaved||!TumoOwner(peer,out var scope)||_mobileGrowthLease is not null)
            throw new InvalidOperationException("mobile_tumo_transaction_owner");
        var id=scope.Character;var player=_store.State.AdventurePlayers[id];var actor=_store.State.Gameplay.Actors[id];
        var next=JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(_store.State,BusinessStore.Json),BusinessStore.Json)!;
        var result=stage(next);BusinessStore.Validate(next);validate?.Invoke();
        _mobileGrowthLease=scope.PlayerConnection;_mobilePracticeTargetValidator=validate;
        try
        {
            CommitMobileManualGrowth(next,()=>
            {
                player.Revision=next.AdventurePlayers[id].Revision;actor.Revision=next.Gameplay.Actors[id].Revision;
                _store.State.MobileMetricRecords[id]=next.MobileMetricRecords[id];
                _store.State.MobileTumoCasts=next.MobileTumoCasts;
                _store.State.MobileBladeRootCombats=next.MobileBladeRootCombats;
                _store.State.MobileDachengPassives=next.MobileDachengPassives;
                _store.State.MobileAggregatedQi=next.MobileAggregatedQi;
                _store.State.MobileAggregatedQiExtensions=next.MobileAggregatedQiExtensions;
                _store.State.MobileAggregatedQiRecovery=next.MobileAggregatedQiRecovery;
            });
        }
        finally{_mobileGrowthLease=null;_mobilePracticeTargetValidator=null;}
        return result;
    }
    private bool HandleMobileTumoCast(Peer peer,LegacyPacket packet)
    {
        MobileSpellCastRequest? request=null;var requestedScope=peer.MobileWorld;long requestedEpoch=peer.WholeSelectionEpoch;bool committed=false;
        try
        {
            TickOrdinaryLieyangSlow();
            if(TryHandleMobilePlayerWuxiang(peer,packet))return true;
            if(TryHandleMobilePlayerSelfSupport(peer,packet))return true;
            request=MobileWorldCodec.DecodeSpellCastRequest(new(packet.Opcode,packet.Payload));
            if(!TumoOwner(peer,out var scope,true))throw new InvalidOperationException("mobile_tumo_owner_unavailable");
            var session=TumoSessionFor(peer);var id=scope.Character;
            string operation=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(session.Token+":"+request.SpellSerial)));
            string requestHash=Convert.ToHexString(SHA256.HashData(packet.Payload));
            if(_store.State.MobileTumoCasts![id].Casts.FirstOrDefault(c=>c.OperationId==operation) is{} prior)
            {
                committed=true;
                if(prior.RequestHash!=requestHash)throw new InvalidOperationException("mobile_tumo_cast_replay_conflict");
                PublishMobileTumoState(peer);return true; // Never replay a committed stage or charge.
            }
            if((MobileSelfSupportBusy(peer)||MobileWuxiangPending(peer)))throw new InvalidOperationException("support_busy");
            if(RootMedicinePending(peer))throw new InvalidOperationException(MobileRootMedicineContract.PendingError);
            var definition=peer.BladeRootStaffBasicAttackAccepted&&request.SpellId==11277?OrdinaryRootDefinitions.ForStaff(_store.State):peer.BladeRootBladeBasicAttackAccepted&&request.SpellId==11017?OrdinaryRootDefinitions.ForBlade(_store.State):peer.BladeRootGloveBasicAttackAccepted&&request.SpellId==11001&&OrdinaryGloveRootCombatArithmetic.IsEquipped(_store.State,id)?OrdinaryRootDefinitions.ForGlove(_store.State):peer.BladeRootBasicAttackAccepted&&request.SpellId==11001?OrdinaryRootDefinitions.For(_store.State):MobileBladeRootEnduranceEnabled?BladeRootEnduranceDefinitions.Find(request.SpellId):MobileBladeRootCombatEnabled?BladeRootCombatDefinitions.Find(request.SpellId):BladeActionDefinitions.Find(request.SpellId);
            if(definition is null||request.SpellSerial==0||request.Target!=ObjGuid.Create(request.Target.Uid,10)||!TumoTargetAllowed(request.Target.Uid)||MobileBladeRootEnduranceEnabled&&request.Target.Uid!=28732&&!peer.BladeRootEnduranceCampAccepted)
                throw new InvalidOperationException("mobile_tumo_skill_or_target");
            var target=KnownTumoTarget(scope,request.Target.Uid)??throw new InvalidOperationException("mobile_tumo_target_unavailable");
            bool slowChase=PrepareOrdinaryLieyangSlow(peer,scope,definition,target);
            bool basic=MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(definition);
            var weapon=MobileTumoEquipmentPolicy.View(_store.State,id);
            if(basic&&!RootOrdinaryEquipment(scope,definition))throw new InvalidOperationException(definition.SourceSkillId==6?MobileBladeStaffBasicAttackContract.WeaponRequiredError:definition.SourceSkillId==2?MobileBladeGloveBasicAttackContract.WeaponRequiredError:definition.SourceSkillId==3?MobileBladeBladeBasicAttackContract.WeaponRequiredError:MobileBladeBasicAttackContract.WeaponRequiredError);
            if(MobileBladeRootCombatEnabled&&!basic&&!MobileLuohanRootContract.MatchesEquipment(definition,weapon))
                throw new InvalidOperationException(MobileLuohanRootContract.WeaponRequiredError);
            // UTC absolute deadlines are authoritative. Replays returned above;
            // a failed request never reaches a mana or receipt mutation. Store
            // repeats both checks inside the accepted whole-commit proposal.
            long acceptedAt=Now;
            if(MobileBladeRootCombatEnabled)
            {
                if(acceptedAt<MobileTumoDemoPolicy.MaximumAcceptedMs(_store.State,id))throw new InvalidOperationException(MobileBladeCooldownContract.ClockRollbackError);
                if(acceptedAt<MobileTumoDemoPolicy.ReadyAt(_store.State,id,definition))throw new InvalidOperationException(MobileBladeCooldownContract.CooldownError);
            }
            if(basic?!RootBasicReady(peer,scope,acceptedAt,definition):TumoStatus(peer,scope,weapon,target,acceptedAt)!="ready")throw new InvalidOperationException("mobile_tumo_not_ready");
            var metric=scope.Registry.CaptureMetric(scope.Runtime!);var npc=target.Creature.Capture();
            if(MobileBladeRootCombatEnabled&&!MobileLuohanRootContract.HasResources(definition,metric.Resources.Mp,MobileTumoDemoPolicy.Gas(_store.State,id),MobileAggregatedQiRecoveryStorePolicy.View(_store.State,id)))
                throw new InvalidOperationException(definition.AggregatedQiCost is not null?MobileAggregatedQiRootContract.InsufficientError:definition.Requirement!.CostKind=="gas"?MobileLuohanRootContract.GasInsufficientError:"mobile_tumo_mana_insufficient");
            var position=MetricWire(metric.State.Position);
            if(request.SpeedEpoch!=scope.SpeedEpoch||!PracticeNear(position,request.Position,1)||
                !PracticeNear(npc.Position,request.TargetPosition,0.25)||!PracticeNear(position,npc.Position,basic?MobileBladeBasicAttackContract.AdmissionRangeMeters(definition):1.2)||
                !MobileTargetCastDirection.IsLegal(request.Direction))throw new InvalidOperationException("mobile_tumo_position_or_range");
            // Named exact debit capabilities, selected only by the admitted
            // immutable definition. No arbitrary caller-supplied mana amount.
            // Gas is a separate persisted test resource. Its accepted proposal
            // uses the same whole-commit and exact live metric compare, without
            // inventing a zero-mana lease or charging either MP/AP.
            bool gasCost=MobileBladeRootCombatEnabled&&definition is{Level:1,ManaCost:0}&&
                ((definition.SourceSkillId==35&&definition.DisplaySkillId==11069)||(definition.SourceSkillId==36&&definition.DisplaySkillId==11070)||(definition.SourceSkillId==38&&definition.DisplaySkillId==11072)||(definition.SourceSkillId==39&&definition.DisplaySkillId==11073)||(definition.SourceSkillId==41&&definition.DisplaySkillId==11075)||(definition.SourceSkillId==42&&definition.DisplaySkillId==11076))&&
                definition.Requirement==MobileLuohanRootContract.RequirementForDefinitionId(definition.DefinitionId);
            bool qiOnly=MobileBladeRootCombatEnabled&&definition.ManaCost==0&&definition.AggregatedQiCost is not null&&MobileAggregatedQiRecoveryContract.MatchesDefinition(definition);
            var qiOwner=_store.State.MobileAggregatedQi?.GetValueOrDefault(id);
            var qiExtensionOwner=_store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(id);
            var qiRecoveryOwner=_store.State.MobileAggregatedQiRecovery?.GetValueOrDefault(id);
            NewMobileRuntimeRegistry.MetricManaPreparation? mana=gasCost||basic||qiOnly?null:definition switch
            {
                {SourceSkillId:2367,DisplaySkillId:11049,Level:1,ManaCost:10} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareMingjing2367Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:2337,DisplaySkillId:11803,Level:1,ManaCost:1} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareGunsao2337Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:110,DisplaySkillId:11798,Level:1,ManaCost:5} when MobileBladeRootCombatEnabled&&MobileLiuheRootContract.MatchesDefinition(definition)=>
                    scope.Registry.PrepareLiuhe110Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:107,DisplaySkillId:11793,Level:1,ManaCost:4} when MobileBladeRootCombatEnabled&&MobileBawangRootContract.MatchesDefinition(definition)=>
                    scope.Registry.PrepareBawang107Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:2336,DisplaySkillId:11802,Level:1,ManaCost:1} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareQiongtu2336Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:2374,DisplaySkillId:11063,Level:1,ManaCost:1} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareMeihua2374Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:116,DisplaySkillId:11806,Level:1,ManaCost:3} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareStick116Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:722,DisplaySkillId:11026,Level:1,ManaCost:3} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareSpear722Mana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:2458,DisplaySkillId:11926,Level:1,ManaCost:1} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareYangyanMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:51,DisplaySkillId:11058,Level:1,ManaCost:65} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareIndraMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                // Existing core MP8 capability is exact GS46, not an arbitrary debit.
                {SourceSkillId:46,DisplaySkillId:11046,Level:1,ManaCost:8} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareMetricMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:31,DisplaySkillId:11038,Level:1,ManaCost:14} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareDamoMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:28,DisplaySkillId:11041,Level:1,ManaCost:6} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareWuchangMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:25,DisplaySkillId:11040,Level:1,ManaCost:3} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareFengmoMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:27,DisplaySkillId:11037,Level:1,ManaCost:5} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareRanmuMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:24,DisplaySkillId:11036,Level:1,ManaCost:2} when MobileBladeRootCombatEnabled=>
                    scope.Registry.PrepareZhanmoMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                {SourceSkillId:2359 or 2360,Level:1,ManaCost:1}=>
                    scope.Registry.PrepareTumoDemoMana(scope.Runtime!,metric.RootRevision,metric.Resources.Mp,metric.Resources.MaxMp),
                _=>throw new InvalidOperationException("blade_action_named_mana_definition")
            };
            if(mana is not null&&(mana.Cost!=definition.ManaCost||mana.MpAfter!=mana.MpBefore-definition.ManaCost))
                throw new InvalidOperationException("blade_action_runtime_receipt_mana_mismatch");
            var proof=target.Creature.PrepareCombatHealth(npc.CreationIdentity,npc.Revision);
            // Only41 consumes the current verified target's explicit NEW
            // defense policy. Freeze target identity and values in accepted.
            var targetDefense=MobileBladeRootCombatEnabled&&definition.SourceSkillId==41?
                target.Creature.CaptureDaxumiTargetDefense(proof,_mobilePracticeWorldEpoch,PracticeCreation(target.CreationIdentity)):null;
            var weaponOwner=_store.State.MobileTumoWeapons![id];
            MobileWenshuOrigin? ordinaryPoint=basic?RootBasicTargetPoint(scope,target):null;
            long? ordinaryDispatchFrame=basic?_mobileCore!.Frame:null;
            void Validate()
            {
                if(MobileAggregatedQiRecoveryContract.IsResourceDefinition(definition.DefinitionId)&&
                    (session.Cast is not null||!ReferenceEquals(qiRecoveryOwner,_store.State.MobileAggregatedQiRecovery?.GetValueOrDefault(id))||!ReferenceEquals(qiExtensionOwner,_store.State.MobileAggregatedQiExtensions?.GetValueOrDefault(id))||!ReferenceEquals(qiOwner,_store.State.MobileAggregatedQi?.GetValueOrDefault(id))||!ReferenceEquals(TumoSessionFor(peer),session)||
                     !MobileAggregatedQiRecoveryContract.HasResources(definition,MobileAggregatedQiRecoveryStorePolicy.View(_store.State,id))))
                    throw new InvalidOperationException("aggregated_qi_accept_owner_changed");
                if(mana is not null)scope.Registry.ValidateMetricMana(mana);
                else
                {
                    var current=scope.Registry.CaptureMetric(scope.Runtime!);
                    if(current.RootRevision!=metric.RootRevision||current.Resources!=metric.Resources)
                        throw new InvalidOperationException("mobile_luohan_metric_resources_changed");
                }
                target.Creature.ValidateCombatHealth(proof);
                if(basic&&(!RootOrdinaryEquipment(scope,definition)||RootBasicTargetPoint(scope,target)!=ordinaryPoint))throw new InvalidOperationException("root_basic_accept_source_changed");
                if(targetDefense is not null)target.Creature.ValidateDaxumiTargetDefense(proof,targetDefense,
                    _mobilePracticeWorldEpoch,PracticeCreation(target.CreationIdentity),true);
                if(!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(_store.State.MobileTumoWeapons![id],weaponOwner)||
                    !scope.Knows(target.Subject.SourceNpcId,target.CreationIdentity)||!ReferenceEquals(target.CreationIdentity,proof.CreationIdentity))
                    throw new InvalidOperationException("mobile_tumo_cast_authority_changed");
            }
            var receipt=CommitTumo(peer,next=>
            {
                var accepted=MobileTumoDemoPolicy.StageAccept(next,id,checked((int)scope.PlayerConnection!.CharacterGeneration),
                operation,requestHash,request.SpellSerial,acceptedAt,metric.Resources.Mp,metric.Resources.MaxMp,PracticeCreation(target.CreationIdentity),definition,MobileBladeRootCombatEnabled?_mobilePracticeWorldEpoch:null,MobileBladeRootFieldEnabled||MobileBladeRootEnduranceEnabled?target.Subject.SourceNpcId:null,targetDefense,ordinaryDispatchFrame,ordinaryPoint,MobileAggregatedQiRecoveryContract.IsResourceDefinition(definition.DefinitionId)?session.Token:null,session.Cast is null);
                return MobileLieyangSlowStorePolicy.StageAccepted(next,id,accepted,slowChase);
            },Validate);
            committed=true;
            try{if(mana is not null){scope.Registry.ApplyMetricMana(mana);PublishMobilePracticeMana(peer,scope,mana.MpAfter,mana.MaxMp);}}
            catch{EnterMobileGlobalRecovery();throw;}
            ulong instance=((ulong)id<<32)|checked((uint)receipt.Sequence);
            var stage=new MobileSpellStage(scope.Hero,position,request.Direction,instance,checked((uint)definition.DisplaySkillId),checked((uint)definition.Level),request.Target,npc.Position,request.SpellSerial,0,0,0,1);
            session.Cast=new(scope.PlayerConnection!,target,receipt,definition,stage,_time.GetTimestamp(),session.MovementSerial);
            if(MobilePlayerRootBatch2Contract.IsWuyingThree(definition.DefinitionId))session.Cast.WuyingAcceptedFence=WuyingScheduleFence(peer,scope,session.Cast,receipt);
            if(MobileAggregatedQiRecoveryContract.IsLieyangFamily(definition.DefinitionId))session.Cast.LieyangAcceptedFence=LieyangScheduleFence(peer,scope,session.Cast,receipt);
            SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,instance,0)));
            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(193,stage with{AnimationTime=definition.ChantMilliseconds}));
            // Existing zero-Chant definitions keep immediate194. Source46 has
            // actual nonzero Chant; its194 and195 await the same monotonic clock.
            if(definition.ChantMilliseconds==0)
            {
                session.Cast.ChannelSent=true;
                SendMobile(peer,MobileWorldCodec.EncodeSpellStage(194,stage with{AnimationTime=definition.ChannelMilliseconds}));
            }
            BeginMobileBladeObserver(peer,scope,session.Cast);
            PublishMobileTumoState(peer);
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or NotSupportedException)
        {
            if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired)EnterMobileGlobalRecovery();
            else if(!peer.IsClosing&&TumoOwner(peer,out var scope)&&ReferenceEquals(scope,requestedScope)&&requestedEpoch==peer.WholeSelectionEpoch)
            {
                if(!committed&&request is{SpellSerial:>0})SendMobile(peer,MobileWorldCodec.EncodeSpellCastResponse(new(request.SpellSerial,0,1)));
                SendMobile(peer,MobileWorldCodec.EncodeSystemAnnouncement((MobileBladeRootCombatEnabled?"试验刀法未执行：":"刀动作演示未执行：")+error.Message));
                PublishMobileTumoState(peer,code:error.Message);
                // One rejection snapshot preserves its real reason. A following
                // current-state publication clears the transient error without
                // clearing any client held root or replaying188.
                TumoSessionFor(peer).LastAvailability="";
            }
        }
        return true;
    }
    private void MarkMobileTumoMovement(Peer peer)
    {if(peer.TumoDemoAccepted&&_mobileTumoSessions.TryGetValue(peer.Id,out var s))s.MovementSerial=checked(s.MovementSerial+1);}
    private void RetireMobileTumoDemo(Peer peer)
    {RetireOrdinaryLieyangSlow(peer);RetireMobileChanyuan(peer);RetireMobileWuxiang(peer);RetireMobileSelfSupport(peer);RetireMobileBladeObserver(peer);_mobileTumoSessions.Remove(peer.Id);}
    private void TickMobileTumoDemo()
    {
        if(!MobileTumoDemoEnabled||!AllBusinessSaved||_unpublishedRecoveryRequired)return;
        TickOrdinaryLieyangSlow();
        TickMobileWuxiang();
        TickMobileSelfSupport();
        foreach(var peer in _peers.Values.ToArray())
        {
            if(!TumoOwner(peer,out var scope))continue;
            try
            {
                var session=TumoSessionFor(peer);var root=_store.State.MobileTumoCasts![scope.Character].Casts.LastOrDefault();
                if(root is{Status:"pending"})
                {
                    if(session.Cast is not{} cast)
                        CommitTumo(peer,next=>MobileTumoDemoPolicy.StageEnd(next,scope.Character,root.Sequence,Math.Max(Now,root.AcceptedMs),true,"interrupted_scope_or_cold_load"));
                    else
                    {
                        bool basic=MobileBladeBasicAttackContract.IsOrdinaryDefinitionShapeValid(cast.Definition);
                        bool cancelled=basic&&!RootOrdinaryEquipment(scope,cast.Definition)||!ReferenceEquals(cast.Lease,scope.PlayerConnection)||session.MovementSerial!=cast.MovementSerial||!TumoIdle(scope)||
                            !TumoHeldTargetCurrent(scope,cast,MobileBladeRootCombatEnabled&&MobileBladeRootCombatPolicy.Impacts(root).Count>0);
                        double elapsed=_time.GetElapsedTime(cast.Timestamp,_time.GetTimestamp()).TotalMilliseconds;
                        if(!double.IsFinite(elapsed)||elapsed<0)throw new InvalidOperationException("mobile_tumo_monotonic_time");
                        if(!cancelled&&!cast.ChannelSent&&elapsed>=cast.Definition.ChantMilliseconds)
                        {
                            cast.ChannelSent=true;
                            SendMobile(peer,MobileWorldCodec.EncodeSpellStage(194,cast.Stage with{AnimationTime=cast.Definition.ChannelMilliseconds}));
                            PublishMobileBladeObserverChannel(peer,cast);
                        }
                        // A target can move during chant/channel. A normal range loss is
                        // a cancelled held root, not a failed commit after publishing195.
                        if(!cancelled&&cast.ChannelSent&&!cast.CastSent&&elapsed>=(double)cast.Definition.ChantMilliseconds+cast.Definition.ChannelMilliseconds&&
                            MobileBladeRootCombatEnabled&&!basic&&!TumoHeldImpactTargetCurrent(scope,cast))cancelled=true;
                        if(!cancelled&&cast.ChannelSent&&!cast.CastSent&&elapsed>=(double)cast.Definition.ChantMilliseconds+cast.Definition.ChannelMilliseconds)
                        {
                            cast.CastSent=true;SendMobile(peer,MobileWorldCodec.EncodeSpellStage(195,cast.Stage with{AnimationTime=cast.Definition.CastMilliseconds}));
                            PublishMobileBladeObserverCast(peer,cast);
                            if(MobileBladeRootCombatEnabled&&!basic&&!MobileAggregatedQiRecoveryContract.IsJingang(cast.Definition.DefinitionId))CommitAndPublishBladeRootImpact(peer,scope,cast,root);
                        }
                        // Reload the committed record: the first transaction may
                        // have frozen a followup clock or a first-lethal skip.
                        root=_store.State.MobileTumoCasts![scope.Character].Casts.Last();
                        if(!cancelled&&MobileBladeRootCombatEnabled&&cast.Definition.Followup is not null&&
                            root.RootImpact is not null&&root.FollowupImpact is null&&root.FollowupSkipReason is null)
                        {
                            // An outside death/removal is cancellation, never a
                            // permit to damage a corpse or a new same-UID life.
                            if(!TumoHeldImpactTargetCurrent(scope,cast))cancelled=true;
                            else if(root.FollowupDueAcceptedCoreFrame is{} due&&_mobileAcceptedFrames>=due)
                            {
                                CommitAndPublishBladeRootImpact(peer,scope,cast,root,2);
                                root=_store.State.MobileTumoCasts![scope.Character].Casts.Last();
                            }
                        }
                        if(!cancelled&&MobileBladeRootCombatEnabled&&MobilePlayerRootBatch2Contract.IsWuyingThree(cast.Definition.DefinitionId)&&
                            cast.CastSent&&!MobileWuyingThreePolicy.Complete(root.WuyingThree))
                        {
                            if(!TumoHeldImpactTargetCurrent(scope,cast))cancelled=true;
                            else
                            {
                                long hitElapsed=WuyingElapsed(cast);
                                var decision=WuyingThreeSchedulePolicy.Decide(cast.WuyingAcceptedFence??throw new InvalidOperationException("wuying_accepted_fence_missing"),
                                    MobileBladeRootCombatPolicy.Impacts(root).Count+1,hitElapsed,WuyingCurrent(peer,scope,cast,root),null);
                                if(decision.Kind==WuyingThreeScheduleDecisionKind.Stop)cancelled=true;
                                else if(decision.Kind==WuyingThreeScheduleDecisionKind.DueOrdinal)
                                {
                                    CommitAndPublishBladeRootImpact(peer,scope,cast,root,decision.Ordinal!.Value);
                                    root=_store.State.MobileTumoCasts![scope.Character].Casts.Last();
                                }
                            }
                        }
                        if(!cancelled&&MobileAggregatedQiRecoveryContract.IsLieyangFamily(cast.Definition.DefinitionId)&&cast.CastSent&&!MobileLieyangTwoPolicy.Complete(root.LieyangTwo))
                        {
                            if(!TumoHeldImpactTargetCurrent(scope,cast))cancelled=true;
                            else if(LieyangDue(peer,scope,cast,root,2))
                            {
                                CommitAndPublishBladeRootImpact(peer,scope,cast,root,2);
                                root=_store.State.MobileTumoCasts![scope.Character].Casts.Last();
                            }
                        }
                        if(!cancelled&&MobileBladeRootCombatEnabled&&MobileAggregatedQiRecoveryContract.IsJingang(cast.Definition.DefinitionId)&&cast.CastSent&&root.RootImpact is null)
                        {
                            if(!TumoHeldImpactTargetCurrent(scope,cast))cancelled=true;
                            else if(JingangDue(scope,cast,root))
                            {
                                CommitAndPublishBladeRootImpact(peer,scope,cast,root);
                                root=_store.State.MobileTumoCasts![scope.Character].Casts.Last();
                            }
                        }
                        bool planComplete=basic?root.OrdinaryMissile?.RetiredFrame is not null:
                            !MobileBladeRootCombatEnabled||MobileBladeRootCombatPolicy.ImpactPlanComplete(_store.State,root);
                        if(cancelled||elapsed>=cast.Definition.NormalStopMilliseconds&&planComplete)
                        {
                            CommitTumo(peer,next=>MobileTumoDemoPolicy.StageEnd(next,scope.Character,root.Sequence,Math.Max(Now,root.AcceptedMs),cancelled,cancelled?"accepted_movement_or_target_retired":MobileBladeRootCombatEnabled?"root_combat_complete":"demo_action_complete"));
                            session.Cast=null; // Consume before enqueue; writer failure never retries a terminal.
                            var actual=scope.Registry.CaptureMetric(scope.Runtime!);
                            SendMobile(peer,MobileWorldCodec.EncodeSpellStop(new(cast.Stage.Caster,MetricWire(actual.State.Position),cast.Stage.Direction,
                                cast.Stage.InstanceId,cast.Stage.SpellId,cast.Stage.Level,cast.Stage.Target,cast.Stage.TargetPosition,cast.Stage.SpellSerial,0,cancelled,0)));
                            EndMobileBladeObserver(peer,cast,cancelled);
                            PublishMobileTumoState(peer);continue;
                        }
                    }
                }
                var weapon=MobileTumoEquipmentPolicy.View(_store.State,scope.Character);var known=KnownTumoTargets(scope);
                string key=TumoAvailability(TumoStatus(peer,scope,weapon,known.FirstOrDefault(),Now),weapon,known);
                if(key!=session.LastAvailability)PublishMobileTumoState(peer);
            }
            catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException)
            {if(_store.WholeTransitionUnpublished||_unpublishedRecoveryRequired)EnterMobileGlobalRecovery();else peer.Close(MobileCloseReason.InternalException);}
        }
    }
    private bool HandleMobileTumoEquipment(Peer peer,LegacyPacket packet)
    {
        try
        {
            var reader=new PacketReader(packet.Payload);uint source=reader.U32(),target=reader.U32();reader.EnsureEnd();
            if((MobileSelfSupportBusy(peer)||MobileWuxiangPending(peer))||RootMedicinePending(peer)||!TumoOwner(peer,out var scope,true)||!TumoIdle(scope)||!AllBusinessSaved||
                _store.State.MobileTumoCasts![scope.Character].Casts.LastOrDefault() is{Status:"pending"})
                throw new InvalidOperationException("mobile_tumo_equipment_busy");
            var lease=scope.PlayerConnection;var runtime=scope.Runtime;bool equip=packet.Opcode==98;
            void Validate()
            {
                if(peer.IsClosing||!ReferenceEquals(peer.MobileWorld,scope)||!ReferenceEquals(scope.PlayerConnection,lease)||
                    !ReferenceEquals(scope.Runtime,runtime)||!scope.Registry.IsLive(runtime!)||lease!.Retired||
                    !scope.Registry.IsPlayerConnectionCurrent(runtime!,lease,lease.Link))throw new InvalidOperationException("mobile_tumo_equipment_owner_retired");
            }
            var swap=_store.CommitMobileTumoEquipment(scope.Character,checked((int)lease!.CharacterGeneration),
                next=>MobileTumoEquipmentPolicy.StageSwap(next,scope.Character,source,target,equip),Validate);
            var writer=new PacketWriter();writer.I32(equip?1:0);writer.U32(equip?swap.Bag:swap.Equipment);writer.I32(equip?0:1);writer.U32(equip?swap.Equipment:swap.Bag);
            SendMobile(peer,new(106,writer.ToArray()));SendMobile(peer,new(equip?(ushort)99:(ushort)101,[]));
            SendMobile(peer,MobileWorldCodec.EncodeEquipmentReload(new(scope.Hero,MobileTumoEquipmentPolicy.Equipped(_store.State,scope.Character))));
            PublishMobileBladeObserverEquipment(peer,scope);
            PublishMobileTumoState(peer);
        }
        catch(ProtocolException){peer.Close(MobileCloseReason.ProtocolInvalid);}
        catch(Exception error)when(error is InvalidOperationException or InvalidDataException or OverflowException or IOException)
        {
            if(_store.WholeTransitionUnpublished||_store.WholeTransitionReplacementAttempted||error is IOException)EnterMobileGlobalRecovery();
            else
            {
                // Original98/100 has no failure correlation field. Closing a
                // malformed/busy exchange preserves the existing fail-closed gate.
                peer.Close(MobileCloseReason.ProtocolInvalid);
            }
        }
        return true;
    }
}
