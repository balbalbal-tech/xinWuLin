using System.Collections.Generic;

public class QuestCondition : BinaryHelper.ISerializable
{
	public uint conditionType;

	public List<uint> conditionIds;

	public ulong conditionNum;

	public List<uint> conditionArgs;

	public List<bool> conditionFlags;

	public QuestObjInst forNavInfo;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out conditionType, buffer);
		BinaryHelper.SequenceReadFromBuffer(out conditionIds, buffer);
		BinaryHelper.ReadFromBuffer(out conditionNum, buffer);
		BinaryHelper.SequenceReadFromBuffer(out conditionArgs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out conditionFlags, buffer);
		BinaryHelper.LoadFromBuffer<QuestObjInst>(out forNavInfo, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(conditionType, buffer);
		BinaryHelper.SequenceWriteToBuffer(conditionIds, buffer);
		BinaryHelper.WriteToBuffer(conditionNum, buffer);
		BinaryHelper.SequenceWriteToBuffer(conditionArgs, buffer);
		BinaryHelper.SequenceWriteToBuffer(conditionFlags, buffer);
		BinaryHelper.SaveToBuffer(forNavInfo, buffer);
	}
}
