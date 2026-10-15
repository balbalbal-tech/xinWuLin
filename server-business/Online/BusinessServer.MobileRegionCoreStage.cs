using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // NEW bounded mobile scheduler at the actual Core MainLoop call point.
    // This is not a recovered WorldSet prefix, readiness proof or full world implementation.
    private sealed class NewMobileRegionCoreStage(BusinessServer owner) : ICoreWorldSet
    {
        public void MsgLoop(FrameContext context)
        {
            RequireCurrentCoreContext(context);
            // Existing mobile EMPTY MsgLoop policy retained; original WorldSet MsgLoop is unrestored.
        }

        public void MainLoop(FrameContext context, IFrameClock clock)
        {
            RequireCurrentCoreContext(context);
            if (!ReferenceEquals(clock, owner._mobileClock))
                throw new InvalidOperationException("mobile_region_core_clock_mismatch");
            var frame = AcceptedCoreFrame.FromCoreStage(context);
            owner._mobileAcceptedFrames++;
            // NEW bounded scheduling of the recovered time24 write prefix,
            // before per-map visits. Full WorldSet prerequisites and localtime
            // continuations remain unrestored; this does not qualify them.
            owner.SampleMobileGlobalTime24();
            // Existing NEW fixed map order is retained. No synthetic source prefix callbacks.
            if (owner._mobileOrdinaryMaps is {} maps)
                foreach (var entry in maps.InMapOrder) owner.VisitMobileRegion(entry.Sampler, frame);
            else owner.VisitMobileRegion(owner._mobileSampler!, frame);
        }

        private void RequireCurrentCoreContext(FrameContext context)
        {
            if (!Monitor.IsEntered(owner._gate) || owner._mobileCore is null ||
                context.Frame != owner._mobileCore.Frame || context.Frame < 1)
                throw new InvalidOperationException("mobile_region_core_context_not_current");
        }
    }
}
