using System.Text;

namespace Jianxia2.BusinessHost;

// NEW read-only display. This is neither a learned-skill ledger nor cast authority.
// Only the Host adapter may obtain production facts from the real validated Store.
internal enum MobilePracticeEvidence { Unavailable, UnsupportedProfile, Verified }
internal enum MobilePractice39Session { Unknown, NotGranted, NotNegotiated, Blocked, ExistingChecksRequired }
internal readonly record struct MobilePracticeAvailabilityOwner(uint Character, int Generation,
    long SelectionEpoch, long ActorRevision, long PlayerRevision, long MetricRevision);

internal sealed class MobilePracticeAvailabilityView
{
    internal const string Version = "NEW-real-owner-skill-availability-v1";
    internal const string Marker = "\n" + Version + ":\n";
    internal const int MaximumProvenanceCharacters = 4096;
    internal const int MaximumSummaryCharacters = 768;
    internal const int MaximumSummaryUtf8Bytes = 2048;
    internal MobilePracticeEvidence Evidence { get; }
    internal MobilePracticeAvailabilityOwner? Owner { get; }
    internal int? Persistent39Level { get; }
    internal MobilePractice39Session Session39 { get; }
    internal int? Persistent42Level => Evidence == MobilePracticeEvidence.Verified ? 0 : null;
    internal bool Learning42Supported => false;
    internal bool Casting42Supported => false;

    private MobilePracticeAvailabilityView(MobilePracticeEvidence evidence,
        MobilePracticeAvailabilityOwner? owner, int? level, MobilePractice39Session session)
        => (Evidence, Owner, Persistent39Level, Session39) = (evidence, owner, level, session);

    internal static MobilePracticeAvailabilityView Unavailable() =>
        new(MobilePracticeEvidence.Unavailable, null, null, MobilePractice39Session.Unknown);
    internal static MobilePracticeAvailabilityView Unsupported() =>
        new(MobilePracticeEvidence.UnsupportedProfile, null, null, MobilePractice39Session.Unknown);

    // An explicit pure boundary for tests. A supplied bool is not Store validation.
    // Production reaches this only after RequireOwner + ValidateSkill in the adapter.
    internal static MobilePracticeAvailabilityView FromValidatedFacts(MobilePracticeAvailabilityOwner owner,
        bool has39Receipt, bool peerAndHostSupport39, bool currentStateAllowsExistingChecks)
    {
        if (owner.Character == 0 || owner.Generation <= 0 || owner.SelectionEpoch <= 0 ||
            owner.ActorRevision < 0 || owner.PlayerRevision < 0 || owner.MetricRevision < 0)
            throw new ArgumentException("mobile_practice_availability_owner");
        var session = !has39Receipt ? MobilePractice39Session.NotGranted :
            !peerAndHostSupport39 ? MobilePractice39Session.NotNegotiated :
            !currentStateAllowsExistingChecks ? MobilePractice39Session.Blocked :
            MobilePractice39Session.ExistingChecksRequired;
        return new(MobilePracticeEvidence.Verified, owner, has39Receipt ? 1 : 0, session);
    }

    internal string Summary()
    {
        if (Evidence == MobilePracticeEvidence.Unavailable)
            return "当前连接或保存状态未确认，暂不能核对39/42学习记录；不据此判为未学。";
        if (Evidence == MobilePracticeEvidence.UnsupportedProfile)
            return "当前角色不属于本投影支持的2级、Route0练习档案；不据此推断39/42的全局持有情况。";
        string learned = Persistent39Level == 1 ?
            "文殊出云腿39：已保存NEW练习1级学习收据。" : "文殊出云腿39：当前练习档案尚无学习收据。";
        string session = Session39 switch
        {
            MobilePractice39Session.NotGranted => "当前会话：未获得本档案的39施放资格。",
            MobilePractice39Session.NotNegotiated => "当前会话：未开放或未协商39，本次不可使用；已学记录仍保留。",
            MobilePractice39Session.Blocked => "当前会话：39已协商，但当前生命、移动、保存或施放状态不允许继续；已学记录仍保留。",
            _ => "当前会话：39已协商；这不是即时施放许可，仍须通过原目标、资源、冷却和服务器检查。"
        };
        return learned + "\n" + session +
            "\n无影脚42：当前练习档案未授予，学习与施放领域均未接入。39练习1级、角色2级/Route0不能代替原42的39至少6级、少林路线4与48级等条件。";
    }

    internal string AppendToProvenance(string legacy)
    {
        ArgumentNullException.ThrowIfNull(legacy);
        string summary = Summary();
        // Preserve the old text exactly. Do not truncate, duplicate, or change a
        // packet limit to make room; omission never changes authority fields.
        if (legacy.Contains(Marker, StringComparison.Ordinal) || summary.Length > MaximumSummaryCharacters ||
            Encoding.UTF8.GetByteCount(summary) > MaximumSummaryUtf8Bytes ||
            legacy.Length > MaximumProvenanceCharacters - Marker.Length - summary.Length)
            return legacy;
        return legacy + Marker + summary;
    }
}
