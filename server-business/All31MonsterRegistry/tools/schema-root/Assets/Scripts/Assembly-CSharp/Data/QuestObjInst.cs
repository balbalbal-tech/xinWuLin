public class QuestObjInst : BinaryHelper.ISerializable
{
	public uint objType;

	public uint objID;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out objType, buffer);
		BinaryHelper.ReadFromBuffer(out objID, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(objType, buffer);
		BinaryHelper.WriteToBuffer(objID, buffer);
	}
}
