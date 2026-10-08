using CodeShare;
using UnityEngine;

public class SkillGroupSlot : CodeShare.UIItemSlot
{
	public UISprite m_icon;

	public GameObject m_equip;

	public GameObject m_Grey;

	public uint mSpellId;

	public UISprite m_Cover;

	public UILabel m_level;

	public GameObject m_select;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		if (CodeShare.UIItemSlot.allGOs.ContainsKey("$selectObj"))
		{
			m_select = CodeShare.UIItemSlot.allGOs["$selectObj"].gameObject;
		}
	}

	protected override void OnReset()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		base.OnReset();
		m_level.text = string.Empty;
		m_level.pivot = UIWidget.Pivot.Right;
		((Component)m_level).gameObject.transform.localPosition = new Vector3(40f, ((Component)m_level).gameObject.transform.localPosition.y, ((Component)m_level).gameObject.transform.localPosition.z);
		((Component)m_level).gameObject.SetActive(true);
		m_level.overflowMethod = UILabel.Overflow.ResizeFreely;
		SkillGroupSlotData itemData = GetItemData<SkillGroupSlotData>();
		if ((Object)(object)m_equip != (Object)null && m_equip.activeSelf)
		{
			m_equip.SetActive(false);
		}
		if (itemData != null)
		{
			mSpellId = itemData.spellId;
			SpellPrototype spellPrototype = SpellMgr.Instance.GetSpellPrototype(itemData.spellId);
			if (spellPrototype != null)
			{
				DataManager.GetIconPath(spellPrototype.siInfo.spellIconId, m_icon);
				m_icon.color = Color.white;
				if (itemData.spellLevel != 0)
				{
					m_level.text = itemData.spellLevel.ToString();
					return;
				}
				m_icon.color = Color.black;
				m_level.text = "";
			}
			else
			{
				m_icon.spriteName = "jinengdi";
			}
		}
		else
		{
			m_icon.spriteName = string.Empty;
		}
	}

	public void CastSpell()
	{
		SpellPrototype spellPrototype = SpellMgr.Instance.GetSpellPrototype(mSpellId);
		if (spellPrototype != null)
		{
			if (Hero.Instance.HasPvpFlag(ObjectDef.PVP_FLAG.PVP_FLAG_ENABLE_ZONE_SAFE) && !spellPrototype.siInfo.spellFlags.isUseInSafeZone)
			{
				PromptBoxMgr.Instance.PopBubbleMessage(Text4UI.All_Tips_1);
			}
			else
			{
				AutoState.Instance.ManualPressSpell(spellPrototype);
			}
		}
	}

	protected override void OnSelected()
	{
		base.OnSelected();
		if ((Object)(object)m_select != (Object)null)
		{
			m_select.SetActive(true);
		}
	}

	protected override void UnSelected()
	{
		base.OnSelected();
		if ((Object)(object)m_select != (Object)null)
		{
			m_select.SetActive(false);
		}
	}
}
