using System.Net.Sockets;
namespace Jianxia2.Client.Networking;

public enum ConnectionGracefulCloseOutcome
{ GracefullyClosed, Unsupported, TimedOut, Cancelled, WriteFailed, ReadFailed, GenerationRetired, PeerClosedEarly }
public sealed record ConnectionGracefulCloseReceipt(int Generation,ConnectionGracefulCloseOutcome Outcome,long AdmittedWrites,long CompletedWrites,long RejectedAfterFence,bool SendHalfClosed,bool CleanPeerEof,string Reason)
{ public bool Success=>Outcome==ConnectionGracefulCloseOutcome.GracefullyClosed; }
public sealed class ConnectionClosingException : InvalidOperationException
{ public ConnectionClosingException():base("connection_write_admission_closed"){} }

public sealed partial class GameConnection
{
    // Every field except the TCS is protected by _lifecycleGate. State belongs
    // to a single transport generation, never a reusable connection facade.
    private sealed class GenerationWrites(int generation,Stream stream,CancellationTokenSource cancel,TcpClient? client)
    {
        public readonly int Generation=generation;
        public readonly Stream Stream=stream;
        public readonly CancellationTokenSource Cancel=cancel;
        public readonly TcpClient? Client=client;
        public long Admitted,Completed,Pending,Rejected;
        public bool Closing,HalfClosed,CleanEof;
        public string? Failure;
        public ConnectionGracefulCloseOutcome FailureOutcome;
        public TaskCompletionSource<bool> Empty=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public readonly TaskCompletionSource<bool> ReadEnded=new(TaskCreationOptions.RunContinuationsAsynchronously);
        public Task<ConnectionGracefulCloseReceipt>? CloseTask;
        public Task PathTail=Task.CompletedTask; // _pathOrder protects this generation-only FIFO.
    }
    private GenerationWrites? _writes;
    public long MonotonicMilliseconds=>_milliseconds();
    public bool IsClosingGeneration(int generation)
    {lock(_lifecycleGate)return _writes is{} w&&w.Generation==generation&&w.Closing;}

