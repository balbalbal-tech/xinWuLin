namespace XinWuLin.GenericNewQuest;

// Trusted backend contract, never implemented from a wire DTO. The backend must
// have acknowledged a versioned zero-reward owner binding in its actual root.
public interface IReviewedGuideBoundResumeJournal : IQuestJournal, IGuideRootProofAuthority
{
 Aggregate ReadAcknowledgedOwnerBinding(string deploymentSha256, string policyVersion);
}
public sealed partial class QuestEngine
{
 public const string ReviewedGuideOwnerBindingVersion="NEW-reviewed-guide-owner-binding-v1";
 // Business revision is not consumed by reconnection. The separate binding is
 // already durable; this constructor imports neither pending evidence nor a command.
 public static QuestEngine RestoreReviewedGuideBinding(Deployment d,ITrustedWorld world,IConfirmedDeathReader deaths,IMonotonicClock clock,IReviewedGuideBoundResumeJournal journal)
 {
  ReviewedGuide1267Admission.Require(d);ArgumentNullException.ThrowIfNull(world);ArgumentNullException.ThrowIfNull(deaths);ArgumentNullException.ThrowIfNull(clock);ArgumentNullException.ThrowIfNull(journal);
  var state=journal.ReadAcknowledgedOwnerBinding(d.Sha256,ReviewedGuideOwnerBindingVersion);
  if(state is null||state.DeploymentSha256!=d.Sha256||state.Revision is <0 or >9||state.World is null||state.CharacterId!=state.World.CharacterId||state.Quests.IsDefault||state.Rewards.IsDefault||state.Deaths.IsDefault||!state.Deaths.IsEmpty||state.GuideVisits.IsDefault)throw new InvalidDataException("reviewed_binding_state_shape");
  RecoveryRules.World(state.World);var actual=world.Read();if(actual!=state.World)throw new InvalidDataException("reviewed_binding_current_world");
  long sequence=deaths.LatestSequence;if(sequence<0||state.Quests.Any(q=>q.AcceptedDeathFloor>sequence))throw new InvalidDataException("reviewed_binding_source_floor");
  return new QuestEngine(d,world,deaths,clock,journal,state){lastDeathSequence=sequence};
 }
}
