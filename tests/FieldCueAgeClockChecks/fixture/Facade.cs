using System;
namespace XinWuLin.All31SourceMonsters
{
    // Controlled inert identity type. No registry, resource or Core operation.
    internal sealed class MonsterRow { }
}
namespace Jianxia2.BusinessHost.ConfiguredWorld
{
    // Controlled state fixture, not the production constructor/Core/Host.
    internal sealed partial class NewMapScopedFieldAiController
    {
        private readonly object gate=new();
        private readonly TimeProvider clock;
        private readonly long started,connectionGeneration=11,mapEpoch=7;
        private readonly uint mapId=3;
        private readonly string instanceId="fixture-instance",characterId="fixture-char";
        private long lastTimestamp;
        private bool retired,busy;
        internal int RetireCalls { get; private set; }
        internal bool BusyForCheck=>busy;
        internal long LastTimestampForCheck=>lastTimestamp;
        internal bool RetiredForCheck=>retired;
        internal NewMapScopedFieldAiController(TimeProvider time)
        {
            clock=time;started=clock.GetTimestamp();lastTimestamp=started;
        }
        // Deliberate observable double. Real windup/slot/aggro cleanup is not executed.
        private void Retire(){retired=true;RetireCalls++;}
    }
}
