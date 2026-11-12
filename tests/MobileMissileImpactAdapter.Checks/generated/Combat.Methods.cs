namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private void BindCombatRebuildTarget(OrdinaryCombatState? state)
    {
        _combatRebuildTargets.Clear();
        if(state is null||EnteredMap?.InstanceGuid.MapId!=8||OrdinaryScope is not {} scope)return;
        if(EnableGsNpcHealthV2||EnableCombatDensity&&_combatDensityAccepted)
        {
            if(state.Targets is not null)foreach(var item in state.Targets)Bind(item.TargetUid,item.CreationGeneration);
        }
        else if(state.TargetCreationGeneration is >0)Bind(28732,state.TargetCreationGeneration.Value);
        void Bind(uint uid,long generation){if(scope.Registry.FindController(ObjGuid.Create(uid,10)) is {} target&&scope.Current(target))_combatRebuildTargets.Add(uid,(target,generation));}
    }
    private void AdmitMissileImpacts(OrdinaryCombatState state)
    {
        if(state.MissileImpacts is not {} batch)return;
        if(_combatPendingRoot==1){AdmitBasicAttackImpact(state,batch);return;}
        if(_combatPendingRoot is not (38 or 39 or 41)||!OwnsCombatSkill(_combatPendingRoot)||!_combatWenshuCastConfirmed||_combatPendingSerial==0||_combatInstance==0||batch.CastSerial!=_combatPendingSerial||batch.CastInstance!=_combatInstance||batch.Generation!=state.Generation||batch.MovementSession!=state.MovementSession||batch.DisplaySkillId!=_combatPendingDisplay||batch.Items is null||batch.Items.Count<1||batch.Items.Count>(_combatPendingRoot is 38 or 41?9:29)||_combatMissileImpacts.Count!=0||OrdinaryScope is not {} scope)
            throw new InvalidDataException("mobile_combat_impact_batch_owner");
        // Validate the complete batch before installing any authorization. Repeated
        // defender IDs are valid; ordinal, not UID, identifies one actual impact.
        var staged=new List<(OrdinaryCombatMissileImpact Item,New_OrdinaryObject Target,object Creation)>();
        long ordinal=_combatImpactOrdinal;
        foreach(var item in batch.Items)
        {
            if(item is null||item.MissileIdentity<=0||item.ActualFrame<0||item.Ordinal!=checked(ordinal+1)||item.TargetCreationGeneration<=0||item.AttackResult is not (1 or 2)||item.Damage<0||item.FinalHp is <0 or >144||!IsCombatPracticeTarget(ObjGuid.Create(item.TargetUid,10))||!_combatRebuildTargets.TryGetValue(item.TargetUid,out var bound)||bound.Generation!=item.TargetCreationGeneration||!scope.Current(bound.Target))
                throw new InvalidDataException("mobile_combat_impact_batch_target");
            staged.Add((item,bound.Target,bound.Target.CreationIdentity));ordinal=item.Ordinal;
        }
        foreach(var entry in staged)_combatMissileImpacts.Enqueue(entry);
        _combatImpactOrdinal=ordinal;
    }
    private void ValidateCombatLesson(OrdinaryCombatState state)
    {
        ValidateCombatDaxumiWindow(state);ValidateBasicAttackState(state);ValidateEquipmentInspection(state);
        if(EnableEquipmentCombat&&(state.Learned is null||state.Learned.Any(s=>s.Id!=35)||state.Combat is {} projected&&projected.CompatibilityPolicy!=MobileEquipmentCombatLaunchOptions.Policy))
            throw new InvalidDataException("mobile_equipment_combat_only_gs35");
        if(state.Targets is not null)
        {
            if(EnableGsNpcHealthV2)
            {
                if(state.BasicAttack?.ConfiguredPopulationDigest!=MobileConfiguredSpawnCatalog.Digest||state.Targets.Count>MobileConfiguredSpawnCatalog.Population||state.Targets.Any(t=>t is null||t.CreationGeneration<=0||!MobileConfiguredSpawnCatalog.IsMonster(t.TargetUid))||state.Targets.Select(t=>t.TargetUid).Distinct().Count()!=state.Targets.Count||state.TargetCreationGeneration is not null)throw new InvalidDataException("configured_combat_current_roster");
            }
            else if(!EnableCombatDensity||!_combatDensityAccepted||state.Targets.Count>(EnableCombatField&&_combatFieldAccepted?29:3)||state.Targets.Any(t=>t is null||t.CreationGeneration<=0||!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,t.TargetUid,true,EnableCombatField&&_combatFieldAccepted))||state.Targets.Select(t=>t.TargetUid).Distinct().Count()!=state.Targets.Count)throw new InvalidDataException("mobile_combat_density_targets");
            var primary=state.Targets.FirstOrDefault(t=>t.TargetUid==28732);
            if(primary is not null&&state.TargetCreationGeneration!=primary.CreationGeneration)throw new InvalidDataException("mobile_combat_density_primary_generation");
        }
        if(EnableGsNpcHealthV2&&state.Targets is null||state.TargetCreationGeneration is <=0)throw new InvalidDataException("mobile_combat_target_generation");
        if(state.CharacterId!=_selectingCharacter||state.Generation<=0||state.PolicyId!=(EnableEquipmentCombat?MobileEquipmentCombatLaunchOptions.Policy:"new-mobile-l2-practice-gs35-v1")||state.CombatNamespace!="new-mobile-practice/gs35-v1"||state.Learned is null||state.Learned.Count>1+(EnableCombatSecond&&_combatSecondAccepted?1:0)+(EnableCombatFuhu&&_combatFuhuAccepted?1:0)+(EnableCombatWenshu&&_combatWenshuAccepted?1:0)+(EnableCombatWeituo&&_combatWeituoAccepted?1:0)+(EnableCombatDaxumi&&_combatDaxumiAccepted?1:0)||state.Learned.Any(s=>(s.Id!=35&&!(s.Id==36&&EnableCombatSecond&&_combatSecondAccepted)&&!(s.Id==46&&EnableCombatFuhu&&_combatFuhuAccepted)&&!(s.Id==39&&EnableCombatWenshu&&_combatWenshuAccepted)&&!(s.Id==38&&EnableCombatWeituo&&_combatWeituoAccepted)&&!(s.Id==41&&EnableCombatDaxumi&&_combatDaxumiAccepted))||s.BaseLevel!=1||s.EffectiveLevel!=1)||state.Learned.Select(s=>s.Id).Distinct().Count()!=state.Learned.Count||state.Learned.Count>0&&!state.Learned.Any(s=>s.Id==35))throw new InvalidDataException("mobile_combat_state_owner");
        if(state.Learned.Any(s=>s.Id==41)&&!state.Learned.Any(s=>s.Id==38))throw new InvalidDataException("mobile_combat_daxumi_prerequisite");
        if(state.Combat is {} combat&&(combat.CharacterId!=state.CharacterId||combat.Generation!=state.Generation||combat.SkillId!=35||combat.SkillLevel!=1||combat.Gas is not (>=0 and <=10)||combat.MaxGas!=10))throw new InvalidDataException("mobile_combat_resource_owner");
        if((state.Learned.Count>0)!=(state.Combat is not null))throw new InvalidDataException("mobile_combat_learned_owner");
    }
    private New_OrdinaryObject RequireCombatTarget(ObjGuid target)
    {
        if(!CanUseCombatPractice||OrdinaryScope is not {} scope||_combatTarget is not {} current||current.Guid!=target||!scope.Current(current))throw new InvalidDataException("mobile_combat_target_owner");return current;
    }
    private void AddCombatEvent(MobileCombatPracticeEventKind kind,New_OrdinaryObject target,long damage,long hp,Vector3f? direction=null,Vector3f? position=null,long impactOrdinal=0,int attackResult=0)
    {
        if(_combatEvents.Count==128)_combatEvents.RemoveAt(0);
        _combatEvents.Add(new(checked(++_combatEventSequence),kind,ScopeEpoch,HeroGuid,target,target.CreationIdentity,_combatPendingDisplay,damage,hp,direction,position,_combatPendingSerial,_combatInstance,impactOrdinal){AttackResult=attackResult,TargetRefreshCount=target.RefreshCount});
    }
    private void ReceiveCombatPracticeWorld(MobilePacket packet)
    {
        if(!CanUseCombatPractice)throw new InvalidDataException("mobile_combat_world_scope");
        if(packet.Opcode is 193 or 194)
        {
            if(_combatPendingRoot==1) { if(!CanUseCombatBasicAttack)throw new InvalidDataException("mobile_basic_attack_capability"); }
            else if(_combatPendingRoot==35) { if(!CanUseCombatLuohanTiming)throw new InvalidDataException("mobile_combat_luohan_timing_capability"); }
            else if(_combatPendingRoot==36) { if(!CanUseCombatJiayeTiming)throw new InvalidDataException("mobile_combat_jiaye_timing_capability"); }
            else if(!CanUseCombatFuhuTiming)throw new InvalidDataException("mobile_combat_fuhu_timing_capability");
        }
        if(ConsumeDeadCombatFrame(packet))return;
        if((packet.Opcode is 193 or 194 or 195)&&_combatPendingRoot==1){ReceiveBasicAttackStage(packet);return;}
        if((packet.Opcode is 193 or 194 or 195)&&_combatPendingRoot==35&&CanUseCombatLuohanTiming){ReceiveLuohanTimingStage(packet);return;}
        if((packet.Opcode is 193 or 194 or 195)&&_combatPendingRoot==36&&CanUseCombatJiayeTiming){ReceiveJiayeTimingStage(packet);return;}
        if((packet.Opcode is 193 or 194)||packet.Opcode==195&&_combatPendingRoot==46&&CanUseCombatFuhuTiming){ReceiveFuhuTimingStage(packet);return;}
        if(packet.Opcode==188){var r=MobileWorldCodec.DecodeSpellCastResponse(packet);if(ConsumeBasicAttackRejection(r)||ConsumePracticeCastReply(r))return;if(r.SpellSerial!=_combatPendingSerial||r.Error!=0||r.InstanceId==0||(_combatPendingRoot==1&&CanUseCombatBasicAttack||_combatPendingRoot==46&&CanUseCombatFuhuTiming||_combatPendingRoot==35&&CanUseCombatLuohanTiming||_combatPendingRoot==36&&CanUseCombatJiayeTiming)&&_combatInstance!=0)throw new InvalidDataException("mobile_combat_cast_response");_combatInstance=r.InstanceId;CaptureAcceptedPracticeStop();return;}
        if(packet.Opcode==195){var s=MobileWorldCodec.DecodeSpellStage(packet);var target=RequireCombatTarget(s.Target);if(s.Caster!=HeroGuid||s.SpellId!=_combatPendingDisplay||!OwnsCombatSkill(_combatPendingRoot)||s.Level!=1||s.SpellSerial!=_combatPendingSerial||s.InstanceId!=_combatInstance)throw new InvalidDataException("mobile_combat_stage_owner");if(_combatPendingRoot is 38 or 39 or 41){if(_combatPendingSerial==0||_combatInstance==0)throw new InvalidDataException("mobile_combat_root_not_confirmed");if(_combatWenshuCastConfirmed)throw new InvalidDataException("mobile_combat_duplicate_root_stage");_combatWenshuCastConfirmed=true;}AddCombatEvent(MobileCombatPracticeEventKind.Cast,target,0,target.Snapshot().Body.Values64[3],s.Direction,s.Position);return;}
        var hurt=MobileWorldCodec.DecodeUnitHurt(packet);
        if(hurt.Target==HeroGuid)
        {
            if(!CanUseCombatRetaliation||EnteredMap?.InstanceGuid.MapId!=8||OrdinaryScope is not {} retaliationScope||!IsCombatPracticeTarget(hurt.Attacker)||retaliationScope.Registry.FindController(hurt.Attacker) is not {} attacker||!retaliationScope.Current(attacker)||attacker.Snapshot().Body.Unit.IsDead||Presentation.Hero is not {} hero||Presentation.CurrentMaxHp is not {} maxHp||hurt.SpellId!=0||hurt.AttackResult is not (1 or 2)||hurt.Damage<0||hurt.Damage>maxHp||hurt.FinalHp<(EnableCombatRevive&&_combatReviveAccepted?0:1)||hurt.FinalHp>maxHp)throw new InvalidDataException("mobile_combat_retaliation_owner");
            RecordMobileRetaliation(new(checked(++_combatEventSequence),ScopeEpoch,attacker,attacker.CreationIdentity,attacker.DeathIdentity,HeroGuid,hero,hurt.Damage,hurt.FinalHp,hurt.SpellId));
            return;
        }
        if(_combatPendingRoot==1){ReceiveBasicAttackHurt(hurt);return;}
        if(_combatPendingRoot is 38 or 39 or 41)
        {
            if(!OwnsCombatSkill(_combatPendingRoot)||_combatMissileImpacts.Count==0||OrdinaryScope is not {} impactScope)throw new InvalidDataException("mobile_combat_impact_authorization_missing");
            var next=_combatMissileImpacts.Peek();var item=next.Item;
            if(!impactScope.Current(next.Target)||!ReferenceEquals(next.Creation,next.Target.CreationIdentity)||hurt.Target!=next.Target.Guid||hurt.Attacker!=HeroGuid||hurt.SpellId!=_combatPendingDisplay||hurt.Damage!=item.Damage||hurt.FinalHp!=item.FinalHp||hurt.AttackResult!=item.AttackResult)throw new InvalidDataException("mobile_combat_impact_authorization_mismatch");
            AddCombatEvent(MobileCombatPracticeEventKind.Hurt,next.Target,hurt.Damage,hurt.FinalHp,impactOrdinal:item.Ordinal,attackResult:hurt.AttackResult);
            _combatMissileImpacts.Dequeue();
            if(_combatMissileImpacts.Count==0&&_combatImpactTerminal){_combatPendingSerial=0;_combatImpactTerminal=false;}
            return;
        }
        var actor=RequireCombatTarget(hurt.Target);if(hurt.Attacker!=HeroGuid||hurt.SpellId!=_combatPendingDisplay||!OwnsCombatSkill(_combatPendingRoot)||hurt.AttackResult is not (1 or 2)||hurt.Damage<0||hurt.FinalHp<0||hurt.FinalHp>144||_combatInstance==0)throw new InvalidDataException("mobile_combat_hurt_domain");
        if(_combatPendingRoot==46&&CanUseCombatFuhuTiming&&_fuhuTimingStage!=3)throw new InvalidDataException("mobile_combat_fuhu_hurt_before_cast");
        if(_combatPendingRoot==35&&CanUseCombatLuohanTiming)
        { if(_luohanTimingStage!=3)throw new InvalidDataException("mobile_combat_luohan_hurt_before_cast");_luohanTimingReceivedHurt=true; }
        if(_combatPendingRoot==36&&CanUseCombatJiayeTiming)
        { if(_jiayeTimingStage!=3)throw new InvalidDataException("mobile_combat_jiaye_hurt_before_cast");_jiayeTimingReceivedHurt=true; }
        AddCombatEvent(MobileCombatPracticeEventKind.Hurt,actor,hurt.Damage,hurt.FinalHp,attackResult:hurt.AttackResult);
    }
    private void RetireCombatPractice()
    {
        ClearPracticeStopRoot();DismissEquipmentInspection();ClearCombatPracticeCooldown();ClearCombatDaxumiWindow();ClearFuhuTiming();ClearLuohanTiming();ClearJiayeTiming();RetireBasicAttack();
        if(_combatPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _combatCancellation.Cancel();_combatCancellation.Dispose();_combatCancellation=new();_combatPending=null;_combatLesson=null;_combatTarget=null;_combatRebuildTargets.Clear();_combatPendingSerial=0;_combatInstance=0;_combatPendingRoot=0;_combatPendingDisplay=0;_combatHasSpeed=false;_combatEvents.Clear();_combatRetaliationEvents.Clear();RetireLethalRetaliation();_combatMissileImpacts.Clear();_combatImpactOrdinal=0;_combatImpactTerminal=false;_combatWenshuCastConfirmed=false;_combatState=MobileCombatPracticeLoadState.Unknown;_combatError="";
    }
}
