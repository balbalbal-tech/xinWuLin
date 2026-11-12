namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private void ReceiveChangedExcerpt(Jianxia2.Shared.Packet packet)
    {
        if(packet.Opcode==OrdinaryCombatOp.Changed)
        {
            var changed=ReadControl<OrdinaryCombatState>(packet);
            if(!CanUseCombatPractice||_combatLesson is not {} previous)return;
            ValidateCombatLesson(changed);
            if(changed.Generation!=previous.Generation||changed.MovementSession!=previous.MovementSession||changed.ActorRevision<previous.ActorRevision||changed.PlayerRevision<previous.PlayerRevision)throw new InvalidDataException("mobile_combat_changed_owner");
            BindCombatRebuildTarget(changed);
            AdmitMissileImpacts(changed);
            ObserveCombatPracticeCooldown(changed);ObserveCombatDaxumiWindow(changed);
            ObserveFuhuTimingTerminal(changed);ObserveLuohanTimingTerminal(changed);ObserveJiayeTimingTerminal(changed);ObserveBasicAttackState(changed);ObserveBasicAttackTerminal(changed);
            _combatLesson=changed with{MissileImpacts=null};
            if(_combatPendingRoot!=1&&_combatPendingSerial!=0&&CanCompletePracticeCastFromState&&changed.Combat is {PendingCastId:""})
            { if(_combatPendingRoot is (38 or 39 or 41)&&_combatMissileImpacts.Count>0)_combatImpactTerminal=true;else{_combatPendingSerial=0;if(_combatInstance==0)_combatTarget=null;} }
            if(_combatPending is null){_combatState=changed.Enabled&&string.IsNullOrEmpty(changed.Code)?MobileCombatPracticeLoadState.Ready:MobileCombatPracticeLoadState.Error;_combatError=changed.Code;}
            return;
        }
        throw new NotSupportedException("fixture_Changed_only");
    }
}
