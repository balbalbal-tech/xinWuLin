using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CodeMain;
using CodeShare;
using GameFramework;
using UnityEngine;

public class MainWindow : TableForm
{
	public UISlider m_myHpSlider;

	public UISlider m_myMpSlider;

	public UILabel m_hpLbl;

	public UILabel m_mpLbl;

	public UISlider m_myJlSlider;

	public UILabel m_JlLbl;

	public SkillGroupCtrl mSkillGroupCtrl;

	public ChatPanel mChatForm;

	public RoleTaskWindow taskWindow;

	public GameObject m_itemQuickUseForm;

	public GameObject m_menuGo;

	public GameObject tipsBtn;

	public UISlider m_expSlider;

	public UILabel m_lblexp;

	public CodeShare.UIItemGrid m_heroBuffGrid;

	public GameObject taskFinishPanel;

	public GameObject m_bomObj;

	public UISprite m_playerHead;

	public UILabel m_HeroLevel;

	public UILabel m_time;

	public UILabel m_playerName;

	public GameObject m_menuBtn;

	public GameObject m_opened;

	public GameObject m_mountBtn;

	public UISprite m_playerIcon;

	public UISprite m_posunIcon;

	public GameObject m_cancelInteractiveBtn;

	public GameObject m_sitBtn;

	public GameObject m_moveBtn;

	public GameObject m_changeTempAcc;

	private uint m_chantSpellID;

	private float m_startChantTime;

	private float m_endChantTime;

	private Coroutine m_chantCoroutine;

	public UILabel m_spellChantName;

	public UIProgressBar m_spellChantProgress;

	public UIProgressBar m_spellJuQiProgress;

	public UILabel m_spellJuqiName;

	public UISprite m_shaQiShow;

	public bool isManualfirstenter;

	public GameObject m_Manuallevelup;

	public GameObject m_PetHud;

	public UISprite m_PetHeadIcon;

	public UISprite m_PetJianzhuangIcon;

	public UILabel m_PetJianzhuangLbl;

	public UILabel m_PetPureLbl;

	public UILabel m_PetSpiritualLbl;

	public UILabel m_PetName;

	public UISlider m_PetJianzhuangSlider;

	public UISlider m_PetPureSlider;

	public UISlider m_PetSpiritualSlider;

	public UIButton m_PetHeadBtn;

	public List<bool> m_PetSetting;

	public PetStorage m_PetStorage;

	public List<LocatableController> m_PetPickUpList = new List<LocatableController>();

	public List<Item> m_PetNeedSellItemList = new List<Item>();

	public List<LocatableController> m_PlayerKillMansters = new List<LocatableController>();

	public Item m_PetSellItem;

	public bool petIsPickingUp;

	public uint m_PetLimitLv;

	public uint m_PetBlueCount;

	public uint m_StrongValue;

	public uint m_SpiritualValue;

	public uint m_DepurativeValue;

	public float m_PetAutoTalkDuringTime;

	public uint m_TotalSellPrice;

	public GameObject m_SummonHud;

	public UILabel m_SummonHpLbl;

	public UILabel m_SummonName;

	public UILabel m_SummonLv;

	public UISlider m_SummonHpSlider;

	public UISprite m_SummonStateSprite;

	public UISprite m_SummonStateBtn;

	private List<UIItemData> heroBuffList = new List<UIItemData>();

	public GameObject m_heroMsgHint;

	public GameObject m_mailMsgHint;

	public GameObject m_Btns;

	private bool isOpen = true;

	public GameObject m_taskBtn;

	private static MainWindow mInstance;

	public static bool autoCombatControl;

	public GameObject m_RoleTaskWindow;

	public CodeShare.UIItemGrid m_dungeonInfoGrid;

	public GameObject m_taskObj;

	public GameObject m_BasicBtn;

	public UIButton m_PickUpItemsBtn;

	private LocatableController m_selectInteractionTarget;

	public UISprite m_PKModeIcon;

	public GameObject m_BootomBtnOpen;

	public GameObject m_BootomBtnClose;

	public GameObject m_BootomBtn;

	public GameObject m_commerceQuestbtn;

	public GameObject m_AttributeBtn;

	public GameObject m_PKMode;

	public PKModeView pKMode;

	public ShowChat showChat;

	public GameObject m_HongQiRedDot;

	public bool isShowHongQiRedDot;

	private string m_commerceQuestTitie;

	public GameObject m_huaShanPlayObj;

	public UILabel m_huaShan_info;

	public CodeShare.UIItemGrid m_huaShan_rankGrid;

	private uint m_huaShan_spellLevel;

	private ulong m_huaShan_totalDamage;

	private Dictionary<ObjGUID, HuaShan_RankInfoData> m_huaShanRankDic;

	public GameObject m_ZhanChangPlayPage;

	public ZhanChangPlayPage ZhanChangPlayPage;

	public CodeShare.UIItemGrid m_zhanchangsfxGrid;

	public GameObject m_LiaodiyiyunPage;

	public LiaodiyiyunPage LiaodiyiyunPage;

	public GameObject m_npcChatBtn;

	private LocatableController m_selectNpcChatTargetObject;

	private Dictionary<int, DungeonInfoItemData> m_dungeonInfoDic = new Dictionary<int, DungeonInfoItemData>();

	public GameObject m_ActivityTimeGo;

	public ActivityTimeForm ActivityTime;

	public GameObject m_OtherActivityTimeGo;

	public OtherActivityTimeForm OtherActivityTime;

	public UILabel m_ActivityTimelab;

	private bool mOtherActivityIsOpen = true;

	public UILabel m_timeLabel;

	public GameObject m_OtherActivityGrid;

	public GameObject m_ActivityShowBtn;

	private CodeShare.SfxUILoader sfxAutoObjet;

	public CodeMain.SfxUILoader sfxAutoUILoader;

	private CodeShare.SfxUILoader sfxSettingObj;

	public CodeMain.SfxUILoader sfxSettingUILoader;

	private CodeShare.SfxUILoader sfxAutoBtnObj;

	public CodeMain.SfxUILoader sfxAutoBtnUILoader;

	private CodeShare.SfxUILoader sfxShanHeBtnObj;

	public CodeMain.SfxUILoader sfxShanHeBtnUILoader;

	private CodeShare.SfxUILoader sfxcardBookBtnObj;

	public CodeMain.SfxUILoader sfxcardBookBtnUILoader;

	private CodeShare.SfxUILoader sfxImperialStreetBtnObj;

	public CodeMain.SfxUILoader sfxImperialStreetBtnUILoader;

	private CodeShare.SfxUILoader sfxLevelBenefitBtnObj;

	public CodeMain.SfxUILoader sfxLevelBenefitBtnUILoader;

	private CodeShare.SfxUILoader sfxBagBtnObj;

	public CodeMain.SfxUILoader sfxBagBtnUILoader;

	private CodeShare.SfxUILoader sfxskillFormBtnObj;

	public CodeMain.SfxUILoader sfxskillFormBtnUILoader;

	private CodeShare.SfxUILoader sfxAttributeBtnObj;

	public CodeMain.SfxUILoader sfxAttributeBtnUILoader;

	private CodeShare.SfxUILoader sfxQuestListBtnObj;

	public CodeMain.SfxUILoader sfxQuestListBtnUILoader;

	private CodeShare.SfxUILoader sfxHongQiBtnObj;

	public CodeMain.SfxUILoader sfxHongQiBtnUILoader;

	private CodeShare.SfxUILoader sfxChatBtnObj;

	public CodeMain.SfxUILoader sfxChatBtnUILoader;

	private CodeShare.SfxUILoader sfxmountBtnObj;

	public CodeMain.SfxUILoader sfxmountBtnUILoader;

	private CodeShare.SfxUILoader sfxmoveBtnObj;

	public CodeMain.SfxUILoader sfxmoveBtnUILoader;

	private CodeShare.SfxUILoader sfxsitBtnObj;

	public CodeMain.SfxUILoader sfxsitBtnUILoader;

	private CodeShare.SfxUILoader sfxInteractiveActionObj;

	public CodeMain.SfxUILoader sfxInteractiveActionUILoader;

	private CodeShare.SfxUILoader sfxGuideObj;

	public CodeMain.SfxUILoader sfxGuideUILoader;

	private CodeShare.SfxUILoader sfxhelpGuideObj;

	public CodeMain.SfxUILoader sfxhelpGuideUILoader;

	public CodeMain.SfxUILoader sfxAchieveDicUILoader;

	private CodeShare.SfxUILoader sfxAchieveDicClickObj;

	public CodeMain.SfxUILoader sfxAchieveDicClickUILoader;

	public CodeMain.SfxUILoader sfxAchieveFuliUILoader;

	private CodeShare.SfxUILoader sfxAchieveFuliClickObj;

	public CodeMain.SfxUILoader sfxAchieveFuliClickUILoader;

	public CodeMain.SfxUILoader sfxAchieveDayFuliUILoader;

	private CodeShare.SfxUILoader sfxAchieveDayFuliClickObj;

	public CodeMain.SfxUILoader sfxAchieveDayFuliClickUILoader;

	public CodeMain.SfxUILoader sfxAchieveTeQuanUILoader;

	private CodeShare.SfxUILoader sfxAchieveTeQuanClickObj;

	public CodeMain.SfxUILoader sfxAchieveTeQuanClickUILoader;

	private CodeShare.SfxUILoader sfxMonthlyRushObj;

	public CodeMain.SfxUILoader sfxMonthlyRushUILoader;

	private CodeShare.SfxUILoader sfxFirstRushObj;

	public CodeMain.SfxUILoader sfxFirstRushUILoader;

	public CodeMain.SfxUILoader sfxAchiev430UILoader;

	private CodeShare.SfxUILoader sfxAchieve430ClickObj;

	public CodeMain.SfxUILoader sfxAchieve430ClickUILoader;

	public GameObject m_FirstRushRedDot;

	public GameObject m_MonthlyRushRedDot;

	public UIButton m_MonthlyRushBtn;

	public UI2DSprite m_RedWarnObjON;

	public UI2DSprite m_BlueWarnObjON;

	public GameObject m_autoOn;

	public GameObject m_autoOff;

	private bool mAutoState;

	public GameObject m_TargetOff;

	public GameObject m_TargetOn;

	public bool mTargetState;

	public bool m_switchBaseState = true;

	public GameObject m_switchBase1;

	public GameObject m_switchBase2;

	public UIPositionTweener m_btnMenuTweener;

	public bool m_switchTweenerState = true;

	public UIButton m_switchTweenerBtn;

	public UISlider m_tianmenSlider;

	public GameObject m_TianmenBtn;

	public UISlider m_gczSlider;

	public UILabel m_gczFlag;

	public SecondHeadForm OtherHead;

	public long lastheroHP;

	public long lastheroMP;

	public UISlider m_myBossSlider;

	public UILabel m_boxmpLbl;

	public UILabel m_BossNamelab;

	public bool ISopenBossView;

	private bool isShowedRedWarn;

	private bool isShowedBlueWarn;

	private double mPotencyPoint;

	private double mPotentialAddMax;

	private bool isstartADD;

	public GameObject m_closed;

	private bool IsOpenPKMode;

	public bool IsOpen => isOpen;

	public bool OtherActivityIsOpen => mOtherActivityIsOpen;

	protected override bool ReceiveHeroAttrChange => true;

	public static MainWindow Instance => mInstance;

	public override FormType GetFormType()
	{
		return FormType.FORM_TYPE_MAINVIEW;
	}

