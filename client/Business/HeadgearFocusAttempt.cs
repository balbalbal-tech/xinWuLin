using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Durable operation identity is independent of transport request ids and of the
// current view's last operation. Unknown never permits replacing the command.
internal sealed class HeadgearFocusAttempt
{
    internal OrdinaryHeadgearFocusCommand? Command { get; private set; }
    private string account="";
    internal bool Unknown {get;private set;}
    internal bool Prepare(string owner,OrdinaryHeadgearFocusView state,bool equip)
    {
        if(Command is not null||string.IsNullOrEmpty(owner)||!Valid(state)||!state.Saved||state.Code!=""||
           !OrdinaryHeadgearFocusDefinitions.Known(state.Identity)||state.InstanceId<=0||state.InstanceGeneration<=0||state.Equipped==equip)return false;
        account=owner;Command=new(Guid.NewGuid().ToString("N"),state.CharacterId,state.Generation,state.ActorRevision,state.PlayerRevision,state.InstanceId,state.InstanceGeneration,equip,state.Identity!);
        Unknown=true;return true;
    }
    internal bool Owns(string owner,uint id,int generation)=>Command is{} c&&owner==account&&c.CharacterId==id&&c.Generation==generation;
    internal void Retire(){if(Command is not null)Unknown=true;}
    internal bool Settle(string owner,OrdinaryHeadgearFocusReply reply)
    {
        if(Command is not{} command||owner!=account||reply.Request!=command||!Valid(reply.State)||
            reply.State.CharacterId!=command.CharacterId||reply.State.Generation!=command.Generation||
            reply.Code is null||!Enum.IsDefined(reply.Outcome))return false;
        if(!reply.State.Saved||reply.Outcome==OrdinaryHeadgearFocusOutcome.OutcomeUnknown){Unknown=true;return false;}
        if(reply.Outcome==OrdinaryHeadgearFocusOutcome.Committed)
        {
            // Exact echoed immutable command + its acknowledged receipt settle an
            // old replay even when the current view now describes a later action.
            if(reply.Code!=""||!Hash(reply.AcknowledgedReceiptSha256))return false;
        }
        else if(reply.AcknowledgedReceiptSha256 is not null||reply.Code.Length==0)return false;
        Command=null;account="";Unknown=false;return true;
    }
    internal static bool Valid(OrdinaryHeadgearFocusView? x)=>x is not null&&x.CharacterId!=0&&x.Generation>0&&
        x.ActorRevision>0&&x.PlayerRevision>0&&x.Code is not null&&(x.Identity is null||OrdinaryHeadgearFocusDefinitions.Known(x.Identity))&&
        x.InstanceId>=0&&x.InstanceGeneration>=0&&(x.InstanceId==0)==(x.InstanceGeneration==0)&&
        (!x.Equipped||x.Identity is not null&&x.InstanceId>0)&&
        ((x.LastOperationId is null&&x.LastReceiptSha256 is null)||(Id(x.LastOperationId)&&Hash(x.LastReceiptSha256)));
    private static bool Id(string? x)=>x is{Length:32}&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Hash(string? x)=>x is{Length:64}&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
