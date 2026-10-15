namespace Recovered.GS.Configuration;

public enum New_AntiPlugLoadState { Constructed, Loading, DisabledLoaded, UnsupportedEnabled, Failed }
public readonly record struct New_AntiPlugBaseSnapshot(int PrisonTimeFactorAt8b8,int SayIntervalFramesAt8ac,int SwitchAt18,New_AntiPlugLoadState LoadState);

/// Finite real configuration owner. Only the three fields reached before the
/// source disabled return are represented. No synthetic full 2240-byte object.
public sealed class Recovered_AntiPlugConfiguration
{
    private readonly object gate=new();
    // Explicit zero stores in source ctor8fd814, not proof of loaded configuration.
    private int prisonTimeFactor, sayIntervalFrames, enabled;
    private New_AntiPlugLoadState state=New_AntiPlugLoadState.Constructed;
    public New_AntiPlugBaseSnapshot Inspect()
    {lock(gate)return new(prisonTimeFactor,sayIntervalFrames,enabled,state);}

    /// NEW filesystem boundary: missing/unreadable/invalid bytes throw and never
    /// qualify this owner. Native8fda50 instead logs and returns0 on open failure.
    public void LoadDisabledFile(string path)
    {
        ArgumentNullException.ThrowIfNull(path);
        lock(gate)
        {
            state=New_AntiPlugLoadState.Loading;
            try { Initialize(new KIniFile(File.ReadAllBytes(path))); }
            catch { if(state!=New_AntiPlugLoadState.UnsupportedEnabled)state=New_AntiPlugLoadState.Failed;throw; }
        }
    }

    /// Same read/write order as8fdacd..8fdba8. Reached writes survive failure.
    public void Initialize(KIniFile actualIni)
    {
        ArgumentNullException.ThrowIfNull(actualIni);
        lock(gate)
        {
            state=New_AntiPlugLoadState.Loading;
            try
            {
                prisonTimeFactor=actualIni.Recovered_GetInteger("base"u8,"prisontimefactor"u8,1440).Value;
                int seconds=actualIni.Recovered_GetInteger("base"u8,"saytimeinterval"u8,30).Value;
                sayIntervalFrames=unchecked(seconds*18);
                enabled=actualIni.Recovered_GetInteger("base"u8,"switch"u8,0).Value;
                if(enabled!=0)
                {
                    state=New_AntiPlugLoadState.UnsupportedEnabled;
                    throw new NotSupportedException("AntiPlug enabled loaders 8fdc74/8fe51e/8fe65e/8fe9da and 90c7fc are mandatory and unavailable.");
                }
                state=New_AntiPlugLoadState.DisabledLoaded;
            }
            catch { if(state!=New_AntiPlugLoadState.UnsupportedEnabled)state=New_AntiPlugLoadState.Failed;throw; }
        }
    }

    /// Qualified read for a future WorldSet provider. NEW gate prevents constructor
    /// zero or failed load from masquerading as the actual source disabled service.
    public int ReadLoadedSwitch8fe8dc()
    {
        lock(gate)
        {
            if(state!=New_AntiPlugLoadState.DisabledLoaded)throw new InvalidOperationException("AntiPlug configuration has not completed the supported source load branch.");
            return enabled;
        }
    }
}
