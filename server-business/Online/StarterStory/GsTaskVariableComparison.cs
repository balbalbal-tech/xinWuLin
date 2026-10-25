namespace Jianxia2.BusinessHost.StarterStory;

// Original gtask_head.lua check_tv modes1–6. Numeric truth only; the caller
// retains ownership of variable admission and absent-variable semantics.
internal static class GsTaskVariableComparison
{
    internal static bool Matches(long actual,int expected,int mode)=>mode switch
    {
        1=>actual==expected,
        2=>actual>expected,
        3=>actual>=expected,
        4=>actual<expected,
        5=>actual<=expected,
        6=>actual!=expected,
        _=>false
    };
    internal static int Mode(StarterStoryCondition condition)=>condition.Kind switch
    {
        StarterStoryConditionKind.TaskVariableEquals=>1,
        StarterStoryConditionKind.TaskVariableGreaterThan=>2,
        StarterStoryConditionKind.TaskVariableComparison when condition.Comparison is >=3 and <=6=>condition.Comparison,
        _=>0
    };
}
