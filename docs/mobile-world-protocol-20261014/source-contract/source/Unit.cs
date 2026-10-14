using System;
using System.Collections.Generic;
using UnityEngine;

public class Unit : Locatable
{
	public uint m_nSpellId;

	public bool m_isCastSpell;

	protected float m_SpellGoTime;

	private readonly AnimMoveComponent m_AnimMoveComponent;

	private readonly PathMoveComponent m_PathMoveComponent;

	private readonly SmoothMoveComponent m_SmoothMoveComponent;

	private bool m_isPathMoveStateRuning;

	private bool m_isMoveDirty;

	protected CharPrototype m_pProto;

	protected bool m_isDead;

	protected bool m_isInCombat;

	public Dictionary<uint, SpellPrototype> m_replaceSpells = new Dictionary<uint, SpellPrototype>();

	private readonly Dictionary<uint, BuffDataInfo> m_allSpellBuffs = new Dictionary<uint, BuffDataInfo>();

	private readonly Dictionary<ulong, List<KeyValuePair<uint, BuffDataInfo>>> m_allGroupSpellBuffs = new Dictionary<ulong, List<KeyValuePair<uint, BuffDataInfo>>>();

	private readonly Dictionary<ObjectDef.AURA_STATE, GameObject> m_allAbnormalStateBuffs = new Dictionary<ObjectDef.AURA_STATE, GameObject>();

	public ObjectGhost m_Ghost;

	private static SpellModifierInfo m_defSpellModifierInfo = new SpellModifierInfo();

	protected readonly Dictionary<uint, SpellModifierInfo> m_spellModifierInfos = new Dictionary<uint, SpellModifierInfo>();

	private ulong mSitSpellInstGuid;

	private ulong mRunStateSpellInstGuid;

	public bool IsInCombat => m_isInCombat;

	public long HP => GetS64Value(3u);

	public long MaxHP => GetS64Value(4u);

	public long MP => GetS64Value(5u);

	public long MaxMP => GetS64Value(6u);

	public long AP => GetS64Value(11u);

	public long MaxAP => GetS64Value(12u);

	public float HpPerc => (float)HP / (float)MaxHP;

	public int Level => GetS32Value(4u);

	public int NavAreaMask => ~((MapState.Instance.GetNavPhysicsFlags() & ~GetNavIngorePhysicsFlags()) | GetNavPhysicsFlags());

	public ulong SitSpellInstGuid
	{
		get
		{
			return mSitSpellInstGuid;
		}
		set
		{
			mSitSpellInstGuid = value;
		}
	}

	public ulong RunStateSpellInstGuid
	{
		get
		{
			return mRunStateSpellInstGuid;
		}
		set
		{
			mRunStateSpellInstGuid = value;
		}
	}

	public Unit(ObjectDef.OBJECT_TYPE objType)
		: base(objType)
	{
		m_AnimMoveComponent = new AnimMoveComponent(this);
		m_PathMoveComponent = new PathMoveComponent(this);
		m_SmoothMoveComponent = new SmoothMoveComponent(this);
	}

	public uint GetEntry()
	{
		return m_pProto.charTypeId;
	}

	public CharPrototype GetProto()
	{
		return m_pProto;
	}

	public AnimMoveComponent GetAnimMoveComponent()
	{
		return m_AnimMoveComponent;
	}

	public PathMoveComponent GetPathMoveComponent()
	{
		return m_PathMoveComponent;
	}

	public SmoothMoveComponent GetSmoothMoveComponent()
	{
		return m_SmoothMoveComponent;
	}

	public bool IsDead()
	{
		return m_isDead;
	}

	public void SetIsDead(bool isDead)
	{
		m_isDead = isDead;
	}

	public void SetIsInCombat(bool isInCombat)
	{
		m_isInCombat = isInCombat;
	}

	public ushort GetNavPhysicsFlags()
	{
		return (ushort)GetS32Value(14u);
	}

