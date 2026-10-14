using System;
using System.Collections.Generic;
using System.Linq;
using CodeShare;
using UnityEngine;

public class Hero : Player
{
	public enum E_TREASURE_STATE
	{
		E_TS_NONE,
		E_TS_IN_PROGRESS,
		E_TS_WILL_NEXT
	}

	public string password;

	public string username;

	public uint selectGUID;

	public string killerName;

	private bool m_isNewpalyer;

	private bool m_isLoading;

	public List<SpellData> m_skillbyflagsList;

	private XGameSession m_GameSession;

	private bool m_isFollowLeader;

	private bool m_isFollowTeamMember;

	public bool IsBeFollowedActive;

	private int spellPage = 1;

	private Dictionary<ObjGUID, long> m_lastPVPTime = new Dictionary<ObjGUID, long>();

	private uint nNewDayCheckTime;

	private float m_fUpdateTimeZoneTime;

	private bool m_UpdateTimeZoneInit;

	private List<uint> actList = new List<uint>();

	public List<int> m_RealEquipedCastSpells = new List<int>();

	public bool isStealthLogin;

	public Social m_social = new Social();

	public VipManager m_VipManager = new VipManager();

	public Guild m_guild = new Guild();

	private ItemStorage m_ItemStorage;

	private QuestStorage m_QuestStorage;

	private uint m_nTreasureMapState;

	public float m_treasureDelay;

	public static Hero Instance { get; } = new Hero();

	public HeroController Controller { get; set; }

	public bool IsNewPlayer
	{
		get
		{
			return m_isNewpalyer;
		}
		set
		{
			m_isNewpalyer = value;
		}
	}

	public bool IsLoading
	{
		get
		{
			return m_isLoading;
		}
		set
		{
			m_isLoading = value;
		}
	}

	public XGameSession GameServerSession
	{
		get
		{
			return m_GameSession;
		}
		set
		{
			m_GameSession = value;
			m_GameSession.MyHero = this;
		}
	}

	public bool IsFollowLeader
	{
		get
		{
			if (!TeamMgr.Instance.IsHeroTeamLeader())
			{
				return m_isFollowLeader;
			}
			return false;
		}
		set
		{
			if (m_isFollowLeader != value)
			{
				m_isFollowLeader = value;
			}
		}
	}

	public bool IsFollowTeamMember
	{
		get
		{
			if (TeamMgr.Instance.HaveTeam())
			{
				return m_isFollowTeamMember;
			}
			return false;
		}
		set
		{
			m_isFollowTeamMember = value;
		}
	}

	public int SpellPage
	{
		get
		{
			return spellPage;
		}
		set
		{
			if (value <= 3 && value > 0)
			{
				spellPage = value;
			}
			else if (value > 3)
			{
				spellPage = 1;
			}
			else
			{
				spellPage = 3;
			}
		}
	}

	public bool BankLocked
	{
		get
		{
			if (HasFlag(22u, 128u))
			{
				return HasLockedPwd;
			}
			return false;
		}
	}

	public bool HasLockedPwd => HasFlag(22u, 64u);

	public TutorialPrototype m_TutorialPrototype { get; set; }

	public uint CareerChangeSpell { get; set; }

	public uint TreasureState
	{
		get
		{
			return m_nTreasureMapState;
		}
		set
		{
			m_nTreasureMapState = value;
		}
	}

	public Hero()
		: base(ObjectDef.OBJECT_TYPE.TYPE_HERO)
	{
		m_ItemStorage = new ItemStorage(this);
		m_QuestStorage = new QuestStorage(this);
		m_RealEquipedCastSpells.Clear();
		username = GameSetting.Instance.m_userName_save;
		password = GameSetting.Instance.m_password_save;
		selectGUID = GameSetting.Instance.m_SelectChar_save;
	}

	public override void Update(float updateTime)
	{
		UpdateTimeZone();
		UpdateNewDayCheck();
		UpdateInputTimeInfo();
		base.Update(updateTime);
	}

