using System.Buffers.Binary;
using System.Collections.Concurrent;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;

// The only transport substitute: byte-oriented in-memory stream, no TCP/socket.
// GameConnection owns it. There is no observer, generation or Connected setter.
internal sealed class ControlledDuplexStream : Stream
{
 private readonly ConcurrentQueue<object> inbound=new();
 private readonly SemaphoreSlim available=new(0);
 private readonly CancellationTokenSource stopped=new();
 private readonly ConcurrentQueue<WritePlan> plans=new();
 private byte[]? current;private int offset,disposed,readCalls;
 internal readonly ConcurrentQueue<StreamWrite> Writes=new();
 internal bool WasDisposed=>Volatile.Read(ref disposed)!=0;
 internal int ReadCalls=>Volatile.Read(ref readCalls);
 internal WritePlan Plan(bool hold=false,bool fail=false,bool ignoreWriteCancellation=false)
 {var p=new WritePlan(hold,fail,ignoreWriteCancellation);plans.Enqueue(p);return p;}
 internal void ReleaseAll(){foreach(var w in Writes)w.Plan.Release();foreach(var p in plans)p.Release();}
 // These bytes are only a scripted server response, not a Host/Store execution.
 internal void Feed(ReadOnlySpan<byte> bytes)
 {if(WasDisposed)throw new ObjectDisposedException(nameof(ControlledDuplexStream));inbound.Enqueue(bytes.ToArray());available.Release();}
 internal void FailRead()
 {if(WasDisposed)throw new ObjectDisposedException(nameof(ControlledDuplexStream));inbound.Enqueue(new IOException("controlled_receive_io_error"));available.Release();}
 public override bool CanRead=>!WasDisposed;public override bool CanWrite=>!WasDisposed;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();
 public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override void Flush(){}public override long Seek(long o,SeekOrigin s)=>throw new NotSupportedException();
 public override void SetLength(long n)=>throw new NotSupportedException();
 public override int Read(byte[] b,int o,int n)=>throw new NotSupportedException("async_only");
 public override void Write(byte[] b,int o,int n)=>throw new NotSupportedException("async_only");
 public override async ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default)
 {
  Interlocked.Increment(ref readCalls);
  using var linked=CancellationTokenSource.CreateLinkedTokenSource(token,stopped.Token);
  linked.Token.ThrowIfCancellationRequested();
  if(current is null||offset==current.Length)
  {
   await available.WaitAsync(linked.Token).ConfigureAwait(false);
   if(!inbound.TryDequeue(out var item))throw new InvalidDataException("stream_signal_without_bytes");
   if(item is Exception e)throw e;
   current=(byte[])item;offset=0;
   if(current.Length==0)throw new InvalidDataException("no_fake_eof");
  }
  // Force real FrameCodec.ReadExactlyAsync to consume short reads.
  int count=Math.Min(Math.Min(buffer.Length,current.Length-offset),7);
  current.AsMemory(offset,count).CopyTo(buffer);offset+=count;return count;
 }
 public override async ValueTask WriteAsync(ReadOnlyMemory<byte> frame,CancellationToken token=default)
 {
  if(WasDisposed)throw new ObjectDisposedException(nameof(ControlledDuplexStream));
  if(!plans.TryDequeue(out var plan))plan=new(false,false,false);
  var write=new StreamWrite(this,frame.ToArray(),plan);Writes.Enqueue(write);plan.Entered.TrySetResult(true);
  if(plan.IgnoreCancellation)await plan.Gate.Task.ConfigureAwait(false);
  else await plan.Gate.Task.WaitAsync(token).ConfigureAwait(false);
  if(plan.Fail)throw new IOException("controlled_write_error");
  Volatile.Write(ref write.Completed,1);
 }
 protected override void Dispose(bool disposing)
 {if(disposing&&Interlocked.Exchange(ref disposed,1)==0)stopped.Cancel();base.Dispose(disposing);}
}
internal sealed class WritePlan
{
 internal readonly bool Fail,IgnoreCancellation;
 internal readonly TaskCompletionSource<bool> Gate=new(TaskCreationOptions.RunContinuationsAsynchronously);
 internal readonly TaskCompletionSource<bool> Entered=new(TaskCreationOptions.RunContinuationsAsynchronously);
 internal WritePlan(bool hold,bool fail,bool ignore){Fail=fail;IgnoreCancellation=ignore;if(!hold)Gate.SetResult(true);}
 internal void Release()=>Gate.TrySetResult(true);
}
internal sealed class StreamWrite
{
 private static long sequence;
 internal readonly long Number=Interlocked.Increment(ref sequence);
 internal readonly ControlledDuplexStream Stream;internal readonly WritePlan Plan;internal readonly byte[] Frame;
 internal readonly Packet Packet;internal readonly NewTrainingEquipmentRequest? Gear;internal readonly NewInventoryReadRequest? Bag;
 internal int Completed;internal bool Replied{get;private set;}internal bool Written=>Volatile.Read(ref Completed)==1;
 internal StreamWrite(ControlledDuplexStream stream,byte[] frame,WritePlan plan)
 {
  Stream=stream;Plan=plan;Frame=frame;
  if(frame.Length<4||BinaryPrimitives.ReadUInt16LittleEndian(frame)!=frame.Length)throw new InvalidDataException("actual_frame_size");
  Packet=new(BinaryPrimitives.ReadUInt16LittleEndian(frame.AsSpan(2)),frame.AsSpan(4).ToArray());
  if(!frame.SequenceEqual(FrameCodec.Encode(Packet.Opcode,Packet.Payload)))throw new InvalidDataException("actual_frame_bytes");
  if(Packet.Opcode==NewTrainingEquipmentProtocol.Request){Gear=NewTrainingEquipmentProtocol.DecodeRequest(Packet.Payload);if(Gear.Default1267 is not null)throw new InvalidDataException("default14_only");}
  else if(Packet.Opcode==NewConfiguredInventoryRead.Request)Bag=NewConfiguredInventoryRead.DecodeRequest(Packet.Payload);
  else throw new InvalidDataException("unexpected_outgoing_opcode");
 }
 internal byte[] ReplyFrame(Packet reply)
 {
  if(!Written||Replied||!ReferenceEquals(Stream.Writes.FirstOrDefault(w=>!w.Replied),this))throw new InvalidDataException("scripted_reply_requires_successful_fifo_write");
  return FrameCodec.Encode(reply.Opcode,reply.Payload);
 }
 internal void Reply(Packet reply,bool last=true){Stream.Feed(ReplyFrame(reply));if(last)Replied=true;}
 internal void MarkReplyFed()=>Replied=true;
}
