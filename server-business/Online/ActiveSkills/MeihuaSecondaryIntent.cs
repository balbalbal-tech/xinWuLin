using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Pure candidate, not an authority, resource owner, journal or timer. The future
// whole-store adapter must construct these fields from the actual accepted cast
// and independently validated primary trace inside its existing owner fence.
internal enum MeihuaSecondaryOutcome { Hit=1, Miss=2 }
internal enum MeihuaSecondaryCommitPhase { CommittingFirstPrimary=1, BeforePrimary=2, Cancelled=3, ScopeRetired=4, ColdPending=5 }
internal sealed record MeihuaSecondaryAcceptance(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicyHash,
    [property:JsonRequired] string DefinitionId,[property:JsonRequired] string ConfigurationDigest,
    [property:JsonRequired] uint Character,[property:JsonRequired] int CharacterGeneration,
    [property:JsonRequired] long CastSequence,[property:JsonRequired] string OperationId,[property:JsonRequired] string RequestHash,
    [property:JsonRequired] uint CastSerial,[property:JsonRequired] string MovementSession,
    [property:JsonRequired] uint TargetUid,[property:JsonRequired] string TargetEpoch,[property:JsonRequired] long TargetCreation,
    [property:JsonRequired] string WorldPolicy,[property:JsonRequired] string WorldHash,
    [property:JsonRequired] string FullAcceptedSnapshotDigest,
    [property:JsonRequired] long AcceptedPlayerRevisionBefore,[property:JsonRequired] long AcceptedMs);
internal sealed record MeihuaSecondaryPrimary(
    [property:JsonRequired] string AcceptanceDigest,[property:JsonRequired] int RootOrdinal,
    [property:JsonRequired] int SourceSkillId,[property:JsonRequired] int DisplaySkillId,
    [property:JsonRequired] string FullValidatedImpactDigest,[property:JsonRequired] MeihuaSecondaryOutcome Outcome,
    [property:JsonRequired] long HpBefore,[property:JsonRequired] long Damage,[property:JsonRequired] long HpAfter,
    [property:JsonRequired] long PlayerRevisionBefore,[property:JsonRequired] long TargetRevisionBefore,[property:JsonRequired] long ResolvedMs);
internal sealed record MeihuaSecondaryWholeCommitFence(
    uint Character,int CharacterGeneration,long CastSequence,string OperationId,uint CastSerial,string MovementSession,uint TargetUid,string TargetEpoch,long TargetCreation,
    long PlayerRevisionBefore,long TargetRevisionBefore,MeihuaSecondaryCommitPhase Phase,bool CasterAlive,bool TargetAliveBeforePrimary,bool TargetIsNpc);
internal sealed record MeihuaSecondaryIntent(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] string PolicyHash,
    [property:JsonRequired] int RootSourceSkillId,[property:JsonRequired] int NextSourceSkillId,
    [property:JsonRequired] string RootSourceSha256,[property:JsonRequired] string NextSourceSha256,
    [property:JsonRequired] int RequestedGain,[property:JsonRequired] MeihuaSecondaryAcceptance Accepted,
    [property:JsonRequired] MeihuaSecondaryPrimary Primary,[property:JsonRequired] string IntentDigest);
internal sealed record MeihuaSecondaryProposal(MeihuaSecondaryIntent Intent,bool IsReplay)
{
    internal bool IsExecutable=>false;
    internal bool RequiresNewResourcePolicy=>true;
    internal bool RequiresSameWholeTransition=>true;
    internal bool RequestsNewOwnerEvent=>!IsReplay;
}

