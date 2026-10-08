using System;
using System.Collections.Generic;
using CodeShare;
using UnityEngine;

public class NpcMainWindow : TableForm
{
	public UILabel m_connectLbl;

	public UIItemGrid m_selectGrid;

	private string m_name;

	private string m_msg;

	private List<UIItemData> m_choices;

	public static int instSN { get; private set; }

	public override FormType GetFormType()
	{
		return FormType.NPC_MAIN_INTERTACTION;
	}

	protected override void Awake()
	{
		base.Awake();
		m_selectGrid._OnSelect = OnSelectChoice;
	}

	public override void SetupArg(FormParamter p)
	{
		base.SetupArg(p);
		if (p.mArg0 != null)
		{
			m_name = (string)p.mArg0;
		}
		m_msg = (string)p.mArg1;
		m_choices = UIItemData.Cast((List<NpcFunctionChoice>)p.mArg2);
		FixArg();
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		base.OnMPEventHandler(args);
		if (args.Type == MPETypes.Tutorial_1)
		{
			m_selectGrid.SelectItemSlot(0);
		}
	}

	public void FixArg()
	{
		if (!string.IsNullOrEmpty(m_name))
		{
			m_name = ColorTools.GetStringWithColor(ColorType.Text_Green, m_name);
		}
		if (string.IsNullOrEmpty(m_msg))
		{
			m_msg = TextMgr.GetText4UI(Text4UI.NPC_DEFAULT_DIALOGUE);
		}
		if (!string.IsNullOrEmpty(m_msg))
		{
			m_msg = ColorTools.GetStringWithColor(ColorType.Text_LightGreen, m_msg);
		}
		if (!string.IsNullOrEmpty(m_name))
		{
			m_msg = TextMgr.Format(Text4UI.TextSay_format, m_name, m_msg);
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		instSN++;
		TutorialMgr.Instance.Trigger(Text4UI.Tutorial_1);
	}

	protected override void OnReset()
	{
		base.OnReset();
		m_connectLbl.text = m_msg.Replace("\\n", "\n");
		m_selectGrid.DataProvider = m_choices;
		CodeShare.UIItemSlot uIItemSlot = m_selectGrid.GetUIItemSlot(0);
		if (uIItemSlot != null)
		{
			((Collider)uIItemSlot.gameObject.GetComponent<BoxCollider>()).enabled = TutorialMgr.Instance.IsTutorialEd();
		}
		Tools.DelayToInvokeDo(delegate
		{
			m_selectGrid.ResetScrollViewPosition();
		}, 0.1f);
	}

	protected override void OnClose()
	{
		base.OnClose();
		m_name = null;
	}

	private void OnSelectChoice(CodeShare.UIItemSlot slot)
	{
		if (slot == null)
		{
			return;
		}
		NpcFunctionChoice itemData = slot.GetItemData<NpcFunctionChoice>();
		if (itemData.btnResp != null)
		{
			itemData.btnResp();
			Tools.WaitOneFarmeDo(delegate
			{
				m_selectGrid.ResetScrollViewPosition();
			});
		}
	}

	public static void KeepInUse()
	{
		instSN++;
	}

	private static Action CloseUnusedCb(int instSN0)
	{
		return delegate
		{
			if (instSN0 == instSN)
			{
				UIMainLayer.Instance.CloseForm(FormType.NPC_MAIN_INTERTACTION);
			}
		};
	}

	public static void RunFunc(Creature pCreature)
	{
		NetPacket netPacket = NetPacket.New(241);
		netPacket.Write(pCreature.Guid);
		GameSession.Instance.AsyncRPCInvoke(netPacket, (Action<NetBuffer, bool>)delegate
		{
			List<NpcFunctionChoice> list = null;
			List<NpcPanelCache.Button> btnList = NpcPanelCache.Instance.btnList;
			if (btnList != null)
			{
				Action cb = CloseUnusedCb(instSN + 1);
				int i = 0;
				for (int count = btnList.Count; i < count; i++)
				{
					if (list == null)
					{
						list = new List<NpcFunctionChoice>();
					}
					int sltIdx = i;
					list.Add(new NpcFunctionChoice
					{
						btnName = btnList[i].name,
						btnOrder = btnList[i].order,
						btnResp = delegate
						{
							NpcPanelCache.Reply(sltIdx, cb);
						}
					});
				}
			}
			Utils.StableSort(list, (NpcFunctionChoice choice1, NpcFunctionChoice choice2) => choice1.btnOrder - choice2.btnOrder);
			string text = NpcPanelCache.Instance.msg;
			if (string.IsNullOrEmpty(text))
			{
				text = TextMgr.GetText(pCreature.GetEntry(), DESIGN_TEXT_TYPE.NPC_GOSSIP_MSG);
			}
			string text2 = NpcPanelCache.Instance.name;
			if (string.IsNullOrEmpty(text2))
			{
				text2 = pCreature.Name;
				NpcPanelCache.Instance.SetName(text2);
			}
			if (Utils.ListCount(list) > 0)
			{
				foreach (QuestLog item in Hero.Instance.GetQuestStorage().GetAllQuestLog())
				{
					if ((item.GetQuestProp().questTypeID == 1322 || item.GetQuestProp().questTypeID == 1321 || item.GetQuestProp().questTypeID == 1338) && !item.IsFinished())
					{
						return;
					}
				}
				UIMainLayer.Instance.PushForm("NpcMainWindow", new FormParamter(text2, text, list), isRepeat: false, iScheckCanclose: false);
			}
		}, 5f);
	}

	public static bool RunNpcQuest(Creature pCreature)
	{
		List<NpcFunctionChoice> choices = null;
		NpcFunctionTools.GetNpcQuestChoices(pCreature, ref choices);
		if (choices != null && choices.Count > 0)
		{
			choices.Add(new NpcFunctionChoice
			{
				btnName = TextMgr.GetText4UI(Text4UI.NPC_DEFAULT_OPTION),
				btnResp = delegate
				{
					UIMainLayer.Instance.PopForm();
				}
			});
			string arg = pCreature.Name;
			UIMainLayer.Instance.PushForm("NpcMainWindow", new FormParamter(arg, null, choices), isRepeat: false, iScheckCanclose: false);
			return true;
		}
		return false;
	}

	public static FormParamter ShowPanel2FormParamter(List<string> strs)
	{
		string arg = strs[0];
		List<NpcFunctionChoice> list = new List<NpcFunctionChoice>();
		Action cb = CloseUnusedCb(instSN + 1);
		int i = 1;
		for (int count = strs.Count; i < count; i++)
		{
			int sltIdx = i - 1;
			list.Add(new NpcFunctionChoice
			{
				btnName = strs[i],
				btnResp = delegate
				{
					NpcPanelCache.Reply(sltIdx, cb);
				}
			});
		}
		return new FormParamter(null, arg, list);
	}

	public static FormParamter NpcPanelCache2FormParamter()
	{
		List<NpcPanelCache.Button> btnList = NpcPanelCache.Instance.btnList;
		if (btnList != null && btnList.Count > 0)
		{
			List<NpcFunctionChoice> list = new List<NpcFunctionChoice>();
			Action cb = CloseUnusedCb(instSN + 1);
			int i = 0;
			for (int count = btnList.Count; i < count; i++)
			{
				int sltIdx = i;
				list.Add(new NpcFunctionChoice
				{
					btnName = btnList[i].name,
					btnOrder = btnList[i].order,
					btnResp = delegate
					{
						NpcPanelCache.Reply(sltIdx, cb);
					}
				});
			}
			string arg = NpcPanelCache.Instance.name;
			string msg = NpcPanelCache.Instance.msg;
			return new FormParamter(arg, msg, list);
		}
		return null;
	}

	public void OnClick_closeBtn()
	{
		SafeClose();
	}

	public void OnClick_bgBtn()
	{
		if (m_choices == null || m_choices.Count <= 0)
		{
			SafeClose();
		}
	}
}
