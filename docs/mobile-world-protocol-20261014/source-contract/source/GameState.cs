using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CodeShare;
using UnityEngine;

public class GameState : ComponentFactory
{
	[CompilerGenerated]
	private Vector4 _003CLoadMapPosition_003Ek__BackingField;

	private ObjGUID m_duelTargetGuid;

	private bool m_IsInSoloPk;

	private bool m_IsInwaitsoloPK;

	public HashSet<uint> allUnlockFunctions = new HashSet<uint>();

	public Dictionary<ulong, OperatingData> m_OperatingActivityDic = new Dictionary<ulong, OperatingData>();

	public List<OperatingRankItem> m_OperatingRankList = new List<OperatingRankItem>();

	public uint OperatingSelfRankVal;

	public Dictionary<ushort, uint> m_OperatingFinishConditionDic = new Dictionary<ushort, uint>();

	public uint m_OperatingGetRewardIndex;

	public bool isFirstRushRedDot;

	public bool isMonthlyRushRedDot;

	public uint m_CurXueshanLevel = 1u;

	public List<SkillGroupSlotData> CopySkillList = new List<SkillGroupSlotData>();

	public SkillGroupSlotData[] EquipSkillArr = new SkillGroupSlotData[30];

	public List<CarInfoData> mCarInfolist = new List<CarInfoData>();

	public Dictionary<ObjGUID, NewMapPointdata> NewMapPointObjdatalist = new Dictionary<ObjGUID, NewMapPointdata>();

	public List<MapPointDeleteData> MapPointObjDeletelist = new List<MapPointDeleteData>();

	public Dictionary<ObjGUID, MapPointReplaceData> MapPointObjReplacelist = new Dictionary<ObjGUID, MapPointReplaceData>();

	public List<ObjGUID> MapPointObjRemovelist = new List<ObjGUID>();

	private Dictionary<uint, ulong> mAchieveAllCondStatus = new Dictionary<uint, ulong>();

	private List<uint> mAchieveAllGetAwards = new List<uint>();

	public static GameState Instance { get; private set; } = new GameState();

	public ObjGUID HeroGuid { get; private set; }

	public InstGUID InstanceGuid { get; private set; }

