public class TeleportPoint : BinaryHelper.ISerializable
{
	public uint Id;

	public string name;

	public uint map_id;

	public uint map_type;

	public float x;

	public float y;

	public float z;

	public float o;

	public float r;

	public uint trait;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "teleport_point";
	}

	public ulong GetTableKeyValue()
	{
		return Id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out Id, buffer);
		BinaryHelper.ReadFromBuffer(out name, buffer);
		BinaryHelper.ReadFromBuffer(out map_id, buffer);
		BinaryHelper.ReadFromBuffer(out map_type, buffer);
		BinaryHelper.ReadFromBuffer(out x, buffer);
		BinaryHelper.ReadFromBuffer(out y, buffer);
		BinaryHelper.ReadFromBuffer(out z, buffer);
		BinaryHelper.ReadFromBuffer(out o, buffer);
		BinaryHelper.ReadFromBuffer(out r, buffer);
		BinaryHelper.ReadFromBuffer(out trait, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(Id, buffer);
		BinaryHelper.WriteToBuffer(name, buffer);
		BinaryHelper.WriteToBuffer(map_id, buffer);
		BinaryHelper.WriteToBuffer(map_type, buffer);
		BinaryHelper.WriteToBuffer(x, buffer);
		BinaryHelper.WriteToBuffer(y, buffer);
		BinaryHelper.WriteToBuffer(z, buffer);
		BinaryHelper.WriteToBuffer(o, buffer);
		BinaryHelper.WriteToBuffer(r, buffer);
		BinaryHelper.WriteToBuffer(trait, buffer);
	}
}
