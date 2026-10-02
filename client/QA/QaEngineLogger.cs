using Godot;
using System.Collections.Concurrent;

namespace Jianxia2.Client;

/// <summary>Opt-in map-tour engine diagnostics. Never writes back into the logger.</summary>
public partial class QaEngineLogger : Logger
{
    public readonly ConcurrentQueue<QaEngineDiagnostic> Entries=new();
    public volatile uint MapId;
    public override void _LogError(string function,string file,int line,string code,string rationale,bool editorNotify,int errorType,Godot.Collections.Array<ScriptBacktrace> scriptBacktraces)
    {
        static string Limit(string text)=>text.Length>1200?text[..1200]:text;
        Entries.Enqueue(new(MapId,DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(),errorType== (int)ErrorType.Warning?"warning":"error",Limit(code),Limit(rationale),function,file,line));
    }
}
public sealed record QaEngineDiagnostic(uint MapId,long UnixMilliseconds,string Severity,string Code,string Rationale,string Function,string File,int Line);
