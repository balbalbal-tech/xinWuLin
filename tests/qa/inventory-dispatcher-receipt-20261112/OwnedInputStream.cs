using System.Threading.Channels;
// Scripted inbound bytes only, not a server. Production FrameCodec does all decoding.
internal sealed class OwnedInputStream:Stream
{
 readonly Channel<byte[]> input=Channel.CreateUnbounded<byte[]>();byte[]? current;int offset;bool eof;int disposed;
 internal bool WasDisposed=>Volatile.Read(ref disposed)!=0;
 internal void Feed(byte[] b){if(WasDisposed||!input.Writer.TryWrite(b))throw new InvalidOperationException("closed input");}
 internal void Eof()=>Feed(Array.Empty<byte>());
 public override bool CanRead=>!WasDisposed;public override bool CanWrite=>!WasDisposed;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default)
 {
  if(eof)return 0;
  if(current is null||offset==current.Length){current=await input.Reader.ReadAsync(token).ConfigureAwait(false);offset=0;if(current.Length==0){eof=true;return 0;}}
  int n=Math.Min(7,Math.Min(buffer.Length,current.Length-offset));current.AsMemory(offset,n).CopyTo(buffer);offset+=n;return n;
 }
 public override ValueTask WriteAsync(ReadOnlyMemory<byte> b,CancellationToken token=default)=>throw new InvalidOperationException("outbound is outside this receive fixture");
 public override void Flush(){}public override int Read(byte[] b,int o,int c)=>throw new NotSupportedException();public override void Write(byte[] b,int o,int c)=>throw new NotSupportedException();public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();public override void SetLength(long n)=>throw new NotSupportedException();
 protected override void Dispose(bool disposing){if(disposing&&Interlocked.Exchange(ref disposed,1)==0)input.Writer.TryComplete();base.Dispose(disposing);}
}
