using CodeShare;

public class NormalSpellSlot : CodeShare.UIItemSlot
{
	public UISprite m_skillIcon;

	public UILabel m_skillName;

	public UILabel m_skillInfo;

	protected override void OnReset()
	{
		base.OnReset();
		WuGongData itemData = GetItemData<WuGongData>();
		SpellInfo entry = DBMgr.Instance.tblSpellInfo.GetEntry(itemData.spellStudy.spellid);
		DataManager.GetIconPath(entry.spellIconId, m_skillIcon);
		m_skillName.text = StringBuilderManager.Concat(TextMgr.GetSpellName(entry.spellID), "：");
		m_skillInfo.text = TextMgr.GetSpellDesc(entry.spellID);
	}

	private void OnClick_skill()
	{
		OnClickItem();
	}
}
