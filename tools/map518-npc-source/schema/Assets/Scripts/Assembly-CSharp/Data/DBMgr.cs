using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using UnityEngine;
using UnityEngine.Networking;

public class DBMgr
{
	public CTableCache<activity_butler> tblActivityButler;

	public CTableCache<activity_find_resource> tblActivityFindResource;

	public CTableCache<activity_ineed> tblActivityIneed;

	public CTableCache<activity_prototype> tblActivityPrototype;

	public CTableCache<activity_start_show> tblActivityStartShow;

	public CTableCache<BundleDir> tblBundleDir;

	public CTableCache<DropItemModle> tblDropItemModle;

	public CTableCache<everyweek_mustdo> tblEveryweekMustdo;

	public CTableCache<functionlock> tblFunctionlock;

	public CTableCache<ItemUseDesign> tblItemUseDesign;

	public CTableCache<jumpsource> tblJumpsource;

	public CTableCache<JumpSourceItem> tblJumpSourceItem;

	public CTableCache<activity_award> tblActivityAward;

	public CTableCache<liveness_gift> tblLivenessGift;

	public CTableCache<ItemTransmit> tblItemTransmit;

	public CTableCache<MapTransmit> tblMapTransmit;

	public CTableCache<MapSpecial> tblMapSpecial;

	public CTableCache<ModleSound> tblModleSound;

	public CTableCache<npc_function> tblNpcFunction;

	public CTableCache<PlayerAttribute> tblPlayerAttribute;

	public CTableCache<Public_NoticeServer> tblPublicNoticeServer;

	public CTableCache<Public_NoticePlayer> tblPublicNoticePlayer;

	public CTableCache<randomname> tblRandomname;

	public CTableCache<Spell_Cast> tblSpellCast;

	public CTableCache<ShopPrototype> tblShopPrototype;

	public CTableCache<vipservice> tblVipservice;

	public CTableCache<vipservicecost> tblVipservicecost;

	public CTableCache<CharPrototype> tblCharPrototype;

	public CTableCache<Configure> tblConfigure;

	public CTableCache<CreatureSpawn> tblCreatureSpawn;

	public CTableCache<CreatureObstacle> tblCreatureObstacle;

	public CTableCache<QuestDialogue> tblQuestDialogue;

	public CTableCache<GameTime> tblGameTime;

	public CTableCache<GlobalValue> tblGlobalValue;

	public CTableCache<ItemEquipPrototype> tblItemEquipPrototype;

	public CTableCache<ItemPrototype> tblItemPrototype;

	public CTableCache<LandmarkPoint> tblLandmarkPoint;

	public CTableCache<MapInfo> tblMapInfo;

	public CTableCache<MapZone> tblMapZone;

	public CTableCache<PayShop> tblPayShop;

	public CTableCache<QuestPrototype> tblQuestPrototype;

	public CTableCache<QuestQuestion> tblQuestQuestion;

	public CTableCache<ResourceModel> tblResourceModel;

	public CTableCache<ResourceSound> tblResourceSound;

	public CTableCache<ResourceTexture> tblResourceTexture;

	public CTableCache<SceneInfo> tblSceneInfo;

	public CTableCache<SObjPrototype> tblSObjPrototype;

	public CTableCache<SpellInfo> tblSpellInfo;

	public CTableCache<SpellLevelEffectInfo> tblSpellLevelEffectInfo;

	public CTableCache<SpellLevelInfo> tblSpellLevelInfo;

	public CTableCache<SpellMissileInfo> tblSpellMissileInfo;

	public CTableCache<StaticObjectSpawn> tblStaticObjectSpawn;

	public CTableCache<StaticObjectObstacle> tblStaticObjectObstacle;

	public CTableCache<string_text_list> tblStringTextList;

	public CTableCache<TeleportPoint> tblTeleportPoint;

	public CTableCache<tutorial_proto> tblTutorialProto;

	public CTableCache<tutorial_trigger> tblTutorialTrigger;

	public CTableCache<activity_award_special> tblActivityAwardSpecial;

	public CTableCache<ItemEquipSuit> tblItemEquipSuit;

	public CTableCache<ItemEquipSuitAttr> tblItemEquipSuitAttr;

	public CTableCache<TableFormConfig> tblTableFormConfig;

	public CTableCache<ItemUseInfo> tblItemUseInfo;

	public CTableCache<ItemTooltipInfo> tblItemTooltipInfo;

	public CTableCache<activity_consume> tblActivityConsume;

