namespace Jianxia2.SourceComponents;
public sealed record StateEffectRule(int Minimum,int Maximum,int ValuePercentAtMinimum,int ValuePercentAtMaximum,int TimePercentAtMinimum,int TimePercentAtMaximum,int MinimumPositiveTime);
public readonly record struct StateEffectFinalizationResult(int Value,int Duration,bool Accepted,bool RuleApplied);
// Complete observed rule/count projections at the reached712aee boundary, not
// discovery of live manager2838 or targetAC0. Absence is explicit in these maps.
public sealed class StateEffectFinalization
{
    private readonly Dictionary<int,StateEffectRule> rules;
    private readonly Dictionary<int,int> counts;
    public StateEffectFinalization(IEnumerable<KeyValuePair<int,StateEffectRule>> observedRules,IEnumerable<KeyValuePair<int,int>> observedCounts)
    {rules=observedRules.ToDictionary(x=>x.Key,x=>x.Value);counts=observedCounts.ToDictionary(x=>x.Key,x=>x.Value);}
    private static int Interpolate(int low,int high,int minimum,int maximum,int current)
    {
        if(minimum==maximum)return low;
        int numerator=unchecked(high-low),denominator=unchecked(maximum-minimum);
        if(denominator==0||(numerator==int.MinValue&&denominator==-1))throw new NotSupportedException("NEW safe slice excludes native idiv faults.");
        return unchecked(low+unchecked(current-minimum)*(numerator/denominator));
    }
    public StateEffectFinalizationResult FinalizeReachedAbsorb(int effectId,int value,int duration,int originalDuration)
    {
        if(effectId!=0x172&&effectId!=0x173)throw new NotSupportedException("Only reached absorption IDs172/173.");
        bool apply=false;int current=0;
        if(rules.TryGetValue(effectId,out var rule)){
            if(counts.TryGetValue(effectId,out int count)){if(count>=rule.Minimum){current=Math.Min(count,rule.Maximum);apply=true;}}
            else if(rule.Minimum==0)apply=true;
            if(apply){
                int percent=Interpolate(rule.ValuePercentAtMinimum,rule.ValuePercentAtMaximum,rule.Minimum,rule.Maximum,current);
                int nextValue=unchecked(value*unchecked(100-percent))/100;
                // NEW atomic managed preflight for a potential second idiv fault.
                int nextDuration=duration;
                if(originalDuration>0){int timePercent=Interpolate(rule.TimePercentAtMinimum,rule.TimePercentAtMaximum,rule.Minimum,rule.Maximum,current);nextDuration=unchecked(duration*unchecked(100-timePercent))/100;if(nextDuration>0&&nextDuration<rule.MinimumPositiveTime)nextDuration=rule.MinimumPositiveTime;}
                value=nextValue;duration=nextDuration;
            }
        }
        if(originalDuration<=0)duration=originalDuration;
        return new(value,duration,originalDuration<=0||duration>0,apply);
    }
}
