namespace Jianxia2.BusinessHost.StarterStory;
// NEW exact positive-integer task award capability. No Lua expression evaluation,
// old whitelist/clamp reinterpretation, or change to ordinary level costs.
internal static class StarterStoryMobileExperiencePolicy
{
    internal const int Legacy = 1;
    internal const int PositiveInteger = 2;
    internal const string Policy = "new-source-task-positive-integer-exp-v2";
    internal static long Award(long before,int amount,long maximum)
    {
        if(maximum<0||before<0||before>maximum||amount<=0||amount>maximum)
            throw new InvalidDataException("mobile_task_positive_experience_domain");
        long after=checked(before+amount);
        if(after>maximum)throw new InvalidDataException("mobile_task_positive_experience_budget");
        return after;
    }
}
