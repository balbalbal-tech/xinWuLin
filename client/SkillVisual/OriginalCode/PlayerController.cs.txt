using System;
using System.Collections;
using System.Collections.Generic;
using CodeHotfix;
using CodeShare;
using UnityEngine;

public class PlayerController : UnitController
{
	public enum ETeleportState
	{
		Teleport_None,
		Teleport_Request,
		Teleport_Start
	}

	protected enum Click_Action
	{
		C_None,
		C_OnRoad,
		C_AutoNPC,
		C_Controll
	}

	protected Hero m_hero;

	public int nShapeShiftId;

	public int nPendingShapeShiftId;

	protected ETeleportState m_teleportState;

	public bool m_bIsRuning;

	public SpellSync m_SpellSync;

	public long m_lastHp;

	public long m_lastMp;

	protected const float CONTROL_INTERUPT_TIME = 1f;

	protected const float STOP_AUTO_COMBAT_CIRCLE_DISTANCE = 64f;

	protected const float BACK_AUTO_COMBAT_POS_DISTANCE = 10f;

	public MovementComponent m_MovementComponent;

	public RemotePlayerComponent m_RemotePlayerComponent;

	public FashionComponet m_FashionComponet;

	public TutorialComponent m_TutorialComponent;

	public InteractiveComponent m_InteractiveComponent;

	protected Quaternion screenMovementSpace;

	protected Vector3 screenMovementForward;

	protected Vector3 screenMovementRight;

	public bool m_bPreventMove;

	public bool m_bPreventDir;

	protected float m_PressTime;

	protected Vector3 m_PressPosition;

	public bool m_bWaitPrase;

	protected float waitPraseTime;

	protected ObjGUID waitPraseTargetGuid;

	protected Vector3 waitPrase;

	public float m_TheUpdateInterval;

	private uint m_ComboSpellId;

	public bool m_bAttack2Die;

	public uint m_attack2DieNextSpellID;

	private bool m_CanCastSpellInAutoCombat;

	public uint m_ReadySpellId;

	private bool m_bSelectTarget;

	private long m_SfxSelectTarget;

	private long m_SfxSelectTarget2;

	private float m_ReadyTime;

	protected int m_lastLevel;

	protected bool m_bAutoCombat;

	[HideInInspector]
	public bool m_bUseSpellTeleport;

	protected Vector3 m_AutoCombatCircleCenter;

	protected Vector3 m_AutoCombatPos;

	protected GameObject m_defaultWeapon;

	protected GameObject m_Weapon;

	protected long m_WeaponEffectHandle;

	protected long m_TlaismanEffectHandle;

	protected long m_SpellHintRangeHandle;

	protected long m_EffectSpellDirHintHandle;

	protected long m_EffectSpellPosHintHandle;

	public uint m_SpellHintType;

	public float m_SpellHintRange;

	public Vector3 m_SpellHintPos;

	public Quaternion m_SpellHintQuaternion;

	public float m_SpellHintPercent;

	public Vector3 m_SpellHintDir;

	private GameObject prototGo;

	private GameObject prototGoOld;

	protected bool m_BackToStartPos;

	protected bool m_isInCamTrigger;

	private float m_lastClearTime;

	protected GameObject m_ChoosedRingObj;

	protected ObjGUID m_ChoosedTargetId;

	protected bool m_bIsPressedCastSpellToChoosedTarget;

	protected uint m_nPressedCastSpellId;

	public Vector3 m_SpellDir;

	public float m_fSpellOffset;

	protected bool PlayerIsCastingSpell;

	public GameObject LevelUpSFX;

	private bool m_ClickOnRoadEnable;

	public bool m_bIsInFashionViewState;

	public ObjGUID m_MedicineDisasterBossGuid;

	private float m_waterHeight;

	private bool m_isSwimming;

	public bool IsShowingSpellHint;

	private LocatableController oldLocatableController;

	private Action m_loadChooedSfxCb;

	private bool mShapeshift;

	private QuestObjInst m_AutoCombatTargetCreature;

	protected float UpdateTeamControlTimer;

	private uint m_playedMusicMAPID;

	private float m_ReFindTargetTime;

	private float m_lastUpdateMusicChangeTimer;

	public bool InManulControll;

	public float checktime;

	public TouchInput m_TouchInput;

	protected readonly int movethreshold;

	protected readonly float mouseDownPlayerController;

	protected Vector3 m_movementDirection;

	protected Vector3 m_JoyStickDir;

	protected Ray ray;

	public LocatableController m_curLocatableController;

	protected Vector3 movementDestPos;

	protected Click_Action _clickAction;

	private static float STATIC_CANNOT_MOVE_HINT_TIME = 0.5f;

	private float _CannotMoveHintTime;

	private float m_lastRotateHintTime;

	private static GameObject mClickSfx = null;

	private int judgeMount;

	private bool mIsInvisibleState;

	public Player player => GetLocatable<Player>();

	public Hero MyHero
	{
		get
		{
			return m_hero;
		}
		set
		{
			m_hero = value;
			m_SpellSync.MyHero = value;
		}
	}

	public ETeleportState TeleportState
	{
		get
		{
			return m_teleportState;
		}
		set
		{
			m_teleportState = value;
			if (m_teleportState == ETeleportState.Teleport_None)
			{
				CancelInvoke("TeleportCheck");
			}
			else
			{
				Invoke("TeleportCheck", 3f);
			}
		}
	}

	public bool IsInWater => m_waterHeight != float.PositiveInfinity;

	public bool IsSwimming
	{
		get
		{
			return m_isSwimming;
		}
		set
		{
			if (m_isSwimming != value && m_AnimationComponent != null)
			{
				m_AnimationComponent.m_bIsSwimming = value;
				if (value)
				{
					m_MovementComponent.OnEnterWater();
					if (m_AnimationComponent.GetCurState() == STATE_ID.Run)
					{
						m_AnimationComponent.EnterState(STATE_ID.Run);
					}
					else
					{
						m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
					}
				}
			}
			m_isSwimming = value;
		}
	}

	public RemotePlayerComponent RemotePlayer => m_RemotePlayerComponent;

	protected ObjGUID TargetGuidNew
	{
		get
		{
			return m_targetGuidNew;
		}
		set
		{
			if (m_targetGuidNew != value)
			{
				m_targetGuidNew = value;
			}
		}
	}

	public ObjGUID ChooseTargetId => m_ChoosedTargetId;

	public bool IsShapeshift
	{
		get
		{
			return mShapeshift;
		}
		set
		{
			mShapeshift = value;
		}
	}

	public bool IsPauseAutoCombat { get; set; }

	public bool IsInAutoCombat
	{
		get
		{
			if (!IsInAutoCombatWithPos)
			{
				return IsInAutoCombatWithTarget;
			}
			return true;
		}
	}

	public bool IsInAutoCombatWithPos => AppGame.Instance.IsAutoControl;

	public bool IsInAutoCombatWithTarget => m_AutoCombatTargetCreature != null;

	public bool IsChangePos { get; set; }

	public bool IsShapeShift()
	{
		return player.m_modelId != 0;
	}

	private void TeleportCheck()
	{
		m_teleportState = ETeleportState.Teleport_None;
	}

	public void EnterWater(float waterHeight)
	{
		m_waterHeight = waterHeight;
	}

	public void LeaveWater()
	{
		m_waterHeight = float.PositiveInfinity;
		IsSwimming = false;
	}

	public float GetWaterHeight()
	{
		return m_waterHeight;
	}

	public void BreakPressedCastSpellToChoosedTarget()
	{
		m_bIsPressedCastSpellToChoosedTarget = false;
		m_nPressedCastSpellId = 0u;
		m_bAttack2Die = false;
	}

	public ObjGUID GetTargetNew()
	{
		return TargetGuidNew;
	}

	public ObjGUID GetChoosedTargetId()
	{
		return m_ChoosedTargetId;
	}

	public void ResetTargetNew()
	{
		if (Hero.Instance != null && !(Hero.Instance.Controller == null))
		{
			Hero.Instance.Controller.ShowChoosedEffect(null, display: false, force: true);
			TargetGuidNew = ObjGUID.ObjGUID_NULL;
			m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
			m_bAttack2Die = false;
		}
	}