	public CTableCache<MapSetting> tblMapSetting;

	public CTableCache<ItemEquipAttr> tblItemEquipAttr;

	public CTableCache<ItemMountPrototype> tblItemMountPrototype;

	public CTableCache<BagUnlock> tblBagUnlock;

	public CTableCache<MountStrengthenup> tblMountStrengthenup;

	public CTableCache<mountChoiceStrengthenup> tblMountChoiceStrengthenup;

	public CTableCache<choiceStrengthenupCost> tblChoiceStrengthenupCost;

	public CTableCache<mountInherit> tblMountInherit;

	public CTableCache<JX_Create_role> tblJXCreateRole;

	public CTableCache<basic_actions> tblBasicActions;

	public CTableCache<Paly_Levelinfo> tblPalyLevelinfo;

	public CTableCache<PalyLifeneili> tblPalyLifeneili;

	public CTableCache<PalyGenrelevel> tblPalyGenrelevel;

	public CTableCache<PalyGenreinfo> tblPalyGenreinfo;

	public CTableCache<NpcShop> tblNpcShop;

	public CTableCache<ItemArmorPrototype> tblItemArmorPrototype;

	public CTableCache<ItemRingPrototype> tblItemRingPrototype;

	public CTableCache<SpellStudy> tblSpellStudy;

	public CTableCache<SpellName> tblSpellName;

	public CTableCache<ItemColumnPrototype> tblItemColumnPrototype;

	public CTableCache<equip_upgrade> tblEquipUpgrade;

	public CTableCache<UpgradeStone> tblUpgradeStone;

	public CTableCache<MapNpcshow> tblMapNpcshow;

	public CTableCache<ItemSjadePrototype> tblItemSjadePrototype;

	public CTableCache<ItemSjadeCompose> tblItemSjadeCompose;

	public CTableCache<ItemSpecialPrototype> tblItemSpecialPrototype;

	public CTableCache<MeltingUIIcon> tblMeltingUIIcon;

	public CTableCache<meltingLevelAttribute> tblMeltingLevelAttribute;

	public CTableCache<meltingConsume> tblMeltingConsume;

	public CTableCache<meltingUpgrade> tblMeltingUpgrade;

	public CTableCache<CardUIIcon> tblCardUIIcon;

	public CTableCache<CardLevelUp> tblCardLevelUp;

	public CTableCache<CardLevelAttribute> tblCardLevelAttribute;

	public CTableCache<CardCompoundProbability> tblCardCompoundProbability;

	public CTableCache<item_rarebook_prototype> tblItemRarebookPrototype;

	public CTableCache<itemRarebookUpgrade> tblItemRarebookUpgrade;

	public CTableCache<ZhenwuAttribute> tblZhenwuAttribute;

	public CTableCache<ItemSecretPrototype> tblItemSecretPrototype;

	public CTableCache<InteractiveAction> tblInteractiveAction;

	public CTableCache<InteractiveDistance> tblInteractiveDistance;

	public CTableCache<NpcExchangeShop> tblNpcExchangeShop;

	public CTableCache<ExchangeMode> tblExchangeMode;

	public CTableCache<NpcExchangeShopName> tblNpcExchangeShopName;

	public CTableCache<GuildStudy> tblGuildStudy;

	public CTableCache<GuildForging> tblGuildForging;

	public CTableCache<GuildLevel> tblGuildLevel;

	public CTableCache<shanhe> tblShanhe;

	public CTableCache<MeridianAtt> tblMeridianAtt;

	public CTableCache<MeridianLevelUp> tblMeridianLevelUp;

	public CTableCache<MeridianUI> tblMeridianUI;

	public CTableCache<ItemTitlePrototype> tblItemTitlePrototype;

	public CTableCache<RechargeShopGoods> tblRechargeShopGoods;

	public CTableCache<RechargeShop> tblRechargeShop;

	public CTableCache<QuestLeft> tblQuestLeft;

	public CTableCache<guatteat> tblGuatteat;

	public CTableCache<EquipRecycle> tblEquipRecycle;

	public CTableCache<EquipUpgradeRecycle> tblEquipUpgradeRecycle;

	public CTableCache<HorseEquipUpgradeRecycle> tblHorseEquipUpgradeRecycle;

	public CTableCache<soultitle> tblSoultitle;

	public CTableCache<soulatt> tblSoulatt;

	public CTableCache<soullv> tblSoullv;

	public CTableCache<TianyiAtt> tblTianyiAtt;

