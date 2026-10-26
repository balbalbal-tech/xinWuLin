using System.Collections.Generic;

public class QuestPrototype : BinaryHelper.ISerializable
{
	public class Flags : BinaryHelper.ISerializable
	{
		public bool isWatchStatus;

		public bool isAutoAccept;

		public bool isAutoSubmit;

		public bool isStoryMode;

		public bool isEnterSceneAeap;

		public bool isLeaveSceneAeap;

		public bool isCantArchive;

		public bool isCantCancel;

		public bool isPendReqQuest;

		public bool isAnyReqQuest;

		public bool isAnyCondition;

		public bool isCancelFailed;

		public bool isRemoveFailed;

		public bool isDescForever;

		public bool isShowSubmit;

		public bool isHideTracker;

		public bool isCantSfxHint;

		public bool isNeedJoinGuild;

		public bool isSkippable;

		public bool isHeadless;

		public bool isCheckOnlyActvtJoinable;

		public bool isReferActvtWhenSubmit;

		public bool isCantAcceptFullable;

		public bool isCantSubmitFullable;

		public bool isCantAcceptChequeFullable;

		public bool isMapLimitHave;

		public bool isCycleRemove;

		public bool isPrivate;

		public virtual void LoadFromBuffer(NetBuffer buffer)
		{
			BinaryHelper.ReadFromBuffer(out isWatchStatus, buffer);
			BinaryHelper.ReadFromBuffer(out isAutoAccept, buffer);
			BinaryHelper.ReadFromBuffer(out isAutoSubmit, buffer);
			BinaryHelper.ReadFromBuffer(out isStoryMode, buffer);
			BinaryHelper.ReadFromBuffer(out isEnterSceneAeap, buffer);
			BinaryHelper.ReadFromBuffer(out isLeaveSceneAeap, buffer);
			BinaryHelper.ReadFromBuffer(out isCantArchive, buffer);
			BinaryHelper.ReadFromBuffer(out isCantCancel, buffer);
			BinaryHelper.ReadFromBuffer(out isPendReqQuest, buffer);
			BinaryHelper.ReadFromBuffer(out isAnyReqQuest, buffer);
			BinaryHelper.ReadFromBuffer(out isAnyCondition, buffer);
			BinaryHelper.ReadFromBuffer(out isCancelFailed, buffer);
			BinaryHelper.ReadFromBuffer(out isRemoveFailed, buffer);
			BinaryHelper.ReadFromBuffer(out isDescForever, buffer);
			BinaryHelper.ReadFromBuffer(out isShowSubmit, buffer);
			BinaryHelper.ReadFromBuffer(out isHideTracker, buffer);
			BinaryHelper.ReadFromBuffer(out isCantSfxHint, buffer);
			BinaryHelper.ReadFromBuffer(out isNeedJoinGuild, buffer);
			BinaryHelper.ReadFromBuffer(out isSkippable, buffer);
			BinaryHelper.ReadFromBuffer(out isHeadless, buffer);
			BinaryHelper.ReadFromBuffer(out isCheckOnlyActvtJoinable, buffer);
			BinaryHelper.ReadFromBuffer(out isReferActvtWhenSubmit, buffer);
			BinaryHelper.ReadFromBuffer(out isCantAcceptFullable, buffer);
			BinaryHelper.ReadFromBuffer(out isCantSubmitFullable, buffer);
			BinaryHelper.ReadFromBuffer(out isCantAcceptChequeFullable, buffer);
			BinaryHelper.ReadFromBuffer(out isMapLimitHave, buffer);
			BinaryHelper.ReadFromBuffer(out isCycleRemove, buffer);
			BinaryHelper.ReadFromBuffer(out isPrivate, buffer);
		}

