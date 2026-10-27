using System.Collections.Generic;

public class GameTime : BinaryHelper.ISerializable
{
	public enum Type
	{
		None = 0,
		ArenaSettle = 10001,
		GuardianSettle = 10002
	}

	public uint Id;

	public uint startDays;

	public byte cycleType;

	public byte limitType;

	public List<byte> limitDays;

	public List<byte> actvtHours;

	public string strTimes;

	public string strArgs;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "game_time";
	}

	public ulong GetTableKeyValue()
	{
		return Id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out Id, buffer);
		BinaryHelper.ReadFromBuffer(out startDays, buffer);
		BinaryHelper.ReadFromBuffer(out cycleType, buffer);
		BinaryHelper.ReadFromBuffer(out limitType, buffer);
		BinaryHelper.SequenceReadFromBuffer(out limitDays, buffer);
		BinaryHelper.SequenceReadFromBuffer(out actvtHours, buffer);
		BinaryHelper.ReadFromBuffer(out strTimes, buffer);
		BinaryHelper.ReadFromBuffer(out strArgs, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(Id, buffer);
		BinaryHelper.WriteToBuffer(startDays, buffer);
		BinaryHelper.WriteToBuffer(cycleType, buffer);
		BinaryHelper.WriteToBuffer(limitType, buffer);
		BinaryHelper.SequenceWriteToBuffer(limitDays, buffer);
		BinaryHelper.SequenceWriteToBuffer(actvtHours, buffer);
		BinaryHelper.WriteToBuffer(strTimes, buffer);
		BinaryHelper.WriteToBuffer(strArgs, buffer);
	}
}
