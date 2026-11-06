using System.Security.Cryptography;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldJournal;
using XinWuLin.NewCombatWorldProcess;

namespace XinWuLin.NewCombatWorldClient;

public sealed record ClientWorldBinding(string Policy,string Profile,Guid WorldId,uint MapId,long MapEpoch,Guid OwnerId,int OwnerLevel,Guid TargetId,int TargetLevel)
{
    public static ClientWorldBinding From(WorldSnapshot s)=>new(s.PolicyId,s.AttributeProfileId,s.WorldId,s.MapId,s.MapEpoch,s.Owner.Id,s.Owner.Level,s.Target.Id,s.Target.Level);
    public bool Matches(WorldSnapshot s)=>this==From(s);
}
public static class ClientCorrelation
{
    public static bool IntentValid(ClientWorldBinding binding,WorldSnapshot observed,WorldRequest request)=>binding.Matches(observed)&&
        observed.Revision>=0&&observed.Owner.CombatRevision>=0&&observed.OwnerMovementRevision>=1&&observed.TargetGeneration>=1&&observed.Target.CombatRevision>=0&&observed.TargetPoseRevision>=1&&
        request.RequestId!=Guid.Empty&&request.Protocol==WorldWire.Protocol&&request.Action is >=WorldAction.Attack and <=WorldAction.Respawn&&
        WorldWire.Request(observed,request.Action,request.RequestId)==request;
    public static bool Terminal(WorldReply reply)=>reply.Kind is WorldReplyKind.Committed or WorldReplyKind.Replay or WorldReplyKind.VerifiedRejected;
    public static bool ReplyMatches(ClientWorldBinding binding,WorldSnapshot observed,WorldRequest request,WorldReply reply)
    {
        if(!IntentValid(binding,observed,request)||reply.Protocol!=WorldWire.Protocol||reply.RequestId!=request.RequestId||
            string.IsNullOrEmpty(reply.Code)||reply.Code.Length>256||!Terminal(reply)||reply.Current is null||!binding.Matches(reply.Current))return false;
        if(reply.Kind==WorldReplyKind.VerifiedRejected)return reply.Receipt is null;
        if(reply.Receipt is not { } receipt||receipt.Command is not { } command||!binding.Matches(receipt.After)||
            receipt.After.Revision!=observed.Revision+1||reply.Current.Revision<receipt.After.Revision||
            receipt.BeforeStateHash!=Convert.ToHexString(SHA256.HashData(WorldWire.Encode(observed))).ToLowerInvariant())return false;
        WorldCommand? expected=Expected(request,observed,command.ServerTime);
        if(expected!=command)return false;
        if(request.Action==WorldAction.Attack)
            return receipt.AttackReceipt is { } attack&&attack.Intent==command.AttackIntent&&attack.Before==observed&&attack.After==receipt.After;
        return receipt.AttackReceipt is null;
    }
    private static WorldCommand? Expected(WorldRequest r,WorldSnapshot s,long time)
    {
        if(time<0||time<s.LastAcceptedTimeMilliseconds)return null;
        if(r.Action==WorldAction.Attack)
        {
            var intent=new WorldAttackIntent(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,r.TargetId,r.WorldRevision,r.OwnerCombatRevision,r.OwnerMovementRevision,r.TargetGeneration,r.TargetCombatRevision,r.TargetPoseRevision);
            return new(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,WorldOperation.Attack,r.WorldRevision,time,0,0,0,0,null,intent);
        }
        if(r.Action==WorldAction.Respawn)return new(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,WorldOperation.Respawn,r.WorldRevision,time,0,r.TargetGeneration,0,0,null,null);
        if(r.Action is WorldAction.Left or WorldAction.Right or WorldAction.Forward or WorldAction.Back)
        {
            if(s.LastAcceptedTimeMilliseconds>=0&&time-s.LastAcceptedTimeMilliseconds<WorldService.MovementIntervalMilliseconds)return null;
            var position=r.Action switch{WorldAction.Left=>s.OwnerPosition with{X=s.OwnerPosition.X-WorldService.Step},WorldAction.Right=>s.OwnerPosition with{X=s.OwnerPosition.X+WorldService.Step},
                WorldAction.Forward=>s.OwnerPosition with{Z=s.OwnerPosition.Z+WorldService.Step},_=>s.OwnerPosition with{Z=s.OwnerPosition.Z-WorldService.Step}};
            return new(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,WorldOperation.OwnerMovement,r.WorldRevision,time,r.OwnerMovementRevision,0,0,0,position,null);
        }
        return null;
    }
}
