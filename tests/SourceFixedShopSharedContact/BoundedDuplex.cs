using System.Threading.Channels;
// Test-only transport. Fixed 16 chunks x 65536 bytes per direction; no sockets/listeners.
sealed class BoundedDuplex : Stream
{
 readonly Channel<byte[]> input,output;readonly CancellationTokenSource stopped=new();byte[]? chunk;int offset,closed;
 BoundedDuplex(Channel<byte[]> input,Channel<byte[]> output){this.input=input;this.output=output;}
 public static (BoundedDuplex A,BoundedDuplex B) Pair(){Channel<byte[]> New()=>Channel.CreateBounded<byte[]>(new BoundedChannelOptions(16){FullMode=BoundedChannelFullMode.Wait,AllowSynchronousContinuations=false});var a=New();var b=New();return(new(a,b),new(b,a));}
 public bool Closed=>Volatile.Read(ref closed)!=0;
 public override bool CanRead=>!Closed;public override bool CanWrite=>!Closed;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default){using var linked=CancellationTokenSource.CreateLinkedTokenSource(token,stopped.Token);if(buffer.Length==0)return 0;while(chunk is null||offset==chunk.Length){try{chunk=await input.Reader.ReadAsync(linked.Token);offset=0;}catch(ChannelClosedException){return 0;}}int n=Math.Min(buffer.Length,chunk.Length-offset);chunk.AsMemory(offset,n).CopyTo(buffer);offset+=n;return n;}
 public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken token=default){if(buffer.Length>65536)throw new IOException("test_chunk_budget");using var linked=CancellationTokenSource.CreateLinkedTokenSource(token,stopped.Token);try{await output.Writer.WriteAsync(buffer.ToArray(),linked.Token);}catch(ChannelClosedException e){throw new IOException("test_peer_closed",e);}}
 protected override void Dispose(bool disposing){if(Interlocked.Exchange(ref closed,1)==0){stopped.Cancel();input.Writer.TryComplete();output.Writer.TryComplete();}base.Dispose(disposing);}
 public override void Flush(){}public override Task FlushAsync(CancellationToken token)=>Task.CompletedTask;
 public override int Read(byte[] b,int o,int n)=>ReadAsync(b.AsMemory(o,n)).AsTask().GetAwaiter().GetResult();public override void Write(byte[] b,int o,int n)=>WriteAsync(b.AsMemory(o,n)).AsTask().GetAwaiter().GetResult();public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long l)=>throw new NotSupportedException();
}

// Exercises ownership rejection even when a stream capability accessor fails.
sealed class ThrowingCapabilityStream : MemoryStream
{
 public bool Closed { get; private set; }
 public override bool CanRead=>throw new IOException("capability_probe_failure");
 protected override void Dispose(bool disposing){Closed=true;base.Dispose(disposing);}
}
sealed class ThrowingDisposeStream : MemoryStream
{
 public int Disposals {get;private set;}
 protected override void Dispose(bool disposing){Disposals++;base.Dispose(disposing);throw new IOException("dispose_failure");}
}
sealed class ThrowingCancellationStream : MemoryStream
{
 readonly TaskCompletionSource<int> pending=new(TaskCreationOptions.RunContinuationsAsynchronously);
 public bool Closed{get;private set;}
 public override ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default){token.Register(()=>throw new InvalidOperationException("cancel_callback_fault"));return new(pending.Task);}
 protected override void Dispose(bool disposing){Closed=true;pending.TrySetResult(0);base.Dispose(disposing);}
}
