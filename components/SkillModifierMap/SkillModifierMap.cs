namespace Jianxia2.SourceComponents;
public readonly record struct ModifierEntry(int Type,int SkillId,int EffectKey,int ValueAt0,int FlatAt4,int PercentAt8,int ReferencesAtC);
public sealed record ModifierInput(int Skill1,int Skill2,int Skill3,int Type,int EffectKey,int Flat,int Percent,byte Notify);
public sealed class SkillModifierMap
{
    private readonly Dictionary<(int Type,int Skill,int Effect),ModifierEntry> entries=[];
    // Caller supplies a COMPLETE isolated observation of all three maps, not unknown/live defaults.
    public SkillModifierMap(IEnumerable<ModifierEntry> completeObservedEntries)
    {
        ArgumentNullException.ThrowIfNull(completeObservedEntries);
        foreach(var e in completeObservedEntries){if(e.Type<0||e.Type>2||!entries.TryAdd((e.Type,e.SkillId,e.EffectKey),e))throw new ArgumentException("Unique known map entries required");}
    }
    public ModifierEntry? Inspect(int type,int skill,int effect)=>type>=0&&type<=2&&entries.TryGetValue((type,skill,effect),out var e)?e:null;
    public int Adjust(int type,int skill,int effect,int value)
    {
        var found=Inspect(type,skill,effect);if(found is not { } e)return value;
        int product=unchecked(value*unchecked(100+e.PercentAt8));
        return unchecked(e.FlatAt4+product/100); // int32 wrap BEFORE signed truncation toward zero
    }
    // Finite cc21ce no-notification path; NEW dictionaries replace native map allocation.
    public bool Accumulate(ModifierInput? input)
    {
        if(input is null)return false;
        if(input.Notify!=0)throw new NotSupportedException("Notification branch has no actor/transport owner");
        var ids=new List<int>();foreach(int id in new[]{input.Skill1,input.Skill2,input.Skill3}){if(id<=0)break;ids.Add(id);}
        if(input.Type<0||input.Type>2)return true; // each cc2b2e returns null; normal nonnull input return1
        foreach(int id in ids){var key=(input.Type,id,input.EffectKey);var e=entries.TryGetValue(key,out var old)?old:new ModifierEntry(input.Type,id,input.EffectKey,0,0,0,0);entries[key]=e with {ValueAt0=input.EffectKey,FlatAt4=unchecked(e.FlatAt4+input.Flat),PercentAt8=unchecked(e.PercentAt8+input.Percent),ReferencesAtC=unchecked(e.ReferencesAtC+1)};}
        return true;
    }
}
