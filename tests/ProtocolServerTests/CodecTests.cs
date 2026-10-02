using System.Text;
using Jianxia2.Shared;

static class CodecTests
{
    public static async Task Framing()
    {
        var a=FrameCodec.Encode(0x1234,[0x56,0x78]);Check.Bytes([6,0,0x34,0x12,0x56,0x78],a,"LE total/opcode golden");
        using(var stream=new BytewiseStream(a)){var p=await FrameCodec.ReadAsync(stream);Check.True(p!=null,"Every-byte fragmentation received");Check.Equal((ushort)0x1234,p!.Opcode,"Fragmented opcode");Check.Bytes([0x56,0x78],p.Payload,"Fragmented payload");Check.True(await FrameCodec.ReadAsync(stream)==null,"Clean EOF");}
        var b=FrameCodec.Encode(1400,[]);using(var stream=new MemoryStream(a.Concat(b).Concat(a).ToArray())){Check.Equal((ushort)0x1234,(await FrameCodec.ReadAsync(stream))!.Opcode,"Coalesced first");Check.Equal((ushort)1400,(await FrameCodec.ReadAsync(stream))!.Opcode,"Coalesced second");Check.Equal((ushort)0x1234,(await FrameCodec.ReadAsync(stream))!.Opcode,"Coalesced third");Check.True(await FrameCodec.ReadAsync(stream)==null,"Coalesced exhausted");}
        foreach(ushort n in new ushort[]{0,1,2,3})await Check.Throws<InvalidDataException>(async()=>{using var s=new MemoryStream([(byte)n,0,1,0]);await FrameCodec.ReadAsync(s);},"Reject short total "+n);
        for(int n=1;n<a.Length;n++)await Check.Throws<EndOfStreamException>(async()=>{using var s=new BytewiseStream(a[..n]);await FrameCodec.ReadAsync(s);},"Reject truncation "+n);
        var max=Enumerable.Range(0,FrameCodec.MaxPayload).Select(i=>(byte)i).ToArray();var frame=FrameCodec.Encode(65535,max);Check.Equal(65535,frame.Length,"Maximum legal frame total");using(var s=new BytewiseStream(frame)){var p=await FrameCodec.ReadAsync(s);Check.Equal((ushort)65535,p!.Opcode,"Maximum opcode");Check.Bytes(max,p.Payload,"Maximum payload bytewise");}
        await Check.Throws<InvalidDataException>(()=>{FrameCodec.Encode(1,new byte[65532]);return Task.CompletedTask;},"Reject oversized outgoing payload");
    }
    public static async Task Legacy()
    {
        Check.Bytes([3,0,0xe4,0xbe,0xa0],new LegacyWriter().String16("侠").ToArray(),"NetBuffer u16 UTF-8 string golden");
        Check.Bytes([3,0xe4,0xbe,0xa0],new LegacyWriter().VarString("侠").ToArray(),"BinaryHelper varint UTF-8 string golden");
        var longName=new string('a',128);Check.Bytes(new byte[]{0x80,1}.Concat(Encoding.UTF8.GetBytes(longName)).ToArray(),new LegacyWriter().VarString(longName).ToArray(),"Two-byte varint string length");
        // Source InstPlayerPreviewInfo.SaveToBuffer order, using BinaryHelper strings,
        // XBinaryHelper inlined IpcAppearance and IpcPreviewValue (no count or null marker).
        var bytes=new LegacyWriter().U32(0x11223344).VarString("侠").U32(900).U32(1011).U8(2).U8(1).I64(0x0102030405060708).U32(5).U32(2).I64(0).I64(-1).VarString("剑").U32(10001).ToArray();
        var golden=Convert.FromHexString("4433221103E4BEA084030000F30300000201080706050403020105000000020000000000000000000000FFFFFFFFFFFFFFFF03E5899111270000");
        Check.Bytes(golden,bytes,"Source character preview complete golden");
        var r=new LegacyReader(golden);Check.Equal(0x11223344u,r.U32(),"Preview ID");Check.Equal("侠",r.VarString(),"Preview name uses varstr");Check.Equal(900u,r.U32(),"Preview type");Check.Equal(1011u,r.U32(),"Preview appearance");Check.Equal((byte)2,r.U8(),"Preview career");Check.Equal((byte)1,r.U8(),"Preview gender");Check.Equal(0x0102030405060708L,r.I64(),"Preview experience");Check.Equal(5u,r.U32(),"Preview level");Check.Equal(2u,r.U32(),"Preview VIP");Check.Equal(0L,r.I64(),"Preview creation");Check.Equal(-1L,r.I64(),"Preview login");Check.Equal("剑",r.VarString(),"Preview effects uses varstr");Check.Equal(10001u,r.U32(),"Preview map");r.RequireEnd();
        var numbers=new LegacyWriter().I32(-123).U64(0xfedcba9876543210).Vector(new(1.25f,-2.5f,3.75f)).Bool(true).ToArray();r=new(numbers);Check.Equal(-123,r.I32(),"Signed int");Check.Equal(0xfedcba9876543210ul,r.U64(),"Unsigned long");Check.Equal(new Vec3(1.25f,-2.5f,3.75f),r.Vector(),"Vector order");Check.True(r.Bool(),"Boolean");r.RequireEnd();
        await Check.Throws<InvalidDataException>(()=>{new LegacyReader([0x80,0x80,0x80,0x80,0x10]).VarUInt();return Task.CompletedTask;},"Reject varint overflow");
        await Check.Throws<InvalidDataException>(()=>{new LegacyReader([4,0,1]).String16();return Task.CompletedTask;},"Reject truncated str16");
        await Check.Throws<InvalidDataException>(()=>{new LegacyReader([4,1]).VarString();return Task.CompletedTask;},"Reject truncated varstr");
        await Check.Throws<DecoderFallbackException>(()=>{new LegacyReader([1,0,0xff]).String16();return Task.CompletedTask;},"Reject invalid UTF-8");
        await Check.Throws<InvalidDataException>(()=>{new LegacyWriter().String16(new string('x',65536));return Task.CompletedTask;},"Reject str16 narrowing overflow");
    }
}
