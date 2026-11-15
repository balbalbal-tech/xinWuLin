using Jianxia2.Client.Networking;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
    // NEW bound on the first acknowledgement, not on completing the walk.
    private sealed record MoveAckTicket(GameConnection Transport,int Owner,int Receive,long Epoch,long Revision,long Sent);
    private sealed record MoveAckRetirement(GameConnection Transport,int Owner,int Receive);
    private MoveAckTicket? moveAckTicket;
    private MoveAckRetirement? moveAckRetirement;
    private bool MoveAckCleanupCurrent(MoveAckRetirement? own)=>own is null||
        ReferenceEquals(own,moveAckRetirement)&&ReferenceEquals(own.Transport,connection)&&own.Owner==generation&&own.Transport.IsReceiveGeneration(own.Receive)&&
        !exiting&&!gracefulExitStarted&&IsInsideTree()&&!IsQueuedForDeletion();
    private void ObserveConfiguredMoveAck(NewConfiguredWorldPosition next)
    {
        if(moveAckTicket is{} pending&&(next.MapEpoch!=pending.Epoch||next.Revision>pending.Revision))moveAckTicket=null;
    }
    private bool TickConfiguredMoveAck()
    {
        if(moveAckTicket is not{} pending)return true;
        if(gracefulExitStarted||exiting||pending.Owner!=generation||!ReferenceEquals(pending.Transport,connection)||
            !pending.Transport.IsReceiveGeneration(pending.Receive)||!pending.Transport.Connected||
            position is null||position.MapEpoch!=pending.Epoch||commandEpoch!=pending.Epoch||commandRevision!=pending.Revision)
        {moveAckTicket=null;return true;}
        long now=System.Environment.TickCount64;
        if(now<pending.Sent||now-pending.Sent<10000)return true;
        // Fence this owner before disconnect or any local UI retirement callback.
        moveAckTicket=null;ready=false;connecting=false;
        var own=new MoveAckRetirement(pending.Transport,++generation,unchecked(pending.Receive+1));moveAckRetirement=own;
        try
        {
            pending.Transport.Disconnect(false);
            if(MoveAckCleanupCurrent(own))Fail("行走首次确认超时，结果未知；请手动重新连接核对。未请求停止或重试，不能推断服务端未执行。",own);
        }
        finally{if(ReferenceEquals(moveAckRetirement,own))moveAckRetirement=null;}
        return false; // Never continue this old frame after retirement.
    }
}