	public CTableCache<TianyiLv> tblTianyiLv;

	public CTableCache<forceinfo> tblForceinfo;

	public CTableCache<forcecart> tblForcecart;

	public CTableCache<PopFamily> tblPopFamily;

	public CTableCache<PopLevel> tblPopLevel;

	public CTableCache<PopData> tblPopData;

	public CTableCache<CharSpellCover> tblCharSpellCover;

	public CTableCache<Spell_Cast_Sub> tblSpellCastSub;

	public CTableCache<LifeSkillIcon> tblLifeSkillIcon;

	public CTableCache<RecipeFilter> tblRecipeFilter;

	public CTableCache<LifeMakingSkill> tblLifeMakingSkill;

	public CTableCache<LifeGatherSkill> tblLifeGatherSkill;

	public CTableCache<XueShan> tblXueShan;

	public CTableCache<ItemglyphsPrototype> tblItemglyphsPrototype;

	public CTableCache<ItemglyphsUpgrade> tblItemglyphsUpgrade;

	public CTableCache<ItemglyphsQuality> tblItemglyphsQuality;

	public CTableCache<glyphsAtt> tblGlyphsAtt;

	public CTableCache<autoskill> tblAutoskill;

	public CTableCache<QuestShop> tblQuestShop;

	public CTableCache<ItemSuitPrototype> tblItemSuitPrototype;

	public CTableCache<ItemSuit> tblItemSuit;

	public CTableCache<SwordAttribute> tblSwordAttribute;

	public CTableCache<SpellCost> tblSpellCost;

	public CTableCache<CombinedModel> tblCombinedModel;

	public CTableCache<duplicate_flip> tblDuplicateFlip;

	public CTableCache<AchievementMainName> tblAchievementMainName;

	public CTableCache<AchievementSubName> tblAchievementSubName;

	public CTableCache<AchievementMain> tblAchievementMain;

	public CTableCache<AchievementConditions> tblAchievementConditions;

	public CTableCache<RankDetail> tblRankDetail;

	public CTableCache<RankAll> tblRankAll;

	public CTableCache<RankGroup> tblRankGroup;

	public CTableCache<LevelRewards> tblLevelRewards;

	public CTableCache<activityReminder> tblActivityReminder;

	public CTableCache<dailyReward> tblDailyReward;

	public CTableCache<dailyActivation> tblDailyActivation;

	public CTableCache<dailyCalendar> tblDailyCalendar;

	public CTableCache<OfficesShow> tblOfficesShow;

	public CTableCache<LingShi> tblLingShi;

	public CTableCache<LingShiCompose> tblLingShiCompose;

	public CTableCache<LingShiAttribute> tblLingShiAttribute;

	public CTableCache<LingShiGenerate> tblLingShiGenerate;

	public CTableCache<LingShiComposeMatrix> tblLingShiComposeMatrix;

	public CTableCache<HroseequipStrengthen> tblHroseequipStrengthen;

	public CTableCache<HroseequipAtt> tblHroseequipAtt;

	public CTableCache<HroseequipSuit> tblHroseequipSuit;

	public CTableCache<HroseequipFrom> tblHroseequipFrom;

	public CTableCache<HroseequipAttpool> tblHroseequipAttpool;

	public CTableCache<helpEquip> tblHelpEquip;

	public CTableCache<helpGuide> tblHelpGuide;

	public CTableCache<zhanyinStrengthen> tblZhanyinStrengthen;

	public CTableCache<zhanyinAtt> tblZhanyinAtt;

	public CTableCache<zhanyinRefine> tblZhanyinRefine;

	public CTableCache<zhanyinSuittext> tblZhanyinSuittext;

	public CTableCache<zhanyinAnalyse> tblZhanyinAnalyse;

	public CTableCache<zhanyinAttpool> tblZhanyinAttpool;

	public CTableCache<zhanyinSuit> tblZhanyinSuit;

	public CTableCache<canghaiAtt> tblCanghaiAtt;

	public CTableCache<canghaiSuit> tblCanghaiSuit;

	public CTableCache<canghaiSuithigh> tblCanghaiSuithigh;

	public CTableCache<canghaiAnalyse> tblCanghaiAnalyse;

	public CTableCache<canghaiRefine> tblCanghaiRefine;

	public CTableCache<canghaiRefinemax> tblCanghaiRefinemax;

	public CTableCache<canghaiAttpool> tblCanghaiAttpool;

	public CTableCache<Abnormal_State> tblAbnormalState;

