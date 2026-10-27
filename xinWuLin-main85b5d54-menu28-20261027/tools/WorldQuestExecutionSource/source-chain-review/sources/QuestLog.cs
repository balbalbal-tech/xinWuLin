using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CodeShare;
using UnityEngine;

public class QuestLog : UIItemData
{
	private QuestPrototype m_pQuestProto;

	private inst_quest_prop m_questProp;

	private Dictionary<int, QuestNavData> m_questNavDatas;

	public bool isSelected;

	public int sortValue;

	public string QuestName { get; private set; }

	public string QuestDesc { get; private set; }

	public string QuestIntro { get; private set; }

	public string QuestDone { get; private set; }

	public string QuestNotDone { get; private set; }

	private string QuestCustomize { get; set; }

	public string QuestTraceBar { get; set; }

	public string QuestTraceBarTail { get; set; }

	public ulong QuestRing { get; private set; }

	public int QuestTooltipButton { get; set; }

	public int QuestExecuteCondIdx { get; private set; }

	public bool IsFake { get; private set; }

	public uint GetQuestTypeID()
	{
		return m_pQuestProto.questTypeID;
	}

	public uint GetQuestLeftId()
	{
		return m_pQuestProto.questLeftId;
	}

	public QuestClass GetQuestClass()
	{
		return (QuestClass)m_pQuestProto.questClass;
	}

	public QuestPrototype GetQuestProto()
	{
		return m_pQuestProto;
	}

	public inst_quest_prop GetQuestProp()
	{
		return m_questProp;
	}

	public QuestPrototype.Flags GetQuestFlags()
	{
		return m_pQuestProto.questFlags;
	}

	public uint GetQuestLabelType()
	{
		return m_pQuestProto.questClass;
	}

	public QuestLog()
	{
		IsFake = false;
		m_questNavDatas = new Dictionary<int, QuestNavData>();
		QuestTooltipButton = -1;
		QuestExecuteCondIdx = -1;
	}

	public bool Fake(QuestPrototype pQuestProto, inst_quest_prop questProp = null)
	{
		IsFake = true;
		m_questProp = questProp;
		if (m_questProp == null)
		{
			questProp = new inst_quest_prop();
		}
		questProp.questTypeID = pQuestProto.questTypeID;
		int num = Utils.ListCount(pQuestProto.questConditions);
		if (Utils.ListCount(questProp.questConditions) != num)
		{
			questProp.questConditions = new List<inst_quest_prop.Condition>(Enumerable.Repeat(default(inst_quest_prop.Condition), num));
		}
		return Load(pQuestProto, questProp);
	}

	public void SetQuestPrototype(QuestPrototype pQuestProt)
	{
		m_pQuestProto = pQuestProt;
	}

	public bool Load(QuestPrototype pQuestProto, inst_quest_prop questProp)
	{
		if (questProp.questTypeID == 0)
		{
			return false;
		}
		if (pQuestProto == null)
		{
			pQuestProto = DBMgr.Instance.tblQuestPrototype.GetEntry(questProp.questTypeID);
			if (pQuestProto == null)
			{
				return false;
			}
		}
		if (pQuestProto.questTypeID != questProp.questTypeID)
		{
			return false;
		}
		m_pQuestProto = pQuestProto;
		m_questProp = questProp;
		QuestName = TextMgr.GetQuestName(questProp.questTypeID);
		QuestDesc = TextMgr.GetQuestDesc(questProp.questTypeID);
		QuestIntro = TextMgr.GetQuestIntro(questProp.questTypeID);
		QuestDone = TextMgr.GetQuestDone(questProp.questTypeID);
		QuestNotDone = TextMgr.GetQuestNotDone(questProp.questTypeID);
		QuestCustomize = TextMgr.GetQuestCustomize(questProp.questTypeID);
		QuestTraceBar = TextMgr.GetQuestTraceBar(questProp.questTypeID);
		QuestTraceBarTail = TextMgr.GetQuestTraceBarTail(questProp.questTypeID);
		ApplyQuestArgs();
		return true;
	}

	public bool Update(inst_quest_prop questProp)
	{
		if (m_questProp.questTypeID != questProp.questTypeID)
		{
			return false;
		}
		m_questProp = questProp;
		return true;
	}

	public void UpdatePrototype(QuestPrototype pQuestProto)
	{
		m_pQuestProto = pQuestProto;
	}

	public void ChangePrototype(QuestPrototype pQuestProto)
	{
		m_pQuestProto = pQuestProto;
		m_questProp.questTypeID = pQuestProto.questTypeID;
	}

	public void UpdateExpireTime(long questExpireTime)
	{
		m_questProp.questExpireTime = questExpireTime;
	}

