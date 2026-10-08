using System;
using System.Collections.Generic;
using CodeShare;
using UnityEngine;

public class ShengHuoPage : TableForm
{
	public GameObject m_caijiDashi;

	public CodeShare.UIItemSlot caijiDashisolt;

	public GameObject m_shengchanDashi;

	public CodeShare.UIItemSlot shengchanDashisolt;

	public UIItemGrid m_fuSkillGrid;

	public UIButton m_lastBtn;

	public UIButton m_nextBtn;

	public GameObject m_ShengHuoFuskillPage;

	private ShengHuoFuskillPage ShengHuoFuskillPage;

	private int m_pageCurValue = 1;

	private int m_pageMaxValue;

	private int m_pageMinValue = 1;

	public List<ShengHuoFuSkillSlotdata> m_Fuskilldatalist;

	protected override void OnInitialize()
	{
		base.OnInitialize();
		if (ShengHuoFuskillPage == null)
		{
			ShengHuoFuskillPage = MonoNode.New<ShengHuoFuskillPage>(m_ShengHuoFuskillPage);
			m_ShengHuoFuskillPage.SetActive(false);
		}
		if (shengchanDashisolt == null)
		{
			shengchanDashisolt = New<CodeShare.UIItemSlot>(typeof(ShengHuoFuSkillSlot), m_shengchanDashi);
		}
		if (caijiDashisolt == null)
		{
			caijiDashisolt = New<CodeShare.UIItemSlot>(typeof(ShengHuoFuSkillSlot), m_caijiDashi);
		}
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		if (!((Object)(object)base.gameObject == (Object)null) && base.gameObject.activeSelf)
		{
			base.OnMPEventHandler(args);
			MPETypes type = args.Type;
			if (type == MPETypes.LifeSkillRefreshLean)
			{
				RestInfo();
			}
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		ShengHuoFuskillPage?.Close();
		RestInfo();
	}

	private void RestInfo()
	{
		LifeSkillDataGroup.Instace.QueryLifeSkillInfoByType(30u, delegate
		{
			m_fuSkillGrid._OnSelect = OnSelectedFuSkillSlot;
			myTestdatalist();
			RestFuSkillGridPageData();
			SetDashiInfo();
		});
	}

	protected override void OnReset()
	{
		base.OnReset();
	}

	public void SetDashiInfo()
	{
		ShengHuoFuSkillSlotdata data = LifeSkillDataGroup.Instace.GetDashiInfo(ShenghuoSkillType.CAIJI);
		if (data != null)
		{
			data.cb = delegate
			{
				ShengHuoFuskillPage.SetupArg(new FormParamter(data));
				ShengHuoFuskillPage?.Close();
				ShengHuoFuskillPage.Open();
			};
			caijiDashisolt.SetItemData(data);
			caijiDashisolt.Dirty(isImmediate: true);
			caijiDashisolt.gameObject.SetActive(true);
		}
		else
		{
			caijiDashisolt.gameObject.SetActive(false);
		}
		ShengHuoFuSkillSlotdata data2 = LifeSkillDataGroup.Instace.GetDashiInfo(ShenghuoSkillType.SHENGCAN);
		if (data2 != null)
		{
			data2.cb = delegate
			{
				ShengHuoFuskillPage.SetupArg(new FormParamter(data2));
				ShengHuoFuskillPage?.Close();
				ShengHuoFuskillPage.Open();
			};
			shengchanDashisolt.SetItemData(data2);
			shengchanDashisolt.Dirty(isImmediate: true);
			shengchanDashisolt.gameObject.SetActive(true);
		}
		else
		{
			shengchanDashisolt.gameObject.SetActive(false);
		}
	}

	private void myTestdatalist()
	{
		m_Fuskilldatalist = new List<ShengHuoFuSkillSlotdata>();
		m_Fuskilldatalist.Clear();
		foreach (LifeSkillIcon value2 in DBMgr.Instance.tblLifeSkillIcon.GetHashTable().Values)
		{
			uint iD = value2.ID;
			if (LifeSkillDataGroup.Instace.dic_LifeSkillInfo.TryGetValue(iD, out var value) && value.skilllevel != 4)
			{
				ShengHuoFuSkillSlotdata item = new ShengHuoFuSkillSlotdata(value.skillid, value.skillexp, (LifeSkillLevel)value.skilllevel, (ShenghuoSkillType)value2.type, value2.Icon);
				m_Fuskilldatalist.Add(item);
			}
		}
		double num = ((m_Fuskilldatalist.Count != 0) ? Math.Ceiling((double)m_Fuskilldatalist.Count / 3.0) : 1.0);
		if (num == 0.0)
		{
			num = 1.0;
		}
		m_pageMaxValue = (int)num;
	}

	private void RestFuSkillGridPageData()
	{
		if (m_Fuskilldatalist != null)
		{
			int num = (m_pageCurValue - 1) * 3;
			int num2 = num + 3;
			if (num2 >= m_Fuskilldatalist.Count)
			{
				num2 = m_Fuskilldatalist.Count;
			}
			List<UIItemData> initDataProvider = m_fuSkillGrid.InitDataProvider;
			for (int i = num; i < num2; i++)
			{
				ShengHuoFuSkillSlotdata item = m_Fuskilldatalist[i];
				initDataProvider.Add(item);
			}
			m_fuSkillGrid.DataProvider = initDataProvider;
		}
	}

	private void OnSelectedFuSkillSlot(CodeShare.UIItemSlot slot)
	{
		if (slot != null)
		{
			ShengHuoFuSkillSlotdata itemData = slot.GetItemData<ShengHuoFuSkillSlotdata>();
			if (itemData != null)
			{
				ShengHuoFuskillPage.SetupArg(new FormParamter(itemData));
				ShengHuoFuskillPage?.Close();
				ShengHuoFuskillPage.Open();
			}
		}
	}

	public void OnClick_lastBtn()
	{
		if (m_pageCurValue > m_pageMinValue)
		{
			m_pageCurValue--;
			RestFuSkillGridPageData();
		}
	}

	public void OnClick_nextBtn()
	{
		if (m_pageCurValue < m_pageMaxValue)
		{
			m_pageCurValue++;
			RestFuSkillGridPageData();
		}
	}
}
