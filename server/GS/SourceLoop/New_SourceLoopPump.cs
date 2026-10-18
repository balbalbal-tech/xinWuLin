using Jianxia2.Server.GS.Lifecycle;
namespace Jianxia2.Server.GS.SourceLoop;

public sealed record New_SourceLoopOptions(bool Enabled=false);
public interface IExternal_SourceLoopWait
{
    void Wait(int requestedMicroseconds,CancellationToken cancellationToken);
}
/// <summary>NEW cross-platform request bridge.0 yields a scheduling slice;1000
/// requests a cancellation-aware1ms wait. Actual OS delay/resolution is not exact.</summary>
public sealed class New_DotNetSourceLoopWait : IExternal_SourceLoopWait
{
    public void Wait(int requestedMicroseconds,CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        switch(requestedMicroseconds)
        {
            case 0: Thread.Sleep(0);break;
            case 1000: cancellationToken.WaitHandle.WaitOne(1);break;
            default:throw new ArgumentOutOfRangeException(nameof(requestedMicroseconds));
        }
        cancellationToken.ThrowIfCancellationRequested();
    }
}

/// <summary>NEW injectable loop ownership, using observed source ordering:
/// one message phase, one core Breathe, accepted tail, release gate,0/1000 wait.
/// It does not implement the original network flush or select a production clock.</summary>
public sealed class New_SourceLoopPump
{
    private readonly object gate;
    private readonly Action receivePhase;
    private readonly Func<CoreBreatheResult> coreStep;
    private readonly Action<CoreBreatheResult> acceptedTail;
    private readonly IExternal_SourceLoopWait wait;
    private readonly New_SourceLoopOptions options;
    private int executing;
    private readonly Action<CoreBreatheResult>? normalAcceptedReturn;
    public New_SourceLoopPump(object gate,Action receivePhase,Func<CoreBreatheResult> coreStep,
        Action<CoreBreatheResult> acceptedTail,IExternal_SourceLoopWait wait,New_SourceLoopOptions? options=null,Action<CoreBreatheResult>? normalAcceptedReturn=null)
    {
        ArgumentNullException.ThrowIfNull(gate);ArgumentNullException.ThrowIfNull(receivePhase);
        ArgumentNullException.ThrowIfNull(coreStep);ArgumentNullException.ThrowIfNull(acceptedTail);ArgumentNullException.ThrowIfNull(wait);
        this.gate=gate;this.receivePhase=receivePhase;this.coreStep=coreStep;this.acceptedTail=acceptedTail;this.wait=wait;
        this.options=options??new();this.normalAcceptedReturn=normalAcceptedReturn;
    }
    public CoreBreatheResult Step(CancellationToken cancellationToken=default)
    {
        if(!options.Enabled)throw new InvalidOperationException("NEW source loop is disabled");
        if(Interlocked.CompareExchange(ref executing,1,0)!=0)throw new InvalidOperationException("NEW source loop cannot overlap or reenter");
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            CoreBreatheResult result;
            // NEW cancellable monitor acquisition: a contended owner cannot
            // trap shutdown in an uninterruptible Monitor.Enter or busy spin.
            bool lockTaken=false;
            try
            {
                while(!lockTaken)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    Monitor.TryEnter(gate,1,ref lockTaken);
                }
                cancellationToken.ThrowIfCancellationRequested();
                receivePhase();
                cancellationToken.ThrowIfCancellationRequested();
                result=coreStep(); // Exactly once. Catch-up happens on a later Step.
                if(result.Advanced)acceptedTail(result);
            }
            finally { if(lockTaken)Monitor.Exit(gate); }
            // Only a normal accepted main/tail return reaches this hook. It is
            // outside the main gate, before the original accepted0us wait.
            cancellationToken.ThrowIfCancellationRequested();
            if(result.Advanced)normalAcceptedReturn?.Invoke(result);
            // There is no wait, sleep, or await while holding this gate.
            cancellationToken.ThrowIfCancellationRequested();
            wait.Wait(result.Advanced?0:1000,cancellationToken);
            return result;
        }
        finally { Volatile.Write(ref executing,0); }
    }
    public void Run(CancellationToken cancellationToken)
    {
        while(true){cancellationToken.ThrowIfCancellationRequested();Step(cancellationToken);}
    }
}
