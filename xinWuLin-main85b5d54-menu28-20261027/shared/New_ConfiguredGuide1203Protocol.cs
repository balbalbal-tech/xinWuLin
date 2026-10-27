using System.Buffers.Binary;
namespace Jianxia2.Shared.ConfiguredWorld;
// Independent NEW test replacement, not recovered original escort/combat/GS363.
public static class NewConfiguredGuide1203Protocol
{
 public const string Mode="NEW-worlddb-quest1203-explicit-guide2-test-v1",ModeOption="--configured-world-guide";
 public const string PolicyId="NEW-quest1203-guide2-explicit-confirm-v1",SourceQuestRowSha256="eccd59896f8d0f3474ef558a38d2135609a0ce6507d53b1d3c0a08ee26efe5e0";
 public const ushort Action=63022,Reply=63023,ReservedState=63024;public const int RequestBytes=46;
 public static byte[] Encode(NewConfiguredGuide1203Request r)
 {
  if(!Shape(r))throw new InvalidDataException("guide1203_request_shape");var b=new byte[46];BinaryPrimitives.WriteInt64LittleEndian(b,r.RequestId);BinaryPrimitives.WriteInt64LittleEndian(b.AsSpan(8),r.MapEpoch);BinaryPrimitives.WriteInt64LittleEndian(b.AsSpan(16),r.WorldRevision);b[24]=(byte)r.Operation;b[25]=(byte)r.Action;BinaryPrimitives.WriteUInt32LittleEndian(b.AsSpan(26),r.TargetEntityId);r.Token.TryWriteBytes(b.AsSpan(30));return b;
 }
 public static bool TryDecode(ReadOnlySpan<byte> b,out NewConfiguredGuide1203Request? request)
 {
  request=null;if(b.Length!=46)return false;var r=new NewConfiguredGuide1203Request(BinaryPrimitives.ReadInt64LittleEndian(b),BinaryPrimitives.ReadInt64LittleEndian(b[8..]),BinaryPrimitives.ReadInt64LittleEndian(b[16..]),(NewConfiguredGuideOperation)b[24],(NewConfiguredGuideAction)b[25],BinaryPrimitives.ReadUInt32LittleEndian(b[26..]),new Guid(b[30..46]));if(!Shape(r))return false;request=r;return true;
 }
 public static bool Shape(NewConfiguredGuide1203Request? r)
 {
  if(r is null||r.RequestId<1||r.MapEpoch<1||r.WorldRevision<1||!Enum.IsDefined(r.Operation)||!Enum.IsDefined(r.Action))return false;
  if(r.Operation is NewConfiguredGuideOperation.Read or NewConfiguredGuideOperation.Cancel)return r.Action==NewConfiguredGuideAction.Accept&&r.TargetEntityId==0&&r.Token==Guid.Empty;
  if(r.TargetEntityId!=(r.Action==NewConfiguredGuideAction.Accept?100013420u:r.Action==NewConfiguredGuideAction.Submit?100013548u:0u))return false;
  return r.Operation==NewConfiguredGuideOperation.Confirm?r.Token!=Guid.Empty:r.Token==Guid.Empty;
 }
}
public enum NewConfiguredGuideOperation:byte{Read=0,Open=1,Confirm=2,Cancel=3}
public enum NewConfiguredGuideAction:byte{Accept=0,Explore=1,Submit=2}
public sealed record NewConfiguredGuide1203Request(long RequestId,long MapEpoch,long WorldRevision,NewConfiguredGuideOperation Operation,NewConfiguredGuideAction Action,uint TargetEntityId,Guid Token);
public sealed record NewConfiguredGuide1203View(string Phase,Guid QuestInstance,long StoreRevision,string AggregateSha256,long TotalExperience,Guid? ExplorationEvent,Guid? SubmissionEvent);
public sealed record NewConfiguredGuide1203Prompt(Guid Token,string Action,uint TargetEntityId,string Notice,string ButtonText,int ExpiresAfterMilliseconds,uint SourceTargetId,string SourceTargetSha256,string HashDomain,long MapEpoch,long WorldRevision,long ServerConnectionGeneration);
public sealed record NewConfiguredGuide1203Npc(uint EntityId,uint SpawnId,uint PrototypeId,long Generation,uint MapId,long MapEpoch,string Role,string SourceTable,string SourceRecordSha256,bool Alive);
public sealed record NewConfiguredGuide1203Receipt(bool PersistenceAcknowledged,string Action,Guid EventId,long ExperienceDelta,long StoreRevision,string AggregateSha256,long TotalExperienceAfter);
public sealed record NewConfiguredGuide1203Reply(int Version,long RequestId,bool Accepted,string Code,string Mode,string PolicyId,string SourceQuestRowSha256,uint MapId,uint MapType,long MapEpoch,long WorldRevision,long ServerConnectionGeneration,NewConfiguredGuide1203View? View,NewConfiguredGuide1203Prompt? Prompt,NewConfiguredGuide1203Receipt? Receipt,NewConfiguredGuide1203Npc? SourceNpc);
