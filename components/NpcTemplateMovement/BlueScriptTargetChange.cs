namespace Jianxia2.SourceComponents;

public interface IBlueScriptTargetNpc
{
    BlueTargetPriority Targets1240 { get; }
}
public interface IBlueScriptTargetCalls
{
    int GetTopF84cf7();
    double NumberF8569a(int argument);
    int ReadIndexBound08();
    IBlueScriptTargetNpc? LookupNpc4bb42e(int index);
    int ReadGlobalFrame();
    void PushNumberF85a04(double value);
}
public static class BlueScriptTargetChange
{
    // x86 CVTTSD2SI with the normal masked-invalid result, not a saturating cast.
    public static int TruncateNativeIndex(double value)
    {
        double truncated = Math.Truncate(value);
        return double.IsNaN(truncated) || truncated < int.MinValue || truncated > int.MaxValue
            ? int.MinValue : (int)truncated;
    }

    // Complete 9de76a wrapper, statically bound as ChangeHitNpcList.
    // Dependencies expose the actual Lua/pool reads; no live VM or scheduler is fabricated.
    public static int Run9de76a(IBlueScriptTargetCalls calls)
    {
        int count = calls.GetTopF84cf7();
        if (count <= 0) return 0;
        int index = TruncateNativeIndex(calls.NumberF8569a(1));
        // Preserve the unusual original AND rejection, not conventional range validation.
        if (index <= 0 && calls.ReadIndexBound08() <= index) return 0;
        var owner = calls.LookupNpc4bb42e(index);
        if (owner is null) return 0;
        if (count == 1)
        {
            owner.Targets1240.ClearTargets5e20d2();
            calls.PushNumberF85a04(1);
            return 1;
        }
        if (count != 3) return 0;
        int target = TruncateNativeIndex(calls.NumberF8569a(2));
        int amount = TruncateNativeIndex(calls.NumberF8569a(3));
        if (target <= 0 && calls.ReadIndexBound08() <= target) return 0;
        if (calls.LookupNpc4bb42e(target) is null) return 0;
        // Native ignores the inner writer result: its second lookup may now fail.
        owner.Targets1240.ApplyScript5e2136(target, amount, calls);
        calls.PushNumberF85a04(1);
        return 1;
    }
}
public sealed partial class BlueTargetPriority
{
    public int ApplyScript5e2136(int index, int amount, IBlueScriptTargetCalls calls)
    {
        var target = calls.LookupNpc4bb42e(index);
        if (target is null || amount <= 0) return 0;
        for (int i = 0; i < 3; i++)
        {
            if (slots[i].Index78 != index) continue;
            slots[i] = slots[i] with { Score84 = unchecked(slots[i].Score84 + amount) };
            int frame = calls.ReadGlobalFrame();
            slots[i] = slots[i] with { Frame90 = frame };
            return 1;
        }
        // This script writer replaces slot0 even when later slots are empty.
        slots[0] = slots[0] with { Index78 = index };
        slots[0] = slots[0] with { Score84 = amount };
        int now = calls.ReadGlobalFrame();
        slots[0] = slots[0] with { Frame90 = now };
        return 1;
    }
}
