using System.Buffers.Binary;
using System.Security.Cryptography;

namespace Jianxia2.Server.GS.FixedNpcEntry;

public enum Recovered_FixedNpcByteEvidence
{
    Unknown, ExplicitPrior, CompleteRecordReadAt6ce544, CompleteTailReadAt6ce582,
    TerminatorAt6ce590, OverlongClearAt6ce5c7, EmptyLookupClearAt6ce5be
}
public readonly record struct Recovered_FixedNpcByteObservation(byte? Value, Recovered_FixedNpcByteEvidence Evidence);

/// <summary>Actual held 80+128-byte record workspace with explicit knowledge. A fresh managed
/// zero backing array is NOT an observation of the original uninitialized stack contents.</summary>
public sealed class Recovered_FixedNpcRecordWorkspace
{
    public const int Extent = 208;
    private readonly byte[] data = new byte[Extent];
    private readonly Recovered_FixedNpcByteEvidence[] evidence = new Recovered_FixedNpcByteEvidence[Extent];
    internal long Version;
    private Recovered_FixedNpcRecordWorkspace() { }
    public static Recovered_FixedNpcRecordWorkspace NewUnknownPrior() => new();
    public static Recovered_FixedNpcRecordWorkspace NewExplicitPrior(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length != Extent) throw new ArgumentException("Explicit prior must cover the exact 208-byte workspace.");
        var result = new Recovered_FixedNpcRecordWorkspace(); bytes.CopyTo(result.data);
        Array.Fill(result.evidence, Recovered_FixedNpcByteEvidence.ExplicitPrior); return result;
    }
    public Recovered_FixedNpcByteObservation ReadByte(int offset)
    {
        if (offset < 0 || offset >= Extent) throw new ArgumentOutOfRangeException(nameof(offset));
        var e = evidence[offset];return new(e == Recovered_FixedNpcByteEvidence.Unknown ? null : data[offset], e);
    }
    public Recovered_FixedNpcByteObservation[] CopyObservations()
        => Enumerable.Range(0, Extent).Select(ReadByte).ToArray();
    public bool TryCopyKnownRange(int offset, int count, out byte[]? bytes)
    {
        if (offset < 0 || count < 0 || offset > Extent || count > Extent - offset) throw new ArgumentOutOfRangeException(nameof(offset));
        for (int i=offset;i<offset+count;i++)
            if (evidence[i]==Recovered_FixedNpcByteEvidence.Unknown) { bytes=null;return false; }
        bytes = data.AsSpan(offset,count).ToArray();return true;
    }
    public bool TryCopyKnownCString(int offset, int capacity, out byte[]? bytes)
    {
        if (offset < 0 || capacity < 1 || offset > Extent || capacity > Extent - offset) throw new ArgumentOutOfRangeException(nameof(offset));
        for (int i=0;i<capacity;i++)
        {
            if (evidence[offset+i] == Recovered_FixedNpcByteEvidence.Unknown) { bytes=null;return false; }
            if (data[offset+i] == 0) { bytes=data.AsSpan(offset,i).ToArray();return true; }
        }
        bytes=null;return false; //No invented terminator or scan beyond the represented interval.
    }
    internal void Write(int at, ReadOnlySpan<byte> bytes, Recovered_FixedNpcByteEvidence kind)
    {
        bytes.CopyTo(data.AsSpan(at));evidence.AsSpan(at,bytes.Length).Fill(kind);Version=checked(Version+1);
    }
    internal ushort ScriptLength => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(78));
    internal byte ScriptFirstByte => data[80];
}

/// <summary>NEW owned, stable successful-read observation cursor. It is not a native IFile or
/// permission to open a file. Insufficient observations do not imply partial native reads.</summary>
public sealed class New_ObservedNpcRecordCursor
{
    public const int MaximumObservationBytes = 8 * 1024 * 1024;
    private readonly byte[] bytes;
    internal long Version;
    public int Position { get; private set; }
    public int Length => bytes.Length;
    public string ObservationId { get; }
    public string ContentSha256 { get; }
    public New_ObservedNpcRecordCursor(ReadOnlySpan<byte> observedBytes, int explicitPosition, string observationId)
    {
        if (observedBytes.Length > MaximumObservationBytes) throw new ArgumentException("NEW observed-byte budget exceeded.");
        if (explicitPosition < 0 || explicitPosition > observedBytes.Length) throw new ArgumentOutOfRangeException(nameof(explicitPosition));
        if (string.IsNullOrWhiteSpace(observationId) || observationId.Length > 256) throw new ArgumentException("Bounded observation label required.");
        bytes=observedBytes.ToArray();Position=explicitPosition;ObservationId=observationId;
        ContentSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    }
    internal bool HasCompleteRead(int count) => count <= bytes.Length-Position;
    internal ReadOnlySpan<byte> Observe(int count) => bytes.AsSpan(Position,count);
    internal void AdvanceCompleteRead(int count) { Position=checked(Position+count);Version=checked(Version+1); }
}

