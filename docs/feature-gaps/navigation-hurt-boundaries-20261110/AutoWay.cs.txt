using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AutoWay
{
	private readonly NavMeshPath m_NavPath;

	private float m_syncMoveSurplusMS;

	public bool auwoFindWay;

	private bool m_isOpenFollow;

	public ObjGUID m_tageObjuid;

	private float numTime;

	public static AutoWay Instance { get; } = new AutoWay();

	public bool RunAutoFindWay(Vector3 tgtPos, float keepDist)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		if (Hero.Instance.IsDead())
		{
			return false;
		}
		if (!Hero.Instance.CanSyncPosition2Server())
		{
			return false;
		}
		if (Hero.Instance.Controller.bBiyueSpellMove)
		{
			return false;
		}
		if (!NavMesh.CalculatePath(Hero.Instance.Controller.PositionReal, tgtPos, Hero.Instance.NavAreaMask, m_NavPath))
		{
			return false;
		}
		Hero.Instance.Controller.m_MovementComponent.ClearStatus();
		Hero.Instance.RelocateNetTransform(Hero.Instance.Controller.PositionReal, Hero.Instance.Controller.DirectionReal);
		Hero.Instance.GetPathMoveComponent().StartMoveFromNavPath4Hero(m_NavPath.corners, tgtPos, keepDist);
		GameSession.Instance.SendHeroMovePathStart();
		return true;
	}

	public static void OnPathMoveFinished(bool isFinished)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (isFinished)
		{
			Hero.Instance.Controller.PositionReal = Hero.Instance.GetNetPosition();
		}
	}

	public static void OnAutoWayPartMove(Vector3 pos, Vector3 dir, float costTime)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MoveProver.Instance.AppendPathFrag(pos, dir, costTime);
	}

	public static bool TraverseOffMeshLink(Vector3 startPos, Vector3 endPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		NavMeshHit val = default(NavMeshHit);
		if (!NavMesh.SamplePosition(startPos, ref val, 1f, -1))
		{
			return false;
		}
		NavMeshHit val2 = default(NavMeshHit);
		if (Utils.BIT_ISSET((ulong)((NavMeshHit)(ref val)).mask, 17))
		{
			if (!NavMesh.SamplePosition(endPos, ref val, 1f, -1) || !Utils.BIT_ISSET((ulong)((NavMeshHit)(ref val)).mask, 17))
			{
				return false;
			}
			if (!NavMesh.Raycast(startPos, endPos, ref val2, Hero.Instance.NavAreaMask))
			{
				return false;
			}
			Hero.Instance.Controller.StartCoroutine(UseQingGongTraverseOffMeshLink(endPos));
			return true;
		}
		if (Utils.BIT_ISSET((ulong)((NavMeshHit)(ref val)).mask, 18))
		{
			if (!NavMesh.SamplePosition(endPos, ref val, 1f, -1) || !Utils.BIT_ISSET((ulong)((NavMeshHit)(ref val)).mask, 18))
			{
				return false;
			}
			if (!NavMesh.Raycast(startPos, endPos, ref val2, Hero.Instance.NavAreaMask))
			{
				return false;
			}
			Instance.PauseAutoWay4Control(isKeepServerMoving: true);
			return true;
		}
		return false;
	}

	public static IEnumerator UseQingGongTraverseOffMeshLink(Vector3 tgtPos)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		yield return WaitFunc.waitForEndFrame;
		SpellPrototype spellPrototype = SpellMgr.Instance.GetSpellPrototype(4100u);
		uint num = Hero.Instance.Controller.CastSpell(spellPrototype, -1, null, tgtPos);
		if (num == 0)
		{
			Instance.StopAutoWay4Control();
			yield break;
		}
		Instance.SuspendAutoWay4Control();
		Hero.Instance.Controller.AddSpellCastStoped4SpellSN(delegate(bool isCanceled, SpellInterruptBy _)
		{
			if (isCanceled)
			{
				Instance.StopAutoWay4Control();
			}
			Instance.AwakeAutoWay4Control();
		}, num);
	}

	public bool AdjustAutoWay4OnHeroPushToWorld()
	{
		if (!Hero.Instance.GetPathMoveComponent().IsMoving())
		{
			return false;
		}
		if (Hero.Instance.GetPathMoveComponent().JumpToNextSubPathPosition())
		{
			GameSession.Instance.SendHeroMovePathStart();
			return true;
		}
		StopAutoWay4Control();
		return false;
	}

	public void StopAutoWay4Control()
	{
		Hero.Instance.GetPathMoveComponent().StopMove4Control();
	}

	public void PauseAutoWay4Control(bool isKeepServerMoving)
	{
		if (Hero.Instance.GetPathMoveComponent().PauseMove4Control())
		{
			GameSession.Instance.SendHeroMovePathStop(isKeepServerMoving);
		}
	}

	public void ResumeAutoWay4Control()
	{
		if (Hero.Instance.GetPathMoveComponent().ResumeMove4Control())
		{
			GameSession.Instance.SendHeroMovePathStart();
		}
	}

	public void SuspendAutoWay4Control()
	{
		if (Hero.Instance.GetPathMoveComponent().SuspendMove4Control())
		{
			GameSession.Instance.SendHeroMovePathStop(isKeepServerMoving: false);
		}
	}

	public void AwakeAutoWay4Control()
	{
		if (Hero.Instance.GetPathMoveComponent().AwakeMove4Control())
		{
			GameSession.Instance.SendHeroMovePathStart();
		}
	}

	public void SyncMove4AutoWay()
	{
		if (Hero.Instance.GetPathMoveComponent().IsMoving())
		{
			float num = AppGame.Instance.RealDeltaTime();
			if ((m_syncMoveSurplusMS += num) > 0.1f)
			{
				m_syncMoveSurplusMS = 0f;
				GameSession.Instance.SendHeroMovePathSync();
			}
		}
	}

	public bool IsAutoWay()
	{
		return Hero.Instance.GetPathMoveComponent().IsMoving();
	}

	private bool WhetherCanFollow(ObjGUID objGuid)
	{
		if (objGuid == ObjGUID.ObjGUID_NULL)
		{
			return false;
		}
		if (TeamMgr.Instance.m_heroTeam == null)
		{
			return false;
		}
		if (TeamMgr.Instance.m_heroTeam.GetTeamMeberInfo(objGuid) == null)
		{
			return false;
		}
		if (objGuid == Hero.Instance.Guid)
		{
			return false;
		}
		return true;
	}

	public bool IsOpenFollow(ObjGUID objGuid)
	{
		if (!WhetherCanFollow(objGuid))
		{
			Hero.Instance.IsFollowTeamMember = false;
			return false;
		}
		m_tageObjuid = objGuid;
		Hero.Instance.IsFollowTeamMember = true;
		return true;
	}

	public void UpdateFollowAutoWay()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		if (Hero.Instance.IsFollowTeamMember)
		{
			if (!WhetherCanFollow(m_tageObjuid))
			{
				m_tageObjuid = ObjGUID.ObjGUID_NULL;
				m_isOpenFollow = false;
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.FOLLOW_NOT_FIND);
				numTime = 0f;
				StopAutoWay4Control();
			}
			else if (numTime < 0.3f)
			{
				numTime += Time.deltaTime;
			}
			else
			{
				numTime = 0f;
				TeamMember teamMeberInfo = TeamMgr.Instance.m_heroTeam.GetTeamMeberInfo(m_tageObjuid);
				AutoPath.Instance.RunMoveToPosition(teamMeberInfo.m_instGuid, teamMeberInfo.m_lastPos);
			}
		}
	}

	public void StopFollowAutoWay()
	{
		if (Hero.Instance.IsFollowTeamMember)
		{
			m_tageObjuid = ObjGUID.ObjGUID_NULL;
			Hero.Instance.IsFollowTeamMember = false;
			numTime = 0f;
			StopAutoWay4Control();
		}
	}

	public AutoWay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		m_NavPath = new NavMeshPath();
		base._002Ector();
	}
}