		public virtual void SaveToBuffer(NetBuffer buffer)
		{
			BinaryHelper.WriteToBuffer(isWatchStatus, buffer);
			BinaryHelper.WriteToBuffer(isAutoAccept, buffer);
			BinaryHelper.WriteToBuffer(isAutoSubmit, buffer);
			BinaryHelper.WriteToBuffer(isStoryMode, buffer);
			BinaryHelper.WriteToBuffer(isEnterSceneAeap, buffer);
			BinaryHelper.WriteToBuffer(isLeaveSceneAeap, buffer);
			BinaryHelper.WriteToBuffer(isCantArchive, buffer);
			BinaryHelper.WriteToBuffer(isCantCancel, buffer);
			BinaryHelper.WriteToBuffer(isPendReqQuest, buffer);
			BinaryHelper.WriteToBuffer(isAnyReqQuest, buffer);
			BinaryHelper.WriteToBuffer(isAnyCondition, buffer);
			BinaryHelper.WriteToBuffer(isCancelFailed, buffer);
			BinaryHelper.WriteToBuffer(isRemoveFailed, buffer);
			BinaryHelper.WriteToBuffer(isDescForever, buffer);
			BinaryHelper.WriteToBuffer(isShowSubmit, buffer);
			BinaryHelper.WriteToBuffer(isHideTracker, buffer);
			BinaryHelper.WriteToBuffer(isCantSfxHint, buffer);
			BinaryHelper.WriteToBuffer(isNeedJoinGuild, buffer);
			BinaryHelper.WriteToBuffer(isSkippable, buffer);
			BinaryHelper.WriteToBuffer(isHeadless, buffer);
			BinaryHelper.WriteToBuffer(isCheckOnlyActvtJoinable, buffer);
			BinaryHelper.WriteToBuffer(isReferActvtWhenSubmit, buffer);
			BinaryHelper.WriteToBuffer(isCantAcceptFullable, buffer);
			BinaryHelper.WriteToBuffer(isCantSubmitFullable, buffer);
			BinaryHelper.WriteToBuffer(isCantAcceptChequeFullable, buffer);
			BinaryHelper.WriteToBuffer(isMapLimitHave, buffer);
			BinaryHelper.WriteToBuffer(isCycleRemove, buffer);
			BinaryHelper.WriteToBuffer(isPrivate, buffer);
		}
	}

	public uint questTypeID;

	public Flags questFlags;

	public uint questShow;

	public uint questClass;

	public uint questSubClass;

	public QuestObjInst questPublisher;

	public QuestObjInst questVerifier;

	public QuestObjInst questGuider;

	public uint questReferActvt;

	public uint questTimeMax;

	public uint questSameAsID;

	public uint questRepeatType;

	public uint questRepeatMax;

	public uint questLimitMapType;

	public uint questLimitMapID;

	public uint questReqMinLv;

	public uint questReqMaxLv;

	public uint questReqSect;

	public uint questReqCareer;

	public uint questReqGender;

	public uint questReqCamp;

	public List<uint> questReqQuests;

	public List<QuestChequeReq> questReqCheques;

	public List<QuestItemReq> questReqItems;

	public QuestQuestionReq questReqQuestion;

	public QuestScript questReqExtra;

	public List<QuestChequeInit> questInitCheques;

	public List<QuestItemInit> questInitItems;

	public QuestScript questInitExtra;

	public List<QuestChequeReward> questRewardCheques;

	public List<QuestItemReward> questRewardItems;

	public QuestScript questRewardExtra;

	public QuestScript questSubmitTest;

	public QuestScript questSubmitRevise;

	public QuestScript questWatchPlay;

	public List<QuestCondition> questConditions;

	public readonly QuestScript[] questScripts;

	public readonly uint[] questBeforeDialogues;

	public readonly uint[] questAfterDialogues;

	public uint questSkipCostID;

	public uint questSkipCost;

	public uint questCancelCostID;

	public uint questCancelCost;

	public uint questSortOrder;

	public uint questLeftId;

