using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
    // Terminal, opt-in lifecycle. Never reopened by Connect or ordinary Fail.
    // Godot producers and their continuations run on the owning main thread;
    // GameConnection separately fences concurrent writers under its own lock.
    private bool gracefulExitStarted;
    private int gracefulMainThread,gracefulReceiveGeneration;
    private GameConnection? gracefulTransport;
    private Task<ConnectionGracefulCloseReceipt>? gracefulExitTask;
    private readonly object gracefulCallbackGate=new();
    private int gracefulCallbackCount;
    private TaskCompletionSource<bool> gracefulCallbacksEmpty=CompletedGracefulCallbacks();
    public ConnectionGracefulCloseReceipt? GracefulExitTransportReceipt {get;private set;}
    public bool GracefulExitStarted=>gracefulExitStarted;
    public long GracefulExitMonotonicMilliseconds=>connection.MonotonicMilliseconds;
    public string? GracefulExitApplicationFault {get;private set;}

    // Caller must pass its EXISTING absolute budget, not grant a new timeout.
    // Transport success alone is neither Main PASS nor Store commit evidence.
    public Task<ConnectionGracefulCloseReceipt> BeginGracefulExit(long deadlineMilliseconds)
    {
        if(System.Environment.CurrentManagedThreadId!=gracefulMainThread||!IsInsideTree())
            throw new InvalidOperationException("graceful_exit_requires_main_thread");
        if(gracefulExitTask is not null)return gracefulExitTask;
        if(gracefulExitStarted)throw new InvalidOperationException("graceful_exit_initialization_failed");
        if(exiting||connecting)throw new InvalidOperationException("graceful_exit_not_connected_lifecycle");
        long now=connection.MonotonicMilliseconds;
        if(deadlineMilliseconds<=now||deadlineMilliseconds-now>85000)
            throw new ArgumentOutOfRangeException(nameof(deadlineMilliseconds));
        gracefulTransport=connection;
        gracefulReceiveGeneration=connection.CaptureReceiveLease().Generation;
        lock(gracefulCallbackGate)gracefulExitStarted=true;
        ready=false;
        // Do not Close/Invalidate/Retire views: those can issue real Cancel/ACK.
        // Disable every descendant, including nodes overriding inherited mode.
        foreach(Node child in GetChildren())FreezeGracefulDescendant(child);
        SetProcessInput(false);SetProcessUnhandledInput(false);SetProcessUnhandledKeyInput(false);
        // This call installs the generation writer fence synchronously before
        // its first await. The reader remains owned by the same transport.
        Task callbacks;
        lock(gracefulCallbackGate)callbacks=gracefulCallbacksEmpty.Task;
        // Internal overload waits this exact pre-existing callback barrier AFTER
        // writer completion but BEFORE FIN, retaining normal Connected checks.
        // No callback includes this close task; new producers are already fenced.
        var transportClose=gracefulTransport.QuiesceAndDrainAsync(gracefulReceiveGeneration,deadlineMilliseconds,callbacks);
        gracefulExitTask=CompleteGracefulExit(transportClose,callbacks,deadlineMilliseconds);
        return gracefulExitTask;
    }
    private static void FreezeGracefulDescendant(Node node)
    {
        node.ProcessMode=ProcessModeEnum.Disabled;
        node.SetProcessInput(false);node.SetProcessUnhandledInput(false);node.SetProcessUnhandledKeyInput(false);
        if(node is Control control)control.MouseFilter=Control.MouseFilterEnum.Ignore;
        if(node is BaseButton button)button.Disabled=true;
        foreach(Node child in node.GetChildren())FreezeGracefulDescendant(child);
    }
    private void TickGracefulExit()
    {
        // No Notices -> Fail, no gameplay dispatch, no ACK, no owner refresh.
        // Bounded terminal sink only; no claim that tail packets were applied.
        gracefulTransport?.DiscardClosingIncoming(gracefulReceiveGeneration);
    }
    private void RecordGracefulApplicationFault(string reason)
    {GracefulExitApplicationFault??=reason;}
    private bool RejectGracefulBusinessEntry()
    {
        if(!gracefulExitStarted)return false;
        RecordGracefulApplicationFault("business_request_after_graceful_fence");return true;
    }
    private void RequireGracefulBusinessOpen()
    {if(RejectGracefulBusinessEntry())throw new ConnectionClosingException();}
    private async Task GuardBusinessSend(Func<Task> send)
    {
        using var callback=TrackGracefulBusinessCallback();
        RequireGracefulBusinessOpen();
        try{await send();}
        catch(Exception e)
        {if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_business_send_failed:"+e.GetType().Name);throw;}
    }
    private static TaskCompletionSource<bool> CompletedGracefulCallbacks()
    {var done=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);done.SetResult(true);return done;}
    private sealed class GracefulCallbackScope(NewConfiguredWorldMain owner):IDisposable
    {
        private bool disposed;
        public void Dispose()
        {
            lock(owner.gracefulCallbackGate)
            {if(disposed)return;disposed=true;if(--owner.gracefulCallbackCount==0)owner.gracefulCallbacksEmpty.TrySetResult(true);}
        }
    }
    private sealed class RejectedGracefulCallbackScope:IDisposable
    {internal static readonly RejectedGracefulCallbackScope Instance=new();public void Dispose(){}}
    private IDisposable TrackGracefulBusinessCallback()
    {
        lock(gracefulCallbackGate)
        {
            // Closing entries may be rejected/logged, never added behind the
            // already captured barrier or admitted as new business work.
            if(gracefulExitStarted)return RejectedGracefulCallbackScope.Instance;
            if(gracefulCallbackCount++==0)gracefulCallbacksEmpty=new(TaskCreationOptions.RunContinuationsAsynchronously);
            return new GracefulCallbackScope(this);
        }
    }
    private async Task<ConnectionGracefulCloseReceipt> CompleteGracefulExit(Task<ConnectionGracefulCloseReceipt> transportClose,Task callbacks,long deadline)
    {
        var receipt=await transportClose;
        GracefulExitTransportReceipt=receipt;
        try
        {
            long remaining=deadline-gracefulTransport!.MonotonicMilliseconds;
            if(remaining<=0)throw new TimeoutException("graceful_main_callback_deadline");
            await callbacks.WaitAsync(TimeSpan.FromMilliseconds(remaining));
            if(gracefulTransport.MonotonicMilliseconds>=deadline)throw new TimeoutException("graceful_main_callback_deadline_after_wait");
        }
        catch(Exception e)
        {RecordGracefulApplicationFault("graceful_main_callback_failure:"+e.GetType().Name);throw;}
        return receipt; // AppFault remains an independent mandatory QA gate.
    }
    private void ExitGracefulTree()
    {
        // Normal _ExitTree behavior is unchanged outside this opt-in branch.
        // Premature quit aborts, never manufactures a graceful receipt.
        if(gracefulExitTask?.IsCompletedSuccessfully!=true||!gracefulExitTask.Result.Success)
            RecordGracefulApplicationFault("tree_exit_before_successful_transport_close");
        exiting=true;
        connection.Dispose();
        presentation?.Clear();SourceModelLoader.Clear();
    }
}
