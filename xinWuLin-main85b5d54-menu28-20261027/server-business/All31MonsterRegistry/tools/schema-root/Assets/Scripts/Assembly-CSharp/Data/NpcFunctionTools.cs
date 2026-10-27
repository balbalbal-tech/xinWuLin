using System.Collections.Generic;
using CodeShare;

public static class NpcFunctionTools
{
	public static bool ClickExcuteNpcQuest(Creature pCreature)
	{
		CreatureController controller = pCreature.GetController<CreatureController>();
		foreach (QuestLog item in Hero.Instance.GetQuestStorage().GetAllQuestLog())
		{
			QuestPrototype questProto = item.GetQuestProto();
			int i = 0;
			for (int count = questProto.questConditions.Count; i < count; i++)
			{
				if (!item.IsConditionReached(i) && IsQuestConditionRelationNpc(pCreature, questProto, i) && controller.ExecuteQuest(item, i))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void GetNpcQuestChoices(Creature pCreature, ref List<NpcFunctionChoice> choices)
	{
		QuestStorage questStorage = Hero.Instance.GetQuestStorage();
		foreach (KeyValuePair<uint, QUEST_STATUS> item in questStorage.GetAllQuestWatchStatus())
		{
			if (item.Value == QUEST_STATUS.QMGR_QUEST_AVAILABLE)
			{
				QuestLog questLog = questStorage.CreateAndGetFakeQuestLog(item.Key);
				AddNpcRelationQuest(pCreature, questLog, questLog.GetQuestProto().questPublisher, Text4UI.QuestMissed, ref choices);
			}
		}
		foreach (QuestLog item2 in questStorage.GetAllQuestLog())
		{
			if (item2.IsFinished())
			{
				AddNpcRelationQuest(pCreature, item2, item2.GetQuestProto().questVerifier, Text4UI.QuestFinished, ref choices);
			}
		}
	}

	private static void AddNpcRelationQuest(Creature pCreature, QuestLog pQuestLog, QuestObjInst questObjInst, Text4UI questStatus, ref List<NpcFunctionChoice> choices)
	{
		if (!pQuestLog.GetQuestProto().questFlags.isHeadless && questObjInst.objID != 0 && pCreature.GetQuestConditionId((QuestObjType)questObjInst.objType) == questObjInst.objID)
		{
			if (choices == null)
			{
				choices = new List<NpcFunctionChoice>();
			}
			choices.Add(new NpcFunctionChoice
			{
				btnName = pQuestLog.QuestName + TextMgr.GetText4UI(questStatus),
				btnResp = delegate
				{
					UIMainLayer.Instance.PopForm();
					ChoiceNpcQuest(pCreature, pQuestLog);
				},
				btnOrder = -10000
			});
		}
	}

	private static void ChoiceNpcQuest(Creature pCreature, QuestLog pQuestLog)
	{
		QuestPrototype pQuestProto = pQuestLog.GetQuestProto();
		if (pQuestLog.IsFake)
		{
			if (pQuestProto.questBeforeDialogues[0] != 0)
			{
				DialogueForm.StartQuestDialogue(pCreature, pQuestProto.questBeforeDialogues[0], delegate
				{
					UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(pQuestProto.questTypeID, pCreature));
				});
			}
			else
			{
				UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(pQuestProto.questTypeID, pCreature));
			}
		}
		else
		{
			if (!pQuestLog.IsFinished() || pQuestLog.IsCoceralQust())
			{
				return;
			}
			if (pQuestProto.questBeforeDialogues[4] != 0)
			{
				DialogueForm.StartQuestDialogue(pCreature, pQuestProto.questBeforeDialogues[4], delegate
				{
					UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(pQuestProto.questTypeID, pCreature));
				});
			}
			else
			{
				UIMainLayer.Instance.PushForm("TaskForm", new FormParamter(pQuestProto.questTypeID, pCreature));
			}
		}
	}

	private static bool IsQuestConditionRelationNpc(Creature pCreature, QuestPrototype pQuestProto, int condIdx)
	{
		return QuestStorage.IsConditionRelationWithNpc(pQuestProto.questConditions[condIdx], pCreature);
	}
}
