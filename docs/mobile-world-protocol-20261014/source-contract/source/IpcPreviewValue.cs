public class IpcPreviewValue : BinaryHelper.ISerializable
{
	public uint lastMapId;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out lastMapId, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(lastMapId, buffer);
	}
}