	public void UpdateStrArgs(Dictionary<string, string> questStrArgs)
	{
		m_questProp.questStrArgs = questStrArgs;
	}

	public void UpdateArgs(Dictionary<byte, long> questArgs)
	{
		m_questProp.questArgs = questArgs;
		ApplyQuestArgs();
	}

	private void ApplyQuestArgs()
	{
		if (m_questProp.questArgs == null)
		{
			return;
		}
		if (m_questProp.questArgs.TryGetValue(1, out var value))
		{
			QuestName = TextMgr.GetText((ulong)value);
		}
		else
		{
			QuestName = TextMgr.GetQuestName(m_questProp.questTypeID);
		}
		if (m_questProp.questArgs.TryGetValue(2, out value))
		{
			QuestDesc = TextMgr.GetText((ulong)value);
			string questQuestDescCustomTemplateArgs = GetQuestQuestDescCustomTemplateArgs(0);
			if (questQuestDescCustomTemplateArgs != null && questQuestDescCustomTemplateArgs != "null")
			{
				QuestDesc = FormatArgs.TextUnpacker_Format(QuestDesc, new TextUnpacker(questQuestDescCustomTemplateArgs));
			}
		}
		else
		{
			QuestDesc = TextMgr.GetQuestDesc(m_questProp.questTypeID);
		}
		if (m_questProp.questArgs.TryGetValue(3, out value))
		{
			QuestTraceBar = TextMgr.GetText((ulong)value);
		}
		else
		{
			QuestTraceBar = TextMgr.GetQuestTraceBar(m_questProp.questTypeID);
		}
		if (m_questProp.questArgs.TryGetValue(4, out value))
		{
			QuestCustomize = TextMgr.GetText((ulong)value);
		}
		else
		{
			QuestCustomize = TextMgr.GetQuestCustomize(m_questProp.questTypeID);
		}
		if (m_questProp.questArgs.TryGetValue(5, out var value2))
		{
			QuestRing = (ulong)value2;
		}
		else
		{
			QuestRing = 0uL;
		}
	}

	public bool LoadNavData(int navIdx, NetBuffer recvPacket)
	{
		QuestNavData questNavData = new QuestNavData();
		recvPacket.Read(out questNavData.objType);
		recvPacket.Read(out questNavData.objID);
		recvPacket.Read(out questNavData.instGuid);
		recvPacket.Read(out questNavData.tgtPos);
		recvPacket.Read(out questNavData.keepDist);
		m_questNavDatas[navIdx] = questNavData;
		return true;
	}

	public void ForeachCondition(Action<QuestCondition, inst_quest_prop.Condition> cb)
	{
		for (int i = 0; i < m_pQuestProto.questConditions.Count; i++)
		{
			cb(m_pQuestProto.questConditions[i], m_questProp.questConditions[i]);
		}
	}

	public bool IsFinished()
	{
		if (IsStatusFailed())
		{
			return false;
		}
		if (IsStatusFinished())
		{
			return true;
		}
		if (!IsConditionsReached())
		{
			return false;
		}
		return true;
	}

