using System.Buffers.Binary;
using GsAiStaticRecovery.HolderInitialization;

interface IName { string Name { get; } }
interface IToken { ulong Token { get; } }
sealed class TestBoundaryStop : Exception { }
sealed class Script
{
    readonly Queue<(string Name, object? Value, Action? Effect)> q = new();
    public readonly List<string> Trace = new(); public int Remaining => q.Count;
    public int StopAt = -1;
    public static string Name(object? x) => x is null ? "null" : x is IName n ? n.Name : x.ToString()!;
    public void E(string name, object? value = null, Action? effect = null) => q.Enqueue((name, value, effect));
    public T Call<T>(string name)
    {
        if (q.Count == 0) throw new Exception("Unexpected " + name);
        var x = q.Dequeue(); if (x.Name != name) throw new Exception($"Expected {x.Name}, got {name}");
        Trace.Add(name + " => " + Name(x.Value));
        if (Trace.Count - 1 == StopAt) throw new TestBoundaryStop();
        x.Effect?.Invoke(); return (T)x.Value!;
    }
    public void Call(string name) => Call<object?>(name);
}
sealed class Owner(string name, ulong token) : IInitializationOwnerImage, IName, IToken
{ public string Name => name; public ulong Token => token; }
sealed class Holder(Script s, byte[] initial) : IInitializationHolder, IInitializationOwnerImage, IName, IToken
{
    public string Name => "H"; public ulong Token => 0x3333444455556666;
    public readonly byte[] Bytes = (byte[])initial.Clone();
    public IInitializationOwnerImage? Current, Baseline, Owner;
    public static ulong Bits(IInitializationOwnerImage? owner) => owner is null ? 0 : ((IToken)owner).Token;
    public void RawPointer(int offset, IInitializationOwnerImage? value)
    {
        BinaryPrimitives.WriteUInt64LittleEndian(Bytes.AsSpan(offset, 8), Bits(value));
        if (offset == 0xa8) Current = value; else if (offset == 0xb0) Baseline = value; else if (offset == 0xb8) Owner = value;
        else throw new Exception("test pointer offset");
    }
    public void WriteI32(int offset, int value)
    { s.Call($"H.W32({offset:x},{value})"); BinaryPrimitives.WriteInt32LittleEndian(Bytes.AsSpan(offset, 4), value); }
    public void WriteU8(int offset, byte value)
    { s.Call($"H.W8({offset:x},{value})"); Bytes[offset] = value; }
    public void WriteNullPointer(int offset)
    { s.Call($"H.WNull64({offset:x})"); RawPointer(offset, null); }
    public void WriteOwnerB8(IInitializationOwnerImage? owner)
    { s.Call("H.WOwnerB8(" + Script.Name(owner) + ")"); RawPointer(0xb8, owner); }
    public IInitializationAddress AddressAt(long offset) => s.Call<IInitializationAddress>("H.LEA(" + offset + ")");
}
sealed class Address(Holder holder, int offset) : IInitializationAddress, IName
{ public Holder Holder => holder; public int Offset => offset; public string Name => $"H+{offset:x}"; }
sealed class Native(Script s) : IInitializationNative
{
    public void Memset44B268(IInitializationAddress destination, int value, ulong count)
    {
        s.Call($"Memset({Script.Name(destination)},{value},{count})");
        // Explicit test-only finite byte backing, not original imported code.
        Address a = (Address)destination;
        a.Holder.Bytes.AsSpan(a.Offset, checked((int)count)).Fill(unchecked((byte)value));
    }
    public void Unknown591C22(IInitializationHolder holder) => s.Call("Unknown591C22(" + Script.Name(holder) + ")");
}
