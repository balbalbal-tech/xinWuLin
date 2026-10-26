public class QuestCheque : BinaryHelper.ISerializable
{
	public byte chequeType;

	public ulong chequeValue;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out chequeType, buffer);
		BinaryHelper.ReadFromBuffer(out chequeValue, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(chequeType, buffer);
		BinaryHelper.WriteToBuffer(chequeValue, buffer);
	}
}