	protected override void OnInitialize()
	{
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		base.OnInitialize();
		Lock_allGOs_FromDustbin();
		taskWindow = RoleTaskWindow.New(base.allGOs["$RoleTaskWindow?"]);
		mChatForm = ChatPanel.New(base.allGOs["$ChatPanel?"]);
		pKMode = PKModeView.New(base.allGOs["$PKModeView?"]);
		showChat = ShowChat.New(base.allGOs["$ShowChat?"]);
		ActivityTime = ActivityTimeForm.New(base.allGOs["$ActivityTimeGo?"]);
		OtherActivityTime = OtherActivityTimeForm.New(base.allGOs["$OtherActivityTimeGo?"]);
		ZhanChangPlayPage = ZhanChangPlayPage.New(base.allGOs["$ZhanChangPlayPage?"]);
		LiaodiyiyunPage = LiaodiyiyunPage.New(base.allGOs["$LiaodiyiyunPage?"]);
		OtherHead = SecondHeadForm.New(base.allGOs["$OtherPlayerHead?"]);
		OtherHead.transform.localPosition = new Vector3(30f, 0f, 0f);
		InitBtnSFX();
		m_dungeonInfoGrid.bNeedChildUpdate = true;
	}

	private void InitBtnSFX()
	{
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0341: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		sfxAutoUILoader = base.allGOs["$autosfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxSettingUILoader = base.allGOs["$Settingsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxAutoBtnUILoader = base.allGOs["$Autobtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxShanHeBtnUILoader = base.allGOs["$ShanHesfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxcardBookBtnUILoader = base.allGOs["$cardBooksfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxImperialStreetBtnUILoader = base.allGOs["$ImperialStreetsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxBagBtnUILoader = base.allGOs["$bagBtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxskillFormBtnUILoader = base.allGOs["$skillFormBtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxAttributeBtnUILoader = base.allGOs["$AttributeBtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxQuestListBtnUILoader = base.allGOs["$QuestListBtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxHongQiBtnUILoader = base.allGOs["$HongQisfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxChatBtnUILoader = base.allGOs["$Chatsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxmountBtnUILoader = base.allGOs["$mountBtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxmoveBtnUILoader = base.allGOs["$moveBtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxsitBtnUILoader = base.allGOs["$sitBtnsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxInteractiveActionUILoader = base.allGOs["$InteractiveActionsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxLevelBenefitBtnUILoader = base.allGOs["$LevelBenefitsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxGuideUILoader = base.allGOs["$Guidesfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxhelpGuideUILoader = base.allGOs["$helpGuidesfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxAchieveDicClickUILoader = base.allGOs["$AchieveDicClicksfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxMonthlyRushUILoader = base.allGOs["$MonthlyRushsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxFirstRushUILoader = base.allGOs["$FirstRushsfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxAchieveFuliClickUILoader = base.allGOs["$AchieveFuliClicksfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxAchieveDayFuliClickUILoader = base.allGOs["$AchieveDayFuliClicksfx"].GetComponent<CodeMain.SfxUILoader>();
		sfxAchieveTeQuanClickUILoader = base.allGOs["$AchieveTeQuanClicksfx"].GetComponent<CodeMain.SfxUILoader>();
		CodeMain.SfxUILoader component = base.allGOs["$AutoOnsfx"].GetComponent<CodeMain.SfxUILoader>();
		new CodeShare.SfxUILoader(component, "sfx_ui_square1", component.m_scale, component.m_target);
		sfxAchieveDicUILoader = base.allGOs["$AchieveDicsfx"].GetComponent<CodeMain.SfxUILoader>();
		new CodeShare.SfxUILoader(sfxAchieveDicUILoader, "sfx_ui_event", sfxAchieveDicUILoader.m_scale, sfxAchieveDicUILoader.m_target);
		sfxAchieveFuliUILoader = base.allGOs["$AchieveFulifx"].GetComponent<CodeMain.SfxUILoader>();
		new CodeShare.SfxUILoader(sfxAchieveFuliUILoader, "sfx_ui_fuli", sfxAchieveFuliUILoader.m_scale, sfxAchieveFuliUILoader.m_target);
		sfxAchieveDayFuliUILoader = base.allGOs["$AchieveDayFulifx"].GetComponent<CodeMain.SfxUILoader>();
		new CodeShare.SfxUILoader(sfxAchieveDayFuliUILoader, "sfx_ui_libao", sfxAchieveDayFuliUILoader.m_scale, sfxAchieveDayFuliUILoader.m_target);
		sfxAchieveTeQuanUILoader = base.allGOs["$AchieveTeQuanfx"].GetComponent<CodeMain.SfxUILoader>();
		new CodeShare.SfxUILoader(sfxAchieveTeQuanUILoader, "sfx_ui_tequan", sfxAchieveTeQuanUILoader.m_scale, sfxAchieveTeQuanUILoader.m_target);
		sfxAchiev430UILoader = base.allGOs["$Achieve430sfx"].GetComponent<CodeMain.SfxUILoader>();
		new CodeShare.SfxUILoader(sfxAchiev430UILoader, "sfx_ui_buttonframe", sfxAchiev430UILoader.m_scale, sfxAchiev430UILoader.m_target);
		((Component)sfxAchiev430UILoader).gameObject.SetActive(false);
	}

	public void Init2DSpInfo()
	{
		m_RedWarnObjON.width = AppGame.GetAdaptationWidth();
		m_RedWarnObjON.height = AppGame.GetAdaptationHeight();
		m_RedWarnObjON.alpha = 0.7f;
		m_BlueWarnObjON.width = AppGame.GetAdaptationWidth();
		m_BlueWarnObjON.height = AppGame.GetAdaptationHeight();
		m_BlueWarnObjON.alpha = 0.7f;
	}

	protected override void RefreshRedDot()
	{
		base.RefreshRedDot();
		Tools.DelayToInvokeDo(delegate
		{
			isShowHongQiRedDot = false;
			if ((Object)(object)m_HongQiRedDot != (Object)null)
			{
				AppGame.SetActiveSafe(m_HongQiRedDot, isShowHongQiRedDot);
			}
		}, 30f);
		AppGame.SetActiveSafe(m_HongQiRedDot, isShowHongQiRedDot);
	}

	protected override void Awake()
	{
		base.Awake();
		mInstance = this;
		m_heroBuffGrid.bNeedChildUpdate = true;
	}

	private void RestGenderIcon()
	{
		if (Hero.Instance.Gender == PlayerGender.Female)
		{
			((Component)m_AttributeBtn.transform).GetComponent<UISprite>().spriteName = "14";
			((Component)m_AttributeBtn.transform).GetComponent<UIButton>().normalSprite = "14";
		}
		else
		{
			((Component)m_AttributeBtn.transform).GetComponent<UISprite>().spriteName = "28";
			((Component)m_AttributeBtn.transform).GetComponent<UIButton>().normalSprite = "28";
		}
	}

	protected override void OnOpen()
	{
		isPlayOpenMusic = false;
		base.OnOpen();
		Init2DSpInfo();
		SetMountIconState();
		SetSitIconState(isop: false);
		showChat.ShowChatPanel(show: true);
		RefreshPKMode();
		GetPlayerHead();
		RefreshHPMP();
		RefreshExpBar();
		RefreshPhysicalPower();
		RefreshCurMapTimeinfo();
		RefreshSwitchBtnShow();
		RereshOtherActGridShow();
		InitCurrMapTaskBar();
		m_time.text = AppTime.Instance.RealServerDateTime.ToString("f");
		m_PetHud.SetActive(false);
		UpdateSpellJuqi();
		ResetShaQiShow();
		OnStopChant(0u);
		m_mailMsgHint.SetActive(ServerDataCache.Instance._MailHandler.mailNewCount != 0);
		m_heroMsgHint.SetActive(!WaitingHeroMsg.Instance.IsNothingWaittingToDo());
		m_cancelInteractiveBtn.SetActive(Hero.Instance.m_interactiveData.m_isInteracting);
		AppGame.SetActiveSafe(m_commerceQuestbtn, value: false);
		OnClickChange(isMenuActive: false);
		mAutoState = false;
		m_autoOn.SetActive(false);
		m_autoOff.SetActive(true);
		SetSwitchBtn(m_switchBaseState);
		SetdrugBtn(m_switchTweenerState);
		AutoCombat.Instance.StartAutoCombat(tg: false);
		m_changeTempAcc.SetActive(false);
		((Component)m_tianmenSlider).gameObject.SetActive(false);
		m_TianmenBtn.SetActive(GameState.Instance.IsTianMenZhen());
		((Component)m_gczSlider).gameObject.SetActive(false);
	}

	private void CheckInfoMonthlyRush()
	{
	}

	private void CheckInfoFirstRush()
	{
		OperatingData operatingData = null;
		foreach (KeyValuePair<ulong, OperatingData> item in GameState.Instance.m_OperatingActivityDic)
		{
			if (item.Value.m_pProto.nType == 1)
			{
				operatingData = item.Value;
				break;
			}
		}
		bool flag = false;
		bool flag2 = false;
		if (operatingData != null && operatingData.saveData.Count != 0)
		{
			flag = true;
			if (operatingData.saveData[2] != 0L)
			{
				flag2 = true;
			}
		}
		if ((flag && !flag2 && GameState.Instance.isFirstRushRedDot) || (!flag && GameState.Instance.isFirstRushRedDot))
		{
			AppGame.SetActiveSafe(m_FirstRushRedDot, value: true);
		}
		else
		{
			AppGame.SetActiveSafe(m_FirstRushRedDot, value: false);
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		if ((Object)(object)base.gameObject == (Object)null || !base.gameObject.activeSelf)
		{
			return;
		}
		base.OnMPEventHandler(args);
		switch (args.Type)
		{
		case MPETypes.OperationDetailUpdate:
			if ((uint)args.Params[0] == 13)
			{
				CheckInfoMonthlyRush();
			}
			else if ((uint)args.Params[0] == 1)
			{
				CheckInfoFirstRush();
			}
			break;
		case MPETypes.REFRESH_monthly_rush:
			GameState.Instance.isMonthlyRushRedDot = false;
			AppGame.SetActiveSafe(m_MonthlyRushRedDot, value: false);
			break;
		case MPETypes.REFRESH_first_rush:
			GameState.Instance.isFirstRushRedDot = false;
			AppGame.SetActiveSafe(m_FirstRushRedDot, value: false);
			break;
		case MPETypes.OnItemHandler:
			UpdateItemBreakInfo();
			break;
		case MPETypes.ITEMSTORAGE_UPGRADE:
			UpdateItemBreakInfo();
			break;
		case MPETypes.HERO_LVUP_SHOW:
			GetPlayerHead();
			break;
		case MPETypes.UPDATE_AURA_BUFF:
			RefreshHeroBuff();
			break;
		case MPETypes.Spell_Start_Chant:
			OnStartChant((uint)args.Params[0], (float)args.Params[1], (float)args.Params[2]);
			break;
		case MPETypes.Spell_Stop_Cast:
			OnStopChant((uint)args.Params[0]);
			break;
		case MPETypes.HeroMsgCountChanged:
			m_heroMsgHint.SetActive(!WaitingHeroMsg.Instance.IsNothingWaittingToDo());
			break;
		case MPETypes.REFRESH_PK_MODE:
			RefreshPKMode();
			break;
		case MPETypes.TeamApplyRed:
			isShowHongQiRedDot = (bool)args.Params[0];
			RefreshRedDot();
			break;
		case MPETypes.MAIL_RECEIVE:
			m_mailMsgHint.SetActive(ServerDataCache.Instance._MailHandler.mailNewCount != 0);
			break;
		case MPETypes.InteractiveActionChanged:
			m_cancelInteractiveBtn.SetActive(Hero.Instance.m_interactiveData.m_isInteracting);
			break;
		case MPETypes.COMMERCE_QUEST_FINISH:
			m_commerceQuestbtn.SetActive(true);
			m_commerceQuestTitie = (string)args.Params[0];
			break;
		case MPETypes.SpellInfoRefresh:
		case MPETypes.HeroLoadPckFinished:
			UpdateSpellJuqi();
			ResetShaQiShow();
			break;
		case MPETypes.DungeonInfoAdd:
		{
			DungeonInfoItemData dungeonInfoItemData = (DungeonInfoItemData)args.Params[0];
			if (m_dungeonInfoDic.ContainsKey(dungeonInfoItemData.m_key))
			{
				m_dungeonInfoDic[dungeonInfoItemData.m_key] = dungeonInfoItemData;
			}
			else
			{
				m_dungeonInfoDic.Add(dungeonInfoItemData.m_key, dungeonInfoItemData);
			}
			ResetDungeonInfoGrid();
			break;
		}
		case MPETypes.DungeonInfoRemove:
			m_dungeonInfoDic.Remove((int)args.Params[0]);
			ResetDungeonInfoGrid();
			break;
		case MPETypes.DungeonInfoClear:
			m_dungeonInfoDic.Clear();
			ResetDungeonInfoGrid();
			break;
		case MPETypes.HuaShanZhiDian_InfoRefresh:
		{
			m_huaShan_totalDamage = (ulong)args.Params[0];
			HuaShan_RankInfoData huaShan_RankInfoData = (HuaShan_RankInfoData)args.Params[1];
			if (m_huaShanRankDic.ContainsKey(huaShan_RankInfoData.m_playerGuid))
			{
				m_huaShanRankDic[huaShan_RankInfoData.m_playerGuid] = huaShan_RankInfoData;
			}
			else
			{
				m_huaShanRankDic.Add(huaShan_RankInfoData.m_playerGuid, huaShan_RankInfoData);
			}
			RefreshHuaShanZhiDianInfo();
			break;
		}
		case MPETypes.HuaShanZhiDian_OnePlayerInfo:
			m_huaShan_totalDamage = (ulong)args.Params[0];
			m_huaShan_spellLevel = (uint)args.Params[1];
			m_huaShanRankDic = (Dictionary<ObjGUID, HuaShan_RankInfoData>)args.Params[2];
			RefreshHuaShanZhiDianInfo();
			break;
		case MPETypes.HuaShanZhiDian_RefreshSpellLevel:
			m_huaShan_spellLevel = (uint)args.Params[0];
			RefreshHuaShanZhiDianInfo();
			break;
		case MPETypes.ClickShowSkillRoulette:
			OnClickChange(isMenuActive: true);
			break;
		case MPETypes.MOUNT_CHANGE_:
			SetMountIconState();
			break;
		case MPETypes.PlayerStallStateChanged:
			SetSitIconState();
			break;
		case MPETypes.SDK_UpdateTempAccount:
			m_changeTempAcc.SetActive(AppGame.Instance.m_UnityPlugin.CanChangeSDK_Account());
			break;
		case MPETypes.Tutorial_4:
			OnClick_bagBtn();
			break;
		case MPETypes.Tutorial_9:
		case MPETypes.Tutorial_16:
			OnClick_AttributeBtn();
			break;
		case MPETypes.Tutorial_158:
			UIMainLayer.Instance.PushForm("SkillForm");
			break;
		case MPETypes.Tutorial_169:
			OnClick_Setting();
			break;
		case MPETypes.SET_AUTO_ON:
			SetAutoOn();
			break;
		case MPETypes.REFREASH_ZhanChang_sfxcount:
		{
			uint num = (uint)args.Params[0];
			if (num > 5)
			{
				num = 5u;
			}
			List<UIItemData> initDataProvider = m_zhanchangsfxGrid.InitDataProvider;
			for (int i = 0; i < num; i++)
			{
				SfxGridSlotData sfxGridSlotData = new SfxGridSlotData();
				sfxGridSlotData.sfxname = "sfx_killed_hit";
				initDataProvider.Add(sfxGridSlotData);
			}
			m_zhanchangsfxGrid.DataProvider = initDataProvider;
			break;
		}
		case MPETypes.Whisper_ChatPanel:
		{
			ObjGUID oBJ = (ObjGUID)args.Params[0];
			string str = (string)args.Params[1];
			OpenChat(oBJ, str);
			break;
		}
		case MPETypes.HeroAttrChanged:
		case MPETypes.EEFREASH_CHANGE_AUTOUP:
			AutoAddPoint();
			break;
		case MPETypes.REFRESH_CUR_OTHERACTTIVE_TIME:
			if (OtherActivityTime.IsClosed())
			{
				switch (GameState.Instance.MapInfo.type)
				{
				case 8u:
				case 9u:
				case 10u:
				case 12u:
				case 13u:
				case 15u:
				case 16u:
				case 17u:
				case 18u:
				case 22u:
				case 23u:
				case 24u:
				case 26u:
				case 28u:
				{
					DungeonInfoItemData arg = (DungeonInfoItemData)args.Params[0];
					OtherActivityTime.SetupArg(new FormParamter(arg));
					OtherActivityTime.Open();
					break;
				}
				case 11u:
				case 14u:
				case 19u:
				case 20u:
				case 21u:
				case 25u:
				case 27u:
					break;
				}
			}
			break;
		}
	}

	private void SetMoveIconState()
	{
		bool flag = false;
		if (Hero.Instance.Controller != null && Hero.Instance.HasFlag(22u, 2048u))
		{
			flag = true;
		}
		((Component)m_moveBtn.transform.Find("on")).gameObject.SetActive(flag);
		((Component)m_moveBtn.transform.Find("off")).gameObject.SetActive(!flag);
	}

	private void SetSitIconState(bool isop = true)
	{
		bool flag = false;
		if (Hero.Instance.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
		{
			flag = true;
		}
		if (!isop)
		{
			flag = false;
		}
		((Component)m_sitBtn.transform.Find("on")).gameObject.SetActive(flag);
		((Component)m_sitBtn.transform.Find("off")).gameObject.SetActive(!flag);
	}

	private void SetMountIconState()
	{
		bool flag = false;
		if (Hero.Instance.MountID != 0)
		{
			flag = true;
		}
		((Component)m_mountBtn.transform.Find("on")).gameObject.SetActive(flag);
		((Component)m_mountBtn.transform.Find("off")).gameObject.SetActive(!flag);
	}

	private void InitCurrMapTaskBar()
	{
		m_taskObj.SetActive(false);
		m_huaShanPlayObj.SetActive(false);
		ZhanChangPlayPage.Close();
		LiaodiyiyunPage.Close();
		m_zhanchangsfxGrid.gameObject.SetActive(false);
		switch (GameState.Instance.MapInfo.type)
		{
		case 6u:
			m_huaShanPlayObj.SetActive(true);
			break;
		case 14u:
		{
			ZhanChangPlayPage.Open();
			m_zhanchangsfxGrid.gameObject.SetActive(true);
			List<UIItemData> initDataProvider = m_zhanchangsfxGrid.InitDataProvider;
			m_zhanchangsfxGrid.DataProvider = initDataProvider;
			break;
		}
		case 8u:
			LiaodiyiyunPage.Open();
			break;
		default:
			m_taskObj.SetActive(true);
			break;
		}
	}

	private void RefreshSwitchBtnShow()
	{
		uint type = GameState.Instance.MapInfo.type;
		if (type == 30)
		{
			AppGame.SetActiveSafe(((Component)m_switchTweenerBtn).gameObject, value: false);
			AppGame.SetActiveSafe(m_ActivityShowBtn, value: false);
		}
		else
		{
			AppGame.SetActiveSafe(((Component)m_switchTweenerBtn).gameObject, value: true);
			AppGame.SetActiveSafe(m_ActivityShowBtn, value: true);
		}
	}

	private void RefreshCurMapTimeinfo()
	{
		ActivityTime.Close();
		OtherActivityTime.Close();
		switch (GameState.Instance.MapInfo.type)
		{
		case 8u:
		case 9u:
		case 10u:
		case 12u:
		case 13u:
		case 15u:
		case 16u:
		case 17u:
		case 18u:
		case 22u:
		case 23u:
		case 24u:
		case 26u:
		case 28u:
		case 30u:
			OtherActivityTime.Open();
			break;
		case 11u:
		case 14u:
		case 19u:
		case 20u:
		case 21u:
		case 25u:
		case 27u:
		case 29u:
			break;
		}
	}

	private void RereshOtherActGridShow()
	{
		if (GameState.Instance.MapInfo.type >= 4 && GameState.Instance.MapInfo.subType <= 31)
		{
			SetOtherActivityBtninfo(isshow: false);
		}
	}

	private void ResetDungeonInfoGrid()
	{
		List<UIItemData> initDataProvider = m_dungeonInfoGrid.InitDataProvider;
		foreach (DungeonInfoItemData value in m_dungeonInfoDic.Values)
		{
			initDataProvider.Add(value);
		}
		m_dungeonInfoGrid.DataProvider = initDataProvider;
	}

	private void GetPlayerHead()
	{
		m_playerName.text = Hero.Instance.Name;
		m_HeroLevel.text = Hero.Instance.Level.ToString();
		DataManager.GetIconPath(Hero.Instance.CfgId % 10, m_playerIcon);
	}

	private void UpdateItemBreakInfo()
	{
		Item item4ItemFilter = Hero.Instance.GetItemStorage().GetItem4ItemFilter((Item item) => item.GetItemProp().itemDurabilityMax >= 1 && item.GetItemProp().itemDurability < 5, 513);
		if (item4ItemFilter == null)
		{
			item4ItemFilter = Hero.Instance.GetItemStorage().GetItem4ItemFilter((Item item) => item.GetItemProp().itemDurabilityMax >= 1 && item.GetItemProp().itemDurability < 16, 513);
		}
		((Component)m_posunIcon).gameObject.SetActive(item4ItemFilter != null);
		if (item4ItemFilter != null)
		{
			m_posunIcon.spriteName = ((item4ItemFilter.GetItemProp().itemDurability < 5) ? "posun_2" : "posun_1");
			((Component)m_posunIcon).GetComponent<UIButton>().normalSprite = m_posunIcon.spriteName;
		}
	}

	protected override void myOnAttrDataChanged(uint attrId)
	{
		if ((Object)(object)base.gameObject == (Object)null || !base.gameObject.activeSelf)
		{
			return;
		}
		base.myOnAttrDataChanged(attrId);
		if (attrId == ObjectProperty.OBJECT_VALUE64_START + 3 || attrId == ObjectProperty.OBJECT_VALUE64_START + 4 || attrId == ObjectProperty.OBJECT_VALUE64_START + 5 || attrId == ObjectProperty.OBJECT_VALUE64_START + 6)
		{
			RefreshHPMP(needInit: false);
		}
		else if (attrId == ObjectProperty.OBJECT_VALUE64_START + 11 || attrId == ObjectProperty.OBJECT_VALUE64_START + 12)
		{
			RefreshPhysicalPower();
		}
		else if (attrId == ObjectProperty.OBJECT_VALUE64_START + 22 || attrId == ObjectProperty.OBJECT_VALUE64_START + 23)
		{
			RefreshExpBar();
			MPEventManager.Instance.AddNewEvent(MPETypes.Refresh_EXP);
		}
		else if (attrId == 17)
		{
			RefreshPKMode();
			UnitIcon2DManager.Instance.RefereshAllPlayerUnitIcon();
		}
		else if (attrId != ObjectProperty.OBJECT_VALUE64_START + 4)
		{
			if (attrId == 4)
			{
				GetPlayerHead();
			}
			else if (attrId == ObjectProperty.OBJECT_VALUE64_START + 9 || attrId == ObjectProperty.OBJECT_VALUE64_START + 10)
			{
				UpdateSpellJuqi();
			}
			else if (attrId == ObjectProperty.OBJECT_VALUE64_START + 8)
			{
				ResetShaQiShow();
			}
			else if (attrId == 26)
			{
				RestGenderIcon();
			}
		}
	}

	private void UpdataWorldBossINFO()
	{
		if (AutoState.Instance.m_autoCombatTargetGuid != ObjGUID.ObjGUID_NULL || AutoState.Instance.m_autoBeAttacktTargetGuid != ObjGUID.ObjGUID_NULL)
		{
			UnitController unitController = null;
			unitController = ((AutoState.Instance.m_autoBeAttacktTargetGuid != ObjGUID.ObjGUID_NULL && AutoState.Instance.m_autoBeAttacktTargetGuid != Hero.Instance.Guid) ? AppGame.Instance.GetController<UnitController>(AutoState.Instance.m_autoBeAttacktTargetGuid) : ((!(AutoState.Instance.m_autoCombatTargetGuid != ObjGUID.ObjGUID_NULL) || !(AutoState.Instance.m_autoCombatTargetGuid != Hero.Instance.Guid)) ? AppGame.Instance.GetController<UnitController>(AutoState.Instance.m_autoCombatTargetGuid) : AppGame.Instance.GetController<UnitController>(AutoState.Instance.m_autoCombatTargetGuid)));
			if (unitController != null && !unitController.IsDead())
			{
				CreatureController creatureController = unitController as CreatureController;
				if (creatureController != null)
				{
					if (Utils.BIT_ISSET(creatureController.m_Creature.GetProto().charSpecial, 0) || (creatureController.m_Creature.IsBOSS() && GameState.Instance.MapInfo.type == 23))
					{
						if (!((Component)m_myBossSlider).gameObject.activeSelf)
						{
							((Component)m_myBossSlider).gameObject.SetActive(true);
						}
						m_myBossSlider.value = (float)creatureController.m_Creature.HP / (float)creatureController.m_Creature.MaxHP;
						m_boxmpLbl.text = creatureController.m_Creature.HP + "/" + creatureController.m_Creature.MaxHP;
						m_BossNamelab.text = creatureController.m_Creature.Name;
					}
					else if (((Component)m_myBossSlider).gameObject.activeSelf)
					{
						((Component)m_myBossSlider).gameObject.SetActive(false);
					}
				}
				else if (((Component)m_myBossSlider).gameObject.activeSelf)
				{
					((Component)m_myBossSlider).gameObject.SetActive(false);
				}
			}
			else if (((Component)m_myBossSlider).gameObject.activeSelf)
			{
				((Component)m_myBossSlider).gameObject.SetActive(false);
			}
		}
		else if (((Component)m_myBossSlider).gameObject.activeSelf)
		{
			((Component)m_myBossSlider).gameObject.SetActive(false);
		}
	}

	protected override void Update()
	{
		base.Update();
		UpdataWorldBossINFO();
		SetMoveIconState();
		UpTimeinfo();
		UpdateLocatableInteractive();
		UpdateNpcChatLocatableInteractive();
	}

	private void UpTimeinfo()
	{
		if (AppGame.Instance != null)
		{
			using (zstring.Block())
			{
				float num = GameSession.Instance.LatencyTime * 1000f;
				m_timeLabel.text = zstring.Format("{0}  FPS:{1}  {2}", AppTime.Instance.RealServerDateTime.ToString("HH:mm"), AppGame.Instance.GetFPS(), (int)num + "ms");
			}
		}
	}

	private void RefreshHeroBuff()
	{
		heroBuffList.Clear();
		foreach (KeyValuePair<uint, BuffDataInfo> allSpellBuff in Hero.Instance.GetAllSpellBuffs())
		{
			if (allSpellBuff.Value.isInAura && allSpellBuff.Value.isSpecial)
			{
				BuffDataInfo value = allSpellBuff.Value;
				value.spellLevel = allSpellBuff.Value.spellLevel;
				heroBuffList.Add(value);
			}
			else if ((allSpellBuff.Value.pLEProto.sleiInfo.spellEffectIconId != 0 || DataManager.Instance.CheackIsStateBuff(allSpellBuff.Value)) && !CheckEqualBuff(allSpellBuff.Value))
			{
				BuffDataInfo value2 = allSpellBuff.Value;
				value2.spellLevel = allSpellBuff.Value.spellLevel;
				heroBuffList.Add(value2);
			}
		}
		m_heroBuffGrid.DataProvider = heroBuffList;
	}

	private bool CheckEqualBuff(BuffDataInfo buff)
	{
		for (int i = 0; i < heroBuffList.Count; i++)
		{
			if ((heroBuffList[i] as BuffDataInfo).spellID == buff.spellID)
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateLocatableInteractive()
	{
		if (!((Object)(object)m_PickUpItemsBtn == (Object)null))
		{
			m_selectInteractionTarget = AppGame.Instance.GetNearestLocatableController(delegate(LocatableController locatable)
			{
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				StaticObjectController staticObjectController = locatable as StaticObjectController;
				return staticObjectController != null && staticObjectController.GetLocatable<StaticObject>().GetLootPrizesId() != 0 && Vector3.Distance(Hero.Instance.Controller.PositionReal, locatable.PositionReal) <= 1f;
			});
			AppGame.SetActiveSafe(((Component)m_PickUpItemsBtn).gameObject, m_selectInteractionTarget != null);
		}
	}

	private void UpdateNpcChatLocatableInteractive()
	{
		if ((Object)(object)m_npcChatBtn == (Object)null)
		{
			return;
		}
		if (Hero.Instance.IsNewPlayer)
		{
			m_selectNpcChatTargetObject = AppGame.Instance.GetNearestLocatableController(delegate(LocatableController locatable)
			{
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				CreatureController creatureController2 = locatable as CreatureController;
				if (creatureController2 != null && creatureController2.mCurIndex == 0)
				{
					Creature locatable2 = creatureController2.GetLocatable<Creature>();
					if (locatable2 == null || !locatable2.CanInteractive())
					{
						return false;
					}
					return Vector3.Distance(Hero.Instance.Controller.PositionReal, locatable.PositionReal) <= 3f;
				}
				return false;
			});
			CreatureController creatureController = m_selectNpcChatTargetObject as CreatureController;
			if (creatureController != null)
			{
				creatureController.OnClick();
				Hero.Instance.IsNewPlayer = false;
			}
		}
		else
		{
			m_selectNpcChatTargetObject = AppGame.Instance.GetNearestLocatableController(delegate(LocatableController locatable)
			{
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				CreatureController creatureController2 = locatable as CreatureController;
				if (creatureController2 != null)
				{
					Creature locatable2 = creatureController2.GetLocatable<Creature>();
					if (locatable2 == null || !locatable2.CanInteractive())
					{
						return false;
					}
					float num = Vector3.Distance(Hero.Instance.Controller.PositionReal, locatable.PositionReal);
					if (Hero.Instance.IsNewPlayer)
					{
						return num <= 3f;
					}
					return num <= 1f;
				}
				return false;
			});
		}
		AppGame.SetActiveSafe(m_npcChatBtn.gameObject, m_selectNpcChatTargetObject != null);
	}

	private void RefreshHPMP(bool needInit = true)
	{
		if (Hero.Instance.MaxHP > 0)
		{
			m_myHpSlider.value = (float)Hero.Instance.HP / (float)Hero.Instance.MaxHP;
		}
		else
		{
			m_myHpSlider.value = 1f;
		}
		m_hpLbl.text = StringBuilderManager.Format("{0}/{1}", Hero.Instance.HP, Hero.Instance.MaxHP);
		if (Hero.Instance.MaxMP > 0)
		{
			m_myMpSlider.value = (float)Hero.Instance.MP / (float)Hero.Instance.MaxMP;
		}
		else
		{
			m_myMpSlider.value = 1f;
		}
		m_mpLbl.text = StringBuilderManager.Format("{0}/{1}", Hero.Instance.MP, Hero.Instance.MaxMP);
		if (needInit)
		{
			lastheroHP = Hero.Instance.HP;
			lastheroMP = Hero.Instance.MP;
			return;
		}
		if (lastheroHP != 0L && Hero.Instance.HP > lastheroHP)
		{
			BattleTipType type = BattleTipType.Recover;
			MessageManager.Instance.PopBattleTip(type, (int)(Hero.Instance.HP - lastheroHP), Hero.Instance.Controller, -1, 1f, 0.1f, BattleTipOffetType.Right);
		}
		if (lastheroMP != 0L && Hero.Instance.MP > lastheroMP)
		{
			BattleTipType type2 = BattleTipType.RecoverBlue;
			MessageManager.Instance.PopBattleTip(type2, (int)(Hero.Instance.MP - lastheroMP), Hero.Instance.Controller, -1, 1f, 0.5f, BattleTipOffetType.Left);
		}
		AppGame.SetActiveSafe(((Component)m_RedWarnObjON).gameObject, value: false);
		AppGame.SetActiveSafe(((Component)m_BlueWarnObjON).gameObject, value: false);
		if (m_myMpSlider.value > 0.1f)
		{
			isShowedBlueWarn = false;
		}
		if (m_myHpSlider.value > 0.1f)
		{
			isShowedRedWarn = false;
		}
		if (m_myHpSlider.value < 0.1f && m_myMpSlider.value > 0.1f && Hero.Instance.MaxHP != 0L && Hero.Instance.MaxMP != 0L && lastheroHP != 0L && Hero.Instance.HP < lastheroHP)
		{
			if (!isShowedRedWarn)
			{
				PlayHpMpTween(((Component)m_RedWarnObjON).gameObject, delegate
				{
					AppGame.SetActiveSafe(((Component)m_RedWarnObjON).gameObject, value: false);
					isShowedRedWarn = true;
				});
			}
		}
		else if (m_myMpSlider.value < 0.1f && m_myHpSlider.value > 0.1f && Hero.Instance.MaxHP != 0L && Hero.Instance.MaxMP != 0L && lastheroMP != 0L && Hero.Instance.MP < lastheroMP)
		{
			if (!isShowedBlueWarn)
			{
				PlayHpMpTween(((Component)m_BlueWarnObjON).gameObject, delegate
				{
					AppGame.SetActiveSafe(((Component)m_BlueWarnObjON).gameObject, value: false);
					isShowedBlueWarn = true;
				});
			}
		}
		else if (m_myMpSlider.value < 0.1f && m_myHpSlider.value < 0.1f && Hero.Instance.MaxHP != 0L && Hero.Instance.MaxMP != 0L && !isShowedRedWarn && lastheroHP != 0L && Hero.Instance.HP < lastheroHP)
		{
			PlayHpMpTween(((Component)m_RedWarnObjON).gameObject, delegate
			{
				AppGame.SetActiveSafe(((Component)m_RedWarnObjON).gameObject, value: false);
				isShowedRedWarn = true;
				if (!isShowedBlueWarn && lastheroMP != 0L && Hero.Instance.MP < lastheroMP)
				{
					PlayHpMpTween(((Component)m_BlueWarnObjON).gameObject, delegate
					{
						AppGame.SetActiveSafe(((Component)m_BlueWarnObjON).gameObject, value: false);
						isShowedBlueWarn = true;
					});
				}
			});
		}
		lastheroHP = Hero.Instance.HP;
		lastheroMP = Hero.Instance.MP;
	}

	public void PlayHpMpTween(GameObject obj, Action cb)
	{
		TweenScale ts = obj.GetComponent<TweenScale>();
		ts.onFinished.Clear();
		ts.duration = 1f;
		ts.delay = 0.2f;
		ts.onFinished.Add(new EventDelegate(delegate
		{
			ts.ResetToBeginning();
			cb?.Invoke();
		}));
		ts.Resume();
		ts.ResetToBeginning();
		ts.PlayForward();
		AppGame.SetActiveSafe(obj.gameObject, value: true);
	}

	private void RefreshPKMode()
	{
		if (GameState.Instance.MapInfo.Id == 1)
		{
			AppGame.SetActiveSafe(m_PKMode.gameObject, value: false);
			AppGame.SetActiveSafe(m_bomObj.gameObject, value: false);
			return;
		}
		AppGame.SetActiveSafe(m_PKMode.gameObject, value: true);
		AppGame.SetActiveSafe(m_bomObj.gameObject, value: true);
		InitPKModeView();
		Hero.Instance.CheckPkMode();
		SetPKModeIconSprite(Hero.Instance.GetS32Value(17u));
	}

	private void RefreshPhysicalPower()
	{
		if (Hero.Instance.MaxAP != 0L)
		{
			m_myJlSlider.value = (float)Hero.Instance.AP / (float)Hero.Instance.MaxAP;
		}
		else
		{
			m_myJlSlider.value = 0f;
		}
		m_JlLbl.text = StringBuilderManager.Format("{0}/{1}", Hero.Instance.AP, Hero.Instance.MaxAP);
	}

	private void RefreshHuaShanZhiDianInfo()
	{
		m_huaShanRankDic.TryGetValue(Hero.Instance.Guid, out var value);
		ulong num = value?.m_damage ?? 0;
		float num2 = ((m_huaShan_totalDamage == 0L) ? 0f : ((float)num / (float)m_huaShan_totalDamage));
		string text = TextMgr.Format(Text4UI.HuaShan_BaseInfo, num, (num2 * 100f).ToString("f2"));
		string text2 = TextMgr.Format(Text4UI.HuaShan_BaseInfo_1, m_huaShan_spellLevel);
		string text4UI = TextMgr.GetText4UI(Text4UI.HuaShan_BaseInfo_2);
		m_huaShan_info.text = text + "\n" + text2 + "\n" + text4UI;
		List<HuaShan_RankInfoData> list = m_huaShanRankDic.Values.ToList();
		list.Sort((HuaShan_RankInfoData a, HuaShan_RankInfoData b) => (int)b.m_damage - (int)a.m_damage);
		List<UIItemData> initDataProvider = m_huaShan_rankGrid.InitDataProvider;
		foreach (HuaShan_RankInfoData item in list)
		{
			if (m_huaShan_totalDamage == 0L)
			{
				item.m_percent = 0f;
			}
			else
			{
				item.m_percent = (float)item.m_damage / (float)m_huaShan_totalDamage;
			}
			initDataProvider.Add(item);
			if (initDataProvider.Count > 10)
			{
				break;
			}
		}
		m_huaShan_rankGrid.DataProvider = initDataProvider;
	}

	private double GetTagePotentialAddMaxValue(PotentialType type)
	{
		uint value = DataManager.GetGlobalValue(global_value_Id.PotentialAddMax).value;
		double num = PanelAttribute.Instance.GetPlayerAttributeInfo(Hero.Instance.Guid).m_usedPotentialPoints[(int)type];
		return Math.Max((double)value - num, 0.0);
	}

	public int GetSortMaxAutoPotentialIndex()
	{
		PalyGenreinfo entry = DBMgr.Instance.tblPalyGenreinfo.GetEntry((uint)Hero.Instance.Career);
		int num = 0;
		double num2 = entry.jiaDian[num];
		for (int i = 0; i < 5; i++)
		{
			if (num2 < entry.jiaDian[i])
			{
				num2 = entry.jiaDian[i];
				num = i;
			}
		}
		return num;
	}

	public uint[] GetAutoPotential(double totaladdition)
	{
		PalyGenreinfo entry = DBMgr.Instance.tblPalyGenreinfo.GetEntry((uint)Hero.Instance.Career);
		uint[] array = new uint[5];
		for (int i = 0; i < 5; i++)
		{
			double num = entry.jiaDian[i] / 10.0;
			uint num2 = (uint)(totaladdition * num);
			uint num3 = (uint)GetTagePotentialAddMaxValue((PotentialType)i);
			if (num2 > num3)
			{
				array[i] = num3;
			}
			else
			{
				array[i] = (uint)(totaladdition * num);
			}
		}
		return array;
	}

	public int[] GetSortNextAutoPotentialIndex(int maxindex)
	{
		PalyGenreinfo entry = DBMgr.Instance.tblPalyGenreinfo.GetEntry((uint)Hero.Instance.Career);
		List<int> list = new List<int>();
		for (int i = 0; i < 5; i++)
		{
			if (i != maxindex && entry.jiaDian[i] != 0.0)
			{
				list.Add(i);
			}
		}
		return list.ToArray();
	}

	public void SetInputValueByType(PotentialType type, uint num)
	{
		if (num == 0)
		{
			return;
		}
		NetPacket netPacket = NetPacket.New(427);
		switch (type)
		{
		case PotentialType.strength:
			netPacket.Write((byte)0);
			netPacket.Write(num);
			GameSession.Instance.AsyncRPCInvokeAndCheck(netPacket, delegate
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.POTENTIAL_POINT_UPDATE_SUCCESSFULLY);
			});
			break;
		case PotentialType.energy:
			netPacket.Write((byte)1);
			netPacket.Write(num);
			GameSession.Instance.AsyncRPCInvokeAndCheck(netPacket, delegate
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.POTENTIAL_POINT_UPDATE_SUCCESSFULLY);
			});
			break;
		case PotentialType.vitality:
			netPacket.Write((byte)2);
			netPacket.Write(num);
			GameSession.Instance.AsyncRPCInvokeAndCheck(netPacket, delegate
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.POTENTIAL_POINT_UPDATE_SUCCESSFULLY);
			});
			break;
		case PotentialType.dexterity:
			netPacket.Write((byte)3);
			netPacket.Write(num);
			GameSession.Instance.AsyncRPCInvokeAndCheck(netPacket, delegate
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.POTENTIAL_POINT_UPDATE_SUCCESSFULLY);
			});
			break;
		case PotentialType.observe:
			netPacket.Write((byte)4);
			netPacket.Write(num);
			GameSession.Instance.AsyncRPCInvokeAndCheck(netPacket, delegate
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.POTENTIAL_POINT_UPDATE_SUCCESSFULLY);
			});
			break;
		}
	}

	public void AutoAddPoint()
	{
		if (!GameSettingMgr.Instance.mSettingData.useAutoUplevel || isstartADD)
		{
			return;
		}
		PlayerAttributeInfo m_attrInfo = PanelAttribute.Instance.GetPlayerAttributeInfo(Hero.Instance.Guid);
		m_attrInfo.m_palyer = Hero.Instance;
		isstartADD = true;
		NetPacket pck = NetPacket.New(428);
		GameSession.Instance.AsyncRPCInvoke(pck, delegate(NetBuffer respPck, bool eof)
		{
			m_attrInfo.LoadPotentials(respPck);
			mPotencyPoint = m_attrInfo.m_inbornPotentialPoint + m_attrInfo.m_extraPotentialPoint;
			for (int i = 0; i < 5; i++)
			{
				mPotencyPoint -= m_attrInfo.m_usedPotentialPoints[i];
			}
			mPotentialAddMax = mPotencyPoint;
			if (mPotencyPoint > 0.0)
			{
				if (mPotencyPoint < 5.0)
				{
					if (mPotencyPoint == 1.0)
					{
						int sortMaxAutoPotentialIndex = GetSortMaxAutoPotentialIndex();
						if ((uint)GetTagePotentialAddMaxValue((PotentialType)sortMaxAutoPotentialIndex) != 0)
						{
							SetInputValueByType((PotentialType)sortMaxAutoPotentialIndex, 1u);
						}
						else
						{
							int[] sortNextAutoPotentialIndex = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex);
							if ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex[0]) != 0)
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex[0], 1u);
							}
							else
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex[1], 1u);
							}
						}
					}
					else if (mPotencyPoint == 2.0)
					{
						int sortMaxAutoPotentialIndex2 = GetSortMaxAutoPotentialIndex();
						if ((uint)GetTagePotentialAddMaxValue((PotentialType)sortMaxAutoPotentialIndex2) != 0)
						{
							SetInputValueByType((PotentialType)sortMaxAutoPotentialIndex2, 1u);
							int[] sortNextAutoPotentialIndex2 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex2);
							if ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex2[0]) != 0)
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex2[0], 1u);
							}
							else
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex2[1], 1u);
							}
						}
						else
						{
							int[] sortNextAutoPotentialIndex3 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex2);
							if ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex3[0]) != 0)
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex3[0], 1u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex3[1], 1u);
							}
							else
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex3[1], 2u);
							}
						}
					}
					else if (mPotencyPoint == 3.0)
					{
						int sortMaxAutoPotentialIndex3 = GetSortMaxAutoPotentialIndex();
						switch ((uint)GetTagePotentialAddMaxValue((PotentialType)sortMaxAutoPotentialIndex3))
						{
						default:
						{
							SetInputValueByType((PotentialType)sortMaxAutoPotentialIndex3, 2u);
							int[] sortNextAutoPotentialIndex6 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex3);
							if ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex6[0]) != 0)
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex6[0], 1u);
							}
							else
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex6[1], 1u);
							}
							break;
						}
						case 1u:
						{
							SetInputValueByType((PotentialType)sortMaxAutoPotentialIndex3, 1u);
							int[] sortNextAutoPotentialIndex5 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex3);
							switch ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex5[0]))
							{
							default:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex5[0], 2u);
								break;
							case 1u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex5[0], 1u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex5[1], 1u);
								break;
							case 0u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex5[1], 2u);
								break;
							}
							break;
						}
						case 0u:
						{
							int[] sortNextAutoPotentialIndex4 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex3);
							switch ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex4[0]))
							{
							default:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex4[0], 2u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex4[1], 1u);
								break;
							case 1u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex4[0], 1u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex4[1], 2u);
								break;
							case 0u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex4[1], 3u);
								break;
							}
							break;
						}
						}
					}
					else if (mPotencyPoint == 4.0)
					{
						int sortMaxAutoPotentialIndex4 = GetSortMaxAutoPotentialIndex();
						switch ((uint)GetTagePotentialAddMaxValue((PotentialType)sortMaxAutoPotentialIndex4))
						{
						default:
						{
							SetInputValueByType((PotentialType)sortMaxAutoPotentialIndex4, 2u);
							int[] sortNextAutoPotentialIndex9 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex4);
							if ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex9[0]) != 0)
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex9[0], 1u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex9[1], 1u);
							}
							else
							{
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex9[1], 2u);
							}
							break;
						}
						case 1u:
						{
							SetInputValueByType((PotentialType)sortMaxAutoPotentialIndex4, 1u);
							int[] sortNextAutoPotentialIndex8 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex4);
							switch ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex8[0]))
							{
							default:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex8[0], 2u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex8[1], 1u);
								break;
							case 1u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex8[0], 1u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex8[1], 2u);
								break;
							case 0u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex8[1], 3u);
								break;
							}
							break;
						}
						case 0u:
						{
							int[] sortNextAutoPotentialIndex7 = GetSortNextAutoPotentialIndex(sortMaxAutoPotentialIndex4);
							switch ((uint)GetTagePotentialAddMaxValue((PotentialType)sortNextAutoPotentialIndex7[0]))
							{
							default:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex7[0], 2u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex7[1], 2u);
								break;
							case 1u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex7[0], 1u);
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex7[1], 3u);
								break;
							case 0u:
								SetInputValueByType((PotentialType)sortNextAutoPotentialIndex7[1], 4u);
								break;
							}
							break;
						}
						}
					}
				}
				else
				{
					uint[] autoPotential = GetAutoPotential(mPotencyPoint);
					uint num = 0u;
					for (int j = 0; j < autoPotential.Length; j++)
					{
						num += autoPotential[j];
					}
					double num2 = mPotencyPoint - (double)num;
					PalyGenreinfo entry = DBMgr.Instance.tblPalyGenreinfo.GetEntry((uint)Hero.Instance.Career);
					for (int k = 0; k < autoPotential.Length; k++)
					{
						uint num3 = (uint)GetTagePotentialAddMaxValue((PotentialType)k);
						if (entry.jiaDian[k] != 0.0 && autoPotential[k] != num3)
						{
							uint num4 = (uint)(num2 * 0.5);
							if (autoPotential[k] + num4 > num3)
							{
								autoPotential[k] = num3;
							}
							else
							{
								autoPotential[k] += (uint)(num2 * 0.5);
							}
						}
					}
					uint num5 = 0u;
					for (int l = 0; l < autoPotential.Length; l++)
					{
						num5 += autoPotential[l];
					}
					num2 = mPotencyPoint - (double)num5;
					for (int m = 0; m < autoPotential.Length; m++)
					{
						uint num6 = (uint)GetTagePotentialAddMaxValue((PotentialType)m);
						if (entry.jiaDian[m] != 0.0 && autoPotential[m] != num6)
						{
							if (autoPotential[m] + (uint)num2 > num6)
							{
								autoPotential[m] = num6;
								num2 -= (double)(autoPotential[m] + (uint)num2 - num6);
							}
							else if ((uint)num2 != 0)
							{
								autoPotential[m] += (uint)num2;
								num2 -= (double)(uint)num2;
							}
						}
					}
					SetInputValueByType(PotentialType.strength, autoPotential[0]);
					SetInputValueByType(PotentialType.energy, autoPotential[1]);
					SetInputValueByType(PotentialType.vitality, autoPotential[2]);
					SetInputValueByType(PotentialType.dexterity, autoPotential[3]);
					SetInputValueByType(PotentialType.observe, autoPotential[4]);
				}
			}
			isstartADD = false;
		});
	}

	private void RefreshExpBar()
	{
		DBMgr.Instance.tblPalyLevelinfo.GetHashTable();
		Paly_Levelinfo entry = DBMgr.Instance.tblPalyLevelinfo.GetEntry((ulong)Hero.Instance.Level);
		double num = ((Hero.Instance.Exp == 0L) ? 0.0 : Math.Round((double)Hero.Instance.Exp / (double)entry.Exp, 4));
		m_expSlider.value = (float)num;
		double num2 = num * 100.0;
		if (num2 > 100.0)
		{
			num2 = 100.0;
		}
		m_lblexp.text = StringBuilderManager.Format("{0}({1}%)", Hero.Instance.Exp, num2);
		if (entry != null)
		{
			if (GameSettingMgr.Instance.mSettingData.useAutoUplevel && (ulong)Hero.Instance.Exp >= entry.Exp)
			{
				NetPacket pck = NetPacket.New(622);
				GameSession.Instance.SendAndDropNetPacket(pck);
			}
			if (isManualfirstenter)
			{
				m_Manuallevelup.SetActive((ulong)Hero.Instance.Exp >= entry.Exp);
			}
			else
			{
				m_Manuallevelup.SetActive(Hero.Instance.Exp == (long)entry.Exp);
			}
		}
	}

	public void OpenChat(ObjGUID OBJ, string str)
	{
		OnClick_Chat();
		mChatForm.SetSiliaoInfo(OBJ, str);
	}

	public void OnClick_npcChatBtn()
	{
		if (!(m_selectNpcChatTargetObject == null))
		{
			Creature locatable = (m_selectNpcChatTargetObject as CreatureController).GetLocatable<Creature>();
			if (locatable != null && !NpcFunctionTools.ClickExcuteNpcQuest(locatable) && !NpcMainWindow.RunNpcQuest(locatable))
			{
				NpcMainWindow.RunFunc(locatable);
			}
		}
	}

	public void OnClick_PickUpItemsBtn()
	{
		if (!(m_selectInteractionTarget == null))
		{
			StaticObjectController staticObjectController = m_selectInteractionTarget as StaticObjectController;
			GameSession.Instance.SendPickupItem(staticObjectController.Guid);
		}
	}

	public void OnClick_Chat()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxChatBtnUILoader).gameObject.SetActive(true);
		if (sfxChatBtnObj == null)
		{
			sfxChatBtnObj = new CodeShare.SfxUILoader(sfxChatBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(175f, 175f, 175f), null, sfxChatBtnUILoader.Target);
		}
		else
		{
			sfxChatBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		((Component)sfxBagBtnUILoader).gameObject.SetActive(false);
		((Component)sfxskillFormBtnUILoader).gameObject.SetActive(false);
		((Component)sfxAttributeBtnUILoader).gameObject.SetActive(false);
		((Component)sfxQuestListBtnUILoader).gameObject.SetActive(false);
		((Component)sfxHongQiBtnUILoader).gameObject.SetActive(false);
		mChatForm.ShowChatPanel(show: true);
		m_BasicBtn.SetActive(false);
		showChat.ShowChatPanel(show: false);
		m_RoleTaskWindow.SetActive(false);
		Hero.Instance.Controller.m_TouchInput.m_Joystick.gameObject.SetActive(false);
	}

	public void OnClick_BootomBtnClose()
	{
		InitPKModeView();
		m_BootomBtnOpen.SetActive(true);
		m_BootomBtnClose.SetActive(false);
		m_BootomBtn.GetComponent<TweenPosition>().PlayForward();
	}

	public float OnClick_BootomBtnOpen()
	{
		float result = 0f;
		if (m_BootomBtnOpen.activeSelf)
		{
			result = 130f;
			m_BootomBtnOpen.SetActive(false);
			m_BootomBtnClose.SetActive(true);
			m_BootomBtn.GetComponent<TweenPosition>().PlayReverse();
		}
		return result;
	}

	public void OnClick_InteractiveAction()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxInteractiveActionUILoader).gameObject.SetActive(true);
		if (sfxInteractiveActionObj == null)
		{
			sfxInteractiveActionObj = new CodeShare.SfxUILoader(sfxInteractiveActionUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(140f, 140f, 140f), null, sfxInteractiveActionUILoader.Target);
		}
		else
		{
			sfxInteractiveActionObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		if (GameState.Instance.MapInfo.type == 9)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MAINVIEW_BTN_TIPS3);
		}
		else
		{
			UIMainLayer.Instance.PushForm("InteractiveActionForm", new FormParamter(1u));
		}
	}

	public IEnumerator ShowForm()
	{
		yield return (object)new WaitForSeconds(1.5f);
		UIMainLayer.Instance.PushForm("mu_ReliveForm", new FormParamter(Hero.Instance.killerName));
		StopCoroutine("RefreshTable");
	}

	public void OnClick_taskBtn()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		isOpen = !isOpen;
		if (isOpen)
		{
			OnClickTaskOpen();
			m_taskBtn.transform.Rotate(0f, m_taskBtn.transform.rotation.y + 180f, 0f);
		}
		else
		{
			OnClickTaskClose();
			m_taskBtn.transform.Rotate(0f, m_taskBtn.transform.rotation.y + 180f, 0f);
		}
	}

	public void OnClick_menuBtn()
	{
		m_menuGo.SetActive(m_closed.activeInHierarchy);
		m_itemQuickUseForm.SetActive(!m_closed.activeInHierarchy);
		m_mountBtn.SetActive(!m_closed.activeInHierarchy);
		m_opened.SetActive(m_closed.activeInHierarchy);
		m_closed.SetActive(!m_closed.activeInHierarchy);
	}

	public void OnClick_bagBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxBagBtnUILoader).gameObject.SetActive(true);
		if (sfxBagBtnObj == null)
		{
			sfxBagBtnObj = new CodeShare.SfxUILoader(sfxBagBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(175f, 175f, 175f), null, sfxBagBtnUILoader.Target);
		}
		else
		{
			sfxBagBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		Tools.WaitOneFarmeDo(delegate
		{
			UIMainLayer.Instance.PushForm("RoleBagForm");
		});
	}

	public void OnClick_skillFormBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxskillFormBtnUILoader).gameObject.SetActive(true);
		if (sfxskillFormBtnObj == null)
		{
			sfxskillFormBtnObj = new CodeShare.SfxUILoader(sfxskillFormBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(175f, 175f, 175f), null, sfxskillFormBtnUILoader.Target);
		}
		else
		{
			sfxskillFormBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		Tools.WaitOneFarmeDo(delegate
		{
			if (GameState.Instance.MapInfo.type == 9)
			{
				UIMainLayer.Instance.PushForm("XueShanMengjingForm", null, isRepeat: false, iScheckCanclose: false);
			}
			else
			{
				UIMainLayer.Instance.PushForm("SkillForm");
			}
		});
	}

	public void OnClick_GuildBtn()
	{
		if (Hero.Instance.m_guildId == 0)
		{
			UIMainLayer.Instance.PushForm("JoinGuildForm");
		}
		else
		{
			UIMainLayer.Instance.PushForm("GuildForm", new FormParamter(Hero.Instance.m_guild));
		}
	}

	public void OnClickTaskOpen()
	{
		m_RoleTaskWindow.GetComponent<TweenPosition>().PlayForward();
	}

	public void OnClickTaskClose()
	{
		m_RoleTaskWindow.GetComponent<TweenPosition>().PlayReverse();
	}

	public void OnClick_YuanBao()
	{
		UIMainLayer.Instance.PushForm("AroundTradeForm");
	}

	public void OnClick_HongQi()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxHongQiBtnUILoader).gameObject.SetActive(true);
		if (sfxHongQiBtnObj == null)
		{
			sfxHongQiBtnObj = new CodeShare.SfxUILoader(sfxHongQiBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(175f, 175f, 175f), null, sfxHongQiBtnUILoader.Target);
		}
		else
		{
			sfxHongQiBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		UIMainLayer.Instance.PushForm("TeamForm");
	}

	public void OnClick_Friend()
	{
		UIMainLayer.Instance.PushForm("FriendsForm");
	}

	public void OnClick_Eye()
	{
	}

	public void OnClick_AddFriend()
	{
		UIMainLayer.Instance.PushForm("PlayersPreviewForm");
	}

	public void OnClick_Shoe()
	{
		UIMainLayer.Instance.PushForm("FollowPlayerForm");
	}

	public void OnClick_AttributeBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxAttributeBtnUILoader).gameObject.SetActive(true);
		if (sfxAttributeBtnObj == null)
		{
			sfxAttributeBtnObj = new CodeShare.SfxUILoader(sfxAttributeBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(175f, 175f, 175f), null, sfxAttributeBtnUILoader.Target);
		}
		else
		{
			sfxAttributeBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		UIMainLayer.Instance.PushForm("RoleAttributeForm");
	}

	private void InitPKModeView()
	{
		AppGame.SetActiveSafe(pKMode.gameObject, value: false);
		IsOpenPKMode = false;
	}

	private void OpenPKModeView()
	{
		pKMode.Open();
	}

	private void SetPKModeIconSprite(int pkMode)
	{
		if (GameState.Instance.MapInfo.type == 14 || GameState.Instance.MapInfo.type == 28)
		{
			if (Hero.Instance.GetTeamSide() == ArenaTeamSide.teamBlue)
			{
				m_PKModeIcon.spriteName = DataManager.GetPkModeSpriteName(3);
			}
			else
			{
				m_PKModeIcon.spriteName = DataManager.GetPkModeSpriteName(4);
			}
		}
		else if (GameState.Instance.MapInfo.type == 30)
		{
			m_PKModeIcon.spriteName = DataManager.GetPkModeSpriteName(2);
		}
		else
		{
			m_PKModeIcon.spriteName = DataManager.GetPkModeSpriteName(pkMode);
		}
	}

	public void OnClick_PKMode()
	{
		IsOpenPKMode = !IsOpenPKMode;
		if (IsOpenPKMode)
		{
			OpenPKModeView();
		}
		else
		{
			AppGame.SetActiveSafe(pKMode.gameObject, value: false);
		}
	}

	public void ShowSummonHud(LocatableController locatableController)
	{
		if (m_PetSetting != null && m_PetSetting[2])
		{
			m_SummonHud.SetActive(true);
			long s64Value = locatableController.m_locatable.GetS64Value(3u);
			long s64Value2 = locatableController.m_locatable.GetS64Value(6u);
			m_SummonHpSlider.value = (float)s64Value / (float)s64Value2;
			m_SummonHpLbl.text = StringBuilderManager.Format("{0}/{1}", s64Value, s64Value2);
			m_SummonName.text = ((locatableController.GetLocatable<Summon>().masterGuid == Hero.Instance.Guid) ? locatableController.GetLocatable<Summon>().Name : "");
			m_SummonLv.text = ((locatableController.GetLocatable<Summon>().masterGuid == Hero.Instance.Guid) ? locatableController.GetLocatable<Summon>().Level.ToString() : "");
		}
	}

	public void HideSummonHud(LocatableController locatableController)
	{
		if (m_PetSetting != null && !m_PetSetting[2] && locatableController.GetLocatable<Summon>().masterGuid == Hero.Instance.Guid)
		{
			m_SummonHud.SetActive(false);
		}
	}

	public void OnClick_SummonStateBtn()
	{
		UIMainLayer.Instance.PushForm("");
	}

	private void OnStartChant(uint spellId, float startTime, float endTime)
	{
	}

	private void OnStopChant(uint spellId)
	{
		if (spellId == m_chantSpellID)
		{
			if (m_chantCoroutine != null)
			{
				StopCoroutine(m_chantCoroutine);
				m_chantCoroutine = null;
			}
			m_startChantTime = 0f;
			m_endChantTime = 0f;
			m_chantSpellID = 0u;
			((Component)m_spellChantProgress).gameObject.SetActive(false);
		}
	}

	private IEnumerator RunChantProgress()
	{
		while (Time.realtimeSinceStartup < m_endChantTime)
		{
			float num = Utils.LerpValue(Time.realtimeSinceStartup, m_startChantTime, m_endChantTime, 0f, 1f);
			m_spellChantName.text = StringBuilderManager.Format("{0}({1}%)", TextMgr.GetSpellName(m_chantSpellID), (num * 100f).ToString("F0"));
			m_spellChantProgress.value = num;
			yield return 1;
		}
		OnStopChant(m_chantSpellID);
	}

	private void UpdateSpellJuqi()
	{
		long s64Value = Hero.Instance.GetS64Value(9u);
		if (s64Value == 0L)
		{
			if (((Component)m_spellJuQiProgress).gameObject.activeSelf)
			{
				((Component)m_spellJuQiProgress).gameObject.SetActive(false);
			}
			return;
		}
		if (!((Component)m_spellJuQiProgress).gameObject.activeSelf)
		{
			((Component)m_spellJuQiProgress).gameObject.SetActive(true);
		}
		double num = 10.0;
		PlayerAttributeInfo playerAttributeInfo = PanelAttribute.Instance.GetPlayerAttributeInfo(Hero.Instance.Guid);
		if (playerAttributeInfo != null)
		{
			num = playerAttributeInfo.m_allAttrs[149].v;
		}
		Hero.Instance.GetS64Value(10u);
		m_spellJuQiProgress.value = (float)s64Value / (float)num;
		if (Hero.Instance.Career == PlayerCareer.tangmenrenxia)
		{
			m_spellJuqiName.text = TextMgr.Format(Text4UI.MainWindow_ShaYi, s64Value, (int)num);
		}
		else
		{
			m_spellJuqiName.text = TextMgr.Format(Text4UI.MainWindow_JuQi, s64Value, (int)num);
		}
	}

	private void ResetShaQiShow()
	{
		long s64Value = Hero.Instance.GetS64Value(8u);
		if (s64Value == 0L)
		{
			AppGame.SetActiveSafe(((Component)m_shaQiShow).gameObject, value: false);
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<uint, SpellLearnInfo> allSpellLearnInfo in SpellState.Instance.allSpellLearnInfos)
		{
			if (allSpellLearnInfo.Value.pSpellProto != null && Utils.BIT_ISSET(allSpellLearnInfo.Value.pSpellProto.siInfo.spellSpecialTypes, 11))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			AppGame.SetActiveSafe(((Component)m_shaQiShow).gameObject, value: false);
			return;
		}
		AppGame.SetActiveSafe(((Component)m_shaQiShow).gameObject, value: true);
		UISpriteAnimation component = ((Component)m_shaQiShow).GetComponent<UISpriteAnimation>();
		if (s64Value <= 5)
		{
			m_shaQiShow.spriteName = StringBuilderManager.Format("shaqi_{0}", s64Value);
			((Behaviour)component).enabled = false;
		}
		else
		{
			((Behaviour)component).enabled = true;
			component.namePrefix = StringBuilderManager.Format("shaqi_{0}-", s64Value);
		}
	}

	private void OnClickChange(bool isMenuActive)
	{
		SwitchTweenerBtnIcon(isMenuActive);
		ChangeBtnMenuActive(isMenuActive);
	}

	public void OnClick_switchTweenerBtn()
	{
		OnClickChange(!m_btnMenuTweener.isActive);
	}

	public void OnClick_switchBtn()
	{
		OnClickChange(!m_btnMenuTweener.isActive);
	}

	private void ChangeBtnMenuActive(bool isMenuActive)
	{
		if (isMenuActive != m_btnMenuTweener.isActive)
		{
			m_btnMenuTweener.OnClickChange();
		}
	}

	private void SwitchTweenerBtnIcon(bool isMenuActive)
	{
		_ = m_btnMenuTweener.isActive;
	}

	public void SetSwitchBtn(bool show)
	{
		m_switchBaseState = show;
		m_switchBase1.SetActive(!show);
		m_switchBase2.SetActive(show);
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.SHOW_LAST4BTN;
		e.Params.Add(m_switchBaseState);
		MPEventManager.Instance.AddNewEvent(e);
	}

	public void SetdrugBtn(bool show)
	{
	}

	public void RefreshTianmenStatus(bool show, float val)
	{
		AppGame.SetActiveSafe(((Component)m_tianmenSlider).gameObject, show);
		m_tianmenSlider.value = val;
	}

	public void RefreshGczStatus(bool show, float val, uint entryId)
	{
		AppGame.SetActiveSafe(((Component)m_gczSlider).gameObject, show);
		if (show)
		{
			m_gczSlider.value = val;
			m_gczFlag.text = TextMgr.GetCharName(entryId);
		}
	}

	public void OnClick_TianmenBtn()
	{
		UIMainLayer.Instance.PushForm("TianMenForm");
	}

	public void OnClick_switchBaseBtn()
	{
		m_switchBaseState = !m_switchBaseState;
		SetSwitchBtn(m_switchBaseState);
	}

	public void SetAutoOn()
	{
		if (!Hero.Instance.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_ZONE_SAFE) && GameState.Instance.CanUseAuto())
		{
			mAutoState = true;
			m_autoOn.SetActive(mAutoState);
			m_autoOff.SetActive(!mAutoState);
			SetAutoSFX();
		}
	}

	private void SetAutoSFX()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		AutoCombat.Instance.StartAutoCombat(mAutoState);
		if (mAutoState)
		{
			((Component)sfxAutoUILoader).gameObject.SetActive(true);
			if (sfxAutoObjet == null)
			{
				sfxAutoObjet = new CodeShare.SfxUILoader(sfxAutoUILoader, "sfx_ui_zidongxunlu", new Vector3(220f, 320f, 200f), null, sfxAutoUILoader.Target);
			}
			else
			{
				sfxAutoObjet.SetSfxName("sfx_ui_zidongxunlu");
			}
		}
		else
		{
			((Component)sfxAutoUILoader).gameObject.SetActive(false);
		}
		((Component)sfxAutoBtnUILoader).gameObject.SetActive(true);
		if (sfxAutoBtnObj == null)
		{
			sfxAutoBtnObj = new CodeShare.SfxUILoader(sfxAutoBtnUILoader, "sfx_ui_dianjifang_bai", new Vector3(100f, 100f, 100f), null, sfxAutoBtnUILoader.Target);
		}
		else
		{
			sfxAutoBtnObj.SetSfxName("sfx_ui_dianjifang_bai");
		}
	}

	public void OnClick_AutoBtn()
	{
		if (!Hero.Instance.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_ZONE_SAFE))
		{
			if (!GameState.Instance.CanUseAuto())
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MAINVIEW_BTN_TIPS4);
				return;
			}
			mAutoState = !mAutoState;
			m_autoOn.SetActive(mAutoState);
			m_autoOff.SetActive(!mAutoState);
			SetAutoSFX();
		}
	}

	public void OnClick_TargetBtn()
	{
		mTargetState = !mTargetState;
		m_TargetOn.SetActive(mTargetState);
		m_TargetOff.SetActive(!mTargetState);
		MPEventManager.Instance.AddNewEvent(MPETypes.SpellInfoRefresh);
	}

	public void OnClick_WorldMapBtn()
	{
		UIMainLayer.Instance.PushForm("WorldMapWindow");
	}

	public void OnClick_Setting()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxSettingUILoader).gameObject.SetActive(true);
		if (sfxSettingObj == null)
		{
			sfxSettingObj = new CodeShare.SfxUILoader(sfxSettingUILoader, "sfx_ui_dianjifang_bai", new Vector3(100f, 100f, 100f), null, sfxSettingUILoader.Target);
		}
		else
		{
			sfxSettingObj.SetSfxName("sfx_ui_dianjifang_bai");
		}
		UIMainLayer.Instance.PushForm("GameSettingForm", new FormParamter(FormType.SETTING_FORM));
	}

	public void OnClick_Setting1()
	{
		UIMainLayer.Instance.PushForm("GameSettingForm", new FormParamter(FormType.SETTING_FORM1));
	}

	public void OnClick_cardBookBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxcardBookBtnUILoader).gameObject.SetActive(true);
		if (sfxcardBookBtnObj == null)
		{
			sfxcardBookBtnObj = new CodeShare.SfxUILoader(sfxcardBookBtnUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(150f, 150f, 150f), null, sfxcardBookBtnUILoader.Target);
		}
		else
		{
			sfxcardBookBtnObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("CardBookForm");
	}

	public void OnClick_MonthlyRushBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxMonthlyRushUILoader).gameObject.SetActive(true);
		if (sfxMonthlyRushObj == null)
		{
			sfxMonthlyRushObj = new CodeShare.SfxUILoader(sfxMonthlyRushUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxMonthlyRushUILoader.Target);
		}
		else
		{
			sfxMonthlyRushObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("MonthlyRushFrom");
	}

	public void OnClick_AchieveDicBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxAchieveDicClickUILoader).gameObject.SetActive(true);
		if (sfxAchieveDicClickObj == null)
		{
			sfxAchieveDicClickObj = new CodeShare.SfxUILoader(sfxAchieveDicClickUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxAchieveDicClickUILoader.Target);
		}
		else
		{
			sfxAchieveDicClickObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("OperatingActivityDicFrom");
	}

	public void OnClick_FirstRushBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxFirstRushUILoader).gameObject.SetActive(true);
		if (sfxFirstRushObj == null)
		{
			sfxFirstRushObj = new CodeShare.SfxUILoader(sfxFirstRushUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxFirstRushUILoader.Target);
		}
		else
		{
			sfxFirstRushObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("FirstRushFrom");
	}

	public void OnClick_AchieveFuliBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxAchieveFuliClickUILoader).gameObject.SetActive(true);
		if (sfxAchieveFuliClickObj == null)
		{
			sfxAchieveFuliClickObj = new CodeShare.SfxUILoader(sfxAchieveFuliClickUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxAchieveFuliClickUILoader.Target);
		}
		else
		{
			sfxAchieveFuliClickObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("FuliForm");
	}

	public void OnClick_AchieveDayFuliBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxAchieveDayFuliClickUILoader).gameObject.SetActive(true);
		if (sfxAchieveDayFuliClickObj == null)
		{
			sfxAchieveDayFuliClickObj = new CodeShare.SfxUILoader(sfxAchieveDayFuliClickUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxAchieveDayFuliClickUILoader.Target);
		}
		else
		{
			sfxAchieveDayFuliClickObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("EverDayRewardForm");
	}

	public void OnClick_AchieveTeQuanBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxAchieveTeQuanClickUILoader).gameObject.SetActive(true);
		if (sfxAchieveTeQuanClickObj == null)
		{
			sfxAchieveTeQuanClickObj = new CodeShare.SfxUILoader(sfxAchieveTeQuanClickUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxAchieveTeQuanClickUILoader.Target);
		}
		else
		{
			sfxAchieveTeQuanClickObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("TeQuanRewardForm");
	}

	public void OnClick_ImperialStreetBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxImperialStreetBtnUILoader).gameObject.SetActive(true);
		if (sfxImperialStreetBtnObj == null)
		{
			sfxImperialStreetBtnObj = new CodeShare.SfxUILoader(sfxImperialStreetBtnUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxImperialStreetBtnUILoader.Target);
		}
		else
		{
			sfxImperialStreetBtnObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("ImperialStreetFrom");
	}

	public void OnClick_posunIcon()
	{
		PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MainWindow_EquipBrokenHint, (m_posunIcon.spriteName == "posun_2") ? 5 : 16);
	}

	public void OnClick_cancelInteractiveBtn()
	{
		NetPacket pck = NetPacket.New(539);
		GameSession.Instance.SendAndDropNetPacket(pck);
	}

	public void OnClick_heroMsgHint()
	{
		WaitingHeroMsg.Instance.ExecuteNextWaittingToDo();
	}

	public void OnClick_mailMsgHint()
	{
		MessageManager.Instance.PopMsgBoxWithConfirm(TextMgr.GetText4UI(Text4UI.MAIL_CLICK_MSG_HINT));
		m_mailMsgHint.SetActive(ServerDataCache.Instance._MailHandler.mailNewCount != 0);
	}

	public void OnClick_moveBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxmoveBtnUILoader).gameObject.SetActive(true);
		if (sfxmoveBtnObj == null)
		{
			sfxmoveBtnObj = new CodeShare.SfxUILoader(sfxmoveBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(140f, 140f, 140f), null, sfxmoveBtnUILoader.Target);
		}
		else
		{
			sfxmoveBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		bool flag = Hero.Instance.HasFlag(22u, 2048u);
		NetPacket netPacket = NetPacket.New(620);
		netPacket.Write(!flag);
		GameSession.Instance.SendAndDropNetPacket(netPacket);
	}

	public void OnClick_sitBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxsitBtnUILoader).gameObject.SetActive(true);
		if (sfxsitBtnObj == null)
		{
			sfxsitBtnObj = new CodeShare.SfxUILoader(sfxsitBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(140f, 140f, 140f), null, sfxsitBtnUILoader.Target);
		}
		else
		{
			sfxsitBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		if (GameState.Instance.MapInfo.type == 9)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MAINVIEW_BTN_TIPS2);
		}
		else if (!Hero.Instance.Controller.m_MovementComponent.AlreadyMove && !AutoWay.Instance.IsAutoWay() && !Hero.Instance.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
		{
			if (Hero.Instance.GetS32Value(37u) != 0)
			{
				OnClick_cancelInteractiveBtn();
			}
			Hero.Instance.Controller.CastSpell(11825u);
		}
	}

	public void OnClick_mountBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxmountBtnUILoader).gameObject.SetActive(true);
		if (sfxmountBtnObj == null)
		{
			sfxmountBtnObj = new CodeShare.SfxUILoader(sfxmountBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(140f, 140f, 140f), null, sfxmountBtnUILoader.Target);
		}
		else
		{
			sfxmountBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		if (GameState.Instance.MapInfo.type == 9)
		{
			if (Hero.Instance.MountID != 0)
			{
				GameSession.Instance.SendShowMount(show: false);
			}
			else
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MAINVIEW_BTN_TIPS1);
			}
			return;
		}
		if (Hero.Instance.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_SIT_IN_MEDITATION))
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.MAINVIEW_BTN_TIPS1);
			return;
		}
		if (Hero.Instance.m_interactiveData.m_isInteracting)
		{
			ChatInfoManager.Instance.AddServerChatMessage(TextMgr.GetText4UI(Text4UI.Interactive_MountDown));
			OnClick_cancelInteractiveBtn();
		}
		if (Hero.Instance.GetS32Value(37u) != 0)
		{
			OnClick_cancelInteractiveBtn();
		}
		GameSession.Instance.SendShowMount(Hero.Instance.MountID == 0);
	}

	public void OnClick_commerceQuestbtn()
	{
		m_commerceQuestbtn.SetActive(false);
		MessageManager.Instance.PopMsgBoxNoneBtn(m_commerceQuestTitie);
	}

	public void OnClick_ShanHeBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxShanHeBtnUILoader).gameObject.SetActive(true);
		if (sfxShanHeBtnObj == null)
		{
			sfxShanHeBtnObj = new CodeShare.SfxUILoader(sfxShanHeBtnUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(150f, 150f, 150f), null, sfxShanHeBtnUILoader.Target);
		}
		else
		{
			sfxShanHeBtnObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("ShanHeSheJiForm");
	}

	public void OnClick_QuestListBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxQuestListBtnUILoader).gameObject.SetActive(true);
		if (sfxQuestListBtnObj == null)
		{
			sfxQuestListBtnObj = new CodeShare.SfxUILoader(sfxQuestListBtnUILoader, "sfx_ui_dianjiyuan_lv", new Vector3(175f, 175f, 175f), null, sfxQuestListBtnUILoader.Target);
		}
		else
		{
			sfxQuestListBtnObj.SetSfxName("sfx_ui_dianjiyuan_lv");
		}
		UIMainLayer.Instance.PushForm("QuestListForm");
	}

	public void OnClick_Manuallevelup()
	{
		UIMainLayer.Instance.PushForm("RoleAttributeForm");
		isManualfirstenter = false;
		RefreshExpBar();
	}

	public void OnClick_huashan_normalSkill()
	{
		if (!GameSetting.Instance.CheckNeedPrompt(MessageBox.DontPromptType.DONT_PROMPT_HUASHAN_SKILL_NORMAL))
		{
			GameSession.Instance.SendHuaShanSkillLevelUp(isSp: false);
			return;
		}
		MessageManager.Instance.PopSngxMsgBox(TextMgr.GetText4UI(Text4UI.HuaShan_HintNormal), TextMgr.GetText4UI(Text4UI.Common_Cancel), null, TextMgr.GetText4UI(Text4UI.Common_Confirm), delegate
		{
			GameSession.Instance.SendHuaShanSkillLevelUp(isSp: false);
		}, null, MessageBox.DontPromptType.DONT_PROMPT_HUASHAN_SKILL_NORMAL, null, leftCownDown: false, canClose: false);
	}

	public void OnClick_huashan_spSkill()
	{
		if (!GameSetting.Instance.CheckNeedPrompt(MessageBox.DontPromptType.DONT_PROMPT_HUASHAN_SKILL_SP))
		{
			GameSession.Instance.SendHuaShanSkillLevelUp(isSp: true);
			return;
		}
		MessageManager.Instance.PopSngxMsgBox(TextMgr.GetText4UI(Text4UI.HuaShan_HintSp), TextMgr.GetText4UI(Text4UI.Common_Cancel), null, TextMgr.GetText4UI(Text4UI.Common_Confirm), delegate
		{
			GameSession.Instance.SendHuaShanSkillLevelUp(isSp: true);
		}, null, MessageBox.DontPromptType.DONT_PROMPT_HUASHAN_SKILL_SP, null, leftCownDown: false, canClose: false);
	}

	public void OnClick_SaiBeiBtn()
	{
		if (Hero.Instance.GetCampType() != CharCampType.None)
		{
			UIMainLayer.Instance.PushForm("InfluenceForm");
		}
		else
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.InfluenceFormTips_1);
		}
	}

	public void OnClick_ZhanChangBtn()
	{
		UIMainLayer.Instance.PushForm("ZhanChangForm");
	}

	public void OnClick_RankBtn()
	{
		UIMainLayer.Instance.PushForm("AllRankForm");
	}

	public void OnClick_GuideBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxGuideUILoader).gameObject.SetActive(true);
		if (sfxGuideObj == null)
		{
			sfxGuideObj = new CodeShare.SfxUILoader(sfxGuideUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxGuideUILoader.Target);
		}
		else
		{
			sfxGuideObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("GuideFrom");
	}

	public void OnClick_Achieve430Btn()
	{
	}

	public void OnClick_ItemskillChoseBtn()
	{
		if (!UIMainLayer.Instance.IsTopmostFormByName("SpellItemChoseForm"))
		{
			UIMainLayer.Instance.PushForm("SpellItemChoseForm");
		}
		else
		{
			UIMainLayer.Instance.PopForm();
		}
	}

	public void OnClick_AchieveBtn()
	{
		UIMainLayer.Instance.PushForm("AchieveForm");
	}

	public void OnClick_HelpGuideBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxhelpGuideUILoader).gameObject.SetActive(true);
		if (sfxhelpGuideObj == null)
		{
			sfxhelpGuideObj = new CodeShare.SfxUILoader(sfxhelpGuideUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxhelpGuideUILoader.Target);
		}
		else
		{
			sfxhelpGuideObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("HelpGuideFrom");
	}

	public void OnClick_LevelBenefitBtn()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		((Component)sfxLevelBenefitBtnUILoader).gameObject.SetActive(true);
		if (sfxLevelBenefitBtnObj == null)
		{
			sfxLevelBenefitBtnObj = new CodeShare.SfxUILoader(sfxLevelBenefitBtnUILoader, "sfx_ui_dianjiyuan_bai", new Vector3(175f, 175f, 175f), null, sfxLevelBenefitBtnUILoader.Target);
		}
		else
		{
			sfxLevelBenefitBtnObj.SetSfxName("sfx_ui_dianjiyuan_bai");
		}
		UIMainLayer.Instance.PushForm("LevelBenefitForm");
	}

	public void OnClick_TournamentBtn()
	{
		UIMainLayer.Instance.PushForm("TournamentForm");
	}

	public void OnClick_changeTempAcc()
	{
		AppGame.Instance.m_UnityPlugin.ChangeSDK_Account();
	}

	public void OnClick_ActivityShowBtn()
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		mOtherActivityIsOpen = !mOtherActivityIsOpen;
		if (mOtherActivityIsOpen)
		{
			m_ActivityShowBtn.transform.Rotate(0f, m_ActivityShowBtn.transform.rotation.y + 180f, 0f);
		}
		else
		{
			m_ActivityShowBtn.transform.Rotate(0f, m_ActivityShowBtn.transform.rotation.y + 180f, 0f);
		}
		AppGame.SetActiveSafe(m_OtherActivityGrid, !m_OtherActivityGrid.activeSelf);
	}

	public void SetOtherActivityBtninfo(bool isshow)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (mOtherActivityIsOpen != isshow)
		{
			mOtherActivityIsOpen = isshow;
			if (mOtherActivityIsOpen)
			{
				m_ActivityShowBtn.transform.Rotate(0f, m_ActivityShowBtn.transform.rotation.y + 180f, 0f);
			}
			else
			{
				m_ActivityShowBtn.transform.Rotate(0f, m_ActivityShowBtn.transform.rotation.y + 180f, 0f);
			}
			AppGame.SetActiveSafe(m_OtherActivityGrid, !m_OtherActivityGrid.activeSelf);
		}
	}
}
