namespace Jianxia2.BusinessScripts;

public sealed partial class IsolatePreExportScope
{
    // The actual dispatch entry is the sole creator/installer. Phase changes are
    // owned by the reached typed native closure, not by an arbitrary callback.
    private sealed class NpcTalkBorrow(NpcTalkPlayerLease player,NpcTalkTargetLease target)
    {
        internal readonly NpcTalkPlayerLease Player=player;
        internal readonly NpcTalkTargetLease Target=target;
        internal NpcTalkPhase Phase;
        internal int ModuleId;
        internal bool Active;
        internal IntPtr Remaining,Token,Validator;
        internal Exception? Failure;
    }
    private NpcTalkBorrow? _npcTalkBorrow;
    internal NpcTalkPlayerLease RequireNpcTalkPlayer(int actualPlayer,NpcTalkPhase phase,int moduleId)
    {
        if(!Monitor.IsEntered(_gate)||_disposed||_npcTalkBorrow is not {Active:true} borrow||
           borrow.Phase!=phase||borrow.ModuleId!=moduleId||borrow.Remaining==IntPtr.Zero||
           actualPlayer<=0||actualPlayer>=1800)
            throw new InvalidOperationException("npc_talk_borrow_phase_or_owner");
        if(phase==NpcTalkPhase.NewDayModule)
        {
            if(moduleId<1||moduleId>4||_current is not {} module||module.Id!=moduleId||module.Handle.IsClosed)
                throw new InvalidOperationException("npc_talk_borrow_module_identity");
        }
        else if(moduleId!=0||_current is not null)
            throw new InvalidOperationException("npc_talk_borrow_center_identity");
        borrow.Player.ValidateLive();borrow.Target.ValidateLive();
        if(borrow.Player.ReadPlayerIndex()!=actualPlayer)
            throw new InvalidOperationException("npc_talk_borrow_player_identity");
        return borrow.Player;
    }
    private void OnNpcTalkPhaseChanged(IntPtr token,IntPtr remaining,NpcTalkPhase phase,int moduleId,IntPtr validator)
    {
        if(!Monitor.IsEntered(_gate)||_disposed||_npcTalkBorrow is not {Active:true} borrow||
           token==IntPtr.Zero||remaining==IntPtr.Zero||validator==IntPtr.Zero||
           !Enum.IsDefined(phase)||moduleId<0||moduleId>4)
            throw new InvalidOperationException("npc_talk_native_phase_contract");
        if(borrow.Token!=IntPtr.Zero&&(borrow.Token!=token||borrow.Remaining!=remaining||borrow.Validator!=validator))
            throw new InvalidOperationException("npc_talk_native_borrow_replacement");
        if((phase==NpcTalkPhase.NewDayModule)!=(moduleId!=0))
            throw new InvalidOperationException("npc_talk_native_module_phase");
        borrow.Token=token;borrow.Remaining=remaining;borrow.Validator=validator;
        borrow.Phase=phase;borrow.ModuleId=moduleId;
        borrow.Player.ValidateLive();borrow.Target.ValidateLive();
    }

}
