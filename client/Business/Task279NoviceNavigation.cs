using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// NEW navigation convenience only. No drop prediction, pickup, attack or quest mutation.
internal static class Task279NoviceNavigation
{
 internal static TaskJournalPracticeNavigationResult Resolve(StarterStoryState story,int taskId,
  AdventureWorldState? world,AdventureMovementState? movement,NoviceHuntingState? hunting)
 {
  var matches=story.Tasks.Where(t=>t.TaskId==taskId).ToArray();
  var task=matches.Length==1?matches[0]:null;
  if(task is null||!TaskJournalModel.UsesNoviceTargets(task))return new("not_novice_objective",null);
  if(story.CharacterId==0||story.Generation<=0||story.Revision<=0||world is not{Saved:true,GsMap:100,ClientMap:10025}||movement is not{Saved:true,Moving:false,GsMap:100,ClientMap:10025,Code:""}||
   world.CharacterId!=story.CharacterId||world.CharacterGeneration!=story.Generation||world.Self.CharacterId!=story.CharacterId||world.Self.CharacterGeneration!=story.Generation||world.Self.Revision!=story.Revision||world.Self.Hp<=0||
   movement.CharacterId!=story.CharacterId||movement.CharacterGeneration!=story.Generation||movement.PositionRevision!=story.Revision||!movement.Position.IsFinite||
   world.PolicyId!=AdventureEnvelope.MovementPolicy||world.PolicyVersion!=1||world.NavigationSha256!=AdventureEnvelope.NavigationHash||
   movement.PolicyId!=world.PolicyId||movement.PolicyVersion!=world.PolicyVersion||movement.NavigationSha256!=world.NavigationSha256||movement.Session.Length!=32||!movement.Session.All(Uri.IsHexDigit)||
   world.Movement is not{Saved:true,Moving:false,Code:""} observed||observed.CharacterId!=movement.CharacterId||observed.CharacterGeneration!=movement.CharacterGeneration||observed.Session!=movement.Session||observed.PositionRevision!=movement.PositionRevision||observed.LastSequence!=movement.LastSequence||observed.Position!=movement.Position||observed.GsMap!=movement.GsMap||observed.ClientMap!=movement.ClientMap)
   return new("world_snapshot_stale",null);
  if(hunting is null||!NoviceHuntingEnvelope.StateValid(hunting)||!hunting.Adopted||!hunting.QuestAccepted||hunting.QuestCompleted||
   hunting.CharacterId!=story.CharacterId||hunting.CharacterGeneration!=story.Generation||hunting.MovementSession!=movement.Session||hunting.PositionRevision!=movement.PositionRevision||hunting.Revision!=story.Revision||
   hunting.Practice is{Generation:>1}||hunting.Targets.Any(t=>t.Generation!=1||t.PracticeTarget is not null))
   return new("novice_snapshot_stale",null);
  if(story.NoviceHunting is not{Adopted:true} objective||objective.PolicyId!=hunting.PolicyId||objective.SourceCatalogSha256!=hunting.SourceCatalogSha256)
   return new("objective_snapshot_stale",null);
  // A confirmed uncollected tail is useful first; otherwise approach a live rabbit.
  // No live target is claimed to drop a tail, and arrival performs no further action.
  var target=hunting.Targets.Where(t=>!t.PickedUp&&(t.LootAvailable||t.Hp>0)&&t.GsMap==movement.GsMap&&t.ClientMap==movement.ClientMap&&t.Position.IsFinite)
   .OrderBy(t=>t.LootAvailable?0:1).ThenBy(t=>DistanceSquared(movement.Position,t.Position)).ThenBy(t=>t.TargetId).FirstOrDefault();
  return target is null?new("no_confirmed_novice_target",null):new("",new(target.TargetId,target.Generation,target.Name+(target.LootAvailable?"（上次确认可拾取兔尾）":"（上次确认存活）"),target.Position));
 }
 private static double DistanceSquared(Vec3 a,Vec3 b)
 {double x=(double)a.X-b.X,y=(double)a.Y-b.Y,z=(double)a.Z-b.Z;return x*x+y*y+z*z;}
}
