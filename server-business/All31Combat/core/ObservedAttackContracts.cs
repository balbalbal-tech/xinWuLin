namespace XinWuLin.All31Combat;
// Server-local only. No new wire fields, serialized mutation fields or callable observer methods.
public sealed record ObservedAttackRequest(AttackIntent Intent,long PoseRevision);
public interface ICombatCommitContext { }
public interface IObservedAttackJournal:ICombatJournal
{
 JournalAcknowledgement CommitObserved(WorldCombatCore core,ObservedAttackRequest original,ObservedAttackRequest settlement,CombatMutation mutation,ICombatCommitContext context);
}
