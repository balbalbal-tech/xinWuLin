using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Channels;

namespace Jianxia2.Shared.SourceWorld;

// NEW opt-in observation only. No protocol, admission, clock or movement authority.
public enum SourceMovementDiagnosticSide { Client, Host }
public enum SourceMovementDiagnosticKind { Queued, SocketWriteCompleted, NotSent, MapBegin, MapRetired, ReconnectBegin, ReconnectConnected, Received, Admitted, Rejected, StoppedUncorrelated }
public enum SourceMovementDiagnosticReason { None, NotConnected, CancelledBeforeWrite, WriteFailed, PeerClosed, ReceiveIo, SendIo, PathSendIo, KeepaliveTimeout, Other, ScopeInvalid, InputInvalid, CapabilityMissing, PathShape, PathInvalid, DistanceLimit, SegmentInvalid, WalkAdmission, StopAdmission, SourceSuffixMissing }
public readonly record struct SourceMovementDiagnosticPoint(double X,double Z);
public sealed record SourceMovementDiagnosticEvent
{
    public SourceMovementDiagnosticSide Side {get;init;}
    public SourceMovementDiagnosticKind Kind {get;init;}
    public SourceMovementDiagnosticReason Reason {get;init;}
    // A process-local transport ordinal, NOT account/character/hero/instance identity.
    public long TransportOrdinal {get;init;}
    public long CommandOrdinal {get;init;}
    public long ScopeEpoch {get;init;}
    public uint MapId {get;init;}
    public ushort Opcode {get;init;}
    public uint SpeedEpoch {get;init;}
    public long Frame {get;init;}
    public int PointCount {get;init;}
    public SourceMovementDiagnosticPoint? Reported {get;init;}
    public SourceMovementDiagnosticPoint? Target {get;init;}
    public SourceMovementDiagnosticPoint? Authority {get;init;}
    public long UnixMilliseconds {get;init;}
    public long MonotonicMilliseconds {get;init;}
}

public static class SourceMovementDiagnostics
{
    public const string EnvironmentVariable="SOURCE_MOVEMENT_DIAGNOSTICS";
    private static readonly bool Requested=Environment.GetEnvironmentVariable(EnvironmentVariable)=="1";
    private static readonly Lazy<SourceMovementDiagnosticBuffer> Buffer=new(()=>new(Console.OpenStandardOutput()));
    public static bool Enabled(bool sourceProfile)=>sourceProfile&&Requested;
    public static void Emit(bool sourceProfile,SourceMovementDiagnosticEvent value)
    {
        if(!Enabled(sourceProfile))return;
        // Observation failures never escape into a transport, world or UI transition.
        try { Buffer.Value.TryPublish(value); } catch(Exception) { }
    }
}

// Enqueue never waits for a writer. A stalled stdout/reader can only drop diagnostics.
// The single background writer and one budget gate cover all facades/peers in a process.
internal sealed class SourceMovementDiagnosticBuffer
{
    internal const int MaximumEvents=512,MaximumUtf8Bytes=1024*1024;
    private static readonly byte[] Prefix=Encoding.UTF8.GetBytes("SOURCE_MOVE_DIAG ");
    private static readonly JsonSerializerOptions Options=new()
    {
        DefaultIgnoreCondition=JsonIgnoreCondition.WhenWritingNull,
        Converters={new JsonStringEnumConverter<SourceMovementDiagnosticSide>(),new JsonStringEnumConverter<SourceMovementDiagnosticKind>(),new JsonStringEnumConverter<SourceMovementDiagnosticReason>()}
    };
    private readonly object _gate=new();
    private readonly Channel<byte[]> _queue=Channel.CreateBounded<byte[]>(new BoundedChannelOptions(128){SingleReader=true,SingleWriter=false,FullMode=BoundedChannelFullMode.Wait});
    private readonly Task _writer;
    private int _events,_bytes,_failed;
    private readonly int _maximumEvents,_maximumBytes;
    internal SourceMovementDiagnosticBuffer(Stream output,int maximumEvents=MaximumEvents,int maximumBytes=MaximumUtf8Bytes)
    {
        if(maximumEvents is <1 or >MaximumEvents||maximumBytes is <1 or >MaximumUtf8Bytes)throw new ArgumentOutOfRangeException(nameof(maximumEvents));
        _maximumEvents=maximumEvents;_maximumBytes=maximumBytes;
        _writer=Task.Run(async()=>
    {
        try {await foreach(var line in _queue.Reader.ReadAllAsync()){await output.WriteAsync(line);await output.FlushAsync();}}
        catch(Exception){Interlocked.Exchange(ref _failed,1);_queue.Writer.TryComplete();}
    });
    }
    internal (int Events,int Bytes,bool Failed) Statistics {get{lock(_gate)return(_events,_bytes,Volatile.Read(ref _failed)!=0);}}
    internal bool TryPublish(SourceMovementDiagnosticEvent value)
    {
        try
        {
            if(Volatile.Read(ref _failed)!=0||!Valid(value))return false;
            static SourceMovementDiagnosticPoint? Round(SourceMovementDiagnosticPoint? p)=>p is{} x?new(Math.Truncate(x.X*1000d)/1000d,Math.Truncate(x.Z*1000d)/1000d):null;
            value=value with {Reported=Round(value.Reported),Target=Round(value.Target),Authority=Round(value.Authority),UnixMilliseconds=DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),MonotonicMilliseconds=(long)(Stopwatch.GetTimestamp()*(1000d/Stopwatch.Frequency))};
            byte[] json=JsonSerializer.SerializeToUtf8Bytes(value,Options);byte[] line=new byte[Prefix.Length+json.Length+1];Prefix.CopyTo(line,0);json.CopyTo(line,Prefix.Length);line[^1]=(byte)'\n';
            lock(_gate)
            {
                if(_events>=_maximumEvents||line.Length>_maximumBytes-_bytes||Volatile.Read(ref _failed)!=0)return false;
                if(!_queue.Writer.TryWrite(line))return false;
                _events++;_bytes+=line.Length;return true;
            }
        }
        catch(Exception){return false;}
    }
    private static bool Valid(SourceMovementDiagnosticEvent e)
    {
        static bool Point(SourceMovementDiagnosticPoint? p)=>p is null||double.IsFinite(p.Value.X)&&double.IsFinite(p.Value.Z)&&Math.Abs(p.Value.X)<=100000&&Math.Abs(p.Value.Z)<=100000;
        return Enum.IsDefined(e.Side)&&Enum.IsDefined(e.Kind)&&Enum.IsDefined(e.Reason)&&e.TransportOrdinal>=0&&e.CommandOrdinal>=0&&e.ScopeEpoch>=0&&e.Frame>=0&&e.PointCount is >=0 and <=4096&&e.MapId is 0 or 8 or 25&&e.Opcode is 0 or 47 or 49&&Point(e.Reported)&&Point(e.Target)&&Point(e.Authority);
    }
    internal Task CompleteForTestAsync(){_queue.Writer.TryComplete();return _writer;}
}