	public ushort GetNavIngorePhysicsFlags()
	{
		return (ushort)GetS32Value(15u);
	}

	public void SetIsCastSpell(bool enable, uint spellID)
	{
		if (m_isCastSpell == enable)
		{
			m_nSpellId = spellID;
			return;
		}
		m_isCastSpell = enable;
		m_nSpellId = spellID;
		SpellMgr.Instance.GetSpellPrototype(spellID, out var pSpellProto);
		if (!enable || pSpellProto == null)
		{
			return;
		}
		SpellLevelInfo sliInfo = pSpellProto.sliList[0].sliInfo;
		uint num = 0u;
		uint[] spellStageTime = sliInfo.spellStageTime;
		foreach (uint num2 in spellStageTime)
		{
			num += num2;
		}
		uint num3 = num - sliInfo.spellStageTime[0] - sliInfo.spellStageTime[1];
		if (num3 != 0)
		{
			m_SpellGoTime = (float)num3 / 1000f;
			if (num3 == 0 && m_isCastSpell)
			{
				m_isCastSpell = false;
			}
		}
	}

	private void UpdateIsCastingSpell(float updateTime)
	{
		if (m_isCastSpell && m_SpellGoTime > 0f)
		{
			m_SpellGoTime -= updateTime;
			if (m_SpellGoTime <= 0f)
			{
				m_SpellGoTime = 0f;
				m_isCastSpell = false;
			}
		}
	}

	public virtual void Update(float updateTime)
	{
		UpdateIsCastingSpell(updateTime);
	}

