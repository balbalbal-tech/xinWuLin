namespace OriginalPlainFrameTests;

// Test transport only: exposes a known byte array through bounded asynchronous
// reads. It does not inspect headers, opcodes, frames, compression or bodies.
internal sealed class ControlledReadStream : Stream
{
    private readonly byte[] data;
    private readonly int readCap;
    private readonly TaskCompletionSource blocked = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly TaskCompletionSource released = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int available;
    private bool ended;
    public int Consumed { get; private set; }
    public int ReadCalls { get; private set; }
    public bool Disposed { get; private set; }
    public Task Blocked => blocked.Task;

    public ControlledReadStream(byte[] bytes, int cap = int.MaxValue, int? availablePrefix = null)
    {
        if (cap <= 0) throw new ArgumentOutOfRangeException(nameof(cap));
        data = bytes;
        readCap = cap;
        available = availablePrefix ?? bytes.Length;
        if (available < 0 || available > bytes.Length) throw new ArgumentOutOfRangeException(nameof(availablePrefix));
        ended = availablePrefix is null;
    }

    public void ReleaseAll()
    {
        ObjectDisposedException.ThrowIf(Disposed, this);
        available = data.Length;
        ended = true;
        released.TrySetResult();
    }

    public override async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(Disposed, this);
        cancellationToken.ThrowIfCancellationRequested();
        ReadCalls++;
        if (buffer.Length == 0) return 0;
        while (Consumed == available && !ended)
        {
            blocked.TrySetResult();
            await released.Task.WaitAsync(cancellationToken);
            ObjectDisposedException.ThrowIf(Disposed, this);
        }
        cancellationToken.ThrowIfCancellationRequested();
        int count = Math.Min(Math.Min(buffer.Length, readCap), available - Consumed);
        data.AsMemory(Consumed, count).CopyTo(buffer);
        Consumed += count;
        return count;
    }

    protected override void Dispose(bool disposing)
    {
        Disposed = true;
        released.TrySetResult();
        base.Dispose(disposing);
    }
    public override bool CanRead => !Disposed;
    public override bool CanSeek => false;
    public override bool CanWrite => false;
    public override long Length => data.Length;
    public override long Position { get => Consumed; set => throw new NotSupportedException(); }
    public override int Read(byte[] buffer, int offset, int count) => throw new NotSupportedException("Async test stream only");
    public override void Flush() => throw new NotSupportedException();
    public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
    public override void SetLength(long value) => throw new NotSupportedException();
    public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();
}

internal sealed class RecordingWriteStream : MemoryStream
{
    public int WriteCalls { get; private set; }
    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        WriteCalls++;
        return base.WriteAsync(buffer, cancellationToken);
    }
}
