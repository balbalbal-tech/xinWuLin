using System.Collections.Generic;
using UnityEngine;

public class UnitController : MoveableController
{
	private Dictionary<string, GameObject> m_allGOs = new Dictionary<string, GameObject>();

	protected ObjGUID m_targetGuidNew = ObjGUID.ObjGUID_NULL;

	public HealthComponent m_HealthComponent;

	public float FADE_TIME = 3f;

	private bool m_FaceDir;

	private bool m_bInCombat;

	private float m_fDisappearTime;

	private BuffDataList m_pBuffData;

	public HashSet<long> AttackWarningSfxID = new HashSet<long>();

	private GameObject mShadowGo;

	public int m_CurSubSkillid = -1;

	private bool m_IsDisappear;

	public SpellEffectComponent m_spellEffectComponent;

	public Dictionary<string, GameObject> allGOs
	{
		get
		{
			return m_allGOs;
		}
		set
		{
			m_allGOs = value;
		}
	}

	public int CurSubSkillid
	{
		get
		{
			return m_CurSubSkillid;
		}
		set
		{
			m_CurSubSkillid = value;
		}
	}

	public void RemoveAllAttackWarningSfx()
	{
		foreach (long item in AttackWarningSfxID)
		{
			EffectManager.Instance.RemoveEffect(item);
		}
		AttackWarningSfxID.Clear();
	}

	protected override void Awake()
	{
		base.Awake();
		m_pBuffData = new BuffDataList();
		m_pBuffData.Init();
	}

	public override void Update()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		base.Update();
		Unit unit = GetLocatable<Unit>();
		if (!unit.IsAnimMoveNetMoving() && !unit.IsDead())
		{
			if (unit.IsPathMoveMovingOrTurning() && unit.HasMoveOwnership4Frame())
			{
				unit.UpdateTurnAndMove();
			}
		}
		else if (unit.IsAnimMoveMoving())
		{
			unit.UpdateAnimMove();
		}
		if (unit.IsSmoothStopMove4NetMoving())
		{
			unit.UpdateSmoothMove4Stop();
		}
		if (unit.IsAnimMoveMoving() && !unit.IsDead())
		{
			unit.UpdateAnimState(m_AnimationComponent);
		}
		if ((unit.IsPathMoveStateRuning() || unit.IsMoveDirty()) && !unit.IsAnimMoveMoving() && !unit.IsDead())
		{
			unit.UpdateTurnAndMoveState(m_AnimationComponent);
		}
		if (unit.IsMoveDirty())
		{
			base.PositionReal = unit.GetNetPosition4Ground();
			base.DirectionReal = unit.GetNetDirection();
			unit.SetMoveDirty(isMoveDirty: false);
		}
		if (unit.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
		{
			unit.UpdataSitState(m_FramesComponent);
		}
		if (unit.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_CHAOS))
		{
			m_AnimationComponent.EnterState(STATE_ID.Run);
		}
		m_pBuffData.Update(AppGame.Instance.RealDeltaTime());
		unit.UpdataGhost();
		if (unit != Hero.Instance)
		{
			unit.Update(AppGame.Instance.RealDeltaTime());
		}
		if (m_spellEffectComponent != null)
		{
			m_spellEffectComponent.Update();
		}
	}

	public bool IsDisappear()
	{
		return m_IsDisappear;
	}

	public bool IsDead()
	{
		return GetLocatable<Unit>().IsDead();
	}

	public bool IsInCombat()
	{
		return m_bInCombat;
	}

	public virtual void SetInPkCombat(bool inCombat, bool beAttacked)
	{
	}

	public virtual void SetInCombat(bool InCombat)
	{
		if (Hero.Instance.Guid == GetLocatable<Unit>().Guid)
		{
			if (InCombat)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetCommomState(StateName.eEnterCombat));
			}
			else
			{
				PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetCommomState(StateName.eLevelCombat));
			}
		}
		m_bInCombat = InCombat;
		if (!m_bInCombat && AutoAction.Instance.MoveToAction != null && AutoAction.Instance.MoveToAction.MoveType != MoveToAction.MoveToType.MOVE_TO_NONE)
		{
			Hero.Instance.JudgeRideMount();
		}
	}

	public bool IsFaceDir()
	{
		return m_FaceDir;
	}

	public virtual bool CanAttack(LocatableController target)
	{
		return true;
	}

	public virtual void FaceToTarget(GameObject go)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)go == (Object)null))
		{
			Vector3 dir = go.transform.position - base.transform.position;
			SetDirection(dir, isImmi: true);
		}
	}

	public override void ConfigComponent()
	{
		base.ConfigComponent();
		if (m_HealthComponent == null)
		{
			m_HealthComponent = new HealthComponent();
		}
		m_HealthComponent.ConfigureComponent(this);
		if (m_spellEffectComponent == null)
		{
			m_spellEffectComponent = new SpellEffectComponent();
		}
		m_spellEffectComponent.ConfigureComponent(this);
		CreateShadow();
	}

	public virtual void OnAttrDataChanged(uint attrId)
	{
		if (attrId == 13)
		{
			(m_locatable as Unit).RestAbnormalState();
		}
	}

	public void CreateShadow()
	{
		if ((Object)(object)mShadowGo == (Object)null && !IsDead())
		{
			AddressableManager.Instance.Instantiate("sfx_ty1007", base.gameObject, delegate(GameObject obj)
			{
				mShadowGo = obj;
				if (GetLocatable<Unit>() is Player { MountID: not 0 })
				{
					ResetShadowSize(1.2f);
				}
				else
				{
					ResetShadowSize(0.85f);
				}
			});
		}
		else if (!IsDead())
		{
			if (GetLocatable<Unit>() is Player { MountID: not 0 })
			{
				ResetShadowSize(1.2f);
			}
			else
			{
				ResetShadowSize(0.85f);
			}
		}
	}

	public void ResetShadowSize(float scale)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)mShadowGo != (Object)null)
		{
			mShadowGo.transform.localScale = Vector3.one * scale;
		}
	}

	public override void PostInit()
	{
		GetLocatable<Unit>().PlayAllSpellBuffs();
	}

	public virtual void OnCastingSpellStageChanged(uint spellID, SpellStageType stage)
	{
	}

	public virtual void OnCastingSpellStageStop(uint spellID)
	{
	}

	public override float GetRealSpeed()
	{
		return GetLocatable<Unit>().GetF32Value(9u);
	}

	public void RemoveSpellEffect()
	{
		m_spellEffectComponent.ClearSpellEffect();
	}

	public void SetSpellBuffEffect(uint key, BuffDataInfo buffData)
	{
		m_spellEffectComponent.SetSpellBuffEffect(key, buffData);
	}

	public virtual bool IsCastingSpell(bool isIncludeChant = true)
	{
		return (m_locatable as Unit).m_isCastSpell;
	}

	public bool IsSpellCanMove()
	{
		SpellMgr.Instance.GetSpellPrototype(GetLocatable<Unit>().m_nSpellId, out var pSpellProto);
		if (pSpellProto != null)
		{
			if (!pSpellProto.siInfo.spellFlags.isCastMovable)
			{
				return pSpellProto.siInfo.spellFlags.isCanCancel;
			}
			return true;
		}
		return false;
	}

	public virtual void ChangeModel(uint modle)
	{
		m_eLoadMeshStep = LoadMeshStep.Check_Load;
		LoadResPathId(modle);
	}
}
