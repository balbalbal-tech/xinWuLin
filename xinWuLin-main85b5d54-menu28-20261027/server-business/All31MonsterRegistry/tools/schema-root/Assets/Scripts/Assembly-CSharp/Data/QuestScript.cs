using System.Collections.Generic;

public class QuestScript : BinaryHelper.ISerializable
{
	public List<uint> scriptIDs;

	public List<string> scriptArgs;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.SequenceReadFromBuffer(out scriptIDs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out scriptArgs, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.SequenceWriteToBuffer(scriptIDs, buffer);
		BinaryHelper.SequenceWriteToBuffer(scriptArgs, buffer);
	}
}
