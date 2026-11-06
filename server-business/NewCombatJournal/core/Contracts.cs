using System.Runtime.CompilerServices;
using XinWuLin.NewCombatArena;

[assembly: InternalsVisibleTo("Tests")]

namespace XinWuLin.NewCombatJournal;

public sealed record JournalDefinition(Guid ScenarioId, Guid FirstId, int FirstLevel,
    Guid SecondId, int SecondLevel, uint InitialSeed, int ReceiptLimit = 1024);
public enum JournalOutcome { Rejected, LockUnavailable, Committed, Replay, OutcomeUnknown }
public sealed record JournalOpenResult(bool Accepted, string Code, JournalStore? Store, ArenaSnapshot? Snapshot);
public sealed record JournalReadResult(bool Accepted, string Code, ArenaSnapshot? Snapshot);
public sealed record JournalReceiptReadResult(bool Accepted, string Code, AttackReceipt? Receipt, ArenaSnapshot? Snapshot);
public sealed record JournalAttackResult(JournalOutcome Outcome, string Code, AttackReceipt? Receipt, ArenaSnapshot? Snapshot)
{ public bool Accepted => Outcome is JournalOutcome.Committed or JournalOutcome.Replay; }

internal sealed record Manifest(int Schema, string Format, string DependencyFingerprint,
    JournalDefinition Definition, string InitialStateHash);
internal sealed record Payload(long Revision, string PreviousFileHash, string BeforeStateHash,
    AttackCommand Command, AttackReceipt Receipt, ArenaSnapshot After);
internal sealed record Envelope(int Schema, string PayloadHash, Payload Payload);
internal sealed class JournalFailure(string code) : Exception(code)
{ public string Code { get; } = code; }

// Test-only friend hooks. Null in ordinary use; no hook or executable content is read from a journal.
internal static class JournalTestHooks
{
    internal static Action<string>? AfterStageFlushed = null;
    internal static Action<string>? AfterPublished = null;
}
