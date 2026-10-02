using System.Buffers.Binary;
using System.Text;
namespace Jianxia2.Shared;
/// <summary>Recovered primitive encoding. Not the JSON extension encoding.</summary>
public sealed class LegacyWriter
{
    private readonly MemoryStream _stream=new();
    public byte[] ToArray()=>_stream.ToArray();
    public LegacyWriter U8(byte value){_stream.WriteByte(value);return this;}
    public LegacyWriter Bool(bool value)=>U8(value?(byte)1:(byte)0);
    public LegacyWriter U16(ushort value){Span<byte>b=stackalloc byte[2];BinaryPrimitives.WriteUInt16LittleEndian(b,value);_stream.Write(b);return this;}
    public LegacyWriter U32(uint value){Span<byte>b=stackalloc byte[4];BinaryPrimitives.WriteUInt32LittleEndian(b,value);_stream.Write(b);return this;}
    public LegacyWriter I32(int value)=>U32(unchecked((uint)value));
    public LegacyWriter U64(ulong value){Span<byte>b=stackalloc byte[8];BinaryPrimitives.WriteUInt64LittleEndian(b,value);_stream.Write(b);return this;}
    public LegacyWriter I64(long value)=>U64(unchecked((ulong)value));
    public LegacyWriter F32(float value)=>I32(BitConverter.SingleToInt32Bits(value));
    public LegacyWriter Vector(Vec3 value)=>F32(value.X).F32(value.Y).F32(value.Z);
    public LegacyWriter Bytes16(byte[]? value){value??=[];if(value.Length>ushort.MaxValue)throw new InvalidDataException("string_too_long");U16((ushort)value.Length);_stream.Write(value);return this;}
    public LegacyWriter String16(string? value)=>Bytes16(value==null?null:Encoding.UTF8.GetBytes(value));
    public LegacyWriter VarUInt(uint value){while(value>=128){U8((byte)((value&127)|128));value>>=7;}return U8((byte)value);}
    public LegacyWriter VarString(string? value){byte[]b=value==null?[]:Encoding.UTF8.GetBytes(value);VarUInt((uint)b.Length);_stream.Write(b);return this;}
}
public sealed class LegacyReader
{
    private readonly byte[] _data;private int _position;
    public LegacyReader(byte[] data)=>_data=data;
    public int Remaining=>_data.Length-_position;
    private ReadOnlySpan<byte> Take(int count){if(count<0||count>Remaining)throw new InvalidDataException("truncated_legacy_payload");var result=_data.AsSpan(_position,count);_position+=count;return result;}
    public byte U8()=>Take(1)[0]; public bool Bool()=>U8()!=0;
    public ushort U16()=>BinaryPrimitives.ReadUInt16LittleEndian(Take(2));
    public uint U32()=>BinaryPrimitives.ReadUInt32LittleEndian(Take(4)); public int I32()=>unchecked((int)U32());
    public ulong U64()=>BinaryPrimitives.ReadUInt64LittleEndian(Take(8)); public long I64()=>unchecked((long)U64());
    public float F32()=>BitConverter.Int32BitsToSingle(I32()); public Vec3 Vector()=>new(F32(),F32(),F32());
    public byte[] Bytes16()=>Take(U16()).ToArray(); public string? String16(){var b=Bytes16();return b.Length==0?null:new UTF8Encoding(false,true).GetString(b);}
    public uint VarUInt(){uint value=0;for(int i=0;i<5;i++){byte b=U8();if(i==4&&(b&240)!=0)throw new InvalidDataException("varint_overflow");value|=(uint)(b&127)<<(7*i);if((b&128)==0)return value;}throw new InvalidDataException("varint_overflow");}
    public string? VarString(){uint n=VarUInt();if(n>int.MaxValue)throw new InvalidDataException("string_too_long");var b=Take((int)n);return n==0?null:new UTF8Encoding(false,true).GetString(b);}
    public void RequireEnd(){if(Remaining!=0)throw new InvalidDataException("trailing_legacy_payload");}
}
