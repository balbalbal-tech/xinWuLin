namespace Jianxia2.SourceComponents;
public sealed class HeldAbsorbEffect
{
    internal HeldAbsorbEffect(int skill,int attribute,int value){Skill18=skill;Attribute=attribute;Value=value;}
    public int Skill18 {get;}
    public int Attribute {get;}
    public int Value {get;}
    public bool Active36 {get;internal set;}
    public bool Linked {get;internal set;}
    public bool Retired {get;internal set;}
}
// Reached append/removal tails only; callbacks explicitly represent unresolved
// dispatch bodies. Their execution is required, not assumed successful.
public sealed class HeldAbsorbEffects
{
    private readonly LinkedList<HeldAbsorbEffect> records=new();
    private readonly Dictionary<int,int> marks=new();
    private bool busy,faulted;
    public int Count=>records.Count;
    public bool Faulted=>faulted;
    public int? ReadMarkBB8(int skill)=>marks.TryGetValue(skill,out var mark)?mark:null;
    public HeldAbsorbEffect CreateObservedRecord(int skill,int attribute,int acceptedValue)
    {
        if(attribute!=0x172&&attribute!=0x173)throw new NotSupportedException("Absorption records only.");
        return new(skill,attribute,acceptedValue);
    }
    private void Enter(){if(busy||faulted)throw new InvalidOperationException("NEW no reentry/replay after partial callback failure.");busy=true;}
    public void AppendReached60c3e9(HeldAbsorbEffect record,byte ownerCD4,int argument4,Action<HeldAbsorbEffect> execute70f8ae)
    {
        if(record.Linked||record.Retired)throw new InvalidOperationException("NEW single live membership.");
        Enter();try{
            records.AddLast(record);record.Linked=true;
            if(ownerCD4!=0&&argument4!=0){record.Active36=true;execute70f8ae(record);}
            marks[record.Skill18]=1;
            // Stop60c4e8: subsequent skill-family lookup/notifications not restored.
        }catch{faulted=true;throw;}finally{busy=false;}
    }
    public void RemoveReached60c90c(HeldAbsorbEffect record,Action<HeldAbsorbEffect> execute710bfe,Action<HeldAbsorbEffect> virtualRelease8)
    {
        if(!records.Contains(record)||record.Retired)throw new InvalidOperationException("NEW actual owned member required.");
        Enter();try{
            if(record.Active36){record.Active36=false;execute710bfe(record);}
            records.Remove(record);record.Linked=false;
            virtualRelease8(record);record.Retired=true;
            // Entry is AFTER original60eb36; BB8 or earlier state cleanup is NOT guessed here.
        }catch{faulted=true;throw;}finally{busy=false;}
    }
}
