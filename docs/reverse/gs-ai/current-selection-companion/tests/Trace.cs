using GsAiStaticRecovery.CurrentSelection;

interface IName { string Name { get; } }
sealed class Script
{
    readonly Queue<(string Name, object? Value, Action? Effect)> q = new();
    public readonly List<string> Trace = new(); public int Remaining => q.Count;
    public static string Name(object? value) => value is null ? "null" : value is IName n ? n.Name : value.ToString()!;
    public void E(string name, object? value = null, Action? effect = null) => q.Enqueue((name, value, effect));
    public T Call<T>(string name)
    {
        if (q.Count == 0) throw new Exception("Unexpected " + name);
        var x = q.Dequeue(); if (x.Name != name) throw new Exception($"Expected {x.Name}, got {name}");
        Trace.Add(name + " => " + Name(x.Value)); x.Effect?.Invoke(); return (T)x.Value!;
    }
    public void Call(string name) => Call<object?>(name);
}
sealed class Actor(Script s) : ISelectionActor
{
    public ushort Word1390 = 0x1234; public byte Byte1392 = 0x56;
    public ISelectionContainer SkillsAddressAt(long offset) => s.Call<ISelectionContainer>("Actor.LEA(" + offset + ")");
    public void WriteU16(int offset, ushort value) { s.Call($"Actor.W16({offset:x},{value})"); Word1390 = value; }
    public void WriteU8(int offset, byte value) { s.Call($"Actor.W8({offset:x},{value})"); Byte1392 = value; }
}
sealed class Container(Script s) : ISelectionContainer, IName
{
    public string Name => "Container";
    public ISelectionMap MapAddressAt(long offset) => s.Call<ISelectionMap>("Container.LEA(" + offset + ")");
    public byte ReadU8(long offset) => s.Call<byte>("Container.R8(" + offset + ")");
}
sealed class Map : ISelectionMap, IName { public string Name => "Map"; }
sealed class Cell(Script s, string name) : ISelectionInt32Cell, IName
{
    public string Name => name; public int ReadI32() => s.Call<int>(name + ".R32");
}
sealed record Reply(ISelectionInt32Cell? Cell, int ChangedKey) : IName
{ public string Name => $"cell={Script.Name(Cell)};keyAfter={ChangedKey}"; }
sealed class Native(Script s) : ISelectionNative
{
    public ISelectionInt32Cell? Lookup4F3770(ISelectionMap map, ref int localKey)
    {
        Reply reply = s.Call<Reply>($"Lookup({Script.Name(map)},{localKey})");
        localKey = reply.ChangedKey; return reply.Cell;
    }
}
