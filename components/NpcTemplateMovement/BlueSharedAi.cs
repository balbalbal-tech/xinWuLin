namespace Jianxia2.SourceComponents;
public interface IBlueUpdateObject { Action<IBlueUpdateObject,object?> ReadVirtual10(); }
// Projection after successful construction of one of the seven pinned classes.
// Other native members and e09052 behavior are deliberately not synthesized.
public sealed class BlueSharedAi:IBlueAiObject,IBlueUpdateObject
{
    readonly Action<IBlueUpdateObject,object?> update;
    public int ArrayIndex { get; }
    public int Parameter8 { get; private set; }=-1;
    public BlueSharedAi(int arrayIndex,Action<IBlueUpdateObject,object?> reachedUpdate)
    {
        if(arrayIndex is not (1 or 3 or 4 or 5 or 6 or 7 or 10))throw new ArgumentOutOfRangeException(nameof(arrayIndex));
        ArrayIndex=arrayIndex;update=reachedUpdate??throw new ArgumentNullException(nameof(reachedUpdate));
    }
    public int InitializeE0b932(int parameter,int value)
    {if(parameter!=0)return 0;Parameter8=value;return 1;}
    public Action<IBlueAiObject> ReadVirtual30()=>static _=>{}; // proven55adb6 in this seven-class domain only
    public Action<IBlueUpdateObject,object?> ReadVirtual10()=>update;
}
public sealed class BlueSharedAiRegistry
{
    readonly Dictionary<int,BlueSharedAi> entries=new();
    public void InstallReachedConstructed(BlueSharedAi ai)
    {
        entries[ai.ArrayIndex]=ai;
        ai.InitializeE0b932(0,ai.ArrayIndex);
    }
    public BlueSharedAi LookupObserved(int index)=>entries.TryGetValue(index,out var ai)?ai:throw new NotSupportedException("Registry slot has not been observed installed.");
}
public interface IBlueUpdateOwner
{
    int ReadLastFrame0(); int ReadInterval1c(); IBlueUpdateObject? ReadAiA8(); object? ReadContextB8();
    void WriteLastFrame0(int value);
}
public static class BlueAiUpdate
{
    public static int Run58b392(IBlueUpdateOwner owner,Func<int> readFrame)
    {
        int frame=readFrame(),last=owner.ReadLastFrame0(),interval=owner.ReadInterval1c();
        if(unchecked((uint)(frame-last))<=unchecked((uint)interval))return 0;
        if(owner.ReadAiA8() is not null&&owner.ReadContextB8() is not null)
        {
            var method=owner.ReadAiA8()!.ReadVirtual10();
            object? context=owner.ReadContextB8();var ai=owner.ReadAiA8();
            method(ai!,context);
        }
        owner.WriteLastFrame0(readFrame());return 1;
    }
}
