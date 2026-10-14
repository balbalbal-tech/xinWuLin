using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class MoveProver
{
	private struct PathFrag
	{
		public Vector3 pos;

		public Vector3 dir;

		public float costTime;
	}

	private List<PathFrag> m_allPathFrags = new List<PathFrag>(16);

	private int m_fragOpcode;

	private int m_tickOpcode;

	private Session m_pSession;

	private Thread m_pThread;

	private Coroutine m_co;

	private CancellationTokenSource m_cts;

	private int m_lastFrameCount4Move;

	private ulong m_lastSyncMoveTime;

	private long m_offsetServerSysTime;

	public static MoveProver Instance { get; } = new MoveProver();

	public uint SpeedSyncInst { get; private set; }

	public float MoveSpeedReal { get; private set; }

	public void SyncMoveSpeed(uint inst, float speed)
	{
		FlushAllPathFrags();
		SpeedSyncInst = inst;
		MoveSpeedReal = speed;
	}

	public void AppendPathFrag(Vector3 pos, Vector3 dir, float costTime)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		m_allPathFrags.Add(new PathFrag
		{
			pos = pos,
			dir = dir,
			costTime = costTime
		});
	}

	public void FlushAllPathFrags()
	{
		if (m_allPathFrags.Count != 0)
		{
			SendAllAllPathFrags();
			m_allPathFrags.Clear();
		}
	}

	private void SendAllAllPathFrags()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		foreach (PathFrag allPathFrag in m_allPathFrags)
		{
			num += allPathFrag.costTime;
		}
		NetPacket netPacket = NetPacket.New(m_fragOpcode);
		netPacket.Write(num);
		netPacket.Write(MoveSpeedReal);
		netPacket.Write(SpeedSyncInst);
		foreach (PathFrag allPathFrag2 in m_allPathFrags)
		{
			netPacket.Write(allPathFrag2.pos);
			netPacket.Write(allPathFrag2.dir);
			netPacket.Write(allPathFrag2.costTime);
		}
		lock (this)
		{
			m_pSession.PushSendPacket(netPacket);
		}
		NetPacket.Drop(netPacket);
	}

	public bool GrapMoveOwnership4Frame()
	{
		if (m_lastFrameCount4Move != Time.frameCount)
		{
			m_lastFrameCount4Move = Time.frameCount;
			return true;
		}
		return false;
	}

	public void SetServerSysTime(ulong t)
	{
		m_offsetServerSysTime = (long)t - (long)(MonotonicTime.realtimeSinceStartup * 1000f);
		m_pThread.Start(m_cts.Token);
	}

	private ulong SyncServerSysTime()
	{
		m_lastSyncMoveTime = (ulong)(MonotonicTime.realtimeSinceStartup * 1000f);
		return m_lastSyncMoveTime + (ulong)m_offsetServerSysTime;
	}

	private void SendSyncMoveTime(object state)
	{
		UnityHelper.LogInPackage("MoveProver_SendSyncMoveTime   ");
		CancellationToken cancellationToken = (CancellationToken)state;
		m_lastSyncMoveTime = (ulong)(MonotonicTime.realtimeSinceStartup * 1000f);
		while (!cancellationToken.IsCancellationRequested)
		{
			ulong num = (ulong)(MonotonicTime.realtimeSinceStartup * 1000f) - m_lastSyncMoveTime;
			if (num < 1000)
			{
				cancellationToken.WaitHandle.WaitOne((int)(1000 - num));
				continue;
			}
			lock (this)
			{
				int lastframeCount;
				float deltaTimeView;
				float surplusTime;
				do
				{
					lastframeCount = AppTime.Instance.lastframeCount;
					deltaTimeView = AppTime.Instance.deltaTimeView;
					surplusTime = AppTime.Instance.surplusTime;
				}
				while (lastframeCount != AppTime.Instance.lastframeCount);
				NetPacket netPacket = NetPacket.New_safe(m_tickOpcode, 32);
				netPacket.Write(Math.Min(deltaTimeView, 0.125f));
				netPacket.Write(Math.Min(surplusTime, 0.125f));
				netPacket.Write(SyncServerSysTime());
				m_pSession.PushSendPacket(netPacket);
				NetPacket.Drop_safe(netPacket);
				UnityHelper.LogInPackage("MoveProver_SendSyncMoveTime  PushSendPacket");
			}
		}
	}

	public void Enable(Session pSession, int fragOpcode, int tickOpcode)
	{
		m_fragOpcode = fragOpcode;
		m_tickOpcode = tickOpcode;
		m_pSession = pSession;
		m_pThread = new Thread(SendSyncMoveTime);
		m_cts = new CancellationTokenSource();
		MainThreadTaskInbox.Instance.Submit(delegate
		{
			m_co = X0.StartCoroutine(FlushAllPathFrags_co());
		});
	}

	public void Disable()
	{
		m_cts.Cancel();
		MainThreadTaskInbox.Instance.Submit(delegate
		{
			if (m_co != null)
			{
				X0.StopCoroutine(m_co);
			}
		});
	}

	private IEnumerator FlushAllPathFrags_co()
	{
		while (true)
		{
			yield return null;
			FlushAllPathFrags();
		}
	}
}
