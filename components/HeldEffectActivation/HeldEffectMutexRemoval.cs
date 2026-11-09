namespace Jianxia2.SourceComponents;
public sealed partial class ActivationRecord
{
    public bool RetiredByMutexRemoval {get;internal set;}
}
public sealed partial class HeldEffectActivation
{
    // Null5ffb94-result domain only: notification/AF8 branches are not silently skipped.
    public int RemoveNullTargetReached60c60c(HeldEffectList list,int requestedSkill,
        Func<object?> resolveTarget5ffb94,Func<int,int> contains5d740e,Func<int,int> family6166da,
        Func<int,int> type5d7250,Func<int,int> following5d739c,
        Action<int> associated60eb36,Action<DeactivationCall> revoke710bfe,Action<ActivationRecord> releaseVirtual8)
    {
        if(busy||Faulted||(uint)list>=3)throw new InvalidOperationException("NEW live non-reentrant owner required.");
        ArgumentNullException.ThrowIfNull(resolveTarget5ffb94);ArgumentNullException.ThrowIfNull(contains5d740e);
        ArgumentNullException.ThrowIfNull(family6166da);ArgumentNullException.ThrowIfNull(type5d7250);ArgumentNullException.ThrowIfNull(following5d739c);
        ArgumentNullException.ThrowIfNull(associated60eb36);ArgumentNullException.ThrowIfNull(revoke710bfe);ArgumentNullException.ThrowIfNull(releaseVirtual8);
        busy=true;
        try
        {
            var current=lists[(int)list].First; // native captures head BEFORE target resolution
            if(resolveTarget5ffb94() is not null)throw new NotSupportedException("NEW notification/AF8 target-present branch remains unrecovered here.");
            int result=0;
            while(current is not null)
            {
                var record=current.Value;int skill=record.Skill18;
                if(skill==0){current=current.Next;continue;}
                bool matched=skill==requestedSkill||contains5d740e(skill)!=0&&
                    (family6166da(skill)==requestedSkill||type5d7250(skill)==10&&following5d739c(skill)==requestedSkill);
                if(!matched){current=current.Next;continue;}
                _=type5d7250(record.Skill18); // native reads type even though null target prevents notification
                associated60eb36(record.Skill18);
                if(record.Active36!=0)
                {
                    record.Active36=0;
                    revoke710bfe(new(record,unchecked((sbyte)record.Count34),1,null,0));
                }
                var next=current.Next; // only AFTER associated cleanup and revocation callbacks
                lists[(int)list].Remove(current);
                record.RetiredByMutexRemoval=true;
                releaseVirtual8(record);
                current=next;result=1;
            }
            return result;
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
