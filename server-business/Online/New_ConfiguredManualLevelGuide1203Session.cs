using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.ManualLevelGuide1203.Authority;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Actual source roster and authenticated Host context only; no client-supplied trusted records.
public sealed class NewConfiguredManualLevelGuide1203Session:INewConfiguredGuideSession
{
 private readonly object gate;private readonly Func<NewConfiguredWorldPosition> position;
 private readonly Func<NewConfiguredPopulationSnapshot> roster;private readonly NewConfiguredNpcSourceCatalog source;
 private readonly GuideSession authority;private readonly long connection;private bool faulted;private NewConfiguredWorldPosition lastPosition;
 public bool IsFaulted=>faulted;
 public NewConfiguredManualLevelGuide1203Session(object hostGate,NewConfiguredManualLevelWorldSave save,Func<NewConfiguredWorldPosition> position,Func<NewConfiguredPopulationSnapshot> roster,NewConfiguredNpcSourceCatalog source)
 {
  gate=hostGate;this.position=position;this.roster=roster;this.source=source;lastPosition=position();connection=save.ConnectionGeneration;string character=save.Aggregate.Read().CharacterId;
  authority=new(gate,save.Aggregate,save.OwnerLease??throw new InvalidOperationException("guide_owner_required"),()=>new(character,connection,true,true,1,NewConfiguredQuest1201Save.Stored(position())),Lookup,character,connection);
 }
 private TrustedGuideNpc? Lookup(uint id)
 {
  var p=position();var snapshot=roster();if(snapshot.MapEpoch!=p.MapEpoch||snapshot.ClientMapId!=p.ClientMapId)return null;
  var actor=snapshot.Entities.SingleOrDefault(e=>e.Entity.EntityId==id);if(actor is null)return null;var e=actor.Entity;source.RequireEntity(e);
  return new(e.EntityId,e.SourceId,e.PrototypeId,e.Role,e.SourceTable,e.SourceRecordSha256,e.ClientMapId,snapshot.MapEpoch,actor.Generation,actor.Alive);
 }
 public NewConfiguredGuide1203Reply Handle(ReadOnlySpan<byte> payload)
 {
  lock(gate)
  {
   if(faulted)return Failure(0,"host_session_closed",lastPosition);
   var beforePosition=position();lastPosition=beforePosition;long requestId=0;
   try
   {
   // Both codecs must agree; Shared remains free of authority/storage assembly references.
   bool shape=NewConfiguredGuide1203Protocol.TryDecode(payload,out var wire);requestId=wire?.RequestId??0;
   var beforeNpc=shape&&wire!.TargetEntityId!=0?Lookup(wire.TargetEntityId):null;
   var reply=authority.HandlePayload(payload);if(!shape&&reply.Accepted)throw new InvalidDataException("guide_codec_disagreement");
   if(reply.Code is "authority_uncertain" or "commit_uncertain" or "cancel_uncertain" or "session_closed")return Failure(reply.RequestId,reply.Code,beforePosition);
   var p=position();if(p!=beforePosition){return Failure(reply.RequestId,"world_changed_after_authority",beforePosition);}
   var v=reply.View;var prompt=reply.Prompt;var receipt=reply.Receipt;NewConfiguredGuide1203Npc? npc=null;
   if(reply.Accepted&&wire is not null&&wire.TargetEntityId!=0)
   {
    var actual=Lookup(wire.TargetEntityId);if(actual is null||actual!=beforeNpc||position()!=beforePosition){return Failure(reply.RequestId,"source_changed_after_authority",beforePosition);}
    npc=new(actual.EntityId,actual.SpawnId,actual.PrototypeId,actual.Generation,actual.MapId,actual.MapEpoch,actual.Role,actual.SourceTable,actual.BinarySpawnRowSha256,actual.Alive);
   }
   return Result(reply.Accepted,reply.Code,
    v is null?null:new(v.Phase.ToString(),v.QuestInstance,v.StoreRevision,v.AggregateSha256,v.TotalExperience,v.ExplorationEvent,v.SubmissionEvent),
    prompt is null?null:new(prompt.Token,prompt.Action.ToString(),prompt.TargetEntityId,prompt.Notice,prompt.ButtonText,prompt.ExpiresAfterMilliseconds,prompt.SourceTargetId,prompt.SourceTargetSha256,prompt.HashDomain,prompt.MapEpoch,prompt.WorldRevision,prompt.ConnectionGeneration),
    receipt is null?null:new(true,receipt.Action.ToString(),receipt.EventId,receipt.ExperienceDelta,receipt.StoreRevision,receipt.AggregateSha256,v?.TotalExperience??throw new InvalidDataException("guide_receipt_without_view")),npc);
   NewConfiguredGuide1203Reply Result(bool accepted,string code,NewConfiguredGuide1203View? view,NewConfiguredGuide1203Prompt? capability,NewConfiguredGuide1203Receipt? ack,NewConfiguredGuide1203Npc? target)=>new(1,reply.RequestId,accepted,code,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredGuide1203Protocol.SourceQuestRowSha256,p.ClientMapId,1,p.MapEpoch,p.Revision,connection,view,capability,ack,target);
   }
   catch
   {return Failure(requestId,"host_mapping_uncertain",beforePosition);}
  }
 }
 private NewConfiguredGuide1203Reply Failure(long id,string code,NewConfiguredWorldPosition p)
 {faulted=true;try{authority.Invalidate();}catch{/* Local scope is retired regardless of store cancellation outcome. */}return new(1,id,false,code,NewConfiguredGuide1203Protocol.Mode,NewConfiguredGuide1203Protocol.PolicyId,NewConfiguredGuide1203Protocol.SourceQuestRowSha256,p.ClientMapId,1,p.MapEpoch,p.Revision,connection,null,null,null,null);}
 public void Invalidate(){lock(gate){if(faulted)return;try{authority.Invalidate();}catch{faulted=true;}}}
 public void Dispose(){lock(gate){faulted=true;authority.Dispose();}}
}
