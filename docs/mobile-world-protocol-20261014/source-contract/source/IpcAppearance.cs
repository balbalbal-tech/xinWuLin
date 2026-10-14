public class IpcAppearance : BinaryHelper.ISerializable
{
	public uint charTypeId;

	public uint cfgId;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out charTypeId, buffer);
		BinaryHelper.ReadFromBuffer(out cfgId, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(charTypeId, buffer);
		BinaryHelper.WriteToBuffer(cfgId, buffer);
	}
}
