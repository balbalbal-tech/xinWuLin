using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Threading;
[assembly: InternalsVisibleTo("GsFoundation.IniClearRecycle.Tests")]
[assembly: InternalsVisibleTo("Recovered.GsIniFileLoad")]
[assembly: InternalsVisibleTo("Recovered.GsPlayerMomentum")]
[assembly: InternalsVisibleTo("GsFoundation.PlayerMomentum.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.IniFileLoad.Tests")]
namespace Recovered.GS.Configuration;

public interface Recovered_IIniRead
{
    int Recovered_SectionExists(ReadOnlySpan<byte> section);
    Recovered_ByteResult Recovered_GetString(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,byte[]? defaultValue=null,int capacity=4096);
    Recovered_IntegerResult Recovered_GetInteger(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,int defaultValue=0);
    int Recovered_GetIntegerPair(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,ref int first,ref int second);
}

public sealed partial class KIniFile
{
    // The public immutable constructor is unchanged. Only the pool constructs this actual reusable body.
    private readonly IniResourceState? _ownedState;
    private KIniFile(IniResourceState state){_ownedState=state;}
    internal static KIniFile New_ResourceBody(IniResourceMemory memory)=>new(new IniResourceState(memory));
    internal IniResourceState ResourceState=>_ownedState??throw new InvalidOperationException("Not a resource-owned INI");
    internal static uint ResourceSectionHash(ReadOnlySpan<byte> section)=>SectionHash(section);
}

public sealed record New_IniResourceLimits(int MaxAggregateArenaBytes=16*1024*1024,int MaxInUseInstances=32);
public sealed class New_IniResourceRefusal : Exception
{
    public string Boundary{get;}
    internal New_IniResourceRefusal(string boundary,string message):base(message){Boundary=boundary;}
}
public readonly record struct Recovered_IniResourceObservation(long Identity,long Generation,int Cursor,
    int Sections,int Keys,int ArenaBlocks,int Used,int Capacity,int BlockSize,int LiveArenaBytes,
    bool IsLeased,bool Destroyed,bool TerminalClearFailure,int ClearCalls,int ArenaClearCalls,int NominalFreeCalls);
public readonly record struct Recovered_IniRecycleObservation(int Cached,int InUse,int BodiesCreated,int BodiesDestroyed,int LiveArenaBytes,int PeakArenaBytes);

/// <summary>A generation-checked borrow of an actual reused KIniFile body. It never exposes the body itself.</summary>
public sealed class Recovered_KIniLease : Recovered_IIniRead,IDisposable
{
    private readonly Recovered_KIniRecycle pool;
    private readonly KIniFile body;
    private readonly long generation;
    private bool returned;
    internal Recovered_KIniLease(Recovered_KIniRecycle pool,KIniFile body)
    {this.pool=pool;this.body=body;generation=body.ResourceState.Generation;}
    private IniResourceState Live()
    {
        var s=body.ResourceState;
        if(returned||s.Destroyed||!s.Leased||s.Generation!=generation||pool.Disposed)throw new ObjectDisposedException(nameof(Recovered_KIniLease));
        if(s.TerminalClearFailure)throw new InvalidOperationException("NEW terminal partial Clear; only emergency disposal is supported");
        return s;
    }
    public Recovered_IniResourceObservation Observe(){Live();return body.ResourceState.Observe();}
    public void Recovered_LoadPlainAtF56db8(byte[] rawPlainBytes)=>Live().Load(rawPlainBytes);
    public void Recovered_ClearAtF572d0()=>Live().Clear();
    public int Recovered_SectionExists(ReadOnlySpan<byte> section){Live();return body.Recovered_SectionExists(section);}
    public Recovered_ByteResult Recovered_GetString(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,byte[]? defaultValue=null,int capacity=4096)
    {Live();return body.Recovered_GetString(section,key,defaultValue,capacity);}
    public Recovered_IntegerResult Recovered_GetInteger(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,int defaultValue=0)
    {Live();return body.Recovered_GetInteger(section,key,defaultValue);}
    public int Recovered_GetIntegerPair(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,ref int first,ref int second)
    {Live();return body.Recovered_GetIntegerPair(section,key,ref first,ref second);}
    public void Dispose(){if(returned)return;if(body.ResourceState.Destroyed&&!body.ResourceState.Leased){returned=true;return;}pool.Return(body,generation);returned=true;}
    // NEW same-arena bridge; the caller cannot import a ready state or bypass generation checks.
    internal IniResourceState New_StateForFileLoad()=>Live();
    internal void New_DrainUnpublishedLease(Recovered_KIniRecycle expectedOwner)
    {
        if(!ReferenceEquals(pool,expectedOwner))throw new InvalidOperationException("NEW foreign INI cleanup owner");
        pool.New_DrainUnpublishedBody(body,generation);returned=true;
    }
    internal KIniFile BodyForTest=>body;
}

