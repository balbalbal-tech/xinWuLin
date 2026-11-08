namespace Jianxia2.SourceComponents;

public interface IDamageScaleNpc
{
    int ReadFlags138();
    int ReadAttribute(int id);
}

// Explicit snapshot AFTER all three native local-static initializers succeeded.
// This does not silently initialize or refresh the process-global settings.
public sealed record DamageFirstScaleCache(int Setting3, int Setting4, int Setting5)
{
    public int Evaluate(IDamageScaleNpc? source, IDamageScaleNpc? target)
    {
        if (source is null || target is null) return Setting3;
        int value = unchecked(Setting3 + source.ReadAttribute(0x1cf));
        int a = source.ReadAttribute(0x1cd);
        int b = target.ReadAttribute(0x1ce);
        value = unchecked(value + unchecked(a - b));
        return Math.Min(Math.Max(value, Setting4), Setting5);
    }
}

public static class DamageSecondScaleInput
{
    // Configuration is read on EACH call, in order; no defaults or cached bounds.
    public static int Evaluate(IDamageScaleNpc? source, IDamageScaleNpc? target, Func<int,int> readSetting)
    {
        if (source is null || target is null) return 1000;
        bool bothFlagged = (source.ReadFlags138() & 0x200) != 0
            && (target.ReadFlags138() & 0x200) != 0;
        int lower = readSetting(bothFlagged ? 0x1e : 0x1c);
        int upper = readSetting(bothFlagged ? 0x1f : 0x1d);
        int value = unchecked(1000 + source.ReadAttribute(0x1db));
        value = unchecked(value - target.ReadAttribute(0x1dc));
        // Do not use Math.Clamp: original inverted bounds still resolve to upper.
        return Math.Min(Math.Max(value, lower), upper);
    }
}