	protected override void Awake()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		base.Awake();
		m_ClickOnRoadEnable = true;
		base.gameObject.layer = LayerMask.NameToLayer("PlayerLayer");
		m_SpellSync = new SpellSync();
		m_SpellSync.m_PlayerController = this;
		m_isInCamTrigger = false;
		m_AutoCombatCircleCenter = new Vector3(1000000f, 1000000f, 1000000f);
		if (MyHero == Hero.Instance)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.OnMPEvent = (MPEventManager.OnEventHandler)Delegate.Combine(instance.OnMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		}
	}

	public override void OnCastingSpellStageChanged(uint spellID, SpellStageType stage)
	{
		base.OnCastingSpellStageChanged(spellID, stage);
	}

	public override void OnCastingSpellStageStop(uint spellID)
	{
		base.OnCastingSpellStageStop(spellID);
	}

	public void SetTeamTarget(ObjGUID guid)
	{
		if (MyHero.IsFollowLeader && !(m_ChoosedTargetId == guid))
		{
			LocatableController locatableController = AppGame.Instance.GetLocatableController(guid);
			if (locatableController != null)
			{
				m_ChoosedTargetId = guid;
				ShowChoosedEffect(locatableController, display: true, force: true);
			}
			else
			{
				ShowChoosedEffect(null, display: false, force: true);
			}
		}
	}

	public void HideSpellHintEffect()
	{
		EffectManager.Instance.RemoveEffect(m_EffectSpellPosHintHandle);
		EffectManager.Instance.RemoveEffect(m_EffectSpellDirHintHandle);
		EffectManager.Instance.RemoveEffect(m_SpellHintRangeHandle);
		m_EffectSpellPosHintHandle = -1L;
		m_EffectSpellDirHintHandle = -1L;
		m_SpellHintRangeHandle = -1L;
		IsShowingSpellHint = false;
	}

	protected void UpdateSpellRangeEffect()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (m_EffectSpellDirHintHandle != -1)
		{
			EffectManager.Instance.SetRotation(m_EffectSpellDirHintHandle, m_SpellHintQuaternion);
			EffectManager.Instance.SetPosition(m_EffectSpellDirHintHandle, base.transform.position);
		}
		if (m_EffectSpellPosHintHandle != -1)
		{
			EffectManager.Instance.SetPosition(m_EffectSpellPosHintHandle, m_SpellHintPos);
		}
		if (m_SpellHintRangeHandle != -1)
		{
			EffectManager.Instance.SetPosition(m_SpellHintRangeHandle, base.transform.position);
		}
	}

	public void UpdateSpellHintOnPlayerMove()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		m_SpellHintPos = m_SpellHintRange * m_SpellHintPercent * m_SpellHintDir + base.transform.position;
	}

	public void ChackChoosedTarget(ObjGUID guid, bool clean = false)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (oldLocatableController != null)
		{
			if (clean || GetDistance(oldLocatableController.PositionReal) > AutoState.Instance.autoCurDistance || oldLocatableController.Guid == guid)
			{
				ShowChoosedEffect(oldLocatableController, display: false, force: true);
			}
			else
			{
				AutoState.Instance.SetAutoCombatTarget(oldLocatableController.Guid);
			}
		}
	}

	public void RealShowChoosedEffect(LocatableController parent, bool display, bool force)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_ChoosedRingObj == (Object)null)
		{
			AddressableManager.Instance.Instantiate("sfx_ty1003", base.gameObject, delegate(GameObject obj)
			{
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				m_ChoosedRingObj = obj;
				AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
				if (display && parent != null)
				{
					m_ChoosedRingObj.transform.parent = parent.transform;
					m_ChoosedRingObj.transform.localPosition = Vector3.zero;
					m_ChoosedRingObj.transform.localRotation = Quaternion.identity;
					AppGame.SetActiveSafe(m_ChoosedRingObj, value: true);
					if (parent is UnitController)
					{
						bool flag2 = CheckUnitCanAttack(parent as UnitController);
						if ((parent.m_locatable.Guid == m_ChoosedTargetId) & flag2)
						{
							m_MovementComponent.StopFindWay();
							m_bAttack2Die = true;
							TargetGuidNew = m_ChoosedTargetId;
						}
						else
						{
							m_ChoosedTargetId = parent.m_locatable.Guid;
							if (TargetGuidNew != m_ChoosedTargetId)
							{
								TargetGuidNew = ObjGUID.ObjGUID_NULL;
							}
						}
						if (parent is CreatureController)
						{
							Creature creature3 = parent.GetLocatable<Creature>();
							if (creature3.IsDead())
							{
								AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
							}
							if (!creature3.IsNeutral())
							{
								if (oldLocatableController != null && oldLocatableController != parent)
								{
									Creature creature4 = oldLocatableController.GetLocatable<Creature>();
									if (creature4 != null && !creature4.GetProto().charFlags.isShowUIAlways)
									{
										UnitIcon2DManager.Instance.RemoveUnitIcon(oldLocatableController);
									}
								}
								oldLocatableController = parent;
								_ = creature3.m_templateId;
								UnitIcon2DManager.Instance.ShowUnitIconByOp(parent, 30f);
							}
						}
						AutoState.Instance.SetAutoCombatTarget(parent.Guid);
						if (SecondHeadForm.Instance != null)
						{
							SecondHeadForm.Instance.SetInteractiveGO(parent);
						}
					}
					else if (parent.Guid.TID == 4)
					{
						AutoState.Instance.SetAutoCombatTarget(parent.Guid);
					}
				}
				else if (force || (parent != null && (Object)(object)parent.transform == (Object)(object)m_ChoosedRingObj.transform.parent))
				{
					m_ChoosedRingObj.transform.parent = base.transform;
					AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
					if ((parent is CreatureController) | force)
					{
						if (SecondHeadForm.Instance != null && parent == SecondHeadForm.Instance.GetLocatableController())
						{
							SecondHeadForm.Instance.SetInteractiveGO(null);
						}
						m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
						TargetGuidNew = ObjGUID.ObjGUID_NULL;
						m_bIsPressedCastSpellToChoosedTarget = false;
						m_nPressedCastSpellId = 0u;
						AutoState.Instance.SetAutoCombatTarget(ObjGUID.ObjGUID_NULL);
						oldLocatableController = null;
					}
				}
			});
		}
		else if (display && parent != null)
		{
			m_ChoosedRingObj.transform.parent = parent.transform;
			m_ChoosedRingObj.transform.localPosition = Vector3.zero;
			m_ChoosedRingObj.transform.localRotation = Quaternion.identity;
			AppGame.SetActiveSafe(m_ChoosedRingObj, value: true);
			if (parent is UnitController)
			{
				bool flag = CheckUnitCanAttack(parent as UnitController);
				if ((parent.m_locatable.Guid == m_ChoosedTargetId) & flag)
				{
					m_MovementComponent.StopFindWay();
					m_bAttack2Die = true;
					TargetGuidNew = m_ChoosedTargetId;
				}
				else
				{
					m_ChoosedTargetId = parent.m_locatable.Guid;
					if (TargetGuidNew != m_ChoosedTargetId)
					{
						TargetGuidNew = ObjGUID.ObjGUID_NULL;
					}
				}
				if (parent is CreatureController)
				{
					Creature creature = parent.GetLocatable<Creature>();
					if (creature.IsDead())
					{
						AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
					}
					if (!creature.IsNeutral())
					{
						if (oldLocatableController != null && oldLocatableController != parent)
						{
							Creature creature2 = oldLocatableController.GetLocatable<Creature>();
							if (creature2 != null && !creature2.GetProto().charFlags.isShowUIAlways)
							{
								UnitIcon2DManager.Instance.RemoveUnitIcon(oldLocatableController);
							}
						}
						oldLocatableController = parent;
						_ = creature.m_templateId;
						UnitIcon2DManager.Instance.ShowUnitIconByOp(parent, 30f);
					}
				}
				AutoState.Instance.SetAutoCombatTarget(parent.Guid);
				if (SecondHeadForm.Instance != null)
				{
					SecondHeadForm.Instance.SetInteractiveGO(parent);
				}
			}
			else if (parent.Guid.TID == 4)
			{
				AutoState.Instance.SetAutoCombatTarget(parent.Guid);
			}
		}
		else
		{
			if (!force && (!(parent != null) || !((Object)(object)parent.transform == (Object)(object)m_ChoosedRingObj.transform.parent)))
			{
				return;
			}
			m_ChoosedRingObj.transform.parent = base.transform;
			AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
			if ((parent is CreatureController) | force)
			{
				if (SecondHeadForm.Instance != null && parent == SecondHeadForm.Instance.GetLocatableController())
				{
					SecondHeadForm.Instance.SetInteractiveGO(null);
				}
				m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
				TargetGuidNew = ObjGUID.ObjGUID_NULL;
				m_bIsPressedCastSpellToChoosedTarget = false;
				m_nPressedCastSpellId = 0u;
				AutoState.Instance.SetAutoCombatTarget(ObjGUID.ObjGUID_NULL);
				oldLocatableController = null;
			}
		}
	}

	public void ShowChoosedEffect(LocatableController parent, bool display, bool force)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		if (m_loadChooedSfxCb != null)
		{
			m_loadChooedSfxCb = delegate
			{
				ShowChoosedEffect(parent, display, force);
			};
		}
		else if ((Object)(object)m_ChoosedRingObj == (Object)null)
		{
			m_loadChooedSfxCb = delegate
			{
				ShowChoosedEffect(parent, display, force);
			};
			AddressableManager.Instance.Instantiate("sfx_ty1003", base.gameObject, delegate(GameObject obj)
			{
				m_ChoosedRingObj = obj;
				AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
				m_loadChooedSfxCb?.Invoke();
				m_loadChooedSfxCb = null;
			});
		}
		else if (display && parent != null)
		{
			m_ChoosedRingObj.transform.parent = parent.transform;
			m_ChoosedRingObj.transform.localPosition = Vector3.zero;
			m_ChoosedRingObj.transform.localRotation = Quaternion.identity;
			AppGame.SetActiveSafe(m_ChoosedRingObj, value: true);
			if (parent is UnitController)
			{
				bool flag = CheckUnitCanAttack(parent as UnitController);
				if ((parent.m_locatable.Guid == m_ChoosedTargetId) & flag)
				{
					m_MovementComponent.StopFindWay();
					m_bAttack2Die = true;
					TargetGuidNew = m_ChoosedTargetId;
				}
				else
				{
					m_ChoosedTargetId = parent.m_locatable.Guid;
					if (TargetGuidNew != m_ChoosedTargetId)
					{
						TargetGuidNew = ObjGUID.ObjGUID_NULL;
					}
				}
				if (parent is CreatureController)
				{
					Creature creature = parent.GetLocatable<Creature>();
					if (creature.IsDead())
					{
						AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
					}
					if (!creature.IsNeutral())
					{
						if (oldLocatableController != null && oldLocatableController != parent)
						{
							Creature creature2 = oldLocatableController.GetLocatable<Creature>();
							if (creature2 != null && !creature2.GetProto().charFlags.isShowUIAlways)
							{
								UnitIcon2DManager.Instance.RemoveUnitIcon(oldLocatableController);
							}
						}
						oldLocatableController = parent;
						_ = creature.m_templateId;
						UnitIcon2DManager.Instance.ShowUnitIconByOp(parent, 30f);
					}
				}
				AutoState.Instance.SetAutoCombatTarget(parent.Guid);
				if (SecondHeadForm.Instance != null && parent.Guid != Hero.Instance.Guid)
				{
					SecondHeadForm.Instance.SetInteractiveGO(parent);
				}
			}
			else if (parent.Guid.TID == 4)
			{
				AutoState.Instance.SetAutoCombatTarget(parent.Guid);
			}
		}
		else
		{
			if (!force && (!(parent != null) || !((Object)(object)parent.transform == (Object)(object)m_ChoosedRingObj.transform.parent)))
			{
				return;
			}
			m_ChoosedRingObj.transform.parent = base.transform;
			AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
			if ((parent is CreatureController) | force)
			{
				if (SecondHeadForm.Instance != null && parent == SecondHeadForm.Instance.GetLocatableController())
				{
					SecondHeadForm.Instance.SetInteractiveGO(null);
				}
				m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
				TargetGuidNew = ObjGUID.ObjGUID_NULL;
				m_bIsPressedCastSpellToChoosedTarget = false;
				m_nPressedCastSpellId = 0u;
				AutoState.Instance.SetAutoCombatTarget(ObjGUID.ObjGUID_NULL);
				oldLocatableController = null;
			}
		}
	}

	public void ResetChoosedRingSize(LocatableController locatableController)
	{
		if (locatableController.Guid == m_ChoosedTargetId && (Object)(object)m_ChoosedRingObj != (Object)null)
		{
			m_ChoosedRingObj.GetComponent<ChoosedRingSFX>().Resize();
		}
	}

	public override void OnSceneLoadFinished()
	{
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		base.OnSceneLoadFinished();
		if (MyHero != null && !(MyHero.Guid != Hero.Instance.Guid))
		{
			if (!IsSwimming && (GameState.Instance.MapInfo.type == 1 || GameState.Instance.MapInfo.type == 4 || GameState.Instance.MapInfo.type == 5) && (bool)Hero.Instance.Controller)
			{
				Hero.Instance.Controller.RideMountInClient();
			}
			if (GameState.Instance.MapInfo != null && (GameState.Instance.MapInfo.type == 3 || GameState.Instance.MapInfo.type == 6 || GameState.Instance.MapInfo.type == 8 || GameState.Instance.MapInfo.type == 9))
			{
				AppGame.Instance.IsAutoControl = false;
			}
			if (AppGame.Instance.IsAutoControl)
			{
				AutoState.Instance.StartAutoCombat(0u, 0u, isneedevent: true, isneedsetpos: true);
			}
			else
			{
				AutoState.Instance.StopAutoCombat();
			}
			if (IsInAutoCombatWithPos && GameState.Instance.MapInfo != null && !XMapInfo.IsInstance(GameState.Instance.MapInfo))
			{
				PauseAutoCombat(float.MaxValue);
			}
			if (XMapInfo.IsInstance(GameState.Instance.MapInfo))
			{
				ResumeAutoCombat();
			}
			m_AutoCombatPos = base.transform.position;
		}
	}

	public bool IsInTuto(uint TutorialId)
	{
		if (MyHero.m_TutorialPrototype != null)
		{
			return MyHero.m_TutorialPrototype.id == TutorialId;
		}
		return false;
	}

	public void ResetAppearce(bool isSpecialEquip = false, bool shapeShift = false)
	{
		ReloadPrototype();
	}

	public void RideMountInClient()
	{
		if (!IsDead() && !IsInWater && (GameState.Instance.MapInfo == null || GameState.Instance.MapInfo.type != 2))
		{
			CameraController.Instance?.OnRideMountChange(bRiding: false);
		}
	}

	public void ReloadPrototype()
	{
		if (GetLocatable<Unit>().GetProto().charRace != 0)
		{
			if (pSpriteRendererComponent != null && pSpriteRendererComponent.mModleLoader != null)
			{
				pSpriteRendererComponent.mModleLoader.DestroyRefHolder();
			}
			(pSpriteRendererComponent as SpriteRendererPlayer).SetCharRaceType(CharRaceType.Neutral);
			return;
		}
		if (player.m_modelId == 0 && (Object)(object)prototGoOld != (Object)null)
		{
			Object.Destroy((Object)(object)prototGoOld);
		}
		if (player.m_modelId != 0)
		{
			m_FashionComponet.SetModlePart(ModleParts.Mount, 0u);
			m_FashionComponet.LoadModleParts();
			if ((Object)(object)prototGo != (Object)null)
			{
				prototGo.SetActive(false);
			}
			ResourceModel entry = DBMgr.Instance.tblResourceModel.GetEntry(player.m_modelId);
			AddressableManager.Instance.Instantiate(entry.strFile, m_MeshObject, delegate(GameObject go)
			{
				if ((Object)(object)prototGoOld != (Object)null)
				{
					Object.DestroyImmediate((Object)(object)prototGoOld);
				}
				prototGoOld = null;
				m_AnimationComponent.CleanClipNameList();
				LoadComplete((Object)(object)go, null);
				prototGoOld = prototGo;
			});
			return;
		}
		Item equipment = player.GetEquipment(ItemEquipAttachType.HelmPendant_Fashion);
		if (equipment == null)
		{
			equipment = player.GetEquipment(ItemEquipAttachType.Helm);
		}
		if (equipment != null)
		{
			m_FashionComponet.SetModlePart(ModleParts.Hair, equipment.GetItemModelID());
		}
		else
		{
			m_FashionComponet.SetModlePart(ModleParts.Hair, player.RoleCreateData.modHr[1]);
			m_FashionComponet.SetModlePart(ModleParts.Face, player.RoleCreateData.modHd[1]);
		}
		Item equipment2 = player.GetEquipment(ItemEquipAttachType.ArmorPendant_Fashion);
		if (equipment2 == null)
		{
			equipment2 = player.GetEquipment(ItemEquipAttachType.Armor);
		}
		if (equipment2 != null)
		{
			m_FashionComponet.SetModlePart(ModleParts.Upper_Body, equipment2.GetItemModelID());
		}
		else
		{
			m_FashionComponet.SetModlePart(ModleParts.Upper_Body, player.RoleCreateData.modBd[1]);
		}
		Item equipment3 = player.GetEquipment(ItemEquipAttachType.TrousersPendant_Fashion);
		if (equipment3 == null)
		{
			equipment3 = player.GetEquipment(ItemEquipAttachType.Trousers);
		}
		if (equipment3 != null)
		{
			m_FashionComponet.SetModlePart(ModleParts.Lower_Body, equipment3.GetItemModelID());
		}
		else
		{
			m_FashionComponet.SetModlePart(ModleParts.Lower_Body, player.RoleCreateData.modLe[1]);
		}
		Item weapon = GetWeapon();
		uint loadID = 0u;
		uint loadID2 = 0u;
		if (weapon != null)
		{
			ItemEquipPrototype equipProto = weapon.GetEquipProto();
			if (equipProto.handType == 1)
			{
				loadID2 = weapon.GetItemModelID();
			}
			else if (equipProto.handType == 2)
			{
				loadID = weapon.GetItemModelID();
			}
			else if (equipProto.handType == 3)
			{
				loadID2 = (loadID = weapon.GetItemModelID());
			}
		}
		m_FashionComponet.SetModlePart(ModleParts.NeedMerge, loadID);
		m_FashionComponet.SetModlePart(ModleParts.Lweapon, loadID2);
		Item equipment4 = player.GetEquipment(ItemEquipAttachType.HelmPendant);
		m_FashionComponet.SetModlePart(ModleParts.HelmPendant, equipment4?.GetItemModelID() ?? 0);
		equipment4 = player.GetEquipment(ItemEquipAttachType.ArmorPendant);
		m_FashionComponet.SetModlePart(ModleParts.ArmorPendant, equipment4?.GetItemModelID() ?? 0);
		uint loadID3 = player.GetEquipment(ItemEquipAttachType.TrousersPendant)?.GetItemModelID() ?? 0;
		m_FashionComponet.SetModlePart(ModleParts.RTrousersPendant, loadID3);
		m_FashionComponet.SetModlePart(ModleParts.LTrousersPendant, loadID3);
		judgeMount = player.MountID;
		if (judgeMount != 0 && !IsShapeShift())
		{
			m_FashionComponet.SetModlePart(ModleParts.Mount, Item.GetItemModelID((uint)judgeMount));
			ResetShadowSize(1.2f);
		}
		else
		{
			ResetShadowSize(0.85f);
		}
		m_FashionComponet.LoadModleParts();
	}

	private bool GetWeaponChange(JX_Create_role create_Role)
	{
		if (create_Role.sectId != 9)
		{
			return create_Role.sectId == 7;
		}
		return true;
	}

	public Item GetWeapon()
	{
		return player.GetEquipment(ItemEquipAttachType.Weapon);
	}

	public Item GetPendant()
	{
		return null;
	}

	public override void LoadComplete(Object obj, LoadFinishedProcessor _customParams)
	{
		prototGo = (GameObject)(object)((obj is GameObject) ? obj : null);
		prototGo.SetActive(true);
		m_AnimationComponent.ReInit();
		m_AnimationComponent.InitAnimClips();
		Tools.WaitOneFarmeDo(delegate
		{
			if (GameState.Instance.MapInfo.type == 9 && player.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO) && Hero.Instance.MountID != 0)
			{
				GameSession.Instance.SendShowMount(show: false);
			}
			if (IsDead())
			{
				int num = 0;
				Item equipment = player.GetEquipment(ItemEquipAttachType.Weapon);
				if (equipment != null)
				{
					num = (int)equipment.Get3rdClass();
				}
				basic_actions entry = DBMgr.Instance.tblBasicActions.GetEntry((ulong)(player.RoleCreateData.sizeId * 10000 + num * 100 + 10));
				m_AnimationComponent.PlayAnimOneframet(entry.name, (WrapMode)2);
			}
			else if (player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_STALL) || player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
			{
				m_AnimationComponent.PlayAnimOneframet("dazuo" + AnimationClipManager.GetBdoySubName(player.BodyType), (WrapMode)2);
			}
			else if (player.GetS32Value(37u) != 0)
			{
				ulong key = (ulong)player.GetS32Value(37u);
				InteractiveAction entry2 = DBMgr.Instance.tblInteractiveAction.GetEntry(key);
				if (entry2 == null)
				{
					m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
				}
				string aniName = entry2.actionId + AnimationClipManager.GetBdoySubName(player.BodyType);
				float delaySeconds = m_AnimationComponent.PlayAnim(aniName, (WrapMode)1, hideWeapon: true);
				Tools.DelayToInvokeDo(delegate
				{
					if (!m_AnimationComponent.GetBodyPart().IsPlaying(aniName))
					{
						m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
					}
				}, delaySeconds);
			}
			else if (!player.m_isCastSpell)
			{
				m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
			}
			SetColider(IsDead());
		});
		base.LoadComplete(obj, _customParams);
		m_InteractiveComponent.ReloadShow();
	}

	public override void ConfigComponent()
	{
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		base.ConfigComponent();
		mIsInvisibleState = false;
		if (!(m_locatable is Player player))
		{
			return;
		}
		if (Hero.Instance.Guid == base.Guid)
		{
			base.gameObject.layer = LayerMask.NameToLayer("MyHeroLayer");
		}
		else
		{
			base.gameObject.layer = LayerMask.NameToLayer("PlayerLayer");
		}
		base.gameObject.tag = "Player";
		AddressableManager.Instance.Instantiate("sfx_ty1009", base.gameObject, delegate(GameObject obj)
		{
			ParticleSystem[] componentsInChildren = obj.GetComponentsInChildren<ParticleSystem>(true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				ParticleSystemRenderer component = ((Component)componentsInChildren[i]).GetComponent<ParticleSystemRenderer>();
				if ((Object)(object)component != (Object)null)
				{
					((Renderer)component).sortingLayerName = "modle";
					((Renderer)component).sortingOrder = 32767;
				}
			}
		});
		LeaveWater();
		if ((Object)(object)m_MeshObject == (Object)null)
		{
			m_MeshObject = NGUITools.AddChild(base.gameObject);
			((Object)m_MeshObject).name = "MeshGo";
			m_MeshObject.transform.rotation = LocatableController.AmendQuat * base.RotationReal;
			GameObject val = Object.Instantiate<GameObject>(Resources.Load<GameObject>("BuiltIn/Player/characterController"));
			val.transform.SetParent(base.transform);
			val.transform.localPosition = Vector3.zero;
			val.transform.localRotation = LocatableController.AmendQuat * base.RotationReal;
			val.layer = base.gameObject.layer;
			if ((Object)(object)m_MovementComponent == (Object)null)
			{
				m_MovementComponent = base.gameObject.AddComponent<MovementComponent>();
			}
			m_MovementComponent.ConfigComponent(this);
			m_MovementComponent.SetMoveGo(val);
			m_FashionComponet = MonoSimpleAdapter.New<FashionComponet>(base.gameObject);
			m_FashionComponet.ConfigureComponent(this);
			if (m_InteractiveComponent == null)
			{
				m_InteractiveComponent = MonoSimpleAdapter.New<InteractiveComponent>(base.gameObject);
			}
			m_InteractiveComponent.Init(this);
		}
		if (player.ShapeShiftId != 0)
		{
			nShapeShiftId = player.ShapeShiftId;
			player.ShapeShiftId = 0;
		}
		if (Object.op_Implicit((Object)(object)m_ChoosedRingObj))
		{
			m_ChoosedRingObj.transform.parent = base.gameObject.transform;
			AppGame.SetActiveSafe(m_ChoosedRingObj, value: false);
		}
		_ = (Object)(object)m_MeshObject == (Object)null;
		m_MovementComponent.MyHero = MyHero;
		if (Hero.Instance.Guid == base.Guid)
		{
			m_lastClearTime = Time.realtimeSinceStartup;
		}
		else
		{
			m_locatable.AddAttrEventHandlerOfObj(this, myOnAttrDataChanged);
			if ((Object)(object)m_RemotePlayerComponent == (Object)null)
			{
				m_RemotePlayerComponent = base.gameObject.AddComponent<RemotePlayerComponent>();
				m_RemotePlayerComponent.SetMoveGo(base.gameObject);
			}
			m_RemotePlayerComponent.ConfigComponent(this);
			((Behaviour)m_MovementComponent).enabled = false;
			if (player.m_lastNps.IsValid())
			{
				RemotePlayer.PredictMove(player.m_lastNps, player.m_lastNps.enterState);
			}
			player.m_lastNps.Reset();
		}
		m_SpellSync.MyHero = MyHero;
		ResetAppearce();
		SetLogicActive(isActive: true);
		UnitIcon2DManager.Instance.ShowUnitIconByOp(this, 30f);
	}

	private void ReleaseInWaterEffects()
	{
		_ = MyHero;
		_ = Hero.Instance;
	}

	public void EndFollowTeamMember()
	{
		if (Hero.Instance.IsFollowTeamMember)
		{
			Hero.Instance.IsFollowTeamMember = false;
			AutoState.Instance.LeaveAutoPlayState();
		}
	}

	public void EndAutoCombatWithTarget()
	{
		m_AutoCombatTargetCreature = null;
	}

	public void PauseAutoCombat(float fAtuoResumeTime = 3f)
	{
		if (m_bAutoCombat && !IsPauseAutoCombat)
		{
			IsPauseAutoCombat = true;
		}
	}

	public void ResumeAutoCombat()
	{
		if (IsPauseAutoCombat)
		{
			IsPauseAutoCombat = false;
		}
	}

	public void EndAutoCombat(bool endSpell = true)
	{
		if (m_bAutoCombat)
		{
			if (endSpell)
			{
				EndSpellCombo();
			}
			m_bAutoCombat = false;
		}
		AppGame.Instance.IsAutoControl = false;
		EndAutoCombatWithTarget();
	}

	public void BreakAutoCombat(bool endSpell = true, bool setAutoInternal = false)
	{
		if (MyHero == null)
		{
			return;
		}
		if (IsInAutoCombat)
		{
			if (setAutoInternal)
			{
				PauseAutoCombat(1f);
			}
			EndAutoCombatWithTarget();
		}
		m_bIsPressedCastSpellToChoosedTarget = false;
		m_nPressedCastSpellId = 0u;
	}

	protected void CastSpellToTargetOnly(uint spellId)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		if (IsDead())
		{
			return;
		}
		SpellPrototype pSpellProto = null;
		if (!SpellMgr.Instance.GetSpellPrototype(spellId, out pSpellProto))
		{
			return;
		}
		if (pSpellProto.siInfo.spellFlags.isCombo && IsCastingSpell())
		{
			CastSpellByPress(spellId);
		}
		else
		{
			if (IsCastingSpell())
			{
				return;
			}
			bool flag = false;
			float castDist = XSpellPrototype.GetCastDist(pSpellProto);
			if (castDist == 0f)
			{
				flag = true;
			}
			else
			{
				LocatableController locatableController = AppGame.Instance.GetLocatableController(m_ChoosedTargetId);
				if (locatableController != null)
				{
					Vector3 val = locatableController.PositionReal - base.PositionReal;
					if (((Vector3)(ref val)).sqrMagnitude < castDist * castDist)
					{
						flag = true;
					}
				}
			}
			if (flag)
			{
				m_SpellHintPos = base.transform.position;
				CastSpellByPress(spellId);
			}
			else
			{
				m_nPressedCastSpellId = spellId;
				m_bIsPressedCastSpellToChoosedTarget = true;
			}
		}
	}

	public void UpdateMusicChange(bool forceUpdate = false)
	{
		if ((forceUpdate || !(Time.realtimeSinceStartup - m_lastUpdateMusicChangeTimer < 2f)) && (CutSceneManager.Instance == null || !CutSceneManager.Instance.IsPlayOrLoadCutScene()))
		{
			if (m_playedMusicMAPID != GameState.Instance.MAPID)
			{
				AudioController.PlayMusic(DataManager.GetAudioClipById(GameState.Instance.MAPID));
				m_playedMusicMAPID = GameState.Instance.MAPID;
			}
			if ((Object)(object)AudioController.GetCurrentMusic() == (Object)null)
			{
				AudioController.PlayMusic(DataManager.GetAudioClipById(m_playedMusicMAPID));
			}
			m_lastUpdateMusicChangeTimer = Time.realtimeSinceStartup;
		}
	}

	public void AutoCastSpellToTarget()
	{
		if (m_MovementComponent.m_eMoveMethod == MovementComponent.MOVE_MEHTOD.CHAR_NAV)
		{
			return;
		}
		if (m_CanCastSpellInAutoCombat)
		{
			SpellPrototype pSpellProto = null;
			for (int i = 1; i <= 4; i++)
			{
				int realCastSpellBySlot = MyHero.GetRealCastSpellBySlot(i);
				if (SpellMgr.Instance.GetSpellPrototype((uint)realCastSpellBySlot, out pSpellProto) && null == null && pSpellProto != null)
				{
					CastSpellByPressCheckChoose((uint)realCastSpellBySlot);
					return;
				}
			}
			if (Hero.Instance.CareerChangeSpell != 0 && null == null && pSpellProto != null)
			{
				CastSpellByPressCheckChoose(Hero.Instance.CareerChangeSpell);
				return;
			}
		}
		CastSpellToTargetOnly((uint)MyHero.GetRealCastSpellBySlot(0));
	}

	private void UpdateAutoAction(float updateTime)
	{
		if (!UpdateTreasureAction(updateTime))
		{
			UpdateAutoCombat(updateTime);
		}
	}

	private bool UpdateTreasureAction(float updateTime)
	{
		if (MyHero.m_treasureDelay > 0f)
		{
			MyHero.m_treasureDelay -= updateTime;
		}
		return MyHero.TreasureState != 0;
	}

	public void UpdateAutoCombat(float updateTime)
	{
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		if (IsDead() || AppGame.Instance.m_MapFreezeTime > 0f || Hero.Instance.IsLoading || IsShapeShift() || InManulControll || (!m_bAutoCombat && m_AutoCombatTargetCreature == null && !Hero.Instance.IsFollowLeader) || (m_bAutoCombat && IsPauseAutoCombat) || (IsCastingSpell() && !m_SpellSync.m_bIsInComboSpell))
		{
			return;
		}
		float num = 10f;
		if (GameState.Instance.MapInfo != null && XMapInfo.IsInstance(GameState.Instance.MapInfo) && !Hero.Instance.IsFollowLeader)
		{
			num = 100000f;
		}
		if (m_MovementComponent.m_eMoveMethod == MovementComponent.MOVE_MEHTOD.CHAR_NAV)
		{
			if (!(m_ChoosedTargetId == ObjGUID.ObjGUID_NULL) || !(m_ReFindTargetTime > 1f))
			{
				m_ReFindTargetTime += ((m_ChoosedTargetId == ObjGUID.ObjGUID_NULL) ? updateTime : 0f);
				return;
			}
			m_ReFindTargetTime = 0f;
		}
		m_attack2DieNextSpellID = 0u;
		if (m_ChoosedTargetId == ObjGUID.ObjGUID_NULL && m_MovementComponent.m_eMoveMethod == MovementComponent.MOVE_MEHTOD.CHAR_NAV && (!XMapInfo.IsInstance(GameState.Instance.MapInfo) || Hero.Instance.IsFollowLeader))
		{
			return;
		}
		if (m_ChoosedTargetId != ObjGUID.ObjGUID_NULL)
		{
			LocatableController locatableController = AppGame.Instance.GetLocatableController(m_ChoosedTargetId);
			if (locatableController != null)
			{
				UnitController controller = locatableController as UnitController;
				if (!CheckUnitCanAttack(controller))
				{
					m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
					TargetGuidNew = ObjGUID.ObjGUID_NULL;
					return;
				}
				TargetGuidNew = m_ChoosedTargetId;
			}
			else
			{
				m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
				TargetGuidNew = ObjGUID.ObjGUID_NULL;
			}
		}
		if (m_ChoosedTargetId == ObjGUID.ObjGUID_NULL && m_AutoCombatTargetCreature == null)
		{
			Vector3 val = base.gameObject.transform.position - m_AutoCombatPos;
			if (((Vector3)(ref val)).magnitude > num)
			{
				int num2 = 1;
				if (m_MovementComponent.AutoFindWay(m_AutoCombatPos, 0.5f * (float)num2))
				{
					ResetTargetNew();
					return;
				}
			}
		}
		if (m_AutoCombatTargetCreature != null && m_AutoCombatTargetCreature.objID != 0)
		{
			CreatureController creatureController = AppGame.Instance.GetNearestLocatableController(m_AutoCombatTargetCreature) as CreatureController;
			if (creatureController != null)
			{
				if (CheckUnitCanAttack(creatureController))
				{
					ShowChoosedEffect(creatureController, display: true, force: false);
					m_bAttack2Die = false;
					m_MovementComponent.StopFindWay();
				}
				else
				{
					ShowChoosedEffect(null, display: false, force: true);
				}
			}
		}
		else if (m_AutoCombatTargetCreature != null)
		{
			CreatureController nearestHostileForcesCreatureController = AppGame.Instance.GetNearestHostileForcesCreatureController();
			if (nearestHostileForcesCreatureController != null)
			{
				if (CheckUnitCanAttack(nearestHostileForcesCreatureController))
				{
					ShowChoosedEffect(nearestHostileForcesCreatureController, display: true, force: false);
					m_bAttack2Die = false;
					m_MovementComponent.StopFindWay();
				}
				else
				{
					ShowChoosedEffect(null, display: false, force: true);
				}
			}
		}
		else if (m_ChoosedTargetId == ObjGUID.ObjGUID_NULL && m_bAutoCombat)
		{
			UpdateTargetNew(num);
			LocatableController locatableController2 = AppGame.Instance.GetLocatableController(TargetGuidNew);
			if (locatableController2 != null)
			{
				UnitController parent = locatableController2 as UnitController;
				Hero.Instance.Controller.ShowChoosedEffect(parent, display: true, force: false);
				m_MovementComponent.StopFindWay();
			}
			m_ChoosedTargetId = TargetGuidNew;
		}
		if (GetTargetNew() != ObjGUID.ObjGUID_NULL)
		{
			AutoCastSpellToTarget();
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		ReleaseInWaterEffects();
		if (m_TlaismanEffectHandle != -1)
		{
			EffectManager.Instance.RemoveEffect(m_TlaismanEffectHandle);
		}
		if (m_locatable != null)
		{
			m_locatable.RemoveAllAttrEventHandlerOfObj(this);
		}
		HideSpellHintEffect();
		if (MyHero == Hero.Instance)
		{
			MPEventManager instance = MPEventManager.Instance;
			instance.OnMPEvent = (MPEventManager.OnEventHandler)Delegate.Remove(instance.OnMPEvent, new MPEventManager.OnEventHandler(OnMPEventHandler));
		}
		if (m_TouchInput != null)
		{
			m_TouchInput.Destroy();
		}
		CancelInvoke();
		StopAllCoroutines();
	}

	protected virtual void OnMPEventHandler(MPEventArgs args)
	{
		if (args.Type == MPETypes.REMOVE_OBJECT || args.Type == MPETypes.DEAD_OBJECT)
		{
			if (args.UID == m_ChoosedTargetId.objGUID)
			{
				ResetTargetNew();
			}
			m_bAttack2Die = false;
		}
		else if (args.Type == MPETypes.DEAD_OBJECT && args.UID == Hero.Instance.Guid.objGUID)
		{
			m_bAttack2Die = false;
			m_ComboSpellId = 0u;
		}
		else if (args.Type == MPETypes.UNIT_REVIVE)
		{
			ObjGUID guidFromValue = ObjGUID.GetGuidFromValue(args.UID);
			if (guidFromValue != Hero.Instance.Guid)
			{
				UnitIcon2DManager.Instance.HidePlyaerInfo(isShow: true, guidFromValue, 2);
			}
			if ((ObjGUID)args.Params[0] == base.Guid)
			{
				UIMainLayer.Instance.GetFormFromStack(FormType.FORM_TYPE_RELIVE)?.SafeClose();
			}
		}
		else if (args.Type == MPETypes.UNIT_DEAD && ObjGUID.GetGuidFromValue(args.UID) == Hero.Instance.Guid)
		{
			GlobalValue globalValue = DataManager.GetGlobalValue(global_value_Id.SpecialReviveCost);
			if (Hero.Instance.GetItemStorage().IsItemEnough(globalValue.key, globalValue.value) && GameState.Instance.MapInfo.type != 14)
			{
				UIMainLayer.Instance.PushForm("AvatarReviveForm");
			}
			else
			{
				UIMainLayer.Instance.PushForm("RelifeForm");
			}
		}
	}

	public void Dead()
	{
		locatable().SetS64Value(3u, 0L);
		if (base.Guid != Hero.Instance.Guid)
		{
			UnitIcon2DManager.Instance.HidePlyaerInfo(isShow: true, base.Guid, 1);
			return;
		}
		GlobalValue globalValue = DataManager.GetGlobalValue(global_value_Id.SpecialReviveCost);
		if (Hero.Instance.GetItemStorage().IsItemEnough(globalValue.key, globalValue.value) && GameState.Instance.MapInfo.type != 14)
		{
			UIMainLayer.Instance.PushForm("AvatarReviveForm");
		}
		else
		{
			UIMainLayer.Instance.PushForm("RelifeForm");
		}
		(this as HeroController).EndAutoCombat();
	}

	public void CheckStand()
	{
		if (m_AnimationComponent.isStandState() && GameState.Instance.MapInfo.type == 1 && GameState.Instance.MapInfo.subType == 1 && !IsCastingSpell() && !player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
		{
			checktime += Time.deltaTime;
			if (checktime > 2f)
			{
				checktime = 0f;
				m_AnimationComponent.EnterState(STATE_ID.Battle_Stand2);
			}
		}
	}

	public override void Update()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		float updateTime = AppGame.Instance.RealDeltaTime();
		base.Update();
		if (Hero.Instance.IsLoading)
		{
			return;
		}
		if (MyHero == Hero.Instance)
		{
			UpdateHero(updateTime);
			UpdateMusicChange();
		}
		if (m_SpellSync != null)
		{
			m_SpellSync.Update(updateTime);
		}
		if (m_AnimationComponent == null)
		{
			return;
		}
		CheckStand();
		if (GetLocatable<Unit>().IsOutOfMove())
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
		}
		else if (m_AnimationComponent.IsOutOfMove())
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
		}
		else
		{
			if (IsDead() || m_ComboSpellId == 0 || m_AutoCombatTargetCreature != null)
			{
				return;
			}
			if (!IsCastingSpell())
			{
				if (GetTargetNew() != ObjGUID.ObjGUID_NULL)
				{
					CastSpellToTargetOnly(m_ComboSpellId);
				}
				else
				{
					CastSpellByPressCheckChoose(m_ComboSpellId);
				}
			}
			else
			{
				CastSpellToTargetOnly(m_ComboSpellId);
			}
			m_ComboSpellId = 0u;
		}
	}

	protected void UpdateHero(float updateTime)
	{
		if (m_TouchInput != null && !Hero.Instance.IsLoading)
		{
			m_TouchInput.Update();
		}
		UpdateKeyboardInput();
		UpdateReadyTime(updateTime);
		UpdateAutoAction(updateTime);
		UpdateCannotMoveHintTime(updateTime);
		UpdateSpellRangeEffect();
		if (Time.realtimeSinceStartup - m_lastClearTime >= 180f)
		{
			m_lastClearTime = Time.realtimeSinceStartup;
			GC.Collect();
		}
	}

	public void ResetAllInput()
	{
		m_TouchInput.ResetInput();
		ReleaseCombo(0u);
	}

	public void EnterCutScene()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		ResetAllInput();
		m_MovementComponent.StopFindWay();
		MyHero.CleanAutoWayInfo();
		m_MovementComponent.SetMoveDis(Vector3.zero, enterState: true);
		m_MovementComponent.NetSendInfo();
		((Behaviour)m_MovementComponent).enabled = false;
		ShowChoosedEffect(null, display: false, force: true);
	}

	private void UpdateKeyboardInput()
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		if (!Instance.IsEditorPlatform)
		{
			return;
		}
		Unit unit = GetLocatable<Unit>();
		if (unit == null || unit.IsDead() || m_MovementComponent.m_eMoveMethod != MovementComponent.MOVE_MEHTOD.CHAR_CONTROL)
		{
			return;
		}
		if (Input.GetAxis("Horizontal") != 0f || Input.GetAxis("Vertical") != 0f)
		{
			MouseMove(new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0f));
			m_bIsRuning = true;
		}
		else
		{
			if (!m_bIsRuning)
			{
				return;
			}
			m_JoyStickDir = Vector3.zero;
			if (IsCastingSpell())
			{
				SpellPrototype pSpellProto = null;
				SpellMgr.Instance.GetSpellPrototype(GetLocatable<Unit>().m_nSpellId, out pSpellProto);
				if (pSpellProto != null && pSpellProto.siInfo.spellFlags.isCastMovable)
				{
					m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
					m_bIsRuning = false;
				}
			}
			else
			{
				m_MovementComponent.SetMoveDis(Vector3.zero, enterState: true);
				m_bIsRuning = false;
			}
		}
	}

	public void UpdateTargetNew(float distance = 0f)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		float attackDist = 10f;
		if (distance > 0f)
		{
			attackDist = distance;
		}
		if (TargetGuidNew != ObjGUID.ObjGUID_NULL)
		{
			LocatableController locatableController = AppGame.Instance.GetLocatableController(TargetGuidNew);
			UnitController unitController = locatableController as UnitController;
			if (unitController == null || unitController.IsDead() || !CanAttack(locatableController))
			{
				TargetGuidNew = ObjGUID.ObjGUID_NULL;
			}
		}
		if (TargetGuidNew == ObjGUID.ObjGUID_NULL)
		{
			UpdateTargetNewByAngle(180f, m_MeshObject.transform.rotation, attackDist);
		}
	}

	private bool UpdateTargetNewByAngle(float maxAngle, Quaternion playerRotation, float attackDist = 0f)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (m_locatable == null)
		{
			return false;
		}
		ObjGUID targetGuidNew = ObjGUID.ObjGUID_NULL;
		bool nearestAttackUnit = GetNearestAttackUnit(ref targetGuidNew, maxAngle, playerRotation, attackDist);
		TargetGuidNew = targetGuidNew;
		return nearestAttackUnit;
	}

	public bool CheckUnitCanAttack(UnitController controller)
	{
		if (controller == null || controller.IsDead() || controller.IsDisappear())
		{
			return false;
		}
		if (controller.m_locatable.Guid == Hero.Instance.Guid)
		{
			return false;
		}
		if (!CanAttack(controller))
		{
			return false;
		}
		return true;
	}

	private bool CheckUnitCanAttackByGUID(ObjGUID guid)
	{
		UnitController controller = AppGame.Instance.GetLocatableController(guid) as UnitController;
		return CheckUnitCanAttack(controller);
	}

	private bool CheckUnitDistance(ref float priority, UnitController controller, float maxAngle, Quaternion playerRotation, float attackDist)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (controller == null)
		{
			return false;
		}
		_ = controller.GetLocatable<Locatable>() is Creature;
		float num = 0f;
		Vector3 val = controller.transform.position - base.transform.position;
		float num2 = ((Vector3)(ref val)).magnitude - num;
		if (val.y > 3f || val.y < -3f)
		{
			priority -= 20f;
		}
		val.y = 0f;
		((Vector3)(ref val)).Normalize();
		float num3 = Quaternion.Angle(Quaternion.LookRotation(val), playerRotation);
		if (num3 > maxAngle || attackDist < num2)
		{
			return false;
		}
		num3 = num3 * (float)Math.PI / 180f;
		if (num2 <= attackDist)
		{
			priority -= num2 + num3;
		}
		return true;
	}

	private bool GetNearestAttackUnitInObjs(Dictionary<ObjGUID, LocatableController> Objs, ref ObjGUID targetGuidNew, ref float outPriority, float maxAngle, Quaternion playerRotation, float attackDist, List<ObjGUID> ignoreGuidList = null)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		ObjGUID objGUID = ObjGUID.ObjGUID_NULL;
		float num = -100000f;
		foreach (KeyValuePair<ObjGUID, LocatableController> Obj in Objs)
		{
			float priority = 0f;
			UnitController unitController = Obj.Value as UnitController;
			if (!(unitController == null) && (ignoreGuidList == null || !ignoreGuidList.Contains(unitController.m_locatable.Guid)) && CheckUnitDistance(ref priority, unitController, maxAngle, playerRotation, attackDist) && CheckUnitCanAttack(unitController))
			{
				if (m_ChoosedTargetId == unitController.m_locatable.Guid)
				{
					priority += 100f;
				}
				if (priority >= num && priority > outPriority)
				{
					num = priority;
					objGUID = Obj.Key;
				}
			}
		}
		if (objGUID != ObjGUID.ObjGUID_NULL)
		{
			targetGuidNew = objGUID;
			outPriority = num;
			return true;
		}
		return false;
	}

	public bool GetNearestAttackUnit(ref ObjGUID targetGuidNew, float maxAngle, Quaternion playerRotation, float attackDist, List<ObjGUID> ignoreGuidList = null)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		ObjGUID targetGuidNew2 = ObjGUID.ObjGUID_NULL;
		float outPriority = -100000f;
		if (GameSetting.Instance.m_PlayerSetting.m_AttackAim_save == 2)
		{
			GetNearestAttackUnitInObjs(AppGame.Instance.m_CreatureDir, ref targetGuidNew2, ref outPriority, maxAngle, playerRotation, attackDist, ignoreGuidList);
			GetNearestAttackUnitInObjs(AppGame.Instance.m_PlayersDir, ref targetGuidNew2, ref outPriority, maxAngle, playerRotation, attackDist, ignoreGuidList);
		}
		else
		{
			ObjGUID targetGuidNew3 = ObjGUID.ObjGUID_NULL;
			ObjGUID targetGuidNew4 = ObjGUID.ObjGUID_NULL;
			GetNearestAttackUnitInObjs(AppGame.Instance.m_PlayersDir, ref targetGuidNew3, ref outPriority, maxAngle, playerRotation, attackDist, ignoreGuidList);
			float outPriority2 = -100000f;
			GetNearestAttackUnitInObjs(AppGame.Instance.m_CreatureDir, ref targetGuidNew4, ref outPriority2, maxAngle, playerRotation, attackDist, ignoreGuidList);
			if (GameSetting.Instance.m_PlayerSetting.m_AttackAim_save == 0)
			{
				targetGuidNew2 = ((targetGuidNew3 != ObjGUID.ObjGUID_NULL) ? targetGuidNew3 : targetGuidNew4);
			}
			else if (GameSetting.Instance.m_PlayerSetting.m_AttackAim_save == 1)
			{
				targetGuidNew2 = ((targetGuidNew4 != ObjGUID.ObjGUID_NULL) ? targetGuidNew4 : targetGuidNew3);
			}
		}
		if (targetGuidNew2 != ObjGUID.ObjGUID_NULL)
		{
			targetGuidNew = targetGuidNew2;
			return true;
		}
		return false;
	}

	public void MouseUp(Vector3 mousePosition)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		bool enterState = true;
		m_JoyStickDir = Vector3.zero;
		if (IsCastingSpell() || m_SpellSync.HasProspectSpell())
		{
			SpellPrototype pSpellProto = null;
			SpellMgr.Instance.GetSpellPrototype(GetLocatable<Unit>().m_nSpellId, out pSpellProto);
			if (pSpellProto != null && pSpellProto.siInfo.spellFlags.isCastMovable)
			{
				enterState = false;
			}
			enterState = false;
		}
		if (MyHero.IsOutOfMove())
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
			return;
		}
		if (MyHero.IsAnimMoveNetMoving())
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
			return;
		}
		if (m_MovementComponent.m_eMoveMethod != MovementComponent.MOVE_MEHTOD.CHAR_NAV)
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState);
		}
		GameSession.Instance.SendPlayerTurn();
	}

	private void UpdateCannotMoveHintTime(float updateTime)
	{
		if (_CannotMoveHintTime > 0f)
		{
			_CannotMoveHintTime -= updateTime;
		}
	}

	public void MouseMove(Vector3 delta)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		if (MyHero.IsOutOfMove() || UIMainLayer.Instance.IsHaveFormCantMove())
		{
			return;
		}
		if (AutoState.Instance.mIsPressSpell)
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
			if (!IsCastingSpell() && !SpellCasting.Instance.IsFgSpellCasting())
			{
				AutoState.Instance.mIsPressSpell = false;
				return;
			}
			bool mIsPressSpell = true;
			SpellPrototype fgSpellProto = SpellCasting.Instance.getFgSpellProto();
			if (fgSpellProto != null && (fgSpellProto.siInfo.spellFlags.isCastMovable || fgSpellProto.siInfo.spellFlags.isCanCancel))
			{
				mIsPressSpell = false;
			}
			uint nSpellId = GetLocatable<Unit>().m_nSpellId;
			if (nSpellId != 0 && SpellMgr.Instance.GetSpellPrototype(nSpellId, out var _) && (fgSpellProto.siInfo.spellFlags.isCastMovable || fgSpellProto.siInfo.spellFlags.isCanCancel))
			{
				mIsPressSpell = false;
			}
			AutoState.Instance.mIsPressSpell = mIsPressSpell;
		}
		if (Camera2DController.Instance == null)
		{
			return;
		}
		AutoState.Instance.LeaveAutoPlayState();
		PauseAutoCombat();
		m_bAttack2Die = false;
		BreakPressedCastSpellToChoosedTarget();
		if (MyHero.TreasureState != 0)
		{
			MyHero.TreasureState = 0u;
		}
		if (IsDead())
		{
			return;
		}
		if (MyHero.IsFollowLeader)
		{
			if (_CannotMoveHintTime <= 0f)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetTextById(16057uL));
				_CannotMoveHintTime = STATIC_CANNOT_MOVE_HINT_TIME;
			}
		}
		else if (MyHero.IsOutOfMove())
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
		}
		else
		{
			if (m_eMoveType != MoveType.MT_IN_CONTROL && !m_SpellSync.m_bIsInComboSpell)
			{
				return;
			}
			screenMovementSpace = Quaternion.Euler(0f, Camera2DController.Instance.m_mainTransform.eulerAngles.y, 0f);
			screenMovementForward = screenMovementSpace * Vector3.forward;
			screenMovementRight = screenMovementSpace * Vector3.right;
			m_movementDirection = delta.x * screenMovementRight + delta.y * screenMovementForward;
			m_movementDirection.y = 0f;
			((Vector3)(ref m_movementDirection)).Normalize();
			m_JoyStickDir = m_movementDirection;
			if (IsCastingSpell() || SpellCasting.Instance.IsFgSpellCasting())
			{
				SpellPrototype fgSpellProto2 = SpellCasting.Instance.getFgSpellProto();
				if (fgSpellProto2 != null && (fgSpellProto2.siInfo.spellFlags.isCastMovable || fgSpellProto2.siInfo.spellFlags.isCanCancel))
				{
					RealMouseMove(enterState: false);
					return;
				}
				uint nSpellId2 = GetLocatable<Unit>().m_nSpellId;
				if (nSpellId2 != 0 && SpellMgr.Instance.GetSpellPrototype(nSpellId2, out var _) && (fgSpellProto2.siInfo.spellFlags.isCastMovable || fgSpellProto2.siInfo.spellFlags.isCanCancel))
				{
					RealMouseMove(enterState: false);
				}
			}
			else
			{
				MyHero.SetIsCastSpell(enable: false, 0u);
				RealMouseMove(enterState: true);
			}
		}
	}

	public void EndSpellCombo()
	{
		m_SpellSync.m_bHasSpellCombo = false;
		m_SpellSync.m_bIsInComboSpell = false;
		m_bWaitPrase = false;
		MyHero.SetIsCastSpell(enable: false, 0u);
		ReleaseCombo(0u);
		MoveAuraOffsetEnd();
	}

	protected void SetSpellDirection(Vector3 dir)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		m_MovementComponent.StopFindWay();
		m_MovementComponent.m_alreadyMoved = true;
		m_MovementComponent.m_bSendImmd = true;
		SetDirection(dir, isImmi: false);
	}

	protected void RealMouseMove(bool enterState)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (m_bPreventMove)
		{
			if (!m_bPreventDir)
			{
				SetSpellDirection(m_movementDirection);
				m_isSpellwqsg = true;
			}
		}
		else
		{
			Hero.Instance.Controller.BreakAutoCombat(endSpell: true, setAutoInternal: true);
			m_MovementComponent.StopFindWay();
			m_MovementComponent.SetMoveDis(m_movementDirection * GetRealSpeed(), enterState);
		}
	}

	public void UpdateReadyTime(float updateTime)
	{
		if (!IsInTuto(516u) && !IsInTuto(517u) && m_bSelectTarget)
		{
			m_ReadyTime -= updateTime;
			if (m_ReadyTime <= 0f)
			{
				m_ReadyTime = 0f;
				EndSelectTarget();
			}
		}
	}

	public void EndSelectTarget()
	{
		m_bPreventDir = false;
		m_bPreventMove = false;
		m_bSelectTarget = false;
		m_ReadySpellId = 0u;
		m_ReadyTime = 0f;
		if (m_SfxSelectTarget != -1)
		{
			EffectManager.Instance.RemoveEffect(m_SfxSelectTarget);
			m_SfxSelectTarget = -1L;
		}
		if (m_SfxSelectTarget2 != -1)
		{
			EffectManager.Instance.RemoveEffect(m_SfxSelectTarget2);
			m_SfxSelectTarget2 = -1L;
		}
	}

	public void PreventMove(float time)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
		m_bPreventMove = true;
		StartCoroutine(ResetPreventMove(time));
	}

	public IEnumerator ResetPreventMove(float time)
	{
		yield return (object)new WaitForSeconds(time);
		m_bPreventMove = false;
	}

	public void MouseDown(Vector3 mousePosition)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		AutoState.Instance.LeaveAutoPlayState();
		if (ResetAllMove())
		{
			m_PressTime = Time.time;
			m_PressPosition = mousePosition;
		}
	}

	public void MouseClick(Vector3 mousePosition)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		if (!m_ClickOnRoadEnable || !ResetAllMove() || UIMainLayer.Instance.IsHaveFormCantMove())
		{
			return;
		}
		ray = Camera2DController.GetRayFromMousePos(Input.mousePosition);
		int num = -1;
		num &= ~((1 << LayerMask.NameToLayer("MyHeroLayer")) | (1 << LayerMask.NameToLayer("RaycastIgnore")) | (1 << LayerMask.NameToLayer("Default")));
		RaycastHit val = default(RaycastHit);
		Physics.Raycast(ray, ref val, float.PositiveInfinity, num);
		_clickAction = Click_Action.C_None;
		m_curLocatableController = null;
		if (MyHero.IsOutOfMove())
		{
			m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
			if (!Object.op_Implicit((Object)(object)((RaycastHit)(ref val)).collider))
			{
				return;
			}
			LocatableController controllerInParent = ObjectController.GetControllerInParent<LocatableController>(((Component)((RaycastHit)(ref val)).collider).gameObject);
			if (!(controllerInParent != null))
			{
				return;
			}
			m_curLocatableController = controllerInParent;
			CreatureController creatureController = m_curLocatableController as CreatureController;
			if (creatureController != null)
			{
				Creature pCreature = creatureController.GetLocatable<Creature>();
				if (!IsNeedMoveToCreature(pCreature))
				{
					creatureController.OnClick();
				}
			}
		}
		else
		{
			if (!Object.op_Implicit((Object)(object)((RaycastHit)(ref val)).collider))
			{
				return;
			}
			if (((Component)((RaycastHit)(ref val)).collider).gameObject.layer != LayerMask.NameToLayer("CreatureLayer"))
			{
				AutoState.Instance.LeaveAutoPlayState();
			}
			LocatableController controllerInParent2 = ObjectController.GetControllerInParent<LocatableController>(((Component)((RaycastHit)(ref val)).collider).gameObject);
			if (controllerInParent2 != null)
			{
				m_curLocatableController = controllerInParent2;
			}
			if (((Component)((RaycastHit)(ref val)).collider).gameObject.layer == LayerMask.NameToLayer("NpcLayer"))
			{
				if (m_curLocatableController != null && (bool)(m_curLocatableController as StaticObjectController))
				{
					if (MyHero.IsFollowLeader)
					{
						return;
					}
					if (m_curLocatableController.m_locatable is StaticObject staticObject && !IsCastingSpell())
					{
						if (staticObject.GetProto().interactiveBestDist >= Vector3.Distance(m_curLocatableController.PositionReal, Hero.Instance.Controller.PositionReal))
						{
							m_curLocatableController.OnClick();
						}
						else
						{
							AutoPath.Instance.RunMoveToLocatable(m_curLocatableController);
						}
					}
				}
				if (((Object)m_curLocatableController.gameObject).name == "statue")
				{
					m_curLocatableController.OnClick();
				}
			}
			else if (((Component)((RaycastHit)(ref val)).collider).gameObject.layer == LayerMask.NameToLayer("PlayerLayer"))
			{
				PlayerController playerController = m_curLocatableController as PlayerController;
				if (playerController != null && MyHero != null && playerController != MyHero.Controller)
				{
					m_curLocatableController.OnClick();
				}
			}
			else if (((Component)((RaycastHit)(ref val)).collider).gameObject.layer == LayerMask.NameToLayer("CreatureLayer") || ((Component)((RaycastHit)(ref val)).collider).gameObject.layer == AppGame.Instance.CollisionLayer)
			{
				CreatureController creatureController2 = m_curLocatableController as CreatureController;
				if (creatureController2 != null)
				{
					Creature pCreature2 = creatureController2.GetLocatable<Creature>();
					if (IsNeedMoveToCreature(pCreature2))
					{
						AutoPath.Instance.RunMoveToLocatable(m_curLocatableController);
					}
					else
					{
						creatureController2.OnClick();
					}
				}
				else
				{
					m_curLocatableController.OnClick();
				}
			}
			else if (((Component)((RaycastHit)(ref val)).collider).gameObject.layer != LayerMask.NameToLayer("WallLayer"))
			{
				AutoWay.Instance.auwoFindWay = false;
				m_curLocatableController = null;
				ClickOnRoad(((RaycastHit)(ref val)).point);
			}
		}
	}

	private bool IsNeedMoveToCreature(Creature pCreature)
	{
		if (jx_NpcFuncMgr.Instance.HasNpcFuncByNpcProtoID(pCreature.GetEntry()))
		{
			return true;
		}
		if (pCreature.HasOneOfFlag(22u, 3u))
		{
			return true;
		}
		return false;
	}

	public void MouseScale(float scale)
	{
		Camera2DController.Instance.m_FCurFrameScale = scale;
	}

	public void MouseRotate(Vector3 rotateDelta)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)CameraController.Instance == (Object)null || Hero.Instance == null)
		{
			return;
		}
		if (!m_bIsInFashionViewState && !Hero.Instance.IsIn3DCameraMap())
		{
			if (m_lastRotateHintTime + 1f < Time.realtimeSinceStartup)
			{
				m_lastRotateHintTime = Time.realtimeSinceStartup;
				PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetTextById(400001207uL));
			}
		}
		else
		{
			CameraController.Instance.SetCurFrameRotate(rotateDelta);
		}
	}

	public bool ResetAllMove()
	{
		if (IsDead())
		{
			return false;
		}
		if (MyHero.IsFollowLeader)
		{
			if (_CannotMoveHintTime <= 0f)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetTextById(16057uL));
				_CannotMoveHintTime = STATIC_CANNOT_MOVE_HINT_TIME;
			}
			return false;
		}
		m_bAttack2Die = false;
		m_MovementComponent.StopFindWay();
		MyHero.CleanAutoWayInfo();
		return true;
	}

	private void ClickOnRoad(Vector3 pos)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		if (IsDead() || MyHero.IsOutOfMove())
		{
			return;
		}
		if (MyHero.IsFollowLeader)
		{
			if (_CannotMoveHintTime <= 0f)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetTextById(16057uL));
				_CannotMoveHintTime = STATIC_CANNOT_MOVE_HINT_TIME;
			}
			return;
		}
		movementDestPos = pos;
		m_MovementComponent.StopFindWay();
		MyHero.CleanAutoWayInfo();
		if (IsInAutoCombat && (!IsCastingSpell() || m_SpellSync.m_bIsInComboSpell) && !MyHero.IsFollowLeader)
		{
			Hero.Instance.Controller.BreakAutoCombat(endSpell: true, setAutoInternal: true);
		}
		if (MyHero.TreasureState != 0)
		{
			MyHero.TreasureState = 0u;
		}
		MyHero.CleanAutoWayInfo();
		if (m_bPreventMove)
		{
			if (!m_bPreventDir)
			{
				SetSpellDirection(movementDestPos - base.transform.position);
				m_isSpellwqsg = true;
			}
			return;
		}
		bool flag = true;
		if (SpellCasting.Instance.IsFgSpellCasting())
		{
			SpellPrototype fgSpellProto = SpellCasting.Instance.getFgSpellProto();
			if (fgSpellProto != null && (fgSpellProto.siInfo.spellFlags.isCastMovable || fgSpellProto.siInfo.spellFlags.isCanCancel))
			{
				flag = true;
			}
		}
		else
		{
			MyHero.SetIsCastSpell(enable: false, 0u);
			flag = true;
		}
		if (TransportManager.Instance.IsPlayCutScene())
		{
			flag = false;
		}
		Hero.Instance.Controller.BreakAutoCombat(endSpell: true, setAutoInternal: true);
		if (!flag)
		{
			return;
		}
		AutoState.Instance.autoCombatState = AutoState.AutoCombatState.Pause;
		AutoState.Instance.m_IsStillAttack = false;
		AutoWay.Instance.auwoFindWay = false;
		AutoPath.Instance.RunMoveToPosition(GameState.Instance.InstanceGuid, movementDestPos);
		if ((Object)(object)mClickSfx == (Object)null)
		{
			AddressableManager.Instance.Instantiate("sfx_ty1002", AppGame.Instance._UnitRoot, delegate(GameObject obj)
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				mClickSfx = obj;
				mClickSfx.SetActive(false);
				mClickSfx.transform.localPosition = movementDestPos;
				mClickSfx.SetActive(true);
			});
		}
		else
		{
			mClickSfx.SetActive(false);
			mClickSfx.transform.localPosition = movementDestPos;
			mClickSfx.SetActive(true);
		}
	}

	public override void OnFinishedMove(bool isFinished)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)m_MovementComponent != (Object)null)
		{
			m_MovementComponent.StopFindWay();
		}
		base.OnFinishedMove(isFinished);
		if (MyHero != null)
		{
			_clickAction = Click_Action.C_None;
			movementDestPos = Vector3.one;
		}
	}

	public void PressCombo(uint spellId)
	{
		m_ComboSpellId = spellId;
	}

	public void ReleaseCombo(uint spellId)
	{
		m_ComboSpellId = 0u;
	}

	public void CastSpellByPress(uint spellId)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsDead() && !TransportManager.Instance.IsPlayCutScene() && !m_bSelectTarget && SpellMgr.Instance.GetSpellPrototype(spellId, out var pSpellProto))
		{
			if (pSpellProto.sliList[0].sciInfo.spellHintType == 2)
			{
				CastSpellByPress(spellId, m_SpellHintPos);
			}
			else
			{
				CastSpellByPress(spellId, Vector3.zero);
			}
		}
	}

	public void CastSpellByPressCheckChoose(uint spellId)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (IsDead() || !SpellMgr.Instance.GetSpellPrototype(spellId, out var pSpellProto))
		{
			return;
		}
		if (pSpellProto.siInfo.spellFlags.isCombo)
		{
			CastSpellByPress(spellId);
		}
		else
		{
			if (m_bSelectTarget || null != null)
			{
				return;
			}
			if (IsCastingSpell() && m_bAttack2Die)
			{
				m_attack2DieNextSpellID = spellId;
			}
			if (m_ChoosedTargetId == ObjGUID.ObjGUID_NULL)
			{
				if (pSpellProto.siInfo.spellFlags.isTargetNullable)
				{
					m_SpellHintPos = base.transform.position;
					CastSpellByPress(spellId);
					return;
				}
				UpdateTargetNew();
				LocatableController locatableController = AppGame.Instance.GetLocatableController(TargetGuidNew);
				if (locatableController != null)
				{
					UnitController parent = locatableController as UnitController;
					Hero.Instance.Controller.ShowChoosedEffect(parent, display: true, force: false);
				}
				m_ChoosedTargetId = TargetGuidNew;
			}
			else
			{
				TargetGuidNew = m_ChoosedTargetId;
			}
			if (m_ChoosedTargetId != ObjGUID.ObjGUID_NULL)
			{
				if (!CheckUnitCanAttackByGUID(m_ChoosedTargetId) && pSpellProto.siInfo.spellTargetType == 2 && !pSpellProto.siInfo.spellFlags.isTargetInvalidable)
				{
					PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetTextById(400100275uL));
					return;
				}
				m_MovementComponent.StopFindWay();
				CastSpellToTargetOnly(spellId);
			}
			else
			{
				CastSpellByPress(spellId);
			}
		}
	}

	public void CastSpellByPress(uint spellId, Vector3 pos)
	{
	}

	public virtual void myOnAttrDataChanged(uint attrId)
	{
		switch (attrId)
		{
		case 4u:
		{
			if (GetLocatable<Unit>().Guid == Hero.Instance.Guid)
			{
				OnLevelUp();
			}
			int level = GetLocatable<Unit>().Level;
			if (m_lastLevel != level && m_lastLevel != 0)
			{
				AddressableManager.Instance.Instantiate("sfx_ty_sj", base.gameObject, delegate(GameObject obj)
				{
					ParticleSystem[] componentsInChildren = obj.GetComponentsInChildren<ParticleSystem>(true);
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						ParticleSystemRenderer component = ((Component)componentsInChildren[i]).GetComponent<ParticleSystemRenderer>();
						if ((Object)(object)component != (Object)null)
						{
							((Renderer)component).sortingLayerName = "modle";
							((Renderer)component).sortingOrder = 32767;
						}
					}
				});
			}
			m_lastLevel = GetLocatable<Unit>().Level;
			return;
		}
		case 13u:
		{
			if (!mIsInvisibleState && player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_INVISIBLE))
			{
				mIsInvisibleState = true;
				if (MyHero != Hero.Instance)
				{
					SetLogicActive(isActive: false);
				}
				else if (MyHero == Hero.Instance)
				{
					Hero.Instance.Controller.m_FashionComponet.SetMeshRoot(0.4f);
				}
			}
			else if (mIsInvisibleState && !player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_INVISIBLE))
			{
				mIsInvisibleState = false;
				if (MyHero != Hero.Instance)
				{
					SetLogicActive(isActive: true);
				}
				else if (MyHero == Hero.Instance)
				{
					Hero.Instance.Controller.m_FashionComponet.SetMeshRoot(1f);
				}
			}
			if (player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_REPEL))
			{
				m_AnimationComponent.EnterState(STATE_ID.Repelled);
			}
			if (player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_KNOCKDOWN))
			{
				m_AnimationComponent.EnterState(STATE_ID.Down);
			}
			if (player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_CHAOS))
			{
				m_AnimationComponent.EnterState(STATE_ID.Run);
			}
			if (m_locatable is Unit unit)
			{
				unit.RestAbnormalState();
			}
			Abnormal_State abnormal_State = null;
			foreach (Abnormal_State value in DBMgr.Instance.tblAbnormalState.GetHashTable().Values)
			{
				if (player.HasAuraState((ObjectDef.AURA_STATE)value.stateId))
				{
					abnormal_State = value;
				}
			}
			if (abnormal_State != null)
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_HasAuraState, 0uL, player.Guid, abnormal_State);
			}
			else
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_HasntAuraState, 0uL, player.Guid);
			}
			MPEventManager.Instance.AddNewEvent(MPETypes.PlayerStallStateChanged, 0uL, player.Guid, player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_STALL));
			if (player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_STALL))
			{
				m_AnimationComponent.PlayAnim("dazuo" + AnimationClipManager.GetBdoySubName(player.BodyType), (WrapMode)1);
			}
			return;
		}
		case 16u:
			player.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_ZONE_SAFE);
			return;
		case 32u:
			if (judgeMount != player.GetS32Value(32u))
			{
				ReloadPrototype();
			}
			MPEventManager.Instance.AddNewEvent(MPETypes.MOUNT_CHANGE_);
			return;
		}
		if (attrId == ObjectProperty.OBJECT_VALUE64_START + ObjectDef.S64CURRENCY(CurrencyType.OfficialCareerScore))
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.UPDATA_CHEQUE);
		}
		else if (attrId == ObjectProperty.OBJECT_VALUE64_START + ObjectDef.S64CURRENCY(CurrencyType.SchoolContribution))
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.UPDATA_CHEQUE);
		}
		else if ((attrId == ObjectProperty.OBJECT_VALUE64_START + ObjectDef.S64CURRENCY(CurrencyType.GingLi) || attrId == ObjectProperty.OBJECT_VALUE64_START + ObjectDef.S64CURRENCY(CurrencyType.QiLi) || attrId == ObjectProperty.OBJECT_VALUE64_START + ObjectDef.S64CURRENCY(CurrencyType.BindGold) || attrId == ObjectProperty.OBJECT_VALUE64_START + ObjectDef.S64CURRENCY(CurrencyType.Gold)) && (bool)this && Hero.Instance.controller() == this)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.UPDATA_CHEQUE);
			if (Hero.Instance.GetCheque(ChequeType.Gold) > 999999999)
			{
				MessageManager.Instance.PopMsgBoxWithConfirm(TextMgr.GetText4UI(Text4UI.MONEY_MAX));
			}
		}
	}

	private void OnLevelUp()
	{
		int level = GetLocatable<Unit>().Level;
		if (m_lastLevel != level && m_lastLevel != 0)
		{
			PromptBoxMgr.Instance.PopPromtTextBubblingBox(QuestPrompt.PromptText.E_LevelUp);
			MPEventManager.Instance.AddNewEvent(MPETypes.HERO_LVUP_SHOW);
			AppGame.Instance.PlayAudio("sound_i016");
			if (level == 10)
			{
				TutorialMgr.Instance.Trigger(Text4UI.Tutorial_5);
			}
			string arg = StringBuilderManager.Format("{{af_level: {0}}}", level);
			AppGame.Instance.m_UnityPlugin.LogEvent("LevelUp", arg);
			AddressableManager.Instance.Instantiate("sfx_ty_sj", base.gameObject, delegate(GameObject obj)
			{
				ParticleSystem[] componentsInChildren = obj.GetComponentsInChildren<ParticleSystem>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					ParticleSystemRenderer component = ((Component)componentsInChildren[i]).GetComponent<ParticleSystemRenderer>();
					if ((Object)(object)component != (Object)null)
					{
						((Renderer)component).sortingLayerName = "modle";
						((Renderer)component).sortingOrder = 32767;
					}
				}
			});
		}
		CheckSilenceRes();
		GameSession.Instance.SendOperatingGetList(-1);
	}

	private void CheckSilenceRes()
	{
	}

	public override void SetPosition(Vector3 pos, bool isNeedCheckPhysics)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (isNeedCheckPhysics)
		{
			int num = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("RefractLayer"));
			RaycastHit val = default(RaycastHit);
			if (Physics.Raycast(new Ray(pos + new Vector3(0f, 1f, 0f) * 2.5f, new Vector3(0f, -1f, 0f)), ref val, float.PositiveInfinity, num))
			{
				pos = ((RaycastHit)(ref val)).point;
			}
		}
		if (IsInWater)
		{
			if (pos.y < GetWaterHeight() - 1.4f)
			{
				IsSwimming = true;
				isNeedCheckPhysics = false;
				((Vector3)(ref pos))._002Ector(pos.x, GetWaterHeight() - 1.4f, pos.z);
			}
			else
			{
				IsSwimming = false;
			}
		}
		if (Mathf.Abs(base.PositionReal.x - pos.x) >= 0.01f || Mathf.Abs(base.PositionReal.z - pos.z) >= 0.01f)
		{
			IsChangePos = true;
		}
		base.SetPosition(pos, isNeedCheckPhysics: false);
	}

	public override float GetRealSpeed()
	{
		return GetLocatable<Unit>().GetMoveSpeed();
	}

	public override void SetInCombat(bool InCombat)
	{
		base.SetInCombat(InCombat);
		if (MyHero == Hero.Instance && !InCombat)
		{
			ResetTargetNew();
		}
	}

	public override void SetInPkCombat(bool inCombat, bool beAttacked)
	{
		base.SetInPkCombat(inCombat, beAttacked);
	}

	public override void LoadFormPacket(NetPacket recvPacket)
	{
		m_locatable = new Player();
		m_locatable.ReadFromCreatePacket(recvPacket);
	}

	public void ChangeDirectionForCommonAttack()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		m_MovementComponent.StopFindWay();
		m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
		if (GetTargetNew() != ObjGUID.ObjGUID_NULL)
		{
			GameObject val = AppGame.Instance.GetGameObject(GetTargetNew());
			if ((Object)(object)val != (Object)null)
			{
				Vector3 position = val.transform.position;
				position.y = base.transform.position.y;
				SetDirection(position, isImmi: true);
			}
		}
		else if (Mathf.Abs(Vector3.Angle(base.transform.forward, m_movementDirection)) > 5f)
		{
			base.transform.rotation = Quaternion.FromToRotation(Vector3.forward, m_movementDirection);
		}
		GameSession.Instance.SendPlayerTurn();
	}

	public void UpdateTargetForCommonAttack()
	{
		if (m_ChoosedTargetId == ObjGUID.ObjGUID_NULL && m_ComboSpellId != 0)
		{
			LocatableController locatableController = AppGame.Instance.GetLocatableController(TargetGuidNew);
			if (locatableController != null)
			{
				UnitController parent = locatableController as UnitController;
				Hero.Instance.Controller.ShowChoosedEffect(parent, display: true, force: false);
			}
			m_ChoosedTargetId = TargetGuidNew;
		}
	}

	public override void VisiableByPlayer(bool isVisiable)
	{
		if (this is HeroController)
		{
			NGUITools.SetLayer(base.gameObject, LayerMask.NameToLayer(isVisiable ? "MyHeroLayer" : "UnActiveGUILayer"));
		}
		else
		{
			NGUITools.SetLayer(base.gameObject, LayerMask.NameToLayer(isVisiable ? "PlayerLayer" : "UnActiveGUILayer"));
		}
		if (m_visiableByPlayer != isVisiable)
		{
			m_visiableByPlayer = isVisiable;
			if (isVisiable)
			{
				UnitIcon2DManager.Instance.AddUnitIcon(this);
			}
			else
			{
				UnitIcon2DManager.Instance.RemoveUnitIcon(this);
			}
		}
	}

	public override void UnLoadAssetBundle()
	{
		base.UnLoadAssetBundle();
	}

	public void ShowBubble(string text)
	{
		if ((Object)(object)base.gameObject != (Object)null)
		{
			PlayerBubblingManager.Instance.PopMsgBox(player.Guid, player.Name, text, base.gameObject);
		}
	}

	public uint GetSitSpellID()
	{
		foreach (InteractiveAction value in DBMgr.Instance.tblInteractiveAction.GetHashTable().Values)
		{
			if (value.bodyType == (uint)player.BodyType && value.actiontype == 1 && value.actionId.Contains("jh_zuoxia"))
			{
				return value.ID;
			}
		}
		return 0u;
	}

	public void SetColider(bool isDeadShow = false)
	{
		if (!((Object)(object)prototGo != (Object)null))
		{
			return;
		}
		GameObject val = UnityHelper.Find(prototGo, "$waist");
		if (!((Object)(object)val != (Object)null))
		{
			return;
		}
		if ((Object)(object)val.gameObject.GetComponent<CapsuleCollider>() == (Object)null)
		{
			CapsuleCollider val2 = val.gameObject.AddComponent<CapsuleCollider>();
			if ((Object)(object)val2 != (Object)null)
			{
				((Collider)val2).enabled = isDeadShow;
				((Collider)val2).isTrigger = true;
				val2.radius = 0.7f;
				val2.height = 0.7f;
			}
			return;
		}
		Object.DestroyImmediate((Object)(object)val.gameObject.GetComponent<CapsuleCollider>(), true);
		CapsuleCollider val3 = val.gameObject.AddComponent<CapsuleCollider>();
		if ((Object)(object)val3 != (Object)null)
		{
			((Collider)val3).enabled = isDeadShow;
			((Collider)val3).isTrigger = true;
			val3.radius = 0.7f;
			val3.height = 0.7f;
		}
	}

	public override void OnClick()
	{
		base.OnClick();
	}

	public PlayerController()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		m_TheUpdateInterval = 0.07f;
		m_CanCastSpellInAutoCombat = true;
		m_SfxSelectTarget = -1L;
		m_SfxSelectTarget2 = -1L;
		m_AutoCombatCircleCenter = Vector3.zero;
		m_AutoCombatPos = Vector3.zero;
		m_WeaponEffectHandle = -1L;
		m_TlaismanEffectHandle = -1L;
		m_SpellHintRangeHandle = -1L;
		m_EffectSpellDirHintHandle = -1L;
		m_EffectSpellPosHintHandle = -1L;
		m_SpellHintPos = Vector3.zero;
		m_SpellHintQuaternion = Quaternion.identity;
		m_SpellHintDir = Vector3.zero;
		m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
		m_ClickOnRoadEnable = true;
		m_MedicineDisasterBossGuid = ObjGUID.ObjGUID_NULL;
		m_waterHeight = float.PositiveInfinity;
		movethreshold = 16;
		mouseDownPlayerController = 0.9f;
		movementDestPos = Vector3.zero;
		base._002Ector();
	}
}
