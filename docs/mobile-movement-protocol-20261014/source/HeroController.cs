using System;
using System.Collections.Generic;
using UnityEngine;

public class HeroController : PlayerController
{
	public bool IsFirstEnterPlayer = true;

	public bool isFirstLoad = true;

	private Vector3 spellLastPos;

	private GameObject skillSprite;

	private Transform tJoy;

	private uint m_SpellSNSeed;

	private static readonly Vector3 Vector3_INVALID;

	public int count;

	public Dictionary<ulong, Action<bool, SpellInterruptBy>> m_SpellCastStoped = new Dictionary<ulong, Action<bool, SpellInterruptBy>>();

	public bool IsUseWindWalk;

	public bool IsUseSit;

	private bool m_isBiyueSpellMove;

	public bool bBiyueSpellMove
	{
		get
		{
			return m_isBiyueSpellMove;
		}
		set
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			m_isBiyueSpellMove = value;
			if (!m_isBiyueSpellMove)
			{
				m_MovementComponent.SetMoveDis(Vector3.zero, enterState: true);
			}
		}
	}

	protected override void Awake()
	{
		base.Awake();
		IsFirstEnterPlayer = true;
		m_SpellCastStoped = new Dictionary<ulong, Action<bool, SpellInterruptBy>>();
		MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_ADD);
	}

	protected override void Start()
	{
		base.Start();
		PathMoveComponent pathMoveComponent = base.MyHero.GetPathMoveComponent();
		pathMoveComponent.OnMoveFinished = (Action<bool>)Delegate.Combine(pathMoveComponent.OnMoveFinished, new Action<bool>(OnFinishedMove));
		PathMoveComponent pathMoveComponent2 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent2.OnLastMoveFinished = (Action<bool>)Delegate.Combine(pathMoveComponent2.OnLastMoveFinished, new Action<bool>(OnMoveToActionFinished));
		PathMoveComponent pathMoveComponent3 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent3.OnFirstMoveFinished = (Action<bool>)Delegate.Combine(pathMoveComponent3.OnFirstMoveFinished, new Action<bool>(AutoWay.OnPathMoveFinished));
		PathMoveComponent pathMoveComponent4 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent4.OnPartMove = (Action<Vector3, Vector3, float>)Delegate.Combine(pathMoveComponent4.OnPartMove, new Action<Vector3, Vector3, float>(AutoWay.OnAutoWayPartMove));
		PathMoveComponent pathMoveComponent5 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent5.SubPathTraverser = (Func<Vector3, Vector3, bool>)Delegate.Combine(pathMoveComponent5.SubPathTraverser, new Func<Vector3, Vector3, bool>(AutoWay.TraverseOffMeshLink));
		StartCoroutine(Hero.Instance.GetQuestStorage().CheckQuestTooltipButton());
	}

	public override void Update()
	{
		if (GameState.Instance.IsInWorld)
		{
			base.Update();
			AutoTrigger.Instance.Update();
			AutoState.Instance.UpdateCombat();
			AutoWay.Instance.SyncMove4AutoWay();
			AutoWay.Instance.UpdateFollowAutoWay();
			AutoState.Instance.UpdateAutoCombatInfllow();
			AutoState.Instance.UpdateAttacked();
			AutoState.Instance.UpdataUseSkillAutoComba();
			if (m_AnimationComponent.IsMovingAnimState() && !AudioController.IsPlaying("rol_fm2_r1"))
			{
				AudioController.Play("rol_fm2_r1");
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		RemoveSpellEffect();
		PathMoveComponent pathMoveComponent = base.MyHero.GetPathMoveComponent();
		pathMoveComponent.OnMoveFinished = (Action<bool>)Delegate.Remove(pathMoveComponent.OnMoveFinished, new Action<bool>(OnFinishedMove));
		PathMoveComponent pathMoveComponent2 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent2.OnLastMoveFinished = (Action<bool>)Delegate.Remove(pathMoveComponent2.OnLastMoveFinished, new Action<bool>(OnMoveToActionFinished));
		PathMoveComponent pathMoveComponent3 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent3.OnFirstMoveFinished = (Action<bool>)Delegate.Remove(pathMoveComponent3.OnFirstMoveFinished, new Action<bool>(AutoWay.OnPathMoveFinished));
		PathMoveComponent pathMoveComponent4 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent4.OnPartMove = (Action<Vector3, Vector3, float>)Delegate.Remove(pathMoveComponent4.OnPartMove, new Action<Vector3, Vector3, float>(AutoWay.OnAutoWayPartMove));
		PathMoveComponent pathMoveComponent5 = base.MyHero.GetPathMoveComponent();
		pathMoveComponent5.SubPathTraverser = (Func<Vector3, Vector3, bool>)Delegate.Remove(pathMoveComponent5.SubPathTraverser, new Func<Vector3, Vector3, bool>(AutoWay.TraverseOffMeshLink));
	}

	public override void LoadFormPacket(NetPacket recvPacket)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		Hero.Instance.SetHeroController(this);
		m_locatable = base.MyHero;
		base.MyHero.Reset();
		base.MyHero.ReadFromCreatePacket(recvPacket);
		base.MyHero.SetNetPosition(base.MyHero.GetNetPosition4Ground());
		base.MyHero.OnLoadPacketFinished();
	}

	public void SetSpell(Vector3 pos, bool isShow, int spellIdx, UnitController TargetObject, SpellPrototype spell)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_0465: Unknown result type (might be due to invalid IL or missing references)
		AppGame.SetActiveSafe(skillSprite, isShow);
		if (isShow)
		{
			spellLastPos = base.transform.position + new Vector3(pos.x * 50f, 0f, pos.y * 30f);
			((Component)tJoy).transform.position = spellLastPos;
		}
		else
		{
			if (spellIdx == -1 || (Hero.Instance.Controller.IsCastingSpell() && !AutoState.Instance.IsspecialID(spell)))
			{
				return;
			}
			AutoState.Instance.mIsPressSpell = true;
			Vector3 v = spellLastPos - base.PositionReal;
			if (vector3f.Has2DAngle(in v))
			{
				base.DirectionReal = ((Vector3)(ref v)).normalized;
			}
			if (spell.siInfo.spellID == 11942)
			{
				if (TargetObject != null)
				{
					float distanceSq = Hero.Instance.Controller.GetDistanceSq((LocatableController)TargetObject);
					float castDistMax = XSpellPrototype.GetCastDistMax(spell, 1u);
					castDistMax = AutoState.Instance.CheckSpellcastDist(spell, castDistMax);
					if (distanceSq <= castDistMax * castDistMax)
					{
						uint spellSN = ++m_SpellSNSeed;
						GameSession.Instance.SendSpellCast((spellIdx >= 1) ? ((Hero.Instance.SpellPage - 1) * 10 + spellIdx) : spellIdx, spellSN, (TargetObject == null) ? default(ObjGUID) : TargetObject.Guid, Vector3_INVALID);
						return;
					}
					RunMoveToPosition(spell, TargetObject.PositionReal, delegate
					{
						//IL_006d: Unknown result type (might be due to invalid IL or missing references)
						uint spellSN5 = ++m_SpellSNSeed;
						GameSession.Instance.SendSpellCast((spellIdx >= 1) ? ((Hero.Instance.SpellPage - 1) * 10 + spellIdx) : spellIdx, spellSN5, (TargetObject == null) ? default(ObjGUID) : TargetObject.Guid, Vector3_INVALID);
					});
					return;
				}
				Vector3 val = base.PositionReal - spellLastPos;
				float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
				float castDistMax2 = XSpellPrototype.GetCastDistMax(spell, 1u);
				castDistMax2 = AutoState.Instance.CheckSpellcastDist(spell, castDistMax2);
				if (sqrMagnitude <= castDistMax2 * castDistMax2)
				{
					uint spellSN2 = ++m_SpellSNSeed;
					GameSession.Instance.SendSpellCast((spellIdx >= 1) ? ((Hero.Instance.SpellPage - 1) * 10 + spellIdx) : spellIdx, spellSN2, (TargetObject == null) ? default(ObjGUID) : TargetObject.Guid, spellLastPos);
					return;
				}
				RunMoveToPosition(spell, spellLastPos, delegate
				{
					//IL_0073: Unknown result type (might be due to invalid IL or missing references)
					uint spellSN5 = ++m_SpellSNSeed;
					GameSession.Instance.SendSpellCast((spellIdx >= 1) ? ((Hero.Instance.SpellPage - 1) * 10 + spellIdx) : spellIdx, spellSN5, (TargetObject == null) ? default(ObjGUID) : TargetObject.Guid, spellLastPos);
				});
			}
			else if (SpellMgr.Instance.ChekIsQingGong(spell.siInfo.spellID) || spell.siInfo.spellID == 11400 || spell.siInfo.spellID == 11955 || spell.siInfo.spellID == 11947 || spell.siInfo.spellID == 11956 || spell.siInfo.spellID == 11949 || spell.siInfo.spellID == 11951 || spell.siInfo.spellID == 11954 || spell.siInfo.spellID == 11923 || spell.siInfo.spellID == 11049 || spell.siInfo.spellID == 11061 || spell.siInfo.spellID == 11058)
			{
				uint spellSN3 = ++m_SpellSNSeed;
				GameSession.Instance.SendSpellCast((spellIdx >= 1) ? ((Hero.Instance.SpellPage - 1) * 10 + spellIdx) : spellIdx, spellSN3, (TargetObject == null) ? default(ObjGUID) : TargetObject.Guid, spellLastPos);
			}
			else
			{
				uint spellSN4 = ++m_SpellSNSeed;
				GameSession.Instance.SendSpellCast((spellIdx >= 1) ? ((Hero.Instance.SpellPage - 1) * 10 + spellIdx) : spellIdx, spellSN4, (TargetObject == null) ? default(ObjGUID) : TargetObject.Guid, Vector3_INVALID);
			}
		}
	}

	public void RunMoveToPosition(SpellPrototype spell, Vector3 pos, Action cb = null)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		float castDistBest = XSpellPrototype.GetCastDistBest(spell, 1u);
		castDistBest = AutoState.Instance.CheckSpellcastDist(spell, castDistBest);
		float num = castDistBest - 0.2f;
		if (num < 0f)
		{
			num = 0f;
		}
		AutoPath.Instance.RunMoveToPosition(pos, num, cb);
	}

	public override void ConfigComponent()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		base.ConfigComponent();
		if (IsFirstEnterPlayer)
		{
			base.MyHero.SendGetFirstEnterPack();
			m_locatable.AddAttrEventHandlerOfObj(this, myOnAttrDataChanged);
			m_TouchInput = new TouchInput();
			m_TouchInput.processGO = base.gameObject;
			m_TouchInput.playerController = this;
			m_TouchInput.MouseMoveRegion = new Vector2(0.25f, 0.5f);
			m_TouchInput.isShowJoy = true;
			m_TouchInput.Init();
			m_lastLevel = GetLocatable<Unit>().Level;
			m_TutorialComponent = base.gameObject.AddComponent<TutorialComponent>();
			m_TutorialComponent.EndHint();
			MainWindow.Instance.isManualfirstenter = true;
			GameState.Instance.isMonthlyRushRedDot = true;
			GameState.Instance.isFirstRushRedDot = true;
			IsFirstEnterPlayer = false;
			AddressableManager.Instance.Instantiate("spellJoy", base.gameObject, delegate(GameObject go)
			{
				//IL_0015: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				go.transform.Rotate(new Vector3(90f, 0f, 0f));
				go.transform.localPosition = Vector3.zero;
				tJoy = go.transform.GetChild(0);
				skillSprite = go;
			});
		}
		else
		{
			UpdateTeamControlTimer = 0f;
			m_ChoosedTargetId = ObjGUID.ObjGUID_NULL;
			m_bIsPressedCastSpellToChoosedTarget = false;
			m_nPressedCastSpellId = 0u;
			m_TouchInput.ResetInput();
		}
		Camera2DController.Instance?.SetFollowTarget(((Component)base.transform).gameObject);
		MapInfo.Type tID = (MapInfo.Type)GameState.Instance.TID;
		if (tID == MapInfo.Type.Story)
		{
			GameSession.Instance.SendStartStoryMode();
		}
		if (AutoAction.Instance.MoveToAction != null)
		{
			switch (AutoAction.Instance.MoveToAction.Continue4OnHeroPushToWorld())
			{
			case 0:
				OnMoveToActionFinished(isFinished: false);
				break;
			case 1:
				AutoWay.Instance.AdjustAutoWay4OnHeroPushToWorld();
				break;
			case 2:
				AutoAction.Instance.AutoWayCheck();
				break;
			case 3:
				AutoAction.Instance.MoveToAction.isPending = false;
				AutoAction.Instance.RunMoveToAction(AutoAction.Instance.MoveToAction);
				break;
			}
		}
	}

	public override void OnFinishedMove(bool isFinished)
	{
		base.OnFinishedMove(isFinished);
		GameSession.Instance.SendHeroMovePathStop(isKeepServerMoving: false);
		ChackChoosedTarget(ObjGUID.ObjGUID_NULL);
		AutoPath.Instance.TryTeleportInstanceByCoachman();
	}

	private void OnMoveToActionFinished(bool isFinished)
	{
		if (AutoAction.Instance.MoveToAction == null)
		{
			return;
		}
		if (!isFinished || !AutoAction.Instance.MoveToAction.IsStageReached())
		{
			AutoAction.Instance.MoveToAction.OnMoveFinished(isAllReached: false);
			AutoAction.Instance.ClearMoveToAction();
		}
		else if (AutoAction.Instance.MoveToAction.IsAllReached())
		{
			AutoAction.Instance.MoveToAction.OnMoveFinished(isAllReached: true);
			if (!AutoAction.Instance.MoveToAction.isPending)
			{
				AutoAction.Instance.ClearMoveToAction();
			}
		}
		base.MyHero.GetPathMoveComponent().GetMovePath().Clear();
	}

	public void BreakQuestAutoAction()
	{
		AutoQuest.Instance.StopAuto();
		AutoAction.Instance.ClearMoveToAction();
		m_MovementComponent.StopFindWay();
		AutoState.Instance.StopAutoCombat();
		BreakAutoCombat(endSpell: true, setAutoInternal: true);
		PauseAutoCombat();
		EndSpellCombo();
	}

	public void StartQuestSubmitPanel(ObjGUID objGuid, QuestLog pQuestLog, Action cb = null)
	{
	}

	public void StartQuestTooltipButton(QuestLog pQuestLog, int condIdx, Action cb, Func<bool> test)
	{
		uint questUniqueKey = AutoQuest.Instance.GetQuestUniqueKey();
		if (questUniqueKey != 0 && questUniqueKey == pQuestLog.GetQuestTypeID())
		{
			cb?.Invoke();
		}
	}

	public override bool CanAttack(LocatableController target)
	{
		return Hero.Instance.CanAttack(target.locatable());
	}

	public uint CastSpell(SpellPrototype pSpellProto, int spellIdx = -1, LocatableController pTargetControler = null, Vector3? tgtEffPos = null)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		if (spellIdx == -1)
		{
			spellIdx = (int)(0 - pSpellProto.siInfo.spellID);
		}
		if (Hero.Instance.IsDead())
		{
			return 0u;
		}
		if (pTargetControler != null)
		{
			Unit unit = pTargetControler.GetLocatable<Unit>();
			if (unit != null && unit.IsDead() && !pSpellProto.siInfo.spellFlags.isTargetDeadable)
			{
				return 0u;
			}
			Vector3 v = pTargetControler.PositionReal - base.PositionReal;
			if (vector3f.Has2DAngle(in v))
			{
				base.DirectionReal = ((Vector3)(ref v)).normalized;
			}
		}
		if (Hero.Instance.Controller.IsCastingSpell() && !AutoState.Instance.IsspecialID(pSpellProto))
		{
			return 0u;
		}
		uint num = ++m_SpellSNSeed;
		if (pSpellProto.siInfo.spellFlags.isExclusive)
		{
			SpellCasting.Instance.SetFgSpellSN(num);
		}
		GameSession.Instance.SendSpellCast(spellIdx, num, (pTargetControler != null) ? pTargetControler.Guid : default(ObjGUID), Vector3_INVALID);
		return num;
	}

	public void CastSpell(uint spellID, LocatableController pTargetControler = null, Vector3? tgtEffPos = null)
	{
		SpellPrototype spellPrototype = SpellMgr.Instance.GetSpellPrototype(spellID);
		if (spellPrototype != null)
		{
			CastSpell(spellPrototype, -1, pTargetControler, tgtEffPos);
		}
	}

	public void AddSpellCastStoped4SpellSN(Action<bool, SpellInterruptBy> actionCastStoped, uint spellSN)
	{
		if (!m_SpellCastStoped.ContainsKey((ulong)(long.MinValue + spellSN)))
		{
			m_SpellCastStoped.Add((ulong)(long.MinValue + spellSN), actionCastStoped);
			return;
		}
		Dictionary<ulong, Action<bool, SpellInterruptBy>> spellCastStoped = m_SpellCastStoped;
		ulong key = (ulong)(long.MinValue + spellSN);
		spellCastStoped[key] = (Action<bool, SpellInterruptBy>)Delegate.Combine(spellCastStoped[key], actionCastStoped);
	}

	public void AddSpellCastStoped4SpellInstGuid(Action<bool, SpellInterruptBy> actionCastStoped, ulong spellInstGuid)
	{
		if (!m_SpellCastStoped.ContainsKey(spellInstGuid))
		{
			m_SpellCastStoped.Add(spellInstGuid, actionCastStoped);
			return;
		}
		Dictionary<ulong, Action<bool, SpellInterruptBy>> spellCastStoped = m_SpellCastStoped;
		spellCastStoped[spellInstGuid] = (Action<bool, SpellInterruptBy>)Delegate.Combine(spellCastStoped[spellInstGuid], actionCastStoped);
	}

	public void OnSpellCastStoped(uint spellSN, ulong spellInstGuid, bool isCanceled, SpellInterruptBy interruptType)
	{
		if (spellSN != 0 && m_SpellCastStoped.ContainsKey((ulong)(long.MinValue + spellSN)))
		{
			m_SpellCastStoped[(ulong)(long.MinValue + spellSN)](isCanceled, interruptType);
			m_SpellCastStoped.Remove((ulong)(long.MinValue + spellSN));
		}
		if (spellInstGuid != 0L && m_SpellCastStoped.ContainsKey(spellInstGuid))
		{
			m_SpellCastStoped[spellInstGuid](isCanceled, interruptType);
			m_SpellCastStoped.Remove(spellInstGuid);
		}
	}

	public void ClearSpellCastStopeds()
	{
		m_SpellCastStoped.Clear();
	}

	public void FristEnterSitstateClean()
	{
		if (Hero.Instance.SitSpellInstGuid != 0)
		{
			Hero.Instance.SitSpellInstGuid = 0uL;
		}
	}

	public bool CastSitSpellAuto()
	{
		if (GameState.Instance.MapInfo.type == 9)
		{
			return false;
		}
		if (Hero.Instance.Controller.m_MovementComponent.AlreadyMove || AutoWay.Instance.IsAutoWay())
		{
			return false;
		}
		if (!Hero.Instance.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
		{
			Hero.Instance.Controller.CastSpell(11825u);
			return true;
		}
		return false;
	}

	public void CastRunStateSpell()
	{
		if (Hero.Instance.RunStateSpellInstGuid != 0)
		{
			GameSession.Instance.SendSpellInterrupt(Hero.Instance.RunStateSpellInstGuid);
		}
		else
		{
			Hero.Instance.Controller.CastSpell(50118u);
		}
	}

	public override bool IsCastingSpell(bool isIncludeChant = true)
	{
		if (SpellCasting.Instance.IsFgSpellCasting())
		{
			return true;
		}
		return base.IsCastingSpell(isIncludeChant);
	}

	public bool IsCanCastingMove()
	{
		SpellPrototype fgSpellProto = SpellCasting.Instance.getFgSpellProto();
		if (fgSpellProto != null && fgSpellProto.siInfo.spellFlags.isCastMovable)
		{
			return true;
		}
		return false;
	}

	public bool IsOutOfControl()
	{
		if (Hero.Instance.IsOutOfControl())
		{
			return true;
		}
		return false;
	}

	public void CheckNpcPosition()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<ObjGUID, LocatableController> item in AppGame.Instance.m_NpcDir)
		{
			UnitController unitController = item.Value as UnitController;
			Vector3 val = unitController.transform.position - base.PositionReal;
			if (((Vector3)(ref val)).magnitude <= 1.3f)
			{
				break;
			}
		}
	}

	static HeroController()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Vector3_INVALID = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
	}
}
