using CodeShare;
using UnityEngine;

public class WorldMapItemSlot : CodeShare.UIItemSlot
{
	public UILabel mapName;

	public UILabel mapLv;

	private MapTransmitData data;

	protected override void OnReset()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		base.OnReset();
		data = GetItemData<MapTransmitData>();
		if (data != null)
		{
			mapName.text = TextMgr.GetMapName(data.V.toMapId);
			mapLv.text = TextMgr.Format(Text4UI.MapLevelLimitHint, data.V.levelReq);
			if (Hero.Instance.Level < data.V.levelReq)
			{
				mapLv.color = Color32.op_Implicit(new Color32((byte)179, (byte)58, (byte)58, byte.MaxValue));
			}
			else
			{
				mapLv.color = Color32.op_Implicit(DataManager.whiteColor32);
			}
			base.gameObject.transform.localPosition = Vector2.op_Implicit(new Vector2(data.V.uiPosX, data.V.uiPosY));
		}
	}
}
