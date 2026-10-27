using System.Collections.Generic;

public class npc_function : BinaryHelper.ISerializable
{
	public uint Id;

	public List<uint> protoIDs;

	public List<uint> spawnIDs;

	public uint buttonSort;

	public uint funcType;

	public uint funcLevel;

	public uint funcLockID;

	public uint funcQuestReq;

	public bool funcTeamReq;

	public bool funcTeamLeaderReq;

	public bool funcTeamGatherReq;

	public uint funcTeamMemNumReq;

	public uint funcParam1;

	public uint funcParam2;

	public List<uint> funcVParams1;

	public List<uint> funcVParams2;

	public List<uint> npcMultipleStates;

	public string command_url;

	public uint isClose;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Sort;
	}

	public static string GetTableName()
	{
		return "auto_npc_function";
	}

	public ulong GetTableKeyValue()
	{
		return Id;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out Id, buffer);
		BinaryHelper.SequenceReadFromBuffer(out protoIDs, buffer);
		BinaryHelper.SequenceReadFromBuffer(out spawnIDs, buffer);
		BinaryHelper.ReadFromBuffer(out buttonSort, buffer);
		BinaryHelper.ReadFromBuffer(out funcType, buffer);
		BinaryHelper.ReadFromBuffer(out funcLevel, buffer);
		BinaryHelper.ReadFromBuffer(out funcLockID, buffer);
		BinaryHelper.ReadFromBuffer(out funcQuestReq, buffer);
		BinaryHelper.ReadFromBuffer(out funcTeamReq, buffer);
		BinaryHelper.ReadFromBuffer(out funcTeamLeaderReq, buffer);
		BinaryHelper.ReadFromBuffer(out funcTeamGatherReq, buffer);
		BinaryHelper.ReadFromBuffer(out funcTeamMemNumReq, buffer);
		BinaryHelper.ReadFromBuffer(out funcParam1, buffer);
		BinaryHelper.ReadFromBuffer(out funcParam2, buffer);
		BinaryHelper.SequenceReadFromBuffer(out funcVParams1, buffer);
		BinaryHelper.SequenceReadFromBuffer(out funcVParams2, buffer);
		BinaryHelper.SequenceReadFromBuffer(out npcMultipleStates, buffer);
		BinaryHelper.ReadFromBuffer(out command_url, buffer);
		BinaryHelper.ReadFromBuffer(out isClose, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(Id, buffer);
		BinaryHelper.SequenceWriteToBuffer(protoIDs, buffer);
		BinaryHelper.SequenceWriteToBuffer(spawnIDs, buffer);
		BinaryHelper.WriteToBuffer(buttonSort, buffer);
		BinaryHelper.WriteToBuffer(funcType, buffer);
		BinaryHelper.WriteToBuffer(funcLevel, buffer);
		BinaryHelper.WriteToBuffer(funcLockID, buffer);
		BinaryHelper.WriteToBuffer(funcQuestReq, buffer);
		BinaryHelper.WriteToBuffer(funcTeamReq, buffer);
		BinaryHelper.WriteToBuffer(funcTeamLeaderReq, buffer);
		BinaryHelper.WriteToBuffer(funcTeamGatherReq, buffer);
		BinaryHelper.WriteToBuffer(funcTeamMemNumReq, buffer);
		BinaryHelper.WriteToBuffer(funcParam1, buffer);
		BinaryHelper.WriteToBuffer(funcParam2, buffer);
		BinaryHelper.SequenceWriteToBuffer(funcVParams1, buffer);
		BinaryHelper.SequenceWriteToBuffer(funcVParams2, buffer);
		BinaryHelper.SequenceWriteToBuffer(npcMultipleStates, buffer);
		BinaryHelper.WriteToBuffer(command_url, buffer);
		BinaryHelper.WriteToBuffer(isClose, buffer);
	}
}
