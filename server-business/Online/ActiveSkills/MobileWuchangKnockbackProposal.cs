using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// NEW proposal gate for a future Wuchang 28 target displacement commit.
// GS evidence identifies damage_knockback Z=1 but does not establish units,
// direction, target movement, replay, or persistence semantics. This proposal
// therefore uses an explicit temporary 0.5m push-away rule and never mutates a
// runtime target by itself.
internal static class MobileWuchangKnockbackProposal
{
    internal const string PolicyId = MobileWuchangKnockbackProfileContract.PolicyId;
    internal const int MapId = 8;
    internal const uint TargetUid = 28732;
    internal const int SourceSkillId = 28;
    internal const int PrimaryImpactOrdinal = 1;
    internal const double DistanceMetres = MobileWuchangKnockbackProfileContract.DistanceMetres;

    internal readonly record struct Point(double X, double Z);
    internal sealed record TargetPose(int MapId, uint Uid, long Generation, long Session,
        long Revision, Point Position, bool Moving);
    internal sealed record CommittedHit(string OperationId, int SourceSkillId, int ImpactOrdinal,
        bool Committed, bool Cancelled, int Damage, long HpAfter);
    internal sealed record CommittedCast(string OperationId,int SourceSkillId,CommittedHit Primary,CommittedHit Child);
    internal sealed record Proposal(string PolicyId, string OperationId, int MapId, uint TargetUid,
        long Generation, long Session, long ExpectedRevision, Point Before, Point Destination);

    internal static bool TryPlan(CommittedHit hit, TargetPose target, Point caster,
        Func<Point, bool> contains, Func<Point, Point, bool> containsSegment, out Proposal? proposal)
    {
        ArgumentNullException.ThrowIfNull(hit);
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(contains);
        ArgumentNullException.ThrowIfNull(containsSegment);
        proposal = null;
        if (string.IsNullOrWhiteSpace(hit.OperationId) || hit.SourceSkillId != SourceSkillId ||
            hit.ImpactOrdinal != PrimaryImpactOrdinal || !hit.Committed || hit.Cancelled ||
            hit.Damage <= 0 || hit.HpAfter <= 0 || target.MapId != MapId || target.Uid != TargetUid ||
            target.Generation < 1 || target.Session < 1 || target.Revision < 1 || target.Moving ||
            !Finite(target.Position) || !Finite(caster) || !contains(target.Position)) return false;

        double dx = target.Position.X - caster.X, dz = target.Position.Z - caster.Z;
        double length = Math.Sqrt(dx * dx + dz * dz);
        if (!double.IsFinite(length) || length <= 1e-9) return false;
        var destination = new Point(target.Position.X + dx / length * DistanceMetres,
            target.Position.Z + dz / length * DistanceMetres);
        if (!Finite(destination) || !contains(destination) || !containsSegment(target.Position, destination)) return false;

        proposal = new(PolicyId, hit.OperationId, target.MapId, target.Uid, target.Generation,
            target.Session, target.Revision, target.Position, destination);
        return true;
    }

    internal static bool TryPlanFinal(CommittedCast cast,TargetPose target,Point caster,
        Func<Point,bool> contains,Func<Point,Point,bool> containsSegment,out Proposal? proposal)
    {
        ArgumentNullException.ThrowIfNull(cast);
        proposal=null;
        if(cast.SourceSkillId!=SourceSkillId||cast.OperationId!=cast.Primary.OperationId||
            cast.OperationId!=cast.Child.OperationId||cast.Primary.SourceSkillId!=28||cast.Primary.ImpactOrdinal!=1||
            cast.Child.SourceSkillId!=1910||cast.Child.ImpactOrdinal!=2)return false;
        var eligible=new CommittedHit(cast.OperationId,SourceSkillId,PrimaryImpactOrdinal,
            cast.Primary.Committed&&cast.Child.Committed,cast.Primary.Cancelled||cast.Child.Cancelled,
            cast.Primary.Damage,cast.Child.HpAfter);
        if(!TryPlan(eligible,target,caster,contains,containsSegment,out var planned)||planned is null)return false;
        if(cast.Child.Damage<=0||cast.Child.HpAfter<=0)return false;
        proposal=planned;return true;
    }

    // A queued movement may only use the proposal against the exact target pose
    // that was planned. Caller owns durable operation/replay bookkeeping.
    internal static bool MatchesCurrent(Proposal proposal, TargetPose current, bool cancelled) =>
        !cancelled && proposal.PolicyId == PolicyId && !string.IsNullOrWhiteSpace(proposal.OperationId) &&
        proposal.MapId == current.MapId && proposal.TargetUid == current.Uid &&
        proposal.Generation == current.Generation && proposal.Session == current.Session &&
        proposal.ExpectedRevision == current.Revision && proposal.Before == current.Position && !current.Moving &&
        Finite(proposal.Destination);

    private static bool Finite(Point p) => double.IsFinite(p.X) && double.IsFinite(p.Z);
}
