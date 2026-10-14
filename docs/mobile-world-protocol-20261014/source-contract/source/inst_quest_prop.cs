using System.Collections.Generic;

public class inst_quest_prop
{
	public enum Status
	{
		IsFinished = 1,
		IsFailed = 2,
		IsHide = 4,
		ProtoPrivate = 0x10000,
		ForConditions = 0x20000,
		ForRewards = 0x40000,
		ForDialogues = 0x80000,
		ForSubClass = 0x100000,
		ForVerifier = 0x200000
	}

	public struct Condition
	{
		public long progress;

		public long userData;
	}

	public uint questTypeID;

	public uint questStatus;

	public long questAcceptTime;

	public long questExpireTime;

	public List<Condition> questConditions;

	public Dictionary<byte, long> questArgs;

	public Dictionary<string, string> questStrArgs;

	public void Load(NetBuffer pck)
	{
		pck.Read(out uint _);
		pck.Read(out questTypeID);
		pck.Read(out questStatus);
		pck.Read(out questAcceptTime);
		pck.Read(out questExpireTime);
		pck.Read(out byte value2);
		if (value2 != 0)
		{
			questConditions = new List<Condition>(value2);
			Condition item = default(Condition);
			for (byte b = 0; b < value2; b++)
			{
				pck.Read(out item.progress);
				pck.Read(out item.userData);
				questConditions.Add(item);
			}
		}
		pck.Read(out byte value3);
		if (value3 != 0)
		{
			questArgs = new Dictionary<byte, long>(value3);
			for (byte b2 = 0; b2 < value3; b2++)
			{
				pck.Read(out byte value4);
				pck.Read(out long value5);
				questArgs.Add(value4, value5);
			}
		}
		pck.Read(out byte value6);
		if (value6 != 0)
		{
			questStrArgs = new Dictionary<string, string>(value6);
			for (byte b3 = 0; b3 < value6; b3++)
			{
				pck.Read(out string value7);
				pck.Read(out string value8);
				questStrArgs.Add(value7, value8);
			}
		}
	}
}
