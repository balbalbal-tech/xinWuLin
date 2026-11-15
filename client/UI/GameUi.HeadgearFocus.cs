using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    private long _headgearFocusUiEpoch;
    public void RetireHeadgearFocusUi()=>++_headgearFocusUiEpoch;
    public void ShowHeadgearFocus(OrdinaryHeadgearFocusView state,bool pending,Action refresh,Action change,string notice)
    {
        if(Page!="adventure"||WantedEnvelopeProbeOnly)return;
        long epoch=++_headgearFocusUiEpoch;
        var p=OpenRetainedPanel("LegacyQuestListForm","headgear-focus");
        p.SetVisible("$recommendQuest",false);p.SetVisible("$questInfo",true);p.SetVisible("$questRewardGrid?",false);
        p.SetText("$questName","NEW头饰位置16");
        p.SetText("$questDesc","仅本次出生明确选用的男性角色。原风雨巾元数据仍为位置0。\nNEW装备后的+5是攻击输入，仅普通训练与已开放的技能兔链；不是固定+5HP伤害。\n原资料外防12/内防4未接入玩家受击效果。不会自动开放技能或改变旧基础攻击。");
        p.SetText("$chequeReward",state.Equipped?"上次确认：已装备位置16":"上次确认：未装备位置16");
        p.SetText("$questStatus",notice+"\n"+state.Code);
        p.SetVisible("$giveUpBtn",true);p.SetText("$giveUpBtn",pending?"核对原装备操作":state.Equipped?"请求卸下":"请求装备");
        bool Current()=>epoch==_headgearFocusUiEpoch&&Page=="adventure"&&_section=="headgear-focus";
        if(p.Bind("$giveUpBtn",()=>{if(Current())change();},"HeadgearFocusExplicitChange") is{} b)
        {b.Disabled=!pending&&(!state.Saved||state.Code!=""||state.Identity is null||state.InstanceId==0);b.FocusMode=FocusModeEnum.All;}
        if(p.Bind("$questStatus",()=>{if(Current())refresh();},"HeadgearFocusExplicitRead") is{} read)
        {read.FocusMode=FocusModeEnum.All;read.TooltipText="读取当前状态，不取消未知操作。";}
        if(p.Object("$questInfo") is{} info)p.ReflowSourceTable(info);
        if(p.Object("$rightScrollView") is{} right)p.MakePanelScroll(right,"HeadgearFocusScroll",true);
    }
}
