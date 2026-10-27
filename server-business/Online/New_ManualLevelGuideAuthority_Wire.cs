using System.Buffers.Binary;
using XinWuLin.All31ManualLevel.Persistence;
namespace XinWuLin.ManualLevelGuide1203.Authority;
public enum GuideOperation:byte { Read=0,Open=1,Confirm=2,Cancel=3 }
public sealed record GuideRequest(long RequestId,long MapEpoch,long WorldRevision,GuideOperation Operation,GuideAction Action,uint TargetEntityId,Guid Token);
public sealed record GuideView(GuideQuestPhase Phase,Guid QuestInstance,long StoreRevision,string AggregateSha256,long TotalExperience,Guid? ExplorationEvent,Guid? SubmissionEvent);
public sealed record GuidePrompt(Guid Token,GuideAction Action,uint TargetEntityId,string Notice,string ButtonText,int ExpiresAfterMilliseconds,uint SourceTargetId,string SourceTargetSha256,string HashDomain,long MapEpoch,long WorldRevision,long ConnectionGeneration);
public sealed record GuideCommitReceipt(GuideAction Action,Guid EventId,long ExperienceDelta,long StoreRevision,string AggregateSha256);
public sealed record GuideReply(long RequestId,bool Accepted,string Code,GuideView? View,GuidePrompt? Prompt,GuideCommitReceipt? Receipt=null);
public static class GuideWire
{
    // Independent proposed NEW range, never originalGS363. Root reserves/registers in the next Host.
    public const ushort ActionOpcode=63022,ReplyOpcode=63023,StateOpcode=63024;
    public const int PayloadBytes=46;
    public static byte[] Encode(GuideRequest r)
    {
        if(!Shape(r))throw new ArgumentException("guide_wire_shape");
        var b=new byte[PayloadBytes];BinaryPrimitives.WriteInt64LittleEndian(b,r.RequestId);BinaryPrimitives.WriteInt64LittleEndian(b.AsSpan(8),r.MapEpoch);BinaryPrimitives.WriteInt64LittleEndian(b.AsSpan(16),r.WorldRevision);
        b[24]=(byte)r.Operation;b[25]=(byte)r.Action;BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(26),r.TargetEntityId);r.Token.TryWriteBytes(b.AsSpan(30));return b;
    }
    public static bool TryDecode(ReadOnlySpan<byte> b,out GuideRequest? r)
    {
        r=null;if(b.Length!=PayloadBytes)return false;
        var v=new GuideRequest(BinaryPrimitives.ReadInt64LittleEndian(b),BinaryPrimitives.ReadInt64LittleEndian(b[8..]),BinaryPrimitives.ReadInt64LittleEndian(b[16..]),(GuideOperation)b[24],(GuideAction)b[25],BinaryPrimitives.ReadUInt32LittleEndian(b[26..]),new Guid(b[30..46]));
        if(!Shape(v))return false;r=v;return true;
    }
    public static bool Shape(GuideRequest? r)
    {
        if(r is null||r.RequestId<1||r.MapEpoch<1||r.WorldRevision<1||!Enum.IsDefined(r.Operation)||!Enum.IsDefined(r.Action))return false;
        if(r.Operation is GuideOperation.Read or GuideOperation.Cancel)return r.Action==GuideAction.Accept&&r.TargetEntityId==0&&r.Token==Guid.Empty;
        if(r.TargetEntityId!=(r.Action==GuideAction.Accept?100013420u:r.Action==GuideAction.Submit?100013548u:0u))return false;
        return r.Operation==GuideOperation.Confirm?r.Token!=Guid.Empty:r.Token==Guid.Empty;
    }
}
