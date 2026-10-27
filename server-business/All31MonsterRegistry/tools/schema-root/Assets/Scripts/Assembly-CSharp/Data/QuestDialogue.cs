public class QuestDialogue : BinaryHelper.ISerializable
{
	public enum Type
	{
		Normal,
		Bubble,
		Transition,
		Cutscene,
		Movie
	}

	public uint dialogueId;

	public uint groupId;

	public string title;

	public uint type;

	public uint who;

	public uint keep;

	public uint param;

	public static TableDriverType GetTableDriverType()
	{
		return TableDriverType.Sort;
	}

	public static string GetTableName()
	{
		return "quest_dialogue";
	}

	public ulong GetTableKeyValue()
	{
		return dialogueId;
	}

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out dialogueId, buffer);
		BinaryHelper.ReadFromBuffer(out groupId, buffer);
		BinaryHelper.ReadFromBuffer(out title, buffer);
		BinaryHelper.ReadFromBuffer(out type, buffer);
		BinaryHelper.ReadFromBuffer(out who, buffer);
		BinaryHelper.ReadFromBuffer(out keep, buffer);
		BinaryHelper.ReadFromBuffer(out param, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(dialogueId, buffer);
		BinaryHelper.WriteToBuffer(groupId, buffer);
		BinaryHelper.WriteToBuffer(title, buffer);
		BinaryHelper.WriteToBuffer(type, buffer);
		BinaryHelper.WriteToBuffer(who, buffer);
		BinaryHelper.WriteToBuffer(keep, buffer);
		BinaryHelper.WriteToBuffer(param, buffer);
	}
}
