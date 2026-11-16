using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW ordinary-owner practice, not the separate two-player replay screen.
    public event Action<NoviceHuntingState>? OrdinaryPracticeBeginRequested;
    public event Action<NoviceHuntingState>? OrdinaryPracticeV2BeginRequested;
    public event Action<NoviceHuntingState>? OrdinaryPracticeGrantRequested;
    private VBoxContainer? _ordinaryPracticeBox;
    private Label? _ordinaryPracticeText;
    private Button? _ordinaryPracticeBegin,_ordinaryPracticeV2Begin,_ordinaryPracticeGrant;
    private Action? _ordinaryPracticePressed,_ordinaryPracticeV2Pressed,_ordinaryPracticeGrantPressed;
    private NoviceHuntingState? _ordinaryPracticeShown;
    private bool _ordinaryPracticeBusy;
    private long _ordinaryPracticeUiEpoch;

    // Presentation of the last server snapshot only, never an eligibility calculation.
    private static string OrdinaryPracticeReason(string code)=>code switch
    {
        "ordinary_practice_growth_pending"=>"成长流程尚在处理中",
        "ordinary_practice_craft_pending"=>"制作流程尚在处理中",
        "ordinary_practice_rest_pending"=>"休息流程尚在处理中",
        "ordinary_practice_owner_domain"=>"当前角色状态不属于此普通练功范围",
        "ordinary_practice_original_incomplete"=>"尚未确认任务279已交付且原十只兔子全部击倒",
        "ordinary_practice_location"=>"需要角色存活并位于泉州",
        "active_cast_pending"=>"技能施放尚在处理中",
        "ordinary_practice_clock"=>"服务器时间尚未满足已有记录的顺序要求",
        "rabbit_target_stale"=>"轮次状态已变化，需要等待重新同步",
        "ordinary_practice_round_wait"=>"本轮尚未结束，或轮间等待尚未完成",
        "ordinary_practice_record_limit"=>"已达到本练功流程的保存轮数上限",
        "ordinary_practice_revision_reserved"=>"剩余保存版本额度不足以保留完整一轮",
        ""=>"未提供具体原因",
        _=>"未识别原因（诊断："+code+"）"
    };

    public void ResetOrdinaryPracticeUi()
    {
        ++_ordinaryPracticeUiEpoch;
        ResetPracticeRepeatButton();
        var grant=_ordinaryPracticeGrant;var grantHandler=_ordinaryPracticeGrantPressed;
        _ordinaryPracticeGrant=null;_ordinaryPracticeGrantPressed=null;
        var v2=_ordinaryPracticeV2Begin;var v2Handler=_ordinaryPracticeV2Pressed;
        _ordinaryPracticeV2Begin=null;_ordinaryPracticeV2Pressed=null;
        var box=_ordinaryPracticeBox;var button=_ordinaryPracticeBegin;var pressed=_ordinaryPracticePressed;
        _ordinaryPracticeBox=null;_ordinaryPracticeText=null;_ordinaryPracticeBegin=null;
        _ordinaryPracticePressed=null;_ordinaryPracticeShown=null;_ordinaryPracticeBusy=false;
        if(button is not null&&GodotObject.IsInstanceValid(button)&&pressed is not null)button.Pressed-=pressed;
        if(grant is not null&&GodotObject.IsInstanceValid(grant)&&grantHandler is not null)grant.Pressed-=grantHandler;
        if(v2 is not null&&GodotObject.IsInstanceValid(v2)&&v2Handler is not null)v2.Pressed-=v2Handler;
        if(box is not null&&GodotObject.IsInstanceValid(box)&&!box.IsQueuedForDeletion())box.QueueFree();
    }
    public void ObserveOrdinaryPractice(NoviceHuntingState? state,bool busy,string notice="")
    {
        if(Page!="adventure"||state is not {Adopted:true,Practice:not null}||state.Session.Length==0)
        {ResetOrdinaryPracticeUi();return;}
        if(_ordinaryPracticeShown is {} old)
        {
            if(old.CharacterId!=state.CharacterId||old.CharacterGeneration!=state.CharacterGeneration||old.MovementSession!=state.MovementSession)
                ResetOrdinaryPracticeUi();
            else if(state.Revision<old.Revision)return;
        }
        // Retire before any setter that could emit a synchronous focus signal.
        var epoch=++_ordinaryPracticeUiEpoch;
        var previousGrant=_ordinaryPracticeGrant;var previousGrantHandler=_ordinaryPracticeGrantPressed;
        _ordinaryPracticeGrantPressed=null;
        if(previousGrant is not null&&GodotObject.IsInstanceValid(previousGrant)&&previousGrantHandler is not null)previousGrant.Pressed-=previousGrantHandler;
        var previousV2=_ordinaryPracticeV2Begin;var previousV2Handler=_ordinaryPracticeV2Pressed;
        _ordinaryPracticeV2Pressed=null;
        if(previousV2 is not null&&GodotObject.IsInstanceValid(previousV2)&&previousV2Handler is not null)previousV2.Pressed-=previousV2Handler;
        var previousButton=_ordinaryPracticeBegin;var previousHandler=_ordinaryPracticePressed;
        _ordinaryPracticePressed=null;_ordinaryPracticeShown=state;_ordinaryPracticeBusy=busy;
        if(previousButton is not null&&GodotObject.IsInstanceValid(previousButton)&&previousHandler is not null)previousButton.Pressed-=previousHandler;
        if(WantedEnvelopeProbeOnly)return;
        if(_ordinaryPracticeBox is null||!GodotObject.IsInstanceValid(_ordinaryPracticeBox)||_ordinaryPracticeBox.IsQueuedForDeletion())
        {
            // Use the same authored HUD canvas as the task tracker: its occupied
            // x range is 128..480 (including selectors). This card starts at 500.
            // Page-space coordinates cannot be compared with source-canvas coordinates.
            var regions=_adventureHud?.Object("MainWindow")?.GetNodeOrNull<Control>("AdventureHudRegions");
            if(regions is null||!GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion())return;
            var box=new VBoxContainer{Name="OrdinaryPractice",CustomMinimumSize=new Vector2(310,0)};
            var text=Ui.Wrap("",15);text.Name="OrdinaryPracticeStatus";text.MaxLinesVisible=4;text.ClipText=true;
            var button=new Button{Name="OrdinaryPracticeBegin",Disabled=true};
            // Finish the detached subtree before publishing any partially built owner.
            var skills=new Button{Name="OrdinaryPracticeV2Begin",Disabled=true};
            var grantButton=new Button{Name="OrdinaryPracticeGrant",Disabled=true,Visible=false};
            box.AddChild(text);box.AddChild(button);box.AddChild(skills);box.AddChild(grantButton);
            BuildPracticeRepeatButton(box);
            Ui.Anchor(box,LayoutPreset.TopLeft,new Vector2(500,268),new Vector2(310,190));
            if(epoch!=_ordinaryPracticeUiEpoch||!ReferenceEquals(_ordinaryPracticeShown,state)||Page!="adventure"||
                !GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion())
            {box.QueueFree();return;}
            _ordinaryPracticeBox=box;_ordinaryPracticeText=text;_ordinaryPracticeBegin=button;_ordinaryPracticeV2Begin=skills;_ordinaryPracticeGrant=grantButton;
            regions.AddChild(box); // EnterTree/Ready may synchronously retire or replace this render.
            if(epoch!=_ordinaryPracticeUiEpoch||!ReferenceEquals(_ordinaryPracticeShown,state)||
                !ReferenceEquals(_ordinaryPracticeBox,box)||!GodotObject.IsInstanceValid(box)||box.IsQueuedForDeletion())return;
        }
        var panel=_ordinaryPracticeBox!;var label=_ordinaryPracticeText!;var begin=_ordinaryPracticeBegin!;var skillsBegin=_ordinaryPracticeV2Begin!;var claim=_ordinaryPracticeGrant!;
        bool Current()=>epoch==_ordinaryPracticeUiEpoch&&ReferenceEquals(_ordinaryPracticeShown,state)&&
            ReferenceEquals(_ordinaryPracticeBox,panel)&&Page=="adventure"&&
            GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&
            GodotObject.IsInstanceValid(label)&&GodotObject.IsInstanceValid(begin)&&!begin.IsQueuedForDeletion()&&
            GodotObject.IsInstanceValid(skillsBegin)&&!skillsBegin.IsQueuedForDeletion()&&GodotObject.IsInstanceValid(claim)&&!claim.IsQueuedForDeletion();
        if(!Current())return;
        var p=state.Practice!;
        int alive=state.Targets.Count(t=>t.Hp>0);
        string round=p.Generation<=1?"尚未开始NEW练功":$"练功轮次 {p.Generation-1}";
        string mode=p.Generation<=1?"尚无练功轮":p.Version==2?"技能练功轮（NEW）":"NEW基本轮：4仅选目标；G靠近";
        label.Text=$"{mode}\n{round} · 当前存活 {alive}/{state.Targets.Count}\n本轮已确认击倒 {p.CompletedLives} · 规则每生命100经验\n"+
            (busy?"请求处理中":p.CanBegin?"上次确认可开基本轮；点击仍复核":$"基本轮上次未允许：{OrdinaryPracticeReason(p.Code)}")+"\n"+notice;
        if(!Current())return;
        label.TooltipText=label.Text+"\nNEW基础轮：4下一只 / Shift+4上一只，仅选择不攻击；3单次普通攻击，0解除目标。\nNEW：选中练功兔后按G，向上次确认位置发起一次步行；不追踪、不自动攻击。需等待已接受操作结束。移动后等待同步，再按4重新选择；基础轮按3单次攻击，到达不会自动攻击。";
        if(!Current())return;
        begin.Text=p.Generation<=1?"显式开始练功":"显式开始下一轮";
        if(!Current())return;
        begin.TooltipText="开轮及逐次击杀不赠现金、等级或技能；一次性NEW补助须独立申请。经验以服务器实际保存为准（有上限）。\n35升级路线提示（仅适用于当前支持35教学的男性体型1角色）：\n建议先完成273后的两次免费教学；到10～12级先完成入派/283，再练至15。\n较晚教学仍受保存容量限制。这是路线建议，不保证当前可教学、入派或升级；不改变开轮资格。";
        if(!Current())return;
        begin.Disabled=busy||!p.CanBegin;
        if(!Current())return;
        Action pressed=()=>
        {
            if(!Current()||_ordinaryPracticeBusy||begin.Disabled||!begin.IsVisibleInTree()||!state.Practice!.CanBegin)return;
            // Fence duplicate presses before calling a controller that may synchronously retire this UI.
            _ordinaryPracticeBusy=true;begin.Disabled=true;
            if(!Current())return;
            skillsBegin.Disabled=true;
            if(!Current())return;
            claim.Disabled=true;if(!Current())return;
            OrdinaryPracticeBeginRequested?.Invoke(state);
        };
        _ordinaryPracticePressed=pressed;begin.Pressed+=pressed;
        skillsBegin.Text="技能练功新轮（NEW）";
        if(!Current())return;
        skillsBegin.TooltipText="仅显式开始新的Version2轮，不转换当前轮。需服务器核实两次教学和35二级等条件；已有Gas32仅按既有能力使用，本入口不发放技能。\n"+
            (p.CanBeginSkills?"服务器上次确认可申请，点击时仍复核。":"上次确认未允许："+OrdinaryPracticeReason(p.SkillCode));
        if(!Current())return;
        skillsBegin.Disabled=busy||!p.CanBeginSkills;
        if(!Current())return;
        Action skillsPressed=()=>
        {
            if(!Current()||_ordinaryPracticeBusy||skillsBegin.Disabled||!skillsBegin.IsVisibleInTree()||!p.CanBeginSkills)return;
            _ordinaryPracticeBusy=true;skillsBegin.Disabled=true;
            if(!Current())return;
            begin.Disabled=true;
            if(!Current())return;
            claim.Disabled=true;if(!Current())return;
            OrdinaryPracticeV2BeginRequested?.Invoke(state);
        };
        _ordinaryPracticeV2Pressed=skillsPressed;skillsBegin.Pressed+=skillsPressed;
        var grant=p.Grant;
        claim.Visible=grant is not null;
        if(!Current())return;
        claim.Text=grant?.Claimed==true?"进阶课程补助 · 已领取":$"领取一次性NEW补助（{grant?.Amount??0}游戏钱）";
        if(!Current())return;
        claim.TooltipText="进阶练功课程一次性NEW补助，不是原版奖励，不开放后续武功。需服务器核实35二级、两次教学、原十只兔子及完整技能练功轮；每次击杀仍零现金。\n"+
            (grant is null?"此快照未提供补助状态":grant.Claimed?"服务器已确认领取，不会重复发放":grant.CanClaim?"上次确认可申请；点击时仍由服务器复核":"上次确认不可申请（诊断："+grant.Code+"）")+
            "\n结果未知时等待只读状态核实，不自动重发领取。";
        if(!Current())return;
        claim.Disabled=busy||grant is null||grant.Claimed||!grant.CanClaim;
        if(!Current())return;
        Action claimPressed=()=>
        {
            if(!Current()||_ordinaryPracticeBusy||claim.Disabled||!claim.IsVisibleInTree()||grant is null||grant.Claimed||!grant.CanClaim)return;
            _ordinaryPracticeBusy=true;claim.Disabled=true;if(!Current())return;
            begin.Disabled=true;if(!Current())return;
            skillsBegin.Disabled=true;if(!Current())return;
            OrdinaryPracticeGrantRequested?.Invoke(state);
        };
        _ordinaryPracticeGrantPressed=claimPressed;claim.Pressed+=claimPressed;
        RefreshPracticeRepeatButton();
    }
}
