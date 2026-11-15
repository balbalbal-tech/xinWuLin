using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    public event Action<OrdinaryQuest294State>? Quest295Requested;
    private long _quest294UiEpoch;
    public void RetireQuest294Ui()=>++_quest294UiEpoch;
    public void ShowQuest294(OrdinaryQuest294State state,bool unknown,Action refresh,Action commit,string notice)
    {
        if(Page!="adventure"||WantedEnvelopeProbeOnly)return;
        long epoch=++_quest294UiEpoch;
        var p=OpenRetainedPanel("LegacyQuestListForm","quest294");
        p.SetVisible("$recommendQuest",false);p.SetVisible("$questInfo",true);p.SetVisible("$questRewardGrid?",false);
        p.SetText("$questName","少林派入门任务294");
        p.SetText("$questDesc","前置：已持久完成293。玄明接取，伙工头交付。\n接取与交付各需3格空位和50剩余负重。\n接取按原表Tv3360增加1；完成请求经验20。\nNEW：仅明确选择293政策的新角色，且服务端启用294；原人物来源与少林接触位置绑定。不会自动行走或接取。");
        p.SetText("$chequeReward",state.CompletionSha256 is not null?"已记录完成回执；不会再次发放奖励。":"来源奖励：经验20（以服务端实际回执为准）。");
        p.SetText("$questStatus",notice+"\n"+(state.CompletionSha256 is not null?"上次确认已完成":state.AcceptanceSha256 is not null?"上次确认已接取；请到伙工头附近交付":"上次确认未接取；请到玄明附近接取"));
        p.SetVisible("$giveUpBtn",true);
        p.SetText("$giveUpBtn",unknown?"核对原操作（不创建新请求）":state.AcceptanceSha256 is null?"请求接取294":"请求交付294");
        bool Current()=>epoch==_quest294UiEpoch&&Page=="adventure"&&_section=="quest294";
        if(p.Bind("$giveUpBtn",()=>{if(Current())commit();},"Quest294ExplicitCommit") is { } button)
        {button.Disabled=!unknown&&(!state.Saved||state.Identity is null||state.Completion293Sha256 is null||state.CompletionSha256 is not null);button.FocusMode=FocusModeEnum.All;}
        if(p.Bind("$questStatus",()=>{if(Current())refresh();},"Quest294ExplicitRefresh") is { } read)
        {read.FocusMode=FocusModeEnum.All;read.TooltipText="显式读取当前记录；不会取消未知操作或触发任务。";}
        if(state.CompletionSha256 is not null&&!unknown)
        {
            p.SetText("$giveUpBtn","读取后继295记录");
            if(p.Bind("$giveUpBtn",()=>{if(Current())Quest295Requested?.Invoke(state);},"Quest295ReadSuccessor") is { } next)
            {next.Disabled=!state.Saved;next.FocusMode=FocusModeEnum.All;}
        }
        if(p.Object("$questInfo") is { } info)p.ReflowSourceTable(info);
        if(p.Object("$rightScrollView") is { } right)p.MakePanelScroll(right,"Quest294DetailsScroll",true);
    }
}
