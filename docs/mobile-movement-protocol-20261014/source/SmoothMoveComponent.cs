using System;
using System.Collections.Generic;
using UnityEngine;

public class SmoothMoveComponent
{
	public enum Mode
	{
		None,
		StopMove4Net,
		SyncMove4Net
	}

	private readonly Unit m_pOwner;

	private Mode m_mode;

	private Vector3 m_tgtPos;

	private float m_moveSpeed;

	private bool m_isAnimMoving;

	private float m_adjustTime;

	private float m_scaleValue;

	private const float MaxStopTime = 0.3f;

	private const float MaxSyncTime = 1f;

	public bool IsStopMove4NetMode()
	{
		return m_mode == Mode.StopMove4Net;
	}

	public bool IsSyncMove4NetMode()
	{
		return m_mode == Mode.SyncMove4Net;
	}

	public bool IsStopMove4NetMoving()
	{
		if (m_isAnimMoving)
		{
			return IsStopMove4NetMode();
		}
		return false;
	}

	public SmoothMoveComponent(Unit pOwner)
	{
		m_pOwner = pOwner;
	}

	public void StopMove4Net(Vector3 netPos, Vector3 netDir, bool isMoving)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		m_mode = Mode.StopMove4Net;
		m_tgtPos = netPos;
		m_isAnimMoving = isMoving;
		if (netDir.y < 2.1474836E+09f)
		{
			m_pOwner.SetNetDirection(netDir);
		}
		Vector3 val = m_tgtPos - m_pOwner.GetNetPosition();
		float magnitude = ((Vector3)(ref val)).magnitude;
		m_moveSpeed = m_pOwner.GetMoveSpeed();
		if (m_moveSpeed * 0.3f < magnitude)
		{
			m_moveSpeed = magnitude / 0.3f;
		}
	}

	public void UpdateMove4Stop(float availTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = m_tgtPos - m_pOwner.GetNetPosition();
		float magnitude = ((Vector3)(ref val)).magnitude;
		float num = m_moveSpeed * availTime;
		if (num < magnitude)
		{
			m_pOwner.ApplyNetDeltaPosition(val * (num / magnitude));
			return;
		}
		m_pOwner.SetNetPosition(m_tgtPos);
		m_mode = Mode.None;
	}

	public void SyncMove4Net(float adjustTime, float scaleValue)
	{
		m_mode = Mode.SyncMove4Net;
		m_adjustTime = adjustTime;
		m_scaleValue = scaleValue;
	}

	public void UpdateMove4Sync(ref float availTime)
	{
		if (m_adjustTime > availTime)
		{
			m_adjustTime -= availTime;
			availTime *= m_scaleValue;
		}
		else
		{
			availTime += m_adjustTime * m_scaleValue - m_adjustTime;
			m_mode = Mode.None;
		}
	}

	public void SyncMove4Net(Vector3 netPos, Vector3 netDir, List<Vector3> fMovePath, uint iStartPathCount, ref uint iMovePathCount)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		Vector3 netPosition = m_pOwner.GetNetPosition();
		Vector3 val = fMovePath[(int)(iMovePathCount - iStartPathCount)];
		Vector3 val2 = val - netPos;
		float magnitude = ((Vector3)(ref val2)).magnitude;
		if (1 + iMovePathCount >= fMovePath.Count + iStartPathCount)
		{
			Vector3 val3 = val - netPosition;
			float magnitude2 = ((Vector3)(ref val3)).magnitude;
			SyncMove4Net(magnitude2, magnitude, isLastPos: true);
			return;
		}
		if (magnitude > 0.1f)
		{
			Vector3 val4 = val - netPosition;
			float magnitude3 = ((Vector3)(ref val4)).magnitude;
			if (((magnitude3 < 0.1f) ? 1f : Vector3.Dot(val2 / magnitude, val4 / magnitude3)) > 0.9f)
			{
				SyncMove4Net(magnitude3, magnitude, isLastPos: false);
				return;
			}
		}
		Vector3 val5 = fMovePath[(int)(iMovePathCount - iStartPathCount + 1)];
		Vector3 val6 = val5 - val;
		float magnitude4 = ((Vector3)(ref val6)).magnitude;
		float num;
		if (!(magnitude4 < 0.1f))
		{
			Vector3 val7 = val6 / magnitude4;
			Vector3 val8 = netPosition - val;
			num = Vector3.Dot(val7, ((Vector3)(ref val8)).normalized);
		}
		else
		{
			num = -1f;
		}
		if (num > -0.1f)
		{
			Vector3 val9 = val5 - netPosition;
			float magnitude5 = ((Vector3)(ref val9)).magnitude;
			SyncMove4Net(magnitude5, magnitude4 + magnitude, isLastPos: false);
			iMovePathCount++;
		}
		else
		{
			Vector3 val10 = val - netPosition;
			float magnitude6 = ((Vector3)(ref val10)).magnitude;
			SyncMove4Net(magnitude6, magnitude, isLastPos: false);
		}
	}

	private void SyncMove4Net(float selfDist, float netDist, bool isLastPos)
	{
		float moveSpeed = m_pOwner.GetMoveSpeed();
		float val = (isLastPos ? (netDist / moveSpeed) : float.MaxValue);
		float num = Math.Max(0.3f, Math.Min(1f, val));
		float num2 = (selfDist - netDist) / (num * moveSpeed);
		float scaleValue = Math.Max(0.5f, Math.Min(1.5f, 1f + num2));
		SyncMove4Net(num, scaleValue);
	}

	public void Abort()
	{
		m_mode = Mode.None;
	}
}
