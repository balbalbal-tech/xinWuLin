using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    public event Action? OrdinaryRestStartRequested,OrdinaryRestCancelRequested,OrdinaryRestRetryRequested,OrdinaryRestCraftRequested,OrdinaryRestCraftStopRequested;
    private PanelContainer? _restPanel;
    private Label? _restText;
    private Button? _restStart,_restCancel,_restRetry,_restCraft,_restCraftStop;
    private Label? _restCraftText;
    private void BindOrdinaryRestControls(SourcePrefabView owner)
    {
        var panel=new PanelContainer{Name="OrdinaryRestPanel",Position=new Vector2(650,110),CustomMinimumSize=new Vector2(300,0),Visible=false};
        var rows=new VBoxContainer();panel.AddChild(rows);owner.AddChild(panel);_restPanel=panel;
        _restText=new Label{Text="NEW 显式休息",AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new Vector2(290,0)};rows.AddChild(_restText);
        Button Add(string text,Action action)
        {
            var b=new Button{Text=text,Disabled=true,FocusMode=FocusModeEnum.All};rows.AddChild(b);
            b.Pressed+=()=>{if(CurrentCraftingPanel(owner)&&ReferenceEquals(_restPanel,panel)&&!b.Disabled&&b.IsVisibleInTree())action();};return b;
        }
        _restStart=Add("休息10秒 · 最多恢复20精力",()=>OrdinaryRestStartRequested?.Invoke());
        _restCancel=Add("取消当前休息 · 不恢复精力",()=>OrdinaryRestCancelRequested?.Invoke());
        _restRetry=Add("重试原休息请求",()=>OrdinaryRestRetryRequested?.Invoke());
        _restCraft=Add("休息完成后制作所选配方1件",()=>OrdinaryRestCraftRequested?.Invoke());
        _restCraftStop=Add("只撤销未发制作（不取消休息）",()=>OrdinaryRestCraftStopRequested?.Invoke());
        _restCraftText=new Label{AutowrapMode=TextServer.AutowrapMode.WordSmart,CustomMinimumSize=new Vector2(290,0)};rows.AddChild(_restCraftText);
    }
    public void ShowOrdinaryRest(OrdinaryRestState? state,bool fresh,bool busy,bool queue,bool blocked,bool retry)
    {
        if(_restPanel is null||!GodotObject.IsInstanceValid(_restPanel))return;
        _restPanel.Visible=OrdinaryCraftingOpen&&!_lifeSkillList&&(state is not null||blocked);
        _restStart!.Disabled=busy||blocked||queue||!fresh||state?.CanStart!=true;
        _restCancel!.Disabled=busy||blocked||queue||!fresh||state?.CanCancel!=true;
        _restRetry!.Disabled=busy||!retry;
        string status=blocked?"结果未确认：只可重试原请求，不会另开休息。":!fresh?"正在同步，资格待确认":state?.Pending is{} pending?
            $"正在休息 · 显示剩余{Math.Max(0,(pending.DueUnixMs-DateTimeOffset.UtcNow.ToUnixTimeMilliseconds())/1000d):0.0}秒\n完成以服务器保存回执为准":state?.CanStart==true?"可开始；行走、战斗或其他事务会中断":state?.StartCode??"当前角色无休息资格";
        string history=state?.LastReceipt is{} last?last.Status=="completed"?$"\n上次已确认恢复{last.Credit}精力":"\n上次已取消："+last.Code:"";
        _restText!.Text="NEW 显式休息 · 非原版恢复算法\n10秒最多恢复20，上限100\n"+status+history+"\n剩余次数："+(state?.RemainingAttempts.ToString()??"待确认");
    }
    public void ShowRestCraftIntent(bool canBegin,bool active,string status)
    {
        if(_restCraft is null||!GodotObject.IsInstanceValid(_restCraft))return;
        _restCraft.Disabled=!canBegin;_restCraftStop!.Disabled=!active;
        _restCraft.Text="休息完成后制作所选配方1件："+OrdinaryCraftingDefinitions.Recipe(OrdinaryCraftingRecipeId).Name;
        _restCraftText!.Text=status.Length==0?"NEW 显式两步意图；最终条件不满足即停止，不循环或批量。":"本地制作计划："+status;
    }
}
