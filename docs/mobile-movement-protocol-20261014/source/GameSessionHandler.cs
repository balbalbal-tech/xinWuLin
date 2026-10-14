using System;
using System.Collections.Generic;
using System.Text;
using CodeShare;
using UnityEngine;
using UnityEngine.AI;

public class GameSessionHandler
{
	private delegate SessionHandleStatus HandleFunc(NetPacket pck);

	private delegate SessionHandleStatus RPCHandleFunc(NetPacket pck, RPCReqMetaInfo info);

	private readonly HandleFunc[] handlers_ = new HandleFunc[708];

	private readonly RPCHandleFunc[] rpc_handlers_ = new RPCHandleFunc[708];

	public static GameSessionHandler Instance { get; } = new GameSessionHandler();

	private SessionHandleStatus HandleStallPushLeaveMsg(NetPacket pck)
	{
		StallMgr.Instance.SendGetAllStallLeaveMsg();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildCreateResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out ObjGUID _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildRenameResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildInvite(NetPacket pck)
	{
		pck.Read(out uint GangId);
		pck.Read(out string value);
		pck.Read(out uint _);
		pck.Read(out string value3);
		string des = TextMgr.Format(Text4UI.GangFreight_Invitation, value3, value);
		MessageManager.Instance.PopMsgBox(des, TextMgr.GetText4UI(Text4UI.Common_Agree), delegate
		{
			GameSession.Instance.SendGuildInviteResp(GangId, isAgree: true);
		}, TextMgr.GetText4UI(Text4UI.Common_Disagree), delegate
		{
			GameSession.Instance.SendGuildInviteResp(GangId, isAgree: false);
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildInviteResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out string value2);
		pck.Read(out bool value3);
		string text = TextMgr.Format(Text4UI.GangFreight_InvitationEND, value2, value3 ? TextMgr.GetText4UI(Text4UI.Common_Agree) : TextMgr.GetText4UI(Text4UI.Common_Disagree));
		PromptBoxMgr.Instance.PopBubbleMessage(text);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildApply(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out string _);
		pck.Read(out uint _);
		pck.Read(out uint _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildApplyResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out string value2);
		pck.Read(out uint _);
		pck.Read(out string _);
		pck.Read(out bool value5);
		if (value5)
		{
			string text = TextMgr.Format(Text4UI.GuildForm_GuildApplyResp, value2);
			ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tGuild, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), text);
			PromptBoxMgr.Instance.PopBubbleMessage(text);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildLeaveResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out string value2);
		ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tGuild, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), TextMgr.Format(Text4UI.GuildForm_GuildLeaveHint, value2));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildKickResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out string value2);
		pck.Read(out uint _);
		pck.Read(out string value4);
		ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tGuild, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), TextMgr.Format(Text4UI.GuildForm_GuildKickHint, value4, value2));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildRiseResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out string value2);
		pck.Read(out uint value3);
		pck.Read(out string _);
		pck.Read(out byte value5);
		GuildMemberInfo memberInfo = Hero.Instance.m_guild.GetMemberInfo(value3);
		if (memberInfo != null)
		{
			memberInfo.m_title = (GUILD_TITLE)value5;
			MPEventManager.Instance.AddNewEvent(MPETypes.GuildMemberInfoRefrsh);
		}
		ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tGuild, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), TextMgr.Format(Text4UI.GuildForm_GuildRiseResp, value2, memberInfo.GetTitleName()));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildTransferResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out string _);
		pck.Read(out uint _);
		pck.Read(out string value4);
		ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tGuild, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), TextMgr.Format(Text4UI.GuildForm_GuildTransHint, value4));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildDisbandResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildChangeNoticeResp(NetPacket pck)
	{
		Hero.Instance.m_guild.RefreshBaseGuildInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildChangeSloganResp(NetPacket pck)
	{
		Hero.Instance.m_guild.RefreshBaseGuildInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildChangeAutoJoinResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildApplyCancelResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildGetListResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildGetInfoResp(NetPacket pck)
	{
		Hero.Instance.m_guild.LoadGuildInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildGetMemberResp(NetPacket pck)
	{
		Hero.Instance.m_guild.LoadGuildMember(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildGetOneMemberResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildChangeNicknameResp(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out string value2);
		pck.Read(out uint value3);
		if (value3 != 0)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		pck.Read(out uint _);
		pck.Read(out string value5);
		GuildMemberInfo memberInfo = Hero.Instance.m_guild.GetMemberInfo(value);
		if (memberInfo == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		memberInfo.m_nickName = value5;
		ObjGUID objGUID = ObjGUID.MakeGuid(Hero.Instance.Guid.SID, Hero.Instance.Guid.TID, value);
		Player locatable = AppGame.Instance.GetLocatable<Player>(objGUID);
		if (locatable != null)
		{
			locatable.m_guildNickName = value5;
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.GuildMemberInfoRefrsh);
		MPEventManager.Instance.AddNewEvent(MPETypes.GuildMemberNickNameChanged, objGUID);
		ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tGuild, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), StringBuilderManager.Format(TextMgr.GetText4UI(Text4UI.GuildForm_GuildChangeNickname), value2, value5));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildMemberChanged(NetPacket pck)
	{
		Hero.Instance.m_guild.RefreshGuildMemberInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildChangeAythorityResp(NetPacket pck)
	{
		Hero.Instance.m_guild.RefreshBaseGuildInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildAutoJoin(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildSyncPlayerInfo(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		pck.Read(out sbyte value2);
		pck.Read(out string value3);
		pck.Read(out uint _);
		pck.Read(out string value5);
		Player locatable = AppGame.Instance.GetLocatable<Player>(arg);
		bool flag = false;
		if (Hero.Instance.m_guildId != 0)
		{
			if (locatable.m_guildId == Hero.Instance.m_guildId)
			{
				flag = true;
			}
			else if (value == Hero.Instance.m_guildId)
			{
				flag = true;
			}
		}
		if (locatable != null)
		{
			locatable.m_guildId = value;
			locatable.m_guildTitle = value2;
			locatable.m_guildName = value3;
			locatable.m_guildNickName = value5;
		}
		if (ObjGUID.GetGuid4Gs(arg) == ObjGUID.GetGuid4Gs(Hero.Instance.Guid))
		{
			Hero.Instance.m_guild.InitForGuildId(value);
		}
		else if (flag)
		{
			Hero.Instance.m_guild.RefreshGuildMemberInfo();
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.PlayerGuildChanged, arg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRankGetGuildListResp(NetPacket pck)
	{
		pck.Read(out byte _);
		pck.Read(out uint _);
		pck.Read(out uint _);
		pck.Read(out bool _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildStudySkillResp(NetPacket pck)
	{
		Hero.Instance.m_guild.RefreshBaseGuildInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildWarAgreeResp(NetPacket pck)
	{
		Hero.Instance.m_guild.RefreshBaseGuildInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleZiGunagGeApply(NetPacket pck)
	{
		pck.Read(out string value);
		pck.Read(out uint value2);
		pck.Read(out ObjGUID arg);
		NeiTangJoinForm.AddJoinApply(value, value2, arg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleZiGunagGeStageStartPlay(NetPacket pck)
	{
		pck.Read(out byte _);
		pck.Read(out uint _);
		pck.Read(out long value3);
		DungeonInfoItemData.m_startTime = value3;
		MPEventManager.Instance.AddNewEvent(MPETypes.DungeonInfoClear);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildSkillUpResp(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		PromptBoxMgr.Instance.PopBubbleMessage(TextMgr.Format(Text4UI.GuildForm_DuanTiSuccess, TextMgr.GetGuildForgeName(value), value2));
		MPEventManager.Instance.AddNewEvent(MPETypes.Guild_SelfSkillLevelChanged);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildWarApplyResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out uint _);
		Hero.Instance.m_guild.RefreshBaseGuildInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGuildWarRefuseResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out uint _);
		Hero.Instance.m_guild.RefreshBaseGuildInfo();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleHello(NetPacket pck)
	{
		pck.Read(out int value);
		if (value != 0)
		{
			MessageManager.Instance.PopMsgBoxWithConfirm(Text4UI.NotSupportProtocolVersion, delegate
			{
				UnityEditorApplication.Quit();
			});
			GameSession.Instance.ShutdownSession(KConnection.CloseConnectionBy.InternetError);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePong(NetPacket pck)
	{
		pck.Read(out long value);
		AppTime.Instance.RealServerTime = value;
		GameSession.Instance.RefreshLatencyTime();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncTime(NetPacket pck)
	{
		pck.Read(out int value);
		AppTime.Instance.SetOffsetServerTZ(value);
		pck.Read(out long value2);
		AppTime.Instance.SetStartServerTime(value2);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncMoveTime(NetPacket pck)
	{
		pck.Read(out ulong value);
		MoveProver.Instance.SetServerSysTime(value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetChannelType(NetPacket pck)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out int value);
		if (value < 0)
		{
			string descStr = TextMgr.Format(Text4UI.ChannelType_name, TextMgr.GetChannelName(AppStart.Instance.channelType));
			MessageManager.Instance.PopMsgBoxWithConfirm(descStr);
		}
		else
		{
			AppPrefs.Instance.SetInt("ChannelType", value);
			AppPrefs.Instance.RemoveValue("hotfix?");
			string descStr2 = TextMgr.Format(Text4UI.ChannelType_change, TextMgr.GetChannelName((ChannelType)value));
			MessageManager.Instance.PopMsgBoxWithConfirm(descStr2, delegate
			{
				Application.Quit();
			});
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetLangType(NetPacket pck)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out int value);
		AppStart.Instance.langType = (MULTILANG)value;
		AppPrefs.Instance.SetInt("LangType", value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransError(NetPacket pck)
	{
		pck.Read(out int value);
		pck.Read(out string value2);
		GameSession.Instance.ShowErrorCode(value, null);
		Debug.LogWarning((object)StringBuilderManager.Format("Trans error, {0}.", value2));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleError(NetPacket pck)
	{
		pck.Read(out int value);
		GameSession.Instance.ShowErrorCode(value, pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleKick(NetPacket pck)
	{
		UnityHelper.LogInPackage("GameHandler_HandleKick");
		GameSession.Instance.ShutdownSession();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSwitchDbTable(NetPacket pck)
	{
		SwitchDBTable.Instance.LoadAllTable(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetDbfileMode(NetPacket pck)
	{
		uint gsID = AppState.Instance.GsID;
		SwitchDBFile.Instance.LoadAllTable(gsID);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRpcInvokeResp(NetPacket pck)
	{
		RPCRespMetaInfo info = RPCUtils.ReadRPCRespMetaInfo(pck);
		GameSession.Instance.OnRPCReply(pck, info);
		return SessionHandleStatus.SessionHandleCapture;
	}

	private SessionHandleStatus HandleMmorpgLoginResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out int value2);
		pck.Read(out string value3);
		pck.Read(out byte[] value4);
		ReconnectManager.Instance.OnLogin(value4);
		switch (value2)
		{
		case 0:
		{
			uint num = ReconnectManager.Instance.lastChoosePlayerId();
			if (num != 0)
			{
				GameSession.Instance.SendLoginCharacter(num);
			}
			else
			{
				GameSession.Instance.SendGetCharacterList();
			}
			break;
		}
		case 16777319:
			X0.StartCoroutine(GameSession.RetryMmorpgLogin());
			Debug.LogWarning((object)"Retry Mmorpg Login ...");
			break;
		default:
			GameSession.Instance.ShowErrorCode(value2, null);
			Debug.LogWarning((object)StringBuilderManager.Format("Login Failed, {0}.", value3));
			break;
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCharacterCreateResp(NetPacket pck)
	{
		pck.Read(out int value);
		if (value == 0)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.CreateSuccess);
			pck.Read(out uint value2);
			uint value3 = 0u;
			if (!pck.IsReadableEmpty())
			{
				pck.Read(out value3);
			}
			string arg = StringBuilderManager.Format("{{ role_id: < id {0} >, area_id: < id {1} >}}", value2, value3);
			AppGame.Instance.m_UnityPlugin.LogEvent("CharacterCreateSucceed", arg);
			GameSession.Instance.SendLoginCharacter(value2);
		}
		else
		{
			GameSession.Instance.ShowErrorCode(value, pck);
			Debug.LogWarning((object)"Create Role Failed.");
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCharacterDeleteResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCharacterListResp(NetPacket pck)
	{
		List<GC_CharacterItem> characters = XGameSession.Instance.m_CharacterHandler.Characters;
		characters.Clear();
		while (!pck.IsReadableEmpty())
		{
			InstPlayerPreviewInfo instPlayerPreviewInfo = new InstPlayerPreviewInfo();
			instPlayerPreviewInfo.LoadFromBuffer(pck);
			GC_CharacterItem gC_CharacterItem = new GC_CharacterItem();
			gC_CharacterItem.LoadFromInstPlayerPreviewInfo(instPlayerPreviewInfo);
			characters.Add(gC_CharacterItem);
		}
		UIMainLayer.Instance.SwitchForm((characters.Count > 0) ? "RoleSelectorForm" : "RoleCreatorForm");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCharacterLoginResp(NetPacket pck)
	{
		pck.Read(out int value);
		if (value == 0)
		{
			GameState.NewInstance();
			Hero.Instance.actConfMgr();
			AppGame.Instance.StartCoroutine(LoginServer.Instance.StartCheckAllowGM(ReconnectManager.Instance.lastChoosePlayerId()));
		}
		else
		{
			GameSession.Instance.ShowErrorCode(value, pck);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCharacterLogoutResp(NetPacket pck)
	{
		AppGame.Instance.ChangeCharacter();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCharacterQueue(NetPacket pck)
	{
		pck.Read(out uint value);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(TextMgr.GetText4UI(Text4UI.LoginForm_ServerIsFull)).Append("\n");
		stringBuilder.Append(StringBuilderManager.Format(TextMgr.GetText4UI(Text4UI.LoginForm_WaitLoginPlayerCount), value)).Append("\n");
		TimeSpan timeSpan = TimeSpan.FromSeconds((double)value * 30.0);
		stringBuilder.Append(StringBuilderManager.Format(TextMgr.GetText4UI(Text4UI.LoginForm_WaitLoginTime), CTimeZoneMgr.GetTimeDesByTimeSpan(timeSpan, -1, 4, uint.MaxValue, showZero: true)));
		MessageManager.Instance.PopMsgBox(stringBuilder.ToString(), TextMgr.GetText4UI(Text4UI.LoginForm_CancelWait), delegate
		{
			GameSession.Instance.ShutdownSession();
		}, null, false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayerEnterMap(NetPacket pck)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out InstGUID _);
		pck.Read(out Vector3 arg3);
		pck.Read(out Vector3 _);
		MapState.NewInstance();
		GameState.Instance.IsInWorld = true;
		Hero.Instance.Guid = arg;
		Hero.Instance.OnNewInstance();
		Camera2DController.Instance?.PresetHeroPosition(Vector4.op_Implicit(arg3));
		WaitingHeroMsg.Instance.ExecuteSwitchMapDesignMsg();
		AudioController.Play("ma_si");
		GameSettingMgr.Instance.LoadInGame();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayerLeaveMap(NetPacket pck)
	{
		GameState.Instance.IsInWorld = false;
		pck.Read(out ObjGUID arg);
		pck.Read(out InstGUID _);
		if (arg == ObjGUID.GetGuid4Gs(Hero.Instance.Guid))
		{
			Hero.Instance.CleanMoveStatus();
			Hero.Instance.CleanAllSpellBuffs();
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayerLoadMap(NetPacket pck)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out InstGUID arg2);
		pck.Read(out Vector4 arg3);
		if (GameState.Instance.InstanceGuid != arg2)
		{
			GameState.Instance.SetMapInfo(DBMgr.Instance.tblMapInfo.GetEntry(arg2.MAPID), isNeedLoadScene: true);
		}
		else
		{
			AppGame.Instance.BeforeLoadScene(cleanResBundles: false);
			LoadComplete.onSceneLoadAwake();
			LoadComplete.SceneLoadFinished();
		}
		GameState.Instance.OnLoadMap(arg, arg2, arg3);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleObjectFace(NetPacket pck)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		LocatableController locatableController = AppGame.Instance.GetLocatableController(arg);
		if (locatableController != null)
		{
			pck.Read(out Vector3 arg2);
			locatableController.FaceRealTransform(arg2);
			if (locatableController == Hero.Instance.Controller)
			{
				AutoWay.Instance.StopAutoWay4Control();
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleObjectRelocate(NetPacket pck)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		LocatableController locatableController = AppGame.Instance.GetLocatableController(arg);
		if (locatableController != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			locatableController.RelocateRealTransform(arg2, arg3);
			locatableController.locatable().RelocateNetTransform(arg2, arg3);
			if (locatableController == Hero.Instance.Controller)
			{
				AutoWay.Instance.StopAutoWay4Control();
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLobjChangeModel(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			controller.locatable().m_modelId = value;
			if (value != 0 && !ObjectDef.IS_KIND_OF(arg, ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
			{
				controller.ChangeModel(value);
			}
			else if (ObjectDef.IS_KIND_OF(arg, ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
			{
				(controller as PlayerController).ReloadPrototype();
			}
			else if (ObjectDef.IS_KIND_OF(arg, ObjectDef.OBJECT_TYPE.TYPE_PET))
			{
				(controller as PetController).ReloadPrototype();
			}
			else if (ObjectDef.IS_KIND_OF(arg, ObjectDef.OBJECT_TYPE.TYPE_CREATURE))
			{
				(controller as CreatureController).ConfigComponent();
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitChangePrototype(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			controller.GetLocatable<Unit>().ChangePrototype(value, arg);
			if (ObjectDef.IS_KIND_OF(arg, ObjectDef.OBJECT_TYPE.TYPE_PLAYER))
			{
				(controller as PlayerController).ReloadPrototype();
			}
			else if (ObjectDef.IS_KIND_OF(arg, ObjectDef.OBJECT_TYPE.TYPE_PET))
			{
				(controller as PetController).ReloadPrototype();
			}
			else if (ObjectDef.IS_KIND_OF(arg, ObjectDef.OBJECT_TYPE.TYPE_CREATURE))
			{
				(controller as CreatureController).ConfigComponent();
				UnitIcon2DManager.Instance.AddRestIcon(arg);
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSobjChangePrototype(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		StaticObjectController controller = AppGame.Instance.GetController<StaticObjectController>(arg);
		if (controller != null)
		{
			controller.GetLocatable<StaticObject>().ChangePrototype(value);
			controller.LoadModle();
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleChangeSlogan(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out string value);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			controller.GetLocatable<Player>().Slogan = value;
			UnitIcon2DManager.Instance.AddRestIcon(arg);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRename(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out string value);
		LocatableController controller = AppGame.Instance.GetController<LocatableController>(arg);
		if (controller != null)
		{
			controller.GetLocatable<Unit>().ReName(value);
			UnitIcon2DManager.Instance.AddRestIcon(arg);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayerRenameResp(NetPacket pck)
	{
		PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.Rename_RenameSuccess);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleChatMessage(NetPacket pck)
	{
		ChatDef.ChatSender chatSender = new ChatDef.ChatSender();
		pck.Read(out sbyte value);
		chatSender.Load(pck);
		pck.Read(out string value2);
		if (Hero.Instance.m_social.IsIgnore(chatSender.guid))
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		List<ChatDef.ChatThingBase> chatArgList = null;
		if (!pck.IsReadableEmpty())
		{
			chatArgList = ChatMessage.Instance.LoadChatMessageThings(pck);
			ChatMessage.Instance.BeautifyChatMessage4R(ref value2, chatArgList);
		}
		if (value == 1)
		{
			chatSender.name = TextMgr.GetText4UI(Text4UI.JinMengDescInfo2);
		}
		ServerDataCache.Instance._ChatSocialHandler.ShowChatMessage((ChatDef.ChannelType)value, chatSender, value2, chatArgList);
		if (value == 2)
		{
			Hero.Instance.m_social.RefreshChatList();
			MainWindow.Instance.showChat.ShowChatMessage(value, chatSender.name, chatSender.guid, value2, 0, 0u);
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.Refresh_ChatData);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSystemMessage(NetPacket pck)
	{
		pck.Read(out sbyte value);
		pck.Read(out uint value2);
		pck.Read(out ulong value3);
		string text = DBMgr.Instance.GetText(value3);
		int num = (((value2 & 0x10000) == 0) ? 1 : 2);
		for (int i = 0; i < num; i++)
		{
			if (pck.IsReadableEmpty())
			{
				break;
			}
			text = FormatArgs.NetPacket_Format(text, pck);
		}
		if (WaitingHeroMsg.Instance.TryAddNewDesignMsg(value, value2, text))
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		if (value != 0)
		{
			ChatInfoManager.Instance.AddChatCache((ChatDef.ChannelType)value, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.JinMengDescInfo2), text);
		}
		if ((value2 & 1) != 0)
		{
			ScrollingNewsForm.Instance.PushMessage(text);
		}
		if ((value2 & 2) != 0)
		{
			PromptBoxMgr.Instance.PopNoticeMessage(text);
		}
		if ((value2 & 4) != 0)
		{
			InstantNotice.Instance.AddNoticeMsg(text);
		}
		if ((value2 & 8) != 0)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(text);
		}
		if ((value2 & 0x10) != 0)
		{
			DialogueForm.StartDialogue(text);
		}
		if ((value2 & 0x20) != 0)
		{
			MessageManager.Instance.PopMsgBoxWithConfirm(text);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDesignMessage(NetPacket pck)
	{
		pck.Read(out sbyte value);
		pck.Read(out uint value2);
		pck.Read(out string value3);
		int num = (((value2 & 0x10000) == 0) ? 1 : 2);
		for (int i = 0; i < num; i++)
		{
			if (pck.IsReadableEmpty())
			{
				break;
			}
			value3 = FormatArgs.NetPacket_Format(value3, pck);
		}
		if (WaitingHeroMsg.Instance.TryAddNewDesignMsg(value, value2, value3))
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		if (value != 0)
		{
			ChatInfoManager.Instance.AddChatCache((ChatDef.ChannelType)value, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.JinMengDescInfo2), value3);
		}
		if ((value2 & 1) != 0)
		{
			ScrollingNewsForm.Instance.PushMessage(value3);
		}
		if ((value2 & 2) != 0)
		{
			PromptBoxMgr.Instance.PopNoticeMessage(value3);
		}
		if ((value2 & 4) != 0)
		{
			InstantNotice.Instance.AddNoticeMsg(value3);
		}
		if ((value2 & 8) != 0)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(value3);
		}
		if ((value2 & 0x10) != 0)
		{
			DialogueForm.StartDialogue(value3);
		}
		if ((value2 & 0x20) != 0)
		{
			MessageManager.Instance.PopMsgBoxWithConfirm(value3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGmMessage(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out string value3);
		if (Utils.BIT_ISSET(value, 1))
		{
			ChatInfoManager.Instance.AddServerChatMessage(value3);
		}
		if ((value2 & 1) != 0)
		{
			ScrollingNewsForm.Instance.PushMessage(value3);
		}
		if ((value2 & 2) != 0)
		{
			PromptBoxMgr.Instance.PopNoticeMessage(value3);
		}
		if ((value2 & 4) != 0)
		{
			InstantNotice.Instance.AddNoticeMsg(value3);
		}
		if ((value2 & 8) != 0)
		{
			PromptBoxMgr.Instance.PopBubbleMessage(value3);
		}
		if ((value2 & 0x10) != 0)
		{
			DialogueForm.StartDialogue(value3);
		}
		if ((value2 & 0x20) != 0)
		{
			MessageManager.Instance.PopMsgBoxWithConfirm(value3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleChatMessageRep(NetPacket pck)
	{
		pck.Read(out uint value);
		if (value != 110 && value != 109 && value != 108)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		pck.Read(out uint value2);
		if (value2 != 2)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		ChatCache.ChatInfoStruct chatInfoStruct = new ChatCache.ChatInfoStruct();
		chatInfoStruct.channelType = (ChatDef.ChannelType)value2;
		chatInfoStruct.isErrorChat = true;
		if (value == 110 || value == 108)
		{
			chatInfoStruct.chat = TextMgr.GetText4UI(Text4UI.ChatError_Text_6);
		}
		else
		{
			chatInfoStruct.chat = TextMgr.GetText4UI(Text4UI.ChatError_Text_5);
		}
		ServerDataCache.Instance._chatCache._localChatCacheWhipser.Add(chatInfoStruct);
		MPEventManager.Instance.AddNewEvent(MPETypes.Refresh_ChatData);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleWriteLog(NetPacket pck)
	{
		pck.Read(out string value);
		Debug.LogError((object)value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMail(NetPacket pck)
	{
		ServerDataCache.Instance._MailHandler.HandleMail(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleNewPlayer(NetPacket pck)
	{
		Hero.Instance.IsNewPlayer = true;
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCreateObject(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		AppGame.Instance.SpawnGameObject(arg, pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRemoveObject(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		AppGame.Instance.DeleteGameObject(arg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleValue32Update(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		Locatable locatable = AppGame.Instance.GetLocatable(arg);
		if (locatable != null)
		{
			locatable.LoadUpdateValue32FromPacket(pck);
			UnitIcon2DManager.Instance.ResetIcon(locatable.GetController<LocatableController>());
			MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_PK_MODE);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleValue64Update(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		AppGame.Instance.GetLocatable(arg)?.LoadUpdateValue64FromPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOneValue32Update(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		AppGame.Instance.GetLocatable(arg)?.LoadUpdateOneValue32FromPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOneValue64Update(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		AppGame.Instance.GetLocatable(arg)?.LoadUpdateOneValue64FromPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleAddObstacles(NetPacket pck)
	{
		while (!pck.IsReadableEmpty())
		{
			TempObstacle.Obstacle obstacle = new TempObstacle.Obstacle();
			pck.Read(out uint value);
			pck.Read(out sbyte value2);
			pck.Read(out obstacle.entry);
			pck.Read(out obstacle.spawnId);
			pck.Read(out obstacle.pos);
			pck.Read(out obstacle.o);
			obstacle.type = (TempObstacle.Obstacle.Type)value2;
			TempObstacle.Instance.AddObstacle(value, obstacle);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRemoveObstacle(NetPacket pck)
	{
		pck.Read(out uint value);
		TempObstacle.Instance.RemoveObstacle(value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncMaster(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		Locatable locatable = AppGame.Instance.GetLocatable(arg);
		if (locatable != null)
		{
			pck.Read(out ObjGUID arg2);
			pck.Read(out string value);
			locatable.m_masterGuid = arg2;
			locatable.m_masterName = value;
			LocatableController locatableController = AppGame.Instance.GetLocatableController(arg);
			UnitIcon2DManager.Instance.ResetIcon(locatableController);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncAttach(NetPacket pck)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Locatable locatable = AppGame.Instance.GetLocatable(arg);
		if (locatable != null)
		{
			pck.Read(out ObjGUID arg2);
			pck.Read(out string value);
			pck.Read(out Vector3 arg3);
			pck.Read(out Vector3 arg4);
			locatable.m_attachGuid = arg2;
			locatable.m_attachNode = value;
			locatable.controller().RelocateRealTransform(arg3, arg4);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleChangeTarget(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCombatStatus(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out bool value);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		controller.GetLocatable<Unit>().SetIsInCombat(value);
		UnitIcon2DManager.Instance.ResetIcon(controller);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitDead(NetPacket pck)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		ObjGUID arg = ObjGUID.ObjGUID_NULL;
		string value = string.Empty;
		pck.Read(out ObjGUID arg2);
		pck.Read(out string _);
		if (!pck.IsReadableEmpty())
		{
			pck.Read(out arg);
			pck.Read(out value);
		}
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg2);
		if (controller == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		controller.m_HealthComponent.Die(arg);
		Unit locatable = controller.GetLocatable<Unit>();
		locatable.SetIsDead(isDead: true);
		locatable.GetPathMoveComponent().StopMove4Control();
		controller.RemoveSpellEffect();
		Hero.Instance.Controller.ShowChoosedEffect(controller, display: false, force: false);
		MPEventManager.Instance.AddNewEvent(MPETypes.UNIT_DEAD, arg2, arg);
		if (Hero.Instance.Guid == arg2)
		{
			Hero.Instance.SetS64Value(3u, 0L);
			Hero.Instance.Controller.m_MovementComponent.SetMoveDis(Vector3.zero, enterState: false);
			Hero.Instance.Controller.m_MovementComponent.StopFindWay();
			Hero.Instance.killerName = value;
			AutoState.Instance.StopAutoCombat();
		}
		if (controller is CreatureController)
		{
			if (controller.GetLocatable<Creature>().GetProto().charFlags.isDeadEffect && arg == Hero.Instance.Guid)
			{
				AppGame.Instance.StartTimeSlow(2f, 0.2f);
				CameraPreRender component = ((Component)Camera.main).GetComponent<CameraPreRender>();
				if ((Object)(object)component != (Object)null)
				{
					component.StartRadialBlur(2f);
				}
			}
			UnitController controller2 = AppGame.Instance.GetController<UnitController>(arg);
			if (controller2 != null)
			{
				controller.StartKillFlyOut(controller.PositionReal - controller2.PositionReal);
			}
			if (Hero.Instance.Guid == arg)
			{
				MainWindow.Instance.m_PlayerKillMansters.Add(controller);
			}
			(controller as CreatureController).SetColider(isDeadShow: true);
		}
		else if (controller is PlayerController)
		{
			PlayerController playerController = controller as PlayerController;
			AppGame.Instance.GetController<UnitController>(arg);
			if ((Object)(object)playerController.m_RemotePlayerComponent != (Object)null)
			{
				playerController.m_RemotePlayerComponent.StopMove();
				playerController.SetColider(isDeadShow: true);
			}
			playerController.Dead();
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitRevive(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		controller.GetLocatable<Unit>().SetIsDead(isDead: false);
		controller.m_HealthComponent?.Revive();
		PlayerController playerController = controller as PlayerController;
		if (playerController != null)
		{
			playerController.ReleaseCombo(0u);
		}
		MPEventArgs e = new MPEventArgs();
		e.Params.Add(arg);
		e.Type = MPETypes.UNIT_REVIVE;
		MPEventManager.Instance.AddNewEvent(e);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitAffect(NetPacket pck)
	{
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID _);
		pck.Read(out ObjGUID arg2);
		pck.Read(out ulong _);
		pck.Read(out uint value2);
		pck.Read(out uint _);
		pck.Read(out ushort _);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg2);
		if (controller != null && SpellMgr.Instance.GetSpellPrototype(value2, out var pSpellProto) && pSpellProto.sliList[0].sciInfo != null)
		{
			EffectManager.Instance.PlayEffect(pSpellProto.sliList[0].sciInfo.spellHurtSfx, controller.CenterGO, follow: true, Vector3.zero, Quaternion.AngleAxis((float)Random.Range(0, 180), Vector3.up), Vector3.one);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitStrike(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ObjGUID arg2);
		pck.Read(out int value);
		pck.Read(out ulong _);
		pck.Read(out uint value3);
		pck.Read(out uint _);
		pck.Read(out ushort _);
		pck.Read(out ulong value6);
		CombatLog combatLog = new CombatLog
		{
			m_attacker = arg,
			m_defender = arg2,
			m_spellId = value3,
			m_damage = (long)(0L - value6),
			m_attackResult = value
		};
		UnitController controller = AppGame.Instance.GetController<UnitController>(combatLog.m_defender);
		UnitController controller2 = AppGame.Instance.GetController<UnitController>(combatLog.m_attacker);
		if (!controller || !controller2)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		bool flag = true;
		if (ObjectDef.IS_TYPE(combatLog.m_defender.TID, 11u) && combatLog.m_defender != Hero.Instance.Guid && GameSettingMgr.Instance.IsHideOtherPlayerEff())
		{
			flag = false;
		}
		if (ObjectDef.IS_TYPE(combatLog.m_defender.TID, 10u) && GameSettingMgr.Instance.IsHideMonsterEff())
		{
			flag = false;
		}
		string text = string.Empty;
		if (flag)
		{
			if (SpellMgr.Instance.GetSpellPrototype(combatLog.m_spellId, out var pSpellProto))
			{
				SpellLevelPrototype spellLevelPrototype = SpellDef.GetSpellLevelPrototype(pSpellProto, 0u);
				if (spellLevelPrototype.sciInfo != null)
				{
					text = spellLevelPrototype.sciInfo.spellHurtSfx;
				}
			}
			if ((text == string.Empty || text == null) && DBMgr.Instance.tblSpellCast.GetEntry(combatLog.m_spellId) != null)
			{
				text = DBMgr.Instance.tblSpellCast.GetEntry(combatLog.m_spellId).spellHurtSfx;
			}
		}
		if (ObjectDef.IS_TYPE(combatLog.m_attacker.TID, 11u) && Hero.Instance.Guid == combatLog.m_defender && Hero.Instance.Guid != combatLog.m_attacker && !GameState.Instance.GetInSoloPK() && Hero.Instance.GetPKMode() == ObjectDef.PK_MODE.PK_MODE_PEACE)
		{
			AutoState.Instance.Attackplayer = controller2;
		}
		if ((bool)controller)
		{
			HealthComponent healthComponent = controller.m_HealthComponent;
			if (healthComponent == null)
			{
				return SessionHandleStatus.SessionHandleSuccess;
			}
			if (combatLog.m_damage < 0 && combatLog.m_defender == Hero.Instance.Guid)
			{
				_ = controller is PlayerController;
			}
			healthComponent.OnNetDamage(controller2, combatLog, text);
		}
		if (combatLog.m_defender == Hero.Instance.Guid || Hero.Instance.Guid == combatLog.m_attacker)
		{
			CreatureController creatureController = controller as CreatureController;
			if (creatureController != null)
			{
				creatureController.OutlineRed();
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitFlushStrike(NetPacket pck)
	{
		pck.Read(out ObjGUID _);
		pck.Read(out ObjGUID arg2);
		MessageManager.Instance.BattleTipsFlush(arg2);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitHurt(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ObjGUID arg2);
		pck.Read(out int value);
		pck.Read(out long value2);
		pck.Read(out long value3);
		pck.Read(out uint value4);
		CombatLog combatLog = new CombatLog
		{
			m_attacker = arg2,
			m_defender = arg,
			m_attackResult = value,
			m_damage = value2,
			m_finalHP = value3,
			m_spellId = value4
		};
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			HealthComponent healthComponent = controller.m_HealthComponent;
			if (healthComponent != null)
			{
				string text = string.Empty;
				if (SpellMgr.Instance.GetSpellPrototype(value4, out var pSpellProto))
				{
					SpellLevelPrototype spellLevelPrototype = SpellDef.GetSpellLevelPrototype(pSpellProto, 0u);
					if (spellLevelPrototype.sciInfo != null)
					{
						text = spellLevelPrototype.sciInfo.spellHurtSfx;
					}
				}
				if ((text == string.Empty || text == null) && DBMgr.Instance.tblSpellCast.GetEntry(combatLog.m_spellId) != null)
				{
					text = DBMgr.Instance.tblSpellCast.GetEntry(combatLog.m_spellId).spellHurtSfx;
				}
				healthComponent.OnNetDamage(controller, combatLog, text);
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitLoseHp(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ObjGUID arg2);
		pck.Read(out int value);
		pck.Read(out long value2);
		pck.Read(out long value3);
		CombatLog combatLog = new CombatLog
		{
			m_attacker = arg2,
			m_defender = arg,
			m_attackResult = value,
			m_damage = value2,
			m_finalHP = value3
		};
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			controller.m_HealthComponent?.OnNetDamage(controller, combatLog, "");
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitTreatHp(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ObjGUID _);
		pck.Read(out ulong value);
		CombatLog combatLog = new CombatLog
		{
			m_attacker = arg,
			m_defender = arg,
			m_spellId = 0u,
			m_damage = (long)value,
			m_attackResult = 13
		};
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			HealthComponent healthComponent = controller.m_HealthComponent;
			if (healthComponent == null)
			{
				return SessionHandleStatus.SessionHandleSuccess;
			}
			healthComponent.OnNetDamage(controller, combatLog, "");
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitResistState(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ObjGUID arg2);
		pck.Read(out bool _);
		pck.Read(out ulong _);
		pck.Read(out uint value3);
		pck.Read(out uint _);
		pck.Read(out ushort _);
		CombatLog combatLog = new CombatLog
		{
			m_attacker = arg2,
			m_defender = arg,
			m_spellId = value3,
			m_damage = 0L,
			m_attackResult = 14
		};
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		string text = string.Empty;
		if (SpellMgr.Instance.GetSpellPrototype(combatLog.m_spellId, out var pSpellProto))
		{
			SpellLevelPrototype spellLevelPrototype = SpellDef.GetSpellLevelPrototype(pSpellProto, 0u);
			if (spellLevelPrototype.sciInfo != null)
			{
				text = spellLevelPrototype.sciInfo.spellHurtSfx;
			}
		}
		if ((text == string.Empty || text == null) && DBMgr.Instance.tblSpellCast.GetEntry(combatLog.m_spellId) != null)
		{
			text = DBMgr.Instance.tblSpellCast.GetEntry(combatLog.m_spellId).spellHurtSfx;
		}
		if (controller != null)
		{
			HealthComponent healthComponent = controller.m_HealthComponent;
			if (healthComponent == null)
			{
				return SessionHandleStatus.SessionHandleSuccess;
			}
			healthComponent.OnNetDamage(controller, combatLog, text);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayerRefreshPvpStatus(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		Hero.Instance.AddPVPHatredPlayer(arg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLocTeleport(NetPacket pck)
	{
		NetPacket pck2 = NetPacket.New(214);
		GameSession.Instance.SendAndDropNetPacket(pck2);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitStartMove(NetPacket pck)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			locatable.GetPathMoveComponent().ReadFromCreateUpdateMovePacket(pck);
			locatable.GetPathMoveComponent().StartMove4Net(arg2, arg3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitSyncMove(NetPacket pck)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			pck.Read(out uint value);
			locatable.GetPathMoveComponent().SyncMove4Net(arg2, arg3, value);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitStopMove(NetPacket pck)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			locatable.GetPathMoveComponent().StopMove4Net(arg2, arg3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitChangeMove(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out int value);
			locatable.GetPathMoveComponent().ChangeMove4Net((MoveChangeType)value, pck);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitStartTurn(NetPacket pck)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			locatable.GetPathMoveComponent().StartTurn4Net(arg2, arg3);
			locatable.GetPathMoveComponent().ReadFromCreateUpdateTurnPacket(pck);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitSyncTurn(NetPacket pck)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			locatable.GetPathMoveComponent().SyncTurn4Net(arg2, arg3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnitStopTurn(NetPacket pck)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			locatable.GetPathMoveComponent().StopTurn4Net(arg2, arg3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSay(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(TextMgr.UnpackStrIdOrStr(pck));
		}
		DialogueForm.FormatDialogueMsgStrs(list);
		DialogueForm.StartDialogue(list);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTalk(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(TextMgr.UnpackStrIdOrStr(pck));
		}
		DialogueForm.FormatDialogueMsgStrs(list);
		DialogueForm.StartDialogue(list, delegate
		{
			NpcPanelCache.Reply(0);
		}, DialogueForm.TestAndResetReplyReqStatus());
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleAsk(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(TextMgr.UnpackStrIdOrStr(pck));
		}
		FormParamter arg = NpcMainWindow.ShowPanel2FormParamter(list);
		UIMainLayer.Instance.PushForm("NpcMainWindow", arg, isRepeat: false, iScheckCanclose: false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleInput(NetPacket pck)
	{
		string arg = TextMgr.UnpackStrIdOrStr(pck);
		UIMainLayer.Instance.PushForm("InputForm", new FormParamter(arg), isRepeat: false, iScheckCanclose: false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleConfirm(NetPacket pck)
	{
		string descStr = TextMgr.UnpackStrIdOrStr(pck);
		MessageManager.Instance.PopMsgBoxWithConfirmCancel(descStr, delegate
		{
			NpcPanelCache.Reply(0);
		}, delegate
		{
			NpcPanelCache.Reply(1);
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShowPanel(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(TextMgr.UnpackStrIdOrStr(pck));
		}
		FormParamter arg = NpcMainWindow.ShowPanel2FormParamter(list);
		UIMainLayer.Instance.PushForm("NpcMainWindow", arg, isRepeat: false, iScheckCanclose: false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleAddButton(NetPacket pck)
	{
		string name = TextMgr.UnpackStrIdOrStr(pck);
		pck.Read(out int value);
		NpcPanelCache.Instance.AddButton(name, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetNpcPanelMsg(NetPacket pck)
	{
		string msg = TextMgr.UnpackStrIdOrStr(pck);
		NpcPanelCache.Instance.SetMsg(msg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetNpcPanelName(NetPacket pck)
	{
		string name = TextMgr.UnpackStrIdOrStr(pck);
		NpcPanelCache.Instance.SetName(name);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSayEx(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck)));
		}
		DialogueForm.FormatDialogueMsgStrs(list);
		DialogueForm.StartDialogue(list);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTalkEx(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck)));
		}
		DialogueForm.FormatDialogueMsgStrs(list);
		DialogueForm.StartDialogue(list, delegate
		{
			NpcPanelCache.Reply(0);
		}, DialogueForm.TestAndResetReplyReqStatus());
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleAskEx(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck)));
		}
		FormParamter arg = NpcMainWindow.ShowPanel2FormParamter(list);
		UIMainLayer.Instance.PushForm("NpcMainWindow", arg, isRepeat: false, iScheckCanclose: false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleInputEx(NetPacket pck)
	{
		string arg = Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck));
		UIMainLayer.Instance.PushForm("InputForm", new FormParamter(arg), isRepeat: false, iScheckCanclose: false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleConfirmEx(NetPacket pck)
	{
		string descStr = Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck));
		MessageManager.Instance.PopMsgBoxWithConfirmCancel(descStr, delegate
		{
			NpcPanelCache.Reply(0);
		}, delegate
		{
			NpcPanelCache.Reply(1);
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShowPanelEx(NetPacket pck)
	{
		List<string> list = new List<string>();
		while (!pck.IsReadableEmpty())
		{
			list.Add(Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck)));
		}
		FormParamter arg = NpcMainWindow.ShowPanel2FormParamter(list);
		UIMainLayer.Instance.PushForm("NpcMainWindow", arg, isRepeat: false, iScheckCanclose: false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleAddButtonEx(NetPacket pck)
	{
		string name = Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck));
		pck.Read(out int value);
		NpcPanelCache.Instance.AddButton(name, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetNpcPanelMsgEx(NetPacket pck)
	{
		string msg = Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck));
		NpcPanelCache.Instance.SetMsg(msg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetNpcPanelNameEx(NetPacket pck)
	{
		string name = Utils.ReadMsgArgs(pck, TextMgr.UnpackStrIdOrStr(pck));
		NpcPanelCache.Instance.SetName(name);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePanelClear(NetPacket pck)
	{
		NpcPanelCache.Instance.Clear();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePanelAlive(NetPacket pck)
	{
		NpcMainWindow.KeepInUse();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePanelMain(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		Creature locatable = AppGame.Instance.GetLocatable<Creature>(arg);
		if (locatable != null)
		{
			NpcMainWindow.KeepInUse();
			NpcMainWindow.RunFunc(locatable);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePanelShow(NetPacket pck)
	{
		FormParamter formParamter = NpcMainWindow.NpcPanelCache2FormParamter();
		if (formParamter != null)
		{
			UIMainLayer.Instance.PushForm("NpcMainWindow", formParamter, isRepeat: false, iScheckCanclose: false);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOpenForm(NetPacket pck)
	{
		pck.Read(out string value);
		pck.Read(out string value2);
		pck.Read(out ObjGUID arg);
		UIMainLayer.Instance.PushForm(value, new FormParamter(value2, arg));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCloseForm(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetInputValues(NetPacket pck)
	{
		uint value = 0u;
		string value2 = null;
		pck.Read(out sbyte value3);
		switch (value3)
		{
		case 0:
			pck.Read(out value);
			break;
		case 1:
			pck.Read(out value2);
			break;
		}
		pck.Read(out uint value4);
		pck.Read(out uint value5);
		switch (value3)
		{
		case 0:
			InputForm.SetInputValues(value3, value, value4, value5);
			break;
		case 1:
			InputForm.SetInputValues(value3, value2, value4, value5);
			break;
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetReplyReq(NetPacket pck)
	{
		DialogueForm.SetReplyReqStatus();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRunAcceptQuestPanel(NetPacket pck)
	{
		uint value = 0u;
		QuestPrototype questPrototype = null;
		inst_quest_prop inst_quest_prop2 = null;
		pck.Read(out ObjGUID arg);
		pck.Read(out bool value2);
		if (value2)
		{
			questPrototype = new QuestPrototype();
			questPrototype.LoadFromBuffer(pck);
			inst_quest_prop2 = new inst_quest_prop();
			inst_quest_prop2.Load(pck);
		}
		else
		{
			pck.Read(out value);
		}
		Creature locatable = AppGame.Instance.GetLocatable<Creature>(arg);
		Action<QuestWhenType, Action> arg2 = delegate(QuestWhenType type, Action cb1)
		{
			if (type == QuestWhenType.Accept)
			{
				NpcPanelCache.Reply(0, cb1);
			}
		};
		UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(value, locatable, questPrototype, inst_quest_prop2, arg2));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRunSubmitQuestPanel(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		Creature locatable = AppGame.Instance.GetLocatable<Creature>(arg);
		Action<QuestWhenType, Action> arg2 = delegate(QuestWhenType type, Action cb1)
		{
			if (type == QuestWhenType.Submit)
			{
				NpcPanelCache.Reply(0, cb1);
			}
		};
		UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(value, locatable, null, null, arg2));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamInvite(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamInvite(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamInviteResp(NetPacket pck)
	{
		TeamMgr.Instance.HandleInviteResp(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamApply(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamApply(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamApplyResp(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamApplyResp(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamInvitefollowResp(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamFollowInviteResp(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamInvitefollow(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamFollowInvite(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamInfo(NetPacket pck)
	{
		TeamMgr.Instance.HandleSetHeroTeamInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamSyncInfo(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamSyncInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamMemberAdd(NetPacket pck)
	{
		TeamMgr.Instance.HandleAddMember(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamMemberQuit(NetPacket pck)
	{
		TeamMgr.Instance.HandleRemoveMember(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamMemberOnline(NetPacket pck)
	{
		TeamMgr.Instance.HandleMemberOnline(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamMemberOffline(NetPacket pck)
	{
		TeamMgr.Instance.HandleMemberOffline(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamLeaderChange(NetPacket pck)
	{
		TeamMgr.Instance.HandleChangeLeader(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamDisband(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamDisband(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamNotifyMapMaker(NetPacket pck)
	{
		TeamMgr.Instance.HandleNotifyMapMaker(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRankGetPlayerListResp(NetPacket pck)
	{
		pck.Read(out byte _);
		pck.Read(out uint _);
		pck.Read(out uint _);
		pck.Read(out bool _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateNavPhysicsFlags(NetPacket pck)
	{
		pck.Read(out ushort value);
		MapState.Instance.SetNavPhysicsFlags(value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateFightStage(NetPacket pck)
	{
		pck.Read(out sbyte value);
		MapState.Instance.SetFightStage((ArenaFightStage)value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncPanelAttributes(NetPacket pck)
	{
		PanelAttribute.Instance.LoadPlayerAttribute(Hero.Instance.Guid, pck);
		MPEventManager.Instance.AddNewEvent(MPETypes.HeroAttrChanged);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleResetPotential(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRankLooter(NetPacket pck)
	{
		pck.Read(out uint _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamRankLooter(NetPacket pck)
	{
		pck.Read(out uint _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLeaveRankLooter(NetPacket pck)
	{
		pck.Read(out sbyte _);
		pck.Read(out bool _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLootItem(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		StaticObjectController staticObjectController = AppGame.Instance.GetLocatableController(arg) as StaticObjectController;
		if (staticObjectController != null)
		{
			StaticObject locatable = staticObjectController.GetLocatable<StaticObject>();
			locatable.ReadFromLootPrizesAppearancePacket(pck);
			staticObjectController.RefreshLootPrizes(locatable.GetLootPrizesId());
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLootPrizes(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleVipStorageSyncStatus(NetPacket pck)
	{
		Hero.Instance.m_VipManager.VipStatusUnPack(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncClientData(NetPacket pck)
	{
		string clientData = "0";
		pck.Read(out byte value);
		for (byte b = 0; b < value; b++)
		{
			pck.Read(out byte value2);
			pck.Read(out string value3);
			switch (value2)
			{
			case 0:
				SpellState.Instance.LoadAllShortcutItemInfos(value3);
				MPEventManager.Instance.AddNewEvent(MPETypes.SpellInfoRefresh);
				break;
			case 1:
				clientData = value3;
				break;
			}
		}
		TutorialMgr.Instance.Init(clientData);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleEnterGameWorld(NetPacket pck)
	{
		AppGame.Instance.m_startPlayTime = Time.realtimeSinceStartup;
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleEnterGame(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePushUnlockFunctions(NetPacket pck)
	{
		GameState.Instance.OnPushUnlockFunctions(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSocialApplyFriend(NetPacket pck, RPCReqMetaInfo info)
	{
		pck.Read(out ObjGUID _);
		pck.Read(out string name);
		WaitingHeroMsg.Instance.AddNewWaittingToDo(delegate
		{
			MessageManager.Instance.PopMsgBoxTop(TextMgr.Format(Text4UI.PALYER_FRIEND_APPLY, name), TextMgr.GetText4UI(Text4UI.Common_Disagree), delegate(MessageBox messgaeBox)
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(value: false);
				GameSession.Instance.RPCReplyXAndDropNetPacket(netPacket, info.sn);
				messgaeBox.Close();
			}, TextMgr.GetText4UI(Text4UI.Common_Accept), delegate(MessageBox messgaeBox)
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(value: true);
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.FriendForm_AddFriendSucceed, name);
				GameSession.Instance.RPCReplyXAndDropNetPacket(netPacket, info.sn);
				Hero.Instance.m_social.RefreshFriendList();
				messgaeBox.Close();
			});
		}, 30f);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSocialApplyFriendResp(NetPacket pck)
	{
		pck.Read(out ObjGUID _);
		pck.Read(out string value);
		PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.FriendForm_AddFriendSucceed, value);
		Hero.Instance.m_social.RefreshAllList();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSocialNotifyOnline(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.Refresh_Friend_List);
		pck.Read(out ObjGUID _);
		pck.Read(out string value);
		string str = TextMgr.Format(Text4UI.FRIEND_ONLINE, value);
		ChatInfoManager.Instance.AddServerChatMessage(str);
		ChatInfoManager.Instance.MessageMusicName = "sound_i019";
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSocialNotifyOffline(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.Refresh_Friend_List);
		pck.Read(out ObjGUID _);
		pck.Read(out string value);
		string str = TextMgr.Format(Text4UI.FRIEND_OFFLINE, value);
		ChatInfoManager.Instance.AddServerChatMessage(str);
		ChatInfoManager.Instance.MessageMusicName = "sound_i019";
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSendNotice(NetPacket pck)
	{
		pck.Read(out uint value);
		PublicNoticeMgr.Instance.CheckPublicNoticeServer(value, pck);
		PublicNoticeMgr.Instance.CheckPublicNoticePlayer(value, pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMinimapNew(NetPacket pck)
	{
		GameState.Instance.ReadNewMapPointInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMinimapAdd(NetPacket pck)
	{
		GameState.Instance.AddMapPointInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMinimapMove(NetPacket pck)
	{
		GameState.Instance.MapPointMoveInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMinimapRemove(NetPacket pck)
	{
		GameState.Instance.RemoveMapPointInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMinimapReplace(NetPacket pck)
	{
		GameState.Instance.ReplaceMapPointInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransactionRequest(NetPacket pck, RPCReqMetaInfo info)
	{
		pck.Read(out ObjGUID arg);
		LocatableController locatableController = AppGame.Instance.GetLocatableController(arg);
		PlayerController targetPlayer = locatableController as PlayerController;
		WaitingHeroMsg.Instance.AddNewWaittingToDo(delegate
		{
			MessageManager.Instance.PopMsgBoxTop(TextMgr.Format(Text4UI.PLAYER_TRADING_APPLY, targetPlayer.player.Name), TextMgr.GetText4UI(Text4UI.Common_Disagree), delegate(MessageBox messgaeBox)
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(0);
				GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
				messgaeBox.Close();
			}, TextMgr.GetText4UI(Text4UI.Common_Accept), delegate(MessageBox messgaeBox)
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(1);
				GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
				messgaeBox.Close();
				UIMainLayer.Instance.PushForm("TradingForm", new FormParamter(targetPlayer));
			}).CanClose = false;
		}, 15f);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransactionRequestResp(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out string _);
		pck.Read(out int value2);
		if (value2 == 1 && arg != ObjGUID.ObjGUID_NULL)
		{
			PlayerController arg2 = AppGame.Instance.GetLocatableController(arg) as PlayerController;
			UIMainLayer.Instance.PushForm("TradingForm", new FormParamter(arg2));
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransactionSync(NetPacket pck)
	{
		pck.Read(out bool value);
		pck.Read(out bool value2);
		if (value2)
		{
			pck.Read(out byte value3);
			pck.Read(out ulong value4);
			ChequeInfo chequeInfo = new ChequeInfo();
			chequeInfo.type = value3;
			chequeInfo.value = value4;
			MPEventManager.Instance.AddNewEvent(MPETypes.TargetTradingChequeChange, ObjGUID.ObjGUID_NULL, chequeInfo);
		}
		else
		{
			inst_item_prop obj = new inst_item_prop();
			obj.Load(pck);
			pck.Read(out uint value5);
			obj.itemCount = value5;
			Item.FakeFromItemProp(obj, out var pItem);
			MPEventManager.Instance.AddNewEvent(MPETypes.TargetTradingGoodsChange, ObjGUID.ObjGUID_NULL, value, pItem);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransactionLock(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.TargetLocked);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransactionConfirm(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.TargetConfirm);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransactionCancel(NetPacket pck)
	{
		PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.Trade_Cancel);
		MPEventManager.Instance.AddNewEvent(MPETypes.TradeCancel);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTransactionClose(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.TradingOver);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDuelCancel(NetPacket pck)
	{
		UIMainLayer.Instance.GetFormFromStack(FormType.FORM_TYPE_MEESAGEBOX)?.SafeClose();
		pck.Read(out ObjGUID _);
		pck.Read(out ObjGUID _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDuelRequest(NetPacket pck, RPCReqMetaInfo info)
	{
		pck.Read(out ObjGUID _);
		pck.Read(out string name);
		pck.Read(out uint value);
		WaitingHeroMsg.Instance.AddNewWaittingToDo(delegate
		{
			MessageManager.Instance.PopMsgBox(TextMgr.Format(Text4UI.Duel_ConfirmApply, name), TextMgr.GetText4UI(Text4UI.Common_Accept), delegate
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(1);
				GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
			}, TextMgr.GetText4UI(Text4UI.Common_Disagree), delegate
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(0);
				GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
			}, null, null, false, false);
		}, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDuelRequestResp(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out string _);
		pck.Read(out int value2);
		if (value2 == 1)
		{
			if (!(arg != ObjGUID.ObjGUID_NULL))
			{
			}
		}
		else
		{
			PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.Duel_TargetDisagree);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDuelPrepare(NetPacket pck)
	{
		pck.Read(out long startTime);
		UIMainLayer.Instance.GetFormFromStack(FormType.FORM_TYPE_MEESAGEBOX)?.SafeClose();
		if (Hero.Instance.Controller.IsUseWindWalk)
		{
			Hero.Instance.Controller.CastRunStateSpell();
		}
		GameState.Instance.SetWaitInSoloPK(iswait: true);
		AppGame.Instance.InvokeRepeating(delegate
		{
			if (AppTime.Instance.RealServerTime >= startTime)
			{
				AppGame.Instance.StopCoroutine("duel_prepareTimeShow");
			}
			else
			{
				ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tServer, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), TextMgr.Format(Text4UI.Duel_WaitStart, startTime - AppTime.Instance.RealServerTime));
			}
		}, 1f, 0f, "duel_prepareTimeShow");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDuelStart(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		GameState.Instance.SetDuelTargetGuidAnDInsoloPk(arg, isinsolopk: true);
		AppGame.Instance.StopCoroutine("duel_prepareTimeShow");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDuelResult(NetPacket pck)
	{
		pck.Read(out bool _);
		GameState.Instance.SetDuelTargetGuidAnDInsoloPk(ObjGUID.ObjGUID_NULL, isinsolopk: false);
		AppGame.Instance.StopCoroutine("duel_prepareTimeShow");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrestCancel(NetPacket pck)
	{
		UIMainLayer.Instance.GetFormFromStack(FormType.FORM_TYPE_MEESAGEBOX)?.SafeClose();
		pck.Read(out ObjGUID _);
		pck.Read(out ObjGUID _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrestRequest(NetPacket pck, RPCReqMetaInfo info)
	{
		pck.Read(out ObjGUID _);
		pck.Read(out string value);
		pck.Read(out uint _);
		MessageManager.Instance.PopMsgBox(TextMgr.Format(Text4UI.Arrest_ConfirmApply, value), TextMgr.GetText4UI(Text4UI.Common_Accept), delegate
		{
			NetPacket netPacket = NetPacket.New();
			netPacket.Write(1);
			GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
		}, TextMgr.GetText4UI(Text4UI.Common_Disagree), delegate
		{
			NetPacket netPacket = NetPacket.New();
			netPacket.Write(0);
			GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
		}, null, null, false, false);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrestRequestResp(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out string _);
		pck.Read(out int value2);
		if (value2 == 1)
		{
			_ = arg != ObjGUID.ObjGUID_NULL;
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrestPrepare(NetPacket pck)
	{
		pck.Read(out long startTime);
		UIMainLayer.Instance.GetFormFromStack(FormType.FORM_TYPE_MEESAGEBOX)?.SafeClose();
		if (Hero.Instance.Controller.IsUseWindWalk)
		{
			Hero.Instance.Controller.CastRunStateSpell();
		}
		GameState.Instance.SetWaitInSoloPK(iswait: true);
		AppGame.Instance.InvokeRepeating(delegate
		{
			if (AppTime.Instance.RealServerTime >= startTime)
			{
				AppGame.Instance.StopCoroutine("duel_prepareTimeShow");
			}
			else
			{
				ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tServer, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), TextMgr.Format(Text4UI.Duel_WaitStart, startTime - AppTime.Instance.RealServerTime));
			}
		}, 1f, 0f, "duel_prepareTimeShow");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrestStart(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		GameState.Instance.SetDuelTargetGuidAnDInsoloPk(arg, isinsolopk: true);
		AppGame.Instance.StopCoroutine("duel_prepareTimeShow");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrestResult(NetPacket pck)
	{
		pck.Read(out bool _);
		GameState.Instance.SetDuelTargetGuidAnDInsoloPk(ObjGUID.ObjGUID_NULL, isinsolopk: false);
		AppGame.Instance.StopCoroutine("duel_prepareTimeShow");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeamMemberPickLootPopmsg(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleNotifyExtraconfig(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCloseDialog(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateCapacity(NetPacket pck)
	{
		pck.Read(out byte value);
		pck.Read(out uint value2);
		switch ((ItemSlotType)value)
		{
		case ItemSlotType.ItemSlotBagType:
			Hero.Instance.GetItemStorage().SetBagCapacity(value2);
			break;
		case ItemSlotType.ItemSlotBankType:
			Hero.Instance.GetItemStorage().SetBankCapacity(value2);
			break;
		case ItemSlotType.ItemSlotLifeBagType:
			Hero.Instance.GetItemStorage().SetLifeBagCapacity(value2);
			break;
		case ItemSlotType.ItemSlotSeaPearlBagType:
			Hero.Instance.GetItemStorage().SetSeaPearCapacity(value2);
			break;
		case ItemSlotType.ItemSlotElementSealBagType:
			Hero.Instance.GetItemStorage().SetElementSealBagCapacity(value2);
			break;
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGetOtherPanelInfoResp(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		PanelAttribute.Instance.LoadOtherAttribute(arg, pck);
		MPEventManager.Instance.AddNewEvent(MPETypes.OtherPlayerForm_GetOtherPlayerInfo, arg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleQueryTreeResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out uint _);
		pck.Read(out uint _);
		pck.Read(out uint _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleInteractiveActionReq(NetPacket pck, RPCReqMetaInfo info)
	{
		pck.Read(out string name);
		WaitingHeroMsg.Instance.AddNewWaittingToDo(delegate
		{
			MessageManager.Instance.PopMsgBoxWithConfirmCancel(TextMgr.Format(Text4UI.INTERACTIVE_ACTION_APPLY, name), delegate
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(value: true);
				GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
			}, delegate
			{
				NetPacket netPacket = NetPacket.New();
				netPacket.Write(value: false);
				GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
			});
		}, DataManager.GetGlobalValueKey(global_value_Id.JhMaxTime));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleInteractiveActionPlay(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		pck.Read(out ulong value2);
		InteractiveAction entry = DBMgr.Instance.tblInteractiveAction.GetEntry(value);
		if (entry == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		if (entry.actiontype != 0)
		{
			string aniName = entry.actionId + AnimationClipManager.GetBdoySubName(controller.player.BodyType);
			float delaySeconds = controller.m_AnimationComponent.PlayAnim(aniName, (WrapMode)1, hideWeapon: true);
			Tools.DelayToInvokeDo(delegate
			{
				if (!controller.m_AnimationComponent.GetBodyPart().IsPlaying(aniName))
				{
					controller.m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
				}
			}, delaySeconds);
		}
		else
		{
			pck.AdjustReadPosition(-4);
			controller.m_InteractiveComponent.Load(pck, value);
			controller.m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
		}
		controller.player.m_interactiveData.m_lastInteractingTime = value2;
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleInteractiveActionCancel(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		controller.m_InteractiveComponent.Clear();
		controller.m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShanghuiFinishQuest(NetPacket pck)
	{
		pck.Read(out uint value);
		string text = TextMgr.GetText(value);
		text = FormatArgs.NetPacket_Format(text, pck);
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.COMMERCE_QUEST_FINISH;
		e.Params.Add(text);
		MPEventManager.Instance.AddNewEvent(e);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleStartPlayStagePhase(NetPacket pck)
	{
		pck.Read(out byte _);
		pck.Read(out uint _);
		pck.Read(out long _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRefreshPlayStagePhaseProgressStatus(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out uint _);
		pck.Read(out uint _);
		pck.Read(out ulong value4);
		FormatArgs.NetPacket_Format(TextMgr.GetText(value4), pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleFinishPlayStage(NetPacket pck)
	{
		pck.Read(out ushort _);
		MPEventManager.Instance.AddNewEvent(MPETypes.DungeonInfoClear);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleHuaShanZhiDianSpellLevelUpResp(NetPacket pck)
	{
		pck.Read(out uint value);
		MPEventManager.Instance.AddNewEvent(MPETypes.HuaShanZhiDian_RefreshSpellLevel, 0uL, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleHuaShanZhiDianInfo(NetPacket pck)
	{
		Dictionary<ObjGUID, HuaShan_RankInfoData> dictionary = new Dictionary<ObjGUID, HuaShan_RankInfoData>();
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		while (!pck.IsReadableEmpty())
		{
			pck.Read(out ObjGUID arg);
			pck.Read(out string value3);
			pck.Read(out ulong value4);
			dictionary.Add(arg, new HuaShan_RankInfoData
			{
				m_playerGuid = arg,
				m_name = value3,
				m_damage = value4
			});
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.HuaShanZhiDian_OnePlayerInfo, 0uL, value, value2, dictionary);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleHuaShanZhiDianRefreshRank(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out ObjGUID arg);
		pck.Read(out string value2);
		pck.Read(out ulong value3);
		HuaShan_RankInfoData huaShan_RankInfoData = new HuaShan_RankInfoData
		{
			m_playerGuid = arg,
			m_name = value2,
			m_damage = value3
		};
		MPEventManager.Instance.AddNewEvent(MPETypes.HuaShanZhiDian_InfoRefresh, 0uL, value, huaShan_RankInfoData);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTitleReloadEquipTitle(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		pck.Read(out bool value2);
		string value3 = "";
		if (value2)
		{
			pck.Read(out value3);
		}
		Player locatable = AppGame.Instance.GetLocatable<Player>(arg);
		if (locatable == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		locatable.m_euqipTitleId = value;
		locatable.m_isTitleUsedNickName = value2;
		locatable.m_titleNickName = value3;
		MPEventManager.Instance.AddNewEvent(MPETypes.PlayerTitleChanged);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleZiGunagGeStagePhaseProgressStatus(NetPacket pck)
	{
		pck.Read(out int value);
		pck.Read(out int value2);
		pck.Read(out int _);
		pck.Read(out ulong value4);
		pck.Read(out long value5);
		DungeonInfoItemData.AddDungeonInfo(value, value2, TextMgr.GetText(value4), value5);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShanHeRefreshInfo(NetPacket pck)
	{
		pck.Read(out uint value);
		Dictionary<ShanHeSheJiForm.PlayType, ShanHeSheJiForm.ShanHeChessInfo> dictionary = new Dictionary<ShanHeSheJiForm.PlayType, ShanHeSheJiForm.ShanHeChessInfo>();
		byte b = 0;
		byte b2 = 2;
		while (b < b2)
		{
			ShanHeSheJiForm.ShanHeChessInfo shanHeChessInfo = new ShanHeSheJiForm.ShanHeChessInfo();
			shanHeChessInfo.Load(pck);
			dictionary.Add((ShanHeSheJiForm.PlayType)b, shanHeChessInfo);
			b++;
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.ShanHeSheJi_InfoRefresh, 0uL, value, dictionary);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShanHeShejiTuRefresh(NetPacket pck)
	{
		pck.Read(out uint value);
		MPEventManager.Instance.AddNewEvent(MPETypes.ShanHeSheJi_InfoRefresh_RollCount, 0uL, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetEvilLampGuid(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		EvilLamp.Instance.SetTargetGuid(arg);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGetBattleSoulInfo(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		MPEventManager.Instance.AddNewEvent(MPETypes.BattleSoulInfoChanged, 0uL, value, value2, value3);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleBattleSoulAdd(NetPacket pck)
	{
		pck.Read(out uint value);
		string text = TextMgr.Format(Text4UI.BattleSoulForm_GetSoul, value);
		PromptBoxMgr.Instance.PopBubbleMessage(text);
		ChatInfoManager.Instance.AddChatCache(ChatDef.ChannelType.tServer, ObjGUID.ObjGUID_NULL, TextMgr.GetText4UI(Text4UI.tServer), text);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLifeSkillCostPointChanged(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out uint value4);
		pck.Read(out uint _);
		MPEventManager.Instance.AddNewEvent(MPETypes.LifeSkillRefreshJLandQIValue, 0uL, value, value2, value3, value4);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLifeSkillManufactureUpgrade(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		if (DBMgr.Instance.tblLifeSkillIcon.GetEntry(value).type == 2)
		{
			foreach (LifeGatherSkill value3 in DBMgr.Instance.tblLifeGatherSkill.GetSortTable().Values)
			{
				if (value3.belong == value && value3.level == value2)
				{
					string itemName = TextMgr.GetItemName(value3.produce);
					ChatInfoManager.Instance.AddServerChatMessage(TextMgr.Format(Text4UI.LIFESKILL_VIEW_NEW, itemName));
				}
			}
		}
		else
		{
			foreach (LifeMakingSkill value4 in DBMgr.Instance.tblLifeMakingSkill.GetHashTable().Values)
			{
				if (value4.belong == value && value4.level == value2)
				{
					string itemName2 = TextMgr.GetItemName(value4.produce[0]);
					ChatInfoManager.Instance.AddServerChatMessage(TextMgr.Format(Text4UI.LIFESKILL_VIEW_NEW, itemName2));
				}
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRefreshXueShanLv(NetPacket pck)
	{
		GameState.Instance.ReadOutXueShan(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShiMenStageTime(NetPacket pck)
	{
		pck.Read(out long value);
		pck.Read(out long _);
		DungeonInfoItemData.AddDungeonInfoInversion((ulong)value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShiMenStageClear(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.Close_Shimenmishi_time);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleShowSpellLearn(NetPacket pck)
	{
		GameState.Instance.ReadOutOtherCopy(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLiangShanBossInfo(NetPacket pck)
	{
		List<KeyValuePair<uint, bool>> list = new List<KeyValuePair<uint, bool>>();
		while (!pck.IsReadableEmpty())
		{
			pck.Read(out uint value);
			pck.Read(out bool value2);
			list.Add(new KeyValuePair<uint, bool>(value, value2));
		}
		UIMainLayer.Instance.PushForm("LiangShanBossInfoForm", new FormParamter(list));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateDungeonInfo(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out ulong value4);
		DungeonInfoItemData.AddDungeonInfo(value, value2, value3, value4);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRefreshResourceCarInfo(NetPacket pck)
	{
		GameState.Instance.ReadOutZiYuanMac(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleAddResourceCarInfo(NetPacket pck)
	{
		GameState.Instance.ReadOutADDZiYuanMac(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRemoveResourceCarInfo(NetPacket pck)
	{
		GameState.Instance.ReadOutRemoveZiYuanMac(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDungeonDrawShow(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out ulong value4);
		UIMainLayer.Instance.PushForm("CopyRewardForm", new FormParamter(value, value2, value3, value4));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDungeonDrawUpdate(NetPacket pck)
	{
		pck.Read(out bool value);
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out uint value4);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_CopyReward_UPdate, 0uL, value, arg, value2, value3, value4);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleXlxfBattleInfo(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out uint value4);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_XLXF_ZHANCHANG_Time, 0uL, value, value2, value3, value4);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleXlxfBattleProgress(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out sbyte value3);
		pck.Read(out byte value4);
		pck.Read(out byte value5);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_XLXF_ZHANCHANG_Point, 0uL, value, value2, value3, value4, value5);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleXlxfBattleMystate(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out uint value4);
		pck.Read(out uint value5);
		pck.Read(out uint value6);
		pck.Read(out uint value7);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_XLXF_ZHANCHANG_MyInfo, 0uL, value, value2, value3, value4, value5, value6, value7);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFREASH_ZhanChang_sfxcount, 0uL, value6);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleXlxfBattleStop(NetPacket pck)
	{
		pck.Read(out byte value);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFRESH_XLXF_ZHANCHANG_Win, 0uL, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleXlxfBattleSettle(NetPacket pck)
	{
		ZhanChangData zhanChangData = new ZhanChangData();
		zhanChangData.Read(pck);
		UIMainLayer.Instance.PushForm("ZhanChangRewardForm", new FormParamter(zhanChangData));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePrepareOfflineStall(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		if (arg == Hero.Instance.Guid)
		{
			Hero.Instance.isOffLine = true;
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleStartOfflineStall(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ObjGUID arg2);
		if (AppGame.Instance.m_PlayersDir.ContainsKey(arg))
		{
			LocatableController locatableController = AppGame.Instance.m_PlayersDir[arg];
			locatableController.Guid = arg2;
			AppGame.Instance.m_PlayersDir.Remove(arg);
			AppGame.Instance.m_PlayersDir.Add(arg2, locatableController);
		}
		if (AppGame.Instance.m_Dir.ContainsKey(arg))
		{
			LocatableController locatableController2 = AppGame.Instance.m_Dir[arg];
			locatableController2.Guid = arg2;
			AppGame.Instance.m_Dir.Remove(arg);
			AppGame.Instance.m_Dir.Add(arg2, locatableController2);
		}
		if (arg == Hero.Instance.Guid)
		{
			Hero.Instance.Guid = arg2;
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOfflineReward(NetPacket pck)
	{
		List<KeyValuePair<uint, ulong>> list = new List<KeyValuePair<uint, ulong>>();
		while (!pck.IsReadableEmpty())
		{
			pck.Read(out uint value);
			pck.Read(out ulong value2);
			list.Add(new KeyValuePair<uint, ulong>(value, value2));
		}
		UIMainLayer.Instance.PushForm("OfflineRewardForm", new FormParamter(list));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRefreshTeamMemberStatus(NetPacket pck)
	{
		TeamMgr.Instance.HandleTeamMemberInfo(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTianmenzhenInfo(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTianmenzhenProgress(NetPacket pck)
	{
		MapState.Instance.mTianMenZhenData.zhenYanStatus.Clear();
		pck.Read(out byte value);
		for (int i = 0; i < value; i++)
		{
			pck.Read(out uint value2);
			pck.Read(out byte value3);
			MapState.Instance.mTianMenZhenData.zhenYanStatus.Add(value2, value3);
		}
		pck.Read(out MapState.Instance.mTianMenZhenData.songScores);
		pck.Read(out MapState.Instance.mTianMenZhenData.liaoScores);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTianmenzhenMystate(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTianmenzhenStop(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRefreshZhenyanStatus(NetPacket pck)
	{
		float num = 14f;
		pck.Read(out sbyte value);
		float val = ((float)value + num) / (num * 2f);
		MainWindow.Instance.RefreshTianmenStatus(show: true, val);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleStopZhenyanStatus(NetPacket pck)
	{
		MainWindow.Instance.RefreshTianmenStatus(show: false, 0f);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGongchengzhanInfo(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		DungeonInfoItemData.AddDungeonInfo(0u, 0u, 0u, value + value2);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGongchengzhanProgress(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGongchengzhanMystate(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGongchengzhanStop(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRefreshGczflagStatus(NetPacket pck)
	{
		float num = 210f;
		pck.Read(out uint value);
		pck.Read(out ushort value2);
		float val = (float)(int)value2 / num;
		MainWindow.Instance.RefreshGczStatus(show: true, val, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleStopGczflagStatus(NetPacket pck)
	{
		MainWindow.Instance.RefreshGczStatus(show: false, 0f, 0u);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleLiDaoScoreUpdate(NetPacket pck)
	{
		pck.Read(out uint value);
		MPEventManager.Instance.AddNewEvent(MPETypes.REFREASH_LiaoDI_count, 0uL, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePaySuccess(NetPacket pck)
	{
		pck.Read(out uint value);
		PayShop entry = DBMgr.Instance.tblPayShop.GetEntry(value);
		if (entry != null)
		{
			string text = TextMgr.Format(Text4UI.CZ_YES, entry.buyTextShow);
			AppGame.Instance.m_UnityPlugin.LogEvent("PurchaseSuccess", text);
			MessageManager.Instance.PopSngxMsgBox(text, TextMgr.GetText4UI(Text4UI.Common_Confirm), null);
			MPEventManager.Instance.AddNewEvent(MPETypes.UPDATA_CHEQUE);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSetCastbarName(NetPacket pck)
	{
		pck.Read(out ulong value);
		Castbar.SetCustomName(TextMgr.GetText(value));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUseItemResp(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleDestroyItemResp(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrangeItemsResp(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSwapItemResp(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSplitItemResp(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleEquipItemResp(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUnequipItemResp(NetPacket pck)
	{
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		MPEventManager.Instance.AddNewEvent(MPETypes.SpellInfoRefresh);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCreateItem(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleCreateItemPacket(pck);
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRemoveItem(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleRemoveItemPacket(pck);
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateItem(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleUpdateItemPacket(pck);
		MPEventManager.Instance.AddNewEvent(MPETypes.OnItemHandler);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleReplaceItem(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleReplaceItemPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSwapItem(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleSwapItemPacket(pck);
		MPEventManager.Instance.AddNewEvent(new MPEventArgs
		{
			Type = MPETypes.OnItemHandler
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleArrangeItems(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleArrangeItemsPacket(pck);
		MPEventManager.Instance.AddNewEvent(new MPEventArgs
		{
			Type = MPETypes.OnItemHandler
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleAddItemCount(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleAddItemCountPacket(pck);
		MPEventManager.Instance.AddNewEvent(new MPEventArgs
		{
			Type = MPETypes.OnItemHandler
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSubItemCount(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleSubItemCountPacket(pck);
		MPEventManager.Instance.AddNewEvent(new MPEventArgs
		{
			Type = MPETypes.OnItemHandler
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateItemStrargs(NetPacket pck)
	{
		Hero.Instance.GetItemStorage().HandleUpdateItemStrArgsPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGetItemPopmsg(NetPacket pck)
	{
		while (!pck.IsReadableEmpty())
		{
			inst_item_prop inst_item_prop2 = new inst_item_prop();
			inst_item_prop2.Load(pck);
			if (inst_item_prop2.itemTypeID > 100)
			{
				string text = TextMgr.Format(Text4UI.ItemGetPopMsg, inst_item_prop2.itemCount, TextMgr.GetItemName(inst_item_prop2.itemTypeID));
				PromptBoxMgr.Instance.PopBubbleMessage(text, bIsDiscardSame: false);
				ChatInfoManager.Instance.AddServerChatMessage(TextMgr.Format(Text4UI.NpcPhysicalExchange_Text_7, TextMgr.GetItemName(inst_item_prop2.itemTypeID), inst_item_prop2.itemCount));
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGetCurrencyPopmsg(NetPacket pck)
	{
		pck.Read(out byte value);
		pck.Read(out ulong value2);
		switch (value)
		{
		case 7:
		{
			string text = StringBuilderManager.Concat(TextMgr.GetText4UI(Text4UI.PrestigePopMsg), "  ", value2.ToString());
			ChatInfoManager.Instance.AddServerChatMessage(text);
			PromptBoxMgr.Instance.PopExpBoxBottom(ColorTools.GetStringWithColor(ColorType.Text_Blue, text));
			break;
		}
		case 1:
		{
			string text = TextMgr.Format(Text4UI.CurrencyGetPopMsg, value2, TextMgr.GetCurrencyTypeName(value));
			PromptBoxMgr.Instance.PopExpBoxBottom(text);
			text = StringBuilderManager.Concat(TextMgr.GetText4UI(Text4UI.TextGet), "  ", GameTools.MoneyFormatAllString((long)value2));
			ChatInfoManager.Instance.AddServerChatMessage(text);
			break;
		}
		case 45:
		{
			string text = TextMgr.Format(Text4UI.CurrencyGetPopMsg, value2, TextMgr.GetText4UI(Text4UI.OfficialCareer_Form_23));
			string str2 = TextMgr.Format(Text4UI.ItemGetPopMsg_Text, TextMgr.GetText4UI(Text4UI.OfficialCareer_Form_23), value2.ToString());
			PromptBoxMgr.Instance.PopExpBoxBottom(text);
			ChatInfoManager.Instance.AddServerChatMessage(str2);
			break;
		}
		case 44:
		{
			string text;
			string str;
			switch (Hero.Instance.GetS32Value(30u))
			{
			case 1:
				text = TextMgr.Format(Text4UI.CurrencyGetPopMsg, value2, TextMgr.GetText4UI(Text4UI.XLXF_ZHANCHANG_SJUNGONG));
				str = TextMgr.Format(Text4UI.ItemGetPopMsg_Text, TextMgr.GetText4UI(Text4UI.XLXF_ZHANCHANG_SJUNGONG), value2.ToString());
				break;
			case 2:
				text = TextMgr.Format(Text4UI.CurrencyGetPopMsg, value2, TextMgr.GetText4UI(Text4UI.XLXF_ZHANCHANG_LJUNGONG));
				str = TextMgr.Format(Text4UI.ItemGetPopMsg_Text, TextMgr.GetText4UI(Text4UI.XLXF_ZHANCHANG_LJUNGONG), value2.ToString());
				break;
			default:
				text = TextMgr.Format(Text4UI.CurrencyGetPopMsg, value2, TextMgr.GetText4UI(Text4UI.XLXF_ZHANCHANG_JUNGONG));
				str = TextMgr.Format(Text4UI.ItemGetPopMsg_Text, TextMgr.GetText4UI(Text4UI.XLXF_ZHANCHANG_JUNGONG), value2.ToString());
				break;
			}
			PromptBoxMgr.Instance.PopExpBoxBottom(text);
			ChatInfoManager.Instance.AddServerChatMessage(str);
			break;
		}
		default:
		{
			string text = TextMgr.Format(Text4UI.CurrencyGetPopMsg, value2, TextMgr.GetCurrencyTypeName(value));
			PromptBoxMgr.Instance.PopExpBoxBottom(text);
			ChatInfoManager.Instance.AddServerChatMessage(TextMgr.Format(Text4UI.ItemGetPopMsg_Text, TextMgr.GetCurrencyTypeName(value), value2.ToString()));
			break;
		}
		}
		PrestigeDataManager.Instance.GetCurrencyPopmsg((CurrencyType)value, value2);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGetExpPopmsg(NetPacket pck)
	{
		pck.Read(out ulong value);
		List<uint> u32Vals = DataManager.GetGlobalValue(global_value_Id.SpecialShowMoneyType).u32Vals;
		string text = TextMgr.Format(Text4UI.ExpGetPopMsg, value);
		if (u32Vals.Contains(1u))
		{
			PromptBoxMgr.Instance.PopExpBoxBottom(value);
		}
		else
		{
			PromptBoxMgr.Instance.PopBubbleMessage(text);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleGetBattleScorePopmsg(NetPacket pck)
	{
		pck.Read(out ulong value);
		PromptBoxMgr.Instance.PopExpBoxBottom("[c][BA62D8] " + TextMgr.GetText4UI(Text4UI.JinMengDescInfo1) + "+" + value + "[-][/c]");
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRemoveItemPopmsg(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		ChatInfoManager.Instance.AddServerChatMessage(TextMgr.Format(Text4UI.NpcPhysicalExchange_Text_6, TextMgr.GetItemName(value), value2));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCostCurrencyPopmsg(NetPacket pck)
	{
		pck.Read(out byte value);
		pck.Read(out ulong value2);
		if (value == 1)
		{
			string str = StringBuilderManager.Concat(TextMgr.GetText4UI(Text4UI.ItemGetPopMsg_Text_1), "  ", GameTools.MoneyFormatAllString((long)value2));
			ChatInfoManager.Instance.AddServerChatMessage(str);
		}
		else
		{
			ChatInfoManager.Instance.AddServerChatMessage(StringBuilderManager.Format(TextMgr.GetText4UI(Text4UI.NpcPhysicalExchange_Text_6), TextMgr.GetCurrencyTypeName(value), value2));
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMeltingSuccess(NetPacket pck)
	{
		PromptBoxMgr.Instance.PopBubbleMessage(TextMgr.GetText4UI(Text4UI.Bag_Sell) + TextMgr.GetText4UI(Text4UI.Common_Success));
		MPEventManager.Instance.AddNewEvent(new MPEventArgs
		{
			Type = MPETypes.OnItemHandler
		});
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleItemReloadequip(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			controller.GetLocatable<Player>().LoadAllEquipItems(pck);
			controller.ResetAppearce();
		}
		UnitIcon2DManager.Instance.RefereshAllUnitIcon();
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMovePathStart(NetPacket pck)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			pck.Read(out uint _);
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			Player locatable = controller.GetLocatable<Player>();
			locatable.RelocateNetTransform(controller.PositionReal, controller.DirectionReal);
			locatable.GetPathMoveComponent().StartMoveFromNavPath4Player(pck);
			locatable.GetPathMoveComponent().StartMove4Net(arg2, arg3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMovePathSync(NetPacket pck)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Player locatable = AppGame.Instance.GetLocatable<Player>(arg);
		if (locatable != null)
		{
			pck.Read(out uint _);
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			pck.Read(out uint value2);
			locatable.GetPathMoveComponent().SyncMove4Net(arg2, arg3, value2);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMovePathStop(NetPacket pck)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			Player locatable = controller.GetLocatable<Player>();
			if (locatable != null)
			{
				pck.Read(out uint _);
				pck.Read(out Vector3 arg2);
				pck.Read(out Vector3 arg3);
				locatable.GetPathMoveComponent().StopMove4Net(arg2, arg3);
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMoveFly(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			pck.Read(out int value);
			pck.Read(out int value2);
			controller.RemotePlayer.EnterFlyingState((PlayerFlyState)value, (PlayerFlySubState)value2);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMoveTurn(NetPacket pck)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			pck.Read(out uint _);
			pck.Read(out float value2);
			controller.SetDirection(Quaternion.AngleAxis(value2, Vector3.up), isImmi: true);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMoveSync(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			pck.Read(out uint _);
			NetworkTransform networkTransform = new NetworkTransform();
			networkTransform.FromNetPacket(pck);
			pck.Read(out bool value2);
			controller.RemotePlayer.PredictMove(networkTransform, value2);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMoveStop(NetPacket pck)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		PlayerController controller = AppGame.Instance.GetController<PlayerController>(arg);
		if (controller != null)
		{
			pck.Read(out uint _);
			NetworkPosition networkPosition = default(NetworkPosition);
			networkPosition.FromNetPacket(pck);
			pck.Read(out bool value2);
			controller.RemotePlayer.NetEndMove(networkPosition.position, networkPosition.angleY, value2);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleMoveSpeedSync(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out float value3);
		MoveProver.Instance.SyncMoveSpeed(value, value3);
		Hero.Instance.Controller.m_MovementComponent.RefreshSpeed(value3);
		GameSession.Instance.SendMoveSpeedSyncResp(value, value2);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingGetGroupResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingGetListResp(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out uint value2);
		GameState.Instance.m_OperatingActivityDic.Clear();
		for (int i = 0; i < value2; i++)
		{
			OperatingData operatingData = new OperatingData();
			operatingData.BasePacketTo(pck);
			GameState.Instance.m_OperatingActivityDic.Add(operatingData.uniqueKey, operatingData);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingGetDetailResp(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		if (value2 == 0 && GameState.Instance.m_OperatingActivityDic.TryGetValue(value, out var value3))
		{
			value3.DetailPacketTo(pck);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingGetShortHotResp(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		if (value2 == 0 && !pck.IsReadableEmpty() && GameState.Instance.m_OperatingActivityDic.TryGetValue(value, out var value3))
		{
			value3.ShortHotPacketTo(pck);
			GameSession.Instance.SendOperatingGetDetail(value);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingQueryShortHotResp(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint _);
		if (GameState.Instance.m_OperatingActivityDic.TryGetValue(value, out var value3))
		{
			value3.ShortHotPacketTo(pck);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingQueryDetailResp(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		GameState.Instance.CleanOperatingCache();
		if (value2 == 0 && !pck.IsReadableEmpty() && GameState.Instance.m_OperatingActivityDic.TryGetValue(value, out var value3))
		{
			uint nType = value3.m_pProto.nType;
			if (nType != 8)
			{
				if (nType == 9)
				{
					pck.Read(out GameState.Instance.OperatingSelfRankVal);
					while (!pck.IsReadableEmpty())
					{
						OperatingRankItem operatingRankItem = new OperatingRankItem();
						pck.Read(out operatingRankItem.playerId);
						pck.Read(out operatingRankItem.playerName);
						pck.Read(out operatingRankItem.rankData);
						GameState.Instance.m_OperatingRankList.Add(operatingRankItem);
					}
				}
			}
			else
			{
				while (!pck.IsReadableEmpty())
				{
					pck.Read(out ushort value4);
					pck.Read(out uint value5);
					GameState.Instance.m_OperatingFinishConditionDic.Add(value4, value5);
				}
				GameState.Instance.m_OperatingFinishConditionDic.Add(2, (uint)Hero.Instance.Level);
				GameState.Instance.m_OperatingFinishConditionDic.Add(3, (uint)Hero.Instance.m_Fighting);
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingBuyResp(NetPacket pck)
	{
		pck.Read(out ulong _);
		pck.Read(out uint _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingBuyRespContinue(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		if (value2 == 0 && GameState.Instance.m_OperatingActivityDic.TryGetValue(value, out var value3))
		{
			if (value3.m_pProto.nType == 7 && value3.m_pProto.nUIType == 1)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.OperateActivity_Text81);
			}
			else
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.OperateActivity_Text68);
			}
			if (value3.m_pProto.nGroup != 3)
			{
				return SessionHandleStatus.SessionHandleSuccess;
			}
			UIMainLayer.Instance.PushForm("jx_RewardShowView", new FormParamter(value));
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingGetRewardResp(NetPacket pck)
	{
		pck.Read(out ulong _);
		pck.Read(out uint _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingGetRewardRespContinue(NetPacket pck)
	{
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		if (value2 == 0 && GameState.Instance.m_OperatingActivityDic.TryGetValue(value, out var value3))
		{
			if (value3.m_pProto.nGroup != 3)
			{
				return SessionHandleStatus.SessionHandleSuccess;
			}
			UIMainLayer.Instance.PushForm("jx_RewardShowView", new FormParamter(value));
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingDetailDirty(NetPacket pck)
	{
		pck.Read(out ulong _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleOperatingListDirty(NetPacket pck)
	{
		GameSession.Instance.SendOperatingGetList(-1);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleCreateQuest(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleCreateQuestPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleRemoveQuest(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleRemoveQuestPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateQuest(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleUpdateQuestPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSubmitQuest(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleSubmitQuestPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleQuestFinish(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleQuestFinishPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleQuestFailed(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleQuestFailedPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleQuestHide(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleQuestHidePacket(pck);
		MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_REFRESH);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateQuestArgs(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleUpdateQuestArgsPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateQuestStrargs(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleUpdateQuestStrArgsPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateQuestExpireTime(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleUpdateQuestExpireTime(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateQuestPrototype(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleUpdateQuestPrototypePacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleUpdateQuestWatchStatus(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleUpdateQuestWatchStatusPacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleChangeQuestPrototype(NetPacket pck)
	{
		Hero.Instance.GetQuestStorage().HandleChangeQuestPrototypePacket(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleTeleportOpenDialogue(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		if (AppGame.Instance.m_CreatureDir.TryGetValue(arg, out var value))
		{
			Creature locatable = value.GetLocatable<Creature>();
			List<npc_function> npcFuncByNpcProtoID = jx_NpcFuncMgr.Instance.GetNpcFuncByNpcProtoID(locatable.GetProto().charTypeId);
			UIMainLayer.Instance.PushForm("NpcTeleportForm", new FormParamter(arg, npcFuncByNpcProtoID[0].Id));
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayUiSfx(NetPacket pck)
	{
		pck.Read(out uint _);
		pck.Read(out bool _);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayDialogue(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out uint value2);
		DialogueForm.StartDialogue(value2, value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayPrompt(NetPacket pck)
	{
		pck.Read(out uint value);
		string arg = FormatArgs.NetPacket_Format(FormatArgs.I18N_StrID(value), pck);
		UIMainLayer.Instance.PushForm("ActivityInsideQueryForm", new FormParamter(arg));
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayBubble(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ulong value);
		pck.Read(out float value2);
		LocatableController controller = AppGame.Instance.GetController<LocatableController>(arg);
		if (controller != null)
		{
			string text = DBMgr.Instance.GetText(value);
			if (!pck.IsReadableEmpty())
			{
				text = FormatArgs.NetPacket_Format(text, pck);
			}
			controller.ShowBubble(text, value2);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlayTips(NetPacket pck)
	{
		pck.Read(out InstGUID arg);
		pck.Read(out uint value);
		pck.Read(out uint value2);
		if (arg != InstGUID.InstGUID_NULL && arg.MAPID != GameState.Instance.MAPID)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		string text = DBMgr.Instance.GetText(value);
		if (!pck.IsReadableEmpty())
		{
			text = FormatArgs.NetPacket_Format(text, pck);
		}
		if (!string.IsNullOrEmpty(text))
		{
			if (text.Contains("%s"))
			{
				PromptBoxMgr.Instance.SpecialPopPromptMsgBox(text, value2);
			}
			else
			{
				if (value2 == 0)
				{
					value2 = 3u;
				}
				PromptBoxMgr.Instance.PopNoticeMessage(text, value2);
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandlePlaySfx(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out float value);
		pck.Read(out string value2);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			SfxMgr.PlaySfx(value2, controller.gameObject, value);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleQueryAllLearnedSpellsResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSwitchOnLongStandingSpell(NetPacket pck)
	{
		pck.Read(out uint value);
		MapState.Instance.SwitchOnSpellStatus(value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSwitchOffLongStandingSpell(NetPacket pck)
	{
		pck.Read(out uint value);
		MapState.Instance.SwitchOffSpellStatus(value);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellCastResp(NetPacket pck)
	{
		pck.Read(out uint value);
		pck.Read(out ulong value2);
		pck.Read(out int value3);
		if (SpellCasting.Instance.getFgSpellSN() == value)
		{
			SpellCasting.Instance.SetFgSpellSN(0u);
			Hero.Instance.SitSpellInstGuid = value2;
		}
		if (value3 != 0)
		{
			GameSession.Instance.ShowErrorCode(value3, pck);
			Hero.Instance.Controller.OnSpellCastStoped(value, value2, isCanceled: true, SpellInterruptBy.None);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncAllSpellSlots(NetPacket pck)
	{
		SpellState.Instance.LoadAllSpellEquipInfos(pck);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSyncAllExtraSpellInfos(NetPacket pck)
	{
		Hero.Instance.m_skillbyflagsList = new List<SpellData>();
		while (!pck.IsReadableEmpty())
		{
			SpellData spellData = new SpellData();
			pck.Read(out uint value);
			pck.Read(out uint value2);
			pck.Read(out uint value3);
			spellData.id = value;
			spellData.level = value2;
			spellData.flags = value3;
			Hero.Instance.m_skillbyflagsList.Add(spellData);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellInterruptResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSkipChannelResp(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncChant(NetPacket pck)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out Vector3 arg2);
		pck.Read(out Vector3 arg3);
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out ObjGUID arg4);
		pck.Read(out Vector3 arg5);
		pck.Read(out uint value4);
		pck.Read(out int value5);
		pck.Read(out uint value6);
		pck.Read(out int value7);
		pck.Read(out float value8);
		SpellExhibitionMgr.Instance.SetSpellData(arg, arg2, arg3, value, value2, value3, arg4, arg5, value4, value5, value6, value7, value8, SpellStageType.Chant);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncChannel(NetPacket pck)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out Vector3 arg2);
		pck.Read(out Vector3 arg3);
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out ObjGUID arg4);
		pck.Read(out Vector3 arg5);
		pck.Read(out uint value4);
		pck.Read(out int value5);
		pck.Read(out uint value6);
		pck.Read(out int value7);
		pck.Read(out float value8);
		SpellExhibitionMgr.Instance.SetSpellData(arg, arg2, arg3, value, value2, value3, arg4, arg5, value4, value5, value6, value7, value8, SpellStageType.Channel);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncCast(NetPacket pck)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out Vector3 arg2);
		pck.Read(out Vector3 arg3);
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out ObjGUID arg4);
		pck.Read(out Vector3 arg5);
		pck.Read(out uint value4);
		pck.Read(out int value5);
		pck.Read(out uint value6);
		pck.Read(out int value7);
		pck.Read(out float value8);
		SpellExhibitionMgr.Instance.SetSpellData(arg, arg2, arg3, value, value2, value3, arg4, arg5, value4, value5, value6, value7, value8, SpellStageType.Cast);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncCleanup(NetPacket pck)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out Vector3 arg2);
		pck.Read(out Vector3 arg3);
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out ObjGUID arg4);
		pck.Read(out Vector3 arg5);
		pck.Read(out uint value4);
		pck.Read(out int value5);
		pck.Read(out uint value6);
		pck.Read(out int value7);
		pck.Read(out float value8);
		SpellExhibitionMgr.Instance.SetSpellData(arg, arg2, arg3, value, value2, value3, arg4, arg5, value4, value5, value6, value7, value8, SpellStageType.Cleanup);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncStop(NetPacket pck)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out Vector3 arg2);
		pck.Read(out Vector3 arg3);
		pck.Read(out ulong value);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out ObjGUID arg4);
		pck.Read(out Vector3 arg5);
		pck.Read(out uint value4);
		pck.Read(out int value5);
		pck.Read(out bool value6);
		pck.Read(out int value7);
		SpellExhibitionMgr.SpellStop(arg, arg2, arg3, value, value2, value3, arg4, arg5, value4, value5, value6, (SpellInterruptBy)value7);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellCooldown(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		if (arg == Hero.Instance.Guid)
		{
			pck.Read(out uint value);
			pck.Read(out uint value2);
			SpellCooldownInfo spellCooldownInfo = default(SpellCooldownInfo);
			spellCooldownInfo.Load(pck);
			CoolDownMgr.Instance.AddCoolDown(value, value2, spellCooldownInfo);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellRemoveCooldown(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		if (arg == Hero.Instance.Guid)
		{
			pck.Read(out uint value);
			pck.Read(out uint value2);
			CoolDownMgr.Instance.RemoveCoolDown(value, value2);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellReplace(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		if (arg == Hero.Instance.Guid)
		{
			pck.Read(out uint _);
			pck.Read(out uint _);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellRemoveReplace(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellModifier(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out uint value);
			SpellModifierInfo spellModifierInfo = new SpellModifierInfo();
			spellModifierInfo.Load(pck);
			locatable.AddSpellModifier(value, spellModifierInfo);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncBuffInfo(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			pck.Read(out bool value);
			pck.Read(out uint value2);
			Unit locatable = controller.GetLocatable<Unit>();
			if (value)
			{
				BuffDataInfo buffDataInfo = new BuffDataInfo();
				buffDataInfo.FromPacket(pck);
				locatable.AddBuffDataInfo(value2, buffDataInfo);
			}
			else
			{
				locatable.RemoveBuffDataInfo(value2, out var _);
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncBuffTime(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			pck.Read(out uint value);
			pck.Read(out bool _);
			pck.Read(out ulong value3);
			controller.GetLocatable<Unit>().UpdateBuffTime(value, value3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellSyncBuffExtra(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			pck.Read(out uint value);
			controller.GetLocatable<Unit>().UpdateBuffExtra(value, pck);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleChainAroundDamageAddEnemy(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			controller.GetLocatable<Unit>().UpdateChainBuffExtra(value, pck, arg);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleChainAroundDamageRemoveEnemy(NetPacket pck)
	{
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellStartAnimMove(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			locatable.GetAnimMoveComponent().ReadFromCreatePacket(pck);
			locatable.GetPathMoveComponent().StopMove4Control();
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellStopAnimMove(NetPacket pck)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		Unit locatable = AppGame.Instance.GetLocatable<Unit>(arg);
		if (locatable != null)
		{
			pck.Read(out Vector3 arg2);
			pck.Read(out Vector3 arg3);
			locatable.GetAnimMoveComponent().StopAnim4Net(arg2, arg3);
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellMissileStart(NetPacket pck)
	{
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out ObjGUID arg);
		pck.Read(out ulong _);
		pck.Read(out uint value2);
		pck.Read(out uint value3);
		pck.Read(out byte value4);
		pck.Read(out byte value5);
		pck.Read(out uint value6);
		pck.Read(out uint value7);
		pck.Read(out uint value8);
		pck.Read(out ObjGUID arg2);
		pck.Read(out Vector3 arg3);
		pck.Read(out Vector3 arg4);
		if (ObjectDef.IS_KIND_OF(arg.TID, 11u) && arg != Hero.Instance.Guid && GameSettingMgr.Instance.IsHideOtherPlayerEff())
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		if (ObjectDef.IS_KIND_OF(arg.TID, 10u) && GameSettingMgr.Instance.IsHideMonsterEff())
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		SpellMissileInfo subSpellMissileInfo = SpellDef.GetSubSpellMissileInfo(value2, value3, value8);
		if (subSpellMissileInfo == null)
		{
			return SessionHandleStatus.SessionHandleSuccess;
		}
		SpellMissileInfo.Missile missileProto = subSpellMissileInfo.spellMissiles[value4].instMissiles[value5];
		switch ((SpellMissileType)value6)
		{
		case SpellMissileType.FollowMulti:
			while (!pck.IsReadableEmpty())
			{
				pck.Read(out arg2);
				Hero.Instance.Controller.m_spellEffectComponent.AddMissileSpellEffect(missileProto, arg2, value5, 0f, arg3, arg4);
			}
			break;
		case SpellMissileType.FollowOne:
		{
			LocatableController locatableController3 = AppGame.Instance.GetLocatableController(arg2);
			if (locatableController3 != null)
			{
				Hero.Instance.Controller.m_spellEffectComponent.PlayFollowOneEffect(missileProto, arg3, arg4, locatableController3.PositionReal, 0f);
			}
			break;
		}
		case SpellMissileType.MultiStageAttackPosition:
			Hero.Instance.Controller.m_spellEffectComponent.PlayMultiStageAttackEffect(missileProto, arg3, arg4, arg2);
			break;
		case SpellMissileType.Line:
		{
			LocatableController locatableController2 = AppGame.Instance.GetLocatableController(arg);
			if (locatableController2 != null)
			{
				Hero.Instance.Controller.m_spellEffectComponent.AddLineMissileSpellEffect(value2, missileProto, value7, arg3, arg4, isBackLine: false, 0f, locatableController2.m_MeshObject.transform.up, locatableController2);
				if (AutoState.Instance.IsSprintSkillID(value2))
				{
					(locatableController2 as UnitController).m_AnimationComponent.EnterState(STATE_ID.Run);
				}
			}
			break;
		}
		case SpellMissileType.BackLine:
		{
			LocatableController locatableController = AppGame.Instance.GetLocatableController(arg);
			if (locatableController != null)
			{
				Hero.Instance.Controller.m_spellEffectComponent.AddLineMissileSpellEffect(value2, missileProto, value7, arg3, arg4, isBackLine: true, 0f, locatableController.m_MeshObject.transform.up, locatableController);
			}
			break;
		}
		case SpellMissileType.SpellMissileRandLine:
			Hero.Instance.Controller.m_spellEffectComponent.AddSpellMissileRandLineSFX(pck, missileProto, value7, arg3, arg4);
			break;
		default:
			Hero.Instance.Controller.m_spellEffectComponent.AddDefaultMissileSpellEffect(missileProto, arg3, arg4);
			break;
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellMissileStop(NetPacket pck)
	{
		pck.Read(out ObjGUID _);
		pck.Read(out ulong _);
		pck.Read(out uint _);
		pck.Read(out uint _);
		pck.Read(out byte _);
		pck.Read(out byte _);
		pck.Read(out uint value6);
		pck.Read(out uint _);
		pck.Read(out uint _);
		SpellMissileType spellMissileType = (SpellMissileType)value6;
		_ = 100;
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellMissileDisappear(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out ulong _);
		pck.Read(out uint value2);
		pck.Read(out uint _);
		pck.Read(out byte _);
		pck.Read(out byte _);
		pck.Read(out uint value6);
		pck.Read(out uint value7);
		pck.Read(out uint _);
		UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
		if (controller != null)
		{
			switch ((SpellMissileType)value6)
			{
			case SpellMissileType.Line:
				controller.m_spellEffectComponent.RemoveMissileSfx(value7, 0u);
				if (AutoState.Instance.IsSprintSkillID(value2))
				{
					controller.m_AnimationComponent.EnterState(STATE_ID.Normal_Stand);
				}
				break;
			case SpellMissileType.SpellMissileRandLine:
			{
				pck.Read(out uint value9);
				controller.m_spellEffectComponent.RemoveMissileSfx(value7, value9);
				break;
			}
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellQinggongQuery(NetPacket pck, RPCReqMetaInfo info)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		pck.Read(out Vector3 arg);
		pck.Read(out Vector3 arg2);
		pck.Read(out float value);
		Vector3 targetPosition = arg + arg2 * value;
		int navAreaMask = Hero.Instance.NavAreaMask;
		NavMeshExtensions.Raycast_safe(arg, ref targetPosition, navAreaMask | 0x8000);
		NavMeshHit val = default(NavMeshHit);
		Vector3 v;
		if (NavMesh.SamplePosition(targetPosition, ref val, 1f, navAreaMask))
		{
			v = targetPosition - ((NavMeshHit)(ref val)).position;
			if (vector3f.Is2DZero(in v))
			{
				goto IL_00a0;
			}
		}
		NavMeshExtensions.Raycast_safe(arg, ref targetPosition, navAreaMask);
		if (NavMesh.SamplePosition(targetPosition, ref val, 1f, navAreaMask))
		{
			v = targetPosition - ((NavMeshHit)(ref val)).position;
			if (vector3f.Is2DZero(in v))
			{
				goto IL_00a0;
			}
		}
		targetPosition = arg;
		goto IL_00a0;
		IL_00a0:
		NetPacket netPacket = NetPacket.New();
		v = targetPosition - arg;
		netPacket.Write(((Vector3)(ref v)).magnitude);
		GameSession.Instance.RPCReplyAndDropNetPacket(netPacket, info.sn);
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleBiyuefeixingqiangSprint(NetPacket pck)
	{
		pck.Read(out bool value);
		Hero.Instance.Controller.bBiyueSpellMove = value;
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleQiuhaomingcha(NetPacket pck)
	{
		pck.Read(out bool value);
		if (value)
		{
			pck.Read(out gVars.trapVisibleRange);
			Utils.ResizeList(ref gVars.trapVisibleIds, 0);
			while (!pck.IsReadableEmpty())
			{
				pck.Read(out uint value2);
				gVars.trapVisibleIds.Add(value2);
			}
			if (gVars.trapVisibleRoutine == null)
			{
				gVars.trapVisibleRoutine = DelayRoutine.Instance.AddLoop(0.2f, delegate
				{
					foreach (KeyValuePair<ObjGUID, AuraObjectController> item in AppGame.Instance.m_TrapsDir)
					{
						AuraObjectController value4 = item.Value;
						switch (value4.IsTrapVisible())
						{
						case -1:
							value4.Hide();
							break;
						case 1:
							value4.Show();
							break;
						}
					}
				});
			}
		}
		else
		{
			if (gVars.trapVisibleRoutine != null)
			{
				DelayRoutine.Instance.Stop(gVars.trapVisibleRoutine);
				gVars.trapVisibleRoutine = null;
			}
			foreach (KeyValuePair<ObjGUID, AuraObjectController> item2 in AppGame.Instance.m_TrapsDir)
			{
				AuraObjectController value3 = item2.Value;
				switch (value3.IsTrapVisible())
				{
				case -1:
					value3.Hide();
					break;
				case 1:
					value3.Show();
					break;
				}
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	private SessionHandleStatus HandleSpellMissileSubskill(NetPacket pck)
	{
		pck.Read(out ObjGUID arg);
		pck.Read(out uint value);
		pck.Read(out uint value2);
		pck.Read(out int value3);
		if (value3 > 0)
		{
			UnitController controller = AppGame.Instance.GetController<UnitController>(arg);
			if (controller != null)
			{
				UnitIcon2DManager.Instance.GetUnitIcon2D(controller)?.SetSubSkillText(value, value2, value3);
			}
		}
		return SessionHandleStatus.SessionHandleSuccess;
	}

	public void InitPacketHandlerTable()
	{
		handlers_[2] = HandleHello;
		handlers_[4] = HandlePong;
		handlers_[5] = HandleSyncTime;
		handlers_[6] = HandleSyncMoveTime;
		handlers_[8] = HandleSetChannelType;
		handlers_[9] = HandleSetLangType;
		handlers_[10] = HandleTransError;
		handlers_[11] = HandleError;
		handlers_[12] = HandleKick;
		handlers_[18] = HandleSwitchDbTable;
		handlers_[19] = HandleSetDbfileMode;
		handlers_[23] = HandleMmorpgLoginResp;
		handlers_[28] = HandleCharacterCreateResp;
		handlers_[30] = HandleCharacterDeleteResp;
		handlers_[32] = HandleCharacterListResp;
		handlers_[34] = HandleCharacterLoginResp;
		handlers_[36] = HandleCharacterLogoutResp;
		handlers_[37] = HandleCharacterQueue;
		handlers_[41] = HandleRpcInvokeResp;
		handlers_[42] = HandlePlayerEnterMap;
		handlers_[43] = HandlePlayerLeaveMap;
		handlers_[44] = HandlePlayerLoadMap;
		handlers_[47] = HandleMovePathStart;
		handlers_[48] = HandleMovePathSync;
		handlers_[49] = HandleMovePathStop;
		handlers_[50] = HandleMoveFly;
		handlers_[51] = HandleMoveTurn;
		handlers_[52] = HandleMoveSync;
		handlers_[53] = HandleMoveStop;
		handlers_[56] = HandleMoveSpeedSync;
		handlers_[58] = HandleMinimapNew;
		handlers_[59] = HandleMinimapAdd;
		handlers_[60] = HandleMinimapMove;
		handlers_[61] = HandleMinimapRemove;
		handlers_[62] = HandleMinimapReplace;
		handlers_[63] = HandleObjectFace;
		handlers_[64] = HandleObjectRelocate;
		handlers_[65] = HandleLobjChangeModel;
		handlers_[66] = HandleUnitChangePrototype;
		handlers_[67] = HandleSobjChangePrototype;
		handlers_[68] = HandleChangeSlogan;
		handlers_[69] = HandleRename;
		handlers_[71] = HandlePlayerRenameResp;
		handlers_[73] = HandleChatMessage;
		handlers_[74] = HandleSystemMessage;
		handlers_[75] = HandleDesignMessage;
		handlers_[76] = HandleGmMessage;
		handlers_[77] = HandleChatMessageRep;
		handlers_[78] = HandleWriteLog;
		handlers_[80] = HandleMail;
		handlers_[81] = HandleNewPlayer;
		handlers_[82] = HandleCreateObject;
		handlers_[83] = HandleRemoveObject;
		handlers_[84] = HandleValue32Update;
		handlers_[85] = HandleValue64Update;
		handlers_[86] = HandleOneValue32Update;
		handlers_[87] = HandleOneValue64Update;
		handlers_[89] = HandleUseItemResp;
		handlers_[91] = HandleDestroyItemResp;
		handlers_[93] = HandleArrangeItemsResp;
		handlers_[95] = HandleSwapItemResp;
		handlers_[97] = HandleSplitItemResp;
		handlers_[99] = HandleEquipItemResp;
		handlers_[101] = HandleUnequipItemResp;
		handlers_[102] = HandleCreateItem;
		handlers_[103] = HandleRemoveItem;
		handlers_[104] = HandleUpdateItem;
		handlers_[105] = HandleReplaceItem;
		handlers_[106] = HandleSwapItem;
		handlers_[107] = HandleArrangeItems;
		handlers_[108] = HandleAddItemCount;
		handlers_[109] = HandleSubItemCount;
		handlers_[113] = HandleUpdateItemStrargs;
		handlers_[114] = HandleGetItemPopmsg;
		handlers_[115] = HandleGetCurrencyPopmsg;
		handlers_[116] = HandleGetExpPopmsg;
		handlers_[117] = HandleGetBattleScorePopmsg;
		handlers_[118] = HandleRemoveItemPopmsg;
		handlers_[119] = HandleCostCurrencyPopmsg;
		handlers_[120] = HandleAddObstacles;
		handlers_[121] = HandleRemoveObstacle;
		handlers_[127] = HandleCreateQuest;
		handlers_[128] = HandleRemoveQuest;
		handlers_[129] = HandleUpdateQuest;
		handlers_[130] = HandleSubmitQuest;
		handlers_[131] = HandleQuestFinish;
		handlers_[132] = HandleQuestFailed;
		handlers_[133] = HandleQuestHide;
		handlers_[134] = HandleUpdateQuestArgs;
		handlers_[135] = HandleUpdateQuestStrargs;
		handlers_[136] = HandleUpdateQuestPrototype;
		handlers_[137] = HandleUpdateQuestWatchStatus;
		handlers_[138] = HandleUpdateQuestExpireTime;
		handlers_[139] = HandleChangeQuestPrototype;
		handlers_[154] = HandleTeleportOpenDialogue;
		handlers_[166] = HandleSyncMaster;
		handlers_[167] = HandleSyncAttach;
		handlers_[169] = HandleChangeTarget;
		handlers_[170] = HandleCombatStatus;
		handlers_[171] = HandleUnitDead;
		handlers_[172] = HandleUnitRevive;
		handlers_[173] = HandleUnitAffect;
		handlers_[174] = HandleUnitStrike;
		handlers_[175] = HandleUnitFlushStrike;
		handlers_[176] = HandleUnitHurt;
		handlers_[177] = HandleUnitLoseHp;
		handlers_[178] = HandleUnitTreatHp;
		handlers_[179] = HandleUnitResistState;
		handlers_[180] = HandlePlayerRefreshPvpStatus;
		handlers_[182] = HandleQueryAllLearnedSpellsResp;
		handlers_[183] = HandleSwitchOnLongStandingSpell;
		handlers_[184] = HandleSwitchOffLongStandingSpell;
		handlers_[185] = HandleSyncAllSpellSlots;
		handlers_[186] = HandleSyncAllExtraSpellInfos;
		handlers_[188] = HandleSpellCastResp;
		handlers_[190] = HandleSpellInterruptResp;
		handlers_[192] = HandleSpellSkipChannelResp;
		handlers_[193] = HandleSpellSyncChant;
		handlers_[194] = HandleSpellSyncChannel;
		handlers_[195] = HandleSpellSyncCast;
		handlers_[196] = HandleSpellSyncCleanup;
		handlers_[197] = HandleSpellSyncStop;
		handlers_[198] = HandleSpellCooldown;
		handlers_[199] = HandleSpellRemoveCooldown;
		handlers_[200] = HandleSpellReplace;
		handlers_[201] = HandleSpellRemoveReplace;
		handlers_[202] = HandleSpellModifier;
		handlers_[203] = HandleSpellSyncBuffInfo;
		handlers_[204] = HandleSpellSyncBuffTime;
		handlers_[205] = HandleSpellSyncBuffExtra;
		handlers_[206] = HandleSpellStartAnimMove;
		handlers_[207] = HandleSpellStopAnimMove;
		handlers_[208] = HandleSpellMissileStart;
		handlers_[209] = HandleSpellMissileStop;
		handlers_[210] = HandleSpellMissileDisappear;
		rpc_handlers_[211] = HandleSpellQinggongQuery;
		handlers_[213] = HandleLocTeleport;
		handlers_[215] = HandleUnitStartMove;
		handlers_[216] = HandleUnitSyncMove;
		handlers_[217] = HandleUnitStopMove;
		handlers_[218] = HandleUnitChangeMove;
		handlers_[219] = HandleUnitStartTurn;
		handlers_[220] = HandleUnitSyncTurn;
		handlers_[221] = HandleUnitStopTurn;
		handlers_[222] = HandleSay;
		handlers_[223] = HandleTalk;
		handlers_[224] = HandleAsk;
		handlers_[225] = HandleInput;
		handlers_[226] = HandleConfirm;
		handlers_[227] = HandleShowPanel;
		handlers_[228] = HandleAddButton;
		handlers_[229] = HandleSetNpcPanelMsg;
		handlers_[230] = HandleSetNpcPanelName;
		handlers_[231] = HandleSayEx;
		handlers_[232] = HandleTalkEx;
		handlers_[233] = HandleAskEx;
		handlers_[234] = HandleInputEx;
		handlers_[235] = HandleConfirmEx;
		handlers_[236] = HandleShowPanelEx;
		handlers_[237] = HandleAddButtonEx;
		handlers_[238] = HandleSetNpcPanelMsgEx;
		handlers_[239] = HandleSetNpcPanelNameEx;
		handlers_[242] = HandlePanelClear;
		handlers_[243] = HandlePanelAlive;
		handlers_[244] = HandlePanelMain;
		handlers_[245] = HandlePanelShow;
		handlers_[246] = HandleOpenForm;
		handlers_[247] = HandleCloseForm;
		handlers_[248] = HandleSetInputValues;
		handlers_[249] = HandleSetReplyReq;
		handlers_[251] = HandleRunAcceptQuestPanel;
		handlers_[252] = HandleRunSubmitQuestPanel;
		handlers_[257] = HandleTeamInvite;
		handlers_[259] = HandleTeamInviteResp;
		handlers_[261] = HandleTeamApply;
		handlers_[263] = HandleTeamApplyResp;
		handlers_[269] = HandleTeamInvitefollow;
		handlers_[271] = HandleTeamInvitefollowResp;
		handlers_[272] = HandleTeamInfo;
		handlers_[273] = HandleTeamSyncInfo;
		handlers_[274] = HandleTeamMemberAdd;
		handlers_[275] = HandleTeamMemberQuit;
		handlers_[276] = HandleTeamMemberOnline;
		handlers_[277] = HandleTeamMemberOffline;
		handlers_[278] = HandleTeamLeaderChange;
		handlers_[279] = HandleTeamDisband;
		handlers_[283] = HandleTeamNotifyMapMaker;
		handlers_[291] = HandleGuildCreateResp;
		handlers_[293] = HandleGuildRenameResp;
		handlers_[295] = HandleGuildInvite;
		handlers_[297] = HandleGuildInviteResp;
		handlers_[299] = HandleGuildApply;
		handlers_[301] = HandleGuildApplyResp;
		handlers_[303] = HandleGuildLeaveResp;
		handlers_[305] = HandleGuildKickResp;
		handlers_[307] = HandleGuildRiseResp;
		handlers_[309] = HandleGuildTransferResp;
		handlers_[311] = HandleGuildDisbandResp;
		handlers_[313] = HandleGuildChangeNoticeResp;
		handlers_[315] = HandleGuildChangeSloganResp;
		handlers_[317] = HandleGuildChangeAutoJoinResp;
		handlers_[319] = HandleGuildApplyCancelResp;
		handlers_[323] = HandleGuildGetInfoResp;
		handlers_[325] = HandleGuildGetMemberResp;
		handlers_[327] = HandleGuildGetOneMemberResp;
		handlers_[330] = HandleGuildChangeAythorityResp;
		handlers_[332] = HandleGuildChangeNicknameResp;
		handlers_[333] = HandleGuildMemberChanged;
		handlers_[334] = HandleGuildAutoJoin;
		handlers_[335] = HandleGuildSyncPlayerInfo;
		handlers_[337] = HandleRankGetPlayerListResp;
		handlers_[339] = HandleRankGetGuildListResp;
		handlers_[343] = HandleOperatingGetGroupResp;
		handlers_[345] = HandleOperatingGetListResp;
		handlers_[347] = HandleOperatingGetDetailResp;
		handlers_[349] = HandleOperatingGetShortHotResp;
		handlers_[351] = HandleOperatingQueryShortHotResp;
		handlers_[353] = HandleOperatingQueryDetailResp;
		handlers_[355] = HandleOperatingBuyResp;
		handlers_[356] = HandleOperatingBuyRespContinue;
		handlers_[358] = HandleOperatingGetRewardResp;
		handlers_[359] = HandleOperatingGetRewardRespContinue;
		handlers_[360] = HandleOperatingDetailDirty;
		handlers_[361] = HandleOperatingListDirty;
		handlers_[364] = HandlePlayUiSfx;
		handlers_[365] = HandlePlayDialogue;
		handlers_[366] = HandlePlayPrompt;
		handlers_[367] = HandlePlayBubble;
		handlers_[368] = HandlePlayTips;
		handlers_[369] = HandlePlaySfx;
		handlers_[370] = HandleUpdateNavPhysicsFlags;
		handlers_[371] = HandleUpdateFightStage;
		handlers_[372] = HandleSyncPanelAttributes;
		handlers_[373] = HandleRankLooter;
		handlers_[374] = HandleTeamRankLooter;
		handlers_[375] = HandleLeaveRankLooter;
		handlers_[379] = HandleLootItem;
		handlers_[380] = HandleLootPrizes;
		handlers_[383] = HandleMeltingSuccess;
		rpc_handlers_[398] = HandleSocialApplyFriend;
		handlers_[399] = HandleSocialApplyFriendResp;
		handlers_[402] = HandleSocialNotifyOnline;
		handlers_[403] = HandleSocialNotifyOffline;
		handlers_[405] = HandleVipStorageSyncStatus;
		handlers_[417] = HandleItemReloadequip;
		handlers_[430] = HandleResetPotential;
		handlers_[434] = HandleSyncClientData;
		handlers_[435] = HandleEnterGameWorld;
		handlers_[436] = HandleEnterGame;
		handlers_[439] = HandlePushUnlockFunctions;
		handlers_[456] = HandleSendNotice;
		rpc_handlers_[458] = HandleTransactionRequest;
		handlers_[459] = HandleTransactionRequestResp;
		handlers_[461] = HandleTransactionSync;
		handlers_[463] = HandleTransactionLock;
		handlers_[465] = HandleTransactionConfirm;
		handlers_[467] = HandleTransactionCancel;
		handlers_[468] = HandleTransactionClose;
		rpc_handlers_[470] = HandleDuelRequest;
		handlers_[471] = HandleDuelRequestResp;
		handlers_[473] = HandleDuelCancel;
		handlers_[474] = HandleDuelPrepare;
		handlers_[475] = HandleDuelStart;
		handlers_[476] = HandleDuelResult;
		handlers_[477] = HandleChainAroundDamageAddEnemy;
		handlers_[478] = HandleChainAroundDamageRemoveEnemy;
		handlers_[482] = HandleTeamMemberPickLootPopmsg;
		handlers_[489] = HandleNotifyExtraconfig;
		handlers_[490] = HandleCloseDialog;
		handlers_[506] = HandleUpdateCapacity;
		handlers_[508] = HandleGetOtherPanelInfoResp;
		handlers_[535] = HandleStallPushLeaveMsg;
		rpc_handlers_[537] = HandleInteractiveActionReq;
		handlers_[538] = HandleInteractiveActionPlay;
		handlers_[540] = HandleInteractiveActionCancel;
		handlers_[548] = HandleShanghuiFinishQuest;
		handlers_[551] = HandleGuildStudySkillResp;
		handlers_[553] = HandleGuildSkillUpResp;
		handlers_[556] = HandleGuildWarApplyResp;
		handlers_[558] = HandleGuildWarRefuseResp;
		handlers_[560] = HandleGuildWarAgreeResp;
		handlers_[562] = HandleZiGunagGeApply;
		handlers_[564] = HandleZiGunagGeStageStartPlay;
		handlers_[565] = HandleZiGunagGeStagePhaseProgressStatus;
		handlers_[568] = HandleStartPlayStagePhase;
		handlers_[569] = HandleRefreshPlayStagePhaseProgressStatus;
		handlers_[570] = HandleFinishPlayStage;
		handlers_[572] = HandleHuaShanZhiDianSpellLevelUpResp;
		handlers_[573] = HandleHuaShanZhiDianInfo;
		handlers_[574] = HandleHuaShanZhiDianRefreshRank;
		handlers_[578] = HandleTitleReloadEquipTitle;
		handlers_[586] = HandleShanHeRefreshInfo;
		handlers_[587] = HandleShanHeShejiTuRefresh;
		handlers_[592] = HandleSetEvilLampGuid;
		handlers_[598] = HandleGetBattleSoulInfo;
		handlers_[599] = HandleBattleSoulAdd;
		handlers_[602] = HandleBiyuefeixingqiangSprint;
		handlers_[607] = HandleLifeSkillCostPointChanged;
		handlers_[608] = HandleLifeSkillManufactureUpgrade;
		handlers_[611] = HandleQiuhaomingcha;
		handlers_[617] = HandleRefreshXueShanLv;
		handlers_[618] = HandleShiMenStageTime;
		handlers_[619] = HandleShiMenStageClear;
		handlers_[621] = HandleShowSpellLearn;
		handlers_[623] = HandleLiangShanBossInfo;
		handlers_[627] = HandleUpdateDungeonInfo;
		handlers_[628] = HandleRefreshResourceCarInfo;
		handlers_[629] = HandleAddResourceCarInfo;
		handlers_[630] = HandleRemoveResourceCarInfo;
		handlers_[631] = HandleDungeonDrawShow;
		handlers_[633] = HandleDungeonDrawUpdate;
		handlers_[634] = HandleXlxfBattleInfo;
		handlers_[635] = HandleXlxfBattleProgress;
		handlers_[636] = HandleXlxfBattleMystate;
		handlers_[637] = HandleXlxfBattleStop;
		handlers_[638] = HandleXlxfBattleSettle;
		handlers_[678] = HandlePrepareOfflineStall;
		handlers_[679] = HandleStartOfflineStall;
		handlers_[680] = HandleOfflineReward;
		handlers_[682] = HandleRefreshTeamMemberStatus;
		handlers_[684] = HandleTianmenzhenInfo;
		handlers_[685] = HandleTianmenzhenProgress;
		handlers_[686] = HandleTianmenzhenMystate;
		handlers_[687] = HandleTianmenzhenStop;
		handlers_[688] = HandleRefreshZhenyanStatus;
		handlers_[689] = HandleStopZhenyanStatus;
		handlers_[690] = HandleGongchengzhanInfo;
		handlers_[691] = HandleGongchengzhanProgress;
		handlers_[692] = HandleGongchengzhanMystate;
		handlers_[693] = HandleGongchengzhanStop;
		handlers_[694] = HandleRefreshGczflagStatus;
		handlers_[695] = HandleStopGczflagStatus;
		handlers_[696] = HandleSpellMissileSubskill;
		handlers_[697] = HandleLiDaoScoreUpdate;
		rpc_handlers_[699] = HandleArrestRequest;
		handlers_[700] = HandleArrestRequestResp;
		handlers_[702] = HandleArrestCancel;
		handlers_[703] = HandleArrestPrepare;
		handlers_[704] = HandleArrestStart;
		handlers_[705] = HandleArrestResult;
		handlers_[706] = HandlePaySuccess;
		handlers_[707] = HandleSetCastbarName;
	}

	public SessionHandleStatus HandlePacket(NetPacket pck)
	{
		int opcode = pck.Opcode;
		if (opcode < 708)
		{
			if (handlers_[opcode] != null)
			{
				return handlers_[opcode](pck);
			}
			if (rpc_handlers_[opcode] != null)
			{
				RPCReqMetaInfo info = RPCUtils.ReadRPCReqMetaInfo(pck);
				return rpc_handlers_[opcode](pck, info);
			}
		}
		return SessionHandleStatus.SessionHandleUnhandle;
	}
}
