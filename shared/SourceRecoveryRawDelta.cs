namespace Jianxia2.Shared;

/// <summary>Aggregate NPC attributes immediately before the periodic raw-delta calculation.
/// These are not an item definition, an effect-install command, or runtime capability admission.</summary>
public readonly record struct SourceRecoveryAttributeSnapshot(
    int LifeMaximum, int NeiliMaximum,
    int LifeAbsoluteRecovery, int NeiliAbsoluteRecovery,
    int LifeRatioRecovery, int NeiliRatioRecovery);

/// <summary>Arguments to the original attribute mutation boundary, NOT applied resource changes.</summary>
public readonly record struct SourceRecoveryPreAttributeMutation(int LifeRawDelta, int NeiliRawDelta);

public static class SourceRecoveryRawDelta
{
    public static SourceRecoveryPreAttributeMutation Calculate(SourceRecoveryAttributeSnapshot attributes)
    {
        // Keep each original 32-bit multiplication/addition and the order of truncation.
        // Explicit unchecked is required even when callers/builds enable overflow checking.
        int lifeRatioTerm = attributes.LifeMaximum > 200000
            ? unchecked((attributes.LifeMaximum / 10000) * attributes.LifeRatioRecovery)
            : unchecked(attributes.LifeMaximum * attributes.LifeRatioRecovery) / 10000;
        int life = unchecked(lifeRatioTerm + attributes.LifeAbsoluteRecovery);
        if (attributes.LifeRatioRecovery > 0 && life == 0) life = 1;

        int neiliRatioTerm = unchecked(attributes.NeiliMaximum * attributes.NeiliRatioRecovery) / 10000;
        int neili = unchecked(neiliRatioTerm + attributes.NeiliAbsoluteRecovery);
        if (attributes.NeiliRatioRecovery > 0 && neili == 0) neili = 1;
        return new(life, neili);
    }
}
