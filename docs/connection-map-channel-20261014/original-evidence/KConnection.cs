using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;

public class KConnection : IDisposable
{
	public enum CloseConnectionBy
	{
		Shutdown,
		InternetError,
		ConnectedFailed,
		LZ4,
		StartReconnect,
		ReconnectFailed,
		Unknown
	}

	private readonly Session m_session;

	private int m_active;

	private Socket m_socket;

	private string m_host;

	private int m_port;

	private IPAddress[] m_addresses;

	private int m_tryindex;

	private readonly NetPacket m_header;

	private readonly CircularBuffer m_inBuffer;

	private readonly SendDoubleBuffer m_outBuffer;

	private readonly IntPtr m_inProcessor;

	private readonly CircularBuffer m_inDataPipe;

	private readonly IntPtr m_outProcessor;

	private readonly CircularBuffer m_outDataPipe;

	private bool m_outFlush;

	private int m_writeFlag;

	private readonly SocketAsyncEventArgs m_writeArgs;

	private readonly SocketAsyncEventArgs m_readArgs;

	private readonly SocketAsyncEventArgs m_connectArgs;

	private bool disposedValue;

	public KConnection(Session session)
	{
		m_session = session;
		m_header = new NetPacket(0, 4);
		m_header.Erlarge(4);
		m_inBuffer = new CircularBuffer(65536uL);
		m_outBuffer = new SendDoubleBuffer();
		m_inProcessor = lz4.DecompressStream_New();
		m_inDataPipe = new CircularBuffer(65536uL);
		m_outProcessor = lz4.CompressStream_New();
		m_outDataPipe = new CircularBuffer(65536uL);
		m_outFlush = true;
		m_connectArgs = new SocketAsyncEventArgs();
		m_connectArgs.Completed += OnConnectCompleted;
		m_readArgs = new SocketAsyncEventArgs();
		m_readArgs.Completed += OnReceiveCompleted;
		m_writeArgs = new SocketAsyncEventArgs();
		m_writeArgs.Completed += OnSendCompleted;
	}

	public void Start(string host, int port)
	{
		m_host = host;
		m_port = port;
		Interlocked.Exchange(ref m_active, 1);
		ThreadPool.QueueUserWorkItem(delegate
		{
			StartConnect();
		});
	}

	public void Close(CloseConnectionBy closeBy)
	{
		if (Interlocked.CompareExchange(ref m_active, 0, 1) == 1)
		{
			if (m_socket != null)
			{
				m_socket.Close();
			}
			m_session.OnDisconnected(closeBy);
		}
	}

