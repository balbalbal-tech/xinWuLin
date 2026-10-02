using System.Buffers.Binary;
namespace Jianxia2.Shared;
public sealed record Packet(ushort Opcode,byte[] Payload)
{
    public T Json<T>()=>WireJson.Decode<T>(Payload);
}
public static class FrameCodec
{
    public const int MaxPayload=65531;
    public static byte[] Encode(ushort opcode,ReadOnlySpan<byte> payload)
    {
        if(payload.Length>MaxPayload)throw new InvalidDataException("payload_too_large");
        byte[] frame=new byte[payload.Length+4];
        BinaryPrimitives.WriteUInt16LittleEndian(frame,(ushort)frame.Length);
        BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(2),opcode);payload.CopyTo(frame.AsSpan(4));return frame;
    }
    public static byte[] EncodeJson<T>(ushort opcode,T value)=>Encode(opcode,WireJson.Encode(value));
    public static async Task<Packet?> ReadAsync(Stream stream,CancellationToken cancellationToken=default)
    {
        byte[] header=new byte[4];int first=await stream.ReadAsync(header.AsMemory(0,1),cancellationToken);if(first==0)return null;
        await stream.ReadExactlyAsync(header.AsMemory(1,3),cancellationToken);
        int size=BinaryPrimitives.ReadUInt16LittleEndian(header);if(size<4)throw new InvalidDataException("invalid_frame_size");
        byte[] payload=new byte[size-4];await stream.ReadExactlyAsync(payload,cancellationToken);
        return new Packet(BinaryPrimitives.ReadUInt16LittleEndian(header.AsSpan(2)),payload);
    }
    public static Task WriteAsync(Stream stream,ushort opcode,byte[] payload,CancellationToken cancellationToken=default)=>stream.WriteAsync(Encode(opcode,payload),cancellationToken).AsTask();
    public static Task WriteJsonAsync<T>(Stream stream,ushort opcode,T value,CancellationToken cancellationToken=default)=>WriteAsync(stream,opcode,WireJson.Encode(value),cancellationToken);
}
