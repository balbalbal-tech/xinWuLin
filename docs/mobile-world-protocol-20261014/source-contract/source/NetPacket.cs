using System;
using System.Collections.Generic;

public class NetPacket : NetBuffer
{
	public const int OPCODE_LARGE_PACKET = 65535;

	public const int LARGE_HEADER_SIZE = 6;

	public const int HEADER_SIZE = 4;

	public const int MAX_NET_PACKET_SIZE = 65535;

	public const int MAX_BUFFER_SIZE = 65531;

	private static readonly int[] m_pktSizes = new int[9] { 32, 64, 128, 256, 512, 1024, 2048, 4096, 8192 };

	private static readonly int[] m_pktCaps = new int[9] { 256, 128, 64, 32, 16, 8, 4, 2, 1 };

	private static readonly Queue<NetPacket>[] m_pktPools = new Queue<NetPacket>[m_pktCaps.Length];

	private static NetPacket m_pkt4MainThread;

	public int Opcode { get; set; }

	public NetPacket(int opcode, int capacity = 256)
		: base(capacity)
	{
		Opcode = opcode;
	}

	public NetPacket(int opcode, byte[] buffer, int rpos, int wpos)
		: base(buffer, rpos, wpos)
	{
		Opcode = opcode;
	}

	public NetPacket(int opcode, NetBuffer buffer)
		: base(buffer.GetBuffer(), buffer.GetPosition(), buffer.GetSize())
	{
		Opcode = opcode;
	}

	public void Reset(int opcode)
	{
		Opcode = opcode;
		Clear();
	}

	public void ReadLargePacketHeader(out ushort opcode, out uint size)
	{
		Read(out size);
		Read(out opcode);
		if (size < 6)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public void ReadPacketHeader(out ushort opcode, out ushort size)
	{
		Read(out size);
		Read(out opcode);
		if (size < 4)
		{
			throw new ArgumentOutOfRangeException();
		}
	}

	public void WritePacketHeader(int opcode, int size)
	{
		if (size < 4 || size > 65535)
		{
			throw new ArgumentOutOfRangeException();
		}
		Write((ushort)size);
		Write((ushort)opcode);
	}

	public void ReadPacket(out NetPacket packet)
	{
		ReadPacketHeader(out var opcode, out var size);
		packet = New_safe(opcode, size - 4);
		packet.Erlarge(size - 4);
		Take(packet.GetBuffer(), 0, packet.GetSize());
	}

	public void WritePacket(NetPacket packet)
	{
		int readableSize = packet.GetReadableSize();
		WritePacketHeader(packet.Opcode, 4 + readableSize);
		Append(packet.GetBuffer(), packet.GetPosition(), readableSize);
	}

	public static NetPacket New_safe(int opcode, int capacity)
	{
		int num = -1;
		NetPacket netPacket = null;
		int i = 0;
		for (int num2 = m_pktSizes.Length; i < num2; i++)
		{
			if (capacity > m_pktSizes[i])
			{
				continue;
			}
			if (m_pktPools[i] == null)
			{
				lock (m_pktPools)
				{
					if (m_pktPools[i] == null)
					{
						m_pktPools[i] = new Queue<NetPacket>(m_pktCaps[i]);
					}
				}
			}
			if (m_pktPools[i].Count > 0)
			{
				lock (m_pktPools[i])
				{
					if (m_pktPools[i].Count > 0)
					{
						netPacket = m_pktPools[i].Dequeue();
					}
				}
			}
			num = i;
			break;
		}
		if (netPacket != null)
		{
			netPacket.Reset(opcode);
		}
		else
		{
			netPacket = new NetPacket(opcode, (num != -1) ? m_pktSizes[num] : capacity);
		}
		return netPacket;
	}

	public static void Drop_safe(NetPacket pkt)
	{
		int i = 0;
		for (int num = m_pktSizes.Length; i < num; i++)
		{
			if (pkt.GetBuffer().Length != m_pktSizes[i])
			{
				continue;
			}
			if (m_pktPools[i] == null)
			{
				lock (m_pktPools)
				{
					if (m_pktPools[i] == null)
					{
						m_pktPools[i] = new Queue<NetPacket>(m_pktCaps[i]);
					}
				}
			}
			if (m_pktPools[i].Count >= m_pktCaps[i])
			{
				break;
			}
			lock (m_pktPools[i])
			{
				if (m_pktPools[i].Count < m_pktCaps[i])
				{
					m_pktPools[i].Enqueue(pkt);
				}
				break;
			}
		}
	}

	public static NetPacket New(int opcode = 0)
	{
		if (m_pkt4MainThread != null)
		{
			NetPacket pkt4MainThread = m_pkt4MainThread;
			m_pkt4MainThread = null;
			pkt4MainThread.Reset(opcode);
			return pkt4MainThread;
		}
		return new NetPacket(opcode);
	}

	public static void Drop(NetPacket pkt)
	{
		if (m_pkt4MainThread == null)
		{
			m_pkt4MainThread = pkt;
		}
	}
}
