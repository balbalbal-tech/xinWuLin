using System;
using System.Collections.Generic;
using System.Threading;

public class SendDoubleBuffer
{
	private class DataBuffer
	{
		private readonly byte[] m_buffer;

		private int m_rpos;

		private int m_wpos;

		public DataBuffer(int size)
		{
			m_buffer = new byte[size];
		}

		public byte[] GetBuffer()
		{
			return m_buffer;
		}

		public int GetPosition()
		{
			return m_rpos;
		}

		public bool IsReadableEmpty()
		{
			return m_rpos >= m_wpos;
		}

		public bool IsWritableFull()
		{
			return m_wpos >= m_buffer.Length;
		}

		public int GetReadableSize()
		{
			return m_wpos - m_rpos;
		}

		public int GetWritableSize()
		{
			return m_buffer.Length - m_wpos;
		}

		public void WriteData(byte[] data, int offset, int count)
		{
			Buffer.BlockCopy(data, offset, m_buffer, m_wpos, count);
			m_wpos += count;
		}

		public void RemoveData(int count)
		{
			m_rpos += count;
		}

		public void Reset()
		{
			m_rpos = (m_wpos = 0);
		}
	}

	private DataBuffer m_outBuffer;

	private DataBuffer m_inBuffer;

	private Queue<DataBuffer> m_inBuffers;

	private readonly NetPacket m_inHeader;

	private readonly int m_bufferSize;

	private long m_dataSize;

	public SendDoubleBuffer(int size = 65536)
	{
		m_bufferSize = size;
		m_inHeader = new NetPacket(0, 4);
	}

	public long GetSendDataSize()
	{
		return m_dataSize;
	}

	public byte[] GetSendData(out int offset, out int size)
	{
		if (m_outBuffer != null && !m_outBuffer.IsReadableEmpty())
		{
			size = m_outBuffer.GetReadableSize();
			offset = m_outBuffer.GetPosition();
			return m_outBuffer.GetBuffer();
		}
		lock (this)
		{
			if (m_inBuffers == null || m_inBuffers.Count == 0)
			{
				Utils.Swap(ref m_inBuffer, ref m_outBuffer);
				if (m_inBuffer != null)
				{
					m_inBuffer.Reset();
				}
			}
			else
			{
				m_outBuffer = m_inBuffers.Dequeue();
			}
		}
		if (m_outBuffer != null && !m_outBuffer.IsReadableEmpty())
		{
			size = m_outBuffer.GetReadableSize();
			offset = m_outBuffer.GetPosition();
			return m_outBuffer.GetBuffer();
		}
		size = (offset = 0);
		return null;
	}

	public void RemoveSendData(int size)
	{
		if (m_outBuffer != null)
		{
			m_outBuffer.RemoveData(size);
			Interlocked.Add(ref m_dataSize, -size);
		}
	}

	public void WritePacket(NetPacket pck)
	{
		int readableSize = pck.GetReadableSize();
		lock (this)
		{
			WritePacketHeader(pck.Opcode, 4 + readableSize);
			WriteData(pck.GetBuffer(), pck.GetPosition(), readableSize);
		}
	}

	public void WritePacket(NetPacket pck, byte[] data, int offset = 0, int count = -1)
	{
		count = Math.Max((count != -1) ? count : (data.Length - offset), 0);
		int readableSize = pck.GetReadableSize();
		lock (this)
		{
			WritePacketHeader(pck.Opcode, 4 + readableSize + count);
			WriteData(pck.GetBuffer(), pck.GetPosition(), readableSize);
			WriteData(data, offset, count);
		}
	}

	public void WritePacket(NetPacket pck, NetBuffer data)
	{
		int readableSize = data.GetReadableSize();
		int readableSize2 = pck.GetReadableSize();
		lock (this)
		{
			WritePacketHeader(pck.Opcode, 4 + readableSize2 + readableSize);
			WriteData(pck.GetBuffer(), pck.GetPosition(), readableSize2);
			WriteData(data.GetBuffer(), data.GetPosition(), readableSize);
		}
	}

	public void WritePacket(NetPacket pck, NetPacket data)
	{
		int readableSize = data.GetReadableSize();
		int readableSize2 = pck.GetReadableSize();
		lock (this)
		{
			WritePacketHeader(pck.Opcode, 8 + readableSize2 + readableSize);
			WriteData(pck.GetBuffer(), pck.GetPosition(), readableSize2);
			WritePacketHeader(data.Opcode, 4 + readableSize);
			WriteData(data.GetBuffer(), data.GetPosition(), readableSize);
		}
	}

	private void WritePacketHeader(int opcode, int size)
	{
		m_inHeader.Clear();
		m_inHeader.WritePacketHeader(opcode, size);
		WriteData(m_inHeader.GetBuffer(), 0, m_inHeader.GetSize());
	}

	private void WriteData(byte[] data, int offset, int count)
	{
		while (count > 0)
		{
			if (m_inBuffer != null && m_inBuffer.IsWritableFull())
			{
				if (m_inBuffers == null)
				{
					m_inBuffers = new Queue<DataBuffer>(1);
				}
				m_inBuffers.Enqueue(m_inBuffer);
				m_inBuffer = null;
			}
			if (m_inBuffer == null)
			{
				m_inBuffer = new DataBuffer(m_bufferSize);
			}
			int num = Math.Min(m_inBuffer.GetWritableSize(), count);
			m_inBuffer.WriteData(data, offset, num);
			Interlocked.Add(ref m_dataSize, num);
			offset += num;
			count -= num;
		}
	}
}
