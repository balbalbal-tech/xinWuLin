public class CreatureSpawn : BinaryHelper.ISerializable
{
	public class Flags : BinaryHelper.ISerializable
	{
		public bool isRespawn;

		public bool isPlaceholder;

		public virtual void LoadFromBuffer(NetBuffer buffer)
		{
			BinaryHelper.ReadFromBuffer(out isRespawn, buffer);
			BinaryHelper.ReadFromBuffer(out isPlaceholder, buffer);
		}

		public virtual void SaveToBuffer(NetBuffer buffer)
		{
			BinaryHelper.WriteToBuffer(isRespawn, buffer);
			BinaryHelper.WriteToBuffer(isPlaceholder, buffer);
		}
	}

	public uint spawnId;

	public Flags flags;

	public uint entry;

	public uint level;

	public uint round;

	public uint map_id;

	public uint map_type;

	public float x;

	public float y;

	public float z;

	public float o;

	public uint idleType;

	public uint wayPointId;

	public uint stageIndex;

	public uint trait;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "creature_spawn";
	}

	public ulong GetTableKeyValue()
	{
		return spawnId;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out spawnId, buffer);
		BinaryHelper.LoadFromBuffer<Flags>(out flags, buffer);
		BinaryHelper.ReadFromBuffer(out entry, buffer);
		BinaryHelper.ReadFromBuffer(out level, buffer);
		BinaryHelper.ReadFromBuffer(out round, buffer);
		BinaryHelper.ReadFromBuffer(out map_id, buffer);
		BinaryHelper.ReadFromBuffer(out map_type, buffer);
		BinaryHelper.ReadFromBuffer(out x, buffer);
		BinaryHelper.ReadFromBuffer(out y, buffer);
		BinaryHelper.ReadFromBuffer(out z, buffer);
		BinaryHelper.ReadFromBuffer(out o, buffer);
		BinaryHelper.ReadFromBuffer(out idleType, buffer);
		BinaryHelper.ReadFromBuffer(out wayPointId, buffer);
		BinaryHelper.ReadFromBuffer(out stageIndex, buffer);
		BinaryHelper.ReadFromBuffer(out trait, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(spawnId, buffer);
		BinaryHelper.SaveToBuffer(flags, buffer);
		BinaryHelper.WriteToBuffer(entry, buffer);
		BinaryHelper.WriteToBuffer(level, buffer);
		BinaryHelper.WriteToBuffer(round, buffer);
		BinaryHelper.WriteToBuffer(map_id, buffer);
		BinaryHelper.WriteToBuffer(map_type, buffer);
		BinaryHelper.WriteToBuffer(x, buffer);
		BinaryHelper.WriteToBuffer(y, buffer);
		BinaryHelper.WriteToBuffer(z, buffer);
		BinaryHelper.WriteToBuffer(o, buffer);
		BinaryHelper.WriteToBuffer(idleType, buffer);
		BinaryHelper.WriteToBuffer(wayPointId, buffer);
		BinaryHelper.WriteToBuffer(stageIndex, buffer);
		BinaryHelper.WriteToBuffer(trait, buffer);
	}
}
