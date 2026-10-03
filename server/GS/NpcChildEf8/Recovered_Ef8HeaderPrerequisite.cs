using System.Buffers.Binary;

namespace Jianxia2.Server.GS.Actors;

/// <summary>One actual normal header-initialization prerequisite of child 58af20.
/// This prefix precedes required map/node allocation. It is not the completed temporary,
/// its copy/destructor, the held NPC child, or a usable container/readiness token.</summary>
public sealed class Recovered_Ef8HeaderPrerequisite
{
    /// <summary>Exact source-written prefix represented here; not a recovered native sizeof.</summary>
    public const int RepresentedExtent = 0x50;
    public int SourceConstructorEntry { get; }
    public ulong RawQwordAt00 { get; }
    public ulong RawQwordAt08 { get; }
    public Recovered_Ef8FourQwordRecord RecordAt10 { get; }
    public Recovered_Ef8FourQwordRecord RecordAt30 { get; }
    private readonly List<Recovered_Ef8HeaderWrite> writes = [];
    private readonly List<Recovered_Ef8HeaderCall> calls = [];

    private Recovered_Ef8HeaderPrerequisite(bool firstVariant)
    {
        SourceConstructorEntry = firstVariant ? 0x59280a : 0x592c7c;
        // The exact wrapper/leaf normal closure has no object writes or external effects.
        calls.Add(new(firstVariant ? 0x592820 : 0x592c92, firstVariant ? 0x593454 : 0x593768, 0));
        calls.Add(new(firstVariant ? 0x593467 : 0x59377b, firstVariant ? 0x593c30 : 0x593d60, 0));
        RawQwordAt00 = 0; writes.Add(new(firstVariant ? 0x592829 : 0x592c9b, 0, 8, 0));
        RawQwordAt08 = 0; writes.Add(new(firstVariant ? 0x592834 : 0x592ca6, 8, 8, 0));
        int helper = firstVariant ? 0x59346e : 0x593782;
        calls.Add(new(firstVariant ? 0x592847 : 0x592cb9, helper, 0x10));
        RecordAt10 = new(firstVariant);
        AppendRecordWrites(RecordAt10, 0x10);
        calls.Add(new(firstVariant ? 0x592857 : 0x592cc9, helper, 0x30));
        RecordAt30 = new(firstVariant);
        AppendRecordWrites(RecordAt30, 0x30);
    }
    public static Recovered_Ef8HeaderPrerequisite Recovered_ConstructAt59280a() => new(true);
    public static Recovered_Ef8HeaderPrerequisite Recovered_ConstructAt592c7c() => new(false);
    private void AppendRecordWrites(Recovered_Ef8FourQwordRecord record, int offset)
    {
        foreach (var w in record.Recovered_CopySourceWrites()) writes.Add(w with { Offset = w.Offset + offset });
    }
    /// <summary>Owned bytes for this fully source-written 80-byte prefix only. Neighboring state is not supplied or defaulted.</summary>
    public byte[] Recovered_CopyKnownPrefixBytes()
    {
        var bytes = new byte[RepresentedExtent];
        BinaryPrimitives.WriteUInt64LittleEndian(bytes.AsSpan(0,8), RawQwordAt00);
        BinaryPrimitives.WriteUInt64LittleEndian(bytes.AsSpan(8,8), RawQwordAt08);
        RecordAt10.Recovered_CopyKnownPrefixBytes().CopyTo(bytes,0x10);
        RecordAt30.Recovered_CopyKnownPrefixBytes().CopyTo(bytes,0x30);
        return bytes;
    }
    public Recovered_Ef8HeaderWrite[] Recovered_CopySourceWrites() => writes.ToArray();
    public Recovered_Ef8HeaderCall[] Recovered_CopySourceCalls() => calls.ToArray();
}

/// <summary>Four QWORD writes proved at each actual source entry. Managed objects represent
/// distinct embedded records; their CLR allocation is not an original native allocation.</summary>
public sealed class Recovered_Ef8FourQwordRecord
{
    public int SourceConstructorEntry { get; }
    public ulong RawQwordAt00 { get; }
    public ulong RawQwordAt08 { get; }
    public ulong RawQwordAt10 { get; }
    public ulong RawQwordAt18 { get; }
    private readonly Recovered_Ef8HeaderWrite[] writes;
    internal Recovered_Ef8FourQwordRecord(bool firstVariant)
    {
        SourceConstructorEntry = firstVariant ? 0x59346e : 0x593782;
        RawQwordAt00 = 0; RawQwordAt08 = 0; RawQwordAt10 = 0; RawQwordAt18 = 0;
        writes = [new(firstVariant ? 0x59347a : 0x59378e,0,8,0), new(firstVariant ? 0x593485 : 0x593799,8,8,0),
            new(firstVariant ? 0x593491 : 0x5937a5,0x10,8,0),new(firstVariant ? 0x59349d : 0x5937b1,0x18,8,0)];
    }
    public byte[] Recovered_CopyKnownPrefixBytes()
    {
        var bytes = new byte[0x20];
        BinaryPrimitives.WriteUInt64LittleEndian(bytes.AsSpan(0,8), RawQwordAt00);
        BinaryPrimitives.WriteUInt64LittleEndian(bytes.AsSpan(8,8), RawQwordAt08);
        BinaryPrimitives.WriteUInt64LittleEndian(bytes.AsSpan(16,8), RawQwordAt10);
        BinaryPrimitives.WriteUInt64LittleEndian(bytes.AsSpan(24,8), RawQwordAt18);
        return bytes;
    }
    public Recovered_Ef8HeaderWrite[] Recovered_CopySourceWrites() => (Recovered_Ef8HeaderWrite[])writes.Clone();
}

public readonly record struct Recovered_Ef8HeaderWrite(int SourceSite, int Offset, int Width, ulong Value);
public readonly record struct Recovered_Ef8HeaderCall(int SourceSite, int SourceEntry, int ThisOffset);
