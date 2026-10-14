using System;
using System.Text;
using UnityEngine;

public class NetBuffer : IUnpacker
{
	private byte[] m_buffer;

	private int m_rpos;

	private int m_wpos;

	public NetBuffer(int capacity = 256)
	{
		m_buffer = new byte[capacity];
	}

	public NetBuffer(byte[] buffer, int rpos, int wpos)
	{
		m_buffer = buffer;
		m_rpos = rpos;
		m_wpos = wpos;
	}

	public byte[] GetBuffer()
	{
		return m_buffer;
	}

	public int GetSize()
	{
		return m_wpos;
	}

	public int GetPosition()
	{
		return m_rpos;
	}

	public void Clear()
	{
		m_rpos = (m_wpos = 0);
	}

	public void Erlarge(int size)
	{
		CheckWriteSize(size - m_wpos);
		m_wpos = size;
	}

	public void Shrink(int size)
	{
		m_wpos = size;
		m_rpos = Math.Min(m_rpos, size);
	}

	public void ResetReadPosition()
	{
		m_rpos = 0;
	}

	public void AdjustReadPosition(int size)
	{
		m_rpos += size;
	}

	public void SkipReadPositionToEnd()
	{
		m_rpos = m_wpos;
	}

	public bool IsReadableEmpty()
	{
		return m_rpos >= m_wpos;
	}

	public int GetReadableSize()
	{
		return m_wpos - m_rpos;
	}

	public byte[] GetReadableBytes()
	{
		byte[] array = null;
		int num = Math.Max(m_wpos - m_rpos, 0);
		if (num != 0)
		{
			array = new byte[num];
			Buffer.BlockCopy(m_buffer, m_rpos, array, 0, num);
		}
		return array;
	}

	public string GetReadableString()
	{
		string result = null;
		int num = Math.Max(m_wpos - m_rpos, 0);
		if (num != 0)
		{
			result = Encoding.UTF8.GetString(m_buffer, m_rpos, num);
		}
		return result;
	}

	public int Skip(int count)
	{
		return InternalSkip(count);
	}

	public void Append(byte[] buffer, int offset = 0, int count = -1)
	{
		InternalWrite(buffer, offset, count);
	}

	public void Take(byte[] buffer, int offset = 0, int count = -1)
	{
		InternalRead(buffer, offset, count);
	}

	public void Write(char value)
	{
		InternalWriteByte((byte)value);
	}

	public void Write(bool value)
	{
		InternalWriteByte((byte)(value ? 1u : 0u));
	}

	public unsafe void Write(float value)
	{
		InternalWrite(&value, 4);
	}

	public unsafe void Write(double value)
	{
		InternalWrite(&value, 8);
	}

	public void Write(sbyte value)
	{
		InternalWriteByte((byte)value);
	}

	public void Write(byte value)
	{
		InternalWriteByte(value);
	}

	public unsafe void Write(short value)
	{
		InternalWrite(&value, 2);
	}

	public unsafe void Write(ushort value)
	{
		InternalWrite(&value, 2);
	}

	public unsafe void Write(int value)
	{
		InternalWrite(&value, 4);
	}

	public unsafe void Write(uint value)
	{
		InternalWrite(&value, 4);
	}

	public unsafe void Write(long value)
	{
		InternalWrite(&value, 8);
	}

	public unsafe void Write(ulong value)
	{
		InternalWrite(&value, 8);
	}

	public void Write(string value)
	{
		Write((value != null && value.Length != 0) ? Encoding.UTF8.GetBytes(value) : null);
	}

	public void Write(byte[] value)
	{
		int num = ((value != null) ? value.Length : 0);
		Write((ushort)num);
		if (num != 0)
		{
			InternalWrite(value);
		}
	}

	public void Read(out char value)
	{
		value = (char)m_buffer[InternalSkip(1)];
	}

	public void Read(out bool value)
	{
		value = m_buffer[InternalSkip(1)] != 0;
	}

	public void Read(out float value)
	{
		value = BitConverter.ToSingle(m_buffer, InternalSkip(4));
	}

	public void Read(out double value)
	{
		value = BitConverter.ToDouble(m_buffer, InternalSkip(8));
	}

	public void Read(out sbyte value)
	{
		value = (sbyte)m_buffer[InternalSkip(1)];
	}

	public void Read(out byte value)
	{
		value = m_buffer[InternalSkip(1)];
	}