	public CTableCache<MissileDisSfx> tblMissileDisSfx;

	public CTableCache<SkillLevelBuff> tblSkillLevelBuff;

	public CTableCache<MinkAttribute> tblMinkAttribute;

	public CTableCache<PrivilegeCard> tblPrivilegeCard;

	private Dictionary<string, Action<string>> m_tblSwitchs;

	private Dictionary<string, DBTableIndex> m_tblIdxs;

	private Queue<Action> m_asyncTasks;

	private bool m_hasError;

	private Queue<Action> m_finishTasks = new Queue<Action>();

	public static DBMgr Instance { get; } = new DBMgr();

	public string GetText(uint id, STRING_TEXT_TYPE type)
	{
		return GetText((ulong)(((long)type << 32) + id));
	}

	public string GetText(ulong textId)
	{
		return tblStringTextList.GetEntry(textId).stringCN;
	}

	public void AddOrRunFinishTask(Action task)
	{
		if (m_finishTasks != null)
		{
			m_finishTasks.Enqueue(task);
		}
		else
		{
			task();
		}
	}

	private void RunAllFinishTasks()
	{
		// M3: 同步加载下 AsyncLoadDB 可能被多次调用（重复登录），m_finishTasks 已被上次置 null，判空保护。
		if (m_finishTasks == null)
		{
			return;
		}
		foreach (Action finishTask in m_finishTasks)
		{
			finishTask();
		}
		m_finishTasks = null;
	}

	// M3 调试: 原为异步(UnityWebRequest + ThreadPool)加载 worlddb，临时改同步加载，便于调试；恢复时取消注释。
	public IEnumerator AsyncLoadDB(Action<bool, Dictionary<string, DBTableIndex>> cb)
	{
		string uri = ResPathBase.GetHotFileURI("worlddb.bin");
		//UnityWebRequest webRequest = UnityWebRequest.Get(uri);
		//try
		//{
		//	yield return webRequest.SendWebRequest();
		//	if (webRequest.isNetworkError || webRequest.isHttpError)
		//	{
		//		Debug.LogErrorFormat("load worlddb file`{0}` failed, {1}.", new object[2] { uri, webRequest.error });
		//		yield break;
		//	}
		//	NetBuffer buffer = new NetBuffer(webRequest.downloadHandler.data, 0, webRequest.downloadHandler.data.Length);
		//	ThreadPool.QueueUserWorkItem(delegate
		//	{
		//		m_tblIdxs = ReadAllDBTableIndex(buffer);
		//		m_tblSwitchs = new Dictionary<string, Action<string>>();
		//		m_asyncTasks = new Queue<Action>();
		//		LoadAllDBTable();
		//		RunAllAsyncTasks();
		//		//AddAsyncTask((Func<bool>)SpellMgr.Instance.LoadSpellRelation);
		//		RunAllAsyncTasks();
		//		Submit(cb, m_hasError, m_tblIdxs);
		//		SubmitAllFinishTasks();
		//	});
		//}
		//finally
		//{
		//	((IDisposable)webRequest)?.Dispose();
		//}
		// M3 同步版：直接读文件 + 同步加载所有表 + 直接回调
		byte[] data = File.ReadAllBytes(uri.Replace("file:///", ""));
		NetBuffer buffer = new NetBuffer(data, 0, data.Length);
		m_tblIdxs = ReadAllDBTableIndex(buffer);
		m_tblSwitchs = new Dictionary<string, Action<string>>();
		m_asyncTasks = new Queue<Action>();
		LoadAllDBTable();
		RunAllAsyncTasks();
		// M5: 战斗系统解锁
		SpellMgr.Instance.LoadSpellRelation();
		GameConfig.Instance.LoadAllConfig();
		RunAllAsyncTasks();
		if (cb != null)
		{
			cb(m_hasError, m_tblIdxs);
		}
		SubmitAllFinishTasks();
		yield break;
	}

	// M3 调试: 原为 ThreadPool 异步切表，临时改同步，便于调试；恢复时取消注释。
	public void AsyncSwitchDB(List<KeyValuePair<string, string>> tblNames, List<Action> afterTasks, Action<bool, List<KeyValuePair<string, string>>> cb)
	{
		//ThreadPool.QueueUserWorkItem(delegate
		//{
		//	SwitchAllDBTable(tblNames);
		//	RunAllAsyncTasks();
		//	AddAsyncTasks(afterTasks);
		//	RunAllAsyncTasks();
		//	Submit(cb, m_hasError, tblNames);
		//});
		// M3 同步版
		SwitchAllDBTable(tblNames);
		RunAllAsyncTasks();
		AddAsyncTasks(afterTasks);
		RunAllAsyncTasks();
		if (cb != null)
		{
			cb(m_hasError, tblNames);
		}
	}

