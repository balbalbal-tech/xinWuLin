using UnityEngine;

public class NpcDialogQuestList
{
	public ObjGUID objGUID;

	public GameObject gameObject;

	public int chatId;

	public int questId;

	public byte questCount;

	public UIQuestItemData[] questList = new UIQuestItemData[6];

	public void Clear()
	{
		questId = 0;
		questCount = 0;
		gameObject = null;
	}
}
