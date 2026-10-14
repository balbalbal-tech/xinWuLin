using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveableController : LocatableController
{
	public enum MoveType
	{
		MT_IN_CONTROL,
		MT_FIGHT_OUT,
		MT_SUCK,
		MT_AURA_OFFSET,
		MT_AURA_OFFSET_BACK
	}

	public MoveType m_eMoveType;

	public bool m_bIsDirUnAltered;

	[HideInInspector]
	public AnimationComponent m_AnimationComponent;

	[HideInInspector]
	public RenderSFXComponent m_RenderSFXComponent;

	private Quaternion m_targetQuaterion;

	private bool m_bSlerpQuaterion;

	public bool m_isSpellwqsg;

	protected bool m_isMoving;

	public bool IsMoving
	{
		get
		{
			return m_isMoving;
		}
		set
		{
			m_isMoving = value;
		}
	}

	protected override void Awake()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		m_targetQuaterion = base.transform.rotation;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		StopAllCoroutines();
	}

	public override void Update()
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		float num = AppGame.Instance.RealDeltaTime();
		base.Update();
		if (m_bSlerpQuaterion)
		{
			if (m_isSpellwqsg)
			{
				float num2 = Quaternion.Angle(base.transform.rotation, m_targetQuaterion);
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, m_targetQuaterion, 76.9f / num2 * num);
				StartCoroutine(WaitSetSpellwqsgFalse(num2 / 76.9f));
			}
			else
			{
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, m_targetQuaterion, 10f * num);
			}
			if (base.transform.rotation == m_targetQuaterion)
			{
				m_isSpellwqsg = false;
				m_bSlerpQuaterion = false;
			}
		}
	}

	private IEnumerator WaitSetSpellwqsgFalse(float time)
	{
		yield return (object)new WaitForSeconds(time);
		m_isSpellwqsg = false;
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		if (m_AnimationComponent == null)
		{
			m_AnimationComponent = MonoSimpleAdapter.New<AnimationComponent>(base.gameObject);
		}
		m_AnimationComponent.ConfigComponent(this);
		if (m_RenderSFXComponent == null)
		{
			m_RenderSFXComponent = new RenderSFXComponent();
		}
		m_RenderSFXComponent.ConfigComponent(this);
	}

	public override void UnLoadAssetBundle()
	{
		if (m_RenderSFXComponent != null)
		{
			m_RenderSFXComponent.UnLoadAssetBundle();
		}
		base.UnLoadAssetBundle();
	}

	public override void OnSceneLoadFinished()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		base.OnSceneLoadFinished();
		SetPosition(base.PositionReal, isNeedCheckPhysics: true);
	}

	public void SetDirection(Quaternion quat, bool isImmi)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (m_bSlerpQuaterion)
		{
			m_bSlerpQuaterion = false;
		}
		m_targetQuaterion = quat;
		base.RotationReal = quat;
	}

	public virtual void SetPosition(Vector3 pos, bool isNeedCheckPhysics)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (isNeedCheckPhysics)
		{
			int num = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("RefractLayer"));
			RaycastHit val = default(RaycastHit);
			if (Physics.Raycast(new Ray(pos + new Vector3(0f, 1f, 0f) * 2.5f, new Vector3(0f, -1f, 0f)), ref val, float.PositiveInfinity, num))
			{
				base.PositionReal = ((RaycastHit)(ref val)).point;
			}
		}
		else
		{
			base.PositionReal = pos;
		}
	}

	public void SetDirection(Vector3 dir, bool isImmi)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		dir.y = 0f;
		if (((Vector3)(ref dir)).magnitude >= 0.01f)
		{
			SetDirection(Quaternion.LookRotation(dir), isImmi);
		}
	}

	public Vector3 Forward()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		return Rotation() * new Vector3(0f, 1f, 0f);
	}

	public Quaternion Rotation()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return m_targetQuaterion;
	}

	public virtual float GetRealSpeed()
	{
		return 3f;
	}

	public virtual void OnFinishedMove(bool isFinished)
	{
		if (m_eMoveType == MoveType.MT_IN_CONTROL)
		{
			bool flag = true;
			Unit unit = GetLocatable<Unit>();
			if (unit != null)
			{
				SpellPrototype pSpellProto = null;
				SpellMgr.Instance.GetSpellPrototype(unit.m_nSpellId, out pSpellProto);
				if (pSpellProto != null && pSpellProto.siInfo.spellFlags.isCastMovable)
				{
					flag = false;
				}
			}
			if (flag & isFinished)
			{
				m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
			}
		}
		m_eMoveType = MoveType.MT_IN_CONTROL;
		IsMoving = false;
	}

	private void MoveByPath(List<Vector3> movePath, float speed)
	{
		IsMoving = true;
	}

	public void MovePath(List<Vector3> movePath, float speed, float remainDest, STATE_ID stateId)
	{
		if (movePath.Count != 0)
		{
			m_eMoveType = MoveType.MT_IN_CONTROL;
			MoveByPath(movePath, speed);
		}
	}

	public void MoveAuraOffsetEnd()
	{
		EndPathMove();
	}

	public void EndPathMove()
	{
		m_eMoveType = MoveType.MT_IN_CONTROL;
		IsMoving = false;
	}

	public void StartKillFlyOut(Vector3 dirVector)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		dirVector.y = 0f;
		Vector3 normalized = ((Vector3)(ref dirVector)).normalized;
		Vector3 positionReal = base.PositionReal;
		Vector3 val = positionReal + normalized * 3f;
		RaycastHit val2 = default(RaycastHit);
		if (Physics.Raycast(positionReal, normalized, ref val2, 3f, SceneProxyManager.GetWallLayerMask()))
		{
			val = ((RaycastHit)(ref val2)).point;
		}
		positionReal = val;
		positionReal.y++;
		if (Physics.Raycast(positionReal, Vector3.down, ref val2, 10f, SceneProxyManager.GetGroundLayerMask()))
		{
			val = ((RaycastHit)(ref val2)).point;
		}
		List<Vector3> movePath = new List<Vector3> { val };
		MoveFightOff(movePath, 10f, 4);
	}

	public void MoveFightOff(List<Vector3> movePath, float speed, int type)
	{
		if (this as PlayerController != null)
		{
			(this as PlayerController).m_MovementComponent.StopFindWay();
		}
		m_eMoveType = MoveType.MT_FIGHT_OUT;
		MoveByPath(movePath, speed);
	}

	public void OutlineRed()
	{
		if (m_RenderSFXComponent != null)
		{
			m_RenderSFXComponent.OutlineRed(0.5f);
		}
	}

	public MoveableController()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_targetQuaterion = Quaternion.identity;
		base._002Ector();
	}
}