	public Vector4 LoadMapPosition
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _003CLoadMapPosition_003Ek__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_003CLoadMapPosition_003Ek__BackingField = value;
		}
	}

	public bool IsInWorld { get; set; }

	public uint UID => InstanceGuid.UID;

	public uint TID => InstanceGuid.TID;

	public uint MAPID => InstanceGuid.MAPID;

	public MapSpecial mapSpecial { get; private set; }

	public string MapName { get; private set; }

	public MapInfo MapInfo { get; private set; }

	public static void NewInstance()
	{
		GameState instance = Instance;
		instance.Reset();
		Instance = new GameState();
		Instance.New(instance);
	}

	public void OnLoadMap(ObjGUID heroGuid, InstGUID instGuid, Vector4 pos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		HeroGuid = heroGuid;
		InstanceGuid = instGuid;
		LoadMapPosition = pos;
		mapSpecial = GetMapSpecial(instGuid.TID, instGuid.MAPID);
	}

	public void SetMapInfo(MapInfo pMapInfo, bool isNeedLoadScene)
	{
		MapInfo = pMapInfo;
		MapName = ((pMapInfo != null) ? TextMgr.GetMapName(pMapInfo.Id) : null);
		if (isNeedLoadScene)
		{
			AppGame.Instance.LoadScene();
		}
	}

	public bool IsTianMenZhen()
	{
		return TID == 28;
	}

	public bool IsInCopy()
	{
		if (MapInfo.type >= 4 && MapInfo.type < 31)
		{
			return true;
		}
		return false;
	}

	public bool CanUseAuto()
	{
		uint num = 1000000 * Instance.MapInfo.type + 100000 * Instance.MapInfo.subType;
		MapSpecial entry = DBMgr.Instance.tblMapSpecial.GetEntry(num);
		if (entry == null)
		{
			return true;
		}
		if (entry != null && entry.allow_auto_combat)
		{
			return true;
		}
		return false;
	}

	public void ClearMapInstance()
	{
		InstanceGuid = InstGUID.InstGUID_NULL;
	}

	public bool IsMapAllowShowRevive()
	{
		if (mapSpecial == null || mapSpecial == null || mapSpecial.allow_revive_type == null)
		{
			return false;
		}
		return mapSpecial.allow_revive_type.Count != 0;
	}

	public static MapSpecial GetMapSpecial(uint mapType, uint mapID = 0u)
	{
		MapSpecial entry;
		if (mapID != 0)
		{
			entry = DBMgr.Instance.tblMapSpecial.GetEntry(1000000 * mapType + mapID);
			if (entry != null)
			{
				return entry;
			}
			MapInfo entry2 = DBMgr.Instance.tblMapInfo.GetEntry(mapID);
			if (entry2.type == mapType && entry2.subType != 0)
			{
				entry = DBMgr.Instance.tblMapSpecial.GetEntry(1000000 * mapType + 100000 * entry2.subType);
				if (entry != null)
				{
					return entry;
				}
			}
		}
		entry = DBMgr.Instance.tblMapSpecial.GetEntry(1000000 * mapType);
		if (entry != null)
		{
			return entry;
		}
		return null;
	}

	public ObjGUID GetDuelTargetGuid()
	{
		return m_duelTargetGuid;
	}

	public bool GetInSoloPK()
	{
		return m_IsInSoloPk;
	}

	public bool GetWaitInSoloPK()
	{
		return m_IsInwaitsoloPK;
	}

	public void SetWaitInSoloPK(bool iswait)
	{
		m_IsInwaitsoloPK = iswait;
	}

	public void SetDuelTargetGuidAnDInsoloPk(ObjGUID duelTargetGuid, bool isinsolopk)
	{
		m_duelTargetGuid = duelTargetGuid;
		m_IsInSoloPk = isinsolopk;
		MPEventManager.Instance.AddNewEvent(MPETypes.DuelTarget_Changed);
	}

	public void LoadAllUnlockFunctions(NetPacket recvPacket)
	{
		allUnlockFunctions.Clear();
		recvPacket.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			recvPacket.Read(out uint value2);
			allUnlockFunctions.Add(value2);
		}
	}

	public void OnPushUnlockFunctions(NetPacket recvPacket)
	{
		while (!recvPacket.IsReadableEmpty())
		{
			recvPacket.Read(out uint value);
			allUnlockFunctions.Add(value);
			if (DBMgr.Instance.tblFunctionlock.GetEntry(value) != null)
			{
				Hero.Instance.Controller.m_TutorialComponent.TriggerTutorial(TutorialTrigger.TUTORIAL_TRIGGER_TYPE.TTT_FUNCTION_UNLOCK, value);
			}
		}
	}

	public void CleanOperatingCache()
	{
		m_OperatingFinishConditionDic.Clear();
		m_OperatingRankList.Clear();
		OperatingSelfRankVal = 0u;
	}

	public void ReadOutXueShan(NetPacket recvPacket)
	{
		CopySkillList.Clear();
		recvPacket.Read(out m_CurXueshanLevel);
		foreach (XueShan value in DBMgr.Instance.tblXueShan.GetHashTable().Values)
		{
			if (value.dreamLevel <= m_CurXueshanLevel)
			{
				SkillGroupSlotData skillGroupSlotData = new SkillGroupSlotData();
				skillGroupSlotData.spellId = value.getRegularSkill;
				skillGroupSlotData.spellLevel = 1u;
				CopySkillList.Add(skillGroupSlotData);
			}
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.SpellInfoRefresh);
	}

	public void ReadOutOtherCopy(NetPacket recvPacket)
	{
		CopySkillList.Clear();
		while (!recvPacket.IsReadableEmpty())
		{
			recvPacket.Read(out uint value);
			recvPacket.Read(out uint value2);
			SkillGroupSlotData skillGroupSlotData = new SkillGroupSlotData();
			skillGroupSlotData.spellId = value;
			skillGroupSlotData.spellLevel = value2;
			CopySkillList.Add(skillGroupSlotData);
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.SpellInfoRefresh);
		UIMainLayer.Instance.PushForm("XueShanMengjingForm");
	}

	public void SetEquipSkillInCopy(SkillGroupSlotData data)
	{
		for (int i = 0; (long)i < 30L; i++)
		{
			if (EquipSkillArr[i] != null && EquipSkillArr[i].spellId == data.spellId)
			{
				EquipSkillArr[i] = null;
			}
		}
		EquipSkillArr[data.slot] = data;
		MPEventManager.Instance.AddNewEvent(MPETypes.SpellInfoRefresh);
	}

	public void ReadOutZiYuanMac(NetPacket pck)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (mCarInfolist == null)
		{
			mCarInfolist = new List<CarInfoData>();
		}
		mCarInfolist.Clear();
		Vector3 carPos = default(Vector3);
		while (!pck.IsReadableEmpty())
		{
			pck.Read(out ulong value);
			pck.Read(out float value2);
			pck.Read(out float value3);
			pck.Read(out float value4);
			((Vector3)(ref carPos))._002Ector(value2, value3, value4);
			mCarInfolist.Add(new CarInfoData
			{
				objGUID = value,
				m_CarPos = carPos
			});
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_CARALLINFO);
	}

	public void ReadOutADDZiYuanMac(NetPacket pck)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ulong value);
		pck.Read(out float value2);
		pck.Read(out float value3);
		pck.Read(out float value4);
		Vector3 carPos = default(Vector3);
		((Vector3)(ref carPos))._002Ector(value2, value3, value4);
		CarInfoData carInfoData = new CarInfoData();
		carInfoData.objGUID = value;
		carInfoData.m_CarPos = carPos;
		if (mCarInfolist == null)
		{
			mCarInfolist = new List<CarInfoData>();
		}
		mCarInfolist.Add(carInfoData);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_ADDCARALLINFO);
	}

	public void ReadOutRemoveZiYuanMac(NetPacket pck)
	{
		pck.Read(out ulong guid);
		if (mCarInfolist != null)
		{
			CarInfoData carInfoData = mCarInfolist.Find((CarInfoData item) => item.objGUID == guid);
			if (carInfoData != null)
			{
				mCarInfolist.Remove(carInfoData);
			}
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_REMOVECARALLINFO, 0uL, guid);
	}

	public void CleanAllmapPoint()
	{
		NewMapPointObjdatalist.Clear();
		MapPointObjDeletelist.Clear();
		MapPointObjReplacelist.Clear();
		MapPointObjRemovelist.Clear();
		mCarInfolist.Clear();
	}

	public void ReadNewMapPointInfo(NetPacket pck)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		NewMapPointObjdatalist.Clear();
		MapPointObjDeletelist.Clear();
		pck.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			NewMapPointdata newMapPointdata = new NewMapPointdata();
			pck.Read(out ObjGUID arg);
			pck.Read(out uint value2);
			pck.Read(out Vector2 arg2);
			newMapPointdata.guid = arg;
			newMapPointdata.GetEntry = value2;
			newMapPointdata.pos = new Vector3(arg2.x, 0f, arg2.y);
			NewMapPointObjdatalist.Add(arg, newMapPointdata);
		}
		pck.Read(out ushort value3);
		for (ushort num2 = 0; num2 < value3; num2++)
		{
			MapPointDeleteData mapPointDeleteData = new MapPointDeleteData();
			pck.Read(out uint value4);
			pck.Read(out uint value5);
			mapPointDeleteData.type = value4;
			mapPointDeleteData.spawnId = value5;
			MapPointObjDeletelist.Add(mapPointDeleteData);
		}
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.REFRESH_MINIMAP_NEWOBJ;
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void AddMapPointInfo(NetPacket pck)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		NewMapPointdata newMapPointdata = new NewMapPointdata();
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		pck.Read(out Vector2 arg2);
		newMapPointdata.guid = arg;
		newMapPointdata.GetEntry = value;
		newMapPointdata.pos = new Vector3(arg2.x, 0f, arg2.y);
		if (!NewMapPointObjdatalist.ContainsKey(arg))
		{
			NewMapPointObjdatalist.Add(arg, newMapPointdata);
		}
		else
		{
			NewMapPointObjdatalist[arg] = newMapPointdata;
		}
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.REFRESH_MINIMAP_ADDOBJ;
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void ReplaceMapPointInfo(NetPacket pck)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		pck.Read(out Vector2 arg2);
		if (MapPointObjReplacelist.TryGetValue(arg, out var value2))
		{
			value2.pos = new Vector3(arg2.x, 0f, arg2.y);
		}
		else
		{
			MapPointReplaceData mapPointReplaceData = new MapPointReplaceData();
			mapPointReplaceData.guid = arg;
			mapPointReplaceData.spawnId = value;
			mapPointReplaceData.pos = new Vector3(arg2.x, 0f, arg2.y);
			MapPointObjReplacelist[arg] = mapPointReplaceData;
		}
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.REFRESH_MAPOBJ_Replace;
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void MapPointMoveInfo(NetPacket pck)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out Vector2 arg2);
		if (NewMapPointObjdatalist.TryGetValue(arg, out var value))
		{
			value.pos = new Vector3(arg2.x, 0f, arg2.y);
		}
		if (MapPointObjReplacelist.TryGetValue(arg, out var value2))
		{
			value2.pos = new Vector3(arg2.x, 0f, arg2.y);
		}
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.REFRESH_MAPOBJ_Move;
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void RemoveMapPointInfo(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		if (!MapPointObjRemovelist.Contains(arg))
		{
			MapPointObjRemovelist.Add(arg);
		}
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.REFRESH_MINIMAP_REMOVEOBJ;
		MPEventManager.Instance.AddNewEvent(e);
	}

	public ulong GetAchieveCondProgress(uint condId)
	{
		ulong value = 0uL;
		mAchieveAllCondStatus.TryGetValue(condId, out value);
		return value;
	}

	public bool GetAchieveAward(uint id)
	{
		return mAchieveAllGetAwards.Contains(id);
	}

	public void AddAchieveAward(uint id)
	{
		if (!mAchieveAllGetAwards.Contains(id))
		{
			mAchieveAllGetAwards.Add(id);
		}
	}

	public void LoadAchieveDatas(NetBuffer packge)
	{
		mAchieveAllCondStatus.Clear();
		mAchieveAllGetAwards.Clear();
		packge.Read(out ushort value);
		for (int i = 0; i < value; i++)
		{
			packge.Read(out uint value2);
			packge.Read(out ulong value3);
			mAchieveAllCondStatus.Add(value2, value3);
		}
		packge.Read(out ushort value4);
		for (int j = 0; j < value4; j++)
		{
			packge.Read(out uint value5);
			mAchieveAllGetAwards.Add(value5);
		}
	}
}
