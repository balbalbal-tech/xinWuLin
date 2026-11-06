using Godot;
using Jianxia2.Shared;
namespace Jianxia2.Client.UI;

public partial class GameUi
{
    internal event Action? MobileSelfSupportRequested;
    private MobileSelfSupportState? _mobileSelfSupport;
    private bool _mobileSelfSupportReady,_mobileSelfSupportPending;
    internal void ObserveMobileSelfSupport(MobileSelfSupportState? state,bool ready,bool pending)
    {
        bool changed=(_mobileSelfSupport is{Granted:true})!=(state is{Granted:true});
        _mobileSelfSupport=state;_mobileSelfSupportReady=ready;_mobileSelfSupportPending=pending;
        if(changed&&MobileTumoDemoOpen)RenderMobileBladeActionRows();
        RenderMobileSelfSupportDetails();
    }
    private void AddMobileSelfSupportRow(SourcePrefabView panel,Control template,Control grid,object owner,long epoch,int rowIndex,Vector2 cell)
    {
        if(_mobileSelfSupport is not{Granted:true})return;
        var row=panel.CloneSubtree(template,grid);row.Visible=true;
        row.Position=template.Position+new Vector2(0,rowIndex*cell.Y);_mobileBladeRows.Add((MobileSelfSupportContract.DisplaySkillId,row));
        TextIn(row,"$skillName","金钟罩 · NEW试用L1");
        SpriteIn(row,"$skillIcon",SourceIcons.Get("UI_Skill:jin_zhong_zhao"));
        foreach(var button in Tree(row).OfType<Button>())
        {
            button.Name="MobileSelfSupportCast11043";button.MouseFilter=MouseFilterEnum.Stop;button.FocusMode=FocusModeEnum.None;
            button.TooltipText="点击立即对自身施放，不需要选择怪物。"+MobileSelfSupportContract.Differences;
            button.Pressed+=()=>
            {
                if(TumoOwnerCurrent(owner,epoch)&&MobileTumoDemoOpen&&ReferenceEquals(panel,_mobileTumoPanel)&&
                    GodotObject.IsInstanceValid(row)&&row.IsVisibleInTree()&&!button.Disabled&&_mobileSelfSupportReady&&!_mobileSelfSupportPending)
                    MobileSelfSupportRequested?.Invoke();
            };
        }
        RenderMobileSelfSupportDetails();
    }
    private void RenderMobileSelfSupportDetails()
    {
        foreach(var(id,row)in _mobileBladeRows)
        {
            if(id!=MobileSelfSupportContract.DisplaySkillId||!GodotObject.IsInstanceValid(row))continue;
            string status=_mobileSelfSupportPending?"施放中":_mobileSelfSupportReady?"点击立即护体 · 1MP":_mobileSelfSupport?.Status switch
            {"capacity_exhausted"=>"本角色试用次数已满","cooldown"=>"冷却中","dead"=>"死亡不可用","weapon_required"=>"需要装备单刀","moving"=>"请先停步","mana_insufficient"=>"内力不足","busy"=>"动作处理中",_=>"等待服务器"};
            TextIn(row,"$skillInfo",status+(_mobileSelfSupport?.ActiveUntilMs>0?" · 防护生效":""));
            foreach(var button in Tree(row).OfType<Button>())
            {
                button.Disabled=!_mobileSelfSupportReady||_mobileSelfSupportPending;
                if(_mobileTumoPanel is { } panel)
                    RefreshMobileCombatLiveHudHint(button,"金钟罩 · NEW试用L1\n"+status+(_mobileSelfSupport?.ActiveUntilMs>0?" · 防护生效":"")+"\n满足当前条件时对自身施放，无需怪物目标。\n"+MobileSelfSupportContract.Differences,
                        presentationBlocked:()=>!MobileTumoDemoOpen||!ReferenceEquals(panel,_mobileTumoPanel),showWhenDisabled:true);
            }
        }
    }
}