	public void Read(out short value)
	{
		value = BitConverter.ToInt16(m_buffer, InternalSkip(2));
	}

	public void Read(out ushort value)
	{
		value = BitConverter.ToUInt16(m_buffer, InternalSkip(2));
	}

	public void Read(out int value)
	{
		value = BitConverter.ToInt32(m_buffer, InternalSkip(4));
	}

	public void Read(out uint value)
	{
		value = BitConverter.ToUInt32(m_buffer, InternalSkip(4));
	}

	public void Read(out long value)
	{
		value = BitConverter.ToInt64(m_buffer, InternalSkip(8));
	}

	public void Read(out ulong value)
	{
		value = BitConverter.ToUInt64(m_buffer, InternalSkip(8));
	}

	public void Read(out string value)
	{
		Read(out ushort value2);
		if (value2 != 0)
		{
			value = Encoding.UTF8.GetString(m_buffer, InternalSkip(value2), value2);
		}
		else
		{
			value = null;
		}
	}

	public void Read(out byte[] value)
	{
		Read(out ushort value2);
		if (value2 != 0)
		{
			value = new byte[value2];
			InternalRead(value);
		}
		else
		{
			value = null;
		}
	}

	public void Read(out ObjGUID arg)
	{
		arg = default(ObjGUID);
		Read(out arg.objGUID);
	}

	public void Read(out InstGUID arg)
	{
		arg = default(InstGUID);
		Read(out arg.instGUID);
	}

	public void Read(out Vector2 arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		arg = default(Vector2);
		Read(out arg.x);
		Read(out arg.y);
	}

	public void Read(out Vector3 arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		arg = default(Vector3);
		Read(out arg.x);
		Read(out arg.y);
		Read(out arg.z);
	}

	public void Read(out Vector4 arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		arg = default(Vector4);
		Read(out arg.x);
		Read(out arg.y);
		Read(out arg.z);
		Read(out arg.w);
	}

	public void Write(ObjGUID arg)
	{
		Write(arg.objGUID);
	}

	public void Write(InstGUID arg)
	{
		Write(arg.instGUID);
	}

	public void Write(Vector2 arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		Write(arg.x);
		Write(arg.y);
	}

	public void Write(Vector3 arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Write(arg.x);
		Write(arg.y);
		Write(arg.z);
	}

	public void Write(Vector4 arg)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Write(arg.x);
		Write(arg.y);
		Write(arg.z);
		Write(arg.w);
	}

	private void InternalWrite(byte[] buffer, int offset = 0, int count = -1)
	{
		count = ((count != -1) ? count : (buffer.Length - offset));
		if (count > 0)
		{
			CheckWriteSize(count);
			Buffer.BlockCopy(buffer, offset, m_buffer, m_wpos, count);
			m_wpos += count;
		}
	}

	private unsafe void InternalWrite(void* buffer, int count)
	{
		CheckWriteSize(count);
		fixed (byte* ptr = &m_buffer[m_wpos])
		{
			void* destination = ptr;
			Buffer.MemoryCopy(buffer, destination, count, count);
		}
		m_wpos += count;
	}

	private void InternalWriteByte(byte value)
	{
		CheckWriteSize(1);
		m_buffer[m_wpos] = value;
		m_wpos++;
	}

	private void InternalRead(byte[] buffer, int offset = 0, int count = -1)
	{
		count = ((count != -1) ? count : (buffer.Length - offset));
		if (count > 0)
		{
			CheckReadSize(count);
			Buffer.BlockCopy(m_buffer, m_rpos, buffer, offset, count);
			m_rpos += count;
		}
	}

	private int InternalSkip(int count)
	{
		CheckReadSize(count);
		m_rpos += count;
		return m_rpos - count;
	}

	private void CheckWriteSize(int size)
	{
		if (m_wpos + size > m_buffer.Length)
		{
			byte[] array = new byte[Math.Max(m_wpos + size, m_buffer.Length << 1)];
			Buffer.BlockCopy(m_buffer, 0, array, 0, m_wpos);
			m_buffer = array;
		}
	}

	private void CheckReadSize(int size)
	{
		if (m_rpos + size > m_wpos)
		{
			throw new ArgumentException($"out of range: rpos={m_rpos},wpos={m_wpos},size={size}");
		}
	}
}
