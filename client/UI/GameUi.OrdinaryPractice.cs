using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    // NEW ordinary-owner practice, not the separate two-player replay screen.
    public event Action<NoviceHuntingState>? OrdinaryPracticeBeginRequested;
    private VBoxContainer? _ordinaryPracticeBox;
    private Label? _ordinaryPracticeText;
    private Button? _ordinaryPracticeBegin;
    private Action? _ordinaryPracticePressed;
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
        var box=_ordinaryPracticeBox;var button=_ordinaryPracticeBegin;var pressed=_ordinaryPracticePressed;
        _ordinaryPracticeBox=null;_ordinaryPracticeText=null;_ordinaryPracticeBegin=null;
        _ordinaryPracticePressed=null;_ordinaryPracticeShown=null;_ordinaryPracticeBusy=false;
        if(button is not null&&GodotObject.IsInstanceValid(button)&&pressed is not null)button.Pressed-=pressed;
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
            var text=Ui.Wrap("",15);text.Name="OrdinaryPracticeStatus";text.MaxLinesVisible=5;text.ClipText=true;
            var button=new Button{Name="OrdinaryPracticeBegin",Disabled=true};
            // Finish the detached subtree before publishing any partially built owner.
            box.AddChild(text);box.AddChild(button);
            Ui.Anchor(box,LayoutPreset.TopLeft,new Vector2(500,268),new Vector2(310,150));
            if(epoch!=_ordinaryPracticeUiEpoch||!ReferenceEquals(_ordinaryPracticeShown,state)||Page!="adventure"||
                !GodotObject.IsInstanceValid(regions)||regions.IsQueuedForDeletion())
            {box.QueueFree();return;}
            _ordinaryPracticeBox=box;_ordinaryPracticeText=text;_ordinaryPracticeBegin=button;
            regions.AddChild(box); // EnterTree/Ready may synchronously retire or replace this render.
            if(epoch!=_ordinaryPracticeUiEpoch||!ReferenceEquals(_ordinaryPracticeShown,state)||
                !ReferenceEquals(_ordinaryPracticeBox,box)||!GodotObject.IsInstanceValid(box)||box.IsQueuedForDeletion())return;
        }
        var panel=_ordinaryPracticeBox!;var label=_ordinaryPracticeText!;var begin=_ordinaryPracticeBegin!;
        bool Current()=>epoch==_ordinaryPracticeUiEpoch&&ReferenceEquals(_ordinaryPracticeShown,state)&&
            ReferenceEquals(_ordinaryPracticeBox,panel)&&Page=="adventure"&&
            GodotObject.IsInstanceValid(panel)&&!panel.IsQueuedForDeletion()&&
            GodotObject.IsInstanceValid(label)&&GodotObject.IsInstanceValid(begin);
        if(!Current())return;
        var p=state.Practice!;
        int alive=state.Targets.Count(t=>t.Hp>0);
        string round=p.Generation<=1?"尚未开始NEW练功":$"练功轮次 {p.Generation-1}";
        label.Text=$"NEW · 普通练功（仅基本击打）\n{round} · 当前存活 {alive}/{state.Targets.Count}\n本轮已确认击倒 {p.CompletedLives} · 规则每生命100经验\n"+
            (busy?"请求处理中":p.CanBegin?"服务器上次确认可开始；点击时仍会复核":$"上次确认未允许开始：{OrdinaryPracticeReason(p.Code)}")+"\n"+notice;
        if(!Current())return;
        label.TooltipText=label.Text;
        if(!Current())return;
        begin.Text=p.Generation<=1?"显式开始练功":"显式开始下一轮";
        if(!Current())return;
        begin.TooltipText="NEW练功不赠现金、等级或技能；经验以服务器实际保存为准（有上限）。\n35升级路线提示（仅适用于当前支持35教学的男性体型1角色）：\n建议先完成273后的两次免费教学；到10～12级先完成入派/283，再练至15。\n较晚教学仍受保存容量限制。这是路线建议，不保证当前可教学、入派或升级；不改变开轮资格。";
        if(!Current())return;
        begin.Disabled=busy||!p.CanBegin;
        if(!Current())return;
        Action pressed=()=>
        {
            if(!Current()||_ordinaryPracticeBusy||begin.Disabled||!begin.IsVisibleInTree()||!state.Practice!.CanBegin)return;
            // Fence duplicate presses before calling a controller that may synchronously retire this UI.
            _ordinaryPracticeBusy=true;begin.Disabled=true;
            if(!Current())return;
            OrdinaryPracticeBeginRequested?.Invoke(state);
        };
        _ordinaryPracticePressed=pressed;begin.Pressed+=pressed;
    }
}
