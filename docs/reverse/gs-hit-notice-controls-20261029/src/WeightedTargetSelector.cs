namespace GsAiStaticRecovery.WeightedTarget;

/// <summary>Required native reads relative to the already-admitted NPC+1240 subobject.
/// This component does not construct, own, validate lifetime, or populate that object.</summary>
public interface IWeightedTargetMemory
{
    int ReadInt32(int offset);
    short ReadInt16(int offset);
}

public static class WeightedTargetSelector
{
    /// <summary>Original 5E1F5C..5E2021 integer/read ordering only. No world/pool lookup,
    /// target assignment, damage write, facing, locks, or inferred default storage.</summary>
    public static int Select5E1F5C(IWeightedTargetMemory memory)
    {
        System.ArgumentNullException.ThrowIfNull(memory); // NEW managed API admission, not a native null guard.
        int selected = -1, maximum = 0;
        for (int i = 0; i <= 2; i++)
        {
            int basis = memory.ReadInt32(0x84 + i * 4);
            int modifier = memory.ReadInt16(0x9c + i * 2);
            int weighted = unchecked(basis * (modifier + 100)) / 100;
            int candidate = memory.ReadInt32(0x78 + i * 4);
            if (candidate > 0 && weighted > maximum)
            {
                selected = i;
                maximum = weighted;
            }
        }
        // Original rereads the selected index after the full scan; do not cache its first value.
        return selected >= 0 ? memory.ReadInt32(0x78 + selected * 4) : 0;
    }
}
