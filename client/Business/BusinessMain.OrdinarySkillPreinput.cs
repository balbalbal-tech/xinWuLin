using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW explicit single-use input buffer, not an original auto-combat rule.
    // Three seconds covers the existing two-second shared cooldown, not a backlog.
    private sealed record OrdinarySkillPreinput(int Skill,ulong Created,GameConnection Transport,long Connection,
        long Authentication,uint Character,int Generation,long AdventureEpoch,long ActiveEpoch,long OrdinaryEpoch,
        string Account,string MapEpoch,AdventureMovementState Movement,long TargetId,int TargetGeneration,
        OwnedRabbitTargetRef? Rabbit,PracticeTargetRef? Practice);
    private OrdinarySkillPreinput? _ordinarySkillPreinput;
    private string _ordinaryPreinputNotice="";
    private ulong _ordinaryPreinputNoticeAt;

    private bool OrdinaryPreinputScope=>!_combatTestMode&&!MobileBootstrapEnabled&&!_configuredWorldEntry&&
        _connection.Connected&&OrdinaryCombatOwner&&_ordinaryActiveSkill&&HasOrdinaryCombatOwnership&&
        QuanzhouGameplayReady&&!OrdinaryCombatDeathBlocked&&_cachedBusinessState?.Adventure is{Hp:>0}&&
        !_ui.ModalOpen&&!_ui.TextFocused&&!OrdinaryMapChatCapturesInput()&&!_ui.OrdinaryEarlyGasOpen&&!_ui.OrdinaryLoafDiscardOpen&&
        !RetaliationUnknownHere&&!RetaliationControlUnknownHere&&!LethalUnknownHere&&!LethalControlUnknownHere&&!LoafUnknownHere&&_ordinarySkillRecovery is null&&
        !LoafForeignWrite&&_loafPending is null&&_retaliationPending is null&&_lethalPending is null&&_earlyGasPending is null&&
        _pendingActiveSkill is null&&_pendingOrdinaryCombat is null&&_pendingAdventureMovement is null&&
        _pendingNoviceHunting is null&&_pendingStarterStory is null&&_pendingTravel is null&&
        _practiceBasicSelection is null&&_ordinaryTargetSelected&&_adventureMovement is{Saved:true,Moving:false}&&
        _activeSkillState is{Enabled:true,Saved:true,Hp:>0,Gas:>0} s&&OrdinaryActiveSkillCurrent(s)&&
        CurrentActiveSkillTarget(s) is{Lifecycle:"alive",Hp:>0};

    private void CancelOrdinarySkillPreinput(string reason)
    {
        if(_ordinarySkillPreinput is null)return;
        _ordinarySkillPreinput=null;
        _ordinaryPreinputNotice="NEW单次预输入已取消："+reason;
        _ordinaryPreinputNoticeAt=Time.GetTicksMsec();
        // No callbacks here: input/lifecycle retirement must precede all UI work.
    }
    private void ObserveOrdinarySkillPreinputInput(InputEvent input)
    {
        // Conservative intent replacement: any pointer press or other pressed key
        // cancels even when its eventual movement/action admission is rejected.
        if(input is InputEventMouseButton{Pressed:true})CancelOrdinarySkillPreinput("新的鼠标操作");
        if(input is InputEventKey{Pressed:true} key&&key.Keycode is not(Key.Shift or Key.Ctrl or Key.Alt or Key.Meta)&&
            !(key.ShiftPressed&&!key.CtrlPressed&&!key.AltPressed&&!key.MetaPressed&&key.Keycode is Key.Key1 or Key.Key2))
            CancelOrdinarySkillPreinput("新的键盘操作");
    }
    private bool OrdinarySkillPreinputKey(InputEvent input)
    {
        if(input is not InputEventKey{Pressed:true,Echo:false,ShiftPressed:true,CtrlPressed:false,AltPressed:false,MetaPressed:false} key||
            key.Keycode is not(Key.Key1 or Key.Key2)||!OrdinaryCombatOwner||_combatTestMode||_ui.ModalOpen||_ui.TextFocused)return false;
        GetViewport().SetInputAsHandled();
        CancelOrdinarySkillPreinput("新的预输入已替换旧意图");
        int skill=key.Keycode==Key.Key1?35:36;
        if(!OrdinaryPreinputScope||_activeSkillState is not{} s||!ActiveSkillEnvelope.Owns(s,skill))
        {_ordinaryPreinputNotice="NEW单次预输入未建立：请先确认当前目标与已保存状态，未确认请求不会补发。";_ordinaryPreinputNoticeAt=Time.GetTicksMsec();return true;}
        var target=CurrentActiveSkillTarget(s)!;
        _ordinarySkillPreinput=new(skill,Time.GetTicksMsec(),_connection,_connectionGeneration,_authenticationGeneration,
            _selected,_cachedBusinessState!.Generation,_adventureEpoch,_activeSkillEpoch,_ordinaryCombatEpoch,
            _adventureAccount,_travelState?.MapEpoch??"",_adventureMovement!,target.EntityId,target.Generation,target.RabbitTarget,target.PracticeTarget);
        _ordinaryPreinputNotice="";
        return true;
    }
    private bool OrdinaryPreinputCurrent(OrdinarySkillPreinput p)=>OrdinaryPreinputScope&&
        ReferenceEquals(p.Transport,_connection)&&p.Connection==_connectionGeneration&&p.Authentication==_authenticationGeneration&&
        p.Character==_selected&&p.Generation==_cachedBusinessState?.Generation&&p.Account==_adventureAccount&&
        p.AdventureEpoch==_adventureEpoch&&p.ActiveEpoch==_activeSkillEpoch&&p.OrdinaryEpoch==_ordinaryCombatEpoch&&
        p.MapEpoch==(_travelState?.MapEpoch??"")&&_adventureMovement is{} m&&
        p.Movement.Session==m.Session&&p.Movement.GsMap==m.GsMap&&p.Movement.ClientMap==m.ClientMap&&p.Movement.Position==m.Position&&
        _activeSkillState is{} s&&ActiveSkillEnvelope.Owns(s,p.Skill)&&CurrentActiveSkillTarget(s) is{} t&&
        t.EntityId==p.TargetId&&t.Generation==p.TargetGeneration&&t.RabbitTarget==p.Rabbit&&t.PracticeTarget==p.Practice;
    private void ObserveOrdinarySkillPreinputFrame()
    {
        if(_ordinarySkillPreinput is{} p&&!OrdinaryPreinputCurrent(p))
            CancelOrdinarySkillPreinput("目标、界面或操作状态已变化");
    }
    private void ProcessOrdinarySkillPreinput()
    {
        ulong now=Time.GetTicksMsec();
        if(_ordinarySkillPreinput is{} p)
        {
            if(OrdinarySkillPreinputWindow.Expired(now,p.Created))CancelOrdinarySkillPreinput("3秒等待已到期");
            else if(!OrdinaryPreinputCurrent(p))CancelOrdinarySkillPreinput("目标、界面或操作状态已变化");
            else if(CanSendActiveSkill(ActiveSkillOp.Cast))
            {
                // Consume first. Cast constructs a fresh request from the latest
                // admitted snapshot and repeats the original gate. Never retry.
                _ordinarySkillPreinput=null;
                _ordinaryPreinputNotice="NEW单次预输入已交原施放入口；结果以服务器确认为准。";
                _ordinaryPreinputNoticeAt=now;
                CastActiveSkill(p.Skill);
            }
        }
        bool show=OrdinaryCombatOwner&&_ordinaryActiveSkill&&!_ui.ModalOpen&&!_ui.TextFocused;
        string text=_ordinarySkillPreinput is{} waiting?$"NEW单次预输入：{ActiveSkillEnvelope.SkillName(waiting.Skill)} · 最多等待3秒，仅尝试一次；0/移动/换目标取消":
            now>=_ordinaryPreinputNoticeAt&&now-_ordinaryPreinputNoticeAt<3000?_ordinaryPreinputNotice:"NEW · Shift+1 / Shift+2：对当前目标预输入一次，最多等3秒；普通1/2不排队";
        var held=_ordinarySkillPreinput;string heldNotice=_ordinaryPreinputNotice;
        long connection=_connectionGeneration,authentication=_authenticationGeneration,adventureEpoch=_adventureEpoch,activeEpoch=_activeSkillEpoch;
        uint character=_selected;int? generation=_cachedBusinessState?.Generation;
        bool Current()=>connection==_connectionGeneration&&authentication==_authenticationGeneration&&character==_selected&&
            generation==_cachedBusinessState?.Generation&&adventureEpoch==_adventureEpoch&&activeEpoch==_activeSkillEpoch&&
            show==(OrdinaryCombatOwner&&_ordinaryActiveSkill&&!_ui.ModalOpen&&!_ui.TextFocused)&&
            ReferenceEquals(held,_ordinarySkillPreinput)&&heldNotice==_ordinaryPreinputNotice;
        _ui.SetOrdinarySkillPreinputStatus(show?text:"",Current);
    }
}
