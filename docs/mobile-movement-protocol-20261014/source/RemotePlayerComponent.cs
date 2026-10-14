using UnityEngine;

public class RemotePlayerComponent : MonoBehaviour
{
	private float SMOOTH_TIME_FOR_PLAYER;

	private AnimationComponent m_AnimationComponent;

	private PlayerController m_PlayerController;

	private Player m_player;

	private float m_FlyUpSpeed;

	public float m_Gravity;

	private Vector3 m_smoothPos;

	private float m_predictTime;

	private bool m_bInSmooth;

	private Vector3 m_SpeedDir;

	private float m_Speed;

	private float m_lastPack;

	private float m_moveMaxTime;

	private CharacterController m_CharacterController;

	private long m_flySfxHandle;

	private const float s_MaxFallSpeed = -16f;

	private PlayerFlyState m_FlyState;

	public bool m_bFlying => m_FlyState != PlayerFlyState.OnGround;

	private void Awake()
	{
		m_CharacterController = ((Component)this).GetComponentInChildren<CharacterController>();
		m_predictTime = 8f;
		m_lastPack = Time.realtimeSinceStartup;
	}

	public void ConfigComponent(PlayerController playerController)
	{
		m_AnimationComponent = playerController.m_AnimationComponent;
		m_PlayerController = playerController;
		m_player = m_PlayerController.GetLocatable<Player>();
	}

	public void SetMoveGo(GameObject go)
	{
		if ((Object)(object)m_CharacterController == (Object)null)
		{
			m_CharacterController = go.GetComponentInChildren<CharacterController>();
		}
		if ((Object)(object)m_CharacterController != (Object)null)
		{
			((Collider)m_CharacterController).enabled = false;
		}
	}

	private void OnDestroy()
	{
		if (m_flySfxHandle != -1)
		{
			EffectManager.Instance.RemoveEffect(m_flySfxHandle);
		}
	}

	public void StopMove(bool enterstand = false)
	{
		m_bInSmooth = false;
		m_Speed = 0f;
		if (enterstand)
		{
			m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
		}
	}

	public float GetYSpeed()
	{
		if (!m_bFlying)
		{
			return 0f;
		}
		return m_FlyUpSpeed;
	}

	private void UpdateFlying()
	{
		if (m_bFlying)
		{
			m_FlyUpSpeed += (0f - m_Gravity) * AppGame.Instance.RealDeltaTime();
			if (m_FlyUpSpeed <= -16f)
			{
				m_FlyUpSpeed = -16f;
			}
			_ = m_FlyUpSpeed;
			_ = 0f;
		}
	}

	public void NetEndMove(Vector3 position, float angleY, bool enterState)
	{
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		m_bInSmooth = false;
		m_Speed = 0f;
		bool flag = false;
		uint nSpellId = m_PlayerController.GetLocatable<Unit>().m_nSpellId;
		if (nSpellId != 0 && SpellMgr.Instance.GetSpellPrototype(nSpellId, out var pSpellProto))
		{
			if (pSpellProto.siInfo.spellFlags.isCombo)
			{
				flag = true;
			}
			if (m_PlayerController.player.MountID != 0 && pSpellProto.siInfo.spellFlags.isMountCastable && pSpellProto.siInfo.spellFlags.isMountNecessary)
			{
				m_AnimationComponent.PlayMountAnim(STATE_ID.Normal_Stand);
			}
		}
		if (enterState && (!m_PlayerController.IsCastingSpell() | flag))
		{
			m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
		}
		m_PlayerController.SetPosition(position, isNeedCheckPhysics: true);
		m_PlayerController.SetDirection(Quaternion.Euler(new Vector3(0f, angleY, 0f)), isImmi: true);
	}

	public void EnterFlyingState(PlayerFlyState state, PlayerFlySubState subState)
	{
		m_FlyState = state;
		if (state == PlayerFlyState.OnGround)
		{
			if (m_flySfxHandle != -1)
			{
				EffectManager.Instance.RemoveEffect(m_flySfxHandle);
				m_flySfxHandle = -1L;
			}
			m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
		}
	}