/// <summary>Owned mode1 only. Actual four cells and xchg-style displacement; no native global is imported.</summary>
public sealed class Recovered_KIniRecycle : IDisposable
{
    private readonly KIniFile?[] slots=new KIniFile?[4];
    private readonly HashSet<KIniFile> leased=new();
    private readonly New_IniResourceLimits limits;
    private readonly IniResourceMemory memory;
    private int created,destroyed;
    internal readonly int Mode;
    internal bool Disposed{get;private set;}
    internal Action<string,IniResourceState?>? Fault;
    internal Action<string,int>? ExchangeSeam;
    public Recovered_KIniRecycle(New_IniResourceLimits? limits=null)
    {
        this.limits=limits??new();
        if(this.limits.MaxAggregateArenaBytes is <1 or >16*1024*1024||this.limits.MaxInUseInstances is <1 or >32)throw new ArgumentOutOfRangeException(nameof(limits));
        Mode=1;Array.Clear(slots);
        memory=new(this.limits.MaxAggregateArenaBytes,(p,s)=>Fault?.Invoke(p,s));
    }
    private void Live(){if(Disposed)throw new ObjectDisposedException(nameof(Recovered_KIniRecycle));}
    public Recovered_KIniLease Recovered_AcquireAtF59378()
    {
        Live();if(leased.Count>=limits.MaxInUseInstances)throw new New_IniResourceRefusal("NEW in-use cap","NEW in-use-instance budget; cache has not been touched");
        KIniFile? body=null;
        for(int i=0;i<4;i++)if(Volatile.Read(ref slots[i]) is not null)
        {ExchangeSeam?.Invoke("acquire-before-xchg",i);body=Interlocked.Exchange(ref slots[i],null);if(body is not null)break;}
        if(body is null){memory.At("before-body-allocation",null);body=KIniFile.New_ResourceBody(memory);created++;}
        var s=body.ResourceState;
        try{leased.Add(body);s.Generation=checked(s.Generation+1);s.Leased=true;return new(this,body);}
        catch{leased.Remove(body);s.Leased=false;Destroy(body);throw;}
    }
    internal void Return(KIniFile body,long generation)
    {
        Live();var s=body.ResourceState;
        if(!leased.Contains(body)||!s.Leased||s.Generation!=generation)throw new InvalidOperationException("NEW invalid/cross-generation return");
        if(s.TerminalClearFailure){EmergencyDestroy(body);leased.Remove(body);return;}
        s.Clear(); // f59222: cleanup precedes cache ownership transfer.
        KIniFile? carry=body;
        for(int i=0;i<4;i++)if(Volatile.Read(ref slots[i]) is null)
        {
            ExchangeSeam?.Invoke("return-before-xchg",i);
            carry=Interlocked.Exchange(ref slots[i],carry);
            if(carry is null)break;
        }
        leased.Remove(body);s.Leased=false;
        if(carry is not null)
        {try{Destroy(carry);}catch{EmergencyDestroy(carry);throw;}}
    }
    private void Destroy(KIniFile body)
    {
        var s=body.ResourceState;
        if(s.Destroyed)throw new InvalidOperationException("NEW duplicate deletion");
        // f56d7c -> f56cd4: Clear, arena destructor's second bulk Clear, base symbolic vptr, delete.
        s.SymbolicVptr="KIniFile";memory.At("after-deleting-vptr",s);
        s.Clear();s.Arena.Clear();s.SymbolicVptr="IIniFile";s.Destroyed=true;s.Leased=false;destroyed++;
    }
    private void EmergencyDestroy(KIniFile body)
    {var s=body.ResourceState;s.EmergencyDispose();if(!s.Destroyed){s.Destroyed=true;s.Leased=false;destroyed++;}}
    // NEW exception cleanup, including a current-generation body already returned to a slot.
    // Generation is checked before touching any backing or slot; a later borrow is never drained.
    internal void New_DrainUnpublishedBody(KIniFile body,long generation)
    {
        var s=body.ResourceState;
        if(!ReferenceEquals(s.Memory,memory))throw new InvalidOperationException("NEW foreign INI body");
        if(s.Generation!=generation)throw new ObjectDisposedException("NEW stale INI cleanup generation");
        for(int i=0;i<4;i++)if(ReferenceEquals(slots[i],body))slots[i]=null;
        leased.Remove(body);EmergencyDestroy(body);
    }
    public Recovered_IniRecycleObservation Observe()=>new(slots.Count(s=>s is not null),leased.Count,created,destroyed,memory.LiveBytes,memory.PeakBytes);
    public void Dispose()
    {
        if(Disposed)return;
        // No source quiescence guarantee is invented: borrowed bodies are NEW emergency-owned teardown.
        foreach(var body in leased)EmergencyDestroy(body);leased.Clear();
        Exception? firstFailure=null;
        for(int i=0;i<4;i++)if(slots[i] is KIniFile body)
        {try{Destroy(body);}catch(Exception error){EmergencyDestroy(body);firstFailure??=error;}finally{slots[i]=null;}}
        Disposed=true;
        if(firstFailure is not null)throw new New_IniResourceRefusal("NEW pool teardown after partial source cleanup",firstFailure.Message);
    }
    internal KIniFile?[] SlotsForTest=>slots;
    internal IniResourceMemory MemoryForTest=>memory;
}

