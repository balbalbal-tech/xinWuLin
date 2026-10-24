using System.Buffers.Binary;using System.Collections.Concurrent;using Jianxia2.Shared;using Jianxia2.Shared.SourceWorld;
// Transparent test-only observation, never modifies frames or synthesizes a response.
sealed class TextReplyTap(Stream inner) : Stream
{
 internal readonly ConcurrentQueue<SourceFixedTextPreviewPage> Pages=new();
 public override bool CanRead=>inner.CanRead;public override bool CanWrite=>inner.CanWrite;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default)=>inner.ReadAsync(buffer,token);
 public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken token=default)
 {
  await inner.WriteAsync(buffer,token);
  if(buffer.Length>=4&&BinaryPrimitives.ReadUInt16LittleEndian(buffer.Span[2..])==SourceFixedTextPreviewWire.PageResult)
  {using var copy=new MemoryStream(buffer.ToArray());var frame=await FrameCodec.ReadAsync(copy,token)??throw new Exception("missing real frame");if(Pages.Count>=128)throw new IOException("test_text_observation_budget");Pages.Enqueue(SourceFixedTextPreviewWire.Decode<SourceFixedTextPreviewPage>(frame.Payload));}
 }
 protected override void Dispose(bool disposing){if(disposing)inner.Dispose();base.Dispose(disposing);}
 public override int Read(byte[] buffer,int offset,int count)=>inner.Read(buffer,offset,count);public override void Write(byte[] buffer,int offset,int count)=>WriteAsync(buffer.AsMemory(offset,count)).AsTask().GetAwaiter().GetResult();public override void Flush()=>inner.Flush();public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException();public override void SetLength(long value)=>throw new NotSupportedException();
}
