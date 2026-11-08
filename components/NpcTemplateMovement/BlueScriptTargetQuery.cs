namespace Jianxia2.SourceComponents;

public interface IBlueScriptTargetQueryCalls : IBlueScriptTargetCalls
{
    // Distinct original zero-selection stack operation; do not substitute numeric zero.
    void PushEmptyF859b2();
}
public static class BlueScriptTargetQuery
{
    // Complete 9de8f2 wrapper, statically bound as GetWhoHitNpcMost.
    public static int Run9de8f2(IBlueScriptTargetQueryCalls calls)
    {
        if (calls.GetTopF84cf7() <= 0) return 0;
        int index = BlueScriptTargetChange.TruncateNativeIndex(calls.NumberF8569a(1));
        if (index <= 0 && calls.ReadIndexBound08() <= index) return 0;
        var owner = calls.LookupNpc4bb42e(index);
        if (owner is null) return 0;
        int selected = owner.Targets1240.Select5e1f5c();
        if (selected != 0) calls.PushNumberF85a04(selected);
        else calls.PushEmptyF859b2();
        return 1;
    }
}
