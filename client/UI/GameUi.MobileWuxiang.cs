using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Action? MobileWuxiangRequested;
    private MobileWuxiangState? _mobileWuxiang;
    private bool _mobileWuxiangReady,_mobileWuxiangPending;
    internal void ObserveMobileWuxiang(MobileWuxiangState? state,bool ready,bool pending)
    {
        bool changed=(_mobileWuxiang is{Granted:true})!=(state is{Granted:true});
        _mobileWuxiang=state;_mobileWuxiangReady=ready;_mobileWuxiangPending=pending;
        if(changed&&MobileTumoDemoOpen)RenderMobileBladeActionRows();
        RenderMobileWuxiangDetails();
    }
    private void AddMobileWuxiangRow(SourcePrefabView panel,Control template,Control grid,object owner,long epoch,int rowIndex,Vector2 cell)
    {
        if(_mobileWuxiang is not{Granted:true})return;
        var row=panel.CloneSubtree(template,grid);row.Visible=true;
        row.Position=template.Position+new Vector2(0,rowIndex*cell.Y);_mobileBladeRows.Add((MobileWuxiangContract.UnitySpellId,row));
        TextIn(row,"$skillName","无相神功 · NEW试用L1");
        SpriteIn(row,"$skillIcon",SourceIcons.Get("UI_Skill:wu_xiang_shen_gong"));
        foreach(var button in Tree(row).OfType<Button>())
        {
            button.Name="MobileWuxiangCast11057";button.MouseFilter=MouseFilterEnum.Stop;button.FocusMode=FocusModeEnum.None;
            button.TooltipText="点击立即对自身施放，不需要选择怪物。"+MobileWuxiangContract.Differences;
            button.Pressed+=()=>
            {
                if(TumoOwnerCurrent(owner,epoch)&&MobileTumoDemoOpen&&ReferenceEquals(panel,_mobileTumoPanel)&&
                    GodotObject.IsInstanceValid(row)&&row.IsVisibleInTree()&&!button.Disabled&&_mobileWuxiangReady&&!_mobileWuxiangPending)
                    MobileWuxiangRequested?.Invoke();
            };
        }
        RenderMobileWuxiangDetails();
    }
    private void RenderMobileWuxiangDetails()
    {
        foreach(var(id,row)in _mobileBladeRows)
        {
            if(id!=MobileWuxiangContract.UnitySpellId||!GodotObject.IsInstanceValid(row))continue;
            string status=_mobileWuxiangPending?"施放中":_mobileWuxiangReady?"点击立即护体 · 100MP":_mobileWuxiang?.Status switch
            {"source_unavailable"=>"当前角色源投影不可用","capacity_exhausted"=>"本角色试用次数已满","cooldown"=>"冷却中","dead"=>"死亡不可用","weapon_required"=>"需要装备锡杖","moving"=>"请先停步","mana_insufficient"=>"内力不足","busy"=>"动作处理中",_=>"等待服务器"};
            TextIn(row,"$skillInfo",status+(_mobileWuxiang?.ActiveUntilMs>0?" · 余量"+_mobileWuxiang.RemainingPool:""));
            foreach(var button in Tree(row).OfType<Button>())
            {
                button.Disabled=!_mobileWuxiangReady||_mobileWuxiangPending;
                if(_mobileTumoPanel is { } panel)
                    RefreshMobileCombatLiveHudHint(button,"无相神功 · NEW试用L1\n"+status+(_mobileWuxiang?.ActiveUntilMs>0?" · 余量"+_mobileWuxiang.RemainingPool:"")+"\n满足当前条件时对自身施放，无需怪物目标。\n"+MobileWuxiangContract.Differences,
                        presentationBlocked:()=>!MobileTumoDemoOpen||!ReferenceEquals(panel,_mobileTumoPanel),showWhenDisabled:true);
            }
        }
    }
}