	// M3 调试: 原为 ThreadPool 异步加载单表文件，临时改同步，便于调试；恢复时取消注释。
	public bool AsyncSwitchDBFile(string tblName, AtomicCounter counter)
	{
		if (m_tblSwitchs.TryGetValue(tblName, out var value))
		{
			value(tblName);
			counter.Add(m_asyncTasks.Count);
			//foreach (Action task in m_asyncTasks)
			//{
			//	ThreadPool.QueueUserWorkItem(delegate
			//	{
			//		task();
			//		counter.Dec();
			//	});
			//}
			//m_asyncTasks.Clear();
			// M3 同步版
			foreach (Action task in m_asyncTasks)
			{
				task();
				counter.Dec();
			}
			m_asyncTasks.Clear();
			return true;
		}
		return false;
	}

	private void LoadAllDBTable()
	{
		LoadDBTable(ref tblActivityButler);
		LoadDBTable(ref tblActivityFindResource);
		LoadDBTable(ref tblActivityIneed);
		LoadDBTable(ref tblActivityPrototype);
		LoadDBTable(ref tblActivityStartShow);
		LoadDBTable(ref tblBundleDir);
		LoadDBTable(ref tblDropItemModle);
		LoadDBTable(ref tblEveryweekMustdo);
		LoadDBTable(ref tblFunctionlock);
		LoadDBTable(ref tblItemUseDesign);
		LoadDBTable(ref tblJumpsource);
		LoadDBTable(ref tblJumpSourceItem);
		LoadDBTable(ref tblActivityAward);
		LoadDBTable(ref tblLivenessGift);
		LoadDBTable(ref tblItemTransmit);
		LoadDBTable(ref tblMapTransmit);
		LoadDBTable(ref tblMapSpecial);
		LoadDBTable(ref tblModleSound);
		LoadDBTable(ref tblNpcFunction);
		LoadDBTable(ref tblPlayerAttribute);
		LoadDBTable(ref tblPublicNoticeServer);
		LoadDBTable(ref tblPublicNoticePlayer);
		LoadDBTable(ref tblRandomname);
		LoadDBTable(ref tblSpellCast);
		LoadDBTable(ref tblShopPrototype);
		LoadDBTable(ref tblVipservice);
		LoadDBTable(ref tblVipservicecost);
		LoadDBTable(ref tblCharPrototype);
		LoadDBTable(ref tblConfigure);
		LoadDBTable(ref tblCreatureSpawn);
		LoadDBTable(ref tblCreatureObstacle);
		LoadDBTable(ref tblQuestDialogue);
		LoadDBTable(ref tblGameTime);
		LoadDBTable(ref tblGlobalValue);
		LoadDBTable(ref tblItemEquipPrototype);
		LoadDBTable(ref tblItemPrototype);
		LoadDBTable(ref tblLandmarkPoint);
		LoadDBTable(ref tblMapInfo);
		LoadDBTable(ref tblMapZone);
		LoadDBTable(ref tblPayShop);
		LoadDBTable(ref tblQuestPrototype);
		LoadDBTable(ref tblQuestQuestion);
		LoadDBTable(ref tblResourceModel);
		LoadDBTable(ref tblResourceSound);
		LoadDBTable(ref tblResourceTexture);
		LoadDBTable(ref tblSceneInfo);
		LoadDBTable(ref tblSObjPrototype);
		LoadDBTable(ref tblSpellInfo);
		LoadDBTable(ref tblSpellLevelEffectInfo);
		LoadDBTable(ref tblSpellLevelInfo);
		LoadDBTable(ref tblSpellMissileInfo);
		LoadDBTable(ref tblStaticObjectSpawn);
		LoadDBTable(ref tblStaticObjectObstacle);
		LoadDBTable(ref tblStringTextList);
		LoadDBTable(ref tblTeleportPoint);
		LoadDBTable(ref tblTutorialProto);
		LoadDBTable(ref tblTutorialTrigger);
		LoadDBTable(ref tblActivityAwardSpecial);
		LoadDBTable(ref tblItemEquipSuit);
		LoadDBTable(ref tblItemEquipSuitAttr);
		LoadDBTable(ref tblTableFormConfig);
		LoadDBTable(ref tblItemUseInfo);
		LoadDBTable(ref tblItemTooltipInfo);
		LoadDBTable(ref tblActivityConsume);
		LoadDBTable(ref tblMapSetting);
		LoadDBTable(ref tblItemEquipAttr);
		LoadDBTable(ref tblItemMountPrototype);
		LoadDBTable(ref tblBagUnlock);
		LoadDBTable(ref tblMountStrengthenup);
		LoadDBTable(ref tblMountChoiceStrengthenup);
		LoadDBTable(ref tblChoiceStrengthenupCost);
		LoadDBTable(ref tblMountInherit);
		LoadDBTable(ref tblJXCreateRole);
		LoadDBTable(ref tblBasicActions);
		LoadDBTable(ref tblPalyLevelinfo);
		LoadDBTable(ref tblPalyLifeneili);
		LoadDBTable(ref tblPalyGenrelevel);
		LoadDBTable(ref tblPalyGenreinfo);
		LoadDBTable(ref tblNpcShop);
		LoadDBTable(ref tblItemArmorPrototype);
		LoadDBTable(ref tblItemRingPrototype);
		LoadDBTable(ref tblSpellStudy);
		LoadDBTable(ref tblSpellName);
		LoadDBTable(ref tblItemColumnPrototype);
		LoadDBTable(ref tblEquipUpgrade);
		LoadDBTable(ref tblUpgradeStone);
		LoadDBTable(ref tblMapNpcshow);
		LoadDBTable(ref tblItemSjadePrototype);
		LoadDBTable(ref tblItemSjadeCompose);
		LoadDBTable(ref tblItemSpecialPrototype);
		LoadDBTable(ref tblMeltingUIIcon);
		LoadDBTable(ref tblMeltingLevelAttribute);
		LoadDBTable(ref tblMeltingConsume);
		LoadDBTable(ref tblMeltingUpgrade);
		LoadDBTable(ref tblCardUIIcon);
		LoadDBTable(ref tblCardLevelUp);
		LoadDBTable(ref tblCardLevelAttribute);
		LoadDBTable(ref tblCardCompoundProbability);
		LoadDBTable(ref tblItemRarebookPrototype);
		LoadDBTable(ref tblItemRarebookUpgrade);
		LoadDBTable(ref tblZhenwuAttribute);
		LoadDBTable(ref tblItemSecretPrototype);
		LoadDBTable(ref tblInteractiveAction);
		LoadDBTable(ref tblInteractiveDistance);
		LoadDBTable(ref tblNpcExchangeShop);
		LoadDBTable(ref tblExchangeMode);
		LoadDBTable(ref tblNpcExchangeShopName);
		LoadDBTable(ref tblGuildStudy);
		LoadDBTable(ref tblGuildForging);
		LoadDBTable(ref tblGuildLevel);
		LoadDBTable(ref tblShanhe);
		LoadDBTable(ref tblMeridianAtt);
		LoadDBTable(ref tblMeridianLevelUp);
		LoadDBTable(ref tblMeridianUI);
		LoadDBTable(ref tblItemTitlePrototype);
		LoadDBTable(ref tblRechargeShopGoods);
		LoadDBTable(ref tblRechargeShop);
		LoadDBTable(ref tblQuestLeft);
		LoadDBTable(ref tblGuatteat);
		LoadDBTable(ref tblEquipRecycle);
		LoadDBTable(ref tblEquipUpgradeRecycle);
		LoadDBTable(ref tblHorseEquipUpgradeRecycle);
		LoadDBTable(ref tblSoultitle);
		LoadDBTable(ref tblSoulatt);
		LoadDBTable(ref tblSoullv);
		LoadDBTable(ref tblTianyiAtt);
		LoadDBTable(ref tblTianyiLv);
		LoadDBTable(ref tblForceinfo);
		LoadDBTable(ref tblForcecart);
		LoadDBTable(ref tblPopFamily);
		LoadDBTable(ref tblPopLevel);
		LoadDBTable(ref tblPopData);
		LoadDBTable(ref tblCharSpellCover);
		LoadDBTable(ref tblSpellCastSub);
		LoadDBTable(ref tblLifeSkillIcon);
		LoadDBTable(ref tblRecipeFilter);
		LoadDBTable(ref tblLifeMakingSkill);
		LoadDBTable(ref tblLifeGatherSkill);
		LoadDBTable(ref tblXueShan);
		LoadDBTable(ref tblItemglyphsPrototype);
		LoadDBTable(ref tblItemglyphsUpgrade);
		LoadDBTable(ref tblItemglyphsQuality);
		LoadDBTable(ref tblGlyphsAtt);
		LoadDBTable(ref tblAutoskill);
		LoadDBTable(ref tblQuestShop);
		LoadDBTable(ref tblItemSuitPrototype);
		LoadDBTable(ref tblItemSuit);
		LoadDBTable(ref tblSwordAttribute);
		LoadDBTable(ref tblSpellCost);
		LoadDBTable(ref tblCombinedModel);
		LoadDBTable(ref tblDuplicateFlip);
		LoadDBTable(ref tblAchievementMainName);
		LoadDBTable(ref tblAchievementSubName);
		LoadDBTable(ref tblAchievementMain);
		LoadDBTable(ref tblAchievementConditions);
		LoadDBTable(ref tblRankDetail);
		LoadDBTable(ref tblRankAll);
		LoadDBTable(ref tblRankGroup);
		LoadDBTable(ref tblLevelRewards);
		LoadDBTable(ref tblActivityReminder);
		LoadDBTable(ref tblDailyReward);
		LoadDBTable(ref tblDailyActivation);
		LoadDBTable(ref tblDailyCalendar);
		LoadDBTable(ref tblOfficesShow);
		LoadDBTable(ref tblLingShi);
		LoadDBTable(ref tblLingShiCompose);
		LoadDBTable(ref tblLingShiAttribute);
		LoadDBTable(ref tblLingShiGenerate);
		LoadDBTable(ref tblLingShiComposeMatrix);
		LoadDBTable(ref tblHroseequipStrengthen);
		LoadDBTable(ref tblHroseequipAtt);
		LoadDBTable(ref tblHroseequipSuit);
		LoadDBTable(ref tblHroseequipFrom);
		LoadDBTable(ref tblHroseequipAttpool);
		LoadDBTable(ref tblHelpEquip);
		LoadDBTable(ref tblHelpGuide);
		LoadDBTable(ref tblZhanyinStrengthen);
		LoadDBTable(ref tblZhanyinAtt);
		LoadDBTable(ref tblZhanyinRefine);
		LoadDBTable(ref tblZhanyinSuittext);
		LoadDBTable(ref tblZhanyinAnalyse);
		LoadDBTable(ref tblZhanyinAttpool);
		LoadDBTable(ref tblZhanyinSuit);
		LoadDBTable(ref tblCanghaiAtt);
		LoadDBTable(ref tblCanghaiSuit);
		LoadDBTable(ref tblCanghaiSuithigh);
		LoadDBTable(ref tblCanghaiAnalyse);
		LoadDBTable(ref tblCanghaiRefine);
		LoadDBTable(ref tblCanghaiRefinemax);
		LoadDBTable(ref tblCanghaiAttpool);
		LoadDBTable(ref tblAbnormalState);
		LoadDBTable(ref tblMissileDisSfx);
		LoadDBTable(ref tblSkillLevelBuff);
		LoadDBTable(ref tblMinkAttribute);
		LoadDBTable(ref tblPrivilegeCard);
	}

