public class InstPlayerPreviewInfo : BinaryHelper.ISerializable
{
	public uint ipcInstID;

	public string ipcNickName;

	public IpcAppearance ipcAppearance;

	public byte ipcCareer;

	public byte ipcGender;

	public long ipcExp;

	public uint ipcLevel;

	public uint ipcVipLevel;

	public long ipcCreateTime;

	public long ipcLastOnlineTime;

	public string ipcEffectItems;

	public IpcPreviewValue ipcPreviewValue;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "inst_player_char";
	}

	public ulong GetTableKeyValue()
	{
		return ipcInstID;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out ipcInstID, buffer);
		BinaryHelper.ReadFromBuffer(out ipcNickName, buffer);
		XBinaryHelper.LoadFromBuffer<IpcAppearance>(out ipcAppearance, buffer);
		BinaryHelper.ReadFromBuffer(out ipcCareer, buffer);
		BinaryHelper.ReadFromBuffer(out ipcGender, buffer);
		BinaryHelper.ReadFromBuffer(out ipcExp, buffer);
		BinaryHelper.ReadFromBuffer(out ipcLevel, buffer);
		BinaryHelper.ReadFromBuffer(out ipcVipLevel, buffer);
		BinaryHelper.ReadFromBuffer(out ipcCreateTime, buffer);
		BinaryHelper.ReadFromBuffer(out ipcLastOnlineTime, buffer);
		BinaryHelper.ReadFromBuffer(out ipcEffectItems, buffer);
		XBinaryHelper.LoadFromBuffer<IpcPreviewValue>(out ipcPreviewValue, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(ipcInstID, buffer);
		BinaryHelper.WriteToBuffer(ipcNickName, buffer);
		XBinaryHelper.SaveToBuffer(ipcAppearance, buffer);
		BinaryHelper.WriteToBuffer(ipcCareer, buffer);
		BinaryHelper.WriteToBuffer(ipcGender, buffer);
		BinaryHelper.WriteToBuffer(ipcExp, buffer);
		BinaryHelper.WriteToBuffer(ipcLevel, buffer);
		BinaryHelper.WriteToBuffer(ipcVipLevel, buffer);
		BinaryHelper.WriteToBuffer(ipcCreateTime, buffer);
		BinaryHelper.WriteToBuffer(ipcLastOnlineTime, buffer);
		BinaryHelper.WriteToBuffer(ipcEffectItems, buffer);
		XBinaryHelper.SaveToBuffer(ipcPreviewValue, buffer);
	}
}
