using System.Collections.Generic;
using System.Text;
using CodeShare;
using UnityEngine;

public class JiBenPage : TableForm
{
	private bool isPlayMusic;

	public UISprite m_icon;

	public UILabel m_info;

	public UISlider m_slider;

	public UIItemGrid m_skillGrid;

	public GameObject m_Tips;

	public UITable m_infoTable;

	public UILabel m_SpellName;

	public UILabel m_SpellDesc;

	public UILabel m_SpellUseLevel;

	public UILabel m_SpellDetail;

	public UITable m_SpellSkillTable;

	public UILabel m_UpdataNeed;

	public UILabel m_NextDetail;

	public GameObject m_skillBase;

	public GameObject m_SpellChoseForm;

	private SpellChoseForm m_spellChoseForm;

	public WuGongData wuGongData;

	protected override void OnOpen()
	{
		base.OnOpen();
		m_Tips.SetActive(false);
		InitForm();
		this.wuGongData = null;
		PalyGenreinfo entry = DBMgr.Instance.tblPalyGenreinfo.GetEntry((ulong)Hero.Instance.Career);
		DataManager.GetIconPath(entry.Icon, m_icon);
		m_info.text = TextMgr.GetText(entry.genreId, DESIGN_TEXT_TYPE.genreName);
		List<UIItemData> initDataProvider = m_skillGrid.InitDataProvider;
		for (int i = 97; i < 100; i++)
		{
			SpellStudy entry2 = DBMgr.Instance.tblSpellStudy.GetEntry((ulong)((long)Hero.Instance.Career * 100L + i));
			if (entry2 != null)
			{
				WuGongData wuGongData = new WuGongData();
				wuGongData.spellStudy = entry2;
				initDataProvider.Add(wuGongData);
			}
		}
		m_skillGrid.DataProvider = initDataProvider;
		m_skillGrid._OnSelect = OnClickItem;
		m_slider.value = 0f;
	}

	protected override void OnClose()
	{
		base.OnClose();
		m_spellChoseForm.Close();
		m_skillGrid._OnSelect = null;
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		if (!((Object)(object)base.gameObject == (Object)null) && base.gameObject.activeSelf)
		{
			if (args.Type == MPETypes.Tutorial_175)
			{
				m_skillGrid.SelectItemSlot(1);
			}
			else if (args.Type == MPETypes.Tutorial_164)
			{
				m_spellChoseForm.m_canUseSkillGrid.SelectItemSlot(0);
			}
			else if (args.Type == MPETypes.Tutorial_165)
			{
				m_spellChoseForm.m_equipSkillGrid.SelectItemSlot(3);
			}
			MPETypes type = args.Type;
			if (type == MPETypes.SpellInfoRefresh && wuGongData != null && !DBMgr.Instance.tblSpellInfo.GetEntry(wuGongData.spellStudy.spellid).spellFlags.isPassive)
			{
				ShowSpellChoseForm(wuGongData);
			}
		}
	}

	private void InitForm()
	{
		if (m_spellChoseForm == null)
		{
			m_spellChoseForm = MonoNode.New<SpellChoseForm>(m_SpellChoseForm);
			m_SpellChoseForm.SetActive(false);
		}
	}

	private void OnClickItem(CodeShare.UIItemSlot slot)
	{
		if (slot != null)
		{
			wuGongData = slot.GetItemData<WuGongData>();
			ShowWuGongInfo(wuGongData);
			if (!DBMgr.Instance.tblSpellInfo.GetEntry(wuGongData.spellStudy.spellid).spellFlags.isPassive)
			{
				ShowSpellChoseForm(wuGongData);
			}
		}
	}

	public void ShowSpellChoseForm(WuGongData wuGongData)
	{
		m_SpellChoseForm.SetActive(false);
		SpellStudy spellStudy = wuGongData.spellStudy;
		m_spellChoseForm.SetupArg(new FormParamter(spellStudy));
		m_spellChoseForm.Open();
	}

