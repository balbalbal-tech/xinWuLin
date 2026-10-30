using System;
using System.Collections;
using System.Collections.Generic;
using CodeShare;
using UnityEngine;
using UnityEngine.AI;

public class RoleMapForm : TableForm
{
	public UIScrollView m_scrollView;

	public UILabel m_mapNameLbl;

	public UILabel m_playerPosLbl;

	public UIItemTexture m_mapTexture;

	public GameObject m_btnsObj;

	public GameObject m_playerPos;

	public GameObject m_npcObj;

	public GameObject m_creatureObj;

	public GameObject m_eliteMonsterObj;

	public GameObject m_teleportObj;

	public GameObject m_specialObj;

	public GameObject m_findWayObj;

	public GameObject m_findWayPoint;

	public GameObject m_endPosGo;

	public GameObject m_phantomTemplePanel;

	public GameObject m_bottom;

	public GameObject m_updateCreatureObj;

	public GameObject m_updatePlayerObj;

	public GameObject m_teamTagObj;

	public UISprite m_range;

	public UISlider m_sliders;

	public MapInfo m_mapInfo;

	public UIInput m_VectXInput;

	public UIInput m_VectYInput;

	public UIItemGrid m_leftNpcGrid;

	public GameObject m_VectObjTips;

	private UITexture _texture;

	private Vector3 minVector;

	private Vector3 maxVector;

	private Vector3 m_navTargetPos;

	private List<CreatureSpawn> mStaticCreatureList;

	private List<StaticObjectSpawn> mStaticObjectList;

	private Dictionary<ObjGUID, GameObject> otherLoca;

	private Dictionary<ObjGUID, GameObject> teamLoca;

	public string m_CreaturePointName;

	public string m_NpcPointName;

	public string m_PlayerPointName;

	public string m_teamPlayer;

	public string m_sameFactionPlayerName;

	public string m_unfamiliarPlayerName;

	public string m_playerKillerPlayerName;

	public string m_staticObjectName;

	public string m_MacarinfoObjectName;

	private uint mapId;

	private bool teamTag;

	private ObjGUID objGuid;

	private string coroutine;

	private const float MapScale = 1f;

	private float mapscale;

	private float x;

	private float y;

	private List<GameObject> npcState;

	private List<GameObject> m_staticObjMapPoint;

	private List<GameObject> cacheLists;

	public GameObject m_cardLevelObj;

