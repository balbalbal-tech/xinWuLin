using System;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
internal sealed partial class NewMapScopedFieldAiController
{
    internal bool TryGetCueAgeMilliseconds(NewFieldAiStrike observation,out int age)
    {
        lock(gate)
        {
            age=0;if(!Clock(out long now)||observation.ConsumedAtMilliseconds is not long consumed||
                observation.InstanceId!=instanceId||observation.MapId!=mapId||observation.MapEpoch!=mapEpoch||
                observation.ConnectionGeneration!=connectionGeneration||observation.CharacterId!=characterId||consumed<0||consumed>now)return false;
            long elapsed=now-consumed+1;if(elapsed>250)return false;age=(int)elapsed;return true;
        }
    }
    private bool Clock(out long now)
    {
        now=0;if(retired||busy)return false;
        try
        {
            busy=true;long timestamp=clock.GetTimestamp();
            if(timestamp<lastTimestamp){Retire();return false;}
            double elapsed=clock.GetElapsedTime(started,timestamp).TotalMilliseconds;
            if(!double.IsFinite(elapsed)||elapsed<0||elapsed>315_360_000_000L){Retire();return false;}
            lastTimestamp=timestamp;now=(long)elapsed;return true;
        }
        catch{Retire();return false;}
        finally{busy=false;}
    }
}
