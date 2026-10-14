using System.Collections.Generic;

public class Creature : Unit
{
	public uint m_spawnId;

	public uint m_templateId;

	public uint m_SpawnPointId;

	public uint m_nFlag;

	public MoveInfo m_InitMoveInfo = new MoveInfo();

	public CharRaceType RaceType => (CharRaceType)GetS32Value(5u);

	public Creature()
		: base(ObjectDef.OBJECT_TYPE.TYPE_CREATURE)
	{
	}

	public uint GetSpawnId()
	{
		return m_spawnId;
	}

	public override void ReadFromCreatePacket(NetPacket recvPacket)
	{
		base.ReadFromCreatePacket(recvPacket);
		recvPacket.Read(out m_spawnId);
		recvPacket.Read(out string value);
		if (!string.IsNullOrEmpty(value))
		{
			base.Name = value;
		}
	}

	public bool CanInteractive()
	{
		if (RaceType == CharRaceType.Neutral)
		{
			return HasAuraState(ObjectDef.AURA_STATE.AURA_STATE_CANT_JOIN_COMBAT);
		}
		return false;
	}

	public bool IsFriendly()
	{
		return RaceType == CharRaceType.FriendlyForces;
	}

	public bool IsNeutral()
	{
		return RaceType == CharRaceType.Neutral;
	}

	public bool IsNPC()
	{
		return m_pProto.charElite == 1;
	}

	public bool IsSevenType()
	{
		return m_pProto.charElite == 7;
	}

	public bool IsCombalNPC()
	{
		return m_pProto.charElite == 2;
	}

	public bool IsBOSS()
	{
		return m_pProto.charElite == 3;
	}

	public bool IsElite()
	{
		return m_pProto.charElite == 4;
	}

	public bool IsNormalElite()
	{
		return m_pProto.charElite == 5;
	}

	public bool IsNormalMonster()
	{
		return m_pProto.charElite == 6;
	}

	public bool IsFollowMasterHostile()
	{
		return HasFlag(22u, 256u);
	}

	public bool IsHideHPBar()
	{
		return m_pProto.charFlags.isHideHPBar;
	}

	public string GetTaskStateIcon()
	{
		return string.Empty;
	}

	public TaskState GetTaskState()
	{
		TaskState taskState = TaskState.none;
		Dictionary<QuestStorage.QuestCurType, List<QuestLog>> npcRelationQuests = Hero.Instance.GetQuestStorage().GetNpcRelationQuests(this, out var _);
		foreach (QuestLog item in npcRelationQuests[QuestStorage.QuestCurType.Doing])
		{
			if (taskState < TaskState.Main_Ing)
			{
				taskState = TaskState.Main_Ing;
			}
			if (item.IsFinished() || item.GetQuestProto().questConditions.Find((QuestCondition condi) => condi.conditionType == 1) != null)
			{
				taskState = TaskState.Main_Finish;
				break;
			}
		}
		foreach (QuestLog item2 in npcRelationQuests[QuestStorage.QuestCurType.Finished])
		{
			if (taskState < TaskState.Main_Ing)
			{
				taskState = TaskState.Main_Ing;
			}
			if (item2.IsFinished() || item2.GetQuestProto().questConditions.Find((QuestCondition condi) => condi.conditionType == 1) != null)
			{
				taskState = TaskState.Main_Finish;
				break;
			}
		}
		Dictionary<uint, QUEST_STATUS> nPCWatchQuests = Hero.Instance.GetQuestStorage().GetNPCWatchQuests(this);
		if (taskState != TaskState.Main_Finish && nPCWatchQuests.Count > 0 && taskState != TaskState.Main_Ing)
		{
			taskState = TaskState.Main_Watch;
		}
		if (nPCWatchQuests.Count > 0 && taskState == TaskState.Main_Finish)
		{
			return TaskState.Main_Finish;
		}
		if (nPCWatchQuests.Count > 0 && taskState == TaskState.Main_Ing)
		{
			return TaskState.Main_Ing;
		}
		if (nPCWatchQuests.Count > 0)
		{
			return TaskState.Main_Watch;
		}
		return taskState;
	}

	public CharPrototype GetCharPrototype()
	{
		return m_pProto;
	}
}
