using System.Collections.Generic;

public class SObjPrototype : BinaryHelper.ISerializable
{
	public class Flags : BinaryHelper.ISerializable
	{
		public bool isExclusiveTrigger;

		public bool isRemoveAfterTriggerDone;

		public bool isPlayerInteresting;

		public bool isCreatureInteresting;

		public bool isClientInvisible;

		public bool isShowUIAlways;

		public bool isShowMinimap;

		public bool isActivity;

		public bool is2DModel;

		public bool isHideName;

		public bool isCheckSpellLevel;

		public bool isTransfer;

		public virtual void LoadFromBuffer(NetBuffer buffer)
		{
			BinaryHelper.ReadFromBuffer(out isExclusiveTrigger, buffer);
			BinaryHelper.ReadFromBuffer(out isRemoveAfterTriggerDone, buffer);
			BinaryHelper.ReadFromBuffer(out isPlayerInteresting, buffer);
			BinaryHelper.ReadFromBuffer(out isCreatureInteresting, buffer);
			BinaryHelper.ReadFromBuffer(out isClientInvisible, buffer);
			BinaryHelper.ReadFromBuffer(out isShowUIAlways, buffer);
			BinaryHelper.ReadFromBuffer(out isShowMinimap, buffer);
			BinaryHelper.ReadFromBuffer(out isActivity, buffer);
			BinaryHelper.ReadFromBuffer(out is2DModel, buffer);
			BinaryHelper.ReadFromBuffer(out isHideName, buffer);
			BinaryHelper.ReadFromBuffer(out isCheckSpellLevel, buffer);
			BinaryHelper.ReadFromBuffer(out isTransfer, buffer);
		}

		public virtual void SaveToBuffer(NetBuffer buffer)
		{
			BinaryHelper.WriteToBuffer(isExclusiveTrigger, buffer);
			BinaryHelper.WriteToBuffer(isRemoveAfterTriggerDone, buffer);
			BinaryHelper.WriteToBuffer(isPlayerInteresting, buffer);
			BinaryHelper.WriteToBuffer(isCreatureInteresting, buffer);
			BinaryHelper.WriteToBuffer(isClientInvisible, buffer);
			BinaryHelper.WriteToBuffer(isShowUIAlways, buffer);
			BinaryHelper.WriteToBuffer(isShowMinimap, buffer);
			BinaryHelper.WriteToBuffer(isActivity, buffer);
			BinaryHelper.WriteToBuffer(is2DModel, buffer);
			BinaryHelper.WriteToBuffer(isHideName, buffer);
			BinaryHelper.WriteToBuffer(isCheckSpellLevel, buffer);
			BinaryHelper.WriteToBuffer(isTransfer, buffer);
		}
	}

	public class CostItem : BinaryHelper.ISerializable
	{
		public uint itemId;

		public uint itemNum;

		public virtual void LoadFromBuffer(NetBuffer buffer)
		{
			BinaryHelper.ReadFromBuffer(out itemId, buffer);
			BinaryHelper.ReadFromBuffer(out itemNum, buffer);
		}

		public virtual void SaveToBuffer(NetBuffer buffer)
		{
			BinaryHelper.WriteToBuffer(itemId, buffer);
			BinaryHelper.WriteToBuffer(itemNum, buffer);
		}
	}

	public uint sobjTypeId;

	public Flags sobjFlags;

	public uint modelId;

	public string modelSfx;

	public float modelScale;

	public uint minimapIconId;

	public uint minimapFontSize;

	public uint titleColor;

	public uint minRespawnTime;

	public uint maxRespawnTime;

	public uint teleportPointID;

	public uint teleportDelayTime;

	public uint lootSetID;

	public uint triggerSpellID;

	public uint triggerSpellLv;

	public uint triggerAnimTime;

	public List<CostItem> triggerCostItems;

	public List<uint> sobjReqQuestDoings;

	public uint sobjReqTrait;

	public float interactiveBestDist;

	public float triggerRadius;

	public uint delayEffective;

	public List<uint> spawnScriptIds;

	public List<string> spawnScriptArgs;

	public List<uint> playScriptIds;

	public List<string> playScriptArgs;

	public List<uint> triggerScriptIds;

	public List<string> triggerScriptArgs;

	public List<uint> triggerReqScriptIds;

	public List<string> triggerReqScriptArgs;

