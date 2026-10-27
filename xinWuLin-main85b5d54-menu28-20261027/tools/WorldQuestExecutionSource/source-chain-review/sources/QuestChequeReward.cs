public class QuestChequeReward : QuestCheque
{
	public bool isExtra;

	public float chance;

	public override void LoadFromBuffer(NetBuffer buffer)
	{
		base.LoadFromBuffer(buffer);
		BinaryHelper.ReadFromBuffer(out isExtra, buffer);
		BinaryHelper.ReadFromBuffer(out chance, buffer);
	}

	public override void SaveToBuffer(NetBuffer buffer)
	{
		base.SaveToBuffer(buffer);
		BinaryHelper.WriteToBuffer(isExtra, buffer);
		BinaryHelper.WriteToBuffer(chance, buffer);
	}
}