	private void Update()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Unknown result type (might be due to invalid IL or missing references)
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = ((Component)this).transform.position;
		if (m_player.IsOutOfMove())
		{
			if (m_player is AutoPlayer)
			{
				if (m_player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_STALL) || m_player.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
				{
					StopMove();
				}
				else
				{
					StopMove(enterstand: true);
				}
			}
			else
			{
				StopMove(enterstand: true);
			}
		}
		bool flag = true;
		if (m_PlayerController.IsCastingSpell())
		{
			SpellPrototype pSpellProto = null;
			SpellMgr.Instance.GetSpellPrototype(m_player.m_nSpellId, out pSpellProto);
			if (pSpellProto == null || !pSpellProto.siInfo.spellFlags.isCastMovable)
			{
				return;
			}
			flag = false;
		}
		if (m_bInSmooth)
		{
			Vector3 val = m_smoothPos - ((Component)this).transform.position;
			m_moveMaxTime = SMOOTH_TIME_FOR_PLAYER + m_predictTime + AppGame.Instance.RealDeltaTime();
			float speed = ((Vector3)(ref val)).magnitude / m_moveMaxTime;
			m_Speed = speed;
			if (m_Speed == 10f)
			{
				m_moveMaxTime = ((Vector3)(ref val)).magnitude / 5f;
			}
			if ((m_FlyState == PlayerFlyState.OnGround) & flag)
			{
				m_AnimationComponent.EnterState(STATE_ID.Run);
			}
			m_bInSmooth = false;
		}
		if (m_Speed == 0f)
		{
			return;
		}
		m_moveMaxTime -= AppGame.Instance.RealDeltaTime();
		Vector3 val2 = m_smoothPos - ((Component)this).transform.position;
		m_SpeedDir = ((Vector3)(ref val2)).normalized;
		Vector3 val3 = m_Speed * m_SpeedDir * AppGame.Instance.RealDeltaTime();
		float num = GetYSpeed() * AppGame.Instance.RealDeltaTime();
		Vector3 val4 = default(Vector3);
		((Vector3)(ref val4))._002Ector(0f, num, 0f);
		val3 += val4;
		if (m_FlyState == PlayerFlyState.OnGround)
		{
			((Component)this).transform.position = ((Component)this).transform.position + new Vector3(0f, 0.1f, 0f);
		}
		MovementComponent.GetCharacterControllerMove(out var returnPos, m_CharacterController, val3);
		RaycastHit val5 = default(RaycastHit);
		if (Physics.Raycast(returnPos, new Vector3(0f, -1f, 0f), ref val5, 0.3f, AppGame.Instance.WalkableLayersMask))
		{
			returnPos = ((RaycastHit)(ref val5)).point;
		}
		m_PlayerController.SetPosition(returnPos, m_FlyState == PlayerFlyState.OnGround);
		val2 = ((Component)this).transform.position - m_smoothPos;
		float sqrMagnitude = ((Vector3)(ref val2)).sqrMagnitude;
		val2 = m_smoothPos - position;
		if (sqrMagnitude >= ((Vector3)(ref val2)).sqrMagnitude)
		{
			m_Speed = 0f;
			if ((m_FlyState == PlayerFlyState.OnGround) & flag)
			{
				m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
			}
		}
		if ((m_moveMaxTime < 0f) & flag)
		{
			m_Speed = 0f;
			m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
			m_SpeedDir = Vector3.zero;
		}
		Vector3 speedDir = m_SpeedDir;
		speedDir.y = 0f;
		if (speedDir != Vector3.zero)
		{
			((Vector3)(ref speedDir)).Normalize();
			m_PlayerController.SetDirection(Quaternion.LookRotation(speedDir), isImmi: true);
		}
	}

	private void UpdatePredictTime()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		if (realtimeSinceStartup - m_lastPack > 1f || realtimeSinceStartup - m_lastPack < 0.2f)
		{
			m_lastPack = realtimeSinceStartup;
			return;
		}
		if (realtimeSinceStartup - m_lastPack > m_predictTime)
		{
			m_predictTime += 0.02f;
		}
		else
		{
			m_predictTime -= 0.02f;
		}
		if (m_predictTime < 0.2f)
		{
			m_predictTime = 0.2f;
		}
		if (m_predictTime > 8.5f)
		{
			m_predictTime = 8.5f;
		}
	}

	private void PredictPosition(NetworkTransform networkdTransform, bool enterState)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if (m_PlayerController != null && m_PlayerController.IsCastingSpell())
		{
			SpellPrototype pSpellProto = null;
			SpellMgr.Instance.GetSpellPrototype(m_player.m_nSpellId, out pSpellProto);
			if (pSpellProto != null && pSpellProto.siInfo.spellFlags.isCastMovable)
			{
				enterState = false;
			}
		}
		if (networkdTransform.Speed != 0f || networkdTransform.SpeedY != 0f)
		{
			Vector3 position = networkdTransform.Position;
			Vector3 val = networkdTransform.Rotation * new Vector3(0f, 0f, 1f);
			Vector3 val2 = ((Component)this).transform.position - position;
			if (((Vector3)(ref val2)).magnitude > 3f)
			{
				((Component)this).transform.position = position;
			}
			m_smoothPos = position + m_predictTime * networkdTransform.Speed * val;
			m_FlyUpSpeed = networkdTransform.SpeedY;
			m_bInSmooth = true;
			if (enterState && m_AnimationComponent != null && networkdTransform.SpeedY == 0f)
			{
				m_AnimationComponent.EnterState(STATE_ID.Run);
			}
			else if (!enterState && m_PlayerController != null && m_PlayerController.IsCastingSpell() && m_player.MountID != 0)
			{
				m_AnimationComponent.PlayMountAnim(STATE_ID.Run);
			}
		}
		else
		{
			m_PlayerController.SetPosition(networkdTransform.Position, isNeedCheckPhysics: true);
			m_bInSmooth = false;
			m_Speed = 0f;
			if ((m_AnimationComponent != null) & enterState)
			{
				m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
				if (m_player.MountID != 0)
				{
					m_AnimationComponent.PlayMountAnim(STATE_ID.Normal_Stand);
				}
			}
		}
		UpdatePredictTime();
	}

	public void PredictMove(NetworkTransform networkdTransform, bool enterState)
	{
		PredictPosition(networkdTransform, enterState);
	}

	public RemotePlayerComponent()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		SMOOTH_TIME_FOR_PLAYER = 0.1f;
		m_Gravity = 9.8f;
		m_smoothPos = Vector3.zero;
		m_predictTime = 3f;
		m_SpeedDir = Vector3.zero;
		m_flySfxHandle = -1L;
		((MonoBehaviour)this)._002Ector();
	}
}
