public class QuestItem : BinaryHelper.ISerializable
{
	public uint itemTypeID;

	public uint itemCount;

	public uint reqCareer;

	public uint reqGender;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out itemTypeID, buffer);
		BinaryHelper.ReadFromBuffer(out itemCount, buffer);
		BinaryHelper.ReadFromBuffer(out reqCareer, buffer);
		BinaryHelper.ReadFromBuffer(out reqGender, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(itemTypeID, buffer);
		BinaryHelper.WriteToBuffer(itemCount, buffer);
		BinaryHelper.WriteToBuffer(reqCareer, buffer);
		BinaryHelper.WriteToBuffer(reqGender, buffer);
	}
}
