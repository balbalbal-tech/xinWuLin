public class QuestDef
{
	public const float QUEST_INTERACTIVE_DIST_MAX = 1.5f;

	public const int QuestObjType_AutoNav_NPCPt = 11;

	public const int QuestObjType_AutoNav_SObjPt = 12;

	public const int QuestObjType_AutoNav_FuncType = 13;

	public const int QuestObjType_AutoNav_FuncId = 14;

	public static bool IsNPCType(QuestObjType objType)
	{
		if (objType == QuestObjType.NPC || objType == QuestObjType.NPCPt)
		{
			return true;
		}
		return false;
	}

	public static bool IsSObjType(QuestObjType objType)
	{
		if (objType == QuestObjType.SObj || objType == QuestObjType.SObjPt)
		{
			return true;
		}
		return false;
	}

	public static bool IsGuideType(QuestObjType objType)
	{
		if (objType == QuestObjType.Guide)
		{
			return true;
		}
		return false;
	}
}
