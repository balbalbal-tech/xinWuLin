public class MapNpcshow : BinaryHelper.ISerializable
{
	public uint Id;

	public string name;

	public uint mapid;

	public uint inorder;

	public bool show;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "auto_map_npcshow";
	}

	public ulong GetTableKeyValue()
	{
		return Id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out Id, buffer);
		BinaryHelper.ReadFromBuffer(out name, buffer);
		BinaryHelper.ReadFromBuffer(out mapid, buffer);
		BinaryHelper.ReadFromBuffer(out inorder, buffer);
		BinaryHelper.ReadFromBuffer(out show, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(Id, buffer);
		BinaryHelper.WriteToBuffer(name, buffer);
		BinaryHelper.WriteToBuffer(mapid, buffer);
		BinaryHelper.WriteToBuffer(inorder, buffer);
		BinaryHelper.WriteToBuffer(show, buffer);
	}
}
