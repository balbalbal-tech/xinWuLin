using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    // NEW wording for the rebuilt protocol. These are observations of the
    // existing cast gates, not a second permission system or server prediction.
    private string OrdinaryCombatCastFeedback(int skill,ActiveSkillState? state,ActiveSkillTarget? target,long remaining,bool canCast)
    {
        if(OrdinaryCombatDeathBlocked||state is {Hp:<=0})return OrdinaryCombatDeathFeedback();
        if(!_connection.Connected||!_authenticated)return "连接未就绪，等待服务器重新同步";
        if(_ordinarySkillRecovery is {} recovery&&OrdinarySkillRecoveryCurrent(recovery))return OrdinarySkillRecoveryNotice;
        if(!OrdinaryCombatOwner||!_activeSkillOpen||!_ordinaryActiveSkill)return "等待当前角色战斗状态同步";
        if(_travelReconnectRunning)return "连接恢复中，等待服务器重新同步";
        if(TravelGeometrySuppressed)return "切换场景中，等待服务器确认";
        if(PathConnectionFaulted)return "移动连接尚未恢复，等待重新同步";
        if(_adventureMovement?.GsMap!=100)return "当前地图尚未开放普通武功";
        if(!AdventureGameplayReady)return "等待场景与移动状态同步";
        if(_adventureMovement is {Moving:true}||_pendingAdventureMovement is not null)return "请先停止行走并等待位置确认";
        if(_adventureMovement is not {Saved:true}||!HasOrdinaryCombatOwnership)return "等待当前角色与位置的服务器状态同步";
        if(_pendingActiveSkill is not null)return "等待服务器确认…";
        if(state is null)return "正在同步服务器战斗状态";
        if(!state.Saved)return "等待保存确认";
        if(!OrdinaryActiveSkillCurrent(state))return "等待当前角色与位置的服务器状态同步";
        if(!OrdinaryCombatEnvelope.Learned(_ordinaryCombatState,skill)||!ActiveSkillEnvelope.Owns(state,skill))
            return "等待"+ActiveSkillEnvelope.SkillName(skill)+"服务器授权同步";
        if(state.PendingCastId.Length>0)return "服务器已接受施放，请等待施放结束";
        if(target is null)return "当前目标已失效，请重新选中目标";
        if(target.Lifecycle=="dead")return target.RabbitTarget is not null?"小白兔已击倒 · 点击倒地小白兔查看拾取":"目标已击倒 · 无练习掉落";
        if(target.Lifecycle=="despawned")return "目标已离场，请重新选中目标";
        if(target.Lifecycle!="alive")return "当前目标不可用，请重新选中目标";
        if(!_activeSkillCooldown.HasSnapshot)return "等待服务器冷却状态同步";
        if(remaining>0)return $"武功共用冷却中 · 剩余 {Math.Ceiling(remaining/100d)/10:0.0}秒";
        if(state.Gas is null)return "等待服务器怒气状态同步";
        if(state.Gas<1)return "练习怒气不足 · 服务器当前怒气为0";
        if(!_ordinaryTargetSelected)return state.RabbitTargets.Count>0?"点击练习目标或小白兔选中":"请点击练习目标选中";
        if(_ui.ModalOpen)return "请先关闭当前窗口，再施放武功";
        if(_pendingNoviceHunting is not null||_pendingStarterStory is not null)return "等待当前交互的服务器确认";
        if(!_adventure.IsReady||!_adventure.ActiveSkillReady)return "原动作未就绪："+_adventure.ActiveSkillDiagnostic;
        // Do not invent a concrete cause for an unclassified disabled gate.
        if(!canCast)return "暂不可施放，等待当前状态同步";
        return target.RabbitTarget is not null?"已选中小白兔 · 点击技能栏施放，仍由服务器确认":"已选中练习目标 · 点击技能栏施放，仍由服务器确认";
    }
    private string OrdinaryCombatDeathFeedback()
    {
        if(LethalOwner&&(LethalUnknownHere||LethalControlUnknownHere))
            return "死亡训练结果尚未确认，请在死亡训练面板按提示核对；不会自动重试复苏";
        if(LethalOwner&&_cachedBusinessState?.Adventure is {Hp:<=0}&&_lethalState is {Saved:true,Status:"dead"} death&&LethalStateOwner(death))
            return _lethalPending is not null?"等待死亡训练请求确认，请勿重复操作":
                "NEW死亡训练已确认倒地；请在死亡训练面板显式复苏。复苏仅恢复到1点生命，不重置武功施放次数";
        return "角色已倒地，等待服务器确认恢复";
    }
}
