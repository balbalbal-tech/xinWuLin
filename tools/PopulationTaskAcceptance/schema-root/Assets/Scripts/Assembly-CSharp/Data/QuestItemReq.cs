public class QuestItemReq : QuestItem
{
	public bool isDestroy;

	public bool isRefund;

	public bool isBinding;

	public override void LoadFromBuffer(NetBuffer buffer)
	{
		base.LoadFromBuffer(buffer);
		BinaryHelper.ReadFromBuffer(out isDestroy, buffer);
		BinaryHelper.ReadFromBuffer(out isRefund, buffer);
		BinaryHelper.ReadFromBuffer(out isBinding, buffer);
	}

	public override void SaveToBuffer(NetBuffer buffer)
	{
		base.SaveToBuffer(buffer);
		BinaryHelper.WriteToBuffer(isDestroy, buffer);
		BinaryHelper.WriteToBuffer(isRefund, buffer);
		BinaryHelper.WriteToBuffer(isBinding, buffer);
	}
}
