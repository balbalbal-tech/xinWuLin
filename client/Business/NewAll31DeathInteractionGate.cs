namespace Jianxia2.Client.All31SourceMotionCandidate;

// Pure guard for preserving an ALREADY RECEIPT-OWNED death through ordinary
// input cancellation. Never starts playback, admits HP or changes combat state.
public static class NewAll31DeathInteractionGate
{
 public static bool ShouldPreserve(uint prototype,uint model,MotionScope? current,uint entity,long generation,DeathPlaybackOwner? owner,ulong actorId,ulong playerId,bool serverDead,bool liveVerifiedBody,bool clipOwned)
 =>prototype==1183&&model==4058&&current is not null&&owner is not null&&
   current.ConnectionGeneration>0&&current.MapId>0&&current.RuntimeMapId>0&&current.MapEpoch>0&&current.InstanceId?.Length==32&&current.InstanceId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f')&&
   owner.Scope==current&&owner.EntityId==entity&&entity>0&&generation>0&&owner.Generation==generation&&
   owner.LifeId==$"{current.InstanceId}:{entity}:{generation}"&&owner.ActorInstanceId==actorId&&actorId!=0&&
   owner.AnimationPlayerInstanceId==playerId&&playerId!=0&&owner.Ordinal>0&&
   (owner.ImportedClipPath=="death"||owner.ImportedClipPath?.EndsWith("/death",StringComparison.Ordinal)==true)&&serverDead&&liveVerifiedBody&&clipOwned;
}
