using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    public bool EnableGsNpcHealthV2 {get;}
    private MobileNpcHealthDomainV2? _gsNpcHealthDomain;
    private IReadOnlyList<MobileConfiguredSpawnDescriptor> _configuredNonCombatNpcs=Array.Empty<MobileConfiguredSpawnDescriptor>();
    private IReadOnlyList<MobileConfiguredSpawnDescriptor> ConfiguredRenderSpawns(uint map)=>_configuredNonCombatNpcs.Concat((EnableGsNpcHealthV2||EnableRegisteredSkillTargets)?MobileConfiguredSpawnCatalog.Monsters:Array.Empty<MobileConfiguredSpawnDescriptor>()).Where(d=>d.MapId==map).ToArray();
    public bool IsConfiguredBasicTarget(ObjGuid guid)=>EnableGsNpcHealthV2&&_gsNpcHealthDomain is not null&&guid==ObjGuid.Create(guid.Uid,10)&&MobileConfiguredSpawnCatalog.IsMonster(guid.Uid)&&_combatRebuildTargets.TryGetValue(guid.Uid,out var bound)&&OrdinaryScope is {} scope&&scope.Current(bound.Target);

    private static void ValidateGsNpcHealthClientOptions(bool enabled,params (string Name,bool Value)[] values)
    {
        if(!enabled)return;
        var allowed=new HashSet<string>(StringComparer.Ordinal){"requireGodotPresentation","enableRepeatedPath","enableNativeClock","enableOrdinaryCreature","enableEquipmentCrossMap","enableMultiCornerPath","enableManualLevelUp","enableStarter261","enableCombatPractice","enableCombatBasicAttack","enableGsNpcHealthV2"};
        foreach(var option in values)if(option.Value!=allowed.Contains(option.Name))throw new ArgumentException("mobile_gs_npc_health_client_profile:"+option.Name);
    }
    private MobileNpcHealthDomainV2? ValidateGsNpcHealthAcceptance(AuthResult result)
    {
        if(result.GsNpcHealthAcceptedVersion!=(EnableGsNpcHealthV2?2:0)||EnableGsNpcHealthV2!=(result.GsNpcHealthDomainV2 is not null))throw new InvalidDataException("mobile_gs_npc_health_not_accepted");
        if(result.ConfiguredPopulationDigest!=((EnableGsNpcHealthV2||EnableRegisteredSkillTargets)?MobileConfiguredSpawnCatalog.Digest:null))throw new InvalidDataException("configured_population_not_accepted");
        var noncombat=result.ConfiguredNonCombatNpcUids??Array.Empty<uint>();
        if(noncombat.Count>MobileConfiguredSpawnCatalog.TaskNonCombatNpcs.Count||noncombat.Distinct().Count()!=noncombat.Count||noncombat.Any(uid=>MobileConfiguredSpawnCatalog.Find(uid)?.Role!=MobileConfiguredSpawnRole.NonCombatNpc))throw new InvalidDataException("configured_noncombat_roster");
        _configuredNonCombatNpcs=noncombat.Select(uid=>MobileConfiguredSpawnCatalog.Find(uid)!).ToArray();
        if(result.GsNpcHealthDomainV2 is {} domain)MobileNpcHealthDomainContract.ValidateDescriptor(domain);
        return result.GsNpcHealthDomainV2;
    }
    private bool BasicHealthTargetCurrent(New_OrdinaryObject target)=>!EnableGsNpcHealthV2||
        _gsNpcHealthDomain is {} domain&&IsConfiguredBasicTarget(target.Guid)&&_combatRebuildTargets.TryGetValue(target.Guid.Uid,out var bound)&&ReferenceEquals(bound.Target,target)&&target.Snapshot().Body.Values64[4]==domain.MaxHp;
    public bool EnableCombatBasicAttack { get; }
    private bool _combatBasicAttackAccepted;
    public bool CanUseCombatBasicAttack => CanUseCombatPractice && EnableCombatBasicAttack && _combatBasicAttackAccepted;
    private int _basicAttackStage;
    private bool _basicAttackReceivedHurt;
    private object? _basicAttackHeroCreation, _basicAttackTargetCreation;
    private New_OrdinaryRenderScope? _basicAttackScope;
    private OrdinaryCombatMissileImpact? _basicAttackImpact;
    private long _basicAttackImpactOrdinal, _basicAttackExpectedSequence;
    private long _basicAttackObservedAt, _basicAttackServerTime, _basicAttackOccupiedUntil;
    private bool _basicAttackTimeKnown;
    private bool HasPendingBasicAttack => _combatLesson?.BasicAttack is { PendingCastId.Length: > 0 };

    // This is only a display estimate of a server supplied NEW action-occupancy
    // deadline. Reaching zero never changes Available or grants a request.
    public long? CombatBasicAttackOccupiedRemainingMs => CanUseCombatBasicAttack && _basicAttackTimeKnown ?
        Math.Max(0, Math.Max(0, _basicAttackOccupiedUntil - _basicAttackServerTime) -
            Math.Max(0, _milliseconds() - _basicAttackObservedAt)) : null;

    private void ValidateBasicAttackState(OrdinaryCombatState state)
    {
        if (!EnableCombatBasicAttack || !_combatBasicAttackAccepted)
        { if (state.BasicAttack is not null) throw new InvalidDataException("mobile_basic_attack_unnegotiated_state"); return; }
        var b = state.BasicAttack;
        if (b is null || b.PolicyId != (EnableGsNpcHealthV2?MobileNpcHealthDomainContract.BasicAttackPolicy:"new-mobile-innate-unarmed-gs1-v1") || b.NpcHealthDomainV2!=_gsNpcHealthDomain || b.ConfiguredPopulationDigest!=(EnableGsNpcHealthV2?MobileConfiguredSpawnCatalog.Digest:null) || !b.Innate ||
            b.Revision < 0 || b.ServerTimeMs < 0 || b.NextCastSequence <= 0 || b.CooldownUntilMs != 0 ||
            b.OccupiedUntilMs < 0 || b.PendingCastId is null || b.PendingCastId.Length > 128 ||
            b.Status is not ("ready" or "pending" or "skill_pending" or "weapon_equipped" or "appearance_unsupported" or "dead" or "not_ready") ||
            b.Available != (b.Status == "ready") || b.Available && b.PendingCastId.Length != 0 ||
            (b.Status == "pending") != (b.PendingCastId.Length > 0))
            throw new InvalidDataException("mobile_basic_attack_state_domain");
        if (_combatLesson?.BasicAttack is { } previous && state.Generation == _combatLesson.Generation &&
            state.MovementSession == _combatLesson.MovementSession &&
            (b.Revision < previous.Revision || b.ServerTimeMs < previous.ServerTimeMs || b.NextCastSequence < previous.NextCastSequence))
            throw new InvalidDataException("mobile_basic_attack_state_regression");
    }
    private void ObserveBasicAttackState(OrdinaryCombatState? state)
    {
        if (state is not { Enabled: true, Saved: true, Code: "", BasicAttack: { } b })
        { _basicAttackTimeKnown = false; return; }
        if (_basicAttackTimeKnown && b.ServerTimeMs == _basicAttackServerTime && b.OccupiedUntilMs == _basicAttackOccupiedUntil) return;
        _basicAttackServerTime = b.ServerTimeMs; _basicAttackOccupiedUntil = b.OccupiedUntilMs;
        _basicAttackObservedAt = _milliseconds(); _basicAttackTimeKnown = true;
    }
    private bool BasicAttackHeroCurrent => CanMutateLivingHero && Presentation.Hero is { IsDead: false, AppearanceId: 1011 } && Presentation.CurrentHp is > 0;
    private bool BasicAttackUnarmed => EquipmentState is { Active: true, Busy: false } equipment &&
        equipment.Hero == HeroGuid && equipment.HasEquippedWeapon == false;
    public bool CanCastCombatBasicAttack(New_OrdinaryObject target) => CanUseCombatBasicAttack && BasicAttackHeroCurrent &&
        BasicAttackUnarmed && _combatState == MobileCombatPracticeLoadState.Ready && _combatPending is null &&
        _combatLesson is { Enabled: true, Saved: true, Code: "", BasicAttack: { Innate: true, Available: true, Status: "ready", PendingCastId: "" } } &&
        (_combatLesson.Combat is null || _combatLesson.Combat.PendingCastId == "") &&
        _combatPendingSerial == 0 && _combatHasSpeed && EnteredMap?.InstanceGuid.MapId == 8 &&
        RepeatedPath is { Motion.Moving: false } && _movementTail.IsCompletedSuccessfully &&
        OrdinaryScope is { } scope && scope.Current(target) && BasicHealthTargetCurrent(target) && IsCombatPracticeTarget(target.Guid) && !target.Snapshot().Body.Unit.IsDead;
    public string CombatBasicAttackUnavailableReason(New_OrdinaryObject target)
    {
        if (!CanUseCombatBasicAttack) return "本次连接未协商普通攻击。";
        if (!BasicAttackHeroCurrent) return "角色尚未就绪或已死亡，不能普通攻击。";
        if (EquipmentState is not { Active: true, Busy: false }) return "装备状态尚未确认，请等待服务器同步。";
        if (!BasicAttackUnarmed) return "当前持有武器；本测试只开放男1011空手普通攻击，请先卸下武器。";
        if (OrdinaryScope is not { } scope || !scope.Current(target) || !IsCombatPracticeTarget(target.Guid) || target.Snapshot().Body.Unit.IsDead)
            return "目标已失效或死亡，请重新选择当前目标。";
        if (_combatPendingSerial != 0 || HasPendingBasicAttack || _combatLesson?.Combat is { PendingCastId.Length: > 0 })
            return "仍在等待本次攻击完成；每次明确点击只提交一次请求。";
        if (RepeatedPath is not { Motion.Moving: false } || !_movementTail.IsCompletedSuccessfully)
            return "请先停稳并靠近目标，再次点击提交一次普通攻击。";
        return "普通攻击的服务器状态尚不可用，请等待同步后重试。";
    }
    public bool TryCastCombatBasicAttack(New_OrdinaryObject target)
    {
        if (!CanCastCombatBasicAttack(target) || _combatSerial == uint.MaxValue) return false;
        var motion = RepeatedPath!.Motion;
        var targetPosition = target.Snapshot().Body.Locatable.Position;
        if (!MobileTargetCastDirection.TryResolve(motion.Position, targetPosition, motion.Direction, out var direction)) return false;
        var packet = MobileWorldCodec.EncodeSpellCastRequest(new(11001, ++_combatSerial, target.Guid,
            targetPosition, _combatSpeedEpoch, motion.Position, direction){ConfiguredTarget=EnableGsNpcHealthV2?new(MobileConfiguredSpawnCatalog.Digest,EnteredMap!.InstanceGuid.Raw,_combatRebuildTargets[target.Guid.Uid].Generation):null});
        ClearFuhuTiming(); ClearLuohanTiming(); ClearJiayeTiming(); ClearBasicAttackRoot();
        _combatMissileImpacts.Clear(); _combatImpactOrdinal = 0; _combatImpactTerminal = false; _combatWenshuCastConfirmed = false;
        _combatPendingRoot = 1; _combatPendingDisplay = 11001; _combatTarget = target;
        _combatPendingSerial = _combatSerial; _combatInstance = 0; _combatRequestedAt = _milliseconds();
        _basicAttackExpectedSequence = _combatLesson!.BasicAttack!.NextCastSequence;
        _basicAttackScope = OrdinaryScope; _basicAttackHeroCreation = Presentation.Hero; _basicAttackTargetCreation = target.CreationIdentity;
        _ = Connection.SendPacketAsync(new(packet.Opcode, packet.Payload), _combatCancellation.Token);
        return true; // No predicted193, local damage, learned skill or default-slot write.
    }
    private New_OrdinaryObject RequireBasicAttackTarget(ObjGuid guid)
    {
        var target = RequireCombatTarget(guid);
        if (!CanUseCombatBasicAttack || !BasicAttackHeroCurrent || _combatPendingRoot != 1 || _combatPendingDisplay != 11001 ||
            _combatPendingSerial == 0 || _combatInstance == 0 || !ReferenceEquals(_basicAttackScope, OrdinaryScope) ||
            !ReferenceEquals(_basicAttackHeroCreation, Presentation.Hero) || !ReferenceEquals(_basicAttackTargetCreation, target.CreationIdentity)||!BasicHealthTargetCurrent(target))
            throw new InvalidDataException("mobile_basic_attack_root_owner");
        return target; // Same-creation target death does not discard an already accepted root.
    }
    private bool ConsumeBasicAttackRejection(MobileSpellCastResponse response)
    {
        if (_combatPendingRoot != 1) return false;
        if (!CanUseCombatBasicAttack || _combatPendingSerial == 0 || response.SpellSerial != _combatPendingSerial ||
            !ReferenceEquals(_basicAttackScope, OrdinaryScope) || !ReferenceEquals(_basicAttackHeroCreation, Presentation.Hero))
            throw new InvalidDataException("mobile_basic_attack_response_owner");
        if (response.Error == 0) return false;
        if (_combatInstance != 0 ||
            response.InstanceId != 0 || response.Error != 1)
            throw new InvalidDataException("mobile_basic_attack_rejection_owner");
        // NEW Basic-only188 Error1 means explicit rejection. The following actual
        // system notice carries its reason; only fresh State/Changed restores Ready.
        _combatPendingSerial = 0; _combatTarget = null; ClearBasicAttackRoot();
        _combatState = MobileCombatPracticeLoadState.Error; _combatError = "mobile_basic_attack_request_rejected";
        return true;
    }
    private void ReceiveBasicAttackStage(MobilePacket packet)
    {
        var s = MobileWorldCodec.DecodeSpellStage(packet);
        var target = RequireBasicAttackTarget(s.Target);
        uint duration = packet.Opcode switch { 193 => 0, 194 => 667, 195 => 400, _ => throw new InvalidDataException("mobile_basic_attack_stage_opcode") };
        if (s.Caster != HeroGuid || s.SpellId != 11001 || s.Level != 1 || s.SpellSerial != _combatPendingSerial ||
            s.InstanceId != _combatInstance || s.AnimationTime != duration || s.SubSkillId != 0 || s.CastSpeed != 1 || s.Flags != 0)
            throw new InvalidDataException("mobile_basic_attack_stage_domain");
        int expected = packet.Opcode - 193;
        if (_basicAttackStage != expected) throw new InvalidDataException("mobile_basic_attack_stage_order");
        _basicAttackStage = expected + 1;
        AddCombatEvent(packet.Opcode switch { 193 => MobileCombatPracticeEventKind.Chant, 194 => MobileCombatPracticeEventKind.Channel,
            _ => MobileCombatPracticeEventKind.Cast }, target, 0, target.Snapshot().Body.Values64[3], s.Direction, s.Position);
    }
    private void AdmitBasicAttackImpact(OrdinaryCombatState state, OrdinaryCombatMissileImpactBatch batch)
    {
        if (_combatTarget is not { } target) throw new InvalidDataException("mobile_basic_attack_impact_owner");
        RequireBasicAttackTarget(target.Guid);
        if (_basicAttackStage < 1 || _basicAttackReceivedHurt || _basicAttackImpact is not null || batch.CastSerial != _combatPendingSerial ||
            batch.CastInstance != _combatInstance || batch.Generation != state.Generation || batch.MovementSession != state.MovementSession ||
            batch.DisplaySkillId != 11001 || batch.Items is not { Count: 1 })
            throw new InvalidDataException("mobile_basic_attack_impact_owner");
        var item = batch.Items[0];
        if (item is null || item.MissileIdentity <= 0 || item.ActualFrame < 0 || item.Ordinal != _basicAttackImpactOrdinal + 1 ||
            item.TargetUid != target.Guid.Uid || item.TargetCreationGeneration <= 0 || item.AttackResult is not (1 or 2) ||
            item.Damage < 0 || item.FinalHp < 0 || item.FinalHp > (_gsNpcHealthDomain?.MaxHp??144) || !_combatRebuildTargets.TryGetValue(item.TargetUid, out var bound) ||
            bound.Generation != item.TargetCreationGeneration || !ReferenceEquals(bound.Target, target))
            throw new InvalidDataException("mobile_basic_attack_impact_target");
        _basicAttackImpact = item; _basicAttackImpactOrdinal = item.Ordinal;
    }
    private void ReceiveBasicAttackHurt(MobileUnitHurt hurt)
    {
        var target = RequireBasicAttackTarget(hurt.Target);
        if (_basicAttackStage < 1 || _basicAttackReceivedHurt || _basicAttackImpact is not { } item ||
            hurt.Attacker != HeroGuid || hurt.SpellId != 11001 || hurt.Target.Uid != item.TargetUid || hurt.AttackResult != item.AttackResult ||
            hurt.Damage != item.Damage || hurt.FinalHp != item.FinalHp)
            throw new InvalidDataException("mobile_basic_attack_hurt_authorization");
        _basicAttackReceivedHurt = true; _basicAttackImpact = null;
        AddCombatEvent(MobileCombatPracticeEventKind.Hurt, target, hurt.Damage, hurt.FinalHp, impactOrdinal: item.Ordinal, attackResult: hurt.AttackResult);
    }
    private void ObserveBasicAttackTerminal(OrdinaryCombatState state)
    {
        if (_combatPendingRoot != 1 || _combatPendingSerial == 0 || _combatInstance == 0 ||
            state.BasicAttack is not { } basic || basic.NextCastSequence <= _basicAttackExpectedSequence || state is not { Enabled: true, Saved: true, Code: "", BasicAttack: { PendingCastId: "" } }) return;
        if (_basicAttackImpact is not null) throw new InvalidDataException("mobile_basic_attack_terminal_before_hurt");
        if (_basicAttackStage > 0 && !_basicAttackReceivedHurt && _combatTarget is { } target &&
            OrdinaryScope is { } scope && scope.Current(target) && ReferenceEquals(target.CreationIdentity, _basicAttackTargetCreation))
            AddCombatEvent(MobileCombatPracticeEventKind.ChantCancelled, target, 0, target.Snapshot().Body.Values64[3]);
        _combatPendingSerial = 0; ClearBasicAttackRoot();
    }
    private void ClearBasicAttackRoot()
    {
        _basicAttackStage = 0; _basicAttackReceivedHurt = false; _basicAttackImpact = null; _basicAttackImpactOrdinal = 0; _basicAttackExpectedSequence = 0;
        _basicAttackScope = null; _basicAttackHeroCreation = _basicAttackTargetCreation = null;
    }
    private void RetireBasicAttack()
    { ClearBasicAttackRoot(); _basicAttackTimeKnown = false; _basicAttackObservedAt = _basicAttackServerTime = _basicAttackOccupiedUntil = 0; }
}