public enum Recovered_FixedNpcEntryPhase
{
    ReadRecordAt6ce544, CheckLengthAt6ce546, ReadTailAt6ce582, WriteTerminatorAt6ce590,
    CheckScriptAt6ce5b0, ClearEmptyScriptAt6ce5be,
    PendingRegistryLookupAt6ce5b0, PendingNameReplacementAt6ce5fc, NewInsufficientReadObservation
}
public sealed record Recovered_FixedNpcEntrySnapshot(Recovered_FixedNpcEntryPhase Phase,
    int WorldField08Operand, int ObservedHeaderCount, int ObservedLoopIndex,
    int InitialCursorPosition, int CursorPosition, ushort? RawScriptLengthAt78,
    int CompletedReadCalls, int ObservedBytesConsumed, int? OriginalScriptValidationReturn,
    int? LastCompletedSourceCheckpoint, int? UnsupportedReadCallAddress,
    string ObservationId, string ObservationSha256);

/// <summary>Finite positive-loop record-read prefix. It does not increment the original loop
/// index, substitute registry contents, replace names, call AddNpc, or claim an NPC was created.</summary>
public sealed class Recovered_FixedNpcEntry
{
    private readonly New_ObservedNpcRecordCursor cursor;
    private readonly Recovered_FixedNpcRecordWorkspace workspace;
    private long cursorVersion, workspaceVersion;
    private readonly int initialPosition, world08, headerCount, loopIndex;
    private int readCalls, observedCursorPosition;
    private ushort? scriptLength;
    private int? scriptReturn, checkpoint, unsupported;
    public Recovered_FixedNpcEntryPhase Phase { get; private set; } = Recovered_FixedNpcEntryPhase.ReadRecordAt6ce544;
    public bool IsTerminal => Phase >= Recovered_FixedNpcEntryPhase.PendingRegistryLookupAt6ce5b0;
    public Recovered_FixedNpcEntrySnapshot Snapshot => new(Phase,world08,headerCount,loopIndex,
        initialPosition,observedCursorPosition,scriptLength,readCalls,observedCursorPosition-initialPosition,
        scriptReturn,checkpoint,unsupported,cursor.ObservationId,cursor.ContentSha256);
    private Recovered_FixedNpcEntry(New_ObservedNpcRecordCursor observedCursor,
        Recovered_FixedNpcRecordWorkspace heldWorkspace,int rawWorld08,int observedHeaderCount,int observedLoopIndex)
    {
        cursor=observedCursor;workspace=heldWorkspace;world08=rawWorld08;headerCount=observedHeaderCount;
        loopIndex=observedLoopIndex;initialPosition=cursor.Position;observedCursorPosition=cursor.Position;
        cursorVersion=cursor.Version;workspaceVersion=workspace.Version;
    }
    public static Recovered_FixedNpcEntry Recovered_BeginAt6ce51e(New_ObservedNpcRecordCursor observedCursor,
        Recovered_FixedNpcRecordWorkspace heldWorkspace, int worldField08Operand, int observedHeaderCount, int observedLoopIndex)
    {
        ArgumentNullException.ThrowIfNull(observedCursor);ArgumentNullException.ThrowIfNull(heldWorkspace);
        //The preceding source SETG is signed32. These are explicit observations, not parsed metadata authority.
        if (observedHeaderCount <= 0 || observedLoopIndex < 0 || observedLoopIndex >= observedHeaderCount)
            throw new ArgumentException("NEW admission requires the explicitly observed positive signed loop condition.");
        return new(observedCursor,heldWorkspace,worldField08Operand,observedHeaderCount,observedLoopIndex);
    }
    public Recovered_FixedNpcEntrySnapshot Recovered_Advance()
    {
        //NEW exclusive-use/stale guards. They do not implement native stack aliasing or concurrent access.
        if (cursor.Version!=cursorVersion || workspace.Version!=workspaceVersion)
            throw new InvalidOperationException("NEW stale operation: cursor or workspace changed through another record observation.");
        if (IsTerminal) return Snapshot;
        if (cursor.Version==long.MaxValue || workspace.Version==long.MaxValue)
            throw new InvalidOperationException("NEW observation-version bound reached before writes.");
        switch(Phase)
        {
            case Recovered_FixedNpcEntryPhase.ReadRecordAt6ce544:
                if (!ReadComplete(80,0,Recovered_FixedNpcByteEvidence.CompleteRecordReadAt6ce544,0x6ce544)) break;
                checkpoint=0x6ce544;Phase=Recovered_FixedNpcEntryPhase.CheckLengthAt6ce546;break;
            case Recovered_FixedNpcEntryPhase.CheckLengthAt6ce546:
                scriptLength=workspace.ScriptLength;
                if (scriptLength>127)
                {
                    workspace.Write(80,[0],Recovered_FixedNpcByteEvidence.OverlongClearAt6ce5c7);
                    checkpoint=0x6ce5c7;Phase=Recovered_FixedNpcEntryPhase.PendingNameReplacementAt6ce5fc;
                }
                else {checkpoint=0x6ce551;Phase=Recovered_FixedNpcEntryPhase.ReadTailAt6ce582;}
                break;
            case Recovered_FixedNpcEntryPhase.ReadTailAt6ce582:
                //Even length0 reaches the original virtual read call; its successful observation consumes0.
                if (!ReadComplete(scriptLength!.Value,80,Recovered_FixedNpcByteEvidence.CompleteTailReadAt6ce582,0x6ce582)) break;
                checkpoint=0x6ce582;Phase=Recovered_FixedNpcEntryPhase.WriteTerminatorAt6ce590;break;
            case Recovered_FixedNpcEntryPhase.WriteTerminatorAt6ce590:
                workspace.Write(80+scriptLength!.Value,[0],Recovered_FixedNpcByteEvidence.TerminatorAt6ce590);
                checkpoint=0x6ce590;Phase=Recovered_FixedNpcEntryPhase.CheckScriptAt6ce5b0;break;
            case Recovered_FixedNpcEntryPhase.CheckScriptAt6ce5b0:
                if (workspace.ScriptFirstByte!=0) Phase=Recovered_FixedNpcEntryPhase.PendingRegistryLookupAt6ce5b0;
                else
                {
                    //6f654c's exact non-null empty-string branch returns0 without reading the registry pointer.
                    scriptReturn=0;checkpoint=0x6ce5b0;Phase=Recovered_FixedNpcEntryPhase.ClearEmptyScriptAt6ce5be;
                }
                break;
            case Recovered_FixedNpcEntryPhase.ClearEmptyScriptAt6ce5be:
                workspace.Write(80,[0],Recovered_FixedNpcByteEvidence.EmptyLookupClearAt6ce5be);
                checkpoint=0x6ce5be;Phase=Recovered_FixedNpcEntryPhase.PendingNameReplacementAt6ce5fc;break;
            default:throw new InvalidOperationException("Unsupported entry phase.");
        }
        observedCursorPosition=cursor.Position;cursorVersion=cursor.Version;workspaceVersion=workspace.Version;return Snapshot;
    }
    public Recovered_FixedNpcEntrySnapshot Recovered_RunToBoundary()
    { while(!IsTerminal) Recovered_Advance();return Recovered_Advance(); }
    private bool ReadComplete(int length,int workspaceOffset,Recovered_FixedNpcByteEvidence evidence,int callAddress)
    {
        if (!cursor.HasCompleteRead(length))
        {
            //NEW stop BEFORE the unobserved virtual call: no partial copy, no tail consumption,
            //no inferred backend return. Earlier completed record/cursor effects remain held.
            unsupported=callAddress;Phase=Recovered_FixedNpcEntryPhase.NewInsufficientReadObservation;return false;
        }
        workspace.Write(workspaceOffset,cursor.Observe(length),evidence);cursor.AdvanceCompleteRead(length);readCalls++;return true;
    }
}
