using System.Collections.Generic;

public class MapRandSpawn : BinaryHelper.ISerializable
{
	public uint Id;

	public uint npcId;

	public List<uint> lmIds;

	public byte cycleType;

	public string strTimes;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "auto_map_rand_spawn";
	}

	public ulong GetTableKeyValue()
	{
		return Id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out Id, buffer);
		BinaryHelper.ReadFromBuffer(out npcId, buffer);
		BinaryHelper.SequenceReadFromBuffer(out lmIds, buffer);
		BinaryHelper.ReadFromBuffer(out cycleType, buffer);
		BinaryHelper.ReadFromBuffer(out strTimes, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(Id, buffer);
		BinaryHelper.WriteToBuffer(npcId, buffer);
		BinaryHelper.SequenceWriteToBuffer(lmIds, buffer);
		BinaryHelper.WriteToBuffer(cycleType, buffer);
		BinaryHelper.WriteToBuffer(strTimes, buffer);
	}
}