internal static class MeihuaSecondaryIntentPolicy
{
    internal const string PolicyId="NEW-meihua2374-2377-first-primary-intent-v1";
    // Candidate only, NOT present in any ordinary catalogue or legacy lookup.
    internal const string CandidateDefinitionId="gs2374-mobile11063-l1-aggregated-primary-v2";
    internal const string LegacyPrimaryDefinitionId="gs2374-mobile11063-l1-root-primary-v1";
    internal const string RootSha256="e0e64d5ba1be85f44ba79ea52117463f7908ff67c89220e27291c7eae90d2ad7";
    internal const string NextSha256="6c72342c320816f05b0710e9266ac26d46933e3716d5cb949a06203eca7a0972";
    internal const int SourceNextWaitRaw=3,RequestedGain=1;
    internal const string NextImmediateVector="imme_agggas_point,0,0,0,0,0,0,0,0,0,1,0,0,0,100,100";
    internal const string CanonicalRules=
        "source2374-next2377-rawWait3-unconverted;next-Type2-UseAR0-imme_agggas_point-Z1;"+
        "NEW-intent-only-first-primary-ordinal1-hit-or-legal-miss-plus1-no-extra-RNG;"+
        "NEW-same-whole-transition-as-parent-HP-journal-not-original-next-delay-or-Unity-Recovery678;"+
        "future-new-definition-and-owner-policy-required;legacy-primary-v1-never-retroactive;"+
        "bind-character-generation-cast-sequence-operation-request-serial-movement-original-case;"+
        "bind-targetUID-epoch-creation-int64-world-full-accepted-snapshot-and-impact-digests;"+
        "accepted-player-revision-before-primary-before-whole-commit;positive-live-target-before-hit-lethal-after-allowed;"+
        "pre-hit-cancel-scope-death-cold-pending-no-new-event;post-hit-cancel-no-retroactive-removal;"+
        "exact-replay-before-current-live-fences-no-new-event;conflicting-replay-reject;"+
        "no-resource-balance-cap-initial-refill-owner-enum-storage-packets-clocks-timer-HP-or-RNG-mutation;"+
        "structural-intent-only-never-proof-of-a-committed-parent";
    internal static readonly string PolicyHash=Digest(PolicyId+"|"+CanonicalRules+"|"+RootSha256+"|"+NextSha256);
    internal static string AcceptanceDigest(MeihuaSecondaryAcceptance a)
    {ValidateAcceptance(a);return Digest(JsonSerializer.Serialize(a));}
    internal static MeihuaSecondaryProposal Propose(MeihuaSecondaryAcceptance a,MeihuaSecondaryPrimary p,
        MeihuaSecondaryWholeCommitFence live,MeihuaSecondaryIntent? prior=null)
    {
        ValidateAcceptance(a);ValidatePrimary(a,p);
        var intent=new MeihuaSecondaryIntent(1,PolicyId,PolicyHash,2374,2377,RootSha256,NextSha256,1,a,p,IntentDigest(a,p));
        if(prior is not null)
        {
            ValidateIntent(prior);
            if(prior!=intent)throw new InvalidOperationException("meihua_secondary_replay_conflict");
            return new(prior,true); // Historical equality does not schedule or grant.
        }
        ArgumentNullException.ThrowIfNull(live);
        if(live.Phase!=MeihuaSecondaryCommitPhase.CommittingFirstPrimary)
            throw new InvalidOperationException("meihua_secondary_no_current_primary_transition");
        if(!live.CasterAlive||!live.TargetAliveBeforePrimary||!live.TargetIsNpc)
            throw new InvalidOperationException("meihua_secondary_parent_not_live_before_commit");
        if(live.Character!=a.Character||live.CharacterGeneration!=a.CharacterGeneration||
           live.CastSequence!=a.CastSequence||live.OperationId!=a.OperationId||live.CastSerial!=a.CastSerial||
           live.MovementSession!=a.MovementSession||live.TargetUid!=a.TargetUid||live.TargetEpoch!=a.TargetEpoch||
           live.TargetCreation!=a.TargetCreation||live.PlayerRevisionBefore!=p.PlayerRevisionBefore||live.TargetRevisionBefore!=p.TargetRevisionBefore)
            throw new InvalidOperationException("meihua_secondary_whole_commit_fence");
        return new(intent,false);
    }
    internal static void ValidateIntent(MeihuaSecondaryIntent i)
    {
        ArgumentNullException.ThrowIfNull(i);ValidateAcceptance(i.Accepted);ValidatePrimary(i.Accepted,i.Primary);
        if(i.Version!=1||i.PolicyId!=PolicyId||i.PolicyHash!=PolicyHash||i.RootSourceSkillId!=2374||
           i.NextSourceSkillId!=2377||i.RootSourceSha256!=RootSha256||i.NextSourceSha256!=NextSha256||
           i.RequestedGain!=1||i.IntentDigest!=IntentDigest(i.Accepted,i.Primary))
            throw new InvalidDataException("meihua_secondary_intent_shape");
    }
    private static void ValidateAcceptance(MeihuaSecondaryAcceptance a)
    {
        ArgumentNullException.ThrowIfNull(a);
        if(a.DefinitionId==LegacyPrimaryDefinitionId)throw new InvalidDataException("meihua_secondary_legacy_definition_forbidden");
        if(a.Version!=1||a.PolicyId!=PolicyId||a.PolicyHash!=PolicyHash||a.DefinitionId!=CandidateDefinitionId||
           !Hex(a.ConfigurationDigest,64)||a.Character==0||a.CharacterGeneration<1||a.CastSequence<1||
           !Hex(a.OperationId,64)||!Hex(a.RequestHash,64)||a.CastSerial==0||!Hex(a.MovementSession,32)||
           a.TargetUid==0||!Hex(a.TargetEpoch,32)||a.TargetCreation<1||
           string.IsNullOrWhiteSpace(a.WorldPolicy)||a.WorldPolicy.Length>256||!Hex(a.WorldHash,64)||
           !Hex(a.FullAcceptedSnapshotDigest,64)||a.AcceptedPlayerRevisionBefore is <1 or long.MaxValue||a.AcceptedMs<0)
            throw new InvalidDataException("meihua_secondary_acceptance_shape");
    }
    private static void ValidatePrimary(MeihuaSecondaryAcceptance a,MeihuaSecondaryPrimary p)
    {
        ArgumentNullException.ThrowIfNull(p);
        if(p.AcceptanceDigest!=AcceptanceDigest(a)||p.RootOrdinal!=1||p.SourceSkillId!=2374||p.DisplaySkillId!=11063||
           !Hex(p.FullValidatedImpactDigest,64)||p.Outcome is not(MeihuaSecondaryOutcome.Hit or MeihuaSecondaryOutcome.Miss)||
           p.HpBefore<1||p.Damage<0||p.Damage>p.HpBefore||p.HpAfter!=p.HpBefore-p.Damage||
           p.Outcome==MeihuaSecondaryOutcome.Miss&&p.Damage!=0||
           p.TargetRevisionBefore<0||p.TargetRevisionBefore==long.MaxValue||p.PlayerRevisionBefore<=a.AcceptedPlayerRevisionBefore||p.PlayerRevisionBefore==long.MaxValue||p.ResolvedMs<a.AcceptedMs)
            throw new InvalidDataException("meihua_secondary_primary_shape");
    }
    private static string IntentDigest(MeihuaSecondaryAcceptance a,MeihuaSecondaryPrimary p)=>
        Digest(PolicyId+"|"+PolicyHash+"|"+RootSha256+"|"+NextSha256+"|"+JsonSerializer.Serialize(a)+"|"+JsonSerializer.Serialize(p));
    private static bool Hex(string? s,int count)=>s is not null&&s.Length==count&&s.All(char.IsAsciiHexDigit);
    private static string Digest(string value)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value))).ToLowerInvariant();
    internal static void ValidateSource(string meihuaResourceRoot,string nativeSkillsPath)
    {
        Require(Path.Combine(meihuaResourceRoot,"2374.lua"),1386,RootSha256);
        Require(Path.Combine(meihuaResourceRoot,"2377.lua"),1018,NextSha256);
        Require(nativeSkillsPath,470245,"6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5");
    }
    private static void Require(string path,int size,string hash)
    {var bytes=File.ReadAllBytes(path);if(bytes.Length!=size||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=hash)throw new InvalidDataException("meihua_secondary_source_hash");}
}
