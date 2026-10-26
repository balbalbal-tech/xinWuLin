using System.Threading.Channels;

// Managed byte transport, exercising the production frame codec and Serve method without any sockets/listeners.
sealed class MemoryDuplex:Stream
{
    private readonly ChannelReader<byte[]> input;private readonly ChannelWriter<byte[]> output;
    private byte[]? chunk;private int offset;private bool disposed;
    private MemoryDuplex(ChannelReader<byte[]> input,ChannelWriter<byte[]> output){this.input=input;this.output=output;}
    public static (MemoryDuplex Client,MemoryDuplex Server) Pair()
    {var a=Channel.CreateUnbounded<byte[]>();var b=Channel.CreateUnbounded<byte[]>();return(new(a.Reader,b.Writer),new(b.Reader,a.Writer));}
    public override bool CanRead=>!disposed;public override bool CanWrite=>!disposed;public override bool CanSeek=>false;
    public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
    public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken cancellationToken=default)
    {
        if(buffer.Length==0)return 0;
        while(chunk is null||offset==chunk.Length)
        {if(!await input.WaitToReadAsync(cancellationToken))return 0;if(!input.TryRead(out chunk))continue;offset=0;}
        int count=Math.Min(buffer.Length,chunk.Length-offset);chunk.AsMemory(offset,count).CopyTo(buffer);offset+=count;return count;
    }
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken cancellationToken=default)
    {ObjectDisposedException.ThrowIf(disposed,this);return output.WriteAsync(buffer.ToArray(),cancellationToken);}
    public void CompleteOutput()=>output.TryComplete();
    protected override void Dispose(bool disposing){if(!disposed){disposed=true;output.TryComplete();}base.Dispose(disposing);}
    public override int Read(byte[] buffer,int offset,int count)=>ReadAsync(buffer.AsMemory(offset,count)).AsTask().GetAwaiter().GetResult();
    public override void Write(byte[] buffer,int offset,int count)=>WriteAsync(buffer.AsMemory(offset,count)).AsTask().GetAwaiter().GetResult();
    public override void Flush(){}public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException();public override void SetLength(long value)=>throw new NotSupportedException();
}
