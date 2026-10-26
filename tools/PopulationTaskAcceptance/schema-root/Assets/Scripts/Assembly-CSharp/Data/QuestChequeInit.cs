public class QuestChequeInit : QuestCheque
{
	public bool isRetrieve;

	public override void LoadFromBuffer(NetBuffer buffer)
	{
		base.LoadFromBuffer(buffer);
		BinaryHelper.ReadFromBuffer(out isRetrieve, buffer);
	}

	public override void SaveToBuffer(NetBuffer buffer)
	{
		base.SaveToBuffer(buffer);
		BinaryHelper.WriteToBuffer(isRetrieve, buffer);
	}
}
