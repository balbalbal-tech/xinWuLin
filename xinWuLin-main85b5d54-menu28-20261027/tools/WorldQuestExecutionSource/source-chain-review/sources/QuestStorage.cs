using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuestStorage
{
	public enum QuestCurType
	{
		NeedAccept,
		Doing,
		Finished
	}

	private readonly Hero m_pOwner;

	private readonly List<QuestLog> m_allQuestLog;

	private readonly Dictionary<uint, QuestLog> m_allFakeQuestLog;

	private readonly Dictionary<uint, QUEST_STATUS> m_allQuestWatchStatus;

	public bool m_newAvailable;

	public List<QuestLog> GetAllQuestLog()
	{
		return m_allQuestLog;
	}

	public Dictionary<uint, QUEST_STATUS> GetAllQuestWatchStatus()
	{
		return m_allQuestWatchStatus;
	}

	public Dictionary<uint, QuestLog> GetAllFakeQuestLog()
	{
		return m_allFakeQuestLog;
	}

	public QuestStorage(Hero pOwner)
	{
		m_pOwner = pOwner;
		m_allQuestLog = new List<QuestLog>(16);
		m_allFakeQuestLog = new Dictionary<uint, QuestLog>(16);
		m_allQuestWatchStatus = new Dictionary<uint, QUEST_STATUS>(16);
	}

	public void CleanStorage()
	{
		m_allQuestLog.Clear();
		m_allFakeQuestLog.Clear();
		m_allQuestWatchStatus.Clear();
	}

	public void LoadFromCreatePacket(NetPacket recvPack)
	{
		CleanStorage();
		recvPack.Read(out ushort value);
		for (ushort num = 0; num < value; num++)
		{
			QuestLog pQuestLog = CreateQuestByPacket(recvPack);
			m_allQuestLog.Insert(0, pQuestLog);
			MPEventManager.Instance.AddNewEvent(delegate
			{
				AutoQuest.Instance.TryTriggerNextStep(pQuestLog.GetQuestTypeID(), QuestWhenType.Accept);
			});
		}
		recvPack.Read(out value);
		for (ushort num2 = 0; num2 < value; num2++)
		{
			recvPack.Read(out uint questTypeID);
			recvPack.Read(out sbyte value2);
			if (DBMgr.Instance.tblQuestPrototype.GetEntry(questTypeID, out var value3))
			{
				if (IsCareQuestStatus(value3, (QUEST_STATUS)value2))
				{
					m_allQuestWatchStatus[questTypeID] = (QUEST_STATUS)value2;
					if (value2 == 4)
					{
						MPEventManager.Instance.AddNewEvent(delegate
						{
							AutoQuest.Instance.TrySwitchQuest(questTypeID);
						});
					}
				}
				MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_ADD, questTypeID);
			}
		}
	}

	public QuestLog FakeSpecialQuestLog(QuestPrototype pQuestProto, inst_quest_prop questProp)
	{
		QuestLog questLog = new QuestLog();
		questLog.Fake(pQuestProto, questProp);
		return questLog;
	}

	public QuestLog CreateAndGetFakeQuestLog(uint questTypeID)
	{
		if (m_allFakeQuestLog.TryGetValue(questTypeID, out var value))
		{
			return value;
		}
		QuestPrototype entry = DBMgr.Instance.tblQuestPrototype.GetEntry(questTypeID);
		if (entry != null)
		{
			value = new QuestLog();
			value.Fake(entry);
			m_allFakeQuestLog.Add(questTypeID, value);
			return value;
		}
		return null;
	}

	private static QuestLog CreateQuestByPacket(NetPacket recvPack)
	{
		QuestLog questLog = new QuestLog();
		inst_quest_prop inst_quest_prop2 = new inst_quest_prop();
		inst_quest_prop2.Load(recvPack);
		QuestPrototype pQuestProto = null;
		if ((inst_quest_prop2.questStatus & 0x10000) != 0)
		{
			pQuestProto = DBMgr.Instance.tblQuestPrototype.GetEntry(inst_quest_prop2.questTypeID);
			pQuestProto = CreatePrototypeByPacket(recvPack, pQuestProto, inst_quest_prop2.questStatus);
		}
		questLog.Load(pQuestProto, inst_quest_prop2);
		return questLog;
	}

	private static QuestPrototype CreatePrototypeByPacket(NetPacket recvPack, QuestPrototype pQuestProto, uint questStatus)
	{
		pQuestProto = Utils.MemberwiseClone(pQuestProto);
		if ((questStatus & 0x20000) != 0)
		{
			pQuestProto.questConditions = new List<QuestCondition>();
			recvPack.Read(out byte value);
			for (byte b = 0; b < value; b++)
			{
				QuestCondition questCondition = new QuestCondition();
				questCondition.LoadFromBuffer(recvPack);
				pQuestProto.questConditions.Add(questCondition);
			}
		}
		if ((questStatus & 0x40000) != 0)
		{
			pQuestProto.questRewardCheques = new List<QuestChequeReward>();
			recvPack.Read(out ushort value2);
			for (ushort num = 0; num < value2; num++)
			{
				QuestChequeReward questChequeReward = new QuestChequeReward();
				questChequeReward.LoadFromBuffer(recvPack);
				pQuestProto.questRewardCheques.Add(questChequeReward);
			}
			pQuestProto.questRewardItems = new List<QuestItemReward>();
			recvPack.Read(out value2);
			for (ushort num2 = 0; num2 < value2; num2++)
			{
				QuestItemReward questItemReward = new QuestItemReward();
				questItemReward.LoadFromBuffer(recvPack);
				pQuestProto.questRewardItems.Add(questItemReward);
			}
		}
		if ((questStatus & 0x80000) != 0)
		{
			for (int i = 0; i < 5; i++)
			{
				recvPack.Read(out uint value3);
				pQuestProto.questBeforeDialogues[i] = value3;
			}
			for (int j = 0; j < 5; j++)
			{
				recvPack.Read(out uint value4);
				pQuestProto.questAfterDialogues[j] = value4;
			}
		}
		if ((questStatus & 0x100000) != 0)
		{
			recvPack.Read(out pQuestProto.questSubClass);
		}
		if ((questStatus & 0x200000) != 0)
		{
			pQuestProto.questVerifier = new QuestObjInst();
			pQuestProto.questVerifier.LoadFromBuffer(recvPack);
		}
		return pQuestProto;
	}

	public void HandleCreateQuestPacket(NetPacket recvPack)
	{
		QuestLog questLog = CreateQuestByPacket(recvPack);
		m_allQuestLog.Insert(0, questLog);
		m_allFakeQuestLog.Remove(questLog.GetQuestTypeID());
		MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_ADD, questLog.GetQuestTypeID());
		AutoQuest.Instance.TryTriggerNextStep(questLog.GetQuestTypeID(), QuestWhenType.Accept);
		if (!questLog.GetQuestProto().questFlags.isCantSfxHint)
		{
			PromptBoxMgr.Instance.PopPromtTextBubblingBox(QuestPrompt.PromptText.E_JieQu);
		}
		uint value = DataManager.GetGlobalValue(global_value_Id.TreasureMapScriptQuestID).value;
		if (questLog.GetQuestTypeID() == value)
		{
			string mapName = TextMgr.GetMapName(DBMgr.Instance.tblStaticObjectSpawn.GetEntry(questLog.GetQuestProto().questConditions[0].conditionArgs[1]).map_id);
			string arg = string.Format(TextMgr.GetText4UI(Text4UI.Quest_TreasureMap_Hyperlink), mapName, questLog.GetQuestTypeID());
			string text = string.Format(questLog.QuestNotDone, arg);
			PromptBoxMgr.Instance.PopNoticeMessage(text);
			Hero.Instance.GoToQuester(value);
		}
		if (questLog.GetQuestTypeID() != DataManager.GetGlobalValue(global_value_Id.NoviceGuideTaskMoveNpcSide).u32Vals[0])
		{
			Hero.Instance.Controller.m_TutorialComponent.TriggerTutorial(TutorialTrigger.TUTORIAL_TRIGGER_TYPE.TTT_MISSION_ACCEPT, questLog.GetQuestTypeID());
		}
	}

	public void HandleRemoveQuestPacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			m_allQuestLog.Remove(questLog);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_REMOVE, questLog.GetQuestTypeID());
			AutoQuest.Instance.TryTriggerNextStep(questLog.GetQuestTypeID(), QuestWhenType.Cancel);
		}
	}

	public void HandleUpdateQuestPacket(NetPacket recvPack)
	{
		inst_quest_prop inst_quest_prop2 = new inst_quest_prop();
		inst_quest_prop2.Load(recvPack);
		int num = FindQuestIndex(inst_quest_prop2.questTypeID);
		if (num != -1)
		{
			m_allQuestLog[num].Update(inst_quest_prop2);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_UPDATE, inst_quest_prop2.questTypeID);
			AutoQuest.Instance.TryContinueNextCondition(m_allQuestLog[num]);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_ACCEPTABLE_UPDATE);
		}
	}

	public void HandleSubmitQuestPacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			m_allQuestLog.Remove(questLog);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_ACCEPTABLE_UPDATE);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_REMOVE, value);
			AutoQuest.Instance.TryTriggerNextStep(value, QuestWhenType.Submit);
			if (!questLog.GetQuestProto().questFlags.isCantSfxHint)
			{
				PromptBoxMgr.Instance.PopPromtTextBubblingBox(QuestPrompt.PromptText.E_WanCheng);
			}
		}
		Hero.Instance.Controller.m_TutorialComponent.TriggerTutorial(TutorialTrigger.TUTORIAL_TRIGGER_TYPE.TTT_MISSION_COMPLETE, value);
	}

	public void HandleQuestFinishPacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_BECANFINISHED, questLog.GetQuestTypeID());
			AutoQuest.Instance.TryTriggerNextStep(questLog.GetQuestTypeID(), QuestWhenType.Finish);
		}
	}

	public void HandleQuestFailedPacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			questLog.GetQuestProp().questStatus |= 2u;
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_FAILED, questLog.GetQuestTypeID());
			AutoQuest.Instance.TryTriggerNextStep(questLog.GetQuestTypeID(), QuestWhenType.Failed);
		}
	}

	public void HandleQuestHidePacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			recvPack.Read(out bool value2);
			if (value2)
			{
				questLog.GetQuestProp().questStatus |= 4u;
			}
			else
			{
				questLog.GetQuestProp().questStatus &= 4294967291u;
			}
		}
	}

	public void HandleUpdateQuestArgsPacket(NetPacket recvPack)
	{
		Dictionary<byte, long> dictionary = null;
		recvPack.Read(out uint value);
		recvPack.Read(out byte value2);
		if (value2 != 0)
		{
			dictionary = new Dictionary<byte, long>(value2);
			for (byte b = 0; b < value2; b++)
			{
				recvPack.Read(out byte value3);
				recvPack.Read(out long value4);
				dictionary.Add(value3, value4);
			}
		}
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			questLog.UpdateArgs(dictionary);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_UPDATE, questLog.GetQuestTypeID());
		}
	}

	public void HandleUpdateQuestStrArgsPacket(NetPacket recvPack)
	{
		Dictionary<string, string> dictionary = null;
		recvPack.Read(out uint value);
		recvPack.Read(out byte value2);
		if (value2 != 0)
		{
			dictionary = new Dictionary<string, string>(value2);
			for (byte b = 0; b < value2; b++)
			{
				recvPack.Read(out string value3);
				recvPack.Read(out string value4);
				dictionary.Add(value3, value4);
			}
		}
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			questLog.UpdateStrArgs(dictionary);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_UPDATE, questLog.GetQuestTypeID());
		}
	}

	public void HandleUpdateQuestExpireTime(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		recvPack.Read(out long value2);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			questLog.UpdateExpireTime(value2);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_UPDATE, questLog.GetQuestTypeID());
		}
	}

	public void HandleUpdateQuestPrototypePacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			QuestPrototype pQuestProto = CreatePrototypeByPacket(recvPack, questLog.GetQuestProto(), questLog.GetQuestProp().questStatus);
			questLog.UpdatePrototype(pQuestProto);
			MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_UPDATE, questLog.GetQuestTypeID());
		}
	}

	public void HandleUpdateQuestWatchStatusPacket(NetPacket recvPack)
	{
		while (!recvPack.IsReadableEmpty())
		{
			recvPack.Read(out uint value);
			recvPack.Read(out sbyte value2);
			if (!DBMgr.Instance.tblQuestPrototype.GetEntry(value, out var value3))
			{
				continue;
			}
			if (IsCareQuestStatus(value3, (QUEST_STATUS)value2))
			{
				m_allQuestWatchStatus[value] = (QUEST_STATUS)value2;
				if (value2 == 4)
				{
					m_newAvailable = true;
					AutoQuest.Instance.TrySwitchQuest(value);
				}
			}
			else
			{
				m_allQuestWatchStatus.Remove(value);
			}
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.QUEST_ACCEPTABLE_UPDATE);
	}

	public void HandleChangeQuestPrototypePacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		recvPack.Read(out uint value2);
		QuestLog questLog = GetQuestLog(value);
		if (questLog != null)
		{
			QuestPrototype pQuestProto = CreatePrototypeByPacket(recvPack, DBMgr.Instance.tblQuestPrototype.GetEntry(value2), questLog.GetQuestProp().questStatus);
			questLog.ChangePrototype(pQuestProto);
			questLog.Load(pQuestProto, questLog.GetQuestProp());
		}
	}

	public void HandleQueryQuestNavigationRespPacket(NetPacket recvPack)
	{
		recvPack.Read(out uint value);
		int num = FindQuestIndex(value);
		if (num != -1)
		{
			recvPack.Read(out sbyte value2);
			m_allQuestLog[num].LoadNavData(value2, recvPack);
		}
	}

	public QUEST_STATUS GetQuestStatus(uint questTypeID)
	{
		if (!m_allQuestWatchStatus.TryGetValue(questTypeID, out var value))
		{
			return QUEST_STATUS.QMGR_QUEST_NOT_AVAILABLE;
		}
		return value;
	}

	public static bool IsQuestRelationWithNpc(QuestPrototype proto, Creature pCreature)
	{
		uint questConditionId = pCreature.GetQuestConditionId((QuestObjType)proto.questVerifier.objType);
		uint questConditionId2 = pCreature.GetQuestConditionId((QuestObjType)proto.questPublisher.objType);
		if ((proto.questVerifier.objID == questConditionId && questConditionId != 0) || (proto.questPublisher.objID == questConditionId2 && questConditionId2 != 0))
		{
			foreach (QuestCondition questCondition in proto.questConditions)
			{
				if (questCondition != null && questCondition.conditionIds != null && IsConditionRelationWithNpc(questCondition, pCreature))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsConditionRelationWithNpc(QuestCondition condition, Creature pCreature)
	{
		uint num = 0u;
		switch ((QuestConditionType)condition.conditionType)
		{
		case QuestConditionType.TalkNPC:
		case QuestConditionType.PlayExplorer:
			num = pCreature.GetQuestConditionId((QuestObjType)condition.conditionArgs[0]);
			if (condition.conditionIds.Contains(num))
			{
				return true;
			}
			break;
		case QuestConditionType.SubmitItem:
			num = pCreature.GetQuestConditionId((QuestObjType)condition.conditionArgs[0]);
			if (condition.conditionArgs.Count == 1 || condition.conditionArgs[1] == num)
			{
				return true;
			}
			break;
		}
		return false;
	}

	public QuestLog GetQuestLogAsFarAsPossible(uint questTypeID)
	{
		if (questTypeID != 0)
		{
			QuestLog questLog;
			if ((questLog = GetQuestLog(questTypeID)) != null)
			{
				return questLog;
			}
			return CreateAndGetFakeQuestLog(questTypeID);
		}
		return null;
	}

	public Dictionary<uint, QUEST_STATUS> GetNPCWatchQuests(Creature pCreature)
	{
		Dictionary<uint, QUEST_STATUS> dictionary = new Dictionary<uint, QUEST_STATUS>();
		foreach (KeyValuePair<uint, QUEST_STATUS> item in m_allQuestWatchStatus)
		{
			QuestPrototype entry = DBMgr.Instance.tblQuestPrototype.GetEntry(item.Key);
			uint questConditionId = pCreature.GetQuestConditionId((QuestObjType)entry.questPublisher.objType);
			if (questConditionId == entry.questPublisher.objID && questConditionId != 0)
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}

	public Dictionary<QuestCurType, List<QuestLog>> GetNpcRelationQuests(Creature pCreature, out uint count)
	{
		Dictionary<QuestCurType, List<QuestLog>> dictionary = new Dictionary<QuestCurType, List<QuestLog>>();
		dictionary.Add(QuestCurType.NeedAccept, new List<QuestLog>());
		dictionary.Add(QuestCurType.Doing, new List<QuestLog>());
		dictionary.Add(QuestCurType.Finished, new List<QuestLog>());
		count = 0u;
		if (pCreature == null)
		{
			return dictionary;
		}
		foreach (KeyValuePair<uint, QUEST_STATUS> nPCWatchQuest in GetNPCWatchQuests(pCreature))
		{
			QuestLog questLog = CreateAndGetFakeQuestLog(nPCWatchQuest.Key);
			if (!questLog.GetQuestProto().questFlags.isHideTracker)
			{
				count++;
				dictionary[QuestCurType.NeedAccept].Add(questLog);
			}
		}
		foreach (QuestLog item in m_allQuestLog)
		{
			QuestPrototype questProto = item.GetQuestProto();
			if (item.IsFinished())
			{
				uint questConditionId = pCreature.GetQuestConditionId((QuestObjType)questProto.questVerifier.objType);
				if (questConditionId == questProto.questVerifier.objID && questConditionId != 0)
				{
					count++;
					dictionary[QuestCurType.Finished].Add(item);
				}
				continue;
			}
			if (IsQuestRelationWithNpc(questProto, pCreature))
			{
				count++;
				dictionary[QuestCurType.Doing].Add(item);
				continue;
			}
			int num = Utils.ListCount(questProto.questConditions);
			for (int i = 0; i < num; i++)
			{
				if (!item.IsFinished() && questProto.questPublisher.objID == questProto.questVerifier.objID && questProto.questPublisher.objID == pCreature.m_spawnId)
				{
					count++;
					dictionary[QuestCurType.Doing].Add(item);
					break;
				}
			}
		}
		return dictionary;
	}

	public QuestLog GetQuestLogByCondition(QuestConditionType type, out int condIdx)
	{
		condIdx = -1;
		foreach (QuestLog item in m_allQuestLog)
		{
			if ((condIdx = item.FindQuestConditionIndex(type)) != -1)
			{
				return item;
			}
		}
		return null;
	}

	public QuestLog GetQuestLogByClass(QuestClass questClass)
	{
		int num = FindQuestIndexByClass(questClass);
		if (num == -1)
		{
			return null;
		}
		return m_allQuestLog[num];
	}

	public QuestLog GetQuestLog(uint questTypeID)
	{
		int num = FindQuestIndex(questTypeID);
		if (num == -1)
		{
			return null;
		}
		return m_allQuestLog[num];
	}

	private int FindQuestIndexByClass(QuestClass questClass)
	{
		return m_allQuestLog.FindIndex((QuestLog pQuestLog) => pQuestLog.GetQuestClass() == questClass);
	}

	private int FindQuestIndex(uint questTypeID)
	{
		return m_allQuestLog.FindIndex((QuestLog pQuestLog) => pQuestLog.GetQuestTypeID() == questTypeID);
	}

	public static bool IsCareQuestStatus(QuestPrototype pQuestProto, QUEST_STATUS questStatus)
	{
		return questStatus switch
		{
			QUEST_STATUS.QMGR_QUEST_AVAILABLELOW_LEVEL => Utils.BIT_ISSET(pQuestProto.questShow, 0), 
			QUEST_STATUS.QMGR_QUEST_AVAILABLELACK_CHEQUE => Utils.BIT_ISSET(pQuestProto.questShow, 1), 
			QUEST_STATUS.QMGR_QUEST_AVAILABLELACK_ITEM => Utils.BIT_ISSET(pQuestProto.questShow, 2), 
			QUEST_STATUS.QMGR_QUEST_AVAILABLE => true, 
			_ => false, 
		};
	}

	public IEnumerator CheckQuestTooltipButton()
	{
		while (true)
		{
			yield return (object)new WaitForSeconds(1f);
			if (AutoQuest.Instance.IsAuto())
			{
				continue;
			}
			foreach (QuestLog item in m_allQuestLog)
			{
				if (item.QuestTooltipButton == -1 && item.CanShowTooltipButton(out var condIdx, out var objType, out var objID))
				{
					item.RunExecuteQuest(condIdx, objType, objID);
				}
			}
		}
	}
}
