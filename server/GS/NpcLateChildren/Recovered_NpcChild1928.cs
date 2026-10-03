namespace Jianxia2.Server.GS.Actors;

public readonly record struct Recovered_Npc1928Write(int SourceSite, int Offset, int Width, bool ThisRelative, int Value);
public readonly record struct Recovered_Npc1928Call(int SourceSite, int TargetEntry, int ThisOffset);

/// <summary>Complete normal fresh local 0xcc1df8 closure at NPC+1928 only.
/// First 16 bytes remain unknown. No owner, reset, NPC completion or pool readiness is inferred.</summary>
public sealed class Recovered_NpcChild1928
{
    public const int RepresentedExtent = 0xa0;
    private readonly Recovered_FreshTreeHeader[] headers = new Recovered_FreshTreeHeader[3];
    private readonly List<Recovered_Npc1928Write> writes = [];
    private readonly List<Recovered_Npc1928Call> calls = [];
    public Recovered_FreshTreeHeader HeaderAt10 => headers[0];
    public Recovered_FreshTreeHeader HeaderAt40 => headers[1];
    public Recovered_FreshTreeHeader HeaderAt70 => headers[2];
    private Recovered_NpcChild1928()
    {
        for(int i=0;i<3;i++)
        {
            int offset=0x10+i*0x30;
            calls.Add(new(0xcc1e21,0xcc893e,offset));
            // Managed representation reuse only. The original called cc893e, NOT 4f3ebe.
            // Independent static proof matches all nine writes including self references.
            headers[i]=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();
            ConstructorWrites(offset);
        }
        for(int i=0;i<3;i++)
        {
            int offset=0x10+i*0x30;
            calls.Add(new(0xcc1eaa,0xcc89d6,offset));
            FreshClearSameHeader(headers[i],offset);
        }
    }
    public static Recovered_NpcChild1928 Recovered_ConstructAtCc1df8() => new();
    private void Store(int site,int offset,int width,int value,bool relative=false)=>writes.Add(new(site,offset,width,relative,value));
    private void ConstructorWrites(int o)
    {
        Store(0xcc96e5,o+8,4,0);Store(0xcc96f0,o+0x10,8,0);Store(0xcc96fc,o+0x18,8,0);
        Store(0xcc9708,o+0x20,8,0);Store(0xcc9714,o+0x28,8,0);
        Store(0xcca7a6,o+8,4,0);Store(0xcca7b1,o+0x10,8,0);
        Store(0xcca7c5,o+0x18,8,o+8,true);Store(0xcca7d5,o+0x20,8,o+8,true);
    }
    private void FreshClearSameHeader(Recovered_FreshTreeHeader h,int o)
    {
        // Private, pre-publication fresh path only. Constructor-proved null root skips
        // recursive node destruction; four source same-value stores retain this identity.
        if(h.RootAt10 is not null||h.CountAt28!=0||!ReferenceEquals(h.LeftAt18,h.HeaderAt08)||!ReferenceEquals(h.RightAt20,h.HeaderAt08))
            throw new InvalidOperationException("NEW guard: internally held fresh header facts were not preserved.");
        Store(0xcc9002,o+0x18,8,o+8,true);Store(0xcc9011,o+0x10,8,0);
        Store(0xcc9033,o+0x20,8,o+8,true);Store(0xcc903a,o+0x28,8,0);
    }
    /// <summary>Every byte of the untouched first 16 is unknown, including any apparent owner/index fields.</summary>
    public byte?[] Recovered_CopyUnwrittenPrefix00To0f()=>new byte?[16];
    public int[] Recovered_CopyUnwrittenByteOffsets()=>Enumerable.Range(0,16)
        .Concat(new[]{0x10,0x40,0x70}.SelectMany(o=>Enumerable.Range(o,8).Concat(Enumerable.Range(o+12,4)))).ToArray();
    public Recovered_Npc1928Write[] Recovered_CopySourceWrites()=>writes.ToArray();
    public Recovered_Npc1928Call[] Recovered_CopySourceCalls()=>calls.ToArray();
}
