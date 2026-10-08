using System.Collections.Generic;

public class CombinedModel : BinaryHelper.ISerializable
{
	public uint Id;

	public List<uint> streamer;

	public List<string> point;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Hash;
	}

	public static string GetTableName()
	{
		return "auto_combined_model";
	}

	public ulong GetTableKeyValue()
	{
		return Id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out Id, buffer);
		BinaryHelper.SequenceReadFromBuffer(out streamer, buffer);
		BinaryHelper.SequenceReadFromBuffer(out point, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(Id, buffer);
		BinaryHelper.SequenceWriteToBuffer(streamer, buffer);
		BinaryHelper.SequenceWriteToBuffer(point, buffer);
	}
}
