// TEST-ONLY, independently transcribed before the candidate implementation.
// jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8:
// Session.cs:160-199; NetPacket.cs:50-58; NetBuffer.cs:30-38,77-80,
// 230-243,361-370,401-425. This is not execution of the original client.
internal sealed class SourcePacket
{
    public ushort Opcode;
    public byte[] Buffer;
    public int ReadPosition;
    public int WritePosition;
    public SourcePacket(ushort opcode, byte[] body)
    {
        Opcode = opcode;
        Buffer = body;
        WritePosition = body.Length;
    }
    private int Skip(int count)
    {
        if (ReadPosition + count > WritePosition)
            throw new ArgumentException($"out of range: rpos={ReadPosition},wpos={WritePosition},size={count}");
        ReadPosition += count;
        return ReadPosition - count;
    }
    public uint ReadUInt32() => BitConverter.ToUInt32(Buffer, Skip(4));
    public ushort ReadUInt16() => BitConverter.ToUInt16(Buffer, Skip(2));
    public void Append(SourcePacket packet)
    {
        int count = packet.WritePosition - packet.ReadPosition;
        if (count <= 0) return;
        if (WritePosition + count > Buffer.Length)
        {
            byte[] grown = new byte[Math.Max(WritePosition + count, Buffer.Length << 1)];
            System.Buffer.BlockCopy(Buffer, 0, grown, 0, WritePosition);
            Buffer = grown;
        }
        System.Buffer.BlockCopy(packet.Buffer, packet.ReadPosition, Buffer, WritePosition, count);
        WritePosition += count;
    }
    public byte[] Unread() => Buffer.AsSpan(ReadPosition, WritePosition - ReadPosition).ToArray();
}

internal sealed class SourceOracle
{
    public readonly Dictionary<uint, SourcePacket> Groups = new();
    public bool Running = true;
    public SourcePacket? LastAccumulator;
    public int Adds;
    public int Removes;
    public void Reset() { Groups.Clear(); Running = false; }
    public SourcePacket? Receive(SourcePacket packet)
    {
        LastAccumulator = null;
        if (!Running) return null;
        if (packet.Opcode != 65535) return packet;
        int size = packet.WritePosition;
        uint id = packet.ReadUInt32();
        if (Groups.TryGetValue(id, out SourcePacket? accumulator)) accumulator.Append(packet);
        else { Groups.Add(id, packet); accumulator = packet; Adds++; }
        LastAccumulator = accumulator;
        if (size < 65531)
        {
            Groups.Remove(id);
            Removes++;
            uint declared = accumulator.ReadUInt32();
            ushort opcode = accumulator.ReadUInt16();
            if (declared < 6) throw new ArgumentOutOfRangeException("NetPacket:56");
            if (declared != accumulator.WritePosition - accumulator.ReadPosition + 6)
                throw new ArgumentOutOfRangeException("Session:194");
            accumulator.Opcode = opcode;
            return accumulator;
        }
        return null;
    }
}
