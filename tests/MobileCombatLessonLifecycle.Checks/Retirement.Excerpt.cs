namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    private void RetireCombatPractice()
    {
        ClearPracticeStopRoot();DismissEquipmentInspection();ClearCombatPracticeCooldown();ClearCombatDaxumiWindow();ClearFuhuTiming();ClearLuohanTiming();ClearJiayeTiming();RetireBasicAttack();
        if(_combatPending is {} id){_pending.Remove(id);_controlDeadline.Complete(id);}
        _combatCancellation.Cancel();_combatCancellation.Dispose();_combatCancellation=new();_combatPending=null;_combatLesson=null;_combatTarget=null;_combatRebuildTargets.Clear();_combatPendingSerial=0;_combatInstance=0;_combatPendingRoot=0;_combatPendingDisplay=0;_combatHasSpeed=false;_combatEvents.Clear();_combatRetaliationEvents.Clear();RetireLethalRetaliation();_combatMissileImpacts.Clear();_combatImpactOrdinal=0;_combatImpactTerminal=false;_combatWenshuCastConfirmed=false;_combatState=MobileCombatPracticeLoadState.Unknown;_combatError="";
    }
}
