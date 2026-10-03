using Godot;
using System.Collections.Concurrent;

namespace Jianxia2.Client;

/// <summary>Opt-in map-tour engine diagnostics. Never writes back into the logger.</summary>
public partial class QaEngineLogger : Logger
{
    public readonly ConcurrentQueue<QaEngineDiagnostic> Entries=new();
    public int MaximumEntries {get;init;}=20000;
    private long _errors,_warnings,_seen;
    public long TotalErrors=>Interlocked.Read(ref _errors);
    public long TotalWarnings=>Interlocked.Read(ref _warnings);
    public volatile uint MapId;
    public override void _LogError(string function,string file,int line,string code,string rationale,bool editorNotify,int errorType,Godot.Collections.Array<ScriptBacktrace> scriptBacktraces)
    {
        static string Limit(string text)=>text.Length>1200?text[..1200]:text;
        bool warning=errorType==(int)ErrorType.Warning;
        if(warning)Interlocked.Increment(ref _warnings);else Interlocked.Increment(ref _errors);
        if(Interlocked.Increment(ref _seen)<=MaximumEntries)
            Entries.Enqueue(new(MapId,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),warning?"warning":"error",Limit(code),Limit(rationale),function,file,line));
    }
}
public sealed record QaEngineDiagnostic(uint MapId,long UnixMilliseconds,string Severity,string Code,string Rationale,string Function,string File,int Line);
