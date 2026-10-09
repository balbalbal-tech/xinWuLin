using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private CombatSkillState? _combatSkillState;
    private CombatPending? _pendingCombatSkill;
    private long _combatSkillEpoch;
    private bool _combatSkillOpen;
    private sealed record CombatPending(string Id,ushort Opcode,long Epoch,uint Character,int Generation,long Revision);
    internal Action<CombatSkillState>? CombatSkillObservedForQa {get;set;}
    private static bool IsCombatSkillRequest(ushort op)=>op==CombatSkillOp.StateRequest || CombatSkillEnvelope.Command(op);
    private void InitializeCombatSkills()
    {
        _ui.CombatSkillsOpenRequested+=OpenCombatSkills;
        _ui.CombatSkillsCloseRequested+=CloseCombatSkills;
        _ui.CombatSkillCommandRequested+=CommitCombatSkill;
    }
    private bool CombatSkillInput(InputEvent e)
    {
        if(!_combatSkillOpen || e is not InputEventKey{Pressed:true,Echo:false,Keycode:Key.Escape})return false;
        CloseCombatSkills();GetViewport().SetInputAsHandled();return true;
    }
    private void CloseCombatSkills()
    {
        _combatSkillEpoch++;_combatSkillOpen=false;
        if(_pendingCombatSkill is { } p)_pending.Remove(p.Id);
        _pendingCombatSkill=null;_ui?.CloseCombatSkills();
    }
    private void RetireCombatSkills(){CloseCombatSkills();_combatSkillState=null;}
    private bool CanSendCombatSkill(ushort op)=>QuanzhouGameplayReady&&_inAdventure && _authenticated && !_leaving && _selected!=0 && _ui.Page=="adventure" &&
        _cachedBusinessState?.CharacterId==_selected && _adventureMovement is {Moving:false,Saved:true} m && m.CharacterGeneration==_cachedBusinessState.Generation &&
        _pendingAdventureMovement is null && _pendingCombatSkill is null && _combatSkillOpen &&
        (op==CombatSkillOp.StateRequest || _combatSkillState is {Enabled:true,IsolatedQaProfile:true,Saved:true});
    private void OpenCombatSkills()
    {
        CancelFactionTravelNavigation();
        if(_combatSkillOpen){CloseCombatSkills();return;}
        CloseActiveSkills();CloseStarterStory();_combatSkillOpen=true;
        if(!CanSendCombatSkill(CombatSkillOp.StateRequest)){CloseCombatSkills();_ui.SetAdventureNotice("请先停止行走，再打开隔离技能验证入口");return;}
        _ui.ShowCombatSkills(null,"正在读取真实服务器状态…",true);
        Send(CombatSkillOp.StateRequest,new EmptyRequest());
    }
    private void CommitCombatSkill(ushort op)
    {
        if(!CombatSkillEnvelope.Command(op)||!CanSendCombatSkill(op)||_combatSkillState is not { } s)return;
        if(op==CombatSkillOp.LearnOrUpgrade && s.Quote?.CanLearn!=true)return;
        Send(op,new CombatSkillRequest{SkillId=1228,ExpectedRevision=s.Revision});
    }
    private void TrackCombatSkillRequest(string id,ushort op)
    {
        if(!IsCombatSkillRequest(op))return;
        _pendingCombatSkill=new(id,op,_combatSkillEpoch,_selected,_cachedBusinessState!.Generation,_combatSkillState?.Revision??0);
        _ui.ShowCombatSkills(_combatSkillState,"等待服务器确认…",true);
    }
    private bool CombatOwnerCurrent(CombatPending p)=>p.Epoch==_combatSkillEpoch && p.Character==_selected && p.Generation==_cachedBusinessState?.Generation && _combatSkillOpen;
    private void HandleCombatSkillPacket(Packet packet)
    {
        if(!_inAdventure||!_authenticated||_leaving||_ui.Page!="adventure"||_cachedBusinessState is not { } actor)return;
        CombatSkillState? s;CombatSkillReply? reply=null;bool changed=packet.Opcode==CombatSkillOp.Changed;
        if(packet.Opcode==CombatSkillOp.Reply){if(!CombatSkillEnvelope.TryReply(packet,out var r))return;reply=r;s=r.State;}
        else {if(!CombatSkillEnvelope.TryState(packet,out var snapshot))return;s=snapshot;}
        var p=_pendingCombatSkill;
        if(changed)
        {
            if(s is null || s.RequestId.Length!=0 || _combatSkillState is null)return;
        }
        else
        {
            string id=reply?.RequestId??s!.RequestId;ushort op=reply?.RequestOpcode??CombatSkillOp.StateRequest;
            if(p is null||p.Id!=id||p.Opcode!=op||!CombatOwnerCurrent(p)||!Match(id,op,out var owner)||owner.Character!=_selected)return;
        }
        if(s is not null && (!CombatSkillEnvelope.Follows(s,_combatSkillState,_selected,actor.Generation) || !changed && s.Revision<(p?.Revision??0)))return;
        if(reply?.Accepted==true && s!.Revision<=p!.Revision)return;
        if(!changed){_pending.Remove(p!.Id);_pendingCombatSkill=null;}
        if(s is not null){_combatSkillState=s;CombatSkillObservedForQa?.Invoke(s);}
        // HP is only displayed from actual server packets. No local timer, healing,
        // RNG, learning debit, synthetic reply, or invented VFX exists here.
        if(_combatSkillOpen)_ui.ShowCombatSkills(_combatSkillState,reply is null?"服务器状态已同步":reply.Accepted?(reply.Saved?"操作已完成 · 已保存":"操作已执行 · 保存待确认"):"服务器拒绝："+reply.Code,_pendingCombatSkill is not null);
    }
    private bool CombatSkillActionMatches(ActionResult r)=>_pendingCombatSkill is { } p && p.Id==r.RequestId && p.Opcode==r.RequestOpcode && CombatOwnerCurrent(p);
    private void CombatSkillActionFailure(ActionResult r)
    {
        if(!IsCombatSkillRequest(r.RequestOpcode)||!CombatSkillActionMatches(r))return;
        _pendingCombatSkill=null;_ui.ShowCombatSkills(_combatSkillState,"服务器拒绝："+r.Error,false);
    }
}
