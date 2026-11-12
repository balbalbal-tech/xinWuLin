using System;
using System.IO;
using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Packet=Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public enum MobileCombatPracticeLoadState { Unknown,Loading,Ready,Error }
public sealed partial class MobileBootstrapClient
{
 private void ApplyChangedExcerpt(OrdinaryCombatState changed)
 {
            _combatLesson=changed with{MissileImpacts=null};
            if(_combatPendingRoot!=1&&_combatPendingSerial!=0&&CanCompletePracticeCastFromState&&changed.Combat is {PendingCastId:""})
            { if(_combatPendingRoot is (38 or 39 or 41)&&_combatMissileImpacts.Count>0)_combatImpactTerminal=true;else{_combatPendingSerial=0;if(_combatInstance==0)_combatTarget=null;} }
            if(_combatPending is null){_combatState=changed.Enabled&&string.IsNullOrEmpty(changed.Code)?MobileCombatPracticeLoadState.Ready:MobileCombatPracticeLoadState.Error;_combatError=changed.Code;}
 }
 private void Apply188Excerpt(Packet packet)
 {
if(packet.Opcode==188){var r=MobileWorldCodec.DecodeSpellCastResponse(packet);if(ConsumeBasicAttackRejection(r)||ConsumePracticeCastReply(r))return;if(r.SpellSerial!=_combatPendingSerial||r.Error!=0||r.InstanceId==0||(_combatPendingRoot==1&&CanUseCombatBasicAttack||_combatPendingRoot==46&&CanUseCombatFuhuTiming||_combatPendingRoot==35&&CanUseCombatLuohanTiming||_combatPendingRoot==36&&CanUseCombatJiayeTiming)&&_combatInstance!=0)throw new InvalidDataException("mobile_combat_cast_response");_combatInstance=r.InstanceId;CaptureAcceptedPracticeStop();return;}
 throw new InvalidDataException("fixture_only188");
 }
    private void TickCombatPractice()
    {
        if(_combatPendingSerial!=0&&_milliseconds()-_combatRequestedAt>=5000)
        {
            // Timeout is a local warning, never proof of cancellation. Keep the
            // serial/target/instance fence:176 has no SN and may still arrive.
            _combatState=MobileCombatPracticeLoadState.Error;_combatError="combat_response_waiting_for_completion";
        }
    }
    private void RetireCombatPractice()
    {
        ClearPracticeStopRoot();DismissEquipmentInspection();ClearCombatPracticeCooldown();ClearCombatDaxumiWindow();ClearFuhuTiming();ClearLuohanTiming();ClearJiayeTiming();RetireBasicAttack();
        if(_combatPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _combatCancellation.Cancel();_combatCancellation.Dispose();_combatCancellation=new();_combatPending=null;_combatLesson=null;_combatTarget=null;_combatRebuildTargets.Clear();_combatPendingSerial=0;_combatInstance=0;_combatPendingRoot=0;_combatPendingDisplay=0;_combatHasSpeed=false;_combatEvents.Clear();_combatRetaliationEvents.Clear();RetireLethalRetaliation();_combatMissileImpacts.Clear();_combatImpactOrdinal=0;_combatImpactTerminal=false;_combatWenshuCastConfirmed=false;_combatState=MobileCombatPracticeLoadState.Unknown;_combatError="";
    }
}
