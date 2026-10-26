public class QuestChequeReq : QuestCheque
{
	public bool isCost;

	public bool isRefund;

	public override void LoadFromBuffer(NetBuffer buffer)
	{
		base.LoadFromBuffer(buffer);
		BinaryHelper.ReadFromBuffer(out isCost, buffer);
		BinaryHelper.ReadFromBuffer(out isRefund, buffer);
	}

	public override void SaveToBuffer(NetBuffer buffer)
	{
		base.SaveToBuffer(buffer);
		BinaryHelper.WriteToBuffer(isCost, buffer);
		BinaryHelper.WriteToBuffer(isRefund, buffer);
	}
}
