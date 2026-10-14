using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSession : RPCSession
{
	private float m_latencyTime;

	private float m_lastTestTime;

	private bool m_isTestWaitting;

	public float LatencyTime => m_latencyTime;

	public static GameSession Instance { get; } = new GameSession();

	public void SendCreateGuild(ObjGUID npcGuid, string guildName, string slogan)
	{
		NetPacket netPacket = NetPacket.New(290);
		netPacket.Write(npcGuid);
		netPacket.Write(guildName);
		netPacket.Write(slogan);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSearchGuild(string guildName, Action<List<GuildSimpleData>> cb)
	{
		NetPacket netPacket = NetPacket.New(320);
		netPacket.Write(guildName);
		AsyncRPCInvokeAndCheck(netPacket, delegate(NetBuffer resp, bool eof)
		{
			List<GuildSimpleData> list = new List<GuildSimpleData>();
			while (!resp.IsReadableEmpty())
			{
				GuildSimpleData guildSimpleData = new GuildSimpleData();
				guildSimpleData.Load(resp);
				list.Add(guildSimpleData);
			}
			cb(list);
		});
	}

	public void SendGuildInvite(uint playerId)
	{
		NetPacket netPacket = NetPacket.New(294);
		netPacket.Write(playerId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildInviteResp(uint guildId, bool isAgree)
	{
		NetPacket netPacket = NetPacket.New(296);
		netPacket.Write(guildId);
		netPacket.Write(isAgree);
		SendAndDropNetPacket(netPacket);
	}

	public void SendChangeJoinSettings(uint lvReq, uint treasureLvReq, bool isAuto)
	{
		NetPacket netPacket = NetPacket.New(316);
		netPacket.Write(lvReq);
		netPacket.Write(treasureLvReq);
		netPacket.Write(isAuto);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildApply(uint guildId, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(298);
		netPacket.Write(guildId);
		AsyncRPCInvokeAndCheck(netPacket, delegate
		{
			cb?.Invoke();
		});
	}

	public void SendCancelGuildApply(uint guildId, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(318);
		netPacket.Write(guildId);
		AsyncRPCInvokeAndCheck(netPacket, delegate
		{
			cb?.Invoke();
		});
	}

	public void SendGuildApplyResp(uint guildId, uint tgtGuildId, uint playerId, bool isAgree)
	{
		NetPacket netPacket = NetPacket.New(300);
		netPacket.Write(guildId);
		netPacket.Write(tgtGuildId);
		netPacket.Write(playerId);
		netPacket.Write(isAgree);
		SendAndDropNetPacket(netPacket);
	}

	public void SendLeaveGuild(uint guildId)
	{
		NetPacket netPacket = NetPacket.New(302);
		netPacket.Write(guildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendKickFromGuild(uint guildId, uint tgtPlayerId)
	{
		NetPacket netPacket = NetPacket.New(304);
		netPacket.Write(guildId);
		netPacket.Write(tgtPlayerId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildTransfer(uint guildId, uint playerId)
	{
		NetPacket netPacket = NetPacket.New(308);
		netPacket.Write(guildId);
		netPacket.Write(playerId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildRise(uint guildId, uint playerId, sbyte gangTitle)
	{
		NetPacket netPacket = NetPacket.New(306);
		netPacket.Write(guildId);
		netPacket.Write(playerId);
		netPacket.Write(gangTitle);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildDisband(uint guildId)
	{
		NetPacket netPacket = NetPacket.New(310);
		netPacket.Write(guildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendChangeGuildNotice(uint guildId, string notice)
	{
		NetPacket netPacket = NetPacket.New(312);
		netPacket.Write(guildId);
		netPacket.Write(notice);
		SendAndDropNetPacket(netPacket);
	}

	public void SendChangeGuildSlogan(uint guildId, string slogan)
	{
		NetPacket netPacket = NetPacket.New(314);
		netPacket.Write(guildId);
		netPacket.Write(slogan);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetGuildList(uint start, uint count, Action<List<GuildSimpleData>> cb, uint levelLimit = 0u)
	{
		NetPacket netPacket = NetPacket.New(321);
		netPacket.Write(start);
		netPacket.Write(count);
		netPacket.Write(levelLimit);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer resp, bool eof)
		{
			resp.Read(out uint _);
			resp.Read(out bool _);
			List<GuildSimpleData> list = new List<GuildSimpleData>();
			while (!resp.IsReadableEmpty())
			{
				GuildSimpleData guildSimpleData = new GuildSimpleData();
				guildSimpleData.Load(resp);
				list.Add(guildSimpleData);
			}
			cb(list);
		});
	}

	public void SendGetGuildInfo(uint guildId)
	{
		NetPacket netPacket = NetPacket.New(322);
		netPacket.Write(guildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetGuildMember(uint guildId)
	{
		NetPacket netPacket = NetPacket.New(324);
		netPacket.Write(guildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetOneGuildMember(uint guildId, uint playerId)
	{
		NetPacket netPacket = NetPacket.New(326);
		netPacket.Write(guildId);
		netPacket.Write(playerId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetGuildApplyMember(uint guildId, Action<List<GuildApplyPlayerData>> cb)
	{
		NetPacket netPacket = NetPacket.New(328);
		netPacket.Write(guildId);
		AsyncRPCInvokeAndCheck(netPacket, delegate(NetBuffer resp, bool eof)
		{
			List<GuildApplyPlayerData> list = new List<GuildApplyPlayerData>();
			while (!resp.IsReadableEmpty())
			{
				GuildApplyPlayerData guildApplyPlayerData = new GuildApplyPlayerData();
				guildApplyPlayerData.Load(resp);
				list.Add(guildApplyPlayerData);
			}
			cb(list);
		});
	}

	public void SendGetGuildCanApplyCount(Action<uint> cb = null)
	{
		NetPacket pck = NetPacket.New(549);
		AsyncRPCInvoke(pck, delegate(NetBuffer resp, bool eof)
		{
			resp.Read(out uint value);
			MPEventManager.Instance.AddNewEvent(MPETypes.RefreseCanApplyGuildCount, 0uL, value);
			cb?.Invoke(value);
		});
	}

	public void SendSetGuildPermission(uint guildId, Dictionary<GUILD_TITLE, uint> permissionDic)
	{
		NetPacket netPacket = NetPacket.New(329);
		netPacket.Write(guildId);
		netPacket.Write((byte)permissionDic.Count);
		foreach (KeyValuePair<GUILD_TITLE, uint> item in permissionDic)
		{
			netPacket.Write((uint)item.Key);
			netPacket.Write(item.Value);
		}
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildSkillJingYan(uint guildId, uint skillId)
	{
		NetPacket netPacket = NetPacket.New(550);
		netPacket.Write(guildId);
		netPacket.Write(skillId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildSkillDuanTi(uint skillId)
	{
		NetPacket netPacket = NetPacket.New(552);
		netPacket.Write(skillId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetSelfGuildSkillLevel(Action<Dictionary<uint, uint>> cb)
	{
		NetPacket pck = NetPacket.New(554);
		AsyncRPCInvoke(pck, delegate(NetBuffer resp, bool eof)
		{
			resp.Read(out uint _);
			Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
			while (!resp.IsReadableEmpty())
			{
				resp.Read(out uint value2);
				resp.Read(out uint value3);
				dictionary.Add(value2, value3);
			}
			cb(dictionary);
		});
	}

	public void SendReqGuildWar(uint guildId)
	{
		NetPacket netPacket = NetPacket.New(555);
		netPacket.Write(guildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAgreeGuildWar(uint selfGuildId, uint tgtGuildId)
	{
		NetPacket netPacket = NetPacket.New(559);
		netPacket.Write(selfGuildId);
		netPacket.Write(tgtGuildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendRefuseGuildWar(uint selfGuildId, uint tgtGuildId)
	{
		NetPacket netPacket = NetPacket.New(557);
		netPacket.Write(selfGuildId);
		netPacket.Write(tgtGuildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGuildChangeMemberNickName(uint guildId, uint playerId, string nickName)
	{
		NetPacket netPacket = NetPacket.New(331);
		netPacket.Write(guildId);
		netPacket.Write(playerId);
		netPacket.Write(nickName);
		SendAndDropNetPacket(netPacket);
	}

	public void SendJoinGuildWar(uint tgtGuildId)
	{
		NetPacket netPacket = NetPacket.New(566);
		netPacket.Write(tgtGuildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendNoOperationQuit()
	{
		NetPacket pck = NetPacket.New(567);
		SendAndDropNetPacket(pck);
	}

	public void SendHello()
	{
		NetPacket netPacket = NetPacket.New(1);
		netPacket.Write(1);
		SendAndDropNetPacket(netPacket);
		UnityHelper.LogInPackage("GameSession_SendHello");
	}

	public void SendPing()
	{
		NetPacket pck = NetPacket.New(3);
		SendAndDropNetPacket(pck);
		UnityHelper.LogInPackage("GameSession_SendPing");
	}

	public void SendMmorpgLogin(uint gsID, uint acct)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected I4, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected I4, but got Unknown
		NetPacket netPacket = NetPacket.New(22);
		netPacket.Write(SystemInfo.deviceModel);
		netPacket.Write(SystemInfo.operatingSystem);
		netPacket.Write(SystemInfo.graphicsDeviceName);
		netPacket.Write(SystemInfo.graphicsDeviceVersion);
		netPacket.Write(((object)Application.platform/*cast due to constrained. prefix*/).ToString());
		netPacket.Write((uint)(int)AppStart.Instance.channelType);
		netPacket.Write((int)AppStart.Instance.langType);
		netPacket.Write(gsID);
		netPacket.Write(acct);
		byte[] array = ReconnectManager.Instance.lastReconnectToken();
		bool flag = array != null;
		if (flag)
		{
			netPacket.Write(array);
		}
		else
		{
			netPacket.Write(LoginServer.Instance.AccountToken);
		}
		netPacket.Write(LoginServer.Instance.AccountSession);
		netPacket.Write(flag);
		SendAndDropNetPacket(netPacket);
		UnityHelper.LogInPackage("GameSession_SendMmorpgLogin");
	}

	public void SendCreateCharacter(string name, uint id)
	{
		NetPacket netPacket = NetPacket.New(27);
		netPacket.Write(name);
		netPacket.Write(id);
		SendAndDropNetPacket(netPacket);
		UnityHelper.LogInPackage("GameSession_SendCreateCharacter");
	}

	public void SendDeleteCharacter(uint playerID)
	{
		NetPacket netPacket = NetPacket.New(29);
		netPacket.Write(playerID);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetCharacterList()
	{
		NetPacket pck = NetPacket.New(31);
		SendAndDropNetPacket(pck);
	}

	public void SendLoginCharacter(uint playerID)
	{
		NetPacket netPacket = NetPacket.New(33);
		netPacket.Write(playerID);
		SendAndDropNetPacket(netPacket);
		ReconnectManager.Instance.OnSelectRole(playerID);
	}

	public void SendLogoutCharacter()
	{
		NetPacket pck = NetPacket.New(35);
		SendAndDropNetPacket(pck);
	}

	public void SendLoadMapFinish()
	{
		NetPacket pck = NetPacket.New(45);
		SendAndDropNetPacket(pck);
	}

	public void SendSwitchMapWorld(uint mapId, Vector3 tgtPos)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		NetPacket netPacket = NetPacket.New(148);
		netPacket.Write(mapId);
		netPacket.Write(tgtPos);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSwitchMapLine(uint lineId)
	{
		NetPacket netPacket = NetPacket.New(149);
		netPacket.Write(lineId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeleportInstance(ObjGUID objGuid, uint funcId, uint tpId)
	{
		NetPacket netPacket = NetPacket.New(151);
		netPacket.Write(objGuid);
		netPacket.Write(funcId);
		netPacket.Write(tpId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeleportByCoachman(ObjGUID objGuid, uint funcId, uint tpId)
	{
		NetPacket netPacket = NetPacket.New(155);
		netPacket.Write(objGuid);
		netPacket.Write(funcId);
		netPacket.Write(tpId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeleportInstances(uint transmitID, bool isByQuest = false)
	{
		NetPacket netPacket = NetPacket.New(152);
		netPacket.Write(transmitID);
		netPacket.Write(isByQuest);
		SendAndDropNetPacket(netPacket);
	}

	public void SendObjectInteractive(ObjGUID targetGuid)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(156);
		netPacket.Write(targetGuid);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		netPacket.Write(Hero.Instance.Controller.PositionReal);
		netPacket.Write(Hero.Instance.Controller.DirectionReal);
		SendAndDropNetPacket(netPacket);
	}

	public void SendPlayerAcceptRevive()
	{
		NetPacket pck = NetPacket.New(158);
		SendAndDropNetPacket(pck);
	}

	public void SendPlayerRevive(ReviveType type)
	{
		NetPacket netPacket = NetPacket.New(159);
		netPacket.Write((sbyte)type);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSubmitItem(uint itemTypeID, uint itemCount, ObjGUID targetGuid)
	{
		NetPacket netPacket = NetPacket.New(376);
		netPacket.Write(itemTypeID);
		netPacket.Write(itemCount);
		netPacket.Write(targetGuid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSelectCareer(uint career)
	{
	}

	public void SendEnterQuestGuide(ObjGUID objGuid, uint questTypeID)
	{
		NetPacket netPacket = NetPacket.New(122);
		netPacket.Write(objGuid);
		netPacket.Write(questTypeID);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAcceptQuest(ObjGUID objGuid, uint questTypeID, Action<NetBuffer, bool> onReceive = null)
	{
		NetPacket netPacket = NetPacket.New(124);
		netPacket.Write(objGuid);
		netPacket.Write(questTypeID);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendCancelQuest(ObjGUID objGuid, uint questId)
	{
		NetPacket netPacket = NetPacket.New(125);
		netPacket.Write(objGuid);
		netPacket.Write(questId);
		AsyncRPCInvoke(netPacket, (Action<NetBuffer, int, bool>)delegate
		{
		}, 5f);
	}

	public void SendSubmitQuest(ObjGUID objGuid, uint questId, Action<NetBuffer, bool> onReceive = null)
	{
		NetPacket netPacket = NetPacket.New(126);
		netPacket.Write(objGuid);
		netPacket.Write(questId);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendQueryGossipDialogue(ObjGUID creatureGuid)
	{
		NetPacket netPacket = NetPacket.New(163);
		netPacket.Write(creatureGuid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGossipDialogueFinished(ObjGUID creatureGuid, uint questTypeID)
	{
		NetPacket netPacket = NetPacket.New(162);
		netPacket.Write(creatureGuid);
		netPacket.Write(questTypeID);
		SendAndDropNetPacket(netPacket);
	}

	public void SendQuestDialogueFinished(ObjGUID creatureGuid, uint questTypeID)
	{
		NetPacket netPacket = NetPacket.New(161);
		netPacket.Write(creatureGuid);
		netPacket.Write(questTypeID);
		SendAndDropNetPacket(netPacket);
	}

	public void SendStartStoryMode()
	{
		NetPacket pck = NetPacket.New(362);
		SendAndDropNetPacket(pck);
	}

	public void SendPlayExplorer(ObjGUID targetGuid)
	{
		NetPacket netPacket = NetPacket.New(363);
		netPacket.Write(targetGuid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAnswerQuestQuestion(ObjGUID npcGuid, uint id, uint questionId, byte option)
	{
		NetPacket netPacket = NetPacket.New(377);
		netPacket.Write(npcGuid);
		netPacket.Write(id);
		netPacket.Write(questionId);
		netPacket.Write(option);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSyncNpcTalkStatus(ObjGUID npcId, bool isTalking)
	{
		NetPacket netPacket = NetPacket.New(165);
		netPacket.Write(npcId);
		netPacket.Write(isTalking);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSpellCast(int spellID, uint spellSN = 0u, ObjGUID targetGuid = default(ObjGUID), Vector3 tgtEffPos = default(Vector3))
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(187);
		netPacket.Write(spellID);
		netPacket.Write(spellSN);
		netPacket.Write(targetGuid);
		netPacket.Write(tgtEffPos);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		netPacket.Write(Hero.Instance.Controller.PositionReal);
		netPacket.Write(Hero.Instance.Controller.DirectionReal);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSpellInterrupt(ulong spellInstGuid)
	{
		NetPacket netPacket = NetPacket.New(189);
		netPacket.Write(spellInstGuid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetAllSpellInfo()
	{
		NetPacket pck = NetPacket.New(421);
		AsyncRPCInvoke(pck, delegate(NetBuffer package, bool eof)
		{
			SpellState.Instance.LoadAllSpellLearnInfos(package);
			MPEventManager.Instance.AddNewEvent(MPETypes.SpellInfoRefresh);
		});
	}

	public void SendChangeTarget(ObjGUID objGuid)
	{
		NetPacket netPacket = NetPacket.New(168);
		netPacket.Write(objGuid);
		SendAndDropNetPacket(netPacket);
	}

	public WaitRPCPacketResp RPCQueryTeleportPathEx(int queryType, uint queryParam, bool useset)
	{
		NetPacket netPacket = null;
		switch (queryType)
		{
		case 11:
			netPacket = NetPacket.New(141);
			break;
		case 12:
			netPacket = NetPacket.New(142);
			break;
		case 13:
			netPacket = NetPacket.New(143);
			break;
		case 14:
			netPacket = NetPacket.New(144);
			break;
		}
		netPacket.Write(queryParam);
		netPacket.Write(useset);
		return RPCInvokeAndDropNetPacket(netPacket);
	}

	public WaitRPCPacketResp RPCQueryTeleportPath(InstGUID instGuid, Vector3 pos, bool useset)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		NetPacket netPacket = NetPacket.New(145);
		netPacket.Write(instGuid.TID);
		netPacket.Write(instGuid.MAPID);
		netPacket.Write(pos);
		netPacket.Write(useset);
		return RPCInvokeAndDropNetPacket(netPacket);
	}

	public WaitRPCPacketResp RPCQueryQuestGiver(ObjGUID objGuid)
	{
		NetPacket netPacket = NetPacket.New(123);
		netPacket.Write(objGuid);
		return RPCInvokeAndDropNetPacket(netPacket);
	}

	public WaitRPCPacketResp RPCQueryGuidByName(string name)
	{
		NetPacket netPacket = NetPacket.New(395);
		netPacket.Write(name);
		return RPCInvokeAndDropNetPacket(netPacket);
	}

	public IEnumerator RunRPCAndDropNetPacket(NetPacket rpcReqPck, Action<NetBuffer, int, bool> cb, float timeout = 5f)
	{
		WaitRPCPacketResp resp = RPCInvokeAndDropNetPacket(rpcReqPck, timeout);
		yield return resp;
		cb?.Invoke(resp.pck, resp.info.err, resp.info.eof);
	}

	public IEnumerator RunRPCAndDropNetPacket(NetPacket rpcReqPck, Action<NetBuffer, bool> cb, float timeout = 5f)
	{
		int opcode = rpcReqPck.Opcode;
		WaitRPCPacketResp resp = RPCInvokeAndDropNetPacket(rpcReqPck, timeout);
		yield return resp;
		if (resp.info.err == 0)
		{
			cb?.Invoke(resp.pck, resp.info.eof);
			yield break;
		}
		Debug.LogWarningFormat("RPC Invoke opcode[{0}] failed, {1}.", new object[2]
		{
			opcode,
			resp.info.err
		});
	}

	public IEnumerator RunRPCAndDropNetPacketAndCheck(NetPacket rpcReqPck, Action<NetBuffer, bool> cb, float timeout = 5f)
	{
		int opcode = rpcReqPck.Opcode;
		WaitRPCPacketResp resp = RPCInvokeAndDropNetPacket(rpcReqPck, timeout);
		yield return resp;
		if (resp.info.err == 0)
		{
			resp.pck.Read(out int value);
			if (value == 0)
			{
				cb?.Invoke(resp.pck, resp.info.eof);
			}
		}
		else
		{
			Debug.LogWarningFormat("RPC Invoke opcode[{0}] failed, {1}.", new object[2]
			{
				opcode,
				resp.info.err
			});
		}
	}

	public void AsyncRPCInvoke(NetPacket pck, Action<NetBuffer, int, bool> cb = null, float timeout = 5f)
	{
		X0.StartCoroutine(RunRPCAndDropNetPacket(pck, cb, timeout));
	}

	public void AsyncRPCInvoke(NetPacket pck, Action<NetBuffer, bool> cb, float timeout = 5f)
	{
		X0.StartCoroutine(RunRPCAndDropNetPacket(pck, cb, timeout));
	}

	public void AsyncRPCInvokeAndCheck(NetPacket pck, Action<NetBuffer, bool> cb, float timeout = 5f)
	{
		X0.StartCoroutine(RunRPCAndDropNetPacketAndCheck(pck, cb, timeout));
	}

	public void SendVipServiceGetAll(Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket pck = NetPacket.New(408);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendGetOneVipService(uint type, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(408);
		netPacket.Write(type);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendBuyVipService(uint type, byte costType, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(410);
		netPacket.Write(type);
		netPacket.Write(costType);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendGetAllActivityInfo(Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket pck = NetPacket.New(411);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendMountUpdateName(string name, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendMountDomesticatio(uint HorseId, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendMountSkillUpgrade(uint skillId, uint index, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendMountUnbind(byte type, uint index, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendMountForgetSkill(uint skillId, uint index, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendMountSkillUnlock(uint index, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendCurMartialarts(uint slot, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendExchangeCode(string code, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(438);
		netPacket.Write(code);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendReceiveLivenessPrize(uint liveness, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(413);
		netPacket.Write(liveness);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendWipeOut(uint activityId, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(414);
		netPacket.Write(activityId);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendFindResource(uint activityId, FindResType type, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(415);
		netPacket.Write(activityId);
		netPacket.Write((byte)type);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendUnlockButler(uint id, byte type, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(416);
		netPacket.Write(id);
		netPacket.Write(type);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendGetApplyFriendList(Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendGetFriendList(Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket pck = NetPacket.New(384);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendGetIgnoreList(Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket pck = NetPacket.New(385);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendGetFoeList(Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket pck = NetPacket.New(386);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendGetChatList(Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket pck = NetPacket.New(387);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendAgreeApplyFriend(ObjGUID guid, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendRefuseApplyFriend(ObjGUID guid, Action<NetBuffer, int, bool> onReceive)
	{
	}

	public void SendAddFriend(ObjGUID guid)
	{
		NetPacket netPacket = NetPacket.New(397);
		netPacket.Write(guid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAddIgnore(ObjGUID guid, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(389);
		netPacket.Write(guid);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendAddTemporary(ObjGUID guid, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(388);
		netPacket.Write(guid);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendSearchPlayer(string symbol, Action<NetBuffer, int, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(393);
		netPacket.Write(symbol);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendChatMsg(ChatDef.ChannelType channelType, ObjGUID toGuid, string chatMsg, NetBuffer chatArgs = null)
	{
		NetPacket netPacket = NetPacket.New(72);
		netPacket.Write((sbyte)channelType);
		netPacket.Write(toGuid);
		NetBuffer netBuffer = PackChatMsg(chatMsg, chatArgs);
		netPacket.Append(netBuffer.GetReadableBytes());
		SendAndDropNetPacket(netPacket);
	}

	public static NetBuffer PackChatMsg(string chatMsg, NetBuffer chatArgs = null)
	{
		NetBuffer netBuffer = new NetBuffer();
		netBuffer.Write(chatMsg);
		if (chatArgs != null)
		{
			netBuffer.Append(chatArgs.GetBuffer(), chatArgs.GetPosition(), chatArgs.GetSize() - chatArgs.GetPosition());
		}
		return netBuffer;
	}

	public void SendReqMailCountAll()
	{
		ServerDataCache.Instance._MailHandler.mailNewCount = 0;
		NetPacket netPacket = NetPacket.New(79);
		netPacket.Write(0);
		SendAndDropNetPacket(netPacket);
	}

	public bool SendWriteMail(MailInfo mailInfo)
	{
		NetPacket netPacket = NetPacket.New(79);
		netPacket.Write(4);
		netPacket.Write((ushort)mailInfo.playerGuids.Count);
		foreach (ObjGUID playerGuid in mailInfo.playerGuids)
		{
			netPacket.Write(playerGuid.UID);
		}
		netPacket.Write((ushort)mailInfo.itemInfos.Count);
		foreach (ItemInfo itemInfo in mailInfo.itemInfos)
		{
			netPacket.Write(itemInfo.id);
			netPacket.Write(itemInfo.num);
		}
		netPacket.Write((ushort)mailInfo.chequeInfos.Count);
		foreach (ChequeInfo chequeInfo in mailInfo.chequeInfos)
		{
			netPacket.Write(chequeInfo.type);
			netPacket.Write(chequeInfo.value);
		}
		netPacket.Write(mailInfo.mailSubject);
		netPacket.Write(mailInfo.mailBody);
		SendAndDropNetPacket(netPacket);
		return true;
	}

	public void SendReqMailInfo()
	{
		NetPacket netPacket = NetPacket.New(79);
		netPacket.Write(1);
		SendAndDropNetPacket(netPacket);
	}

	public void SendReviewMail(List<uint> maillist)
	{
		NetPacket netPacket = NetPacket.New(79);
		netPacket.Write(3);
		foreach (uint item in maillist)
		{
			netPacket.Write(item);
		}
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetAttchment(List<uint> itemlist)
	{
		NetPacket netPacket = NetPacket.New(79);
		netPacket.Write(2);
		foreach (uint item in itemlist)
		{
			netPacket.Write(item);
		}
		SendAndDropNetPacket(netPacket);
	}

	public void SendDeleteMail(List<uint> maillist)
	{
		NetPacket netPacket = NetPacket.New(79);
		netPacket.Write(5);
		foreach (uint item in maillist)
		{
			netPacket.Write(item);
		}
		SendAndDropNetPacket(netPacket);
	}

	public void SendCreateAlliance(ObjGUID allianceNpcGuid, string GangName, uint mainFlag, uint subFlag)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceNpcGuid);
		netPacket.Write(GangName);
		netPacket.Write(mainFlag);
		netPacket.Write(subFlag);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAllicanceApply(uint gangId, uint AllianceId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(gangId);
		netPacket.Write(AllianceId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAllicanceAgreeApply(uint AllianceId, uint gangId, bool isAgree)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(AllianceId);
		netPacket.Write(gangId);
		netPacket.Write(isAgree);
		SendAndDropNetPacket(netPacket);
	}

	public void SendChangeAllianceNotice(uint AllianceId, string notice)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(AllianceId);
		netPacket.Write(notice);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAllianceRename(string AllianceName)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(AllianceName);
		SendAndDropNetPacket(netPacket);
	}

	public void SendDisBandAlliance(uint allianceId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetSelfAllianceInfo(uint allianceId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetAllianceList(uint GuildId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(GuildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetAllianceMember(uint allianceId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendLeaveAlliance(uint GuildId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(GuildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendKickAlliance(uint allianceId, uint tgtGuildId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceId);
		netPacket.Write(tgtGuildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAllianceRise(uint allianceId, uint tgtGuildId, uint palyerid, byte type)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceId);
		netPacket.Write(tgtGuildId);
		netPacket.Write(palyerid);
		netPacket.Write(type);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAlliancetrajsfer(uint allianceId, uint tgtGuildId, uint palyerid)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceId);
		netPacket.Write(tgtGuildId);
		netPacket.Write(palyerid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAlliancetAPPLY_CANCEL(uint allianceId, uint tgtGuildId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(tgtGuildId);
		netPacket.Write(allianceId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAlliancetSEARCH(uint tgtGuildId, string arg)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(tgtGuildId);
		netPacket.Write(arg);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAlliancetGET_APPLY(uint tgtGuildId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(tgtGuildId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendAlliancetGET_MEMBER_DETAIL(uint allianceId)
	{
		NetPacket netPacket = NetPacket.New(12);
		netPacket.Write(allianceId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendCreateTeam(uint targetID, string targetMsg)
	{
		NetPacket netPacket = NetPacket.New(254);
		netPacket.Write(targetID);
		netPacket.Write(targetMsg);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeamInvitePlayer(ObjGUID obj)
	{
		NetPacket netPacket = NetPacket.New(256);
		netPacket.Write(obj);
		AsyncRPCInvoke(netPacket);
	}

	public void SendTeamInviteRESP(uint teamID, bool isAgree)
	{
		NetPacket netPacket = NetPacket.New(258);
		netPacket.Write(teamID);
		netPacket.Write(isAgree);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeamApply(uint teamID, ObjGUID guid)
	{
		NetPacket netPacket = NetPacket.New(260);
		netPacket.Write(teamID);
		netPacket.Write(guid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeamApplyRESP(ObjGUID reqerGuid, bool isAgree)
	{
		NetPacket netPacket = NetPacket.New(262);
		netPacket.Write(reqerGuid);
		netPacket.Write(isAgree);
		SendAndDropNetPacket(netPacket);
	}

	public void SendLeaveTeam()
	{
		NetPacket pck = NetPacket.New(264);
		SendAndDropNetPacket(pck);
	}

	public void SendChangeTeamLeader(ObjGUID objguid)
	{
		NetPacket netPacket = NetPacket.New(266);
		netPacket.Write(objguid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendKickTeamMember(ObjGUID objguid)
	{
		NetPacket netPacket = NetPacket.New(265);
		netPacket.Write(objguid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeamTypeData(uint exp, uint drop)
	{
		NetPacket netPacket = NetPacket.New(280);
		netPacket.Write(exp);
		netPacket.Write(drop);
		SendAndDropNetPacket(netPacket);
	}

	public void SendMapMake(Vector3 pos)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		NetPacket netPacket = NetPacket.New(282);
		netPacket.Write(pos);
		SendAndDropNetPacket(netPacket);
	}

	public void SendChangeMember(ObjGUID objguid)
	{
		NetPacket netPacket = NetPacket.New(281);
		netPacket.Write(objguid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendInviteFollow(bool isFollow = false)
	{
		NetPacket netPacket = NetPacket.New(268);
		netPacket.Write(isFollow);
		SendAndDropNetPacket(netPacket);
	}

	public void SendRespInviteFollow(bool isAgree)
	{
		NetPacket netPacket = NetPacket.New(270);
		netPacket.Write(isAgree);
		SendAndDropNetPacket(netPacket);
	}

	public void SendQueryTeamItem(uint hint = uint.MaxValue, Action<Dictionary<ObjGUID, uint>> cb = null, params uint[] itemTypeIds)
	{
		NetPacket netPacket = NetPacket.New(378);
		netPacket.Write(hint);
		for (int i = 0; i < itemTypeIds.Length; i++)
		{
			netPacket.Write(itemTypeIds[i]);
		}
		AsyncRPCInvoke(netPacket, delegate(NetBuffer buff, bool eof)
		{
			Dictionary<ObjGUID, uint> dictionary = new Dictionary<ObjGUID, uint>();
			while (!buff.IsReadableEmpty())
			{
				buff.Read(out ObjGUID arg);
				buff.Read(out uint value);
				dictionary.Add(arg, value);
			}
			cb?.Invoke(dictionary);
		});
	}

	public void SendLineSelect(uint selectLine)
	{
		NetPacket netPacket = NetPacket.New(149);
		netPacket.Write(selectLine);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTradingApply(ObjGUID objGUID)
	{
		NetPacket netPacket = NetPacket.New(457);
		netPacket.Write(objGUID);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTransactionSync(bool isPut, bool isCheque, ChequeInfo chequeInfo = null, uint itemSlot = 0u, uint itemCount = 0u, Action<NetBuffer, int, bool> onReceive = null)
	{
		NetPacket netPacket = NetPacket.New(460);
		netPacket.Write(isPut);
		netPacket.Write(isCheque);
		if (!isCheque)
		{
			netPacket.Write(itemSlot);
			netPacket.Write(itemCount);
		}
		else
		{
			netPacket.Write(chequeInfo.type);
			netPacket.Write(chequeInfo.value);
		}
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendTradingCancel()
	{
		NetPacket pck = NetPacket.New(466);
		SendAndDropNetPacket(pck);
	}

	public void SendTradingLock(Action<NetBuffer, int, bool> onReceive = null)
	{
		NetPacket pck = NetPacket.New(462);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendTradingConfirm(Action<NetBuffer, int, bool> onReceive = null)
	{
		NetPacket pck = NetPacket.New(464);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendDuelRequest(ObjGUID guid)
	{
		NetPacket netPacket = NetPacket.New(469);
		netPacket.Write(guid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendDuelCancel()
	{
		NetPacket.New(472);
	}

	public void SendArrestRequest(ObjGUID guid)
	{
		NetPacket netPacket = NetPacket.New(698);
		netPacket.Write(guid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendArrestCancel()
	{
		NetPacket.New(701);
	}

	public void SendGetCardBookInfo(Action<Dictionary<uint, CardBookForm.CardBookInfo>> cb)
	{
		NetPacket pck = NetPacket.New(522);
		Instance.AsyncRPCInvoke(pck, delegate(NetBuffer resp, bool eof)
		{
			resp.Read(out ushort _);
			Dictionary<uint, CardBookForm.CardBookInfo> dictionary = new Dictionary<uint, CardBookForm.CardBookInfo>();
			while (!resp.IsReadableEmpty())
			{
				resp.Read(out uint value2);
				CardBookForm.CardBookInfo cardBookInfo = new CardBookForm.CardBookInfo();
				if (cardBookInfo.Load(value2, resp))
				{
					dictionary.Add(value2, cardBookInfo);
				}
			}
			cb?.Invoke(dictionary);
		});
	}

	public void SendInputXiuWei_ZhenWu(uint useItemId, uint idx, uint useCount, bool isAuto)
	{
		NetPacket netPacket = NetPacket.New(541);
		netPacket.Write(useItemId);
		netPacket.Write(idx);
		netPacket.Write(useCount);
		netPacket.Write(isAuto);
		Instance.SendAndDropNetPacket(netPacket);
	}

	public void SendInlayEssentials(uint slotType, uint slot)
	{
		NetPacket netPacket = NetPacket.New(542);
		netPacket.Write(slotType);
		netPacket.Write(slot);
		Instance.SendAndDropNetPacket(netPacket);
	}

	public void SendGetXiuLianTime(Action<Dictionary<uint, TimeSpan>> cb)
	{
		NetPacket pck = NetPacket.New(545);
		Instance.AsyncRPCInvoke(pck, delegate(NetBuffer resp, bool eof)
		{
			Dictionary<uint, TimeSpan> dictionary = new Dictionary<uint, TimeSpan>();
			while (!resp.IsReadableEmpty())
			{
				resp.Read(out uint value);
				resp.Read(out ulong value2);
				dictionary.Add(value, TimeSpan.FromMilliseconds(value2));
			}
			cb(dictionary);
		});
	}

	public void SendShowMount(bool show)
	{
		NetPacket netPacket = NetPacket.New(112);
		netPacket.Write(show);
		Instance.AsyncRPCInvokeAndCheck(netPacket, null);
	}

	public void SendHuaShanSkillLevelUp(bool isSp)
	{
		NetPacket netPacket = NetPacket.New(571);
		netPacket.Write(isSp);
		Instance.SendAndDropNetPacket(netPacket);
	}

	public void SendRefreshShanHeInfo()
	{
		NetPacket pck = NetPacket.New(585);
		Instance.SendAndDropNetPacket(pck);
	}

	public void SendGetShopYujieRecord(Action<NetBuffer, bool> onReceive = null)
	{
		NetPacket pck = NetPacket.New(589);
		AsyncRPCInvoke(pck, onReceive);
	}

	public void SendYujieShopItemLock(Dictionary<uint, ImperialStreetData> currentPurchase, Action<NetBuffer, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(590);
		netPacket.Write((uint)currentPurchase.Count);
		foreach (KeyValuePair<uint, ImperialStreetData> item in currentPurchase)
		{
			netPacket.Write(item.Key);
			netPacket.Write(item.Value.currentPurchaseData.buyItemCount);
		}
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendYujieBuyShopItem(ImperialStreetData currentdata, uint count, Action<NetBuffer, bool> onReceive)
	{
		NetPacket netPacket = NetPacket.New(591);
		netPacket.Write(1u);
		netPacket.Write(currentdata.spId);
		netPacket.Write(count);
		AsyncRPCInvoke(netPacket, onReceive);
	}

	public void SendCallScript(string scriptName, string scriptArgs = null)
	{
		NetPacket netPacket = NetPacket.New(250);
		netPacket.Write(scriptName);
		netPacket.Write(scriptArgs);
		SendAndDropNetPacket(netPacket);
	}

	public void SendLifeSkillEXPANDBag()
	{
		NetPacket pck = NetPacket.New(609);
		Instance.SendAndDropNetPacket(pck);
	}

	public void SendLifeSkillBAG_SIMPLE_PUT()
	{
		NetPacket pck = NetPacket.New(610);
		Instance.SendAndDropNetPacket(pck);
	}

	public void SendShenXingTeleport(uint mapType, uint mapId, Vector3 pos)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		NetPacket netPacket = NetPacket.New(511);
		netPacket.Write(mapType);
		netPacket.Write(mapId);
		netPacket.Write(pos);
		SendAndDropNetPacket(netPacket);
	}

	public void ShowErrorCode(int errCode, NetBuffer pck)
	{
		if (errCode == 0)
		{
			return;
		}
		string text = DBMgr.Instance.GetText((uint)errCode, STRING_TEXT_TYPE.ERROR_TEXT);
		if (!string.IsNullOrEmpty(text))
		{
			if (pck != null && !pck.IsReadableEmpty())
			{
				text = FormatArgs.NetPacket_Format(text, pck);
			}
			if ((long)errCode == 7001)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(text, bIsDiscardSame: false);
			}
			else
			{
				PromptBoxMgr.Instance.PopBubbleMessage(text);
			}
		}
	}

	public IEnumerator TestLatencyTime()
	{
		ResetLatencyTime();
		while (true)
		{
			float realtimeSinceStartup = MonotonicTime.realtimeSinceStartup;
			float num = realtimeSinceStartup - m_lastTestTime;
			if (!m_isTestWaitting)
			{
				if (num > 1f)
				{
					SendPing();
					m_isTestWaitting = true;
					m_lastTestTime = realtimeSinceStartup;
					yield return (object)new WaitForSeconds(0.033f);
				}
				else
				{
					yield return (object)new WaitForSeconds(1.01f - num);
				}
			}
			else
			{
				m_latencyTime = Math.Max(m_latencyTime, num);
				yield return null;
			}
		}
	}

	public void RefreshLatencyTime()
	{
		float latencyTime = MonotonicTime.realtimeSinceStartup - m_lastTestTime;
		m_latencyTime = latencyTime;
		m_isTestWaitting = false;
	}

	private void ResetLatencyTime()
	{
		m_latencyTime = 0f;
		m_lastTestTime = 0f;
		m_isTestWaitting = false;
	}

	public void BankCurrency(bool isToBank, ulong chequeNum, ObjGUID objGUID, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(496);
		netPacket.Write(isToBank);
		netPacket.Write(chequeNum);
		netPacket.Write(objGUID);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			if (value == 0)
			{
				cb?.Invoke();
			}
		});
	}

	public void BankSetPWD(string pwd)
	{
		NetPacket netPacket = NetPacket.New(493);
		netPacket.Write(pwd);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			if (value == 0)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.WAREHOUSE_SETPASSWORD_SUCCESSFUL);
			}
		});
	}

	public void BankLock(Action cb = null)
	{
		NetPacket pck = NetPacket.New(492);
		AsyncRPCInvoke(pck, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			if (value == 0)
			{
				cb?.Invoke();
			}
		});
	}

	public void BankUnlock(string pwd, Action<bool> cb = null)
	{
		NetPacket netPacket = NetPacket.New(491);
		netPacket.Write(pwd);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			cb?.Invoke(value == 0);
		});
	}

	public void BankModifyPWD(string m_old, string m_new, Action<bool> cb = null)
	{
		NetPacket netPacket = NetPacket.New(494);
		netPacket.Write(m_old);
		netPacket.Write(m_new);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			cb?.Invoke(value == 0);
		});
	}

	public void BankClearPWD()
	{
		NetPacket pck = NetPacket.New(495);
		SendAndDropNetPacket(pck);
	}

	public void NpcShopBuyItem(ObjGUID npcGuid, uint shopItemId, uint buyCount, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(499);
		netPacket.Write(npcGuid);
		netPacket.Write(shopItemId);
		netPacket.Write(buyCount);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			if (value == 0)
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.UPDATA_CHEQUE);
				cb?.Invoke();
			}
		});
	}

	public void NpcShopSell(ObjGUID npcGuid, byte itemSlotType, uint itemSlot, uint itemCount, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(497);
		netPacket.Write(npcGuid);
		netPacket.Write(itemSlotType);
		netPacket.Write(itemSlot);
		netPacket.Write(itemCount);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			if (value == 0)
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.UPDATA_CHEQUE);
				cb?.Invoke();
			}
		});
	}

	public void NpcShopBuyBack(ObjGUID npcGuid, uint index, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(498);
		netPacket.Write(npcGuid);
		netPacket.Write(index);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			if (value == 0)
			{
				MPEventManager.Instance.AddNewEvent(MPETypes.UPDATA_CHEQUE);
				cb?.Invoke();
			}
		});
	}

	public void NpcShopGetSoldItems(Action<List<Item>> cb)
	{
		NetPacket pck = NetPacket.New(500);
		AsyncRPCInvoke(pck, delegate(NetBuffer netBuffer, bool eof)
		{
			List<Item> list = new List<Item>();
			while (!netBuffer.IsReadableEmpty())
			{
				netBuffer.Read(out string value);
				inst_item_prop obj = new inst_item_prop();
				TextUnpacker unpacker = new TextUnpacker(value);
				obj.Load(unpacker);
				Item.FakeFromItemProp(obj, out var pItem);
				list.Add(pItem);
			}
			cb?.Invoke(list);
		});
	}

	public void StartGEMUnlock(uint itemSlotType, uint itemSlot, Action<bool> cb = null)
	{
		NetPacket netPacket = NetPacket.New(513);
		netPacket.Write(itemSlotType);
		netPacket.Write(itemSlot);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			cb?.Invoke(value == 0);
		});
	}

	public void StarGemEquipmentInlay(uint equipSlotType, uint equipSlot, uint targetSlotType, uint targetSlot, char index, Action<bool> cb = null)
	{
		NetPacket netPacket = NetPacket.New(514);
		netPacket.Write(equipSlotType);
		netPacket.Write(equipSlot);
		netPacket.Write(targetSlotType);
		netPacket.Write(targetSlot);
		netPacket.Write(index);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			cb?.Invoke(value == 0);
		});
	}

	public void StarGemEquipmentDismantle(uint equipSlotType, uint equipSlot, Action<bool> cb = null)
	{
		NetPacket netPacket = NetPacket.New(515);
		netPacket.Write(equipSlotType);
		netPacket.Write(equipSlot);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			cb?.Invoke(value == 0);
		});
	}

	public void StarGemDecomposeGem(uint equipSlotType, uint equipSlot, Action<bool> cb = null)
	{
		NetPacket netPacket = NetPacket.New(516);
		netPacket.Write(equipSlotType);
		netPacket.Write(equipSlot);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer pcks, bool eof)
		{
			pcks.Read(out int value);
			cb?.Invoke(value == 0);
		});
	}

	public void SendPickupItem(ObjGUID guid)
	{
		NetPacket netPacket = NetPacket.New(381);
		netPacket.Write(guid);
		netPacket.Write(-1);
		AsyncRPCInvoke(netPacket, (Action<NetBuffer, bool>)delegate
		{
		}, 5f);
	}

	public void SendDiscardItem(ItemSlotType type, uint slot)
	{
		NetPacket netPacket = NetPacket.New(110);
		netPacket.Write((byte)type);
		netPacket.Write(slot);
		SendAndDropNetPacket(netPacket);
	}

	public void SendUseItem(uint type, uint slot, uint num = 1u, string udata = null)
	{
		NetPacket netPacket = NetPacket.New(88);
		netPacket.Write(type);
		netPacket.Write(slot);
		netPacket.Write(num);
		if (!string.IsNullOrEmpty(udata))
		{
			netPacket.Write(udata);
		}
		SendAndDropNetPacket(netPacket);
	}

	public void SendDestoryItem(uint slot, uint num = 0u)
	{
		NetPacket netPacket = NetPacket.New(90);
		netPacket.Write(slot);
		netPacket.Write(num);
		SendAndDropNetPacket(netPacket);
	}

	public void SendArrangeItems(ItemSlotType type, uint statr = 0u, uint end = 35u)
	{
		NetPacket netPacket = NetPacket.New(92);
		netPacket.Write((int)type);
		netPacket.Write(statr);
		netPacket.Write(end);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSwapItem(ItemSlotType type, uint slot, ItemSlotType tgtType, uint tgtSlot = uint.MaxValue, ObjGUID npcGuid = default(ObjGUID))
	{
		NetPacket netPacket = NetPacket.New(94);
		netPacket.Write((int)type);
		netPacket.Write(slot);
		netPacket.Write((int)tgtType);
		netPacket.Write(tgtSlot);
		netPacket.Write(npcGuid);
		SendAndDropNetPacket(netPacket);
	}

	public void SendSplitItem(ItemSlotType type, uint slot, uint num = 1u)
	{
		NetPacket netPacket = NetPacket.New(96);
		netPacket.Write((int)type);
		netPacket.Write(slot);
		netPacket.Write(num);
		SendAndDropNetPacket(netPacket);
	}

	public void SendEquipItem(uint slot, uint tgtSlot = uint.MaxValue)
	{
		NetPacket netPacket = NetPacket.New(98);
		netPacket.Write(slot);
		netPacket.Write(tgtSlot);
		SendAndDropNetPacket(netPacket);
	}

	public void SendEquipMount(bool isEquip)
	{
		NetPacket netPacket = NetPacket.New(112);
		netPacket.Write(isEquip);
		AsyncRPCInvoke(netPacket, delegate(NetBuffer buff, bool eof)
		{
			buff.Read(out int value);
			if (value == 0)
			{
				Hero.Instance.Controller.ResetAppearce();
			}
		});
	}

	public void SendUnequipItem(uint slot, uint tgtSlot = uint.MaxValue)
	{
		NetPacket netPacket = NetPacket.New(100);
		netPacket.Write(slot);
		netPacket.Write(tgtSlot);
		SendAndDropNetPacket(netPacket);
	}

	public void SendHeroMovePathStart()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(47);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		netPacket.Write(Hero.Instance.GetNetPosition());
		netPacket.Write(Hero.Instance.GetNetDirection());
		Hero.Instance.GetPathMoveComponent().WriteToCreateUpdateMovePacket4Hero(netPacket);
		SendAndDropNetPacket(netPacket);
	}

	public void SendHeroMovePathSync()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(48);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		netPacket.Write(Hero.Instance.GetNetPosition());
		netPacket.Write(Hero.Instance.GetNetDirection());
		netPacket.Write(Hero.Instance.GetPathMoveComponent().GetMovePathCount());
		SendAndDropNetPacket(netPacket);
	}

	public void SendHeroMovePathStop(bool isKeepServerMoving)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(49);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		netPacket.Write(Hero.Instance.GetNetPosition());
		netPacket.Write(Hero.Instance.GetNetDirection());
		netPacket.Write(isKeepServerMoving);
		SendAndDropNetPacket(netPacket);
	}

	public void SendPlayerFlyState(int state, int subState)
	{
		NetPacket netPacket = NetPacket.New(50);
		netPacket.Write(state);
		netPacket.Write(subState);
		SendAndDropNetPacket(netPacket);
	}

	public void SendPlayerTurn()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(51);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		netPacket.Write(Hero.Instance.Controller.m_MeshObject.transform.localEulerAngles.y);
		SendAndDropNetPacket(netPacket);
	}

	public void SendPlayerMovementSync(bool bMoveStop, bool enterState)
	{
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(52);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		NetworkTransform.FromTransform(bMoveStop, Hero.Instance).ToNetPacket(netPacket);
		netPacket.Write(enterState);
		SendAndDropNetPacket(netPacket);
	}

	public void SendPlayerMovementStop(bool enterState)
	{
		MoveProver.Instance.FlushAllPathFrags();
		NetPacket netPacket = NetPacket.New(53);
		netPacket.Write(MoveProver.Instance.SpeedSyncInst);
		NetworkPosition.FromTransform(Hero.Instance).ToNetPacket(netPacket);
		netPacket.Write(enterState);
		SendAndDropNetPacket(netPacket);
	}

	public void SendMoveSpeedSyncResp(uint inst, uint key)
	{
		NetPacket netPacket = NetPacket.New(57);
		netPacket.Write(inst);
		netPacket.Write(key);
		SendAndDropNetPacket(netPacket);
	}

	public void SendTeleportDestination(uint mapId)
	{
		NetPacket netPacket = NetPacket.New(152);
		netPacket.Write(mapId);
		SendAndDropNetPacket(netPacket);
	}

	public void SendGetVIPStoreStatusTequan()
	{
		NetPacket netPacket = NetPacket.New(404);
		netPacket.Write(2);
		SendAndDropNetPacket(netPacket);
	}

	public void SendOperatingGetGroup()
	{
		NetPacket pck = NetPacket.New(342);
		SendAndDropNetPacket(pck);
	}

	public void SendOperatingGetList(int actGroup)
	{
		NetPacket netPacket = NetPacket.New(344);
		netPacket.Write(actGroup);
		SendAndDropNetPacket(netPacket);
	}

	public void SendOperatingGetDetail(ulong actUniqueKey)
	{
		NetPacket netPacket = NetPacket.New(346);
		netPacket.Write(actUniqueKey);
		SendAndDropNetPacket(netPacket);
	}

	public void SendOperatingGetShortHot(ulong actUniqueKey)
	{
		NetPacket netPacket = NetPacket.New(348);
		netPacket.Write(actUniqueKey);
		SendAndDropNetPacket(netPacket);
	}

	public void SendOperatingBuy(ulong actUniqueKey, uint index)
	{
		GameState.Instance.m_OperatingGetRewardIndex = index;
		NetPacket netPacket = NetPacket.New(354);
		netPacket.Write(actUniqueKey);
		netPacket.Write(index);
		SendAndDropNetPacket(netPacket);
	}

	public void SendOperatingGetReward(ulong actUniqueKey, uint index)
	{
		GameState.Instance.m_OperatingGetRewardIndex = index;
		NetPacket netPacket = NetPacket.New(357);
		netPacket.Write(actUniqueKey);
		netPacket.Write(index);
		SendAndDropNetPacket(netPacket);
	}

	public void SendOperatingGetQueryDeail(ulong actUniqueKey)
	{
		NetPacket netPacket = NetPacket.New(352);
		netPacket.Write(actUniqueKey);
		SendAndDropNetPacket(netPacket);
	}

	public void SendOperatingGetQueryShort(ulong actUniqueKey)
	{
		NetPacket netPacket = NetPacket.New(350);
		netPacket.Write(actUniqueKey);
		SendAndDropNetPacket(netPacket);
	}

	public GameSession()
	{
		m_rpcRespOpcode2S = 40;
		m_rpcRespOpcode2XS = 39;
	}

	protected override SessionHandleStatus HandlePacket(NetPacket pck)
	{
		return GameSessionHandler.Instance.HandlePacket(pck);
	}

	public override void OnConnected(string host, int port)
	{
		base.OnConnected(host, port);
		UnityHelper.LogInPackage("GameSession_OnConnected  ");
		MoveProver.Instance.Enable(Instance, 54, 7);
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.OnConnected;
		e.Params.Add(host);
		e.Params.Add(port);
		MPEventManager.Instance.AddNewEventSafe(e);
	}

	public override void OnDisconnected(KConnection.CloseConnectionBy closeConnectionBy)
	{
		base.OnDisconnected(closeConnectionBy);
		MoveProver.Instance.Disable();
		MPEventArgs e = new MPEventArgs();
		e.Type = MPETypes.OnDisconnected;
		e.Params.Add(closeConnectionBy);
		UnityHelper.LogInPackage("GameSession_OnDisconnected  " + closeConnectionBy);
		MPEventManager.Instance.AddNewEventSafe(e);
	}

	public static void OnMPEventHandler(MPEventArgs args)
	{
		switch (args.Type)
		{
		case MPETypes.OnConnected:
			AppGame.Instance.InvokeRepeating(Instance.Tick, 1f, "GameSession");
			AppGame.Instance.StartCoroutine(Instance.TestLatencyTime(), "GameSession");
			AppGame.Instance.StartCoroutine(WaitMmorpgLogin(), "GameSession");
			Instance.SendHello();
			UnityHelper.LogInPackage("GameSessopm_OnMPEventHandler_OnConnected");
			break;
		case MPETypes.OnDisconnected:
			AppGame.Instance.StopCoroutine("GameSession");
			GameState.Instance.IsInWorld = false;
			Instance.Reset();
			if ((KConnection.CloseConnectionBy)args.Params[0] == KConnection.CloseConnectionBy.Shutdown)
			{
				UnityHelper.LogInPackage("GameSessopm_OnMPEventHandler_BackToLoginView");
				AppGame.Instance.BackToLoginView();
			}
			break;
		}
	}

	public static IEnumerator WaitMmorpgLogin()
	{
		DataManager.Instance.IsLoadDBFinished = false;
		while (!DataManager.Instance.IsLoadDBFinished)
		{
			yield return null;
		}
		UnityHelper.LogInPackage("GameSession   WaitMmorpgLogin");
		Instance.SendMmorpgLogin(AppState.Instance.GsLogicId, LoginServer.Instance.AccountId);
	}

	public static IEnumerator RetryMmorpgLogin()
	{
		UnityHelper.LogInPackage("GameSession_RetryMmorpgLogin");
		Instance.ShutdownSession();
		yield return LoginServer.Instance.StartLogin(LoginServer.Instance.AccountUsername, LoginServer.Instance.AccountPassword);
		GameServerInfo v = ServerDataCache.Instance._serverListConfig.defaultRecommandServer.V;
		Instance.ConnectServer(v.ExternalIP, v.ExternalPort);
	}
}
