public class string_text_list : BinaryHelper.ISerializable
{
	public ulong stringID;

	public string stringEN;

	public string stringCN;

	public string stringVN;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "string_text_list";
	}

	public ulong GetTableKeyValue()
	{
		return stringID;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out stringID, buffer);
		BinaryHelper.ReadFromBuffer(out stringEN, buffer);
		BinaryHelper.ReadFromBuffer(out stringCN, buffer);
		BinaryHelper.ReadFromBuffer(out stringVN, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(stringID, buffer);
		BinaryHelper.WriteToBuffer(stringEN, buffer);
		BinaryHelper.WriteToBuffer(stringCN, buffer);
		BinaryHelper.WriteToBuffer(stringVN, buffer);
	}
}
