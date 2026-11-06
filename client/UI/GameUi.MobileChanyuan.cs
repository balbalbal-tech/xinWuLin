using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;
public partial class GameUi
{
    internal event Action? MobileChanyuanLearningRequested;
    private MobileChanyuanLearningState? _mobileChanyuan;
    private bool _mobileChanyuanReady,_mobileChanyuanPending;
    internal void ObserveMobileChanyuan(MobileChanyuanLearningState? state,bool ready,bool pending)
    {
        bool changed=(_mobileChanyuan is null)!=(state is null);
        _mobileChanyuan=state;_mobileChanyuanReady=ready;_mobileChanyuanPending=pending;
        if(changed&&MobileTumoDemoOpen)RenderMobileBladeActionRows();
        RenderMobileChanyuanDetails();
    }
    private void AddMobileChanyuanRow(SourcePrefabView panel,Control template,Control grid,object owner,long epoch,int rowIndex,Vector2 cell)
    {
        if(_mobileChanyuan is null)return;
        var row=panel.CloneSubtree(template,grid);row.Visible=true;
        row.Position=template.Position+new Vector2(0,rowIndex*cell.Y);_mobileBladeRows.Add((MobileChanyuanContract.UnitySpellId,row));
        TextIn(row,"$skillName","少林禅圆功 · NEW回气L1");
        SpriteIn(row,"$skillIcon",SourceIcons.Get("UI_Skill:shao_lin_chan_yuan_gong"));
        foreach(var button in Tree(row).OfType<Button>())
        {
            button.Name="MobileChanyuanLearn11051";button.MouseFilter=MouseFilterEnum.Stop;button.FocusMode=FocusModeEnum.None;
            button.TooltipText="NEW试用：装备锡杖，靠近野叟（游戏指引）后明确学习；活着连续静止10秒额外恢复40MP，不超过当前上限。移动、转向、施法、受击、物品、装备、死亡、切图或重连重置窗口。仅追击或敌方受控而没有上述事件时，仍可站定回气。不是原打坐动作，也未恢复原心法其他属性。";
            button.Pressed+=()=>
            {
                if(TumoOwnerCurrent(owner,epoch)&&MobileTumoDemoOpen&&ReferenceEquals(panel,_mobileTumoPanel)&&
                    GodotObject.IsInstanceValid(row)&&row.IsVisibleInTree()&&!button.Disabled&&_mobileChanyuanReady&&!_mobileChanyuanPending)
                    MobileChanyuanLearningRequested?.Invoke();
            };
        }
        RenderMobileChanyuanDetails();
    }
    private void RenderMobileChanyuanDetails()
    {
        foreach(var(id,row)in _mobileBladeRows)
        {
            if(id!=MobileChanyuanContract.UnitySpellId||!GodotObject.IsInstanceValid(row))continue;
            string status=_mobileChanyuanPending?"学习请求处理中":_mobileChanyuan?.Status switch
            {
                "capacity"=>"试用存档容量已满 · 本次不再重试", "weapon_required"=>"需要装备锡杖", "dead"=>"死亡不回气", "busy"=>"动作处理中 · 重新计时",
                "full"=>"内力已满 · 不积存回气", "moving"=>"移动中 · 重新计时", "collecting"=>"静止回气 "+(_mobileChanyuan.CollectedMs/1000)+"/10秒",
                "recovered"=>"已恢复内力 · 开始下一窗口", "unlearned"=>_mobileChanyuan.CanLearn?"再次点击确认学习 · 免费NEW试用":"靠近野叟（游戏指引）并装备锡杖后点击学习",
                "interrupted" or "learned"=>"已学习 · 连续静止10秒回气",_=>"等待服务器回气状态"
            };
            TextIn(row,"$skillInfo",status);
            foreach(var button in Tree(row).OfType<Button>())
            {
                button.Disabled=!_mobileChanyuanReady||_mobileChanyuanPending||_mobileChanyuan?.Learned==true;
                if(_mobileTumoPanel is { } panel)
                    RefreshMobileCombatLiveHudHint(button,"少林禅圆功 · NEW回气L1\n"+status+"\n仅满足当前条件时可确认学习；不会自动学习。\n"+"NEW试用：装备锡杖，靠近野叟（游戏指引）后明确学习；活着连续静止10秒额外恢复40MP，不超过当前上限。移动、转向、施法、受击、物品、装备、死亡、切图或重连重置窗口。仅追击或敌方受控而没有上述事件时，仍可站定回气。不是原打坐动作，也未恢复原心法其他属性。",
                        presentationBlocked:()=>!MobileTumoDemoOpen||!ReferenceEquals(panel,_mobileTumoPanel),showWhenDisabled:true);
            }
        }
    }
}
