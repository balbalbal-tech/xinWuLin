using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class Session : IDisposable
{
	public enum Status
	{
		Idle,
		Connecting,
		Running,
		Disabled
	}

	private KConnection m_connection;

	private Status m_status;

	private readonly MultiBufferQueue<NetPacket> m_packets;

	private readonly Dictionary<uint, NetPacket> m_fragments;

	private bool disposedValue;

	public Session()
	{
		m_status = Status.Idle;
		m_packets = new MultiBufferQueue<NetPacket>();
		m_fragments = new Dictionary<uint, NetPacket>();
	}

	public void Update()
	{
		int num = 0;
		NetPacket v = null;
		try
		{
			while (IsRunning() && m_packets.Dequeue(out v))
			{
				num = v.Opcode;
				switch (HandlePacket(v))
				{
				case SessionHandleStatus.SessionHandleCapture:
					v = null;
					break;
				case SessionHandleStatus.SessionHandleUnhandle:
					Debug.LogWarningFormat("SessionHandleUnhandle Opcode[{0}].", new object[1] { num });
					break;
				case SessionHandleStatus.SessionHandleWarning:
					Debug.LogWarningFormat("Handle Opcode[{0}] Warning!", new object[1] { num });
					break;
				case SessionHandleStatus.SessionHandleError:
					Debug.LogWarningFormat("Handle Opcode[{0}] Error!", new object[1] { num });
					break;
				default:
					Debug.LogErrorFormat("Fatal error occurred when processing opcode[{0}], the session has been removed.", new object[1] { num });
					ShutdownSession();
					break;
				case SessionHandleStatus.SessionHandleSuccess:
					break;
				}
				if (v != null)
				{
					NetPacket.Drop_safe(v);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogErrorFormat("Handle session opcode[{0}] exception occurred, {1}.\n{2}", new object[3] { num, ex.Message, ex.StackTrace });
		}
	}

	public void ConnectServer(string host, int port)
	{
		m_connection = new KConnection(this);
		m_connection.Start(host, port);
		m_status = Status.Connecting;
	}

	public void ShutdownSession(KConnection.CloseConnectionBy closeBy = KConnection.CloseConnectionBy.Shutdown)
	{
		m_connection?.Close(closeBy);
	}

	public virtual void OnConnected(string host, int port)
	{
		m_status = Status.Running;
	}

	public virtual void OnDisconnected(KConnection.CloseConnectionBy closeBy)
	{
		m_status = Status.Disabled;
	}

	public virtual void Reset()
	{
		m_connection?.Dispose();
		m_status = Status.Idle;
		m_packets.Clear();
		m_fragments.Clear();
	}

	public bool IsStatus(Status status)
	{
		return m_status == status;
	}

	public bool IsConnecting()
	{
		return m_status == Status.Connecting;
	}

	public bool IsRunning()
	{
		return m_status == Status.Running;
	}

	public bool IsActive()
	{
		return m_status != Status.Disabled;
	}

	public void PushSendPacket(NetPacket pck)
	{
		if (IsRunning())
		{
			m_connection.GetOutBuffer().WritePacket(pck);
			m_connection.TryWrite();
		}
	}

	public void PushSendPacket(NetPacket pck, byte[] data, int offset = 0, int count = -1)
	{
		if (IsRunning())
		{
			m_connection.GetOutBuffer().WritePacket(pck, data, offset, count);
			m_connection.TryWrite();
		}
	}

	public void PushSendPacket(NetPacket pck, NetBuffer data)
	{
		if (IsRunning())
		{
			m_connection.GetOutBuffer().WritePacket(pck, data);
			m_connection.TryWrite();
		}
	}

	public void PushSendPacket(NetPacket pck, NetPacket data)
	{
		if (IsRunning())
		{
			m_connection.GetOutBuffer().WritePacket(pck, data);
			m_connection.TryWrite();
		}
	}

	public void PushRecvPacket(NetPacket packet)
	{
		if (IsRunning())
		{
			if (packet.Opcode != 65535)
			{
				m_packets.Enqueue(packet);
			}
			else if ((packet = PushRecvFragmentPacket(packet)) != null)
			{
				m_packets.Enqueue(packet);
			}
		}
	}

	private NetPacket PushRecvFragmentPacket(NetPacket packet)
	{
		int size = packet.GetSize();
		packet.Read(out uint value);
		if (m_fragments.TryGetValue(value, out var value2))
		{
			value2.Append(packet.GetBuffer(), packet.GetPosition(), packet.GetReadableSize());
		}
		else
		{
			m_fragments.Add(value, packet);
			value2 = packet;
		}
		if (size < 65531)
		{
			m_fragments.Remove(value);
			value2.ReadLargePacketHeader(out var opcode, out var size2);
			if (size2 != value2.GetReadableSize() + 6)
			{
				throw new ArgumentOutOfRangeException();
			}
			value2.Opcode = opcode;
			return value2;
		}
		return null;
	}

	protected abstract SessionHandleStatus HandlePacket(NetPacket pck);

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (m_connection != null)
			{
				m_connection.Dispose();
			}
			disposedValue = true;
		}
	}

	~Session()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