	public override void ReadFromCreatePacket(NetPacket recvPacket)
	{
		base.ReadFromCreatePacket(recvPacket);
		recvPacket.Read(out uint value);
		m_pProto = DBMgr.Instance.tblCharPrototype.GetEntry(value);
		m_NM = TextMgr.GetCharName(value);
		recvPacket.Read(out m_isDead);
		recvPacket.Read(out m_isInCombat);
		if (m_isDead)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.UNIT_DEAD, base.Guid);
		}
		m_PathMoveComponent.ReadFromCreatePacket(recvPacket);
		ReadFromCreateSpellBuffInfosPacket(recvPacket);
		ReadFromCreateSpellCooldownInfosPacket(recvPacket);
	}

	public void ReadFromCreateSpellBuffInfosPacket(NetPacket recvPacket)
	{
		recvPacket.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			recvPacket.Read(out uint value2);
			BuffDataInfo buffDataInfo = new BuffDataInfo();
			buffDataInfo.FromPacket(recvPacket);
			AddBuffDataInfo(value2, buffDataInfo);
		}
	}

	public void ReadFromCreateSpellCooldownInfosPacket(NetPacket recvPacket)
	{
		for (uint num = 0u; num < 3; num++)
		{
			recvPacket.Read(out ushort value);
			for (ushort num2 = 0; num2 < value; num2++)
			{
				recvPacket.Read(out uint value2);
				SpellCooldownInfo spellCooldownInfo = default(SpellCooldownInfo);
				spellCooldownInfo.Load(recvPacket);
				CoolDownMgr.Instance.AddCoolDown(num, value2, spellCooldownInfo);
			}
		}
	}

	public void ReadFromCreateSpellModifierInfosPacket(NetPacket recvPacket)
	{
		recvPacket.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			recvPacket.Read(out uint value2);
			SpellModifierInfo spellModifierInfo = new SpellModifierInfo();
			spellModifierInfo.Load(recvPacket);
			AddSpellModifier(value2, spellModifierInfo);
		}
	}

	public void ReadFromAllReplaceSpells(NetPacket recvPacket)
	{
		recvPacket.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			recvPacket.Read(out uint _);
			recvPacket.Read(out uint _);
			recvPacket.Read(out uint _);
		}
	}

	private void UpdateOneGroupSpellBuffDescArgs(ulong buffID)
	{
		if (!m_allGroupSpellBuffs.TryGetValue(buffID, out var value))
		{
			return;
		}
		BuffDataInfo value2 = value[0].Value;
		value2.nBuffCount = value.Count;
		if (value2.nBuffCount == 1 || value2.pLEProto.descArgs == null)
		{
			value2.descArgs = null;
			return;
		}
		if (value2.descArgs == null)
		{
			value2.descArgs = new List<double>(value2.pLEProto.descArgs);
		}
		else
		{
			value2.descArgs.Clear();
			value2.descArgs.AddRange(value2.pLEProto.descArgs);
		}
		int i = 1;
		for (int nBuffCount = value2.nBuffCount; i < nBuffCount; i++)
		{
			List<double> descArgs = value[i].Value.pLEProto.descArgs;
			int num = Math.Min(value2.descArgs.Count, descArgs.Count);
			for (int j = 0; j < num; j++)
			{
				value2.descArgs[j] += descArgs[j];
			}
		}
	}

	private void OnAddBuffDataInfo(uint key, BuffDataInfo buffData)
	{
		if (TeamMgr.Instance.m_heroTeam != null && TeamMgr.Instance.m_heroTeam.m_leader.m_guid == base.Guid && Hero.Instance.Guid != base.Guid)
		{
			int num = PlayerPrefs.GetInt(string.Concat("skillId", Hero.Instance.Guid, buffData.spellID), 0);
			_ = buffData.spellID;
			_ = num;
		}
	}

	public void AddBuffDataInfoState(uint key, BuffDataInfo buffData)
	{
		if (m_allSpellBuffs.ContainsKey(key))
		{
			m_allSpellBuffs[key] = buffData;
		}
		else
		{
			m_allSpellBuffs.Add(key, buffData);
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.UPDATE_AURA_BUFF, 0uL, base.Guid);
	}

	public void RemoveBuffDataInfoState(uint key)
	{
		if (m_allSpellBuffs.ContainsKey(key))
		{
			m_allSpellBuffs.Remove(key);
			MPEventManager.Instance.AddNewEvent(MPETypes.UPDATE_AURA_BUFF, 0uL, base.Guid);
		}
	}

	public void AddBuffDataInfo(uint key, BuffDataInfo buffData, bool isFromCreatePacket = false)
	{
		if (m_allSpellBuffs.ContainsKey(key))
		{
			m_allSpellBuffs[key] = buffData;
		}
		else
		{
			m_allSpellBuffs.Add(key, buffData);
		}
		ulong num = SpellDef.BuffID(buffData.spellID, buffData.effectIndex);
		if (!m_allGroupSpellBuffs.TryGetValue(num, out var value))
		{
			m_allGroupSpellBuffs.Add(num, value = new List<KeyValuePair<uint, BuffDataInfo>>());
		}
		buffData.surplustime /= 1000uL;
		buffData.surplustime += (ulong)AppTime.Instance.RealServerTime;
		value.Add(new KeyValuePair<uint, BuffDataInfo>(key, buffData));
		if (value.Count > 1)
		{
			UpdateOneGroupSpellBuffDescArgs(num);
		}
		if (!isFromCreatePacket && (!buffData.pLEProto.isOptimizeSfx || value.Count == 1))
		{
			PlaySpellBuff(key, buffData);
		}
		OnAddBuffDataInfo(key, buffData);
		MPEventManager.Instance.AddNewEvent(MPETypes.UPDATE_AURA_BUFF, 0uL, base.Guid);
	}

	public void RemoveBuffDataInfo(uint key, out BuffDataInfo buffData)
	{
		if (!m_allSpellBuffs.TryGetValue(key, out buffData))
		{
			return;
		}
		m_allSpellBuffs.Remove(key);
		ulong num = SpellDef.BuffID(buffData.spellID, buffData.effectIndex);
		if (m_allGroupSpellBuffs.TryGetValue(num, out var value))
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (value[i].Key != key || i < 0)
				{
					continue;
				}
				value.RemoveAt(i);
				if (value.Count != 0)
				{
					if (value.Count > 1)
					{
						UpdateOneGroupSpellBuffDescArgs(num);
					}
					if (buffData.sfxHandle != -1 && buffData.pLEProto.isOptimizeSfx)
					{
						Utils.Swap(ref buffData.sfxHandle, ref value[0].Value.sfxHandle);
					}
				}
				else
				{
					m_allGroupSpellBuffs.Remove(num);
				}
			}
		}
		GetController<UnitController>().m_spellEffectComponent.RemoveSpellEffectId(buffData.spellID, buffData.effectIndex);
		MPEventManager.Instance.AddNewEvent(MPETypes.UPDATE_AURA_BUFF, 0uL, base.Guid);
	}

	public void UpdateBuffTime(uint key, ulong duration)
	{
		if (m_allSpellBuffs.TryGetValue(key, out var value))
		{
			value.SetSurplusTime(duration);
			if (!value.pLEProto.isOptimizeSfx)
			{
				PlaySpellBuff(key, value);
			}
			MPEventManager.Instance.AddNewEvent(MPETypes.UPDATE_AURA_BUFF, 0uL, base.Guid);
		}
	}

	public void UpdateBuffExtra(uint key, NetPacket pck)
	{
		if (!m_allSpellBuffs.TryGetValue(key, out var value))
		{
			return;
		}
		while (!pck.IsReadableEmpty())
		{
			pck.Read(out int value2);
			switch ((SyncBuffExtra)value2)
			{
			case SyncBuffExtra.AttrMultiple:
				pck.Read(out value.fAttrMultiple);
				break;
			case SyncBuffExtra.DescArgs:
			{
				List<double> list2 = new List<double>();
				while (!pck.IsReadableEmpty())
				{
					pck.Read(out double value4);
					list2.Add(value4);
				}
				value.SetDescArgs(list2);
				break;
			}
			case SyncBuffExtra.DescExtraArgs:
			{
				List<double> list = new List<double>();
				while (!pck.IsReadableEmpty())
				{
					pck.Read(out double value3);
					list.Add(value3);
				}
				value.SetDescExtraArgs(list);
				break;
			}
			}
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.UPDATE_AURA_BUFF, 0uL, base.Guid);
	}

	public void UpdateChainBuffExtra(uint key, NetPacket pck, ObjGUID guid)
	{
		if (!m_allSpellBuffs.TryGetValue(key, out var value))
		{
			return;
		}
		value.chainGuid = guid;
		pck.Read(out value.chainTargetGuid);
		while (!pck.IsReadableEmpty())
		{
			pck.Read(out int value2);
			SyncBuffExtra syncBuffExtra = (SyncBuffExtra)value2;
			if (syncBuffExtra == SyncBuffExtra.ChainAroundDamage)
			{
				pck.Read(out uint value3);
				for (uint num = 0u; num < value3; num++)
				{
					pck.Read(out ObjGUID _);
				}
			}
		}
		if (value.pLEProto.isDeferSfx)
		{
			GetController<UnitController>().SetSpellBuffEffect(key, value);
		}
	}

	public Dictionary<uint, BuffDataInfo> GetAllSpellBuffs()
	{
		return m_allSpellBuffs;
	}

	public Dictionary<ulong, List<KeyValuePair<uint, BuffDataInfo>>> GetAllGroupSpellBuffs()
	{
		return m_allGroupSpellBuffs;
	}

	public bool HasSpellBuffById(uint spellID, uint effectIndex)
	{
		return m_allGroupSpellBuffs.ContainsKey(SpellDef.BuffID(spellID, effectIndex));
	}

	public int GetSpellBuffCountById(uint spellID)
	{
		if (m_allGroupSpellBuffs.TryGetValue(SpellDef.BuffID(spellID, 0u), out var value))
		{
			return value[0].Value.nBuffCount;
		}
		return 0;
	}

	public void PlaySpellBuff(uint key, BuffDataInfo buffData)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		UnitController unitController = GetController<UnitController>();
		if (unitController == null)
		{
			return;
		}
		SpellLevelEffectPrototype spellLevelEffectPrototype = SpellDef.GetSpellLevelPrototype(buffData.pProto, buffData.spellLevel).sleiList[(int)buffData.effectIndex];
		if (spellLevelEffectPrototype.sleiInfo.spellEffectType == 300 || spellLevelEffectPrototype.sleiInfo.spellEffectType == 301)
		{
			return;
		}
		string spellEffectSfx = spellLevelEffectPrototype.sleiInfo.spellEffectSfx;
		if (!string.IsNullOrWhiteSpace(spellEffectSfx))
		{
			ParserCache.SfxCfg[] array = ParserCache.Instance.Parse_SfxCfg(spellEffectSfx);
			int i = 0;
			for (int num = array.Length; i < num; i++)
			{
				unitController.m_spellEffectComponent.AddSpellEffect(buffData.spellID, buffData.effectIndex, (uint)i, string.Empty, (uint)buffData.duration, array[i], 1, 0, base.Guid);
			}
		}
	}

	public void PlayAllSpellBuffs()
	{
		foreach (KeyValuePair<ulong, List<KeyValuePair<uint, BuffDataInfo>>> allGroupSpellBuff in m_allGroupSpellBuffs)
		{
			List<KeyValuePair<uint, BuffDataInfo>> value = allGroupSpellBuff.Value;
			int num = (value[0].Value.pLEProto.isOptimizeSfx ? 1 : value.Count);
			for (int i = 0; i < num; i++)
			{
				PlaySpellBuff(value[i].Key, value[i].Value);
			}
		}
	}

	public void CleanAllSpellBuffs()
	{
		foreach (KeyValuePair<uint, BuffDataInfo> allSpellBuff in m_allSpellBuffs)
		{
			if (allSpellBuff.Value.sfxHandle >= 0)
			{
				EffectManager.Instance.RemoveEffect(allSpellBuff.Value.sfxHandle);
			}
			if (allSpellBuff.Value.sfxHandles != null)
			{
				for (int i = 0; i < allSpellBuff.Value.sfxHandles.Count; i++)
				{
					EffectManager.Instance.RemoveEffect(allSpellBuff.Value.sfxHandles[i]);
				}
				allSpellBuff.Value.sfxHandles = null;
			}
		}
		m_allSpellBuffs.Clear();
		m_allGroupSpellBuffs.Clear();
		m_allAbnormalStateBuffs.Clear();
		MPEventManager.Instance.AddNewEvent(MPETypes.UPDATE_AURA_BUFF, 0uL, base.Guid);
	}

	public void RestAbnormalState()
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		foreach (Abnormal_State data in DBMgr.Instance.tblAbnormalState.GetHashTable().Values)
		{
			if (HasAuraState((ObjectDef.AURA_STATE)data.stateId))
			{
				if (data.sfx == null || !(data.sfx != string.Empty) || !(data.sfx != ""))
				{
					continue;
				}
				if (GetController<UnitController>().allGOs.TryGetValue("$hit", out var value))
				{
					string[] array = data.sfx.Split(';');
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split('|');
						GameObject gameObjectInChildren = X0.GetGameObjectInChildren(value, array2[1]);
						if ((Object)(object)gameObjectInChildren != (Object)null)
						{
							GameObject value2;
							if (!m_allAbnormalStateBuffs.ContainsKey((ObjectDef.AURA_STATE)data.stateId))
							{
								gameObjectInChildren.transform.rotation = Quaternion.identity;
								SfxMgr.PlaySfx(array2[0], gameObjectInChildren, 0f, null, delegate(GameObject sfxt)
								{
									//IL_0006: Unknown result type (might be due to invalid IL or missing references)
									sfxt.transform.rotation = Quaternion.identity;
									m_allAbnormalStateBuffs[(ObjectDef.AURA_STATE)data.stateId] = sfxt;
								});
							}
							else if (m_allAbnormalStateBuffs.TryGetValue((ObjectDef.AURA_STATE)data.stateId, out value2) && (Object)(object)value2 == (Object)null)
							{
								gameObjectInChildren.transform.rotation = Quaternion.identity;
								SfxMgr.PlaySfx(array2[0], gameObjectInChildren, 0f, null, delegate(GameObject sfxt)
								{
									//IL_0006: Unknown result type (might be due to invalid IL or missing references)
									sfxt.transform.rotation = Quaternion.identity;
									m_allAbnormalStateBuffs[(ObjectDef.AURA_STATE)data.stateId] = sfxt;
								});
							}
						}
						else
						{
							Debug.LogErrorFormat("{0} $hit.{1} not found.", new object[2]
							{
								base.Name,
								array2[1]
							});
						}
					}
				}
				else
				{
					Debug.LogErrorFormat("{0} $hit not found.", new object[1] { base.Name });
				}
			}
			else if (m_allAbnormalStateBuffs.ContainsKey((ObjectDef.AURA_STATE)data.stateId) && (Object)(object)m_allAbnormalStateBuffs[(ObjectDef.AURA_STATE)data.stateId] != (Object)null)
			{
				AddressableManager.Destroy(m_allAbnormalStateBuffs[(ObjectDef.AURA_STATE)data.stateId]);
				m_allAbnormalStateBuffs[(ObjectDef.AURA_STATE)data.stateId] = null;
			}
		}
	}

	public void UpdataGhost()
	{
		BuffDataInfo buffDataInfo = null;
		List<uint> u32Vals = DBMgr.Instance.tblGlobalValue.GetEntry(363uL).u32Vals;
		foreach (BuffDataInfo value in m_allSpellBuffs.Values)
		{
			if (value.spellID == u32Vals[0])
			{
				buffDataInfo = value;
				break;
			}
			if (value.spellID == u32Vals[1])
			{
				buffDataInfo = value;
				break;
			}
			if (value.spellID == u32Vals[2])
			{
				buffDataInfo = value;
				break;
			}
		}
		if (buffDataInfo != null)
		{
			if (buffDataInfo.spellLevel <= u32Vals[3])
			{
				if (m_Ghost == null)
				{
					m_Ghost = ObjectGhost.CreateObjectGhost(GetController<UnitController>().m_MeshObject, 9999999f, 0.1f, (float)u32Vals[6] / 10000f);
				}
			}
			else if (buffDataInfo.spellLevel > u32Vals[3] && buffDataInfo.spellLevel <= u32Vals[4])
			{
				if (m_Ghost == null)
				{
					m_Ghost = ObjectGhost.CreateObjectGhost(GetController<UnitController>().m_MeshObject, 9999999f, 0.1f, (float)u32Vals[7] / 10000f);
				}
			}
			else if (buffDataInfo.spellLevel > u32Vals[4] && m_Ghost == null)
			{
				m_Ghost = ObjectGhost.CreateObjectGhost(GetController<UnitController>().m_MeshObject, 9999999f, 0.1f, (float)u32Vals[8] / 10000f);
			}
		}
		else if (m_Ghost != null)
		{
			m_Ghost.OnDestroy();
			Object.Destroy((Object)(object)m_Ghost.gameObject);
			m_Ghost = null;
		}
	}

	public void SetSfxHandle(uint key, long sfxHandle)
	{
		if (m_allSpellBuffs.TryGetValue(key, out var value))
		{
			value.sfxHandle = sfxHandle;
		}
	}

	public SpellModifierInfo GetSpellModifierInfo(uint spellID)
	{
		if (!m_spellModifierInfos.TryGetValue(spellID, out var value))
		{
			return m_defSpellModifierInfo;
		}
		return value;
	}

	public void AddSpellModifier(uint spellID, SpellModifierInfo spellModifierInfo)
	{
		m_spellModifierInfos[spellID] = spellModifierInfo;
	}

	public void ClearAllSpellModifierInfos()
	{
		m_spellModifierInfos.Clear();
	}

	public float GetlSpellModifierAddSpeed(uint spellID)
	{
		if (m_spellModifierInfos.TryGetValue(spellID, out var value))
		{
			return value.missileSpeed;
		}
		return 0f;
	}

	public void ChangePrototype(uint charTypeId, ObjGUID objGuid)
	{
		m_pProto = DBMgr.Instance.tblCharPrototype.GetEntry(charTypeId);
		if (ObjectDef.IS_KIND_OF(objGuid, ObjectDef.OBJECT_TYPE.TYPE_CREATURE) || ObjectDef.IS_KIND_OF(objGuid, ObjectDef.OBJECT_TYPE.TYPE_PET))
		{
			m_NM = TextMgr.GetCharName(charTypeId);
		}
	}

	public void CleanMoveStatus()
	{
		m_AnimMoveComponent.ClearStatus();
		m_PathMoveComponent.ClearStatus();
		m_SmoothMoveComponent.Abort();
	}

	public void UpdataSitState(FramesComponent pFramesComponent)
	{
		if ((Object)(object)pFramesComponent != (Object)null && !pFramesComponent.GetCurStateByPlayer())
		{
			pFramesComponent.EnterState(SpriteAction.sit);
		}
	}

	public void UpdateTurnAndMoveState(AnimationComponent animationComponent)
	{
		if (m_AnimMoveComponent.IsAniming())
		{
			return;
		}
		if (IsPathMoveMovingOrTurning())
		{
			if (!m_isCastSpell)
			{
				animationComponent.EnterState(STATE_ID.Run);
			}
			Player player = this as Player;
			SpellMgr.Instance.GetSpellPrototype(m_nSpellId, out var pSpellProto);
			if (pSpellProto != null && player != null && m_isCastSpell && player.MountID != 0 && pSpellProto.siInfo.spellFlags.isMountCastable && pSpellProto.siInfo.spellFlags.isMountNecessary)
			{
				animationComponent.PlayMountAnim(STATE_ID.Run);
			}
			m_isPathMoveStateRuning = true;
			return;
		}
		if (base.Guid == Hero.Instance.Guid)
		{
			if (!Hero.Instance.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_REPEL) && !Hero.Instance.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_DIZZY) && !Hero.Instance.m_isCastSpell)
			{
				animationComponent.EnterState(STATE_ID.Normal_Stand);
			}
			if (AutoCombat.Instance.mAutoCombat && AutoCombat.Instance.mAutoCombatStop)
			{
				AutoCombat.Instance.mAutoCombatStop = false;
				AutoCombat.Instance.SetautoCombatPos();
			}
			AutoState.Instance.LeaveAutoPlayState2();
		}
		else
		{
			if (!(this is Sword))
			{
				animationComponent.EnterState(STATE_ID.Normal_Stand);
			}
			if (this is Player { MountID: not 0 })
			{
				animationComponent.PlayMountAnim(STATE_ID.Normal_Stand);
			}
		}
		m_isPathMoveStateRuning = false;
	}

	public bool IsPathMoveMovingOrTurning()
	{
		if (!m_PathMoveComponent.IsMoving())
		{
			return m_PathMoveComponent.IsTurning();
		}
		return true;
	}

	public bool IsSmoothStopMove4NetMoving()
	{
		return m_SmoothMoveComponent.IsStopMove4NetMode();
	}

	public bool IsAnimMoveNetMoving()
	{
		return m_AnimMoveComponent.IsNetAniming();
	}

	public bool IsAnimMoveMoving()
	{
		return m_AnimMoveComponent.IsAniming();
	}

	public bool IsPathMoveStateRuning()
	{
		return m_isPathMoveStateRuning;
	}

	public bool IsMoveDirty()
	{
		return m_isMoveDirty;
	}

	public void SetMoveDirty(bool isMoveDirty = true)
	{
		m_isMoveDirty = isMoveDirty;
	}

	public float UpdateTurnAndMove()
	{
		if (IsOutOfMove())
		{
			return 0f;
		}
		if (!CanSyncPosition2Server())
		{
			return 0f;
		}
		float availTime = GetMoveDeltaTime();
		if (m_SmoothMoveComponent.IsSyncMove4NetMode())
		{
			m_SmoothMoveComponent.UpdateMove4Sync(ref availTime);
		}
		availTime = m_PathMoveComponent.UpdateTurn(availTime);
		availTime = m_PathMoveComponent.UpdateMove(availTime);
		m_isMoveDirty = true;
		return availTime;
	}

	public void UpdateSmoothMove4Stop()
	{
		float availTime = AppGame.Instance.RealDeltaTime();
		m_SmoothMoveComponent.UpdateMove4Stop(availTime);
		m_isMoveDirty = true;
	}

	public void UpdateAnimState(AnimationComponent pAnimationComponent)
	{
		Player player = this as Player;
		SpellMgr.Instance.GetSpellPrototype(m_nSpellId, out var pSpellProto);
		if (pSpellProto != null && player != null && m_isCastSpell && player.MountID != 0 && pSpellProto.siInfo.spellFlags.isMountCastable && pSpellProto.siInfo.spellFlags.isMountNecessary)
		{
			pAnimationComponent.PlayMountAnim(STATE_ID.Run);
		}
		Creature creature = this as Creature;
		if (pSpellProto != null && creature != null && m_isCastSpell && (Object)(object)pAnimationComponent.m_animationParts[1] != (Object)null && pSpellProto.siInfo.spellFlags.isMountCastable && pSpellProto.siInfo.spellFlags.isMountNecessary)
		{
			pAnimationComponent.PlayMountAnim(STATE_ID.Run);
		}
	}

	public void UpdateAnimMove()
	{
		m_AnimMoveComponent.UpdateAnimMove();
		m_isMoveDirty = true;
	}

	public virtual float GetMoveSpeed()
	{
		return GetF32Value(9u);
	}

	public virtual float GetMagicSpeed()
	{
		return GetF32Value(12u);
	}

	public virtual float GetTurnSpeed()
	{
		return GetF32Value(10u);
	}

	public virtual float GetMoveDeltaTime()
	{
		return AppTime.Instance.deltaTime;
	}

	public virtual bool HasMoveOwnership4Frame()
	{
		return true;
	}

	public virtual bool CanSyncPosition2Server()
	{
		return true;
	}

	public bool HasUINameFlag(ObjectDef.UINAME_FLAG flag)
	{
		return HasFlag(2u, (uint)flag);
	}

	public bool HasPvpFlag(ObjectDef.PVP_FLAG flags)
	{
		return HasOneOfFlag(16u, (uint)flags);
	}

	public uint GetPvpFlags()
	{
		return (uint)GetS32Value(16u);
	}

	public ObjectDef.PK_MODE GetPKMode()
	{
		return (ObjectDef.PK_MODE)GetS32Value(17u);
	}

	public ArenaTeamSide GetTeamSide()
	{
		return (ArenaTeamSide)GetS32Value(18u);
	}

	public CharRaceType GetRaceType()
	{
		return (CharRaceType)GetS32Value(5u);
	}

	public CharCampType GetCampType()
	{
		return (CharCampType)GetS32Value(6u);
	}

	public uint GetBattleGroup()
	{
		return (uint)GetS32Value(19u);
	}

	public bool HasAuraState(ObjectDef.AURA_STATE auraState)
	{
		uint flag = (uint)(1 << (int)auraState);
		return HasFlag(13u, flag);
	}

	public bool IsOutOfControl()
	{
		return HasOneOfFlag(13u, 117512128u);
	}

	public bool IsOutOfMove()
	{
		return HasOneOfFlag(13u, 117512160u);
	}

	public bool IsOutOfUseItem()
	{
		return HasOneOfFlag(13u, 16384u);
	}
}
