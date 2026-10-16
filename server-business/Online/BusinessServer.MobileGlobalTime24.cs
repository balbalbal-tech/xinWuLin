using Jianxia2.Server.GS.WorldSetTime24;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private New_CachedWorldSetTime24? _mobileGlobalTime24;
    // One Host-lifetime cache across all maps. The TimeProvider Unix-seconds
    // observation is an explicit NEW time(NULL) binding, never Core.Frame,
    // elapsed milliseconds, a per-Player observation or an invented zero.
    private void SampleMobileGlobalTime24()
    {
        if(!Monitor.IsEntered(_gate)||_mobileCore is null)throw new InvalidOperationException("mobile_time24_core_scope");
        _mobileGlobalTime24??=new(()=>checked((uint)_mobileCore.Frame),()=>_time.GetUtcNow().ToUnixTimeSeconds());
        long? full=_mobileGlobalTime24.SampleAtWorldSetPoint();
        // A repeated second is still a new original frame&15 sampling point.
        if(full is {} saved)_mobileOriginalTimeChain?.Advance(saved,checked((uint)_mobileCore.Frame));
    }
    internal uint ReadMobileGlobalTime24()
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            return (_mobileGlobalTime24??throw new InvalidOperationException("worldset_time24_not_yet_sampled")).ReadCurrentRaw24();
        }
    }
    internal long? MobileGlobalTime24FullSample {get{lock(_gate)return _mobileGlobalTime24?.LastFullTimeSample;}}
}
