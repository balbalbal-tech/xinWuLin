using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PathMoveComponent
{
	private readonly Unit m_pOwner;

	private bool m_isSuspending;

	private bool m_isSuspendMoving;

	private PathMoveType m_moveType;

	private bool m_isMoving;

	private Vector3 m_facePos;

	private Vector3 m_tgtPos;

	private float m_keepDist;

	private uint m_iMovePathCount;

	private uint m_iStartPathCount;

	private List<Vector3> m_fMovePath;

	private bool m_isNewSubPath;

	private bool m_isTurning;

	private Vector3 m_tgtDir;

	public Action<bool> OnMoveFinished;

	public Action<bool> OnLastMoveFinished;

	public Action<bool> OnFirstMoveFinished;

	public Action<Vector3, Vector3, float> OnPartMove;

	public Func<Vector3, Vector3, bool> SubPathTraverser;

	public bool IsSuspending()
	{
		return m_isSuspending;
	}

	public bool IsSuspendMoving()
	{
		return m_isSuspendMoving;
	}

	public bool IsFacePos()
	{
		return m_facePos.y < 2.1474836E+09f;
	}

	public bool IsMoving()
	{
		return m_isMoving;
	}

	public bool IsTurning()
	{
		return m_isTurning;
	}

	public uint GetMovePathCount()
	{
		return m_iMovePathCount;
	}

	public List<Vector3> GetMovePath()
	{
		return m_fMovePath;
	}

	public PathMoveComponent(Unit pOwner)
	{
		m_pOwner = pOwner;
	}

	public void ReadFromCreatePacket(NetPacket recvPacket)
	{
		recvPacket.Read(out m_isMoving);
		if (m_isMoving)
		{
			ReadFromCreateUpdateMovePacket(recvPacket);
		}
		recvPacket.Read(out m_isTurning);
		if (m_isTurning)
		{
			ReadFromCreateUpdateTurnPacket(recvPacket);
		}
	}

	public void ReadFromCreateUpdateMovePacket(NetPacket recvPacket)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		recvPacket.Read(out m_facePos);
		recvPacket.Read(out m_tgtPos);
		recvPacket.Read(out m_keepDist);
		recvPacket.Read(out m_iMovePathCount);
		m_iStartPathCount = m_iMovePathCount;
		recvPacket.Read(out uint value);
		Utils.ResizeList(ref m_fMovePath, (int)value);
		for (uint num = 0u; num < value; num++)
		{
			recvPacket.Read(out Vector3 arg);
			m_fMovePath[(int)num] = arg;
		}
		m_isNewSubPath = false;
	}

	public void ReadFromCreateUpdateTurnPacket(NetPacket recvPacket)
	{
		recvPacket.Read(out m_tgtDir);
	}

	public void WriteToCreateUpdateMovePacket4Hero(NetPacket sendPacket)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		sendPacket.Write(m_tgtPos);
		sendPacket.Write(m_keepDist);
		sendPacket.Write(m_iMovePathCount);
		sendPacket.Write((uint)Math.Max(m_fMovePath.Count - (int)m_iMovePathCount, 0));
		int i = (int)m_iMovePathCount;
		for (int count = m_fMovePath.Count; i < count; i++)
		{
			sendPacket.Write(m_fMovePath[i]);
		}
	}

	public void StartMoveFromNavPath4Hero(Vector3[] fMovePath, Vector3 tgtPos, float keepDist)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (m_isSuspending)
		{
			m_isSuspendMoving = true;
		}
		else
		{
			m_isMoving = true;
		}
		m_facePos.y = float.MaxValue;
		m_tgtPos = tgtPos;
		m_keepDist = keepDist;
		m_iMovePathCount = 0u;
		m_iStartPathCount = 0u;
		Utils.AssignList(ref m_fMovePath, fMovePath);
		m_isNewSubPath = false;
		m_moveType = PathMoveType.MoveByHero;
	}

	public void StartMoveFromNavPath4Player(NetPacket recvPacket)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		m_isMoving = true;
		m_facePos.y = float.MaxValue;
		recvPacket.Read(out m_tgtPos);
		recvPacket.Read(out m_keepDist);
		recvPacket.Read(out m_iMovePathCount);
		m_iStartPathCount = m_iMovePathCount;
		recvPacket.Read(out uint value);
		Utils.ResizeList(ref m_fMovePath, (int)value);
		for (uint num = 0u; num < value; num++)
		{
			recvPacket.Read(out Vector3 arg);
			m_fMovePath[(int)num] = arg;
		}
		m_isNewSubPath = false;
		m_moveType = PathMoveType.MoveByPlayer;
	}

	public bool JumpToNextSubPathPosition()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Vector3 netPosition = m_pOwner.GetNetPosition();
		NavMeshHit val2 = default(NavMeshHit);
		for (int num = (int)m_iStartPathCount + m_fMovePath.Count - 1; num >= (int)m_iMovePathCount; num--)
		{
			Vector3 val = m_fMovePath[num - (int)m_iStartPathCount];
			if (!NavMesh.Raycast(netPosition, val, ref val2, m_pOwner.NavAreaMask))
			{
				m_iMovePathCount = (uint)num;
				return true;
			}
		}
		return false;
	}

	public float UpdateMove(float availTime)
	{
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		if (!IsMoving() || IsTurning())
		{
			return availTime;
		}
		float moveSpeed = m_pOwner.GetMoveSpeed();
		if (moveSpeed <= 0.01f)
		{
			return availTime;
		}
		Func<bool> func = () => m_keepDist > 0f && m_iStartPathCount + m_fMovePath.Count == m_iMovePathCount + 1;
		Func<Vector3, float> func2 = delegate(Vector3 tgtDir)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			StartTurnByMoving(tgtDir);
			return UpdateTurn(availTime);
		};
		float arg = 0f;
		bool flag = IsFacePos();
		while (availTime > 0f && m_iMovePathCount < m_iStartPathCount + m_fMovePath.Count)
		{
			Vector3 val = m_fMovePath[(int)(m_iMovePathCount - m_iStartPathCount)];
			Vector3 arg2 = val - m_pOwner.GetNetPosition();
			if (((Vector3)(ref arg2)).sqrMagnitude < 1E-06f)
			{
				m_pOwner.SetNetPosition(val);
				m_iMovePathCount++;
				m_isNewSubPath = true;
				availTime -= (arg = ((Vector3)(ref arg2)).magnitude / moveSpeed);
				OnPartMove?.Invoke(m_pOwner.GetNetPosition(), m_pOwner.GetNetDirection(), arg);
				continue;
			}
			if (!flag && (availTime = func2(arg2)) <= 0f)
			{
				break;
			}
			if (m_isNewSubPath)
			{
				m_isNewSubPath = false;
				if (SubPathTraverser != null && SubPathTraverser(m_pOwner.GetNetPosition(), val))
				{
					break;
				}
			}
			bool flag2 = func();
			float num = 0f;
			if (flag2)
			{
				Vector3 val2 = m_tgtPos - m_pOwner.GetNetPosition();
				num = ((Vector3)(ref val2)).magnitude;
			}
			float magnitude = ((Vector3)(ref arg2)).magnitude;
			float num2 = moveSpeed * availTime;
			Vector3 normalized = ((Vector3)(ref arg2)).normalized;
			if (num2 < magnitude && (!flag2 || num2 < num - m_keepDist))
			{
				m_pOwner.ApplyNetDeltaPosition(normalized * num2);
				availTime -= (arg = availTime);
			}
			else
			{
				if (flag2)
				{
					if (num > m_keepDist)
					{
						float num3 = Mathf.Min(num - m_keepDist, Mathf.Min(magnitude, num2));
						m_pOwner.ApplyNetDeltaPosition(normalized * num3);
						availTime -= (arg = num3 / moveSpeed);
					}
				}
				else
				{
					m_pOwner.SetNetPosition(val);
					availTime -= (arg = magnitude / moveSpeed);
				}
				m_iMovePathCount++;
				m_isNewSubPath = true;
			}
			OnPartMove?.Invoke(m_pOwner.GetNetPosition(), m_pOwner.GetNetDirection(), arg);
		}
		if (flag)
		{
			m_pOwner.SetNetDirection(m_facePos - m_pOwner.GetNetPosition());
			OnPartMove?.Invoke(m_pOwner.GetNetPosition(), m_pOwner.GetNetDirection(), 0f);
		}
		if (m_iMovePathCount >= m_iStartPathCount + m_fMovePath.Count)
		{
			StopMove4Private();
		}
		return availTime;
	}

	private void StopMove4Private()
	{
		m_isMoving = false;
		OnFirstMoveFinished?.Invoke(obj: true);
		OnMoveFinished?.Invoke(obj: true);
		OnLastMoveFinished?.Invoke(obj: true);
	}

	public void StopMove4Control()
	{
		if (m_isMoving)
		{
			m_isMoving = (m_isTurning = false);
			OnFirstMoveFinished?.Invoke(obj: false);
			OnMoveFinished?.Invoke(obj: false);
			OnLastMoveFinished?.Invoke(obj: false);
		}
		m_isSuspendMoving = false;
	}

	public bool PauseMove4Control()
	{
		bool result = false;
		if (m_isMoving)
		{
			m_isMoving = (m_isTurning = false);
			m_isSuspendMoving = true;
			result = true;
		}
		return result;
	}

	public bool ResumeMove4Control()
	{
		bool result = false;
		if (!m_isSuspending)
		{
			if (m_isSuspendMoving)
			{
				m_isMoving = true;
				result = true;
			}
			m_isSuspendMoving = false;
		}
		return result;
	}

	public bool SuspendMove4Control()
	{
		bool result = false;
		if (m_isMoving)
		{
			m_isMoving = (m_isTurning = false);
			m_isSuspendMoving = true;
			result = true;
		}
		m_isSuspending = true;
		return result;
	}

	public bool AwakeMove4Control()
	{
		bool result = false;
		if (m_isSuspending && m_isSuspendMoving)
		{
			m_isMoving = true;
			result = true;
		}
		m_isSuspending = false;
		m_isSuspendMoving = false;
		return result;
	}

	public void StartMove4Net(Vector3 pos, Vector3 dir)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		m_isMoving = true;
		m_pOwner.GetSmoothMoveComponent().SyncMove4Net(pos, dir, m_fMovePath, m_iStartPathCount, ref m_iMovePathCount);
		if (IsFacePos())
		{
			StartTurnByMoving(m_facePos - m_pOwner.GetNetPosition());
		}
	}

	public void SyncMove4Net(Vector3 pos, Vector3 dir, uint iMovePathCount)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		m_iMovePathCount = iMovePathCount;
		m_pOwner.GetSmoothMoveComponent().SyncMove4Net(pos, dir, m_fMovePath, m_iStartPathCount, ref m_iMovePathCount);
	}

	public void StopMove4Net(Vector3 pos, Vector3 dir)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		m_isMoving = (m_isTurning = false);
		m_pOwner.GetSmoothMoveComponent().StopMove4Net(pos, dir, isMoving: true);
	}

	public float UpdateTurn(float availTime)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		if (!IsTurning())
		{
			return availTime;
		}
		if (m_pOwner.GetProto().charFlags.isFastTurn)
		{
			m_pOwner.SetNetDirection(m_tgtDir);
			StopTurn4Private();
			return availTime;
		}
		if (!vector3f.Has2DAngle(in m_tgtDir) || !vector3f.Has2DAngle(m_pOwner.GetNetDirection()))
		{
			m_pOwner.SetNetDirection(m_tgtDir);
			StopTurn4Private();
			return availTime;
		}
		float num = (float)Math.PI / 180f * m_pOwner.GetTurnSpeed();
		float num2 = MathUtils.Calc2DIncludedAngle(in m_tgtDir, m_pOwner.GetNetDirection());
		float num3 = Mathf.Abs(num2) / num;
		if (num3 <= availTime)
		{
			m_pOwner.SetNetDirection(m_tgtDir);
			StopTurn4Private();
			return availTime - num3;
		}
		Vector3 v = m_pOwner.GetNetDirection();
		int num4 = ((!(num2 < 0f)) ? 1 : (-1));
		vector3f.rotateXZBy(ref v, availTime * num * (float)num4);
		m_pOwner.SetNetDirection(v);
		return 0f;
	}

	private void StartTurnByMoving(Vector3 tgtDir)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		tgtDir.y = 0f;
		if (((Vector3)(ref tgtDir)).sqrMagnitude < 1E-06f)
		{
			StopTurn4Private();
			return;
		}
		Vector3 val;
		if (IsTurning())
		{
			val = Vector3.Cross(tgtDir, m_tgtDir);
			if (((Vector3)(ref val)).sqrMagnitude == 0f)
			{
				return;
			}
		}
		else
		{
			val = Vector3.Cross(tgtDir, m_pOwner.GetNetDirection());
			if (((Vector3)(ref val)).sqrMagnitude == 0f)
			{
				return;
			}
		}
		m_tgtDir = ((Vector3)(ref tgtDir)).normalized;
		m_isTurning = true;
	}

	private void StopTurn4Private()
	{
		m_isTurning = false;
	}

	public void StartTurn4Net(Vector3 pos, Vector3 dir)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		m_isTurning = true;
		m_pOwner.GetSmoothMoveComponent().StopMove4Net(pos, dir, m_pOwner.GetSmoothMoveComponent().IsStopMove4NetMoving());
	}

	public void SyncTurn4Net(Vector3 pos, Vector3 dir)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		m_pOwner.GetSmoothMoveComponent().StopMove4Net(pos, dir, m_pOwner.GetSmoothMoveComponent().IsStopMove4NetMoving());
	}

	public void StopTurn4Net(Vector3 pos, Vector3 dir)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		m_isTurning = false;
		m_pOwner.GetSmoothMoveComponent().StopMove4Net(pos, dir, m_pOwner.GetSmoothMoveComponent().IsStopMove4NetMoving());
	}

	public void ChangeMove4Net(MoveChangeType type, NetPacket pck)
	{
		switch (type)
		{
		case MoveChangeType.MoveChangeKeepDist:
			pck.Read(out m_keepDist);
			break;
		case MoveChangeType.MoveChangeFacePos:
			pck.Read(out m_facePos);
			break;
		}
	}

	public void ClearStatus()
	{
		m_isSuspending = false;
		m_isSuspendMoving = false;
		m_isMoving = false;
		m_isTurning = false;
	}
}
