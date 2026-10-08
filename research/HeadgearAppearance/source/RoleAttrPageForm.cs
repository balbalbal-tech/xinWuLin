using System;
using System.Collections.Generic;
using CodeMain;
using CodeShare;
using UnityEngine;

public class RoleAttrPageForm : TableForm
{
	public UIButton m_CloseBtn;

	public UIButton m_HelpBtn;

	public UILabel m_jinRedLabel;

	public UILabel m_jinBlueLabel;

	public UILabel m_muRedLabel;

	public UILabel m_muBlueLabel;

	public UILabel m_shuiRedLabel;

	public UILabel m_shuiBlueLabel;

	public UILabel m_huoRedLabel;

	public UILabel m_huoBlueLabel;

	public UILabel m_tuRedLabel;

	public UILabel m_tuBlueLabel;

	public UILabel m_PresentExpLabel;

	public UILabel m_FittingLabel;

	public UIButton m_FightingBtn;

	public UILabel m_NeedExpLabel;

	public UILabel m_CharmLabel;

	public UIButton m_CharmBtn;

	public UIButton m_outMaBtn;

	public GameObject m_MaIntensify;

	public UIButton m_btn_Intensify;

	public UISprite m_MaIcon;

	public UIButton m_inMaBtn;

	public UIButton m_MaIntensifyClose;

	public CodeShare.UIItemGrid m_MaIntensifyGrid;

	public GameObject m_BasicAttribute;

	public GameObject m_PotentialType;

	public GameObject m_DetailedAttribute;

	public UIButton m_Btn_1;

	public UIButton m_Btn_2;

	public UIButton m_Btn_3;

	public UIButton m_Btn_4;

	public UIButton m_Btn_5;

	public UIButton m_Btn_6;

	public UIButton m_Btn_7;

	public UIButton m_Btn_8;

	public CodeShare.UIItemGrid m_EquipGrid;

	public GameObject m_bg_2_obj;

	public GameObject m_bg_1_obj;

	public GameObject m_bg_3_obj;

	public UIButton m_bg_CloseBtn;

	private UIWidget mBackTarget;

	private UICharacter3DModel mUICharacter3DModel;

	private UIItemTexture mTexturebg;

	private RoleBasicAttributeForm m_roleBasicAttributeForm;

	private RolePotentialTypeForm m_rolePotentialTypeForm;

	private RoleDetailedAttributeForm m_roleDetailedAttributeForm;

	public GameObject mcharm;

	public GameObject mfighting;

	public UIToggle m_hideFashion;

	private PlayerAttributeInfo m_attrInfo;

	public GameObject m_attributeNum;

	private CodeShare.SfxUILoader sfxAutoObjet;

	public CodeMain.SfxUILoader sfxAutoUILoader;

	public UIToggle m_useauto;

	public UILabel m_Useautoname;

	public bool isSpecialShowTips;

	private static RoleAttrPageForm mInstance;

	public UILabel m_namebtnLabel;

	public GameObject m_BoxObj2;

	public bool SpecialShowTips
	{
		get
		{
			return isSpecialShowTips;
		}
		set
		{
			isSpecialShowTips = value;
		}
	}

	public static RoleAttrPageForm Instance => mInstance;