	private bool IsConditionsReached()
	{
		if (m_pQuestProto.questConditions == null)
		{
			return false;
		}
		int count = m_pQuestProto.questConditions.Count;
		if (m_pQuestProto.questFlags.isAnyCondition)
		{
			for (int i = 0; i < count; i++)
			{
				if (m_questProp.questConditions[i].progress >= (long)m_pQuestProto.questConditions[i].conditionNum)
				{
					return true;
				}
			}
			return count == 0;
		}
		for (int j = 0; j < count; j++)
		{
			if (m_questProp.questConditions[j].progress < (long)m_pQuestProto.questConditions[j].conditionNum)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsConditionReached(int condIdx)
	{
		return m_questProp.questConditions[condIdx].progress >= (long)m_pQuestProto.questConditions[condIdx].conditionNum;
	}

	public bool IsStatusFinished()
	{
		return (m_questProp.questStatus & 1) != 0;
	}

	public bool IsStatusFailed()
	{
		return (m_questProp.questStatus & 2) != 0;
	}

	public bool IsStatusProcessing()
	{
		if (!IsStatusFailed() && !IsStatusFinished())
		{
			return !IsFake;
		}
		return false;
	}

	public int FindNextUnfinishedQuestCondition()
	{
		for (int i = 0; i < m_pQuestProto.questConditions.Count; i++)
		{
			if ((long)m_pQuestProto.questConditions[i].conditionNum > m_questProp.questConditions[i].progress)
			{
				return i;
			}
		}
		return -1;
	}

	public int FindQuestConditionIndex(QuestConditionType type)
	{
		return m_pQuestProto.questConditions.FindIndex((QuestCondition questCondition) => questCondition.conditionType == (uint)type);
	}

	public QuestLog GetFinalQuest4AutoAction(int condIdx = -1)
	{
		if (condIdx == -1 && (condIdx = FindNextUnfinishedQuestCondition()) == -1)
		{
			return null;
		}
		QuestCondition questCondition = m_pQuestProto.questConditions[condIdx];
		if (questCondition.conditionType == 12)
		{
			QuestStorage questStorage = Hero.Instance.GetQuestStorage();
			foreach (uint conditionId in questCondition.conditionIds)
			{
				QuestLog questLog = questStorage.GetQuestLog(conditionId);
				if (questLog != null)
				{
					if (questLog.IsFake)
					{
						return questLog;
					}
					QuestLog finalQuest4AutoAction = questLog.GetFinalQuest4AutoAction();
					if (finalQuest4AutoAction != null)
					{
						return finalQuest4AutoAction;
					}
					return questLog;
				}
			}
			uint questTypeID = questCondition.conditionIds[0];
			return questStorage.GetQuestLogAsFarAsPossible(questTypeID);
		}
		return null;
	}

	public QuestNavData GetQuestNavData(sbyte navIdx)
	{
		if (!m_questNavDatas.TryGetValue(navIdx, out var value))
		{
			return null;
		}
		return value;
	}

	public WaitRPCPacketResp RPCQueryQuestNavigation(sbyte navIdx)
	{
		NetPacket netPacket = NetPacket.New(140);
		netPacket.Write(m_questProp.questTypeID);
		netPacket.Write(navIdx);
		return GameSession.Instance.RPCInvokeAndDropNetPacket(netPacket);
	}

	public static sbyte GetNavIdx4Publisher(QuestPrototype pQuestProto)
	{
		if (pQuestProto.questFlags.isStoryMode && pQuestProto.questFlags.isEnterSceneAeap && GameState.Instance.TID != 2)
		{
			return -3;
		}
		return -1;
	}

	public static sbyte GetNavIdx4Verifier(QuestPrototype pQuestProto)
	{
		if (pQuestProto.questFlags.isStoryMode && !pQuestProto.questFlags.isLeaveSceneAeap && GameState.Instance.TID != 2)
		{
			return -3;
		}
		return -2;
	}

	public static sbyte GetNavIdx4Condition(QuestPrototype pQuestProto, int condIdx)
	{
		if (pQuestProto.questFlags.isStoryMode && GameState.Instance.TID != 2)
		{
			return -3;
		}
		return (sbyte)condIdx;
	}

	public string GetQuestNotDoneLog()
	{
		_ = string.Empty;
		if (string.IsNullOrEmpty(QuestNotDone))
		{
			return QuestNotDone;
		}
		StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
		int num = Utils.ListCount(m_pQuestProto.questConditions);
		for (int i = 0; i < num; i++)
		{
			builder.Append(GetQuestProgress(i));
		}
		return StringBuilderManager.Instance.FreeBuilder(builder);
	}

	private string GetQuestProgress(int condIdx)
	{
		string questNotDone = QuestNotDone;
		if (string.IsNullOrEmpty(questNotDone))
		{
			return null;
		}
		int num = 1;
		for (int i = 0; i < condIdx; i++)
		{
			if ((num = questNotDone.IndexOf("- ", num)) != -1)
			{
				num += 2;
				continue;
			}
			return string.Empty;
		}
		int num2 = questNotDone.IndexOf("- ", num);
		questNotDone = ((condIdx != 0) ? questNotDone.Substring((num != 0) ? (num - 3) : 0, ((num2 != -1) ? num2 : questNotDone.Length) - num + 3) : questNotDone.Substring((num != 0) ? (num - 1) : 0, ((num2 != -1) ? num2 : questNotDone.Length) - num));
		if (m_questProp.questConditions[condIdx].progress >= (long)m_pQuestProto.questConditions[condIdx].conditionNum || IsFinished())
		{
			return StringBuilderManager.Concat("[00fc00]", StringBuilderManager.Format(questNotDone, m_questProp.questConditions[condIdx].progress), TextMgr.GetText4UI(Text4UI.QuestFinished));
		}
		return StringBuilderManager.Format(questNotDone, m_questProp.questConditions[condIdx].progress);
	}

	public static string GetQuestConditionsStatus(uint questTypeID)
	{
		QuestLog questLog = Hero.Instance.GetQuestStorage().GetQuestLog(questTypeID);
		if (questLog == null)
		{
			return string.Empty;
		}
		return questLog.GetQuestConditionsStatus();
	}

	public string GetQuestConditionsStatus()
	{
		StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
		int num = Utils.ListCount(m_pQuestProto.questConditions);
		for (int i = 0; i < num; i++)
		{
			builder.Append(GetQuestConditionStatus(i, out var isCustomize));
			if (!isCustomize && i < num - 1)
			{
				builder.Append('\n');
			}
		}
		return StringBuilderManager.Instance.FreeBuilder(builder);
	}

	public string GetQuestConditionsStatusWithColor(bool isMark = true)
	{
		StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
		int num = Utils.ListCount(m_pQuestProto.questConditions);
		if (!string.IsNullOrEmpty(QuestTraceBarTail))
		{
			if (IsFinished())
			{
				if (isMark)
				{
					builder.Append(ColorTools.GetStringWithColor(ColorType.Text_Green, StringBuilderManager.Concat("- ", QuestTraceBarTail, TextMgr.GetText4UI(Text4UI.QuestFinished))));
				}
				else
				{
					builder.Append(ColorTools.GetStringWithColor(ColorType.Text_Green, StringBuilderManager.Concat("  ", QuestTraceBarTail, TextMgr.GetText4UI(Text4UI.QuestFinished))));
				}
			}
			else if (isMark)
			{
				builder.Append(StringBuilderManager.Concat("- ", QuestTraceBarTail));
			}
			else
			{
				builder.Append(StringBuilderManager.Concat("  ", QuestTraceBarTail));
			}
		}
		else
		{
			for (int i = 0; i < num; i++)
			{
				string questConditionStatus = GetQuestConditionStatus(i, out var _);
				if (string.IsNullOrEmpty(questConditionStatus))
				{
					continue;
				}
				if ((ulong)m_questProp.questConditions[i].progress >= m_pQuestProto.questConditions[i].conditionNum || IsFinished())
				{
					if (isMark)
					{
						builder.Append(ColorTools.GetStringWithColor(ColorType.Text_Green, StringBuilderManager.Concat("- ", questConditionStatus, TextMgr.GetText4UI(Text4UI.QuestFinished))));
					}
					else
					{
						builder.Append(ColorTools.GetStringWithColor(ColorType.Text_Green, StringBuilderManager.Concat("  ", questConditionStatus, TextMgr.GetText4UI(Text4UI.QuestFinished))));
					}
				}
				else if (isMark)
				{
					builder.Append(StringBuilderManager.Concat("- ", questConditionStatus));
				}
				else
				{
					builder.Append(StringBuilderManager.Concat("  ", questConditionStatus));
				}
				if (i < num - 1)
				{
					builder.Append('\n');
				}
			}
		}
		return StringBuilderManager.Instance.FreeBuilder(builder);
	}

	public string GetQuestConditionStatus(int condIdx, out bool isCustomize)
	{
		QuestCondition questCondition = m_pQuestProto.questConditions[condIdx];
		string text = GetQuestConditionStatusCustomizeTemplate(condIdx);
		if (!(isCustomize = text != null && text != "null"))
		{
			text = string.Empty;
		}
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		string questConditionStatusCustomizeTemplateArgs = GetQuestConditionStatusCustomizeTemplateArgs(condIdx);
		if (questConditionStatusCustomizeTemplateArgs != null && questConditionStatusCustomizeTemplateArgs != "null")
		{
			return FormatArgs.TextUnpacker_Format(text, new TextUnpacker(questConditionStatusCustomizeTemplateArgs));
		}
		switch ((QuestConditionType)questCondition.conditionType)
		{
		case QuestConditionType.TalkNPC:
			return StringBuilderManager.Format(text, GetQuestConditionStatusConditionQuestObjName(condIdx), GetQuestConditionStatusConditionQuestObjMapName(condIdx));
		case QuestConditionType.KillCreature:
		case QuestConditionType.DefeatCreature:
			return StringBuilderManager.Format(text, GetQuestConditionStatusConditionQuestObjName(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
		case QuestConditionType.HaveCheque:
			return StringBuilderManager.Format(text, GetQuestConditionStatusConditionChequeName(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
		case QuestConditionType.HaveItem:
		case QuestConditionType.UseItem:
		case QuestConditionType.SubmitItem:
			return StringBuilderManager.Format(text, GetQuestConditionStatusConditionItemName(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
		case QuestConditionType.CastSpell:
			return StringBuilderManager.Format(text, GetQuestConditionStatusConditionSpellName(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
		case QuestConditionType.FinishQuest:
			return StringBuilderManager.Format(text, GetQuestConditionStatusConditionQuestName(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
		case QuestConditionType.BattleScore:
			return StringBuilderManager.Format(text, GetQuestConditionStatusConditionBattleName(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
		case QuestConditionType.Placeholder:
			switch (Utils.ListAt(questCondition.conditionArgs, 1))
			{
			case 1u:
				return StringBuilderManager.Format(text, GetQuestConditionStatusConditionQuestObjName(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
			case 2u:
				return StringBuilderManager.Format(text, GetQuestConditionStatusConditionStringTextType(condIdx), GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
			}
			break;
		}
		return StringBuilderManager.Format(text, GetQuestConditionStatusConditionProgress(condIdx), GetQuestConditionStatusConditionNumber(condIdx));
	}

	private string GetQuestConditionStatusCustomizeTemplate(int condIdx)
	{
		string text = QuestCustomize;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		int num = 0;
		for (int i = 0; i < condIdx; i++)
		{
			if ((num = text.IndexOf("\n", num)) != -1)
			{
				num++;
				continue;
			}
			return string.Empty;
		}
		int num2 = text.IndexOf("\n", num);
		return text.Substring(num, ((num2 != -1) ? num2 : text.Length) - num);
	}

	private string GetQuestConditionStatusCustomizeTemplateArgs(int condIdx)
	{
		string key = "QuestCustomize";
		if (m_questProp.questStrArgs == null || !m_questProp.questStrArgs.TryGetValue(key, out var value))
		{
			return null;
		}
		int num = 0;
		for (int i = 0; i < condIdx; i++)
		{
			if ((num = value.IndexOf("\\n", num)) != -1)
			{
				num += 2;
				continue;
			}
			return string.Empty;
		}
		int num2 = value.IndexOf("\\n", num);
		return value.Substring(num, ((num2 != -1) ? num2 : value.Length) - num);
	}

	private string GetQuestQuestDescCustomTemplateArgs(int condIdx)
	{
		string key = "QuestDescCustom";
		if (m_questProp.questStrArgs == null || !m_questProp.questStrArgs.TryGetValue(key, out var value))
		{
			return null;
		}
		int num = 0;
		for (int i = 0; i < condIdx; i++)
		{
			if ((num = value.IndexOf("\\n", num)) != -1)
			{
				num += 2;
				continue;
			}
			return string.Empty;
		}
		int num2 = value.IndexOf("\\n", num);
		return value.Substring(num, ((num2 != -1) ? num2 : value.Length) - num);
	}

	private string GetQuestConditionStatusConditionProgress(int condIdx)
	{
		return m_questProp.questConditions[condIdx].progress.ToString();
	}

	private string GetQuestConditionStatusConditionNumber(int condIdx)
	{
		return m_pQuestProto.questConditions[condIdx].conditionNum.ToString();
	}

	private string GetQuestConditionStatusConditionQuestObjName(int condIdx)
	{
		uint objType = m_pQuestProto.questConditions[condIdx].conditionArgs[0];
		return GetQuestConditionStatusConditionName(condIdx, (uint objID) => DataManager.GetQuestObjName(objType, objID));
	}

	private string GetQuestConditionStatusConditionItemName(int condIdx)
	{
		return GetQuestConditionStatusConditionName(condIdx, (uint itemTypeID) => TextMgr.GetItemName(itemTypeID));
	}

	private string GetQuestConditionStatusConditionChequeName(int condIdx)
	{
		return GetQuestConditionStatusConditionName(condIdx, (uint chequeType) => TextMgr.GetChequeTypeName(chequeType));
	}

	private string GetQuestConditionStatusConditionSpellName(int condIdx)
	{
		return GetQuestConditionStatusConditionName(condIdx, (uint spellID) => TextMgr.GetSpellName(spellID));
	}

	private string GetQuestConditionStatusConditionQuestName(int condIdx)
	{
		return GetQuestConditionStatusConditionName(condIdx, (uint questTypeID) => TextMgr.GetQuestName(questTypeID));
	}

	private string GetQuestConditionStatusConditionBattleName(int condIdx)
	{
		return GetQuestConditionStatusConditionName(condIdx, (uint battleType) => DataManager.GetBattleName(battleType));
	}

	private string GetQuestConditionStatusConditionStringTextType(int condIdx)
	{
		uint type = m_pQuestProto.questConditions[condIdx].conditionArgs[0];
		return GetQuestConditionStatusConditionName(condIdx, (uint id) => DBMgr.Instance.GetText(id, (STRING_TEXT_TYPE)type));
	}

	private string GetQuestConditionStatusConditionName(int condIdx, Func<uint, string> funcName)
	{
		if (m_pQuestProto.questConditions[condIdx].conditionIds != null)
		{
			string text4UI = TextMgr.GetText4UI(Text4UI.TextOR);
			StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
			foreach (uint conditionId in m_pQuestProto.questConditions[condIdx].conditionIds)
			{
				builder.AppendFormat("{0}{1}", funcName(conditionId), text4UI);
			}
			if (builder.Length != 0)
			{
				builder.Remove(builder.Length - text4UI.Length, text4UI.Length);
			}
			return StringBuilderManager.Instance.FreeBuilder(builder);
		}
		return string.Empty;
	}

	private string GetQuestConditionStatusConditionQuestObjMapName(int condIdx)
	{
		if (m_pQuestProto.questConditions[condIdx].conditionIds != null)
		{
			uint objType = m_pQuestProto.questConditions[condIdx].conditionArgs[0];
			uint objID = m_pQuestProto.questConditions[condIdx].conditionIds[0];
			return DataManager.GetQuestObjMapName(objType, objID);
		}
		return string.Empty;
	}

	private KeyValuePair<string, string> GetQuestVerifierName()
	{
		CreatureSpawn entry = DBMgr.Instance.tblCreatureSpawn.GetEntry(m_pQuestProto.questVerifier.objID);
		return new KeyValuePair<string, string>(TextMgr.GetMapName(entry.map_id), TextMgr.GetCharName(entry.entry));
	}

	public static void RunAvailableQuest(QuestPrototype pQuestProto, uint objType, uint objID)
	{
		if (!QuestDef.IsNPCType((QuestObjType)objType))
		{
			return;
		}
		CreatureController pController = AppGame.Instance.GetNearestLocatableController(objType, objID) as CreatureController;
		if (!(pController != null))
		{
			return;
		}
		DialogueForm.StartDialogue(pController.m_Creature.GetEntry(), pQuestProto.questBeforeDialogues[0], delegate
		{
			if (pQuestProto.questConditions == null)
			{
				pController.OnClick();
			}
			else if (pQuestProto.questConditions.Count != 0)
			{
				GameSession.Instance.SendAcceptQuest(pController.Guid, pQuestProto.questTypeID);
			}
		});
	}

	public void RunFinishedQuest(uint objType, uint objID)
	{
		if (QuestDef.IsNPCType((QuestObjType)objType))
		{
			CreatureController pController = AppGame.Instance.GetNearestLocatableController(objType, objID) as CreatureController;
			if (pController != null)
			{
				pController.OnClick();
			}
		}
	}

	public void RunExecuteQuest(int condIdx, uint objType, uint objID)
	{
		//IL_035a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		QuestExecuteCondIdx = condIdx;
		QuestCondition questCondition = m_pQuestProto.questConditions[condIdx];
		switch ((QuestConditionType)questCondition.conditionType)
		{
		case QuestConditionType.TalkNPC:
		case QuestConditionType.SubmitItem:
			if (QuestDef.IsNPCType((QuestObjType)objType))
			{
				CreatureController creatureController2 = AppGame.Instance.GetNearestLocatableController(objType, objID) as CreatureController;
				if (creatureController2 != null)
				{
					creatureController2.ExecuteQuest(this, condIdx);
				}
			}
			break;
		case QuestConditionType.KillCreature:
		case QuestConditionType.DefeatCreature:
			if (m_pQuestProto.questFlags.isStoryMode)
			{
				AutoState.Instance.StartAutoCombat(4u, 0u, isneedevent: true, isneedsetpos: true);
			}
			else
			{
				AutoState.Instance.StartAutoCombat(questCondition.conditionArgs[0], questCondition.conditionIds[0], isneedevent: true, isneedsetpos: true);
			}
			break;
		case QuestConditionType.HaveCheque:
		case QuestConditionType.HaveItem:
		{
			if (QuestDef.IsNPCType((QuestObjType)objType))
			{
				CreatureController target2 = AppGame.Instance.GetNearestLocatableController(objType, objID) as CreatureController;
				if (Hero.Instance.Controller.CanAttack(target2))
				{
					AutoState.Instance.StartAutoCombat(objType, objID, isneedevent: true, isneedsetpos: true);
				}
			}
			else if (QuestDef.IsSObjType((QuestObjType)objType))
			{
				StaticObjectController staticObjectController = AppGame.Instance.GetNearestLocatableController(objType, objID) as StaticObjectController;
				if (Vector3.Distance(Hero.Instance.Controller.PositionReal, staticObjectController.PositionReal) <= 1f)
				{
					staticObjectController.OnClick();
				}
			}
			Item pItem = Hero.Instance.GetItemStorage().GetItem4ItemTypeID(questCondition.conditionIds[0]);
			if (pItem == null || !pItem.CanUse())
			{
				break;
			}
			ItemSkillTip.Instance.SetinfoData(this, condIdx, Hero.Instance.Controller.PositionReal, delegate
			{
				if (pItem != null)
				{
					if (QuestDef.IsGuideType((QuestObjType)objType))
					{
						ItemStorage.UseItem(pItem.GetItemSlot(), (uint)questCondition.conditionNum);
					}
					else
					{
						LocatableController nearestLocatableController2 = AppGame.Instance.GetNearestLocatableController(objType, objID);
						if (nearestLocatableController2 != null)
						{
							string udata = nearestLocatableController2.Guid.objGUID.ToString();
							ItemStorage.UseItem(pItem.GetItemSlot(), (uint)questCondition.conditionNum, udata);
						}
					}
				}
			}, delegate
			{
				pItem = Hero.Instance.GetItemStorage().GetItem4ItemTypeID(questCondition.conditionIds[0]);
				if (pItem == null)
				{
					return false;
				}
				bool isShowable;
				return CanShowTooltipButton4Condition(condIdx, out objType, out objID, out isShowable) ? true : false;
			});
			break;
		}
		case QuestConditionType.FinishActivity:
		{
			CreatureController target = AppGame.Instance.GetNearestLocatableController(objType, objID) as CreatureController;
			if (Hero.Instance.Controller.CanAttack(target))
			{
				AutoState.Instance.StartAutoCombat(objType, objID, isneedevent: true, isneedsetpos: true);
			}
			break;
		}
		case QuestConditionType.UseItem:
		{
			Item pItem2 = Hero.Instance.GetItemStorage().GetItem4ItemTypeID(questCondition.conditionIds[0]);
			if (pItem2 == null)
			{
				break;
			}
			ItemSkillTip.Instance.SetinfoData(this, condIdx, Hero.Instance.Controller.PositionReal, delegate
			{
				if (pItem2 != null)
				{
					if (QuestDef.IsGuideType((QuestObjType)objType))
					{
						ItemStorage.UseItem(pItem2.GetItemSlot(), (uint)questCondition.conditionNum);
					}
					else
					{
						LocatableController nearestLocatableController2 = AppGame.Instance.GetNearestLocatableController(objType, objID);
						if (nearestLocatableController2 != null)
						{
							string udata = nearestLocatableController2.Guid.objGUID.ToString();
							ItemStorage.UseItem(pItem2.GetItemSlot(), (uint)questCondition.conditionNum, udata);
						}
					}
				}
			}, delegate
			{
				pItem2 = Hero.Instance.GetItemStorage().GetItem4ItemTypeID(questCondition.conditionIds[0]);
				if (pItem2 == null)
				{
					return false;
				}
				bool isShowable;
				return CanShowTooltipButton4Condition(condIdx, out objType, out objID, out isShowable) ? true : false;
			});
			break;
		}
		case QuestConditionType.PlayExplorer:
		{
			if (QuestDef.IsGuideType((QuestObjType)objType))
			{
				GameSession.Instance.SendPlayExplorer(ObjGUID.ObjGUID_NULL);
				break;
			}
			LocatableController nearestLocatableController = AppGame.Instance.GetNearestLocatableController(objType, objID);
			if (nearestLocatableController != null)
			{
				GameSession.Instance.SendPlayExplorer(nearestLocatableController.Guid);
			}
			break;
		}
		case QuestConditionType.PlayStory:
			AutoState.Instance.StartAutoCombat(4u, 0u, isneedevent: true, isneedsetpos: true);
			break;
		case QuestConditionType.CastSpell:
		{
			Hero.Instance.Controller.StartQuestTooltipButton(this, condIdx, delegate
			{
				if (QuestDef.IsGuideType((QuestObjType)objType))
				{
					Hero.Instance.Controller.CastSpell(questCondition.conditionIds[0]);
				}
				else
				{
					LocatableController nearestLocatableController2 = AppGame.Instance.GetNearestLocatableController(objType, objID);
					if (nearestLocatableController2 != null)
					{
						Hero.Instance.Controller.CastSpell(questCondition.conditionIds[0], nearestLocatableController2);
					}
				}
			}, () => CanShowTooltipButton4Condition(condIdx, out objType, out objID, out var _) ? true : false);
			break;
		}
		case QuestConditionType.Question:
		{
			CreatureController creatureController = AppGame.Instance.GetNearestLocatableController(objType, objID) as CreatureController;
			UIMainLayer.Instance.PushForm("xy_QuestQuestionForm", new FormParamter(creatureController.Guid, m_pQuestProto));
			break;
		}
		case QuestConditionType.FinishQuest:
			break;
		}
	}

	public bool CanShowTooltipButton(out int condIdx, out uint objType, out uint objID)
	{
		condIdx = -1;
		objType = (objID = 0u);
		if (IsFinished())
		{
			return false;
		}
		int num = 0;
		int num2 = Utils.ListCount(m_pQuestProto.questConditions);
		for (condIdx = 0; condIdx < num2; condIdx++)
		{
			if (CanShowTooltipButton4Condition(condIdx, out objType, out objID, out var isShowable))
			{
				return true;
			}
			if (!isShowable)
			{
				num++;
			}
		}
		if (num >= num2)
		{
			QuestTooltipButton = -2;
		}
		return false;
	}

	public bool CanShowTooltipButton4Condition(int condIdx, out uint objType, out uint objID, out bool isShowable)
	{
		isShowable = true;
		objType = (objID = 0u);
		if (IsConditionReached(condIdx))
		{
			return false;
		}
		QuestCondition questCondition = m_pQuestProto.questConditions[condIdx];
		switch ((QuestConditionType)questCondition.conditionType)
		{
		case QuestConditionType.UseItem:
		case QuestConditionType.CastSpell:
			if (Utils.ListCount(questCondition.conditionArgs) == 0)
			{
				break;
			}
			if (questCondition.conditionArgs[0] == 100)
			{
				uint inGuideArea2 = Hero.Instance.GetInGuideArea(questCondition.conditionArgs.Skip(1));
				if (inGuideArea2 != 0)
				{
					objType = 1u;
					objID = inGuideArea2;
					return true;
				}
			}
			else
			{
				LocatableController nearestLocatableController2 = AppGame.Instance.GetNearestLocatableController(questCondition.conditionArgs[0], questCondition.conditionArgs.Skip(1));
				if (nearestLocatableController2 != null && nearestLocatableController2.IsInInteractiveArea())
				{
					objType = questCondition.conditionArgs[0];
					objID = nearestLocatableController2.locatable().GetQuestConditionId((QuestObjType)objType);
					return true;
				}
			}
			break;
		case QuestConditionType.PlayExplorer:
			if (QuestDef.IsGuideType((QuestObjType)questCondition.conditionArgs[0]))
			{
				uint inGuideArea = Hero.Instance.GetInGuideArea(questCondition.conditionIds);
				if (inGuideArea != 0)
				{
					objType = questCondition.conditionArgs[0];
					objID = inGuideArea;
					return true;
				}
			}
			else
			{
				LocatableController nearestLocatableController = AppGame.Instance.GetNearestLocatableController(questCondition.conditionArgs[0], questCondition.conditionIds);
				if (nearestLocatableController != null && nearestLocatableController.IsInInteractiveArea())
				{
					objType = questCondition.conditionArgs[0];
					objID = nearestLocatableController.locatable().GetQuestConditionId((QuestObjType)objType);
					return true;
				}
			}
			break;
		default:
			isShowable = false;
			break;
		}
		return false;
	}

	public bool IsCoceralQust()
	{
		return false;
	}

	public bool GetCoceralQustSub(uint id)
	{
		return DBMgr.Instance.tblQuestShop.GetEntry(id) != null;
	}

	public string GetShowContent()
	{
		string empty = string.Empty;
		if (IsFake)
		{
			if (GetQuestProto().questReqMinLv > Hero.Instance.Level)
			{
				empty = StringBuilderManager.Format("{0}[-]", TextMgr.Format(Text4UI.QuestStatusAvailableLowLevel, GetQuestProto().questReqMinLv));
			}
			else
			{
				empty = QuestIntro;
				if (string.IsNullOrEmpty(empty))
				{
					empty = DataManager.GetQuestGiverDesc(GetQuestProto());
				}
			}
		}
		else if (IsFinished())
		{
			empty = QuestDone;
			if (string.IsNullOrEmpty(empty))
			{
				if (!GetQuestProto().questFlags.isDescForever)
				{
					empty = StringBuilderManager.Concat(QuestTraceBar, string.IsNullOrEmpty(QuestTraceBar) ? "" : "\n", GetQuestConditionsStatusWithColor());
					if (!string.IsNullOrEmpty(QuestNotDone))
					{
						empty = StringBuilderManager.Concat(empty, "[00fc00]\n", GetQuestNotDoneLog());
					}
				}
				else
				{
					empty = StringBuilderManager.Concat(QuestTraceBar, string.IsNullOrEmpty(QuestTraceBar) ? "" : "\n", GetQuestConditionsStatusWithColor());
				}
			}
		}
		else if (IsStatusFailed())
		{
			empty = ((!GetQuestProto().questFlags.isRemoveFailed) ? TextMgr.GetText4UI(Text4UI.Quest_Failed_Accept_Again) : TextMgr.GetText4UI(Text4UI.Quest_Failed));
		}
		else
		{
			empty = StringBuilderManager.Concat(QuestTraceBar, string.IsNullOrEmpty(QuestTraceBar) ? "" : "\n", GetQuestConditionsStatusWithColor());
			if (!string.IsNullOrEmpty(QuestNotDone))
			{
				empty = StringBuilderManager.Concat(empty, "\n", GetQuestNotDoneLog());
			}
		}
		return empty;
	}
}
