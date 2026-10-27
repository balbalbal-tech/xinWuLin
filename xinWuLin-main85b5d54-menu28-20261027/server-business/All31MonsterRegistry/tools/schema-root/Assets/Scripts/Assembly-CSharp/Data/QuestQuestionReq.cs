public class QuestQuestionReq : BinaryHelper.ISerializable
{
	public uint questionId;

	public byte optionId;

	public virtual void LoadFromBuffer(NetBuffer buffer)
	{
		BinaryHelper.ReadFromBuffer(out questionId, buffer);
		BinaryHelper.ReadFromBuffer(out optionId, buffer);
	}

	public virtual void SaveToBuffer(NetBuffer buffer)
	{
		BinaryHelper.WriteToBuffer(questionId, buffer);
		BinaryHelper.WriteToBuffer(optionId, buffer);
	}
}