	private void ShowWuGongInfo(WuGongData wuGongData)
	{
		string empty = string.Empty;
		uint spellLv = 0u;
		SpellStudy spellStudy = wuGongData.spellStudy;
		uint spellid = spellStudy.spellid;
		DBMgr.Instance.tblSpellName.GetEntry(spellid);
		SpellPrototype spellProto = SpellMgr.Instance.GetSpellPrototype(spellid);
		empty = TextMgr.GetSpellName(spellid);
		m_SpellName.text = StringBuilderManager.Concat(ColorTools.GetStringWithColor(ColorType.Spell_Yellow, empty), SpellDetail.GetText(spellid, 1u, DESIGN_TEXT_TYPE.SkillType));
		m_SpellDesc.text = TextMgr.GetSpellDesc(spellid).Replace("\\n", "\n") + "\n";
		if (SpellState.Instance.allSpellLearnInfos.TryGetValue(spellid, out var value))
		{
			spellLv = value.spellLevel + value.extLevel;
			if (spellStudy.maxLevel != 0)
			{
				if (spellLv == spellStudy.maxLevel)
				{
					m_SpellUseLevel.text = StringBuilderManager.Concat(spellLv.ToString(), " ", TextMgr.GetText4UI(Text4UI.Common_Level), ColorTools.GetStringWithColor(ColorType.Text_Red, TextMgr.GetText4UI(Text4UI.MAX_LEVEL)));
				}
				else
				{
					m_SpellUseLevel.text = StringBuilderManager.Concat(spellLv.ToString(), " ", TextMgr.GetText4UI(Text4UI.Common_Level));
				}
			}
			else if (spellLv == spellStudy.studyLevel)
			{
				m_SpellUseLevel.text = StringBuilderManager.Concat(spellLv.ToString(), " ", TextMgr.GetText4UI(Text4UI.Common_Level), ColorTools.GetStringWithColor(ColorType.Text_Red, TextMgr.GetText4UI(Text4UI.MAX_LEVEL)));
			}
			else
			{
				m_SpellUseLevel.text = StringBuilderManager.Concat(spellLv.ToString(), " ", TextMgr.GetText4UI(Text4UI.Common_Level));
			}
			empty = SpellDetail.Instance.GetSkillDesc(spellProto, spellLv);
		}
		else
		{
			spellLv = 1u;
			m_SpellUseLevel.text = StringBuilderManager.Concat("1 ", TextMgr.GetText4UI(Text4UI.Common_Level));
			empty = SpellDetail.Instance.GetSkillDesc(spellProto, 1u);
		}
		m_SpellDetail.text = empty.Replace("\\n", "\n");
		string skillName1 = SpellDetail.GetText(spellid, spellLv, DESIGN_TEXT_TYPE.SkillName1);
		string skillName2 = SpellDetail.GetText(spellid, spellLv, DESIGN_TEXT_TYPE.SkillName2);
		if (!string.IsNullOrEmpty(skillName1))
		{
			((Component)m_SpellSkillTable).gameObject.SetActive(true);
			SpellDetail.Instance.GetSubSkillDesc(spellProto, spellLv, 1u);
			SetSkillText(1);
			if (!string.IsNullOrEmpty(skillName2))
			{
				SetSkillText(2);
			}
			else if (((Component)m_SpellSkillTable).transform.childCount > 1)
			{
				((Component)((Component)m_SpellSkillTable).transform.GetChild(1)).gameObject.SetActive(false);
			}
		}
		else
		{
			((Component)m_SpellSkillTable).gameObject.SetActive(false);
		}
		if (value == null)
		{
			((Component)m_NextDetail).gameObject.SetActive(false);
			StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
			builder.AppendLine(TextMgr.Format(Text4UI.NEED_HEOR_LEVEL, spellStudy.userLevel));
			CostType costType = (CostType)wuGongData.spellStudy.costType;
			List<uint> costSpell = wuGongData.spellStudy.costSpell;
			List<uint> costSpellLevel = wuGongData.spellStudy.costSpellLevel;
			switch (costType)
			{
			case CostType.And:
				builder.AppendLine(TextMgr.Format(Text4UI.NEED_SPELL_LEVEL_AND, costSpell[0], costSpellLevel[0], costSpell[1], costSpellLevel[1]));
				break;
			case CostType.Or:
				builder.AppendLine(TextMgr.Format(Text4UI.NEED_SPELL_LEVEL_OR, costSpell[0], costSpellLevel[0], costSpell[1], costSpellLevel[1]));
				break;
			case CostType.All:
				builder.AppendLine(TextMgr.GetText4UI(Text4UI.NEED_SPELL_ALL));
				break;
			}
			m_UpdataNeed.text = StringBuilderManager.Instance.FreeBuilder(builder);
			((Component)m_UpdataNeed).gameObject.SetActive(true);
		}
		else
		{
			((Component)m_UpdataNeed).gameObject.SetActive(false);
			if (spellStudy.maxLevel != 0)
			{
				if (spellLv < spellStudy.maxLevel)
				{
					empty = TextMgr.GetText4UI(Text4UI.NEXT_LEVEL);
					empty = StringBuilderManager.Concat(empty, "\n", SpellDetail.Instance.GetSkillDesc(spellProto, spellLv + 1));
					empty = empty.Replace("[F5F5F5]", "[B7B7B7]");
					m_NextDetail.text = empty.Replace("\\n", "\n");
					((Component)m_NextDetail).gameObject.SetActive(true);
				}
				else
				{
					((Component)m_NextDetail).gameObject.SetActive(false);
				}
			}
			else if (spellLv < spellStudy.studyLevel)
			{
				empty = TextMgr.GetText4UI(Text4UI.NEXT_LEVEL);
				empty = StringBuilderManager.Concat(empty, "\n", SpellDetail.Instance.GetSkillDesc(spellProto, spellLv + 1));
				empty = empty.Replace("[F5F5F5]", "[B7B7B7]");
				m_NextDetail.text = empty.Replace("\\n", "\n");
				((Component)m_NextDetail).gameObject.SetActive(true);
			}
			else
			{
				((Component)m_NextDetail).gameObject.SetActive(false);
			}
		}
		Tools.WaitOneFarmeDo(delegate
		{
			m_SpellSkillTable.Reposition();
			m_infoTable.Reposition();
			Tools.MarkObjAsChanged(((Component)m_infoTable).gameObject);
			Tools.MarkObjAsChanged(((Component)m_SpellSkillTable).gameObject);
		});
		m_Tips.SetActive(true);
		Tools.WaitOneFarmeDo(delegate
		{
			m_SpellSkillTable.Reposition();
			m_infoTable.Reposition();
			Tools.MarkObjAsChanged(((Component)m_infoTable).gameObject);
			Tools.MarkObjAsChanged(((Component)m_SpellSkillTable).gameObject);
		});
		void SetSkillText(int num)
		{
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Expected O, but got Unknown
			if (num == 1)
			{
				UILabel component = ((Component)m_skillBase.transform.GetChild(0)).GetComponent<UILabel>();
				UILabel component2 = ((Component)m_skillBase.transform.GetChild(1)).GetComponent<UILabel>();
				component.text = ColorTools.GetStringWithColor(ColorType.Spell_Yellow, skillName1);
				component2.text = SpellDetail.Instance.GetSubSkillDesc(spellProto, spellLv, 1u);
			}
			else
			{
				GameObject val = new GameObject();
				val = ((((Component)m_SpellSkillTable).transform.childCount <= num - 1) ? Object.Instantiate<GameObject>(m_skillBase, ((Component)m_SpellSkillTable).transform) : ((Component)((Component)m_SpellSkillTable).transform.GetChild(num - 1)).gameObject);
				UILabel component3 = ((Component)val.transform.GetChild(0)).GetComponent<UILabel>();
				UILabel component4 = ((Component)val.transform.GetChild(1)).GetComponent<UILabel>();
				component3.text = ColorTools.GetStringWithColor(ColorType.Spell_Yellow, skillName2);
				component4.text = SpellDetail.Instance.GetSubSkillDesc(spellProto, spellLv, 2u);
			}
		}
	}
}
