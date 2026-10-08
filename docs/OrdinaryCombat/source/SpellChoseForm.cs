using System.Collections.Generic;
using CodeShare;

public class SpellChoseForm : TableForm
{
	public UIItemGrid m_canUseSkillGrid;

	public UIItemGrid m_equipSkillGrid;

	private JinJiePage m_jinJiePage;

	private uint spellId;

	private uint spellLevel;

	public override void SetupArg(FormParamter p)
	{
		base.SetupArg(p);
		SpellStudy spellStudy = (SpellStudy)p.mArg0;
		spellId = spellStudy.spellid;
		if (p.mArg1 != null)
		{
			m_jinJiePage = (JinJiePage)p.mArg1;
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		MainWindow.Instance.SetSwitchBtn(show: true);
		MainWindow.Instance.SetdrugBtn(show: true);
		m_equipSkillGrid.gameObject.SetActive(false);
		GetEquipSkillDatas();
		m_canUseSkillGrid._OnSelect = delegate(CodeShare.UIItemSlot data)
		{
			if (data != null && data.GetItemData<SkillGroupSlotData>() != null)
			{
				SetGridShowByqingGONG();
				m_equipSkillGrid.gameObject.SetActive(true);
				spellLevel = data.GetItemData<SkillGroupSlotData>().spellLevel;
				if (m_jinJiePage != null)
				{
					m_jinJiePage.OtherShowSpellTip(data.GetItemData<SkillGroupSlotData>().spellId, spellLevel);
				}
			}
		};
		m_equipSkillGrid._OnSelect = delegate(CodeShare.UIItemSlot data)
		{
			if (data != null)
			{
				MPEventArgs e = new MPEventArgs
				{
					Type = MPETypes.UserChangeSpell
				};
				SkillGroupSlotData itemData = data.GetItemData<SkillGroupSlotData>();
				itemData.spellId = spellId;
				itemData.spellLevel = spellLevel;
				e.Params.Add(itemData);
				MPEventManager.Instance.AddNewEvent(e);
				m_equipSkillGrid.gameObject.SetActive(false);
			}
		};
		List<UIItemData> initDataProvider = m_canUseSkillGrid.InitDataProvider;
		if (SpellState.Instance.allSpellLearnInfos.TryGetValue(spellId, out var value))
		{
			spellLevel = value.spellLevel + value.extLevel;
			for (uint num = 1u; num <= spellLevel; num++)
			{
				SkillGroupSlotData skillGroupSlotData = new SkillGroupSlotData();
				skillGroupSlotData.spellLevel = num;
				skillGroupSlotData.spellId = spellId;
				initDataProvider.Add(skillGroupSlotData);
			}
		}
		else
		{
			base.gameObject.SetActive(false);
		}
		m_canUseSkillGrid.AutoFillNullObj = 20;
		m_canUseSkillGrid.DataProvider = initDataProvider;
	}

	protected void GetEquipSkillDatas()
	{
		List<UIItemData> initDataProvider = m_equipSkillGrid.InitDataProvider;
		for (int i = ((Hero.Instance.SpellPage == 0) ? 1 : ((Hero.Instance.SpellPage - 1) * 10)); i < 10 * Hero.Instance.SpellPage; i++)
		{
			SkillGroupSlotData skillGroupSlotData = new SkillGroupSlotData();
			skillGroupSlotData.slot = (byte)i;
			initDataProvider.Add(skillGroupSlotData);
		}
		m_equipSkillGrid.AutoFillNullObj = 10;
		m_equipSkillGrid.DataProvider = initDataProvider;
	}

	private void SetGridShowByqingGONG()
	{
		if (Hero.Instance.SpellPage == 1)
		{
			(m_equipSkillGrid.getComponentsInChildren()[0] as SpellChoseSlot).gameObject.SetActive(false);
			int i = 1;
			for (int count = m_equipSkillGrid.getComponentsInChildren().Count; i < count; i++)
			{
				(m_equipSkillGrid.getComponentsInChildren()[i] as SpellChoseSlot).gameObject.SetActive(true);
			}
		}
		else
		{
			int j = 0;
			for (int count2 = m_equipSkillGrid.getComponentsInChildren().Count; j < count2; j++)
			{
				(m_equipSkillGrid.getComponentsInChildren()[j] as SpellChoseSlot).gameObject.SetActive(true);
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	public void OnClick_CloseBtn()
	{
		base.gameObject.SetActive(false);
	}
}