internal sealed class IniResourceBlock
{
    internal byte[]? Bytes;
    internal byte[]? Known;
    internal readonly int Size;
    internal IniResourceBlock? Previous,Next;
    internal IniResourceBlock(int payload)
    {
        Size=payload;Bytes=new byte[checked(payload+32)];
        try{Known=new byte[(Bytes.Length+7)/8];}catch{Array.Clear(Bytes);Bytes=null;throw;}
        // Header+0 is unwritten. +8/+10 are typed managed links, not fabricated native addresses.
        BinaryPrimitives.WriteInt32LittleEndian(Bytes.AsSpan(24),payload);BinaryPrimitives.WriteUInt32LittleEndian(Bytes.AsSpan(28),0x499602d2);
        Mark(24,8);
    }
    internal void Mark(int offset,int length){for(int i=offset;i<offset+length;i++)Known![i>>3]|=(byte)(1<<(i&7));}
    internal void Write(int offset,ReadOnlySpan<byte> source){source.CopyTo(Bytes!.AsSpan(offset));Mark(offset,source.Length);}
    internal void PutByte(int offset,byte value){Bytes![offset]=value;Mark(offset,1);}
    internal void Drop(){if(Bytes is not null){Array.Clear(Bytes);Bytes=null;}if(Known is not null){Array.Clear(Known);Known=null;}}
}
internal sealed class IniResourceMemory
{
    private IniResourceBlock? first;
    private readonly int limit;
    private readonly Action<string,IniResourceState?> boundary;
    internal int LiveBytes{get;private set;}internal int PeakBytes{get;private set;}
    internal IniResourceMemory(int limit,Action<string,IniResourceState?> boundary){this.limit=limit;this.boundary=boundary;}
    internal void At(string phase,IniResourceState? owner)=>boundary(phase,owner);
    internal IniResourceBlock Allocate(int payload,IniResourceState owner)
    {
        At("before-block-allocation",owner);int size=checked(payload+32);
        if(size>limit-LiveBytes)throw new New_IniResourceRefusal("f60964 NEW allocator boundary","NEW aggregate arena budget; no native malloc/log result claimed");
        var b=new IniResourceBlock(payload);b.Next=first;if(first is not null)first.Previous=b;first=b;
        LiveBytes+=size;PeakBytes=Math.Max(PeakBytes,LiveBytes);return b;
    }
    internal void Free(IniResourceBlock b)
    {
        if(b.Bytes is null)throw new InvalidOperationException("NEW already-released block");
        if(BinaryPrimitives.ReadUInt32LittleEndian(b.Bytes.AsSpan(28))!=0x499602d2)throw new New_IniResourceRefusal("f60a16 bad-cookie boundary","Native diagnostic hook is not implemented; block retained");
        if(b.Next is not null)b.Next.Previous=b.Previous;
        if(b.Previous is not null)b.Previous.Next=b.Next;else first=b.Next;
        b.Previous=b.Next=null;LiveBytes-=b.Bytes.Length;b.Drop();
    }
    internal void EmergencyFree(IniResourceBlock b)
    {if(b.Bytes is null)return;if(b.Next is not null)b.Next.Previous=b.Previous;if(b.Previous is not null)b.Previous.Next=b.Next;else first=b.Next;b.Previous=b.Next=null;LiveBytes-=b.Bytes.Length;b.Drop();}
}
internal readonly record struct IniResourceSlice(IniResourceBlock Block,int Offset,int Length)
{
    internal Span<byte> Span=>Block.Bytes!.AsSpan(32+Offset,Length);
    internal void Write(ReadOnlySpan<byte> value)=>Block.Write(32+Offset,value);
    internal void Byte(int index,byte value)=>Block.PutByte(32+Offset+index,value);
    internal void Dword(int value){Span<byte> b=stackalloc byte[4];BinaryPrimitives.WriteInt32LittleEndian(b,value);Write(b);}
    internal void CopyCString(ReadOnlySpan<byte> value){Write(value);Byte(value.Length,0);}
}
internal sealed class IniResourceArena
{
    internal readonly IniResourceBlock?[] Blocks=new IniResourceBlock?[10];
    internal int Used,Capacity,Count,BlockSize=65536,ClearCalls;
    private readonly IniResourceState owner;private readonly IniResourceMemory memory;
    internal IniResourceArena(IniResourceState owner,IniResourceMemory memory)
    {this.owner=owner;this.memory=memory;Array.Clear(Blocks);Used=0;Capacity=0;Count=0;BlockSize=65536;}
    internal IniResourceSlice Allocate(int request)
    {
        if(request<=0||request>8*1024*1024+4)throw new New_IniResourceRefusal("NEW request domain","NEW positive bounded allocation domain");
        if(BlockSize<request)BlockSize=request; // f60d9c precedes growth refusal.
        memory.At("after-block-size",owner);
        if((long)Used+request>Capacity)
        {
            if(Count>=10)throw new New_IniResourceRefusal("f60e45 log boundary","Source ten-block boundary reached; native diagnostic not replaced with success");
            var block=memory.Allocate(BlockSize,owner);Blocks[Count]=block;Count++;Used=0;Capacity=BlockSize;
            memory.At("after-block-publish",owner);
        }
        var slice=new IniResourceSlice(Blocks[Count-1]!,Used,request);Used=checked(Used+request);
        memory.At("after-reserve",owner);return slice;
    }
    internal void Clear()
    {
        ClearCalls++;
        for(int i=0;i<Count;i++)
        {
            memory.At("before-block-free",owner);if(Blocks[i] is IniResourceBlock block)memory.Free(block);
            memory.At("after-block-free",owner);Blocks[i]=null;memory.At("after-slot-null",owner);
        }
        Used=0;memory.At("after-used-zero",owner);Capacity=0;memory.At("after-capacity-zero",owner);Count=0;memory.At("after-count-zero",owner);
    }
    internal void EmergencyDispose(){for(int i=0;i<10;i++){if(Blocks[i] is IniResourceBlock b)memory.EmergencyFree(b);Blocks[i]=null;}Used=Capacity=Count=0;}
    internal int LiveBytes=>Blocks.Where(b=>b?.Bytes is not null).Sum(b=>b!.Bytes!.Length);
}
internal sealed class IniResourceKey
{
    internal readonly uint Hash;internal readonly IniResourceSlice Node,Name;internal IniResourceSlice Value;internal IniResourceKey? Next;
    internal IniResourceKey(uint hash,IniResourceSlice node,IniResourceSlice name,IniResourceSlice value){Hash=hash;Node=node;Name=name;Value=value;}
}
internal sealed class IniResourceSection
{
    internal readonly uint Hash;internal readonly IniResourceSlice Node,Name;internal IniResourceKey? Head;internal IniResourceSection? Next;
    internal IniResourceSection(uint hash,IniResourceSlice node,IniResourceSlice name){Hash=hash;Node=node;Name=name;}
}
internal sealed class IniResourceState
{
    private static long nextIdentity;
    internal readonly long Identity=Interlocked.Increment(ref nextIdentity);
    internal long Generation;internal bool Leased,Destroyed,TerminalClearFailure;
    internal int Cursor,ClearCalls,NominalFreeCalls;
    internal string SymbolicVptr="KIniFile";
    internal readonly IniResourceArena Arena;internal readonly IniResourceMemory Memory;
    internal IniResourceSection? Head;
    internal IniResourceState(IniResourceMemory memory){Memory=memory;SymbolicVptr="IIniFile";SymbolicVptr="KIniFile";Arena=new(this,memory);Head=null;Cursor=0;}
    internal Recovered_IniResourceObservation Observe()
    {
        int sections=0,keys=0;for(var s=Head;s is not null;s=s.Next){sections++;for(var k=s.Head;k is not null;k=k.Next)keys++;}
        return new(Identity,Generation,Cursor,sections,keys,Arena.Count,Arena.Used,Arena.Capacity,Arena.BlockSize,Arena.LiveBytes,Leased,Destroyed,TerminalClearFailure,ClearCalls,Arena.ClearCalls,NominalFreeCalls);
    }
    private void NominalFree(IniResourceSlice pointer)
    {
        // Exact f60e12 body has no effects; preserve the real pointer argument and actual source traversal.
        _=pointer;NominalFreeCalls++;Memory.At("nominal-free",this);
    }
    internal void Clear()
    {
        if(TerminalClearFailure)throw new InvalidOperationException("Partial Clear cannot be resumed as a source success");
        ClearCalls++;
        try
        {
            for(var section=Head;section is not null;)
            {
                var nextSection=section.Next;
                for(var key=section.Head;key is not null;){var next=key.Next;NominalFree(key.Name);NominalFree(key.Value);NominalFree(key.Node);key=next;}
                NominalFree(section.Name);NominalFree(section.Node);section=nextSection;
            }
            Head=null;Memory.At("after-head-null",this);Arena.Clear();
        }
        catch{TerminalClearFailure=true;throw;}
    }
    internal void EmergencyDispose(){Head=null;Arena.EmergencyDispose();}
    internal void Load(byte[] input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if(input.Length>8*1024*1024)throw new New_IniResourceRefusal("NEW input domain","Existing 8MiB input bound");
        Recovered_ByteContract.ValidateRaw(input); // NEW pre-entry exclusion, not a native parse result.
        Clear();var raw=Arena.Allocate(checked(input.Length+4));raw.Write(input);Memory.At("after-input-copy",this);
        ParseFilledSlice(raw,input.Length);
    }
    internal void ParseFilledSlice(IniResourceSlice raw,int length)
    {
        Cursor=0;Span<byte> section=stackalloc byte[64];section.Clear();"[MAIN]"u8.CopyTo(section);int sectionLength=6;
        while(Cursor<length)
        {
            int begin=Cursor;
            while(Cursor<length&&raw.Span[Cursor] is not (10 or 13))Cursor++;
            raw.Byte(Cursor,0);Cursor++; // Source re-reads its overwritten delimiter; CRLF second byte becomes an empty line.
            var line=raw.Span.Slice(begin,Cursor-begin-1);if(line.IsEmpty)continue;
            byte first=line[0];
            if(first is >=65 and <=90 or >=97 and <=122 or >=48 and <=57 or 36 or 46 or 95 or 45)
            {
                int eq=line.IndexOf((byte)'=');
                if(eq<0)throw new New_IniResourceRefusal("f57404 unsafe missing equals","NEW refused before native pointer-past-NUL value access; parsed prefix retained");
                var key=line[..eq];var value=line[(eq+1)..];raw.Byte(begin+eq,0);Insert(section[..sectionLength],key,value);
            }
            else if(first==91){sectionLength=Math.Min(63,line.Length);line[..sectionLength].CopyTo(section);section[sectionLength]=0;}
        }
        Memory.At("after-parse",this);
    }
    private void Insert(ReadOnlySpan<byte> sectionName,ReadOnlySpan<byte> keyName,ReadOnlySpan<byte> value)
    {
        uint sh=KIniFile.Recovered_Hash(sectionName);IniResourceSection? section=Head,previousSection=null;
        while(section is not null&&section.Hash!=sh){previousSection=section;section=section.Next;}
        if(section is null)
        {
            var node=Arena.Allocate(56);var name=Arena.Allocate(sectionName.Length+1);name.CopyCString(sectionName);node.Dword(unchecked((int)sh));
            section=new(sh,node,name);if(previousSection is null)Head=section;else previousSection.Next=section;Memory.At("after-section-link",this);
        }
        uint kh=KIniFile.Recovered_Hash(keyName);IniResourceKey? key=section.Head,previousKey=null;
        while(key is not null&&key.Hash!=kh){previousKey=key;key=key.Next;}
        if(key is null)
        {
            var node=Arena.Allocate(32);var name=Arena.Allocate(keyName.Length+1);name.CopyCString(keyName);var bytes=Arena.Allocate(value.Length+1);bytes.CopyCString(value);node.Dword(unchecked((int)kh));
            key=new(kh,node,name,bytes);if(previousKey is null)section.Head=key;else previousKey.Next=key;Memory.At("after-key-link",this);
        }
        else{NominalFree(key.Value);var bytes=Arena.Allocate(value.Length+1);key.Value=bytes;bytes.CopyCString(value);Memory.At("after-value-replace",this);}
    }
    internal int SectionExists(ReadOnlySpan<byte> section)
    {uint hash=KIniFile.ResourceSectionHash(section);for(var s=Head;s is not null;s=s.Next)if(s.Hash==hash)return 1;return 0;}
    internal Recovered_ByteResult GetString(ReadOnlySpan<byte> section,ReadOnlySpan<byte> key,byte[]? defaultValue,int capacity)
    {
        Recovered_ByteContract.ValidateCapacity(capacity);uint kh=KIniFile.Recovered_Hash(key),sh=KIniFile.ResourceSectionHash(section);
        for(var s=Head;s is not null;s=s.Next)if(s.Hash==sh)
        {for(var k=s.Head;k is not null;k=k.Next)if(k.Hash==kh)return new(1,Recovered_ByteContract.StringBytes(k.Value.Span[..(k.Value.Length-1)],capacity));break;}
        if(defaultValue is null||capacity>4096)return new(0,[]);return new(0,Recovered_ByteContract.StringBytes(defaultValue,capacity));
    }
}
