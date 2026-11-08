namespace Jianxia2.SourceComponents;
public enum NewRegistrationStop { Returned60c601, NeedsType25Notification60c523 }
public sealed partial class HeldEffectActivation
{
    private readonly Dictionary<int,int> registrationMarksBB8=new();
    public bool HasRegistrationMarkBB8(int skill)=>registrationMarksBB8.TryGetValue(skill,out int value)&&value==1;
    // The fifth native argument is explicitly restricted to0; replacement logic is not skipped implicitly.
    public NewRegistrationStop RegisterNewReached60b7d0(HeldEffectList destination,ActivationRecord record,int activateArgument,int replacementArgument,
        Func<int,object?> lookup4bb42e,Func<object,int> identity4b9eca,
        Func<int,int,int> enumerateMutex6c3d30,Func<int,int> type5d7250,
        Action<HeldEffectList,int> remove60c60c,Func<object?> resolveTarget5ffb94,Action<ActivationCall> apply70f8ae)
    {
        if(replacementArgument!=0)throw new NotSupportedException("NEW only the native fifth-argument-zero branch is recovered.");
        if(busy||Faulted||record.Owned||record.SourceCaptureFaulted||record.ConstructionFaulted||record.TemporaryReleased||record.RetiredByMutexRemoval||(uint)destination>=3)
            throw new InvalidOperationException("NEW valid unpublished record and live non-reentrant owner required.");
        ArgumentNullException.ThrowIfNull(lookup4bb42e);ArgumentNullException.ThrowIfNull(identity4b9eca);
        ArgumentNullException.ThrowIfNull(enumerateMutex6c3d30);ArgumentNullException.ThrowIfNull(type5d7250);
        ArgumentNullException.ThrowIfNull(remove60c60c);ArgumentNullException.ThrowIfNull(resolveTarget5ffb94);ArgumentNullException.ThrowIfNull(apply70f8ae);
        busy=true;
        try
        {
            object? source=null;
            if(record.SourceIndex28>0)
            {
                source=lookup4bb42e(record.SourceIndex28);
                if(source is not null&&identity4b9eca(source)!=record.Identity24)source=null;
            }
            for(int ordinal=0;;ordinal=unchecked(ordinal+1))
            {
                int skill=enumerateMutex6c3d30(record.Skill18,ordinal);
                if(skill<=0)break;
                remove60c60c(type5d7250(skill)==25?HeldEffectList.B58:HeldEffectList.A98,skill);
            }
            object? target=resolveTarget5ffb94(); // native calls this even when no final notification is needed
            AppendObserved(destination,record);
            if(CD4!=0&&activateArgument!=0)
            {
                record.Active36=1;
                apply70f8ae(new(record,source,unchecked((sbyte)record.Count34),1));
            }
            registrationMarksBB8[record.Skill18]=1;
            return type5d7250(record.Skill18)==25&&target is not null
                ?NewRegistrationStop.NeedsType25Notification60c523:NewRegistrationStop.Returned60c601;
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