	public UIItemGrid m_cardLevelGrid;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		UIItemTexture.CreateTexture(base.allGOs["$Texture1"], 1728, 69);
	}

	public override void SetupArg(FormParamter p)
	{
		base.SetupArg(p);
		m_mapInfo = (MapInfo)p.mArg0;
		mapId = m_mapInfo.Id;
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ROLE_MAP;
	}

	public override bool IsNeedSetLayer()
	{
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		m_mapTexture = UIItemTexture.CreateTexture(base.allGOs["$mapTexture"]);
		m_CreaturePointName = "icon_guaiwu";
		m_NpcPointName = "icon_npc";
		m_teamPlayer = "icon_0042";
		m_sameFactionPlayerName = "icon_bangpai";
		m_PlayerPointName = "icon_0040";
		m_unfamiliarPlayerName = "icon_0040";
		m_playerKillerPlayerName = "icon_0039";
		m_staticObjectName = "icon_chuansong";
		m_MacarinfoObjectName = "macar";
	}

	protected override void OnOpen()
	{
		IsCloseAndCantMove = true;
		base.OnOpen();
		InitSetObj();
		m_sliders.value = 1f;
		InitMapData();
		teamTag = false;
		m_updateCreatureObj.SetActive(m_mapInfo.Id == GameState.Instance.MapInfo.Id);
		m_updatePlayerObj.SetActive(m_mapInfo.Id == GameState.Instance.MapInfo.Id);
		m_playerPos.SetActive(m_mapInfo.Id == GameState.Instance.MapInfo.Id);
		if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
		{
			InitOtherPostion();
			StartCoroutine(RefreshOtherPlayer(), coroutine);
		}
		PositionCalculate();
		ResetLeftNpcGrid();
		showMacrPointIcon();
		RplaceMappoint();
		NewMappoint();
	}

	protected override void OnClose()
	{
		base.OnClose();
		CleanMapPoint();
		StopCoroutine(coroutine);
		CleanCreatureMapPoint();
	}

	private void InitMapData()
	{
		npcState = new List<GameObject>();
		LoadMapTexture();
		SetCurrMapInfo();
	}

	private void ResetLeftNpcGrid()
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		m_leftNpcGrid._OnSelect = delegate(CodeShare.UIItemSlot slot)
		{
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			if (slot != null)
			{
				MapNpcItemData itemData = slot.GetItemData<MapNpcItemData>();
				if (itemData != null)
				{
					if (Hero.Instance.m_interactiveData.m_isInteracting)
					{
						ChatInfoManager.Instance.AddServerChatMessage(TextMgr.GetText4UI(Text4UI.Interactive_Cantdo));
					}
					else
					{
						InstGUID instGuid = InstGUID.MakeInstGuid((ushort)m_mapInfo.type, (ushort)m_mapInfo.Id);
						if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
						{
							AutoPath.Instance.RunMoveToPosition(GameState.Instance.InstanceGuid, itemData.m_npcPos);
						}
						else
						{
							AutoPath.Instance.RunMoveToPosition(instGuid, itemData.m_npcPos);
						}
					}
				}
			}
		};
		mStaticCreatureList.Clear();
		foreach (KeyValuePair<ulong, CreatureSpawn> item in DBMgr.Instance.tblCreatureSpawn.GetHashTable())
		{
			CreatureSpawn value = item.Value;
			if (value.map_id == m_mapInfo.Id && !value.flags.isPlaceholder)
			{
				CharPrototype entry = DBMgr.Instance.tblCharPrototype.GetEntry(value.entry);
				if (entry != null && entry.charFlags.isShowMinimap)
				{
					mStaticCreatureList.Add(value);
				}
			}
		}
		List<UIItemData> initDataProvider = m_leftNpcGrid.InitDataProvider;
		foreach (CreatureSpawn mStaticCreature in mStaticCreatureList)
		{
			MapNpcshow entry2 = DBMgr.Instance.tblMapNpcshow.GetEntry(mStaticCreature.entry);
			if (entry2 != null && entry2.show)
			{
				MapNpcItemData mapNpcItemData = new MapNpcItemData();
				mapNpcItemData.m_npcName = TextMgr.GetCharName(entry2.Id);
				mapNpcItemData.m_npcPos = new Vector3(mStaticCreature.x, 0f, mStaticCreature.z);
				mapNpcItemData.m_inorder = entry2.inorder;
				initDataProvider.Add(mapNpcItemData);
			}
		}
		DataListSort(initDataProvider);
		m_leftNpcGrid.DataProvider = initDataProvider;
	}

	private void DataListSort(List<UIItemData> dataList)
	{
		if (dataList.Count > 1)
		{
			dataList.Sort((UIItemData x, UIItemData y) => ((x as MapNpcItemData).m_inorder > (y as MapNpcItemData).m_inorder) ? 1 : (-1));
		}
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		base.OnMPEventHandler(args);
		switch (args.Type)
		{
		case MPETypes.REMOVE_OBJECT:
			objGuid = (ObjGUID)args.Params[0];
			RemoveOtherPostion(objGuid);
			break;
		case MPETypes.ADD_OBJECT:
			objGuid = (ObjGUID)args.Params[0];
			if (AppGame.Instance.m_Dir.ContainsKey(objGuid) && !teamLoca.ContainsKey(ObjGUID.GetGuid4Gs(objGuid)) && !GameState.Instance.MapPointObjReplacelist.ContainsKey(objGuid) && !GameState.Instance.NewMapPointObjdatalist.ContainsKey(objGuid))
			{
				AddOtherPostion(AppGame.Instance.m_Dir[objGuid]);
			}
			break;
		case MPETypes.Close_Vect_Box_From:
			AppGame.SetActiveSafe(m_VectObjTips, value: false);
			break;
		case MPETypes.REFRESH_CARALLINFO:
		case MPETypes.REFRESH_ADDCARALLINFO:
			showMacrPointIcon();
			break;
		case MPETypes.REFRESH_REMOVECARALLINFO:
			RemoveOtherPostion(new ObjGUID
			{
				objGUID = (ulong)args.Params[0]
			});
			break;
		case MPETypes.REFRESH_MINIMAP_NEWOBJ:
			NewMappoint();
			break;
		case MPETypes.REFRESH_MAPOBJ_Replace:
			RplaceMappoint();
			break;
		case MPETypes.REFRESH_MAPOBJ_Move:
			MoveMappoint();
			break;
		}
	}

	protected override void Update()
	{
		base.Update();
		RefreshHeroPos();
		if (AutoWay.Instance.auwoFindWay)
		{
			AutoFindWay();
			return;
		}
		m_endPosGo.gameObject.SetActive(false);
		int childCount = m_findWayObj.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			((Component)m_findWayObj.transform.GetChild(i)).gameObject.SetActive(false);
		}
	}

	private void LoadMapTexture()
	{
		m_mapTexture.LoadMiniMapBoundUI(m_mapInfo.sceneId.ToString(), LoadMapTextureFinished);
		m_mapNameLbl.text = TextMgr.GetMapName(m_mapInfo.Id);
	}

	private void LoadMapTextureFinished(UITexture tex)
	{
		if ((Object)(object)tex == (Object)null)
		{
			return;
		}
		uint id = m_mapInfo.Id;
		if (mapId != 999)
		{
			id = mapId;
		}
		MapSetting entry = DBMgr.Instance.tblMapSetting.GetEntry(id);
		tex.height = (int)((float)entry.height * mapscale);
		tex.width = (int)((float)entry.width * mapscale);
		m_mapTexture.m_height = tex.height;
		m_mapTexture.m_width = tex.width;
		_texture = tex;
		tex.autoResizeBoxCollider = true;
		tex.ResizeCollider();
		LoadStaticObject();
		DeleteInCopy();
		Tools.WaitOneFarmeDo(delegate
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			if (m_mapInfo.Id != GameState.Instance.MapInfo.Id)
			{
				m_scrollView.MoveRelative(-Vector3.zero);
				m_scrollView.RestrictWithinBounds(instant: true);
			}
			else
			{
				if (_texture.width < 1400 && _texture.height < 900)
				{
					m_scrollView.MoveRelative(-Vector3.zero);
				}
				else
				{
					Vector3 val = WorldPos2LocPos(Hero.Instance.Controller.PositionReal, 0f);
					Vector3 val2 = ((Component)_texture).transform.localRotation * val;
					m_scrollView.MoveRelative(-val2);
				}
				if (m_mapInfo.Id == 65)
				{
					m_scrollView.dragEffect = UIScrollView.DragEffect.MomentumAndSpringToCenterLine;
				}
				else
				{
					m_scrollView.dragEffect = UIScrollView.DragEffect.None;
				}
				m_scrollView.RestrictWithinBounds(instant: true);
			}
		});
	}

	private void LoadStaticObject()
	{
		SceneInfo entry = DBMgr.Instance.tblSceneInfo.GetEntry(m_mapInfo.sceneId);
		minVector.x = entry.minimap_min_x;
		minVector.y = entry.minimap_min_y;
		minVector.z = entry.minimap_min_z;
		maxVector.x = entry.minimap_max_x;
		maxVector.y = entry.minimap_max_y;
		maxVector.z = entry.minimap_max_z;
		GetStaticCreature();
		GetStaticObject();
	}

	private void SetCurrMapInfo()
	{
		UISprite component = ((Component)m_playerPos.transform.GetChild(0)).GetComponent<UISprite>();
		component.spriteName = "icon_zishen";
		component.width = 18;
		component.height = 18;
		m_specialObj.SetActive(false);
	}

	private void GetStaticCreature()
	{
		mStaticCreatureList.Clear();
		foreach (KeyValuePair<ulong, CreatureSpawn> item in DBMgr.Instance.tblCreatureSpawn.GetHashTable())
		{
			CreatureSpawn value = item.Value;
			if ((m_mapInfo.Id != 106 || GameState.Instance.TID == value.map_type) && value.map_id == m_mapInfo.Id && !value.flags.isPlaceholder)
			{
				CharPrototype entry = DBMgr.Instance.tblCharPrototype.GetEntry(value.entry);
				if (entry != null && entry.charFlags.isShowMinimap)
				{
					mStaticCreatureList.Add(value);
				}
			}
		}
		SetStaticCreaturesPos();
	}

	private void SetStaticCreaturesPos()
	{
		foreach (GameObject item in npcState)
		{
			Object.DestroyImmediate((Object)(object)item);
		}
		npcState.Clear();
		for (int i = 0; i < mStaticCreatureList.Count; i++)
		{
			CharPrototype entry = DBMgr.Instance.tblCharPrototype.GetEntry(mStaticCreatureList[i].entry);
			npcState.Add(CreateCreatureObject(entry, mStaticCreatureList[i]));
		}
	}

	private GameObject CreateCreatureObject(CharPrototype charProto, CreatureSpawn cSpawn)
	{
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		GameObject prefabByName = FormManager.Instance.GetPrefabByName("MapPoint");
		MapPoint mapPoint = prefabByName.AddComponent<MapPoint>();
		if ((Object)(object)mapPoint == (Object)null)
		{
			Object.Destroy((Object)(object)prefabByName);
			return null;
		}
		if (charProto.charFlags.isHideName)
		{
			mapPoint.SetName(string.Empty);
		}
		else
		{
			mapPoint.SetName(TextMgr.GetCharName(charProto.charTypeId));
		}
		if (charProto.charTypeId == 3892)
		{
			mapPoint.pointIcon.spriteName = "zhanche01";
			UISprite pointIcon = mapPoint.pointIcon;
			int width = (mapPoint.pointIcon.height = 40);
			pointIcon.width = width;
		}
		else
		{
			mapPoint.pointIcon.spriteName = "icon_npc";
			UISprite pointIcon2 = mapPoint.pointIcon;
			int width = (mapPoint.pointIcon.height = 15);
			pointIcon2.width = width;
		}
		if (GameState.Instance.IsTianMenZhen() && MapState.Instance.mTianMenZhenData.zhenYanStatus.TryGetValue(charProto.charTypeId, out var value))
		{
			mapPoint.pointIcon.width = 40;
			mapPoint.pointIcon.height = 40;
			mapPoint.pointIcon.spriteName = ((value == 1) ? "icon_0098" : "icon_0097");
		}
		prefabByName.transform.parent = m_npcObj.transform;
		prefabByName.transform.localPosition = WorldPos2LocPos(new Vector3(cSpawn.x, cSpawn.y, cSpawn.z), cSpawn.y);
		return prefabByName;
	}

	private void GetStaticObject()
	{
		mStaticObjectList.Clear();
		foreach (KeyValuePair<ulong, StaticObjectSpawn> item in DBMgr.Instance.tblStaticObjectSpawn.GetHashTable())
		{
			StaticObjectSpawn value = item.Value;
			if (value.map_id == m_mapInfo.Id && !value.flags.isPlaceholder)
			{
				SObjPrototype entry = DBMgr.Instance.tblSObjPrototype.GetEntry(value.entry);
				if (entry != null && entry.sobjFlags.isShowMinimap)
				{
					mStaticObjectList.Add(value);
				}
			}
		}
		SetStaticObjectPos();
	}

	private void SetStaticObjectPos()
	{
		foreach (GameObject item in m_staticObjMapPoint)
		{
			Object.Destroy((Object)(object)item);
		}
		m_staticObjMapPoint.Clear();
		for (int i = 0; i < mStaticObjectList.Count; i++)
		{
			SObjPrototype entry = DBMgr.Instance.tblSObjPrototype.GetEntry(mStaticObjectList[i].entry);
			m_staticObjMapPoint.Add(CreateStaticObject(entry, mStaticObjectList[i]));
		}
	}

	private GameObject CreateStaticObject(SObjPrototype sobjProto, StaticObjectSpawn _Spawn)
	{
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		GameObject prefabByName;
		if (sobjProto.teleportPointID != 0)
		{
			prefabByName = FormManager.Instance.GetPrefabByName("MapTeleportPoint");
			prefabByName.transform.parent = m_teleportObj.transform;
			prefabByName.transform.localPosition = WorldPos2LocPos(new Vector3(_Spawn.x, _Spawn.y, _Spawn.z), _Spawn.y);
			MapTeleportPoint mapTeleportPoint = prefabByName.AddComponent<MapTeleportPoint>();
			if ((Object)(object)mapTeleportPoint == (Object)null)
			{
				return null;
			}
			((Component)mapTeleportPoint).gameObject.SetActive(false);
			if (sobjProto.minimapIconId != 0)
			{
				((Component)mapTeleportPoint).gameObject.SetActive(true);
				DataManager.GetIconPath(sobjProto.minimapIconId, mapTeleportPoint.nameBg);
			}
			if (!string.IsNullOrEmpty(TextMgr.GetSObjMiniMapName(sobjProto.sobjTypeId)))
			{
				((Component)mapTeleportPoint).gameObject.SetActive(true);
				if (sobjProto.minimapFontSize != 0)
				{
					mapTeleportPoint.nameLbl.fontSize = (int)sobjProto.minimapFontSize;
				}
				mapTeleportPoint.SetInfo(TextMgr.GetSObjMiniMapName(sobjProto.sobjTypeId));
			}
		}
		else
		{
			prefabByName = FormManager.Instance.GetPrefabByName("MapPoint");
			MapPoint mapPoint = prefabByName.AddComponent<MapPoint>();
			prefabByName.transform.parent = m_npcObj.transform;
			prefabByName.transform.localPosition = WorldPos2LocPos(new Vector3(_Spawn.x, _Spawn.y, _Spawn.z), _Spawn.y);
			if ((Object)(object)mapPoint == (Object)null)
			{
				Object.Destroy((Object)(object)prefabByName);
				return null;
			}
			((Component)mapPoint.pointIcon).gameObject.SetActive(false);
			((Component)mapPoint.nameLbl).gameObject.SetActive(false);
			((Component)mapPoint.state).gameObject.SetActive(false);
		}
		return prefabByName;
	}

	private void CleanMapPoint()
	{
		int childCount = m_npcObj.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Object.Destroy((Object)(object)((Component)m_npcObj.transform.GetChild(i)).gameObject);
		}
		childCount = m_creatureObj.transform.childCount;
		for (int j = 0; j < childCount; j++)
		{
			Object.Destroy((Object)(object)((Component)m_creatureObj.transform.GetChild(j)).gameObject);
		}
		childCount = m_teleportObj.transform.childCount;
		for (int k = 0; k < childCount; k++)
		{
			Object.Destroy((Object)(object)((Component)m_teleportObj.transform.GetChild(k)).gameObject);
		}
		otherLoca.Clear();
		teamLoca.Clear();
	}

	private void CleanCreatureMapPoint()
	{
		int childCount = m_updateCreatureObj.transform.childCount;
		if (childCount != 0)
		{
			for (int i = 0; i < childCount; i++)
			{
				Object.Destroy((Object)(object)((Component)m_updateCreatureObj.transform.GetChild(i)).gameObject);
			}
		}
		childCount = m_updatePlayerObj.transform.childCount;
		if (childCount != 0)
		{
			for (int j = 0; j < childCount; j++)
			{
				Object.Destroy((Object)(object)((Component)m_updatePlayerObj.transform.GetChild(j)).gameObject);
			}
		}
	}

	private Vector3 WorldPos2LocPos(Vector3 worldPos, float depth)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Vector3 val = (maxVector + minVector) / 2f;
		Vector3 val2 = worldPos - val;
		if ((double)Mathf.Abs(maxVector.x - minVector.x) > 1E-06)
		{
			Vector3 result = default(Vector3);
			result.x = val2.x * (float)_texture.width / (maxVector.x - minVector.x);
			result.y = val2.z * (float)_texture.height / (maxVector.z - minVector.z);
			result.z = 0f;
			return result;
		}
		return Vector3.zero;
	}

	private Vector3 LocPos2WorldPos(Vector3 locPos)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		Vector3 zero = Vector3.zero;
		zero.x = locPos.x * (maxVector.x - minVector.x) / (float)_texture.width;
		zero.z = locPos.y * (maxVector.z - minVector.z) / (float)_texture.height;
		Vector3 val = (maxVector + minVector) / 2f;
		return zero + val;
	}

	private IEnumerator RefreshOtherPlayer()
	{
		while (true)
		{
			UpdateOtherPostion();
			UpTeamInfo();
			yield return (object)new WaitForSeconds(0.1f);
		}
	}

	private void UpdateOtherPostion()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<ObjGUID, GameObject>.Enumerator enumerator = otherLoca.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (AppGame.Instance.m_Dir.TryGetValue(enumerator.Current.Key, out var value))
			{
				enumerator.Current.Value.transform.localPosition = WorldPos2LocPos(value.PositionReal, value.PositionReal.y);
			}
		}
	}

	private void UpTeamInfo()
	{
		//IL_03e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		if (TeamMgr.Instance.m_heroTeam != null)
		{
			TeamMember teamMember = TeamMgr.Instance.m_heroTeam.GetTeamMember(Hero.Instance.Guid);
			if (teamMember == null)
			{
				return;
			}
			foreach (TeamMember groupMember in TeamMgr.Instance.m_heroTeam.GetGroupMembers(teamMember.m_teamGroupId))
			{
				GameObject value;
				if (!otherLoca.ContainsKey(groupMember.m_guid) && !teamLoca.ContainsKey(groupMember.m_guid) && teamMember != groupMember && teamMember.m_instGuid == groupMember.m_instGuid && groupMember.m_isOnline)
				{
					GameObject val = null;
					MapPoint mapPoint = null;
					val = FormManager.Instance.GetPrefabByName("MapPoint");
					mapPoint = val.AddComponent<MapPoint>();
					if ((Object)(object)mapPoint == (Object)null)
					{
						Object.Destroy((Object)(object)val);
						return;
					}
					mapPoint.pointIcon.keepAspectRatio = UIWidget.AspectRatioSource.Free;
					((Component)mapPoint.state).gameObject.SetActive(false);
					((Component)mapPoint.nameLbl).gameObject.SetActive(false);
					((Component)mapPoint.nameBg).gameObject.SetActive(false);
					if (!((Component)mapPoint.pointIcon).gameObject.activeSelf)
					{
						((Component)mapPoint.pointIcon).gameObject.SetActive(true);
					}
					mapPoint.pointIcon.spriteName = m_teamPlayer;
					mapPoint.pointIcon.width = 20;
					mapPoint.pointIcon.height = 20;
					if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
					{
						val.transform.parent = m_updateCreatureObj.transform;
						val.transform.localPosition = WorldPos2LocPos(groupMember.m_lastPos, groupMember.m_lastPos.y);
						NGUITools.SetActive(val, state: true);
					}
					else
					{
						NGUITools.SetActive(val, state: false);
					}
					ObjGUID key = new ObjGUID
					{
						objGUID = groupMember.m_guid.objGUID
					};
					if (!teamLoca.ContainsKey(key))
					{
						teamLoca.Add(key, val);
					}
				}
				else if (!otherLoca.ContainsKey(groupMember.m_guid) && teamLoca.TryGetValue(groupMember.m_guid, out value) && teamMember != groupMember && teamMember.m_instGuid == groupMember.m_instGuid && groupMember.m_isOnline)
				{
					if ((Object)(object)value == (Object)null)
					{
						GameObject val2 = null;
						MapPoint mapPoint2 = null;
						val2 = FormManager.Instance.GetPrefabByName("MapPoint");
						mapPoint2 = val2.AddComponent<MapPoint>();
						if ((Object)(object)mapPoint2 == (Object)null)
						{
							Object.Destroy((Object)(object)val2);
							return;
						}
						mapPoint2.pointIcon.keepAspectRatio = UIWidget.AspectRatioSource.Free;
						((Component)mapPoint2.state).gameObject.SetActive(false);
						((Component)mapPoint2.nameLbl).gameObject.SetActive(false);
						((Component)mapPoint2.nameBg).gameObject.SetActive(false);
						if (!((Component)mapPoint2.pointIcon).gameObject.activeSelf)
						{
							((Component)mapPoint2.pointIcon).gameObject.SetActive(true);
						}
						mapPoint2.pointIcon.spriteName = m_teamPlayer;
						mapPoint2.pointIcon.width = 20;
						mapPoint2.pointIcon.height = 20;
						if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
						{
							val2.transform.parent = m_updateCreatureObj.transform;
							val2.transform.localPosition = WorldPos2LocPos(groupMember.m_lastPos, groupMember.m_lastPos.y);
							NGUITools.SetActive(val2, state: true);
						}
						else
						{
							NGUITools.SetActive(val2, state: false);
						}
						ObjGUID key2 = new ObjGUID
						{
							objGUID = groupMember.m_guid.objGUID
						};
						teamLoca[key2] = val2;
					}
					else
					{
						value.transform.localPosition = WorldPos2LocPos(groupMember.m_lastPos, groupMember.m_lastPos.y);
					}
				}
				else if (teamLoca.ContainsKey(groupMember.m_guid) && teamMember != groupMember && teamMember.m_instGuid != groupMember.m_instGuid)
				{
					RemoveTeamPostion(groupMember.m_guid);
				}
				else if (teamLoca.ContainsKey(groupMember.m_guid) && teamMember != groupMember && !groupMember.m_isOnline)
				{
					RemoveTeamPostion(groupMember.m_guid);
				}
			}
			{
				foreach (KeyValuePair<ObjGUID, GameObject> item in teamLoca)
				{
					if (!TeamMgr.Instance.m_heroTeam.IsTeamMemberGUID(item.Key))
					{
						RemoveTeamPostion(item.Key);
					}
				}
				return;
			}
		}
		foreach (KeyValuePair<ObjGUID, GameObject> item2 in teamLoca)
		{
			RemoveTeamPostion(item2.Key);
			RemoveOtherPostion(item2.Key);
		}
	}

	private void RereshIconPK_MODE(PlayerController playerData, MapPoint mapPoint)
	{
		bool flag = (long)Hero.Instance.GetS32Value(17u) == 1;
		Hero.Instance.GetS32Value(17u);
		bool flag2 = (long)Hero.Instance.GetS32Value(17u) == 3;
		bool flag3 = (long)Hero.Instance.GetS32Value(17u) == 4;
		bool flag4 = (long)Hero.Instance.GetS32Value(17u) == 5;
		bool flag5 = (long)playerData.player.GetS32Value(17u) == 1;
		bool flag6 = (long)playerData.player.GetS32Value(17u) == 2;
		bool flag7 = (long)playerData.player.GetS32Value(17u) == 3;
		bool flag8 = (long)playerData.player.GetS32Value(17u) == 4;
		bool flag9 = (long)playerData.player.GetS32Value(17u) == 5;
		bool num = TeamMgr.Instance.m_heroTeam != null;
		bool flag10 = num && Hero.Instance.IsTeamMember(playerData.player);
		TeamMgr.Instance.IsInTeam(playerData.player);
		TeamMgr.Instance.IsTeamLeader(playerData.player);
		if (!num)
		{
			if (flag)
			{
				if (!flag6)
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				if (flag6)
				{
					mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
				}
			}
			else if (flag2 | flag3 | flag4)
			{
				if ((flag2 & flag7) || (flag2 & flag5))
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				else if ((flag3 & flag8) || (flag3 & flag5))
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				else if ((flag4 & flag9) || (flag4 & flag5))
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				else
				{
					mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
				}
			}
			else
			{
				mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
			}
			return;
		}
		if (flag10)
		{
			mapPoint.pointIcon.spriteName = m_teamPlayer;
			return;
		}
		if (TeamMgr.Instance.m_heroTeam.m_leader.m_guid == ObjGUID.GetGuid4Gs(Hero.Instance.Guid))
		{
			if (flag)
			{
				if (!flag6)
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				if (flag6)
				{
					mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
				}
			}
			else if (flag2 | flag3 | flag4)
			{
				if ((flag2 & flag7) || (flag2 & flag5))
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				else if ((flag3 & flag8) || (flag3 & flag5))
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				else if ((flag4 & flag9) || (flag4 & flag5))
				{
					mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
				}
				else
				{
					mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
				}
			}
			else
			{
				mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
			}
		}
		if (!AppGame.Instance.m_Dir.TryGetValue(TeamMgr.Instance.m_heroTeam.m_leader.m_guid, out var value))
		{
			return;
		}
		PlayerController playerController = value as PlayerController;
		if (playerController == null)
		{
			return;
		}
		bool flag11 = (long)playerController.player.GetS32Value(17u) == 1;
		playerController.player.GetS32Value(17u);
		bool flag12 = (long)playerController.player.GetS32Value(17u) == 3;
		bool flag13 = (long)playerController.player.GetS32Value(17u) == 4;
		bool flag14 = (long)playerController.player.GetS32Value(17u) == 5;
		if (flag11)
		{
			if (!flag6)
			{
				mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
			}
			if (flag6)
			{
				mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
			}
		}
		else if (flag12 | flag13 | flag14)
		{
			if ((flag12 & flag7) || (flag12 & flag5))
			{
				mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
			}
			else if ((flag13 & flag8) || (flag13 & flag5))
			{
				mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
			}
			else if ((flag14 & flag9) || (flag14 & flag5))
			{
				mapPoint.pointIcon.spriteName = m_unfamiliarPlayerName;
			}
			else
			{
				mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
			}
		}
		else
		{
			mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
		}
	}

	private void InitOtherPostion()
	{
		cacheLists.Clear();
		otherLoca.Clear();
		teamLoca.Clear();
		Dictionary<ObjGUID, LocatableController>.Enumerator enumerator = AppGame.Instance.m_Dir.GetEnumerator();
		while (enumerator.MoveNext())
		{
			if (GameState.Instance.MapPointObjReplacelist.ContainsKey(enumerator.Current.Key) || GameState.Instance.NewMapPointObjdatalist.ContainsKey(enumerator.Current.Key))
			{
				continue;
			}
			if (TeamMgr.Instance.m_heroTeam != null)
			{
				if (!TeamMgr.Instance.m_heroTeam.IsTeamMember(enumerator.Current.Key))
				{
					GameObject go = null;
					MapPoint mapPoint = null;
					go = ShowMapPointIcon(enumerator.Current.Value, go, mapPoint);
					if ((Object)(object)go != (Object)null)
					{
						otherLoca.Add(enumerator.Current.Key, go);
					}
				}
			}
			else
			{
				GameObject go2 = null;
				MapPoint mapPoint2 = null;
				go2 = ShowMapPointIcon(enumerator.Current.Value, go2, mapPoint2);
				if ((Object)(object)go2 != (Object)null)
				{
					otherLoca.Add(enumerator.Current.Key, go2);
				}
			}
		}
	}

	private void AddOtherPostion(LocatableController data)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (cacheLists.Count != 0)
		{
			Creature locatable = data.GetLocatable<Creature>();
			cacheLists[0].transform.localPosition = WorldPos2LocPos(data.PositionReal, data.PositionReal.y);
			if (!otherLoca.ContainsKey(data.Guid))
			{
				otherLoca.Add(data.Guid, cacheLists[0]);
			}
			else
			{
				otherLoca[data.Guid] = cacheLists[0];
			}
			MapPoint component = cacheLists[0].GetComponent<MapPoint>();
			component.pointIcon.width = 15;
			component.pointIcon.height = 15;
			if (locatable != null && (locatable.IsNormalMonster() || locatable.IsBOSS()))
			{
				if (locatable.IsDead())
				{
					return;
				}
				if (GameState.Instance.MapInfo.type == 23)
				{
					component.pointIcon.spriteName = "zhanche01";
					UISprite pointIcon = component.pointIcon;
					int width = (component.pointIcon.height = 40);
					pointIcon.width = width;
				}
				else
				{
					component.pointIcon.spriteName = m_CreaturePointName;
					component.pointIcon.width = 15;
					component.pointIcon.height = 15;
				}
			}
			else if (locatable != null)
			{
				if (!locatable.GetCharPrototype().charFlags.isShowMinimap)
				{
					return;
				}
				component.pointIcon.spriteName = m_NpcPointName;
			}
			else if (data.Guid.TID == 2)
			{
				if ((data as StaticObjectController).GetDropItemId() != 0)
				{
					return;
				}
				component.pointIcon.spriteName = m_staticObjectName;
			}
			else if (data.Guid == Hero.Instance.Guid)
			{
				cacheLists[0].GetComponent<MapPoint>().pointIcon.spriteName = m_PlayerPointName;
			}
			else
			{
				PlayerController playerController = data as PlayerController;
				if (playerController == null)
				{
					return;
				}
				if (GameState.Instance.MapInfo.type == 14 || GameState.Instance.MapInfo.type == 28 || GameState.Instance.MapInfo.type == 30)
				{
					ArenaTeamSide teamSide = Hero.Instance.GetTeamSide();
					ArenaTeamSide teamSide2 = playerController.GetLocatable<Player>().GetTeamSide();
					if (teamSide == teamSide2)
					{
						component.pointIcon.spriteName = "icon_0041";
					}
					else
					{
						component.pointIcon.spriteName = m_playerKillerPlayerName;
					}
				}
				else
				{
					RereshIconPK_MODE(playerController, component);
				}
				component.pointIcon.width = 15;
				component.pointIcon.height = 15;
			}
			cacheLists[0].SetActive(true);
			cacheLists.RemoveAt(0);
			return;
		}
		GameObject go = null;
		MapPoint mapPoint = null;
		go = ShowMapPointIcon(data, go, mapPoint);
		if ((Object)(object)go != (Object)null)
		{
			if (!otherLoca.ContainsKey(data.Guid))
			{
				otherLoca.Add(data.Guid, go);
			}
			else
			{
				otherLoca[data.Guid] = go;
			}
		}
	}

	private void RemoveOtherPostion(ObjGUID objGuid)
	{
		if (otherLoca.ContainsKey(objGuid))
		{
			cacheLists.Add(otherLoca[objGuid]);
			otherLoca[objGuid].SetActive(false);
			otherLoca.Remove(objGuid);
		}
	}

	private void RemoveTeamPostion(ObjGUID objGuid)
	{
		if (teamLoca.ContainsKey(objGuid))
		{
			cacheLists.Add(teamLoca[objGuid]);
			teamLoca[objGuid].SetActive(false);
			teamLoca.Remove(objGuid);
		}
	}

	private void MoveMappoint()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<ObjGUID, MapPointReplaceData> item in GameState.Instance.MapPointObjReplacelist)
		{
			if (otherLoca.TryGetValue(item.Key, out var value) && (Object)(object)value != (Object)null)
			{
				value.transform.localPosition = WorldPos2LocPos(item.Value.pos, item.Value.pos.y);
			}
		}
		foreach (KeyValuePair<ObjGUID, NewMapPointdata> item2 in GameState.Instance.NewMapPointObjdatalist)
		{
			if (otherLoca.TryGetValue(item2.Key, out var value2) && (Object)(object)value2 != (Object)null)
			{
				value2.transform.localPosition = WorldPos2LocPos(item2.Value.pos, item2.Value.pos.y);
			}
		}
	}

	private void NewMappoint()
	{
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<ObjGUID, NewMapPointdata> item in GameState.Instance.NewMapPointObjdatalist)
		{
			if (!otherLoca.ContainsKey(item.Key))
			{
				GameObject val = null;
				MapPoint mapPoint = null;
				val = FormManager.Instance.GetPrefabByName("MapPoint");
				mapPoint = val.AddComponent<MapPoint>();
				if ((Object)(object)mapPoint == (Object)null)
				{
					Object.Destroy((Object)(object)val);
					return;
				}
				CharPrototype entry = DBMgr.Instance.tblCharPrototype.GetEntry(item.Value.GetEntry);
				if (entry != null)
				{
					mapPoint.SetName(TextMgr.GetCharName(entry.charTypeId));
				}
				mapPoint.pointIcon.keepAspectRatio = UIWidget.AspectRatioSource.Free;
				((Component)mapPoint.state).gameObject.SetActive(false);
				((Component)mapPoint.nameLbl).gameObject.SetActive(true);
				((Component)mapPoint.nameBg).gameObject.SetActive(false);
				if (!((Component)mapPoint.pointIcon).gameObject.activeSelf)
				{
					((Component)mapPoint.pointIcon).gameObject.SetActive(true);
				}
				mapPoint.pointIcon.spriteName = "zhanche01";
				mapPoint.pointIcon.width = 40;
				mapPoint.pointIcon.height = 40;
				if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
				{
					val.transform.parent = m_updateCreatureObj.transform;
					val.transform.localPosition = WorldPos2LocPos(item.Value.pos, item.Value.pos.y);
					NGUITools.SetActive(val, state: true);
				}
				else
				{
					NGUITools.SetActive(val, state: false);
				}
				ObjGUID key = new ObjGUID
				{
					objGUID = item.Value.guid.objGUID
				};
				if (!otherLoca.ContainsKey(key))
				{
					otherLoca.Add(key, val);
				}
			}
			else
			{
				if (otherLoca.TryGetValue(item.Key, out var value) || !((Object)(object)value != (Object)null))
				{
					continue;
				}
				MapPoint component = value.GetComponent<MapPoint>();
				if (Object.op_Implicit((Object)(object)component))
				{
					((Component)component.nameLbl).gameObject.SetActive(true);
					component.pointIcon.spriteName = "zhanche01";
					component.pointIcon.width = 40;
					component.pointIcon.height = 40;
					CharPrototype entry2 = DBMgr.Instance.tblCharPrototype.GetEntry(item.Value.GetEntry);
					if (entry2 != null)
					{
						component.SetName(TextMgr.GetCharName(entry2.charTypeId));
					}
				}
				value.transform.localPosition = WorldPos2LocPos(item.Value.pos, item.Value.pos.y);
			}
		}
		foreach (MapPointDeleteData data in GameState.Instance.MapPointObjDeletelist)
		{
			CreatureSpawn creatureSpawn = mStaticCreatureList.Find((CreatureSpawn b) => b.spawnId == data.spawnId);
			if (creatureSpawn != null)
			{
				mStaticCreatureList.Remove(creatureSpawn);
				SetStaticCreaturesPos();
			}
		}
	}

	private void RplaceMappoint()
	{
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<ObjGUID, MapPointReplaceData> data in GameState.Instance.MapPointObjReplacelist)
		{
			CreatureSpawn creatureSpawn = mStaticCreatureList.Find((CreatureSpawn b) => b.spawnId == data.Value.spawnId);
			if (creatureSpawn == null)
			{
				continue;
			}
			mStaticCreatureList.Remove(creatureSpawn);
			SetStaticCreaturesPos();
			if (!otherLoca.ContainsKey(data.Key))
			{
				GameObject val = null;
				MapPoint mapPoint = null;
				val = FormManager.Instance.GetPrefabByName("MapPoint");
				mapPoint = val.AddComponent<MapPoint>();
				if ((Object)(object)mapPoint == (Object)null)
				{
					Object.Destroy((Object)(object)val);
					break;
				}
				mapPoint.pointIcon.keepAspectRatio = UIWidget.AspectRatioSource.Free;
				((Component)mapPoint.state).gameObject.SetActive(false);
				((Component)mapPoint.nameLbl).gameObject.SetActive(true);
				((Component)mapPoint.nameBg).gameObject.SetActive(false);
				if (!((Component)mapPoint.pointIcon).gameObject.activeSelf)
				{
					((Component)mapPoint.pointIcon).gameObject.SetActive(true);
				}
				foreach (KeyValuePair<ulong, CreatureSpawn> item in DBMgr.Instance.tblCreatureSpawn.GetHashTable())
				{
					if (item.Value.spawnId == data.Value.spawnId)
					{
						CharPrototype entry = DBMgr.Instance.tblCharPrototype.GetEntry(item.Value.entry);
						if (entry != null && entry.charFlags.isShowMinimap && entry != null)
						{
							mapPoint.SetName(TextMgr.GetCharName(entry.charTypeId));
						}
						break;
					}
				}
				mapPoint.pointIcon.spriteName = "zhanche01";
				mapPoint.pointIcon.width = 40;
				mapPoint.pointIcon.height = 40;
				if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
				{
					val.transform.parent = m_updateCreatureObj.transform;
					val.transform.localPosition = WorldPos2LocPos(data.Value.pos, data.Value.pos.y);
					NGUITools.SetActive(val, state: true);
				}
				else
				{
					NGUITools.SetActive(val, state: false);
				}
				ObjGUID key = new ObjGUID
				{
					objGUID = data.Value.guid.objGUID
				};
				if (!otherLoca.ContainsKey(key))
				{
					otherLoca.Add(key, val);
				}
			}
			else
			{
				if (otherLoca.TryGetValue(data.Key, out var value) || !((Object)(object)value != (Object)null))
				{
					continue;
				}
				MapPoint component = value.GetComponent<MapPoint>();
				if (Object.op_Implicit((Object)(object)component))
				{
					((Component)component.nameLbl).gameObject.SetActive(true);
					component.pointIcon.spriteName = "zhanche01";
					component.pointIcon.width = 40;
					component.pointIcon.height = 40;
					foreach (KeyValuePair<ulong, CreatureSpawn> item2 in DBMgr.Instance.tblCreatureSpawn.GetHashTable())
					{
						if (item2.Value.spawnId == data.Value.spawnId)
						{
							CharPrototype entry2 = DBMgr.Instance.tblCharPrototype.GetEntry(item2.Value.entry);
							if (entry2 != null && entry2.charFlags.isShowMinimap && entry2 != null)
							{
								component.SetName(TextMgr.GetCharName(entry2.charTypeId));
							}
							break;
						}
					}
				}
				value.transform.localPosition = WorldPos2LocPos(data.Value.pos, data.Value.pos.y);
			}
		}
	}

	private void DeleteInCopy()
	{
		foreach (MapPointDeleteData data in GameState.Instance.MapPointObjDeletelist)
		{
			CreatureSpawn creatureSpawn = mStaticCreatureList.Find((CreatureSpawn b) => b.spawnId == data.spawnId);
			if (creatureSpawn != null)
			{
				mStaticCreatureList.Remove(creatureSpawn);
				SetStaticCreaturesPos();
			}
		}
	}

	private void showMacrPointIcon()
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		foreach (CarInfoData item in GameState.Instance.mCarInfolist)
		{
			GameObject val = null;
			MapPoint mapPoint = null;
			val = FormManager.Instance.GetPrefabByName("MapPoint");
			mapPoint = val.AddComponent<MapPoint>();
			if ((Object)(object)mapPoint == (Object)null)
			{
				Object.Destroy((Object)(object)val);
				break;
			}
			mapPoint.pointIcon.keepAspectRatio = UIWidget.AspectRatioSource.Free;
			((Component)mapPoint.state).gameObject.SetActive(false);
			((Component)mapPoint.nameLbl).gameObject.SetActive(false);
			((Component)mapPoint.nameBg).gameObject.SetActive(false);
			if (!((Component)mapPoint.pointIcon).gameObject.activeSelf)
			{
				((Component)mapPoint.pointIcon).gameObject.SetActive(true);
			}
			mapPoint.pointIcon.spriteName = m_MacarinfoObjectName;
			mapPoint.pointIcon.width = 80;
			mapPoint.pointIcon.height = 47;
			if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
			{
				val.transform.parent = m_updateCreatureObj.transform;
				val.transform.localPosition = WorldPos2LocPos(item.m_CarPos, item.m_CarPos.y);
				NGUITools.SetActive(val, state: true);
			}
			else
			{
				NGUITools.SetActive(val, state: false);
			}
			ObjGUID key = new ObjGUID
			{
				objGUID = item.objGUID
			};
			if (!otherLoca.ContainsKey(key))
			{
				otherLoca.Add(key, val);
			}
		}
	}

	private GameObject ShowMapPointIcon(LocatableController data, GameObject go, MapPoint mapPoint)
	{
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			Creature locatable = data.GetLocatable<Creature>();
			go = FormManager.Instance.GetPrefabByName("MapPoint");
			mapPoint = go.AddComponent<MapPoint>();
			if ((Object)(object)mapPoint == (Object)null)
			{
				Object.Destroy((Object)(object)go);
				return null;
			}
			((Component)mapPoint.state).gameObject.SetActive(false);
			((Component)mapPoint.nameLbl).gameObject.SetActive(false);
			((Component)mapPoint.nameBg).gameObject.SetActive(false);
			mapPoint.pointIcon.width = 15;
			mapPoint.pointIcon.height = 15;
			if (!((Component)mapPoint.pointIcon).gameObject.activeSelf)
			{
				((Component)mapPoint.pointIcon).gameObject.SetActive(true);
			}
			if (locatable != null && (locatable.IsNormalMonster() || locatable.IsBOSS()))
			{
				if (locatable.IsDead())
				{
					Object.Destroy((Object)(object)go);
					return null;
				}
				if (GameState.Instance.MapInfo.type == 23)
				{
					mapPoint.pointIcon.spriteName = "zhanche01";
					UISprite pointIcon = mapPoint.pointIcon;
					int width = (mapPoint.pointIcon.height = 40);
					pointIcon.width = width;
				}
				else
				{
					mapPoint.pointIcon.spriteName = m_CreaturePointName;
					mapPoint.pointIcon.width = 15;
					mapPoint.pointIcon.height = 15;
				}
			}
			else if (locatable != null)
			{
				if (!locatable.GetCharPrototype().charFlags.isShowMinimap)
				{
					Object.Destroy((Object)(object)go);
					return null;
				}
				mapPoint.pointIcon.spriteName = m_NpcPointName;
			}
			else if (data.Guid.TID == 2)
			{
				if ((data as StaticObjectController).GetDropItemId() != 0)
				{
					Object.Destroy((Object)(object)go);
					return null;
				}
				mapPoint.pointIcon.spriteName = m_staticObjectName;
			}
			else if (data.Guid == Hero.Instance.Guid)
			{
				cacheLists[0].GetComponent<MapPoint>().pointIcon.spriteName = m_PlayerPointName;
			}
			else
			{
				PlayerController playerController = data as PlayerController;
				if (playerController == null)
				{
					return null;
				}
				if (GameState.Instance.MapInfo.type == 14 || GameState.Instance.MapInfo.type == 28 || GameState.Instance.MapInfo.type == 30)
				{
					ArenaTeamSide teamSide = Hero.Instance.GetTeamSide();
					ArenaTeamSide teamSide2 = playerController.GetLocatable<Player>().GetTeamSide();
					if (teamSide == teamSide2)
					{
						mapPoint.pointIcon.spriteName = "icon_0041";
					}
					else
					{
						mapPoint.pointIcon.spriteName = m_playerKillerPlayerName;
					}
				}
				else
				{
					RereshIconPK_MODE(playerController, mapPoint);
				}
				mapPoint.pointIcon.width = 15;
				mapPoint.pointIcon.height = 15;
			}
		}
		if ((Object)(object)data.m_MeshObject == (Object)null)
		{
			return null;
		}
		if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
		{
			go.transform.parent = m_updateCreatureObj.transform;
			go.transform.localPosition = WorldPos2LocPos(data.PositionReal, data.PositionReal.y);
			NGUITools.SetActive(go, state: true);
		}
		else
		{
			NGUITools.SetActive(go, state: false);
		}
		return go;
	}

	private void RefreshHeroPos()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)_texture == (Object)null))
		{
			Vector3 val = WorldPos2LocPos(Hero.Instance.Controller.PositionReal, 0f);
			Vector3 val2 = ((Component)_texture).transform.localRotation * val;
			Vector2 val3 = default(Vector2);
			((Vector2)(ref val3))._002Ector((float)((_texture.width - 1280) / 2), (float)((_texture.height - 382) / 2));
			Vector2 val4 = default(Vector2);
			((Vector2)(ref val4))._002Ector(Math.Min(Math.Abs(val3.x) - Math.Abs(val2.x), 0f), Math.Min(Math.Abs(val3.y) - Math.Abs(val2.y), 0f));
			if (val2.x < 0f)
			{
				val4.x = 0f - val4.x;
			}
			if (val2.y < 0f)
			{
				val4.y = 0f - val4.y;
			}
			m_playerPos.transform.localPosition = val2;
			Vector3 localEulerAngles = Hero.Instance.Controller.m_MeshObject.transform.localEulerAngles;
			m_playerPos.transform.localEulerAngles = new Vector3(0f, 0f, 0f - localEulerAngles.y);
			PositionCalculate();
		}
	}

	private void PositionCalculate()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		m_playerPosLbl.text = Math.Round(Hero.Instance.Controller.PositionReal.x) + "/" + Math.Round(Hero.Instance.Controller.PositionReal.z);
	}

	private void AutoFindWay()
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		List<Vector3> movePath = Hero.Instance.GetPathMoveComponent().GetMovePath();
		if (GameState.Instance.MapInfo != m_mapInfo || !Hero.Instance.IsPathMoveStateRuning() || movePath == null || movePath.Count == 0)
		{
			m_endPosGo.SetActive(false);
			m_findWayObj.gameObject.SetActive(false);
		}
		else
		{
			if (movePath == null || movePath.Count <= 0)
			{
				return;
			}
			m_findWayObj.gameObject.SetActive(true);
			int childCount = m_findWayObj.transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				((Component)m_findWayObj.transform.GetChild(i)).gameObject.SetActive(false);
			}
			m_navTargetPos = movePath[movePath.Count - 1];
			Vector3 val = Hero.Instance.Controller.PositionReal;
			int num = 0;
			float num2 = float.MaxValue;
			for (int j = 0; j < movePath.Count - 1; j++)
			{
				float num3 = Vector3.Distance(val, movePath[j]);
				if (num3 <= num2)
				{
					num2 = num3;
					num = ((!(Vector3.Distance(val, movePath[j + 1]) > Vector3.Distance(movePath[j], movePath[j + 1]))) ? (j + 1) : j);
				}
			}
			Vector3 val2 = WorldPos2LocPos(Hero.Instance.Controller.PositionReal, Hero.Instance.Controller.PositionReal.y);
			Vector3 zero = Vector3.zero;
			for (int k = num; k < movePath.Count; k++)
			{
				Vector3 val3 = movePath[k];
				zero = WorldPos2LocPos(movePath[k], movePath[k].y);
				Vector3 val4 = zero - val2;
				int num4 = (int)((double)(((Vector3)(ref val4)).magnitude / 8f) + 0.5) * 8;
				if (num4 != 0)
				{
					GameObject val5 = null;
					Transform val6 = m_findWayObj.transform.Find(k.ToString());
					if ((Object)(object)val6 != (Object)null)
					{
						val5 = ((Component)val6).gameObject;
					}
					if ((Object)(object)val5 == (Object)null)
					{
						val5 = NGUITools.AddChild(m_findWayObj, m_findWayPoint);
					}
					val5.SetActive(true);
					val5.transform.localPosition = val2;
					((Object)val5).name = k.ToString();
					UISprite component = val5.GetComponent<UISprite>();
					component.width = num4;
					Vector3 val7 = val3 - val;
					val7.y = 0f;
					((Vector3)(ref val7)).Normalize();
					Quaternion val8 = Quaternion.LookRotation(val7);
					float num5 = ((Quaternion)(ref val8)).eulerAngles.y;
					Quaternion localRotation = Quaternion.Euler(new Vector3(0f, 0f, 0f - num5 + 90f));
					((Component)component).transform.localRotation = localRotation;
					val = val3;
					val2 = zero;
				}
			}
			m_endPosGo.SetActive(true);
			m_endPosGo.transform.localPosition = WorldPos2LocPos(m_navTargetPos, m_navTargetPos.y);
		}
	}

	public void InitSetObj()
	{
		m_cardLevelGrid._OnSelect = delegate(CodeShare.UIItemSlot slot)
		{
			if (slot != null)
			{
				SelectionItemData itemData = slot.GetItemData<SelectionItemData>();
				if (itemData != null)
				{
					if (itemData.m_type == SelectionItemData.SelectionFuncType.TeleportTtpe1)
					{
						slot.gameObject.GetComponent<UIToggle>().value = !slot.gameObject.GetComponent<UIToggle>().value;
						GameSettingMgr.Instance.SetPanelValue("useSystemTeleport", slot.gameObject.GetComponent<UIToggle>().value);
					}
					if (itemData.m_type == SelectionItemData.SelectionFuncType.TeleportTtpe2)
					{
						slot.gameObject.GetComponent<UIToggle>().value = !slot.gameObject.GetComponent<UIToggle>().value;
						GameSettingMgr.Instance.SetPanelValue("useTdfTeleport", slot.gameObject.GetComponent<UIToggle>().value);
					}
					if (itemData.m_type == SelectionItemData.SelectionFuncType.TeleportTtpe3)
					{
						slot.gameObject.GetComponent<UIToggle>().value = !slot.gameObject.GetComponent<UIToggle>().value;
						GameSettingMgr.Instance.SetPanelValue("useSxTeleport", slot.gameObject.GetComponent<UIToggle>().value);
					}
					GameSettingMgr.Instance.Save();
				}
			}
		};
		List<UIItemData> initDataProvider = m_cardLevelGrid.InitDataProvider;
		SettingData mSettingData = GameSettingMgr.Instance.mSettingData;
		initDataProvider.Add(new SelectionItemData(TextMgr.GetText4UI(10900u), SelectionItemData.SelectionFuncType.TeleportTtpe1, mSettingData.useSystemTeleport));
		initDataProvider.Add(new SelectionItemData(TextMgr.GetText4UI(10901u), SelectionItemData.SelectionFuncType.TeleportTtpe2, mSettingData.useTdfTeleport));
		initDataProvider.Add(new SelectionItemData(TextMgr.GetText4UI(10902u), SelectionItemData.SelectionFuncType.TeleportTtpe3, mSettingData.useSxTeleport));
		m_cardLevelGrid.DataProvider = initDataProvider;
		m_cardLevelObj.SetActive(false);
	}

	public void OnClick_SetBtn()
	{
		m_cardLevelObj.SetActive(true);
	}

	public void OnClick_CloseLevelBtn()
	{
		m_cardLevelObj.SetActive(false);
	}

	private void OnClick_teamFlagBtn()
	{
		if (TeamMgr.Instance.m_heroTeam != null)
		{
			teamTag = !teamTag;
		}
	}

	private void OnClick_mapTexture()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (Hero.Instance.m_interactiveData.m_isInteracting)
		{
			ChatInfoManager.Instance.AddServerChatMessage(TextMgr.GetText4UI(Text4UI.Interactive_Cantdo));
			return;
		}
		Matrix4x4 worldToLocalMatrix = m_mapTexture.transform.worldToLocalMatrix;
		Vector3 val = ((Matrix4x4)(ref worldToLocalMatrix)).MultiplyPoint(UICamera.lastWorldPosition);
		Vector3 val2 = LocPos2WorldPos(val);
		if (teamTag)
		{
			if (!NavMesh.CalculatePath(Hero.Instance.Controller.PositionReal, val2, Hero.Instance.NavAreaMask, new NavMeshPath()))
			{
				teamTag = false;
			}
			else
			{
				GameSession.Instance.SendMapMake(val);
			}
			return;
		}
		AutoWay.Instance.auwoFindWay = true;
		InstGUID instGuid = InstGUID.MakeInstGuid((ushort)m_mapInfo.type, (ushort)m_mapInfo.Id);
		if (m_mapInfo.Id == GameState.Instance.MapInfo.Id)
		{
			AutoPath.Instance.RunMoveToPosition(GameState.Instance.InstanceGuid, val2);
		}
		else
		{
			AutoPath.Instance.RunMoveToPosition(instGuid, val2);
		}
	}

	public void OnClick_MapBtn()
	{
		Form.SafeClose(FormType.FORM_TYPE_ROLE_MAP);
		CleanMapPoint();
		UIMainLayer.Instance.PushForm("WorldMapWindow");
	}

	public void OnClickShowSetting()
	{
		m_btnsObj.SetActive(true);
	}

	public void OnClickCloseSetting()
	{
		m_btnsObj.SetActive(false);
	}

	public void OnClick_closeBtn()
	{
		CleanMapPoint();
		StopCoroutine(coroutine);
		CleanCreatureMapPoint();
		Form.SafeClose(FormType.FORM_TYPE_ROLE_MAP);
	}

	public void OnChange_sliders()
	{
		float value = m_sliders.value;
		mapscale = 1f + value;
		GameSettingMgr.Instance.SetPanelValue("mapScale", (int)(value * 10f));
		LoadMapTextureFinished(m_mapTexture.m_Texture);
	}

	public void OnClick_JiaBtn()
	{
		if (m_sliders.value < 1f)
		{
			m_sliders.value += 0.1f;
		}
		else
		{
			m_sliders.value = 1f;
		}
	}

	public void OnClick_JianBtn()
	{
		if (m_sliders.value > 0f)
		{
			m_sliders.value -= 0.1f;
		}
		else
		{
			m_sliders.value = 0f;
		}
	}

	public void OnClick_JianTouBtn()
	{
		if (Hero.Instance.m_interactiveData.m_isInteracting)
		{
			ChatInfoManager.Instance.AddServerChatMessage(TextMgr.GetText4UI(Text4UI.Interactive_Cantdo));
		}
		else
		{
			UIMainLayer.Instance.PushForm("VectBoxFrom", new FormParamter(m_mapInfo, new Action<bool>(VectObjTips)), isRepeat: false, iScheckCanclose: false);
		}
	}

	private void VectObjTips(bool isOpenTips)
	{
		AppGame.SetActiveSafe(m_VectObjTips, isOpenTips);
	}

	public RoleMapForm()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		m_navTargetPos = Vector3.zero;
		mStaticCreatureList = new List<CreatureSpawn>();
		mStaticObjectList = new List<StaticObjectSpawn>();
		otherLoca = new Dictionary<ObjGUID, GameObject>();
		teamLoca = new Dictionary<ObjGUID, GameObject>();
		mapId = 999u;
		coroutine = "coroutine";
		mapscale = 1f;
		m_staticObjMapPoint = new List<GameObject>();
		cacheLists = new List<GameObject>();
		base._002Ector();
	}
}