	public string sobjRemark;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "sobj_prototype";
	}

	public ulong GetTableKeyValue()
	{
		return sobjTypeId;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out sobjTypeId, buffer);
		BinaryHelper.LoadFromBuffer<Flags>(out sobjFlags, buffer);
		BinaryHelper.ReadFromBuffer(out modelId, buffer);
		BinaryHelper.ReadFromBuffer(out modelSfx, buffer);
		BinaryHelper.ReadFromBuffer(out modelScale, buffer);
		BinaryHelper.ReadFromBuffer(out minimapIconId, buffer);
		BinaryHelper.ReadFromBuffer(out minimapFontSize, buffer);
		BinaryHelper.ReadFromBuffer(out titleColor, buffer);
		BinaryHelper.ReadFromBuffer(out minRespawnTime, buffer);
		BinaryHelper.ReadFromBuffer(out maxRespawnTime, buffer);
		BinaryHelper.ReadFromBuffer(out teleportPointID, buffer);
		BinaryHelper.ReadFromBuffer(out teleportDelayTime, buffer);
		BinaryHelper.ReadFromBuffer(out lootSetID, buffer);
		BinaryHelper.ReadFromBuffer(out triggerSpellID, buffer);
		BinaryHelper.ReadFromBuffer(out triggerSpellLv, buffer);
		BinaryHelper.ReadFromBuffer(out triggerAnimTime, buffer);
		BinaryHelper.BlockSequenceReadFromBuffer(out triggerCostItems, buffer);
		BinaryHelper.SequenceReadFromBuffer(out sobjReqQuestDoings, buffer);
		BinaryHelper.ReadFromBuffer(out sobjReqTrait, buffer);
		BinaryHelper.ReadFromBuffer(out interactiveBestDist, buffer);
		BinaryHelper.ReadFromBuffer(out triggerRadius, buffer);
		BinaryHelper.ReadFromBuffer(out delayEffective, buffer);
		BinaryHelper.SequenceReadFromBuffer(out spawnScriptIds, buffer);
		BinaryHelper.SequenceReadFromBuffer(out spawnScriptArgs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out playScriptIds, buffer);
		BinaryHelper.SequenceReadFromBuffer(out playScriptArgs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out triggerScriptIds, buffer);
		BinaryHelper.SequenceReadFromBuffer(out triggerScriptArgs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out triggerReqScriptIds, buffer);
		BinaryHelper.SequenceReadFromBuffer(out triggerReqScriptArgs, buffer);
		BinaryHelper.ReadFromBuffer(out sobjRemark, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(sobjTypeId, buffer);
		BinaryHelper.SaveToBuffer(sobjFlags, buffer);
		BinaryHelper.WriteToBuffer(modelId, buffer);
		BinaryHelper.WriteToBuffer(modelSfx, buffer);
		BinaryHelper.WriteToBuffer(modelScale, buffer);
		BinaryHelper.WriteToBuffer(minimapIconId, buffer);
		BinaryHelper.WriteToBuffer(minimapFontSize, buffer);
		BinaryHelper.WriteToBuffer(titleColor, buffer);
		BinaryHelper.WriteToBuffer(minRespawnTime, buffer);
		BinaryHelper.WriteToBuffer(maxRespawnTime, buffer);
		BinaryHelper.WriteToBuffer(teleportPointID, buffer);
		BinaryHelper.WriteToBuffer(teleportDelayTime, buffer);
		BinaryHelper.WriteToBuffer(lootSetID, buffer);
		BinaryHelper.WriteToBuffer(triggerSpellID, buffer);
		BinaryHelper.WriteToBuffer(triggerSpellLv, buffer);
		BinaryHelper.WriteToBuffer(triggerAnimTime, buffer);
		BinaryHelper.BlockSequenceWriteToBuffer(triggerCostItems, buffer);
		BinaryHelper.SequenceWriteToBuffer(sobjReqQuestDoings, buffer);
		BinaryHelper.WriteToBuffer(sobjReqTrait, buffer);
		BinaryHelper.WriteToBuffer(interactiveBestDist, buffer);
		BinaryHelper.WriteToBuffer(triggerRadius, buffer);
		BinaryHelper.WriteToBuffer(delayEffective, buffer);
		BinaryHelper.SequenceWriteToBuffer(spawnScriptIds, buffer);
		BinaryHelper.SequenceWriteToBuffer(spawnScriptArgs, buffer);
		BinaryHelper.SequenceWriteToBuffer(playScriptIds, buffer);
		BinaryHelper.SequenceWriteToBuffer(playScriptArgs, buffer);
		BinaryHelper.SequenceWriteToBuffer(triggerScriptIds, buffer);
		BinaryHelper.SequenceWriteToBuffer(triggerScriptArgs, buffer);
		BinaryHelper.SequenceWriteToBuffer(triggerReqScriptIds, buffer);
		BinaryHelper.SequenceWriteToBuffer(triggerReqScriptArgs, buffer);
		BinaryHelper.WriteToBuffer(sobjRemark, buffer);
	}
}
