namespace Jianxia2.SourceComponents;

public sealed partial class BlueTargetPriority
{
    // Complete 5e20d2 leaf. Unlike maintenance, also clears each timestamp.
    // This is not the broader 5e2022 owner reset, which clears adjustments too.
    public void ClearTargets5e20d2()
    {
        for (int i = 0; i < 3; i++)
        {
            slots[i] = slots[i] with { Index78 = 0 };
            slots[i] = slots[i] with { Score84 = 0 };
            slots[i] = slots[i] with { Frame90 = 0 };
        }
    }
}