	protected override bool ReceiveHeroAttrChange => true;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		if (base.allGOs.ContainsKey("$RoleModel"))
		{
			mBackTarget = base.allGOs["$RoleModel"].GetComponent<UIWidget>();
			mUICharacter3DModel = MonoSimpleAdapter.New<UICharacter3DModel>(base.allGOs["$RoleModel"]);
			mUICharacter3DModel.widgetSize = 480f;
		}
		if (base.allGOs.ContainsKey("$Texturebg"))
		{
			mTexturebg = UIItemTexture.CreateTexture(base.allGOs["$Texturebg"], 600, 512);
		}
		if (base.allGOs.ContainsKey("$Texture1"))
		{
			UIItemTexture.CreateTexture(base.allGOs["$Texture1"], 644, 69);
		}
		Dictionary<string, GameObject> gameObjectAllDescendants = UnityUtils.GetGameObjectAllDescendants(base.gameObject, 128);
		if (gameObjectAllDescendants.ContainsKey("charm"))
		{
			mcharm = gameObjectAllDescendants["charm"];
			mcharm.gameObject.SetActive(false);
		}
		if (gameObjectAllDescendants.ContainsKey("fighting"))
		{
			mfighting = gameObjectAllDescendants["fighting"];
			mfighting.gameObject.SetActive(false);
		}
		if (base.allGOs.ContainsKey("$sfx"))
		{
			sfxAutoUILoader = base.allGOs["$sfx"].GetComponent<CodeMain.SfxUILoader>();
		}
		if (Object.op_Implicit((Object)(object)(m_HelpBtn = null)))
		{
			((Component)m_HelpBtn).gameObject.SetActive(false);
		}
	}

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_ROLE_ATTRIBUTE;
	}

	public override bool IsNeedSetLayer()
	{
		return false;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		mInstance = this;
		if ((Object)(object)sfxAutoUILoader != (Object)null)
		{
			((Component)sfxAutoUILoader).gameObject.SetActive(false);
		}
		if ((Object)(object)m_hideFashion != (Object)null)
		{
			m_hideFashion.value = GameSettingMgr.Instance.mSettingData.hideFashion;
		}
		if ((Object)(object)mcharm != (Object)null)
		{
			mcharm.gameObject.SetActive(false);
		}
		if ((Object)(object)mfighting != (Object)null)
		{
			mfighting.gameObject.SetActive(false);
		}
		m_attrInfo = PanelAttribute.Instance.GetPlayerAttributeInfo(Hero.Instance.Guid);
		m_attrInfo.m_palyer = Hero.Instance;
		if ((Object)(object)m_BasicAttribute != (Object)null)
		{
			InitForm();
			OpenSubclassForm();
		}
		ShowOrdinaryInfo();
		RestPlayerEquip();
		RestPlayerMountEquip();
		SwitchShowDetailedAttributePanel(state: true);
		ShowWuxingValue();
		if ((Object)(object)m_useauto != (Object)null)
		{
			m_useauto.value = GameSettingMgr.Instance.mSettingData.useAutoUplevel;
		}
		if ((Object)(object)m_Useautoname != (Object)null)
		{
			m_Useautoname.text = "Auto tăng cấp, điểm";
		}
	}

	private void InitForm()
	{
		if (m_roleBasicAttributeForm == null)
		{
			m_roleBasicAttributeForm = MonoNode.New<RoleBasicAttributeForm>(m_BasicAttribute);
			m_BasicAttribute.SetActive(false);
		}
		if (m_rolePotentialTypeForm == null)
		{
			m_rolePotentialTypeForm = MonoNode.New<RolePotentialTypeForm>(m_PotentialType);
			m_PotentialType.SetActive(false);
		}
		if (m_roleDetailedAttributeForm == null)
		{
			m_roleDetailedAttributeForm = MonoNode.New<RoleDetailedAttributeForm>(m_DetailedAttribute);
			m_DetailedAttribute.SetActive(false);
		}
	}

	private void OpenSubclassForm()
	{
		m_roleBasicAttributeForm.SetupArg(new FormParamter(m_attrInfo));
		m_roleBasicAttributeForm.Open();
		m_rolePotentialTypeForm.SetupArg(new FormParamter(m_attrInfo));
		m_rolePotentialTypeForm.Open();
		m_roleDetailedAttributeForm.SetupArg(new FormParamter(m_attrInfo));
		m_roleDetailedAttributeForm.Open();
	}

	private void CloseSubclassForm()
	{
		m_roleBasicAttributeForm.Close();
		m_rolePotentialTypeForm.Close();
		m_roleDetailedAttributeForm.Close();
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		base.OnMPEventHandler(args);
		switch (args.Type)
		{
		case MPETypes.OnItemHandler:
			RestPlayerEquip();
			RestPlayerMountEquip();
			SwitchShowDetailedAttributePanel(state: true);
			break;
		case MPETypes.HeroAttrChanged:
			ShowWuxingValue();
			if (m_roleBasicAttributeForm != null)
			{
				m_roleBasicAttributeForm.Dirty(isImmediate: false);
				m_rolePotentialTypeForm.Dirty(isImmediate: false);
				m_roleDetailedAttributeForm.Dirty(isImmediate: false);
			}
			break;
		case MPETypes.Tutorial_10:
			SendManualLevelup(6);
			break;
		case MPETypes.Tutorial_17:
			SendManualLevelup(3);
			break;
		case MPETypes.Tutorial_176:
			if ((Object)(object)m_useauto != (Object)null)
			{
				m_useauto.value = true;
			}
			break;
		}
	}

	private void SendManualLevelup(int count)
	{
		for (int i = 0; i < count; i++)
		{
			NetPacket pck = NetPacket.New(622);
			GameSession.Instance.SendAndDropNetPacket(pck);
		}
	}

	private void LoadPlayer3DModel()
	{
		if ((Object)(object)mBackTarget != (Object)null && mUICharacter3DModel != null)
		{
			mUICharacter3DModel.m_backTarget = mBackTarget;
			mUICharacter3DModel.LoadModle(mBackTarget, Hero.Instance.CfgId);
		}
	}

	private void ShowOrdinaryInfo()
	{
		ShowPlayerExp();
		if ((Object)(object)m_FittingLabel != (Object)null)
		{
			m_FittingLabel.text = Hero.Instance.m_Fighting.ToString();
		}
		if ((Object)(object)m_CharmLabel != (Object)null)
		{
			m_CharmLabel.text = "0";
		}
	}

	private void ShowPlayerExp()
	{
		if ((Object)(object)m_PresentExpLabel != (Object)null)
		{
			m_PresentExpLabel.text = Hero.Instance.Exp.ToString();
		}
		DBMgr.Instance.tblPalyLevelinfo.GetHashTable();
		Paly_Levelinfo entry = DBMgr.Instance.tblPalyLevelinfo.GetEntry((ulong)Hero.Instance.Level);
		if ((Object)(object)m_NeedExpLabel != (Object)null)
		{
			m_NeedExpLabel.text = entry.Exp.ToString();
		}
	}

	protected virtual void RestPlayerMountEquip()
	{
		if (m_MaIntensifyGrid == null)
		{
			return;
		}
		List<UIItemData> initDataProvider = m_MaIntensifyGrid.InitDataProvider;
		Item[] items = Hero.Instance.GetItemStorage().GetItems(ItemSlotType.ItemSlotEquipType);
		for (int i = 25; i < 28; i++)
		{
			if (items[i] != null)
			{
				items[i].canPutIn = Item.INPUT_TYPE.NORMAL;
			}
			if (isSpecialShowTips && items[i] != null)
			{
				items[i].canPutIn = Item.INPUT_TYPE.CANPUTIN;
			}
			initDataProvider.Add(items[i]);
		}
		m_MaIntensifyGrid.DataProvider = initDataProvider;
	}

	protected virtual void RestPlayerEquip()
	{
		List<UIItemData> initDataProvider = m_EquipGrid.InitDataProvider;
		uint helmModle = 0u;
		uint armorModle = 0u;
		uint trousersModle = 0u;
		uint helmPendant = 0u;
		uint armorPendant = 0u;
		uint trousersPendant = 0u;
		Item[] items = Hero.Instance.GetItemStorage().GetItems(ItemSlotType.ItemSlotEquipType);
		Item wp = null;
		for (int i = 0; i < 25; i++)
		{
			if (isSpecialShowTips && items[i] != null)
			{
				items[i].canPutIn = Item.INPUT_TYPE.CANPUTIN;
			}
			if (items[i] != null)
			{
				items[i].canPutIn = Item.INPUT_TYPE.NORMAL;
				if (GameSettingMgr.Instance.mSettingData.hideFashion && i + 1 != 18 && i + 1 != 20)
				{
					_ = i + 1;
					_ = 22;
				}
				switch (i + 1)
				{
				case 1:
				case 18:
					helmModle = ((!GameSettingMgr.Instance.mSettingData.hideFashion) ? items[i].GetItemModelID() : 0u);
					break;
				case 3:
				case 20:
					armorModle = ((!GameSettingMgr.Instance.mSettingData.hideFashion) ? items[i].GetItemModelID() : 0u);
					break;
				case 5:
				case 22:
					trousersModle = ((!GameSettingMgr.Instance.mSettingData.hideFashion) ? items[i].GetItemModelID() : 0u);
					break;
				case 17:
					helmPendant = items[i].GetItemModelID();
					break;
				case 19:
					armorPendant = items[i].GetItemModelID();
					break;
				case 21:
					trousersPendant = items[i].GetItemModelID();
					break;
				case 11:
					wp = items[i];
					break;
				}
			}
			initDataProvider.Add(items[i]);
		}
		m_EquipGrid.DataProvider = initDataProvider;
		if (mUICharacter3DModel != null)
		{
			mUICharacter3DModel.LoadModle(mBackTarget, Hero.Instance.CfgId, helmModle, armorModle, trousersModle, helmPendant, armorPendant, trousersPendant, wp);
		}
	}

	protected override void myOnAttrDataChanged(uint attrId)
	{
		if (!((Object)(object)base.gameObject == (Object)null) && base.gameObject.activeSelf)
		{
			base.myOnAttrDataChanged(attrId);
			if (attrId == ObjectProperty.OBJECT_VALUE64_START + 22 || attrId == ObjectProperty.OBJECT_VALUE64_START + 23)
			{
				ShowPlayerExp();
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if ((Object)(object)m_BasicAttribute != (Object)null)
		{
			CloseSubclassForm();
		}
	}

	public void SetNametextLab(string lab)
	{
		if ((Object)(object)m_BoxObj2 != (Object)null)
		{
			m_BoxObj2.gameObject.SetActive(true);
		}
		if ((Object)(object)m_namebtnLabel != (Object)null)
		{
			m_namebtnLabel.text = lab;
		}
	}

	public void OnClick_closeobj2Container()
	{
		m_BoxObj2.gameObject.SetActive(false);
	}

	private void PoPText()
	{
		UIMainLayer.Instance.PopForm();
		UIMainLayer.Instance.PushForm("MountForgeForm");
	}

	private void SwitchShowDetailedAttributePanel(bool state)
	{
		if ((Object)(object)m_bg_2_obj != (Object)null)
		{
			AppGame.SetActiveSafe(m_bg_2_obj, state);
		}
		if ((Object)(object)m_bg_1_obj != (Object)null)
		{
			AppGame.SetActiveSafe(m_bg_1_obj, state);
		}
		if ((Object)(object)m_bg_3_obj != (Object)null)
		{
			AppGame.SetActiveSafe(m_bg_3_obj, state);
		}
		if ((Object)(object)m_DetailedAttribute != (Object)null)
		{
			AppGame.SetActiveSafe(m_DetailedAttribute, state);
		}
		if ((Object)(object)m_BasicAttribute != (Object)null)
		{
			AppGame.SetActiveSafe(m_BasicAttribute, state);
		}
		if ((Object)(object)m_PotentialType != (Object)null)
		{
			AppGame.SetActiveSafe(m_PotentialType, state);
		}
		if ((Object)(object)m_Btn_7 != (Object)null)
		{
			AppGame.SetActiveSafe(((Component)m_Btn_7).gameObject, state);
		}
		if ((Object)(object)m_Btn_8 != (Object)null)
		{
			AppGame.SetActiveSafe(((Component)m_Btn_8).gameObject, !state);
		}
	}

	private void ShowWuxingValue()
	{
		if ((Object)(object)m_jinRedLabel != (Object)null)
		{
			m_jinRedLabel.fontSize = 25;
			m_jinRedLabel.pivot = UIWidget.Pivot.TopLeft;
			m_jinRedLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_metal_attack_point_add, ATTRTYPE.state_element_all_attack_point_add);
		}
		if ((Object)(object)m_jinBlueLabel != (Object)null)
		{
			m_jinBlueLabel.fontSize = 25;
			m_jinBlueLabel.pivot = UIWidget.Pivot.BottomLeft;
			m_jinBlueLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_metal_defend_point_add, ATTRTYPE.state_element_all_defend_point_add);
		}
		if ((Object)(object)m_muRedLabel != (Object)null)
		{
			m_muRedLabel.fontSize = 25;
			m_muRedLabel.pivot = UIWidget.Pivot.TopLeft;
			m_muRedLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_wood_attack_point_add, ATTRTYPE.state_element_all_attack_point_add);
		}
		if ((Object)(object)m_muBlueLabel != (Object)null)
		{
			m_muBlueLabel.fontSize = 25;
			m_muBlueLabel.pivot = UIWidget.Pivot.BottomLeft;
			m_muBlueLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_wood_defend_point_add, ATTRTYPE.state_element_all_defend_point_add);
		}
		if ((Object)(object)m_shuiRedLabel != (Object)null)
		{
			m_shuiRedLabel.fontSize = 25;
			m_shuiRedLabel.pivot = UIWidget.Pivot.TopLeft;
			m_shuiRedLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_water_attack_point_add, ATTRTYPE.state_element_all_attack_point_add);
		}
		if ((Object)(object)m_shuiBlueLabel != (Object)null)
		{
			m_shuiBlueLabel.fontSize = 25;
			m_shuiBlueLabel.pivot = UIWidget.Pivot.BottomLeft;
			m_shuiBlueLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_water_defend_point_add, ATTRTYPE.state_element_all_defend_point_add);
		}
		if ((Object)(object)m_huoRedLabel != (Object)null)
		{
			m_huoRedLabel.fontSize = 25;
			m_huoRedLabel.pivot = UIWidget.Pivot.TopLeft;
			m_huoRedLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_fire_attack_point_add, ATTRTYPE.state_element_all_attack_point_add);
		}
		if ((Object)(object)m_huoBlueLabel != (Object)null)
		{
			m_huoBlueLabel.fontSize = 25;
			m_huoBlueLabel.pivot = UIWidget.Pivot.BottomLeft;
			m_huoBlueLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_fire_defend_point_add, ATTRTYPE.state_element_all_defend_point_add);
		}
		if ((Object)(object)m_tuRedLabel != (Object)null)
		{
			m_tuRedLabel.fontSize = 25;
			m_tuRedLabel.pivot = UIWidget.Pivot.TopLeft;
			m_tuRedLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_earth_attack_point_add, ATTRTYPE.state_element_all_attack_point_add);
		}
		if ((Object)(object)m_tuBlueLabel != (Object)null)
		{
			m_tuBlueLabel.fontSize = 25;
			m_tuBlueLabel.pivot = UIWidget.Pivot.BottomLeft;
			m_tuBlueLabel.text = GetATTRTYPEStr(ATTRTYPE.state_element_earth_defend_point_add, ATTRTYPE.state_element_all_defend_point_add);
		}
	}

	private string GetATTRTYPEStr(ATTRTYPE att1, ATTRTYPE att2)
	{
		return Math.Floor(DataManager.GetRoleAttValue(m_attrInfo, att1) + DataManager.GetRoleAttValue(m_attrInfo, att2)).ToString();
	}

	public void OnChange_hideFashion()
	{
		GameSettingMgr.Instance.SetPanelValue("hideFashion", m_hideFashion.value);
		RestPlayerEquip();
	}

	public void OnClick_Btn_1()
	{
		UIMainLayer.Instance.PushForm("PrestigeForm");
	}

	public void OnClick_Btn_2()
	{
		UIMainLayer.Instance.PushForm("MeridianForm");
	}

	public void OnClick_Btn_3()
	{
		UIMainLayer.Instance.PushForm("BattleSoulForm");
	}

	public void OnClick_Btn_4()
	{
		UIMainLayer.Instance.PopForm();
		UIMainLayer.Instance.PushForm("WuXingZhanYinForm");
	}

	public void OnClick_Btn_5()
	{
		UIMainLayer.Instance.PopForm();
		UIMainLayer.Instance.PushForm("CangHaiYiZhuForm");
	}

	public void OnClick_Btn_7()
	{
		SwitchShowDetailedAttributePanel(state: false);
	}

	public void OnClick_Btn_8()
	{
		SwitchShowDetailedAttributePanel(state: true);
	}

	public void OnClick_FightingBtn()
	{
		PoPText();
	}

	public void OnClick_CharmBtn()
	{
		PoPText();
	}

	public void OnClick_outMaBtn()
	{
		m_MaIntensify.SetActive(true);
	}

	public void OnClick_inMaBtn()
	{
		m_MaIntensify.SetActive(false);
	}

	public void OnClick_MaIntensifyClose()
	{
		m_MaIntensify.SetActive(false);
	}

	public void OnClick_btn_Intensify()
	{
		PoPText();
	}

	public void OnClick_Btn_6()
	{
		if (Hero.Instance.Level < DataManager.GetGlobalValue(global_value_Id.EquipSmeltParam).value)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MeltForm_ReqLevel, DataManager.GetGlobalValue(global_value_Id.EquipSmeltParam).value);
			return;
		}
		SafeClose();
		UIMainLayer.Instance.PushForm("MeltForm");
	}

	public void OnClick_ManuallevelupBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxAutoUILoader).gameObject.SetActive(true);
		if (sfxAutoObjet == null)
		{
			sfxAutoObjet = new CodeShare.SfxUILoader(sfxAutoUILoader, "sfx_ui_dianjifang_cheng", new Vector3(130f, 130f, 130f), null, sfxAutoUILoader.Target);
		}
		else
		{
			sfxAutoObjet.SetSfxName("sfx_ui_dianjifang_cheng");
		}
		SendManualLevelup(1);
	}

	public void OnClick_CloseBtn()
	{
		UIMainLayer.Instance.PopForm();
	}

	public void OnClick_HelpBtn()
	{
		PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.DEMO_HINT_TEXT);
	}

	public void OnClick_bg_CloseBtn()
	{
		UIMainLayer.Instance.PopForm();
	}

	public void OnChange_useauto()
	{
		GameSettingMgr.Instance.SetPanelValue("useAutoUplevel", m_useauto.value);
		GameSettingMgr.Instance.Save();
		MPEventManager.Instance.AddNewEvent(MPETypes.EEFREASH_CHANGE_AUTOUP);
	}
}
