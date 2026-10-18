using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.SourceLoop;
namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    private New_DotNetSourceClock? _mobileSourceObservations;
    private New_BoundedSourceFrameClock? _mobileSourceClock;
    private long _mobileSourcePaused;
    internal (bool Enabled,long Paused,New_SourceGateDiagnostics? Gate) MobileSourceLoopDiagnostics
    {get{lock(_gate)return(_mobileOptions?.EnableSourceLoop==true,_mobileSourcePaused,_mobileSourceClock?.Diagnostics);}}
    private IFrameClock CreateMobileFrameClock(MobileBootstrapOptions options)
    {
        if(!options.EnableSourceLoop)return new MobileFrameClock(_time);
        _mobileSourceObservations=new New_DotNetSourceClock(_time);
        _mobileSourceClock=new(_mobileSourceObservations);
        Console.WriteLine(options.EnableSourceMovementBuffer?"NEW source-loop + source movement buffer: one writer; proven walk-demo, bounded-Wander or single-Chase walk callbacks only; observed original drain opportunities and NEW immediate prefix barriers.":"NEW opt-in source-loop: original gate and source0/1000us wait requests; .NET wall/process CPU observations; positive managed consumer domain; transport writer unchanged.");
        return _mobileSourceClock;
    }
    private void RunMobileSourceLoop()
    {
        bool ready=false;
        var loop=new New_SourceLoopPump(_gate,
            ()=>{_stop.Token.ThrowIfCancellationRequested();ready=!_disposed&&PrepareMobileCoreStep();},
            ()=>
            {
                if(ready)return AdvanceMobileCoreStep();
                _mobileSourcePaused++;
                // NEW save/recovery pause: zero core calls and the rejected1ms
                // wait, so a blocked owner never turns into a yield0 retry spin.
                return new(false,_mobileCore!.Frame,TimingModel.ObservedGsGate_NewDotNetSourceClock_BoundedDomain);
            },CompleteMobileCoreStep,new New_DotNetSourceLoopWait(),new(true),PublishSourceMovementOuterReturn);
        loop.Run(_stop.Token);
    }
}
