using GsAiStaticRecovery.Ownership;

interface IName { string Name { get; } }
sealed class Script
{
    readonly Queue<(string Name, object? Value, Action? Effect)> expected = new();
    public readonly List<string> Trace = new();
    public int Remaining => expected.Count;
    public static string Name(object? value) => value is null ? "null" : value is IName named ? named.Name : value.ToString()!;
    public void E(string name, object? value = null, Action? effect = null) => expected.Enqueue((name, value, effect));
    public T Call<T>(string name)
    {
        if (expected.Count == 0) throw new Exception("Unexpected " + name);
        var step = expected.Dequeue();
        if (step.Name != name) throw new Exception($"Expected {step.Name}, got {name}");
        Trace.Add(name + " => " + Name(step.Value));
        step.Effect?.Invoke();
        return (T)step.Value!;
    }
    public void Call(string name) => Call<object?>(name);
}
sealed class Holder(Script script) : IOwnershipHolder
{
    public IOwnershipStrategy? Current, Baseline;
    public IOwnershipStrategy? ReadCurrentA8() => script.Call<IOwnershipStrategy?>("H.ReadA8");
    public IOwnershipStrategy? ReadBaselineB0() => script.Call<IOwnershipStrategy?>("H.ReadB0");
    public void WriteCurrentA8(IOwnershipStrategy? value) { script.Call("H.WriteA8(" + Script.Name(value) + ")"); Current = value; }
    public void WriteBaselineB0(IOwnershipStrategy? value) { script.Call("H.WriteB0(" + Script.Name(value) + ")"); Baseline = value; }
}
sealed class Strategy(Script s, string name) : IOwnershipStrategy, IName
{
    public string Name => name;
    public IOwnershipVTable? ReadVtable00() => s.Call<IOwnershipVTable?>(name + ".Vtable00");
}
sealed class VTable(Script s, string name) : IOwnershipVTable, IName
{
    public string Name => name;
    public IOwnershipCallback? ReadSlot30() => s.Call<IOwnershipCallback?>(name + ".Slot30");
}
sealed class Callback(Script s, string name) : IOwnershipCallback, IName
{
    public string Name => name;
    public void Invoke(IOwnershipStrategy? receiver) => s.Call(name + ".Invoke(" + Script.Name(receiver) + ")");
}
sealed class Roots(Script s) : IOwnershipRoots
{ public IOwnershipGlobalAddress ReadGlobal58B278() => s.Call<IOwnershipGlobalAddress>("Root.ReadGlobal"); }
sealed class Global(Script s) : IOwnershipGlobalAddress, IName
{
    public string Name => "Global";
    public IOwnershipRegistry? RegistryAddressAt(long offset) => s.Call<IOwnershipRegistry?>("Global.LEA(" + offset + ")");
}
sealed class Registry(Script s) : IOwnershipRegistry, IName
{
    public string Name => "Registry";
    public IOwnershipStrategy? ReadStrategyAtByteOffset(long offset) => s.Call<IOwnershipStrategy?>("Registry.ReadQword(" + offset + ")");
}
sealed class TestCallbackException : Exception { }
