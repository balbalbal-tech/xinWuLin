public class QuestItemInit : QuestItem
{
	public bool isBinding;

	public bool isRetrieve;

	public override void LoadFromBuffer(NetBuffer buffer)
	{
		base.LoadFromBuffer(buffer);
		BinaryHelper.ReadFromBuffer(out isBinding, buffer);
		BinaryHelper.ReadFromBuffer(out isRetrieve, buffer);
	}

	public override void SaveToBuffer(NetBuffer buffer)
	{
		base.SaveToBuffer(buffer);
		BinaryHelper.WriteToBuffer(isBinding, buffer);
		BinaryHelper.WriteToBuffer(isRetrieve, buffer);
	}
}