	// M3 调试: 原为 AddAsyncTask 排队异步(ThreadPool 并行)执行，临时改同步执行以定位表加载问题；问题修复后恢复。
	private void LoadDBTable<T>(ref CTableCache<T> tblVal) where T : BinaryHelper.ISerializable, new()
	{
		tblVal = new CTableCache<T>();
		CTableCache<T> tblInst = tblVal;
		Action LoadDBTableData = delegate
		{
			if (!tblInst.LoadData(m_tblIdxs))
			{
				m_hasError = true;
			}
		};
		Action LoadDBTableTask = delegate
		{
			try
			{
				object obj = typeof(T).GetMethod("GetTableDriverType").Invoke(null, null);
				object obj2 = typeof(T).GetMethod("GetTableName").Invoke(null, null);
				MethodInfo method = typeof(T).GetMethod("GetTableKeyValue");
				tblInst.InitTableEnv((string)obj2, (TableDriverType)obj, (Func<T, ulong>)Delegate.CreateDelegate(typeof(Func<T, ulong>), method), () => new T());
				lock (m_tblSwitchs)
				{
					m_tblSwitchs.Add((string)obj2, delegate(string tableNameNew)
					{
						tblInst.SwitchTableSource(tableNameNew);
						AddAsyncTask(delegate
						{
							LoadDBTableData();
						});
					});
				}
				LoadDBTableData();
			}
			catch (System.Exception ex)
			{
				Debug.LogErrorFormat("[DBMgr] LoadDBTable<{0}> init error: {1}", new object[] { typeof(T).Name, ex });
			}
		};
		LoadDBTableTask();
		//AddAsyncTask(LoadDBTableTask);
	}

