using System.Collections;
using System.Collections.Generic;
using CodeShare;
using UnityEngine;
using UnityEngine.AI;

public class MovementComponent : MonoBehaviour
{
	public enum MOVE_MEHTOD
	{
		CHAR_CONTROL,
		CHAR_NAV,
		CHAR_CLONE
	}

	public Vector3 m_moveDis;

	private float m_lastSendTime;

	private float m_nextMoveTime;

	private CharacterController m_CharacterController;

	[HideInInspector]
	public Vector4 m_MoveData;

	public bool m_bSendImmd;

	public bool m_alreadyMoved;

	public bool m_enterState;

	public bool m_curStop;

	[HideInInspector]
	public MOVE_MEHTOD m_eMoveMethod;

	private AnimationComponent m_AnimationComponent;

	private PlayerController m_PlayerController;

	private bool _IsInTeleport;

	private float _TeleportInterp;

	private float _TeleportTime;

	private Vector3 m_TeleportDestPos;

	private Vector3 m_TeleportStartPos;

	private CRSpline m_InterSpline;

	private long m_jumpSfxHandle;

	private long m_flySfxHandle;

	private bool m_AnimFlyChange;

	private bool m_CameraChange;

	private float m_fCurDeltaTime;

	private Vector3 m_lastMoveDir;

	private bool isSendStop;

	public NavPathDest m_NavPathDest;

	public Hero MyHero { get; set; }

	public bool AlreadyMove
	{
		get
		{
			return m_alreadyMoved;
		}
		set
		{
			m_alreadyMoved = value;
		}
	}

	private bool CurStop
	{
		get
		{
			return m_curStop;
		}
		set
		{
			m_curStop = value;
		}
	}

	private float CURRENT_DELTA_TIME => m_fCurDeltaTime;

	public bool InAutoNaving()
	{
		return m_eMoveMethod == MOVE_MEHTOD.CHAR_NAV;
	}

