namespace Jianxia2.SourceComponents;
public interface IBlueEventActor:IBlueHitObject { void WriteF20(int frame); }
public delegate int BlueEventMember(IBlueEventReceiver receiver,IBlueEventActor source,IBlueEventActor owner);
public interface IBlueEventVtable { BlueEventMember ReadMember(long byteOffset); }
public interface IBlueEventReceiver { IBlueEventVtable ReadVtable(); }
public interface IBlueEventAi
{
    long ReadQword(int offset);
    IBlueEventReceiver AdjustObservedThis(long adjustment);
    BlueEventMember ResolveDirect(long token);
}
public interface IBlueEventCalls
{
    IBlueEventActor? Lookup4bb42e(int index); int ReadGlobalFrame();
}
public static class BlueAiEvent
{
    // Complete e08d96 control flow with explicit member-address dependencies.
    // Original output4/output8 parameters are unused and therefore omitted.
    public static int RunE08d96(IBlueEventAi ai,int eventId,IBlueEventActor first,IBlueEventActor second,IBlueEventCalls calls)
    {
        IBlueEventActor? Resolve(IBlueEventActor value)
        {
            if(value.Virtual08()!=0)return calls.Lookup4bb42e(value.ReadIndex178());
            return value.Virtual10()!=0?value:null;
        }
        var source=Resolve(first);var owner=Resolve(second); // both resolve before null rejection
        if(source is null||owner is null)return 0;
        owner.WriteF20(calls.ReadGlobalFrame());
        int member=eventId switch{0=>0x20,1=>0x30,2=>0x40,_=>-1};
        if(member<0||ai.ReadQword(member)==0)return 0;
        BlueEventMember method;
        if((ai.ReadQword(member)&1)!=0)
        {
            var adjusted=ai.AdjustObservedThis(ai.ReadQword(member+8));
            var table=adjusted.ReadVtable();
            method=table.ReadMember(unchecked(ai.ReadQword(member)-1));
        }
        else method=ai.ResolveDirect(ai.ReadQword(member));
        var receiver=ai.AdjustObservedThis(ai.ReadQword(member+8));
        return method(receiver,source,owner);
    }
}