	private void SwitchAllDBTable(List<KeyValuePair<string, string>> tblNames)
	{
		int num = 0;
		int count = tblNames.Count;
		for (int i = 0; i < count; i++)
		{
			if (m_tblSwitchs.TryGetValue(tblNames[i].Key, out var value))
			{
				value(tblNames[i].Value);
				continue;
			}
			if (num != i)
			{
				tblNames[num] = tblNames[i];
			}
			num++;
		}
		if (num != count)
		{
			tblNames.RemoveRange(num, count - num);
		}
	}

	private void AddAsyncTask(Func<bool> task)
	{
		AddAsyncTask(delegate
		{
			if (!task())
			{
				m_hasError = true;
			}
		});
	}

	private void AddAsyncTask(Action task)
	{
		m_asyncTasks.Enqueue(task);
	}

	private void AddAsyncTasks(List<Action> tasks)
	{
		if (tasks == null)
		{
			return;
		}
		foreach (Action task in tasks)
		{
			m_asyncTasks.Enqueue(task);
		}
	}

	// M3 调试: 原为 ThreadPool 并行执行任务，临时改同步顺序执行，便于调试；恢复时取消注释。
	private void RunAllAsyncTasks()
	{
		//int activeCounter = m_asyncTasks.Count;
		//if (activeCounter <= 0)
		//{
		//	return;
		//}
		//ManualResetEvent eventWait = new ManualResetEvent(initialState: false);
		//foreach (Action task in m_asyncTasks)
		//{
		//	ThreadPool.QueueUserWorkItem(delegate
		//	{
		//		task();
		//		if (Interlocked.Decrement(ref activeCounter) == 0)
		//		{
		//			eventWait.Set();
		//		}
		//	});
		//}
		//eventWait.WaitOne();
		//m_asyncTasks.Clear();
		// M3 同步版
		while (m_asyncTasks.Count > 0)
		{
			Action task = m_asyncTasks.Dequeue();
			task();
		}
	}