    private GenerationWrites? AdmitWrite()
    {
        lock(_lifecycleGate)
        {
            var w=_writes;
            if(w is not null&&w.Generation==_generation&&w.Closing){w.Rejected++;throw new ConnectionClosingException();}
            if(w is null||w.Generation!=_generation||_stream is null||_cancel is null||_cancel.IsCancellationRequested)return null;
            if(w.Pending++==0)w.Empty=new(TaskCreationOptions.RunContinuationsAsynchronously);
            w.Admitted++;return w;
        }
    }
    private static void FailWrites(GenerationWrites w,ConnectionGracefulCloseOutcome outcome,string reason)
    {if(w.Failure is null){w.Failure=reason;w.FailureOutcome=outcome;}}
    private void MarkWriteFailure(GenerationWrites w,string reason)
    {lock(_lifecycleGate)FailWrites(w,ConnectionGracefulCloseOutcome.WriteFailed,reason);}
    private void CompleteWrite(GenerationWrites w,bool successful)
    {
        lock(_lifecycleGate)
        {
            if(!successful)FailWrites(w,ConnectionGracefulCloseOutcome.WriteFailed,"admitted_write_not_completed");
            w.Completed++;if(--w.Pending==0)w.Empty.TrySetResult(true);
        }
    }
    private void CompleteReader(GenerationWrites w,string reason,bool cleanEof)
    {
        // Called only after the actual read loop exits and its owner is disposed.
        // Never infer EOF from cancellation, a Notice, Connected or thread exit.
        w.CleanEof=cleanEof;
        if(!cleanEof)FailWrites(w,ConnectionGracefulCloseOutcome.ReadFailed,reason);
        else if(!w.HalfClosed)FailWrites(w,ConnectionGracefulCloseOutcome.PeerClosedEarly,"peer_eof_before_send_halfclose");
        w.ReadEnded.TrySetResult(true);
    }
    private void RetireGracefulGeneration()
    {
        if(_writes is not{} w)return;
        // A completed immutable receipt cannot be overwritten by normal Dispose.
        if(w.CloseTask?.IsCompleted!=true)FailWrites(w,ConnectionGracefulCloseOutcome.GenerationRetired,"generation_retired_or_aborted");
        _writes=null;
    }
    // This is a terminal diagnostic sink, NOT TakeIncoming or gameplay admission.
    // Main calls it only in its exact-generation closing branch. Reader's 512
    // queue cap remains active and any overflow is a failed close, not excused.
    public int DiscardClosingIncoming(int expectedGeneration)
    {
        lock(_lifecycleGate)
        {
            if(_writes is not{} w||w.Generation!=expectedGeneration||_generation!=expectedGeneration||!w.Closing)return 0;
            int count=0;while(count<512&&Incoming.TryDequeue(out var packet)){_receiveStamps.Remove(packet);count++;}return count;
        }
    }
    public Task<ConnectionGracefulCloseReceipt> QuiesceAndDrainAsync(int expectedGeneration,long deadlineMilliseconds,CancellationToken cancellation=default)
        =>QuiesceAndDrainAsync(expectedGeneration,deadlineMilliseconds,Task.CompletedTask,cancellation);
    // Main supplies its real pre-existing sender callback-empty task, never a
    // boolean authority assertion. The close operation itself is NOT counted.
    internal Task<ConnectionGracefulCloseReceipt> QuiesceAndDrainAsync(int expectedGeneration,long deadlineMilliseconds,Task applicationCallbacks,CancellationToken cancellation=default)
    {
        ArgumentNullException.ThrowIfNull(applicationCallbacks);
        lock(_lifecycleGate)
        {
            var w=_writes;
            if(w is null||w.Generation!=expectedGeneration||_generation!=expectedGeneration)
                return Task.FromResult(new ConnectionGracefulCloseReceipt(expectedGeneration,ConnectionGracefulCloseOutcome.GenerationRetired,0,0,0,false,false,"not_current_generation"));
            if(w.CloseTask is not null)return w.CloseTask;
            w.Closing=true; // Atomic fence precedes ALL awaits and new admissions.
            if(w.Pending==0)w.Empty.TrySetResult(true);
            return w.CloseTask=CloseCoreAsync(w,deadlineMilliseconds,applicationCallbacks,cancellation);
        }
    }
    private TimeSpan CloseRemaining(long deadline)
    {
        long now=_milliseconds();if(deadline<=now)throw new TimeoutException("graceful_close_deadline");
        long remaining=deadline-now;
        // This API never supplies a fresh 85s allowance. Caller passes its
        // already-running Main deadline; the upper bound rejects bad contracts.
        if(remaining>85_000)throw new ArgumentOutOfRangeException(nameof(deadline));
        return TimeSpan.FromMilliseconds(remaining);
    }
    private async Task<ConnectionGracefulCloseReceipt> CloseCoreAsync(GenerationWrites w,long deadline,Task applicationCallbacks,CancellationToken cancellation)
    {
        try
        {
            _=CloseRemaining(deadline);cancellation.ThrowIfCancellationRequested();
            if(w.Client is null){lock(_lifecycleGate)FailWrites(w,ConnectionGracefulCloseOutcome.Unsupported,"owned_tcp_halfclose_required");}
            else
            {
                await w.Empty.Task.WaitAsync(CloseRemaining(deadline),cancellation);
                // Await local send continuations while Connected remains true:
                // their existing owner/write-result checks must finish BEFORE FIN.
                try{await applicationCallbacks.WaitAsync(CloseRemaining(deadline),cancellation);}
                catch(Exception e)when(e is not TimeoutException and not OperationCanceledException)
                {lock(_lifecycleGate)FailWrites(w,ConnectionGracefulCloseOutcome.WriteFailed,"application_callbacks_failed:"+e.GetType().Name);}
                bool waitForRead;
                lock(_lifecycleGate)
                {
                    if(_generation!=w.Generation||!ReferenceEquals(_writes,w))FailWrites(w,ConnectionGracefulCloseOutcome.GenerationRetired,"generation_replaced");
                    if(w.Failure is null)
                    {
                        _=CloseRemaining(deadline);cancellation.ThrowIfCancellationRequested();
                        // No write cancellation/disposal. This private owned TCP
                        // is half-closed only after every accepted writer ended.
                        w.Client.Client.Shutdown(SocketShutdown.Send);w.HalfClosed=true;
                    }
                    waitForRead=w.Failure is null;
                }
                if(waitForRead)await w.ReadEnded.Task.WaitAsync(CloseRemaining(deadline),cancellation);
            }
        }
        catch(TimeoutException){lock(_lifecycleGate)FailWrites(w,ConnectionGracefulCloseOutcome.TimedOut,"graceful_close_deadline");}
        catch(OperationCanceledException){lock(_lifecycleGate)FailWrites(w,ConnectionGracefulCloseOutcome.Cancelled,"graceful_close_cancelled");}
        catch(Exception e)when(e is SocketException or IOException or ObjectDisposedException or InvalidOperationException or ArgumentException)
        {lock(_lifecycleGate)FailWrites(w,ConnectionGracefulCloseOutcome.ReadFailed,"graceful_close_"+e.GetType().Name);}
        lock(_lifecycleGate)
        {
            if(_generation!=w.Generation||!ReferenceEquals(_writes,w))FailWrites(w,ConnectionGracefulCloseOutcome.GenerationRetired,"generation_replaced");
            if(w.Failure is null&&deadline<=_milliseconds())FailWrites(w,ConnectionGracefulCloseOutcome.TimedOut,"graceful_close_deadline");
            if(w.Failure is null&&cancellation.IsCancellationRequested)FailWrites(w,ConnectionGracefulCloseOutcome.Cancelled,"graceful_close_cancelled");
            if(w.Failure is null&&(!w.HalfClosed||!w.CleanEof||w.Pending!=0||w.Admitted!=w.Completed))
                FailWrites(w,ConnectionGracefulCloseOutcome.ReadFailed,"close_evidence_incomplete");
            var result=new ConnectionGracefulCloseReceipt(w.Generation,w.Failure is null?ConnectionGracefulCloseOutcome.GracefullyClosed:w.FailureOutcome,w.Admitted,w.Completed,w.Rejected,w.HalfClosed,w.CleanEof,w.Failure??"send_drained_clean_peer_eof");
            // Failure abort is deliberate and distinctly reported; never touches
            // a replacement generation and never converts an unknown to PASS.
            if(w.Failure is not null&&_generation==w.Generation&&ReferenceEquals(_writes,w))Disconnect(false);
            return result;
        }
    }
}
