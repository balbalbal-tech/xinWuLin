using CodeShare;
using UnityEngine;

public class SkillForm : TableForm
{
	public GameObject m_Center;

	public GameObject m_jiBenPage;

	public GameObject m_jinJiePage;

	public GameObject m_miJiPage;

	public GameObject m_fuMiJiPage;

	public GameObject m_shengHuoPage;

	public GameObject m_Texture1;

	public UISprite m_jiBenBtn;

	public UISprite m_jinJieBtn;

	public UISprite m_miJiBtn;

	private JiBenPage s_jiBenPage;

	private JinJiePage s_jinJiePage;

	private MijiPage s_mijiPage;

	private SubMiJiPage s_subMijiPage;

	private ShengHuoPage s_shengHuoPage;

	private SkillFormOpenType m_skillFormOpenType;

	private Item m_itemInst;

	private bool isincludeEquip;

	public override FormType GetFormType()
	{
		return FormType.SKILL_FORM;
	}

	protected override void OnInitialize()
	{
		base.OnInitialize();
		UIItemTexture.CreateTexture(m_Texture1, 866, 69);
	}

	protected override void OnOpen()
	{
		IsCloseAndCantMove = true;
		base.OnOpen();
		InitForm();
		if (m_skillFormOpenType != SkillFormOpenType.None && m_itemInst != null)
		{
			OpenPage(m_skillFormOpenType);
		}
		else
		{
			((Component)m_jiBenBtn).GetComponent<UIToggle>().value = true;
			OnClick_jiBenBtn();
		}
		MPEventManager.Instance.AddNewEvent(MPETypes.ClickShowSkillRoulette);
	}

	public override void SetupArg(FormParamter p)
	{
		base.SetupArg(p);
		if (p.mArg0 != null)
		{
			m_skillFormOpenType = (SkillFormOpenType)p.mArg0;
		}
		if (p.mArg1 != null)
		{
			m_itemInst = (Item)p.mArg1;
		}
		if (p.mArg2 != null)
		{
			isincludeEquip = (bool)p.mArg2;
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		s_jinJiePage.Close();
		s_jiBenPage.Close();
		s_mijiPage.Close();
		s_subMijiPage.Close();
		s_shengHuoPage.Close();
		m_skillFormOpenType = SkillFormOpenType.None;
		m_itemInst = null;
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		if (!((Object)(object)base.gameObject == (Object)null) && base.gameObject.activeSelf)
		{
			base.OnMPEventHandler(args);
			if (args.Type == MPETypes.Tutorial_174)
			{
				((Component)m_jinJieBtn).GetComponent<UIToggle>().value = true;
				OnClick_jinJieBtn();
			}
		}
	}

	private void InitForm()
	{
		if (s_jiBenPage == null)
		{
			s_jiBenPage = MonoNode.New<JiBenPage>(m_jiBenPage);
			m_jiBenPage.SetActive(false);
		}
		if (s_jinJiePage == null)
		{
			s_jinJiePage = MonoNode.New<JinJiePage>(m_jinJiePage);
			m_jinJiePage.SetActive(false);
		}
		if (s_mijiPage == null)
		{
			s_mijiPage = MonoNode.New<MijiPage>(m_miJiPage);
			m_miJiPage.SetActive(false);
		}
		if (s_subMijiPage == null)
		{
			s_subMijiPage = MonoNode.New<SubMiJiPage>(m_fuMiJiPage);
			m_fuMiJiPage.SetActive(false);
		}
		if (s_shengHuoPage == null)
		{
			s_shengHuoPage = MonoNode.New<ShengHuoPage>(m_shengHuoPage);
			m_shengHuoPage.SetActive(false);
		}
	}

	private void OpenPage(GameObject page)
	{
		for (int i = 0; i < m_Center.transform.childCount; i++)
		{
			((Component)m_Center.transform.GetChild(i)).gameObject.SetActive(false);
		}
		page.SetActive(true);
	}

	private void OpenPage<T>(T page) where T : TableForm
	{
		FormBehaviour formBehaviour = default(FormBehaviour);
		for (int i = 0; i < m_Center.transform.childCount; i++)
		{
			if (((Component)m_Center.transform.GetChild(i)).TryGetComponent<FormBehaviour>(ref formBehaviour) && formBehaviour.Form is TableForm tableForm)
			{
				tableForm.Close();
			}
		}
		page.Open();
	}

	private void OpenPage(SkillFormOpenType openType)
	{
		if (openType == SkillFormOpenType.JinJiePage)
		{
			((Component)m_jinJieBtn).GetComponent<UIToggle>().value = true;
			s_jinJiePage.SetupArg(new FormParamter(m_itemInst, isincludeEquip));
			OpenPage(s_jinJiePage);
		}
	}

	public void OnClick_closeBtn()
	{
		SafeClose();
	}

	public void OnClick_jiBenBtn()
	{
		OpenPage(s_jiBenPage);
	}

	public void OnClick_jinJieBtn()
	{
		OpenPage(s_jinJiePage);
	}

	public void OnClick_miJiBtn()
	{
		OpenPage(s_mijiPage);
	}

	public void OnClick_fuMiJiBtn()
	{
		OpenPage(s_subMijiPage);
	}

	public void OnClick_shengHuoBtn()
	{
		OpenPage(s_shengHuoPage);
	}

	public void OnClick_closeContainer()
	{
		SafeClose();
	}
}