	public void OnLoadPacketFinished()
	{
		if (Controller.IsFirstEnterPlayer)
		{
			Controller.FristEnterSitstateClean();
			GameSession.Instance.SendReqMailCountAll();
		}
		GameSession.Instance.SendGetAllSpellInfo();
		TeamMgr.Instance.m_heroTeam?.PullAllMemberStatus();
		m_social.RefreshAllList();
		FormManager.Instance.HideLoadingForm();
		MPEventManager.Instance.AddNewEvent(MPETypes.HeroLoadPckFinished);
		MPEventManager.Instance.AddNewEvent(MPETypes.ClickShowSkillRoulette);
		ItemSpecialTooltip.Instance.OnLoadPacketFinished();
	}

	public bool CanAttack(Locatable pTarget)
	{
		if (IsOutOfControl())
		{
			return false;
		}
		if (!IsHostile(pTarget))
		{
			return false;
		}
		return true;
	}

	public bool IsHostile(Locatable pTarget)
	{
		if (pTarget == this || pTarget == null)
		{
			return false;
		}
		if (GameState.Instance.GetDuelTargetGuid() == pTarget.Guid)
		{
			return true;
		}
		if (!pTarget.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT))
		{
			return false;
		}
		return IsHostile(pTarget as Unit);
	}

	public bool IsFriend(Locatable pTarget)
	{
		if (pTarget == this || pTarget == null)
		{
			return false;
		}
		if (!pTarget.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_UNIT))
		{
			return false;
		}
		if (!IsHostile4Peace(pTarget as Unit))
		{
			return false;
		}
		if (IsHostile(pTarget as Unit))
		{
			return false;
		}
		return true;
	}

	public bool IsHostile(Unit pTarget)
	{
		if (pTarget == this || pTarget == null)
		{
			return false;
		}
		if (!IsHostile4Peace(pTarget))
		{
			return false;
		}
		if (IsHostile4Race(pTarget))
		{
			return true;
		}
		if (IsHostile4Duel(pTarget))
		{
			return true;
		}
		if (IsHostile4Summon(pTarget))
		{
			return false;
		}
		if ((HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_ZONE_SAFE) || pTarget.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_ZONE_SAFE)) && IsEffective4SafeZone(pTarget))
		{
			return false;
		}
		if (HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_PVP) && pTarget.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_PVP) && IsHostile4PVP(pTarget))
		{
			return true;
		}
		if (GetPKMode() != ObjectDef.PK_MODE.PK_MODE_NONE && pTarget.GetPKMode() != ObjectDef.PK_MODE.PK_MODE_NONE && IsHostile4PK(pTarget))
		{
			return true;
		}
		if (GetTeamSide() != ArenaTeamSide.teamInvalid && pTarget.GetTeamSide() != ArenaTeamSide.teamInvalid)
		{
			if (GetTeamSide() != pTarget.GetTeamSide())
			{
				return MapState.Instance.IsFightingStage();
			}
			return false;
		}
		if (GameState.Instance.MapInfo.flags.isCampHostileMap && GetCampType() != CharCampType.None && pTarget.GetCampType() != CharCampType.None && GetCampType() != pTarget.GetCampType())
		{
			return true;
		}
		if (GetBattleGroup() != 0 && pTarget.GetBattleGroup() != 0 && GetBattleGroup() != pTarget.GetBattleGroup())
		{
			return true;
		}
		return false;
	}

	private bool IsHostile4Peace(Unit pTarget)
	{
		if (pTarget.HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_CANT_JOIN_COMBAT))
		{
			return false;
		}
		if (HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_CANT_JOIN_COMBAT))
		{
			return false;
		}
		if (pTarget.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_PEACE))
		{
			return false;
		}
		if (HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_PEACE))
		{
			return false;
		}
		if (IsType(ObjectDef.OBJECT_TYPE.TYPE_PLAYER) && pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
		{
			if (pTarget.HasFlag(22u, 8192u))
			{
				return false;
			}
			if (HasFlag(22u, 8192u))
			{
				return false;
			}
		}
		return true;
	}

	private bool IsHostile4Race(Unit pTarget)
	{
		if (pTarget.GetRaceType() == CharRaceType.HostileForces)
		{
			return true;
		}
		return false;
	}

	private bool IsHostile4Duel(Unit pTarget)
	{
		if (ObjectDef.IS_KIND_OF(GetObjectType(), ObjectDef.OBJECT_TYPE.TYPE_PLAYER) && ObjectDef.IS_KIND_OF(pTarget.GetObjectType(), ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
		{
			return HasFlag(22u, 8u);
		}
		return false;
	}

	private bool IsHostile4PVP(Unit pTarget)
	{
		if ((HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_TEAM_PVP) || pTarget.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_TEAM_PVP)) && IsTreatAsTeamMember(pTarget))
		{
			return false;
		}
		if ((HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_GUILD_PVP) || pTarget.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_GUILD_PVP)) && IsTreatAsGuildMember(pTarget))
		{
			return false;
		}
		return true;
	}

	private bool IsHostile4PK(Unit pTarget)
	{
		if (IsTreatAsTeamMember(pTarget))
		{
			return false;
		}
		if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
		{
			if (HasFlag(22u, 16384u))
			{
				return false;
			}
			if (pTarget.HasFlag(22u, 16384u))
			{
				return true;
			}
		}
		if (HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_PK_SAFE) || pTarget.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_PK_SAFE))
		{
			return false;
		}
		ObjectDef.PK_MODE pKMode = GetPKMode();
		switch (pKMode)
		{
		case ObjectDef.PK_MODE.PK_MODE_PEACE:
			return false;
		case ObjectDef.PK_MODE.PK_MODE_ANYONE:
			return true;
		default:
		{
			ObjectDef.PK_MODE pKMode2 = pTarget.GetPKMode();
			if (pKMode2 == ObjectDef.PK_MODE.PK_MODE_ANYONE)
			{
				return true;
			}
			if (pKMode >= ObjectDef.PK_MODE.PK_MODE_GROUP_BEGIN && pKMode <= ObjectDef.PK_MODE.PK_MODE_GROUP_END && pKMode2 >= ObjectDef.PK_MODE.PK_MODE_GROUP_BEGIN && pKMode2 <= ObjectDef.PK_MODE.PK_MODE_GROUP_END)
			{
				return pKMode != pKMode2;
			}
			return false;
		}
		}
	}

	private bool IsHostile4Summon(Unit pTarget)
	{
		if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_SUMMON))
		{
			if (pTarget.m_masterGuid == base.Guid)
			{
				return true;
			}
			if (IsTreatAsTeamXMember(GetTeamGuid(), (ulong)pTarget.GetS64Value(21u)))
			{
				return true;
			}
		}
		return false;
	}

	private bool IsEffective4SafeZone(Unit pTarget)
	{
		if (pTarget.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
		{
			return true;
		}
		if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_CREATURE) && ((Creature)pTarget).IsFollowMasterHostile())
		{
			return ObjectDef.IS_KIND_OF(pTarget.m_masterGuid.TID, 11u);
		}
		if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_SUMMON))
		{
			return ObjectDef.IS_KIND_OF(pTarget.m_masterGuid.TID, 11u);
		}
		return false;
	}

	private bool IsTreatAsTeamMember(Unit pTarget)
	{
		if (IsInTeam())
		{
			if (pTarget.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
			{
				return IsTeamMember(pTarget as Player);
			}
			if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_CREATURE) && ((Creature)pTarget).IsFollowMasterHostile())
			{
				return GetTeamGuid() == (ulong)pTarget.GetS64Value(21u);
			}
			if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_SUMMON))
			{
				return GetTeamGuid() == (ulong)pTarget.GetS64Value(21u);
			}
		}
		return false;
	}

	private bool IsTreatAsGuildMember(Unit pTarget)
	{
		if (IsInGuild())
		{
			if (pTarget.IsKindOf(ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
			{
				return IsGuildMember(pTarget as Player);
			}
			if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_CREATURE) && ((Creature)pTarget).IsFollowMasterHostile())
			{
				return GetGuildGuid() == (ulong)pTarget.GetS64Value(22u);
			}
			if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_SUMMON))
			{
				return GetGuildGuid() == (ulong)pTarget.GetS64Value(22u);
			}
		}
		return false;
	}

	private bool IsTreatAsTeamXMember(ulong teamGuid1, ulong teamGuid2)
	{
		if (teamGuid1 != 0L)
		{
			return teamGuid1 == teamGuid2;
		}
		return false;
	}

	public bool IsInTeam()
	{
		return TeamMgr.Instance.HaveTeam();
	}

	public bool IsTeamMember(Locatable pTarget)
	{
		if (pTarget.IsType(ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
		{
			return IsTeamMember(pTarget as Player);
		}
		return false;
	}

	public bool IsTeamMember(Player pTargetPlayer)
	{
		return TeamMgr.Instance.IsHeroTeamMember(ObjGUID.GetGuid4Gs(pTargetPlayer.Guid));
	}

	public ulong GetTeamGuid()
	{
		if (TeamMgr.Instance.m_heroTeam == null)
		{
			return 0uL;
		}
		return ((ulong)base.Guid.SID << 32) + TeamMgr.Instance.m_heroTeam.m_teamID;
	}

	public bool IsGuildMember(Player pTargetPlayer)
	{
		if (m_guild.m_id != 0)
		{
			return m_guild.HasMember(pTargetPlayer.Guid.UID);
		}
		return false;
	}

	private bool IsInPVPHatredStatus(ObjGUID playerGuid)
	{
		if (m_lastPVPTime.TryGetValue(playerGuid, out var value))
		{
			return value + 60 > AppTime.Instance.RealServerTime;
		}
		return false;
	}

	public void AddPVPHatredPlayer(ObjGUID playerGuid)
	{
		m_lastPVPTime[playerGuid] = AppTime.Instance.RealServerTime;
	}

	public override float GetMoveSpeed()
	{
		return MoveProver.Instance.MoveSpeedReal;
	}

	public override float GetMoveDeltaTime()
	{
		return Math.Min(base.GetMoveDeltaTime(), 0.125f);
	}

	public override bool HasMoveOwnership4Frame()
	{
		return MoveProver.Instance.GrapMoveOwnership4Frame();
	}

	public override bool CanSyncPosition2Server()
	{
		if (!GetAnimMoveComponent().IsNetAniming() && !GetSmoothMoveComponent().IsStopMove4NetMode())
		{
			return m_attachGuid == ObjGUID.ObjGUID_NULL;
		}
		return false;
	}

	private void UpdateNewDayCheck()
	{
		uint num = (uint)AppTime.Instance.RealServerTime;
		if (num != nNewDayCheckTime)
		{
			nNewDayCheckTime = num;
		}
	}

	public void actConfMgr(uint id = 0u)
	{
		if (id != 0)
		{
			if (actList.Contains(id))
			{
				actList.Remove(id);
			}
			return;
		}
		actList.Clear();
		foreach (KeyValuePair<ulong, activity_prototype> item in DBMgr.Instance.tblActivityPrototype.GetHashTable())
		{
			if (2 == item.Value.type)
			{
				actList.Add((uint)item.Key);
			}
		}
	}

	private void UpdateTimeZone()
	{
		if ((m_fUpdateTimeZoneTime -= AppGame.Instance.RealDeltaTime()) > 0f)
		{
			return;
		}
		m_fUpdateTimeZoneTime = 1f;
		if (GameState.Instance.MapInfo == null || Controller == null || GameState.Instance.MapInfo.type != 1)
		{
			return;
		}
		bool flag = false;
		try
		{
			foreach (activityReminder item in DBMgr.Instance.tblActivityReminder.GetHashTable().Values.ToList())
			{
				uint num = (uint)AppTime.Instance.RealServerTime;
				DateTime dateTime = DataManager.UnixTimeToDateTime(num);
				if (item == null)
				{
					continue;
				}
				_ = dateTime.Hour;
				_ = dateTime.Minute;
				int dayOfWeek = (int)dateTime.DayOfWeek;
				bool flag2 = true;
				if ((item.week != null && !item.week.Contains((byte)dayOfWeek) && (item.week.Count != 1 || item.week[0] != 0)) || !flag2)
				{
					continue;
				}
				string[] array = item.star.Split(':');
				int hour = int.Parse(array[0]);
				int minute = int.Parse(array[1]);
				string[] array2 = item.end.Split(':');
				int hour2 = int.Parse(array2[0]);
				int minute2 = int.Parse(array2[1]);
				uint num2 = DataManager.DateTimeToUnixTime(new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, hour, minute, 0));
				uint num3 = DataManager.DateTimeToUnixTime(new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, hour2, minute2, 0));
				if (num >= num2 && num < num3)
				{
					if (!MainWindow.Instance.ActivityTime.isActive)
					{
						MainWindow.Instance.ActivityTime.Open();
						DungeonInfoItemData.AddDungeonInfo(num3, item.reminder);
					}
					break;
				}
			}
		}
		catch (Exception)
		{
		}
		if (flag || !m_UpdateTimeZoneInit)
		{
			m_UpdateTimeZoneInit = true;
		}
	}

	private void ClearTimeZonePrompt()
	{
		m_UpdateTimeZoneInit = false;
	}

	private void UpdateInputTimeInfo()
	{
		if (!(Controller == null))
		{
			float num = Time.realtimeSinceStartup - Controller.m_TouchInput.LastTouchTime;
			if (GameState.Instance.MAPID == DataManager.GetGlobalValueKey(global_value_Id.GuildWarMap) && HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_ZONE_SAFE) && !(num <= (float)DataManager.GetGlobalValueValue(global_value_Id.GuildWarTouchTime)) && AppTime.Instance.RealServerDayTime + DataManager.GetGlobalValueValue(global_value_Id.GuildWarFightTime) + DataManager.GetGlobalValueValue(global_value_Id.GuildWarTouchTime) <= AppTime.Instance.RealServerTime)
			{
				ChatInfoManager.Instance.AddServerChatMessage(TextMgr.GetText4UI(Text4UI.GuildWar_NoOpeartionHint));
				GameSession.Instance.SendNoOperationQuit();
			}
		}
	}

	public void OnNewInstance()
	{
		CleanMoveStatus();
		CleanAllSpellBuffs();
		ClearAllSpellModifierInfos();
		if (Controller != null)
		{
			Controller.ClearSpellCastStopeds();
			Controller.m_MovementComponent.ClearStatus();
			Controller.m_TouchInput.RefreshLastTouchTime();
		}
	}

	public void Clear(bool isReconnection = false)
	{
		base.Guid = ObjGUID.ObjGUID_NULL;
		m_guild.InitForGuildId(0u);
		killerName = "";
		if (GameServerSession != null)
		{
			GameServerSession.m_ChatSocialHandler.m_NewMsgGuid.Clear();
		}
		Reset();
		m_TutorialPrototype = null;
		IsFollowLeader = false;
		PromptBoxMgr.Instance.ClearAll();
		AppGame.Instance.IsAutoControl = false;
		SetS64Value(3u, 0L);
		SetS64Value(4u, 0L);
		ClearTimeZonePrompt();
		m_VipManager.Clear();
		nNewDayCheckTime = 0u;
		TeamMgr.Instance.ClearData();
	}

	public override void Reset()
	{
		base.Reset();
	}

	public override void ReadFromCreatePacket(NetPacket recvPacket)
	{
		base.ReadFromCreatePacket(recvPacket);
		m_ItemStorage.LoadFromCreatePacket(recvPacket);
		m_QuestStorage.LoadFromCreatePacket(recvPacket);
		GameState.Instance.LoadAllUnlockFunctions(recvPacket);
		ReadFromCreateSpellBuffInfosPacket(recvPacket);
		ReadFromCreateSpellCooldownInfosPacket(recvPacket);
		ReadFromCreateSpellModifierInfosPacket(recvPacket);
		ReadFromAllReplaceSpells(recvPacket);
		recvPacket.Read(out isStealthLogin);
	}

	public void SendGetFirstEnterPack()
	{
		GameSession.Instance.SendGetVIPStoreStatusTequan();
		GameSession.Instance.SendOperatingGetList(-1);
		m_guild.InitForGuildId(m_guildId);
		m_social.RefreshFriendApplyList();
	}

	public void CheckPkMode()
	{
		int s32Value = Instance.GetS32Value(17u);
		if (s32Value == -1)
		{
			s32Value = 0;
			Instance.SetS32Value(17u, s32Value);
		}
	}

	public int GetLevel()
	{
		if (Controller == null || Controller.GetLocatable<Unit>() == null)
		{
			return 1;
		}
		return Controller.GetLocatable<Unit>().Level;
	}

	public void SetHeroController(HeroController heroController)
	{
		Controller = heroController;
		Controller.MyHero = this;
	}

	public bool IsNeedAutoWayCheck()
	{
		_ = AutoAction.Instance.MoveToAction;
		return false;
	}

	public void CleanAutoWayInfo()
	{
		AutoAction.Instance.ClearMoveToAction();
	}

	public void JudgeRideMount()
	{
		if (AutoAction.Instance.MoveToAction.MoveType != MoveToAction.MoveToType.MOVE_TO_NONE && GameState.Instance.MapInfo == null)
		{
			Controller.IsInCombat();
		}
	}

	public void GoToQuester(uint questId, bool bUseSpell = false)
	{
		if (Controller.IsDead())
		{
			Debug.Log((object)"GotoQuestFail:Player Dead or Flaying");
			return;
		}
		if (m_interactiveData.m_isInteracting)
		{
			ChatInfoManager.Instance.AddServerChatMessage(TextMgr.GetText4UI(Text4UI.Interactive_Cantdo));
			return;
		}
		if (DBMgr.Instance.tblQuestPrototype.GetEntry(questId) == null)
		{
			Debug.Log((object)"GotoQuestFail:QuestID not found");
			return;
		}
		Controller.BreakQuestAutoAction();
		AutoPath.Instance.RunMoveToQuest(m_QuestStorage.GetQuestLogAsFarAsPossible(questId));
	}

	public ItemStorage GetItemStorage()
	{
		return m_ItemStorage;
	}

	public QuestStorage GetQuestStorage()
	{
		return m_QuestStorage;
	}

	public bool IsIn3DCameraMap()
	{
		return true;
	}

	public int GetRealCastSpellBySlot(int id)
	{
		if (m_RealEquipedCastSpells.Count > id)
		{
			return m_RealEquipedCastSpells[id];
		}
		return 0;
	}

	public uint GetInGuideArea(IEnumerable<uint> lmIDs, float range = -1f)
	{
		foreach (uint lmID in lmIDs)
		{
			if (IsInGuideArea(lmID, range))
			{
				return lmID;
			}
		}
		return 0u;
	}

	public bool IsInGuideArea(uint lmID, float range = -1f)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		LandmarkPoint entry = DBMgr.Instance.tblLandmarkPoint.GetEntry(lmID);
		if (entry == null)
		{
			return false;
		}
		if (GameState.Instance.MAPID != entry.map_id)
		{
			return false;
		}
		if (GameState.Instance.TID != entry.map_type)
		{
			return false;
		}
		if (range == -1f)
		{
			range = 1.5f;
		}
		Vector3 val = Controller.PositionReal - new Vector3(entry.x, entry.y, entry.z);
		if (((Vector3)(ref val)).sqrMagnitude > range * range)
		{
			return false;
		}
		return true;
	}

	public uint GetInZoneArea(IEnumerable<uint> zoneIDs)
	{
		foreach (uint zoneID in zoneIDs)
		{
			if (IsInZoneArea(zoneID))
			{
				return zoneID;
			}
		}
		return 0u;
	}

	public bool IsInZoneArea(uint zoneID)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		MapZone entry = DBMgr.Instance.tblMapZone.GetEntry(zoneID);
		if (entry == null)
		{
			return false;
		}
		if (GameState.Instance.MAPID != entry.map_id)
		{
			return false;
		}
		if (GameState.Instance.TID != entry.map_type)
		{
			return false;
		}
		Vector3 positionReal = Controller.PositionReal;
		if (!MathUtils.IsInPolygon(entry.poly_verts, new Vector2(positionReal.x, positionReal.z)))
		{
			return false;
		}
		return true;
	}

	public bool CanCastSpell4HP(SpellPrototype pSpellProto, uint spellLevel)
	{
		SpellModifierInfo spellModifierInfo = GetSpellModifierInfo(pSpellProto.siInfo.spellID);
		SpellLevelInfo sliInfo = SpellDef.GetSpellLevelPrototype(pSpellProto, spellLevel).sliInfo;
		float num = (float)sliInfo.spellCostHP + (float)base.MaxHP * sliInfo.spellCostHPPct;
		return base.HP >= (long)Mathf.Ceil(Mathf.Max(0f, (float)spellModifierInfo.castCostHP + num * (1f + spellModifierInfo.castCostHPPct)));
	}

	public bool CanCastSpell4MP(SpellPrototype pSpellProto, uint spellLevel)
	{
		SpellModifierInfo spellModifierInfo = GetSpellModifierInfo(pSpellProto.siInfo.spellID);
		SpellLevelInfo sliInfo = SpellDef.GetSpellLevelPrototype(pSpellProto, spellLevel).sliInfo;
		float num = (float)sliInfo.spellCostMP + (float)base.MaxMP * sliInfo.spellCostMPPct;
		return base.MP >= (long)Mathf.Ceil(Mathf.Max(0f, (float)spellModifierInfo.castCostMP + num * (1f + spellModifierInfo.castCostMPPct)));
	}
}
