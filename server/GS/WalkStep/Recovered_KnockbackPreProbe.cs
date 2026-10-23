using Jianxia2.Server.GS.MovementProbe;

namespace Jianxia2.Server.GS.WalkStep;

/// <summary>Supplied source values, not live actor authority or a world snapshot receipt.
/// Mode is the state9 caller's literal zero. Flags138 is recorded but not consulted before
/// the probe; its occupancy meaning belongs to the unimplemented commit tail.</summary>
public readonly record struct KnockbackPreProbeInput(
    int Action140, int AttributeA8, uint Flags1448, uint Flags138,
    int RegionIndex, int CellX, int CellY, int OffsetX, int OffsetY,
    int DirectionOperand, int StepParameter);

public enum KnockbackPreProbeStatus
{
    SourceEarlyReturn,
    SourceProbeRejected,
    ContinueToUnimplementedCommit,
    Unsupported
}

/// <summary>A proposal only. Facing is a separate EARLIER source effect and remains
/// observable on probe rejection. Probe.Target is a query coordinate, not a position write.
/// SourceReturn is absent for continuation/unsupported: neither means a completed step.
/// No position, occupancy, queue, counter, script, flag or action change is performed.</summary>
public readonly record struct KnockbackPreProbeResult(
    KnockbackPreProbeStatus Status, int? SourceReturn, sbyte? FacingProposal,
    int? ClampedStep, int? DeltaFixedX, int? DeltaFixedY, ProbeResult? Probe, string Reason)
{
    public bool CommitExecuted => false;
    public bool PostHelperStateKnown => false;
}

/// <summary>Finite pure prefix of original 5bc02c through its terrain-result branch.
/// Uses the real recovered 64-direction table and 6da1f2 probe. The remaining native
/// region/occupancy/attributeB9/script/synchronization tail is deliberately NOT executed.
/// This does not authorize skill52/56, a cast, a live movement, or a user movement command.</summary>
public static class Recovered_KnockbackPreProbe
{
    public const string SourceElfSha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";

    public static KnockbackPreProbeResult Evaluate(KnockbackPreProbeInput input,
        IReadOnlyMovementTerrain? terrain)
    {
        // Preserve source early-return ordering, including suppression returning1 even
        // for nonpositive step or absent terrain. It does NOT mean displacement succeeded.
        if ((input.AttributeA8 & 2) != 0 || (input.Flags1448 & 0x400000u) != 0)
            return Early(1, "Source mode0 suppression before step/region/probe.");
        if (input.StepParameter <= 0)
            return Early(0, "Source nonpositive step.");
        int step = Math.Min(input.StepParameter, 31);
        if (input.RegionIndex < 0)
            return Early(0, "Source negative region before facing/probe.");

        int direction = unchecked((sbyte)input.DirectionOperand);
        sbyte? facing = input.Action140 is 9 or 5
            ? unchecked((sbyte)(direction > 31 ? direction - 32 : direction + 32))
            : null;
        // Original 4c16d0 returns-1 outside0..63; the existing literal component API
        // has a stricter finite domain. Do NOT normalize/wrap the source direction.
        if (direction is < 0 or > 63)
            return new(KnockbackPreProbeStatus.Unsupported, null, facing, step, null, null, null,
                "Direction outside the reused source-table finite domain; later source behavior unexecuted.");
        int dx = checked(SourceDirectionMath.XComponent(direction) * step);
        int dy = checked(SourceDirectionMath.YComponent(direction) * step);
        // The source writes facing BEFORE this query. Retain that proposed effect even
        // when the supplied stable terrain is missing, unknown, invalid or blocked.
        if (terrain is null)
            return new(KnockbackPreProbeStatus.Unsupported, null, facing, step, dx, dy, null,
                "A stable observed terrain snapshot is required; no original return fabricated.");
        ProbeResult probe = Recovered_MovementProbe.Probe(new(input.RegionIndex, input.CellX,
            input.CellY, input.OffsetX, input.OffsetY, dx, dy), terrain);
        if (probe.Status != ProbeStatus.SourceReturn)
            return new(KnockbackPreProbeStatus.Unsupported, null, facing, step, dx, dy, probe, probe.Reason);
        if (probe.SourceCode is not (0 or 4))
            return new(KnockbackPreProbeStatus.SourceProbeRejected, 0, facing, step, dx, dy, probe,
                "Source5bc02c rejects this probe code; earlier facing proposal is not undone.");
        return new(KnockbackPreProbeStatus.ContinueToUnimplementedCommit, null, facing, step, dx, dy, probe,
            "Probe0/4 permits only continuation. Position/occupancy/region/B9/script tail not executed.");
    }

    private static KnockbackPreProbeResult Early(int value, string reason) =>
        new(KnockbackPreProbeStatus.SourceEarlyReturn, value, null, null, null, null, null, reason);
}
