using System.Globalization;

namespace Jianxia2.BusinessScripts;

public sealed record IsolateOpenTimeUpdate(string Path,uint BeginDate,uint Before,uint After,
    bool Changed,bool? SaveSucceeded,string? SaveError);

/// <summary>Owned real clock/table/log bindings. Does not execute Isolate phases.</summary>
public sealed class IsolatePhase3Host : IDisposable
{
    private readonly object _gate = new();
    private readonly IsolateOpenTimeStore _openTime;
    private readonly Func<long> _clock;
    private readonly TimeZoneInfo _zone;
    private readonly Action<int,string,int> _writeGsLog;
    private bool _disposed;
    private IsolateOpenTimeUpdate? _lastUpdate;

    // A distinct mutable directory is required by IsolateOpenTimeStore. Callers
    // retain their clock/logger; this adapter exclusively owns its loaded table.
    public IsolatePhase3Host(string originalTable,string runtimeDirectory,
        Action<string> persistenceLog,Action<int,string,int> writeGsLog,
        Func<long>? timeSeconds = null,TimeZoneInfo? localTimeZone = null)
    {
        ArgumentNullException.ThrowIfNull(persistenceLog);
        ArgumentNullException.ThrowIfNull(writeGsLog);
        _writeGsLog=writeGsLog;
        _clock=timeSeconds ?? (()=>DateTimeOffset.UtcNow.ToUnixTimeSeconds());
        _zone=localTimeZone ?? TimeZoneInfo.Local;
        _openTime=IsolateOpenTimeStore.Load(originalTable,runtimeDirectory,persistenceLog,_clock,_zone);
    }

    // Fresh clock read for the original date("%Y%m%d") call. Never changes
    // process timezone and never supplies a constant date to bypass a branch.
    public string DateYmd()
    {
        lock(_gate)
        {
            RequireLive();
            var utc=DateTimeOffset.FromUnixTimeSeconds(_clock());
            long ticks=checked(utc.UtcTicks+_zone.GetUtcOffset(utc).Ticks);
            if(ticks<DateTime.MinValue.Ticks||ticks>DateTime.MaxValue.Ticks)
                throw new ArgumentOutOfRangeException("clock","isolate_local_date_outside_managed_range");
            var local=new DateTime(ticks,DateTimeKind.Unspecified);
            return local.ToString("yyyyMMdd",CultureInfo.InvariantCulture);
        }
    }
    public uint GetOpenTime(string path)
    {lock(_gate){RequireLive();return _openTime.Get(path);}}

    // Return the original changed result even on a logged persistence failure.
    // The receipt distinguishes an attempted save from an unchanged lookup;
    // an unchanged call never borrows a previous successful save result.
    public bool UpdateOpenTime(string path,uint beginDate)
    {
        lock(_gate)
        {
            RequireLive();_lastUpdate=null;
            uint before=_openTime.Get(path);
            bool changed=_openTime.Update(path,beginDate);
            _lastUpdate=new(path,beginDate,before,_openTime.Get(path),changed,
                changed?_openTime.LastSaveSucceeded:null,changed?_openTime.LastSaveError:null);
            return changed;
        }
    }
    public IsolateOpenTimeUpdate? LastUpdate
    {get{lock(_gate){RequireLive();return _lastUpdate;}}}
    public void WriteGsLog(int category,string text,int flag)
    {
        ArgumentNullException.ThrowIfNull(text);
        lock(_gate){RequireLive();_writeGsLog(category,text,flag);}
    }
    private void RequireLive()=>ObjectDisposedException.ThrowIf(_disposed,this);
    public void Dispose()
    {lock(_gate){if(_disposed)return;_disposed=true;_openTime.Dispose();_lastUpdate=null;}}
}
