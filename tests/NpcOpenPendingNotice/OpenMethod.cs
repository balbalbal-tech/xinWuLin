namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    private void OpenNpc(uint id)
    {
        if(!PlayerHealthAllowsAction||!ready||position is null||npcSource is null||travelSent||commandRevision is not null)return;
        var state=roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc&&x.Alive);if(state is null)return;
        CloseNpc();pendingPortal=null;queuedMove=null;
        var npcOpenTransport=connection;int npcOpenOwner=generation,npcOpenReceiveGeneration=npcOpenTransport.CaptureReceiveLease().Generation;
        var npcOpenRequest=npcClient.Open(position,state);
        var npcOpenSend=npcOpenTransport.SendAsync(NewConfiguredNpcReadProtocol.Open,npcOpenRequest);
        status.Text=defaultGenericNegotiated?"NEW 默认同根配置任务：菜单只打开服务端核验；1201/1202/1203保留原独立权威，资格/能力/奖励均以服务端为准":SourceTalkFamilyEnabled?"NEW来源对白任务族：核验真实NPC/角色/范围；既有1201/1202/1203独立核验保留，其余未知任务仍只读":options?.All31CombatEnabled==true&&position.ClientMapId!=1?"本图NPC来源只读；任务1201/1202/1203仅在源地图1执行":options?.GuideEnabled==true?"NEW NPC：1201/1202/1203独立核验；1203仅NEW地点替代，未恢复原陪同/战斗剧情":options?.CombatEnabled==true?"NEW NPC：1201/1202为独立服务端核验入口，其余来源菜单只读":options?.QuestPolicy is null?"NEW NPC：正在核验来源身份与距离；只读资料，不接取/完成任务":"NEW NPC：正在核验来源身份与距离；仅任务1201可进入独立NEW核验界面，其余任务/功能只读";
        if(!npcOpenSend.IsFaulted&&!npcOpenSend.IsCanceled)PresentNpcReadPending(npcOpenRequest,npcOpenOwner,npcOpenTransport,npcOpenReceiveGeneration);
    }
}
