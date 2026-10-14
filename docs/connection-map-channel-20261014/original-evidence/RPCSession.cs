using System.Collections.Generic;

public abstract class RPCSession : Session
{
	private ulong m_rpcSN;

	private readonly Dictionary<ulong, WaitRPCPacketResp> m_allRPCReqs = new Dictionary<ulong, WaitRPCPacketResp>();

	private readonly NetBuffer m_rpcMetaInfo = new NetBuffer(13);

	protected int m_rpcRespOpcode2S;

	protected int m_rpcRespOpcode2XS;

	private readonly List<ulong> m_delRPCReqs = new List<ulong>(1);

	public RPCSession()
	{
	}

	public override void OnDisconnected(KConnection.CloseConnectionBy closeBy)
	{
		base.OnDisconnected(closeBy);
		InterruptAllRPCRequests();
	}

	public override void Reset()
	{
		base.Reset();
		m_allRPCReqs.Clear();
	}

	public WaitRPCPacketResp RPCInvokeAndDropNetPacket(NetPacket pck, float timeout = 5f)
	{
		ulong num = ++m_rpcSN;
		m_rpcMetaInfo.Clear();
		m_rpcMetaInfo.Write(num);
		SendAndDropNetPacket(pck, m_rpcMetaInfo);
		WaitRPCPacketResp waitRPCPacketResp = new WaitRPCPacketResp(timeout);
		m_allRPCReqs.Add(num, waitRPCPacketResp);
		return waitRPCPacketResp;
	}

	public void RPCReplyAndDropNetPacket(NetPacket pck, ulong sn, int err = 0, bool eof = true)
	{
		pck.Opcode = m_rpcRespOpcode2S;
		m_rpcMetaInfo.Clear();
		m_rpcMetaInfo.Write(sn);
		m_rpcMetaInfo.Write(err);
		m_rpcMetaInfo.Write(eof);
		SendAndDropNetPacket(pck, m_rpcMetaInfo);
	}

	public void RPCReplyXAndDropNetPacket(NetPacket pck, ulong sn, int err = 0, bool eof = true)
	{
		pck.Opcode = m_rpcRespOpcode2XS;
		m_rpcMetaInfo.Clear();
		m_rpcMetaInfo.Write(sn);
		m_rpcMetaInfo.Write(err);
		m_rpcMetaInfo.Write(eof);
		SendAndDropNetPacket(pck, m_rpcMetaInfo);
	}

	public void OnRPCReply(NetBuffer pck, RPCRespMetaInfo info)
	{
		if (m_allRPCReqs.TryGetValue(info.sn, out var value))
		{
			value.pck = pck;
			value.info = info;
			m_allRPCReqs.Remove(info.sn);
		}
	}

	public void InterruptAllRPCRequests()
	{
		foreach (KeyValuePair<ulong, WaitRPCPacketResp> allRPCReq in m_allRPCReqs)
		{
			allRPCReq.Value.info.err = 2;
		}
		m_allRPCReqs.Clear();
	}

	public void Tick()
	{
		m_delRPCReqs.Clear();
		foreach (KeyValuePair<ulong, WaitRPCPacketResp> allRPCReq in m_allRPCReqs)
		{
			if (allRPCReq.Value.info.err != 0)
			{
				m_delRPCReqs.Add(allRPCReq.Key);
			}
		}
		foreach (ulong delRPCReq in m_delRPCReqs)
		{
			m_allRPCReqs.Remove(delRPCReq);
		}
	}

	public void SendAndDropNetPacket(NetPacket pck)
	{
		PushSendPacket(pck);
		NetPacket.Drop(pck);
	}

	public void SendAndDropNetPacket(NetPacket pck, NetBuffer data)
	{
		PushSendPacket(pck, data);
		NetPacket.Drop(pck);
	}
}
