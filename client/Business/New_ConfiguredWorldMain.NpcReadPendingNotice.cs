using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    // NEW presentation only: this record does not own the request or prove a socket write.
    private sealed record NpcReadPendingNotice(NewConfiguredNpcReadRequest Request,int Generation,
        GameConnection Transport,int ReceiveGeneration,HeaderStatusLabel Label,object Write,string PreviousText);
    private NpcReadPendingNotice? npcReadPendingNotice;
    private const string NpcReadPendingText="NEW NPC：正在等待只读资料；正文保留上次确认内容";
    private const string NpcOpenPendingText="NEW NPC：正在等待服务端确认菜单；尚未取得本次菜单";
    private static string NpcPendingText(NewConfiguredNpcReadRequest request)=>request.MenuToken.Length==0?NpcOpenPendingText:NpcReadPendingText;

    private bool NpcReadPendingScope(NewConfiguredNpcReadRequest request,int own,GameConnection transport,int receiveGeneration)=>
        !gracefulExitStarted&&!exiting&&ready&&generation==own&&ReferenceEquals(connection,transport)&&
        transport.Connected&&transport.IsReceiveGeneration(receiveGeneration)&&
        position is{} p&&p.MapEpoch==request.MapEpoch&&p.ClientMapId==request.ClientMapId;
    private bool OwnsNpcReadPendingText(NpcReadPendingNotice notice)=>
        ReferenceEquals(status,notice.Label)&&GodotObject.IsInstanceValid(notice.Label)&&
        !notice.Label.IsQueuedForDeletion()&&notice.Label.OwnsWrite(notice.Write)&&notice.Label.Text==NpcPendingText(notice.Request);

    private void PresentNpcReadPending(NewConfiguredNpcReadRequest request,int own,GameConnection transport,int receiveGeneration)
    {
        if(!ReferenceEquals(npcClient.Pending,request)||!NpcReadPendingScope(request,own,transport,receiveGeneration)||
            status is not{} label||!GodotObject.IsInstanceValid(label)||label.IsQueuedForDeletion())return;
        var previous=npcReadPendingNotice;
        if(previous is not null&&ReferenceEquals(previous.Request,request)&&OwnsNpcReadPendingText(previous)&&
            NpcReadPendingScope(previous.Request,previous.Generation,previous.Transport,previous.ReceiveGeneration))return;
        string restore=label.Text;
        if(previous is not null&&OwnsNpcReadPendingText(previous))
            restore=NpcReadPendingScope(previous.Request,previous.Generation,previous.Transport,previous.ReceiveGeneration)?previous.PreviousText:"";
        // A reentrant read can begin while a prior setter is showing this provisional banner.
        // Never resurrect that banner as a finished request\'s fallback; ownership still uses the token.
        if(restore==NpcReadPendingText||restore==NpcOpenPendingText)restore="";
        // Retire only the old presentation record before a setter can reenter.
        npcReadPendingNotice=null;
        object write=label.WriteOwnedText(NpcPendingText(request));
        var notice=new NpcReadPendingNotice(request,own,transport,receiveGeneration,label,write,restore);
        if(ReferenceEquals(npcClient.Pending,request)&&NpcReadPendingScope(request,own,transport,receiveGeneration)&&OwnsNpcReadPendingText(notice))
            npcReadPendingNotice=notice;
        else FinishNpcReadPendingNotice(notice);
    }
    private void RefreshNpcReadPendingNotice()
    {
        var notice=npcReadPendingNotice;if(notice is null)return;
        if(ReferenceEquals(npcClient.Pending,notice.Request)&&
            NpcReadPendingScope(notice.Request,notice.Generation,notice.Transport,notice.ReceiveGeneration)&&OwnsNpcReadPendingText(notice))return;
        if(!ReferenceEquals(npcReadPendingNotice,notice))return;
        npcReadPendingNotice=null;
        FinishNpcReadPendingNotice(notice);
    }
    private void FinishNpcReadPendingNotice(NpcReadPendingNotice notice)
    {
        if(npcReadPendingNotice is not null||gracefulExitStarted||exiting||!OwnsNpcReadPendingText(notice))return;
        bool sameScope=NpcReadPendingScope(notice.Request,notice.Generation,notice.Transport,notice.ReceiveGeneration);
        if(npcClient.Pending is{} pending&&(!ReferenceEquals(pending,notice.Request)||sameScope))return;
        // Same-owner Close restores the pre-read line. Never restore a former owner's text.
        // No record/state writes follow this setter: a reentrant newer notice must survive.
        notice.Label.Text=sameScope?notice.PreviousText:"";
    }
}