	public void TryWrite()
	{
		if (Interlocked.CompareExchange(ref m_writeFlag, 1, 0) == 0)
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				StartSendAsync();
			});
		}
	}

	public SendDoubleBuffer GetOutBuffer()
	{
		return m_outBuffer;
	}

	public bool IsActive()
	{
		return m_active != 0;
	}

	private void StartConnect()
	{
		m_addresses = Dns.GetHostAddresses(m_host);
		m_tryindex = 0;
		TryConnectAsync();
	}

	private void TryConnectAsync()
	{
		if (!IsActive())
		{
			return;
		}
		while (m_tryindex < m_addresses.Length)
		{
			IPAddress iPAddress = m_addresses[m_tryindex];
			AddressFamily addressFamily = iPAddress.AddressFamily;
			if (addressFamily == AddressFamily.InterNetwork || addressFamily == AddressFamily.InterNetworkV6)
			{
				m_connectArgs.RemoteEndPoint = new IPEndPoint(iPAddress, m_port);
				m_socket = new Socket(iPAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				if (!m_socket.ConnectAsync(m_connectArgs))
				{
					OnConnectCompleted(m_socket, m_connectArgs);
				}
				return;
			}
			m_tryindex++;
		}
		Close(CloseConnectionBy.ConnectedFailed);
	}

	private void OnConnectCompleted(object sender, SocketAsyncEventArgs e)
	{
		if (IsActive())
		{
			if (e.SocketError != SocketError.Success)
			{
				m_tryindex++;
				m_socket.Dispose();
				TryConnectAsync();
			}
			else
			{
				m_socket.NoDelay = true;
				m_session.OnConnected(m_host, m_port);
				StartReceiveAsync();
			}
		}
	}

	private void StartReceiveAsync()
	{
		if (IsActive())
		{
			m_readArgs.SetBuffer(m_inDataPipe.GetBuffer(), (int)m_inDataPipe.GetContiguiousWritableOffset(), (int)m_inDataPipe.GetContiguiousWritableSpace());
			if (!m_socket.ReceiveAsync(m_readArgs))
			{
				OnReceiveCompleted(m_socket, m_readArgs);
			}
		}
	}

	private void OnReceiveCompleted(object sender, SocketAsyncEventArgs e)
	{
		if (!IsActive())
		{
			return;
		}
		if (e.SocketError != SocketError.Success)
		{
			Close(CloseConnectionBy.InternetError);
			return;
		}
		m_inDataPipe.GetBuffer();
		m_inDataPipe.GetContiguiousWritableOffset();
		m_inDataPipe.GetContiguiousWritableSpace();
		m_inDataPipe.IncrementContiguiousWritten((ulong)e.BytesTransferred);
		while (InDataPipe2InBuffer())
		{
			while (true)
			{
				NetPacket netPacket = ReadPacketFromBuffer();
				if (netPacket == null)
				{
					break;
				}
				m_session.PushRecvPacket(netPacket);
			}
		}
		StartReceiveAsync();
	}

	private void StartSendAsync()
	{
		while (true)
		{
			if (IsActive() && !m_outDataPipe.IsFull() && OutBuffer2OutDataPipe())
			{
				continue;
			}
			if (!IsActive())
			{
				break;
			}
			byte[] buffer = m_outDataPipe.GetBuffer();
			int offset = (int)m_outDataPipe.GetContiguiousReadableOffset();
			int num = (int)m_outDataPipe.GetContiguiousReadableSpace();
			if (num > 0)
			{
				m_writeArgs.SetBuffer(buffer, offset, num);
				if (!m_socket.SendAsync(m_writeArgs))
				{
					OnSendCompleted(m_socket, m_writeArgs);
				}
				break;
			}
			Interlocked.Exchange(ref m_writeFlag, 0);
			if (m_outBuffer.GetSendDataSize() <= 0 || Interlocked.CompareExchange(ref m_writeFlag, 1, 0) != 0)
			{
				break;
			}
		}
	}

	private void OnSendCompleted(object sender, SocketAsyncEventArgs e)
	{
		if (IsActive())
		{
			if (e.SocketError != SocketError.Success)
			{
				Close(CloseConnectionBy.InternetError);
				return;
			}
			m_outDataPipe.GetBuffer();
			m_outDataPipe.GetContiguiousReadableOffset();
			m_outDataPipe.GetContiguiousReadableSpace();
			m_outDataPipe.IncrementContiguiousRead((ulong)e.BytesTransferred);
			StartSendAsync();
		}
	}

	private NetPacket ReadPacketFromBuffer()
	{
		if (!IsActive())
		{
			return null;
		}
		ulong readableSpace = m_inBuffer.GetReadableSpace();
		if (readableSpace < 4)
		{
			return null;
		}
		m_header.ResetReadPosition();
		m_inBuffer.Peek(m_header.GetBuffer(), 0, m_header.GetSize());
		m_header.ReadPacketHeader(out var opcode, out var size);
		if (readableSpace < size)
		{
			return null;
		}
		NetPacket netPacket = NetPacket.New_safe(opcode, size - 4);
		netPacket.Erlarge(size - 4);
		m_inBuffer.Remove(4);
		m_inBuffer.Read(netPacket.GetBuffer(), 0, netPacket.GetSize());
		return netPacket;
	}

	private bool InDataPipe2InBuffer()
	{
		if (m_inDataPipe.IsEmpty())
		{
			return false;
		}
		int num = (int)m_inDataPipe.GetContiguiousReadableSpace();
		int num2 = (int)m_inBuffer.GetContiguiousWritableSpace();
		if (!lz4.DecompressStream_Decompress(m_inProcessor, m_inDataPipe.GetBuffer(), (int)m_inDataPipe.GetContiguiousReadableOffset(), ref num, m_inBuffer.GetBuffer(), (int)m_inBuffer.GetContiguiousWritableOffset(), ref num2))
		{
			Close(CloseConnectionBy.LZ4);
			return false;
		}
		m_inDataPipe.IncrementContiguiousRead((ulong)num);
		m_inBuffer.IncrementContiguiousWritten((ulong)num2);
		return true;
	}

	private bool OutBuffer2OutDataPipe()
	{
		byte[] sendData = m_outBuffer.GetSendData(out var offset, out var size);
		if (sendData != null && size > 0)
		{
			int size2 = size;
			int num = (int)m_outDataPipe.GetContiguiousWritableSpace();
			if (!lz4.CompressStream_Compress(m_outProcessor, sendData, offset, ref size2, m_outDataPipe.GetBuffer(), (int)m_outDataPipe.GetContiguiousWritableOffset(), ref num))
			{
				Close(CloseConnectionBy.LZ4);
				return false;
			}
			m_outBuffer.RemoveSendData(size2);
			m_outDataPipe.IncrementContiguiousWritten((ulong)num);
			m_outFlush = false;
			return true;
		}
		if (!m_outFlush)
		{
			int num2 = (int)m_outDataPipe.GetContiguiousWritableSpace();
			int num3 = num2;
			if (!lz4.CompressStream_Flush(m_outProcessor, m_outDataPipe.GetBuffer(), (int)m_outDataPipe.GetContiguiousWritableOffset(), ref num3))
			{
				Close(CloseConnectionBy.LZ4);
				return false;
			}
			m_outDataPipe.IncrementContiguiousWritten((ulong)num3);
			if (num3 < num2)
			{
				m_outFlush = true;
			}
			return true;
		}
		return false;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (!disposedValue)
		{
			if (disposing)
			{
				Interlocked.Exchange(ref m_active, 0);
			}
			if (m_socket != null)
			{
				m_socket.Dispose();
			}
			m_writeArgs.Dispose();
			m_readArgs.Dispose();
			m_connectArgs.Dispose();
			lz4.DecompressStream_Release(m_inProcessor);
			lz4.CompressStream_Release(m_outProcessor);
			disposedValue = true;
		}
	}

	~KConnection()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}
}