	private void Awake()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		m_NavPathDest = new NavPathDest();
		m_NavPathDest.m_NavPath = new NavMeshPath();
	}

	public void ConfigComponent(MoveableController moveableController)
	{
		m_PlayerController = moveableController as PlayerController;
		m_AnimationComponent = m_PlayerController.m_AnimationComponent;
	}

	public void SetMoveGo(GameObject go)
	{
		m_CharacterController = go.GetComponent<CharacterController>();
		if ((Object)(object)m_CharacterController != (Object)null)
		{
			((Collider)m_CharacterController).enabled = false;
		}
	}

	private void OnEnable()
	{
		if ((Object)(object)m_CharacterController != (Object)null)
		{
			((Collider)m_CharacterController).enabled = false;
		}
	}

	private void OnDisable()
	{
		if ((Object)(object)m_CharacterController != (Object)null)
		{
			((Collider)m_CharacterController).enabled = false;
		}
	}

	public void Start()
	{
		m_nextMoveTime = 0f;
		AlreadyMove = false;
		CurStop = false;
		m_jumpSfxHandle = -1L;
	}

	public void SwitchMoveMethod(MOVE_MEHTOD method)
	{
		m_eMoveMethod = method;
		if (method == MOVE_MEHTOD.CHAR_NAV)
		{
			CameraController.Instance.SetCurFrameMoving();
		}
	}

	private void OnDestroy()
	{
		if (m_jumpSfxHandle != -1)
		{
			EffectManager.Instance.RemoveEffect(m_jumpSfxHandle);
		}
		if (m_flySfxHandle != -1)
		{
			EffectManager.Instance.RemoveEffect(m_flySfxHandle);
		}
	}

	public void EndTeleport()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (_IsInTeleport)
		{
			Hero.Instance.Controller.TeleportState = PlayerController.ETeleportState.Teleport_None;
			_IsInTeleport = false;
			((Component)this).transform.position = m_TeleportDestPos;
			int num = (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("RefractLayer"));
			RaycastHit val = default(RaycastHit);
			if (Physics.Raycast(((Component)this).transform.position + new Vector3(0f, 0.02f, 0f), new Vector3(0f, -1f, 0f), ref val, float.PositiveInfinity, num))
			{
				((Component)this).transform.position = ((RaycastHit)(ref val)).point;
			}
			_TeleportTime = 1f;
			_TeleportInterp = 0f;
			m_InterSpline = null;
			AlreadyMove = true;
			CurStop = true;
			NetSendInfo();
			Hero.Instance.Controller.m_TutorialComponent.EnableAllControl();
			EffectManager.Instance.RemoveEffect(m_jumpSfxHandle);
			m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
			m_AnimFlyChange = false;
			m_CameraChange = false;
			CameraController.Instance.SetType(CameraCtrlType.Camera_Follow);
		}
	}

	public void UpdateTeleportToPos()
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		if (!_IsInTeleport)
		{
			return;
		}
		float deltaTime = RealTime.deltaTime;
		if (_TeleportTime > 0f)
		{
			if (_TeleportInterp < 1f)
			{
				_TeleportInterp += deltaTime / _TeleportTime;
				_TeleportInterp = Mathf.Clamp(_TeleportInterp, 0f, 1f);
				((Component)this).transform.position = m_InterSpline.Interp(_TeleportInterp);
				Vector3 val = m_TeleportDestPos - m_TeleportStartPos;
				val.y = 0f;
				((Component)this).transform.rotation = Quaternion.LookRotation(((Vector3)(ref val)).normalized);
				if (!m_CameraChange && _TeleportInterp > 0.5f)
				{
					m_CameraChange = true;
					CameraController.Instance.SetType(CameraCtrlType.Camera_Follow);
				}
				if (_TeleportInterp >= 1f)
				{
					EndTeleport();
				}
			}
		}
		else
		{
			EndTeleport();
		}
	}

	public float GetRealSpeed()
	{
		return m_PlayerController.GetRealSpeed();
	}

	private void Update()
	{
		BiyueSpellMove();
		UpdateMove();
		UpdateTeleportToPos();
		NetSendInfo();
	}

	private void BiyueSpellMove()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (MyHero.Controller.bBiyueSpellMove)
		{
			if (m_moveDis == Vector3.zero)
			{
				SetMoveDis(m_PlayerController.DirectionReal * GetRealSpeed(), enterState: false);
			}
			m_AnimationComponent.PlayMountAnim(STATE_ID.Run);
		}
	}

	public static CollisionFlags GetCharacterControllerMove(out Vector3 returnPos, CharacterController characterController, Vector3 moveDis)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		((Collider)characterController).enabled = true;
		Vector3 val = (returnPos = ((Component)characterController).transform.position);
		CollisionFlags result = characterController.Move(moveDis);
		Vector3 position = ((Component)characterController).transform.position;
		((Component)characterController).transform.localPosition = Vector3.zero;
		Vector3 val2 = position - val;
		returnPos += val2;
		((Collider)characterController).enabled = false;
		((Component)characterController).transform.position = val;
		return result;
	}

	private void UpdateMove()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (m_PlayerController == null)
		{
			return;
		}
		m_fCurDeltaTime = AppGame.Instance.RealDeltaTime();
		if (m_moveDis != Vector3.zero)
		{
			if (m_eMoveMethod == MOVE_MEHTOD.CHAR_NAV)
			{
				Vector3 val = m_moveDis;
				val.y = 0f;
				((Vector3)(ref val)).Normalize();
				val *= CURRENT_DELTA_TIME * m_PlayerController.GetRealSpeed();
				_UpdateMove(val);
				m_moveDis = Vector3.zero;
				return;
			}
			Player locatable = m_PlayerController.GetLocatable<Player>();
			if (!locatable.HasMoveOwnership4Frame() || !locatable.CanSyncPosition2Server() || locatable.IsOutOfMove())
			{
				return;
			}
			if (locatable.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO))
			{
				if (AutoCombat.Instance.mAutoCombat)
				{
					AutoCombat.Instance.mAutoCombatStop = true;
				}
				if (m_PlayerController.IsCastingSpell())
				{
					uint nSpellId = locatable.m_nSpellId;
					if (nSpellId != 0 && SpellMgr.Instance.GetSpellPrototype(nSpellId, out var pSpellProto) && !pSpellProto.siInfo.spellFlags.isCastMovable && m_moveDis != Vector3.zero)
					{
						m_moveDis = Vector3.zero;
					}
				}
			}
			float moveDeltaTime = locatable.GetMoveDeltaTime();
			Vector3 moveDist = m_moveDis * moveDeltaTime;
			_UpdateMove(moveDist);
			if (locatable.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO))
			{
				if (!m_PlayerController.IsCastingSpell() && m_PlayerController.m_AnimationComponent.isAllStandState() && !m_PlayerController.m_AnimationComponent.IsMovingAnimState())
				{
					m_PlayerController.m_AnimationComponent.EnterState(STATE_ID.Run);
				}
				MoveProver.Instance.AppendPathFrag(m_PlayerController.PositionReal, m_PlayerController.DirectionReal, moveDeltaTime);
			}
		}
		else
		{
			Player locatable2 = m_PlayerController.GetLocatable<Player>();
			if (locatable2.HasMoveOwnership4Frame() && locatable2.CanSyncPosition2Server() && !locatable2.IsOutOfMove() && locatable2.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO) && AutoCombat.Instance.mAutoCombat && AutoCombat.Instance.mAutoCombatStop)
			{
				AutoCombat.Instance.mAutoCombatStop = false;
				AutoCombat.Instance.SetautoCombatPos();
			}
		}
	}

	public void RefreshSpeed(float speed)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (m_moveDis != Vector3.zero)
		{
			m_moveDis = ((Vector3)(ref m_moveDis)).normalized * speed;
		}
	}

	public void ClearStatus()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_moveDis = Vector3.zero;
	}

	public void OnEnterWater()
	{
	}

	private bool IsCollision(Vector3 pos)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		float num = 0.3f;
		Vector3 val = Hero.Instance.Controller.m_MeshObject.transform.forward * num;
		RaycastHit val2 = default(RaycastHit);
		if (Physics.Raycast(pos, val, ref val2, num) && ((Component)((RaycastHit)(ref val2)).collider).gameObject.layer == AppGame.Instance.CollisionLayer)
		{
			return true;
		}
		return false;
	}

	private void _UpdateMove(Vector3 moveDist)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		if (moveDist.x != 0f || moveDist.z != 0f)
		{
			AlreadyMove = true;
			CurStop = false;
		}
		if (m_eMoveMethod != MOVE_MEHTOD.CHAR_NAV && AlreadyMove)
		{
			Vector3 dir = moveDist;
			dir.y = 1f;
			((Vector3)(ref dir)).Normalize();
			m_PlayerController.SetDirection(dir, isImmi: true);
		}
		Vector3 position = ((Component)this).transform.position;
		int navAreaMask = Hero.Instance.NavAreaMask;
		NavMeshHit val = default(NavMeshHit);
		if (NavMesh.Raycast(position, position + moveDist, ref val, navAreaMask))
		{
			moveDist = Vector3.ProjectOnPlane(moveDist, ((NavMeshHit)(ref val)).normal);
		}
		Vector3 returnPos;
		if (IsCollision(position))
		{
			returnPos = position;
		}
		else
		{
			GetCharacterControllerMove(out returnPos, m_CharacterController, moveDist);
			if (!NavMesh.SamplePosition(returnPos, ref val, 1f, navAreaMask) || !vector3f.Is2DZero(returnPos - ((NavMeshHit)(ref val)).position))
			{
				returnPos = position;
			}
		}
		RaycastHit val2 = default(RaycastHit);
		if (Physics.Raycast(returnPos + new Vector3(0f, 0.1f, 0f), new Vector3(0f, -1f, 0f), ref val2, float.PositiveInfinity, AppGame.Instance.WalkableLayersMask))
		{
			SetPosition(((RaycastHit)(ref val2)).point, isNeedCheckPhysics: false);
		}
		else
		{
			SetPosition(returnPos, isNeedCheckPhysics: false);
		}
		m_lastMoveDir = ((Component)this).transform.position - position;
		m_PlayerController.UpdateSpellHintOnPlayerMove();
	}

	private void SetPosition(Vector3 pos, bool isNeedCheckPhysics)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if ((bool)m_PlayerController)
		{
			m_PlayerController.SetPosition(pos, isNeedCheckPhysics);
		}
		else
		{
			((Component)this).transform.position = pos;
		}
	}

	public void SetMoveDis(Vector3 vec3, bool enterState)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		m_moveDis = vec3;
		if (m_moveDis != Vector3.zero)
		{
			Player locatable = m_PlayerController.GetLocatable<Player>();
			if (locatable.IsType(ObjectDef.OBJECT_TYPE.TYPE_HERO))
			{
				AutoState.Instance.m_IsStillAttack = false;
				if (AutoCombat.Instance.mAutoCombat)
				{
					AutoCombat.Instance.mAutoCombatStop = true;
				}
			}
			if (enterState)
			{
				m_AnimationComponent.EnterState(STATE_ID.Run);
			}
			else if (SpellCasting.Instance.IsFgSpellCasting())
			{
				SpellPrototype fgSpellProto = SpellCasting.Instance.getFgSpellProto();
				if (fgSpellProto != null && fgSpellProto.siInfo.spellFlags.isMountCastable && fgSpellProto.siInfo.spellFlags.isMountNecessary && locatable.MountID != 0)
				{
					m_AnimationComponent.PlayMountAnim(STATE_ID.Run);
				}
			}
			AlreadyMove = true;
			CurStop = false;
			if (m_PlayerController != null && (Object)(object)CameraController.Instance != (Object)null && m_PlayerController.MyHero == Hero.Instance && Hero.Instance.IsIn3DCameraMap() && Hero.Instance.IsNeedAutoWayCheck())
			{
				CameraController.Instance.SetCurFrameMoving();
			}
			return;
		}
		if (enterState)
		{
			m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
			if (m_PlayerController.GetLocatable<Player>().MountID != 0)
			{
				m_AnimationComponent.PlayMountAnim(STATE_ID.Normal_Stand);
			}
			m_enterState = true;
		}
		else
		{
			if (m_PlayerController.GetLocatable<Player>().MountID != 0)
			{
				m_AnimationComponent.PlayMountAnim(STATE_ID.Normal_Stand);
			}
			m_enterState = false;
		}
		AlreadyMove = true;
		m_bSendImmd = true;
		CurStop = true;
		if (m_PlayerController != null)
		{
			m_PlayerController.ChackChoosedTarget(ObjGUID.ObjGUID_NULL);
		}
	}

	public void NetSendInfo()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		if (!AlreadyMove || !Hero.Instance.CanSyncPosition2Server() || MyHero.Controller.TeleportState == PlayerController.ETeleportState.Teleport_Request || MyHero.Controller.TeleportState == PlayerController.ETeleportState.Teleport_Start)
		{
			return;
		}
		bool flag = true;
		Quaternion rotation = ((Component)this).transform.rotation;
		float y = ((Quaternion)(ref rotation)).eulerAngles.y;
		if (((Vector3)(ref m_lastMoveDir)).sqrMagnitude > 0f)
		{
			Quaternion val = Quaternion.LookRotation(m_lastMoveDir);
			flag = ((Quaternion)(ref val)).eulerAngles.y != ((Vector4)(ref m_MoveData))[3];
			Vector3 lastMoveDir = m_lastMoveDir;
			lastMoveDir.y = 0f;
			if (((Vector3)(ref lastMoveDir)).sqrMagnitude > 0f)
			{
				((Vector3)(ref lastMoveDir)).Normalize();
				Quaternion val2 = Quaternion.LookRotation(lastMoveDir);
				y = ((Quaternion)(ref val2)).eulerAngles.y;
			}
		}
		if (CurStop)
		{
			flag = true;
		}
		if (!m_bSendImmd)
		{
			Vector4 moveData = m_MoveData;
			Vector3 position = ((Component)this).transform.position;
			rotation = ((Component)this).transform.rotation;
			if (CheckSameFloat(moveData, position, ((Quaternion)(ref rotation)).eulerAngles))
			{
				return;
			}
		}
		if (!m_bSendImmd && (!flag || !(Time.realtimeSinceStartup - m_lastSendTime > 0.2f)) && !(Time.realtimeSinceStartup > m_nextMoveTime))
		{
			return;
		}
		if (GameState.Instance.MapInfo != null && GameState.Instance.MapInfo.type == 4)
		{
			m_nextMoveTime = Time.realtimeSinceStartup + 1f;
		}
		else
		{
			m_nextMoveTime = Time.realtimeSinceStartup + 1f;
		}
		m_lastSendTime = Time.realtimeSinceStartup;
		m_MoveData.x = ((Component)this).transform.position.x;
		m_MoveData.y = ((Component)this).transform.position.y;
		m_MoveData.z = ((Component)this).transform.position.z;
		m_MoveData.w = y;
		if (MyHero != null)
		{
			if (!CurStop)
			{
				isSendStop = true;
				AutoState.Instance.autoCombatState = AutoState.AutoCombatState.Pause;
				GameSession.Instance.SendPlayerMovementSync(CurStop, m_enterState);
			}
			else if (isSendStop)
			{
				GameSession.Instance.SendPlayerMovementStop(m_enterState);
				isSendStop = false;
			}
		}
		if (!m_enterState)
		{
			m_enterState = true;
		}
		m_bSendImmd = false;
		AlreadyMove = false;
		CurStop = false;
	}

	private bool CheckSameFloat(Vector4 MoveData, Vector3 vPos, Vector3 vDir)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (MoveData.x - vPos.x == 0f && MoveData.y - vPos.y == 0f && MoveData.z - vPos.z == 0f)
		{
			return MoveData.w - vDir.y == 0f;
		}
		return false;
	}

	public bool CheckPathWithCollision(Vector3 startPos, ref List<Vector3> pathList, float remainDistance)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		if (pathList.Count == 0)
		{
			return false;
		}
		Vector3 val = pathList[0] - startPos;
		float magnitude = ((Vector3)(ref val)).magnitude;
		if (magnitude == 0f)
		{
			pathList.Clear();
			return true;
		}
		((Vector3)(ref val)).Normalize();
		RaycastHit val2 = default(RaycastHit);
		if (Physics.Raycast(new Ray(startPos, val), ref val2, magnitude, 1 << LayerMask.NameToLayer("WallLayer")))
		{
			pathList.Clear();
			pathList.Add(((RaycastHit)(ref val2)).point + ((RaycastHit)(ref val2)).normal * 0.75f);
			return true;
		}
		for (int i = 1; i < pathList.Count; i++)
		{
			val = pathList[i] - pathList[i - 1];
			magnitude = ((Vector3)(ref val)).magnitude;
			if (magnitude == 0f)
			{
				return true;
			}
			((Vector3)(ref val)).Normalize();
			if (Physics.Raycast(new Ray(pathList[i - 1], val), ref val2, magnitude, 1 << LayerMask.NameToLayer("WallLayer")))
			{
				pathList[i] = ((RaycastHit)(ref val2)).point + ((RaycastHit)(ref val2)).normal * 0.75f;
				if (i < pathList.Count - 1)
				{
					pathList.RemoveRange(i + 1, pathList.Count - i - 1);
				}
				return true;
			}
		}
		return false;
	}

	public bool AutoFindWay(MoveToAction autoAction)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!AutoFindWay(autoAction.questNavData.tgtPos, autoAction.questNavData.keepDist))
		{
			return TeleportNavMeshAndAutoFindWay(autoAction.questNavData.tgtPos, autoAction.questNavData.keepDist);
		}
		Vector3 val = autoAction.questNavData.tgtPos - m_PlayerController.PositionReal;
		if (((Vector3)(ref val)).sqrMagnitude >= 25f)
		{
			Hero.Instance.Controller.RideMountInClient();
		}
		return true;
	}

	public bool AutoFindWay(Vector3 dest, float remainDistance)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Invalid comparison between Unknown and I4
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		if (m_PlayerController.IsDead())
		{
			return false;
		}
		if (_IsInTeleport)
		{
			return false;
		}
		Vector3 val = ((Component)this).transform.position - dest;
		float sqrMagnitude = ((Vector3)(ref val)).sqrMagnitude;
		if (sqrMagnitude <= remainDistance * remainDistance || (remainDistance == 0f && sqrMagnitude < 0.25f))
		{
			StopFindWay();
			return true;
		}
		val = m_NavPathDest.DestPos - dest;
		if (((Vector3)(ref val)).sqrMagnitude < remainDistance * remainDistance)
		{
			return true;
		}
		m_NavPathDest.Clear();
		if (NavMesh.CalculatePath(((Component)this).transform.position, dest, -1, m_NavPathDest.m_NavPath))
		{
			for (int i = 1; i < m_NavPathDest.m_NavPath.corners.Length; i++)
			{
				m_NavPathDest.m_pathList.Add(m_NavPathDest.m_NavPath.corners[i]);
			}
			if ((int)m_NavPathDest.m_NavPath.status == 1)
			{
				Vector3 val2 = m_NavPathDest.m_NavPath.corners[m_NavPathDest.m_NavPath.corners.Length - 1];
				m_NavPathDest.m_NavPath.ClearCorners();
				if (!NavMesh.CalculatePath(val2, dest, -1, m_NavPathDest.m_NavPath) || (int)m_NavPathDest.m_NavPath.status != 0)
				{
					m_NavPathDest.Clear();
					return false;
				}
				for (int j = 1; j < m_NavPathDest.m_NavPath.corners.Length; j++)
				{
					m_NavPathDest.m_pathList.Add(m_NavPathDest.m_NavPath.corners[j]);
				}
			}
			if (m_NavPathDest.m_pathList.Count == 0)
			{
				return false;
			}
			if (remainDistance > 0f)
			{
				if (m_NavPathDest.m_pathList.Count == 1)
				{
					Vector3 val3 = m_NavPathDest.m_pathList[0] - m_PlayerController.transform.position;
					m_NavPathDest.m_pathList[0] = m_NavPathDest.m_pathList[0] - ((Vector3)(ref val3)).normalized * remainDistance;
					remainDistance = 0f;
				}
				else
				{
					for (int num = m_NavPathDest.m_pathList.Count - 1; num > 0; num--)
					{
						Vector3 val4 = m_NavPathDest.m_pathList[num] - m_NavPathDest.m_pathList[num - 1];
						float num2 = remainDistance - ((Vector3)(ref val4)).magnitude;
						if (num2 < 0f)
						{
							m_NavPathDest.m_pathList[num] = m_NavPathDest.m_pathList[num] - ((Vector3)(ref val4)).normalized * remainDistance;
							break;
						}
						m_NavPathDest.m_pathList.RemoveAt(num);
						remainDistance = num2;
					}
				}
			}
			if (m_NavPathDest.m_pathList.Count == 0)
			{
				StopFindWay();
				return true;
			}
			CheckPathWithCollision(((Component)this).transform.position, ref m_NavPathDest.m_pathList, remainDistance);
			if (m_NavPathDest.m_pathList.Count == 0)
			{
				return false;
			}
			m_NavPathDest.DestPos = dest;
			m_NavPathDest.RemainDistance = remainDistance;
			m_PlayerController.MovePath(m_NavPathDest.m_pathList, m_PlayerController.GetRealSpeed(), remainDistance, STATE_ID.Run);
			SwitchMoveMethod(MOVE_MEHTOD.CHAR_NAV);
			return true;
		}
		return false;
	}

	private bool TeleportNavMeshAndAutoFindWay(Vector3 dest, float remainDistance)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (XMapInfo.IsInstance(GameState.Instance.MapInfo))
		{
			return false;
		}
		NavMeshHit val = default(NavMeshHit);
		if (NavMesh.SamplePosition(((Component)this).gameObject.transform.position, ref val, 200f, -1))
		{
			if (((Component)this).gameObject.transform.position.x == ((NavMeshHit)(ref val)).position.x && ((Component)this).gameObject.transform.position.z == ((NavMeshHit)(ref val)).position.z)
			{
				return false;
			}
			Vector3 val2 = ((NavMeshHit)(ref val)).position - ((Component)this).transform.position;
			val2.y = 0f;
			val2 = ((Vector3)(ref val2)).normalized;
			m_PlayerController.SetDirection(Quaternion.FromToRotation(Vector3.forward, val2), isImmi: true);
			m_PlayerController.SetPosition(((NavMeshHit)(ref val)).position, isNeedCheckPhysics: true);
			((MonoBehaviour)this).StartCoroutine(WaitNextFrame(dest, remainDistance));
			return true;
		}
		PromptBoxMgr.Instance.PopBubbleMessage(DataManager.GetTextById(400001165uL));
		return false;
	}

	private IEnumerator WaitNextFrame(Vector3 dest, float remainDistance)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		yield return WaitFunc.waitForEndFrame;
		AutoFindWay(dest, remainDistance);
	}

	public void StopFindWay()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (m_eMoveMethod == MOVE_MEHTOD.CHAR_NAV)
		{
			m_NavPathDest.Clear();
			SwitchMoveMethod(MOVE_MEHTOD.CHAR_CONTROL);
			m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
			m_PlayerController.m_eMoveType = MoveableController.MoveType.MT_IN_CONTROL;
			m_moveDis = Vector3.zero;
		}
	}

	public MovementComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		m_MoveData = Vector4.zero;
		m_enterState = true;
		_TeleportTime = 1f;
		m_jumpSfxHandle = -1L;
		m_flySfxHandle = -1L;
		m_fCurDeltaTime = 0.03f;
		m_lastMoveDir = Vector3.zero;
		isSendStop = true;
		m_NavPathDest = new NavPathDest();
		((MonoBehaviour)this)._002Ector();
	}
}
