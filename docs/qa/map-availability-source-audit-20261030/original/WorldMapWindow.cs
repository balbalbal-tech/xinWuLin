using System.Collections.Generic;
using CodeShare;
using UnityEngine;

public class WorldMapWindow : TableForm
{
	public UILabel m_CurMapName;

	public UIInput m_UserMapInput;

	public UIItemGrid m_MapGrid;

	public UISlider m_Sliders;

	public UIScrollView m_ScrollView;

	public UIScrollView m_LeftPanel;

	public GameObject m_Texture;

	public GameObject m_mapChess;

	public GameObject curMapChess;

	private MapInfo m_mapInfo;

	private MapInfo m_OthermapInfo;

	private uint SHOWmaxCOUNT = 10u;

	private uint SHOWPage = 1u;

	private long SHOWMAXPage = 13L;

	public UILabel m_countLbl;

	public GameObject m_cardLevelObj;

	public UIItemGrid m_cardLevelGrid;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		if ((Object)(object)m_Texture != (Object)null)
		{
			UIButton[] componentsInChildren = ((Component)m_Texture.transform).GetComponentsInChildren<UIButton>();
			foreach (UIButton pointdata in componentsInChildren)
			{
				pointdata.onClick.Add(new EventDelegate(delegate
				{
					OnClick(pointdata);
				}));
				UILabel component = ((Component)((Component)pointdata).transform.GetChild(0)).GetComponent<UILabel>();
				if ((Object)(object)component != (Object)null && ((Component)component).gameObject.activeSelf)
				{
					component.text = TextMgr.GetMapName(uint.Parse(((Object)pointdata).name));
				}
			}
		}
		UIItemTexture.CreateTexture(base.allGOs["$Texture"], 2600, 1950);
		UIItemTexture.CreateTexture(base.allGOs["$Texture1"], 1728, 69);
	}

	private void OnClick(UIButton button)
	{
		m_OthermapInfo = DBMgr.Instance.tblMapInfo.GetEntry(uint.Parse(((Object)button).name));
		if (m_OthermapInfo != null)
		{
			LoadOtherMapTexture();
		}
	}

	protected override void OnOpen()
	{
		IsCloseAndCantMove = true;
		base.OnOpen();
		SHOWPage = 1u;
		SHOWMAXPage = 13L;
		m_countLbl.text = SHOWPage.ToString();
		InitSetObj();
		m_UserMapInput.onChange.Add(new EventDelegate(delegate
		{
			InputChange();
		}));
		m_MapGrid._OnSelect = OnSelectedMapSlot;
		SetInitMapInfo();
		InitHeroPosAndMapPos();
	}

	private void InputChange()
	{
		if (!string.IsNullOrEmpty(m_UserMapInput.value))
		{
			Debug.LogError((object)1);
			SetMapinfoGrid(isserch: true, m_UserMapInput.value);
		}
		else
		{
			Debug.LogError((object)2);
			SetMapinfoGrid(isserch: false, string.Empty);
		}
	}

	private void InitHeroPosAndMapPos()
	{
		m_mapChess.SetActive(false);
		GameObject pos = UnityHelper.Find(m_Texture.gameObject, GameState.Instance.MapInfo.Id.ToString());
		if ((Object)(object)curMapChess != (Object)null)
		{
			Object.Destroy((Object)(object)curMapChess);
			curMapChess = null;
		}
		if ((Object)(object)pos != (Object)null && (Object)(object)curMapChess == (Object)null)
		{
			curMapChess = Object.Instantiate<GameObject>(m_mapChess, pos.gameObject.transform);
			curMapChess.SetActive(true);
		}
		m_ScrollView.ResetPosition();
		Tools.WaitOneFarmeDo(delegate
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			if ((Object)(object)curMapChess != (Object)null)
			{
				Vector3 val = default(Vector3);
				((Vector3)(ref val))._002Ector(pos.gameObject.transform.localPosition.x, pos.gameObject.transform.localPosition.y, pos.gameObject.transform.localPosition.z);
				m_ScrollView.MoveRelative(-val);
				m_ScrollView.RestrictWithinBounds(instant: true);
			}
		});
	}

	private void SetInitMapInfo()
	{
		m_mapInfo = DBMgr.Instance.tblMapInfo.GetEntry(GameState.Instance.MapInfo.Id);
		m_CurMapName.text = TextMgr.GetMapName(m_mapInfo.Id);
		SetMapinfoGrid(isserch: false, string.Empty);
	}

	private void SetMapinfoGrid(bool isserch, string serchname)
	{
		List<UIItemData> initDataProvider = m_MapGrid.InitDataProvider;
		int num = 0;
		foreach (MapInfo value in DBMgr.Instance.tblMapInfo.GetHashTable().Values)
		{
			if (value.Id == 1 || value.Id == 134 || value.Id == 67 || value.type != 1)
			{
				continue;
			}
			string mapName = TextMgr.GetMapName(value.Id);
			if (isserch)
			{
				if (mapName.Contains(serchname))
				{
					WorldMapInfoData worldMapInfoData = new WorldMapInfoData();
					worldMapInfoData.mapdata = value;
					worldMapInfoData.name = TextMgr.GetMapName(worldMapInfoData.mapdata.Id);
					initDataProvider.Add(worldMapInfoData);
				}
				continue;
			}
			if (num >= (SHOWPage - 1) * SHOWmaxCOUNT && num <= SHOWPage * SHOWmaxCOUNT)
			{
				WorldMapInfoData worldMapInfoData2 = new WorldMapInfoData();
				worldMapInfoData2.mapdata = value;
				worldMapInfoData2.name = TextMgr.GetMapName(worldMapInfoData2.mapdata.Id);
				initDataProvider.Add(worldMapInfoData2);
			}
			num++;
		}
		m_MapGrid.DataProvider = initDataProvider;
		m_MapGrid.repositionNow = true;
		m_LeftPanel.ResetPosition();
	}

	private void OnSelectedMapSlot(CodeShare.UIItemSlot slot)
	{
		if (slot != null)
		{
			WorldMapInfoData itemData = slot.GetItemData<WorldMapInfoData>();
			if (itemData != null)
			{
				m_OthermapInfo = itemData.mapdata;
				LoadOtherMapTexture();
			}
		}
	}

	private void LoadOtherMapTexture()
	{
		UIMainLayer.Instance.PushForm("RoleMapForm", new FormParamter(m_OthermapInfo));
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
		GameSettingMgr.Instance.Save();
	}

	public void OnClick_closeBtn()
	{
		SafeClose();
	}

	public void OnClick_settingBtn()
	{
	}

	public void OnClick_addBtn()
	{
		SHOWPage++;
		if (SHOWPage > SHOWMAXPage)
		{
			SHOWPage = 1u;
		}
		m_countLbl.text = SHOWPage.ToString();
		SetMapinfoGrid(isserch: false, string.Empty);
	}

	public void OnClick_subBtn()
	{
		SHOWPage--;
		if (SHOWPage < 1)
		{
			SHOWPage = (uint)SHOWMAXPage;
		}
		m_countLbl.text = SHOWPage.ToString();
		SetMapinfoGrid(isserch: false, string.Empty);
	}
}
