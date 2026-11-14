using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// One unresolved ordinary-root mutation. Retiring a panel/connection is not a
// cancellation. A new transport may retry only this exact immutable request.
internal sealed class OrdinaryRestMutationAttempt
{
    internal string Account {get;private set;}="";
    internal uint Character {get;private set;}
    internal ushort Opcode {get;private set;}
    internal OrdinaryCraftingCommand? Request {get;private set;}
    internal bool Blocked=>Request is not null;
    internal bool SameOwner(string account,uint character,int generation)=>Blocked&&Account==account&&Character==character&&Request!.Generation==generation;
    internal bool Begin(string account,uint character,ushort opcode,OrdinaryCraftingCommand request)
    {
        if(Blocked||account.Length==0||character==0||request.Generation<1||
            !(opcode==OrdinaryRestOp.Start&&request is OrdinaryRestStartRequest||opcode==OrdinaryRestOp.Cancel&&request is OrdinaryRestCancelRequest))return false;
        Account=account;Character=character;Opcode=opcode;Request=request;return true;
    }
    internal bool Settle(OrdinaryCraftingReply reply,string account,uint character,int generation)
    {
        if(!SameOwner(account,character,generation)||reply.RequestId!=Request!.RequestId||reply.RequestOpcode!=Opcode||!reply.Saved)return false;
        // Only a typed, exact saved acceptance resolves an attempt. For known
        // pre-proposal denials, Start checks receipt replay before these gates;
        // Cancel checks exact prior cancel before rest_cancel_stale.
        bool denied=!reply.Accepted&&(Opcode==OrdinaryRestOp.Start&&reply.Code is
            ("rest_not_enabled" or "rest_history_or_pending" or "rest_history_revision" or "rest_history_clock" or "rest_revision" or "rest_unavailable")||
            Opcode==OrdinaryRestOp.Cancel&&reply.Code=="rest_cancel_stale");
        if(!reply.Accepted&&!denied)return false;
        if(reply.Accepted&&reply.State?.Rest is null)return false;
        if(reply.Accepted)
        {
            var state=reply.State!;
            if(state.CharacterId!=Character||state.Generation!=generation||!OrdinaryCraftingDefinitions.KnownPolicy(state))return false;
            bool confirmed=Opcode==OrdinaryRestOp.Start?
                state.Rest!.Pending?.RequestId==Request.RequestId||state.Rest.LastReceipt?.RequestId==Request.RequestId:
                state.Rest!.LastReceipt?.CancelRequestId==Request.RequestId;
            if(!confirmed)return false;
        }
        Request=null;Account="";Character=0;Opcode=0;return true;
    }
}