	private void Submit(Action<bool, Dictionary<string, DBTableIndex>> cb, bool hasError, Dictionary<string, DBTableIndex> tblIdxs)
	{
		MainThreadTaskInbox.Instance.Submit(delegate
		{
			cb(hasError, tblIdxs);
		});
	}

	private void Submit(Action<bool, List<KeyValuePair<string, string>>> cb, bool hasError, List<KeyValuePair<string, string>> tblNames)
	{
		MainThreadTaskInbox.Instance.Submit(delegate
		{
			cb(hasError, tblNames);
		});
	}

	private void SubmitAllFinishTasks()
	{
		MainThreadTaskInbox.Instance.Submit(RunAllFinishTasks);
	}

	private Dictionary<string, DBTableIndex> ReadAllDBTableIndex(NetBuffer buffer)
	{
		Dictionary<string, DBTableIndex> dictionary = new Dictionary<string, DBTableIndex>();
		int num = 0;
		while (true)
		{
			DBTableIndex dBTableIndex = ReadDBTableIndex(buffer, num);
			if (dBTableIndex == null)
			{
				break;
			}
			dictionary[dBTableIndex.tblName] = dBTableIndex;
			num += dBTableIndex.dataLength;
		}
		foreach (KeyValuePair<string, DBTableIndex> item in dictionary)
		{
			item.Value.dataOffset += buffer.GetPosition();
		}
		return dictionary;
	}

	private DBTableIndex ReadDBTableIndex(NetBuffer buffer, int offset)
	{
		buffer.Read(out byte value);
		if (value != 0)
		{
			return new DBTableIndex
			{
				tblName = Encoding.UTF8.GetString(buffer.GetBuffer(), buffer.Skip(value), value),
				dataLength = (int)Utils.ReadFromBuffer7BitEncodedInt(buffer),
				dataOffset = offset,
				data = buffer.GetBuffer()
			};
		}
		return null;
	}

	public void FakeDBTable(DBTableIndex tblIdx, Action<string> f)
	{
		m_tblIdxs.Add(tblIdx.tblName, tblIdx);
		m_tblSwitchs.Add(tblIdx.tblName, delegate(string tblNameNew)
		{
			f(tblNameNew);
		});
	}
}