	public QuestPrototype()
	{
		questScripts = new QuestScript[5];
		questBeforeDialogues = new uint[5];
		questAfterDialogues = new uint[5];
	}

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "quest_prototype";
	}

	public ulong GetTableKeyValue()
	{
		return questTypeID;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out questTypeID, buffer);
		BinaryHelper.LoadFromBuffer<Flags>(out questFlags, buffer);
		BinaryHelper.ReadFromBuffer(out questShow, buffer);
		BinaryHelper.ReadFromBuffer(out questClass, buffer);
		BinaryHelper.ReadFromBuffer(out questSubClass, buffer);
		BinaryHelper.LoadFromBuffer<QuestObjInst>(out questPublisher, buffer);
		BinaryHelper.LoadFromBuffer<QuestObjInst>(out questVerifier, buffer);
		BinaryHelper.LoadFromBuffer<QuestObjInst>(out questGuider, buffer);
		BinaryHelper.ReadFromBuffer(out questReferActvt, buffer);
		BinaryHelper.ReadFromBuffer(out questTimeMax, buffer);
		BinaryHelper.ReadFromBuffer(out questSameAsID, buffer);
		BinaryHelper.ReadFromBuffer(out questRepeatType, buffer);
		BinaryHelper.ReadFromBuffer(out questRepeatMax, buffer);
		BinaryHelper.ReadFromBuffer(out questLimitMapType, buffer);
		BinaryHelper.ReadFromBuffer(out questLimitMapID, buffer);
		BinaryHelper.ReadFromBuffer(out questReqMinLv, buffer);
		BinaryHelper.ReadFromBuffer(out questReqMaxLv, buffer);
		BinaryHelper.ReadFromBuffer(out questReqSect, buffer);
		BinaryHelper.ReadFromBuffer(out questReqCareer, buffer);
		BinaryHelper.ReadFromBuffer(out questReqGender, buffer);
		BinaryHelper.ReadFromBuffer(out questReqCamp, buffer);
		BinaryHelper.SequenceReadFromBuffer(out questReqQuests, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out questReqCheques, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out questReqItems, buffer);
		BinaryHelper.LoadFromBuffer<QuestQuestionReq>(out questReqQuestion, buffer);
		BinaryHelper.LoadFromBuffer<QuestScript>(out questReqExtra, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out questInitCheques, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out questInitItems, buffer);
		BinaryHelper.LoadFromBuffer<QuestScript>(out questInitExtra, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out questRewardCheques, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out questRewardItems, buffer);
		BinaryHelper.LoadFromBuffer<QuestScript>(out questRewardExtra, buffer);
		BinaryHelper.LoadFromBuffer<QuestScript>(out questSubmitTest, buffer);
		BinaryHelper.LoadFromBuffer<QuestScript>(out questSubmitRevise, buffer);
		BinaryHelper.LoadFromBuffer<QuestScript>(out questWatchPlay, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out questConditions, buffer);
		BinaryHelper.BlockArrayReadFromBuffer(questScripts, buffer);
		BinaryHelper.ArrayReadFromBuffer(questBeforeDialogues, buffer);
		BinaryHelper.ArrayReadFromBuffer(questAfterDialogues, buffer);
		BinaryHelper.ReadFromBuffer(out questSkipCostID, buffer);
		BinaryHelper.ReadFromBuffer(out questSkipCost, buffer);
		BinaryHelper.ReadFromBuffer(out questCancelCostID, buffer);
		BinaryHelper.ReadFromBuffer(out questCancelCost, buffer);
		BinaryHelper.ReadFromBuffer(out questSortOrder, buffer);
		BinaryHelper.ReadFromBuffer(out questLeftId, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(questTypeID, buffer);
		BinaryHelper.SaveToBuffer(questFlags, buffer);
		BinaryHelper.WriteToBuffer(questShow, buffer);
		BinaryHelper.WriteToBuffer(questClass, buffer);
		BinaryHelper.WriteToBuffer(questSubClass, buffer);
		BinaryHelper.SaveToBuffer(questPublisher, buffer);
		BinaryHelper.SaveToBuffer(questVerifier, buffer);
		BinaryHelper.SaveToBuffer(questGuider, buffer);
		BinaryHelper.WriteToBuffer(questReferActvt, buffer);
		BinaryHelper.WriteToBuffer(questTimeMax, buffer);
		BinaryHelper.WriteToBuffer(questSameAsID, buffer);
		BinaryHelper.WriteToBuffer(questRepeatType, buffer);
		BinaryHelper.WriteToBuffer(questRepeatMax, buffer);
		BinaryHelper.WriteToBuffer(questLimitMapType, buffer);
		BinaryHelper.WriteToBuffer(questLimitMapID, buffer);
		BinaryHelper.WriteToBuffer(questReqMinLv, buffer);
		BinaryHelper.WriteToBuffer(questReqMaxLv, buffer);
		BinaryHelper.WriteToBuffer(questReqSect, buffer);
		BinaryHelper.WriteToBuffer(questReqCareer, buffer);
		BinaryHelper.WriteToBuffer(questReqGender, buffer);
		BinaryHelper.WriteToBuffer(questReqCamp, buffer);
		BinaryHelper.SequenceWriteToBuffer(questReqQuests, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(questReqCheques, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(questReqItems, buffer);
		BinaryHelper.SaveToBuffer(questReqQuestion, buffer);
		BinaryHelper.SaveToBuffer(questReqExtra, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(questInitCheques, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(questInitItems, buffer);
		BinaryHelper.SaveToBuffer(questInitExtra, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(questRewardCheques, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(questRewardItems, buffer);
		BinaryHelper.SaveToBuffer(questRewardExtra, buffer);
		BinaryHelper.SaveToBuffer(questSubmitTest, buffer);
		BinaryHelper.SaveToBuffer(questSubmitRevise, buffer);
		BinaryHelper.SaveToBuffer(questWatchPlay, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(questConditions, buffer);
		BinaryHelper.BlockArrayWriteToBuffer(questScripts, buffer);
		BinaryHelper.ArrayWriteToBuffer(questBeforeDialogues, buffer);
		BinaryHelper.ArrayWriteToBuffer(questAfterDialogues, buffer);
		BinaryHelper.WriteToBuffer(questSkipCostID, buffer);
		BinaryHelper.WriteToBuffer(questSkipCost, buffer);
		BinaryHelper.WriteToBuffer(questCancelCostID, buffer);
		BinaryHelper.WriteToBuffer(questCancelCost, buffer);
		BinaryHelper.WriteToBuffer(questSortOrder, buffer);
		BinaryHelper.WriteToBuffer(questLeftId, buffer);
	}
}
