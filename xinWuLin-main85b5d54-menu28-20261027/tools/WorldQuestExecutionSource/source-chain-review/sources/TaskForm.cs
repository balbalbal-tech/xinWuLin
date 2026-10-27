using System;
using System.Collections.Generic;
using System.Text;
using CodeShare;
using UnityEngine;

public class TaskForm : TableForm
{
	private uint taskId;

	private Creature pCreature;

	private QuestLog m_pCurQuest;

	public UILabel m_taskName;

	public UILabel m_taskTarget;

	public UILabel m_taskDes;

	public UILabel m_taskexp;

	public GameObject m_taskInBtn;

	public GameObject m_FinishBtn;

	public UIItemGrid m_awardGrid;

	private QuestPrototype m_pQuestProto;

	private inst_quest_prop m_questProp;

	private Action<QuestWhenType, Action> m_questBtnResp;

	public override FormType GetFormType()
	{
		return FormType.NPC_TASK_MAIN_FORM;
	}

	public override void SetupArg(FormParamter p)
	{
		base.SetupArg(p);
		taskId = (uint)p.mArg0;
		pCreature = (Creature)p.mArg1;
		m_pQuestProto = (QuestPrototype)p.mArg2;
		m_questProp = (inst_quest_prop)p.mArg3;
		m_questBtnResp = (Action<QuestWhenType, Action>)p.mArg4;
	}

	public new void Initialize(FormBehaviour inst)
	{
		base.Initialize(inst);
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		InitData();
		if (MainWindow.Instance.IsOpen)
		{
			MainWindow.Instance.OnClick_taskBtn();
		}
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		base.OnMPEventHandler(args);
		if (args.Type == MPETypes.QUEST_UPDATE)
		{
			if ((uint)args.UID == taskId)
			{
				InitData();
			}
		}
		else if (args.Type == MPETypes.Tutorial_3)
		{
			OnClick_taskInBtn();
		}
	}

	private void InitData()
	{
		Transform parent = ((Component)m_taskDes).transform.parent;
		Transform parent2 = ((Component)m_taskexp).transform.parent.parent;
		QuestStorage questStorage = Hero.Instance.GetQuestStorage();
		m_pCurQuest = questStorage.GetQuestLog(taskId);
		if (m_pCurQuest == null)
		{
			if (m_pQuestProto == null)
			{
				m_pCurQuest = questStorage.CreateAndGetFakeQuestLog(taskId);
			}
			else
			{
				m_pCurQuest = questStorage.FakeSpecialQuestLog(m_pQuestProto, m_questProp);
			}
		}
		SetTextAndPosition(parent, parent2);
		SetBtnActive();
		GetRewardCheques();
		GetRewardItems();
		m_awardGrid._OnSelect = ShowRewardItemInfo;
	}

	private void SetTextAndPosition(Transform descParent, Transform prizesTf)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		m_taskName.text = m_pCurQuest.QuestName;
		m_taskTarget.text = StringBuilderManager.Concat("  " + m_pCurQuest.QuestTraceBar, "\n", m_pCurQuest.GetQuestConditionsStatusWithColor(isMark: false));
		m_taskDes.text = m_pCurQuest.QuestDesc;
		if (!string.IsNullOrEmpty(m_taskTarget.text))
		{
			descParent.localPosition = Vector2.op_Implicit(new Vector2(descParent.localPosition.x, ((Component)m_taskTarget).transform.parent.localPosition.y - (float)m_taskTarget.height - 60f));
		}
		Tools.WaitOneFarmeDo(delegate
		{
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			if (!string.IsNullOrEmpty(m_taskDes.text))
			{
				prizesTf.localPosition = Vector2.op_Implicit(new Vector2(prizesTf.localPosition.x, ((Component)m_taskDes.parent).transform.localPosition.y - (float)m_taskDes.height - 50f));
			}
			else
			{
				prizesTf.localPosition = Vector2.op_Implicit(new Vector2(prizesTf.localPosition.x, ((Component)((Component)m_taskDes).transform).transform.localPosition.y - 50f));
			}
		});
	}

	private void SetBtnActive()
	{
		if (m_pCurQuest.IsFake)
		{
			m_taskInBtn.SetActive(true);
			m_FinishBtn.SetActive(false);
		}
		else if (m_pCurQuest.IsFinished())
		{
			m_taskInBtn.SetActive(false);
			m_FinishBtn.SetActive(true);
		}
		else
		{
			m_taskInBtn.SetActive(false);
			m_FinishBtn.SetActive(false);
		}
	}

	private void GetRewardCheques()
	{
		StringBuilder builder = StringBuilderManager.Instance.GetBuilder();
		List<QuestChequeReward> questRewardCheques = m_pCurQuest.GetQuestProto().questRewardCheques;
		int i = 0;
		for (int num = Utils.ListCount(questRewardCheques); i < num; i++)
		{
			switch ((ChequeType)questRewardCheques[i].chequeType)
			{
			case ChequeType.Exp:
				builder.Append(TextMgr.GetText4UI(Text4UI.REWARD_CHEQUES_EXP));
				break;
			case ChequeType.Gold:
				builder.Append(TextMgr.GetText4UI(Text4UI.REWARD_CHEQUES_Gold));
				break;
			case ChequeType.BindGold:
				builder.Append(TextMgr.GetText4UI(Text4UI.REWARD_CHEQUES_BindGold));
				break;
			case ChequeType.Prestige:
			case ChequeType.ShuMiYuan:
			case ChequeType.LiuShanMen:
			case ChequeType.BiaoJuLianMeng:
			case ChequeType.ShangHuiLianMeng:
			case ChequeType.WuLinMeng:
			case ChequeType.ZheChongShe:
			case ChequeType.DaMingFu:
			case ChequeType.ZiLuoShan:
			case ChequeType.WuXiangZong:
			case ChequeType.HuiNingFu:
			case ChequeType.QiLinZhai:
			case ChequeType.JianMeng:
			case ChequeType.BingBu:
			case ChequeType.DaLiSi:
			case ChequeType.ShenXianFu:
			case ChequeType.GuYiHui:
			case ChequeType.HouShu:
			case ChequeType.ZhanZhongYuan:
				builder.Append(TextMgr.GetText4UI(Text4UI.REWARD_CHEQUES_Prestige));
				break;
			}
			builder.Append(questRewardCheques[i].chequeValue.ToString());
			builder.Append(" ");
		}
		m_taskexp.text = StringBuilderManager.Instance.FreeBuilder(builder);
	}

	private void GetRewardItems()
	{
		List<UIItemData> list = new List<UIItemData>();
		List<QuestItemReward> questRewardItems = m_pCurQuest.GetQuestProto().questRewardItems;
		int i = 0;
		for (int num = Utils.ListCount(questRewardItems); i < num; i++)
		{
			TaskItemData taskItemData = new TaskItemData();
			taskItemData.itemId = questRewardItems[i].itemTypeID;
			taskItemData.itemCount = questRewardItems[i].itemCount;
			list.Add(taskItemData);
		}
		m_awardGrid.DataProvider = list;
	}

	private void ShowRewardItemInfo(CodeShare.UIItemSlot selected)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (selected is TaskAwardItemSlot taskAwardItemSlot)
		{
			Item.FakeFromItemTypeID(taskAwardItemSlot.data.itemId, 1u, out var pItem);
			UIMainLayer.Instance.PushItemTips(pItem, OpenType.InfoOnly);
		}
	}

	private void OnClick_backBtn()
	{
		CloseTaskForm();
	}

	private void OnClick_taskInBtn()
	{
		if (m_questBtnResp != null)
		{
			m_questBtnResp(QuestWhenType.Accept, delegate
			{
				CloseTaskForm();
				AppGame.Instance.RefreshTaskState();
			});
		}
		else
		{
			SendAcceptTask();
		}
	}

	private void OnClick_FinishBtn()
	{
		if (m_questBtnResp != null)
		{
			m_questBtnResp(QuestWhenType.Submit, delegate
			{
				CloseTaskForm();
				AppGame.Instance.RefreshTaskState();
				NpcMainWindow.RunFunc(pCreature);
			});
			return;
		}
		uint questTypeID = m_pCurQuest.GetQuestTypeID();
		GameSession.Instance.SendSubmitQuest(pCreature.Guid, questTypeID, delegate
		{
			CloseTaskForm();
			AppGame.Instance.RefreshTaskState();
			if (!NpcMainWindow.RunNpcQuest(pCreature))
			{
				NpcMainWindow.RunFunc(pCreature);
			}
			TutorialMgr.Instance.TaskTrigger(questTypeID, isFinish: true);
		});
	}

	public void OnClick_closeBtn()
	{
		CloseTaskForm();
	}

	private void SendAcceptTask()
	{
		uint questTypeID = m_pCurQuest.GetQuestTypeID();
		GameSession.Instance.SendAcceptQuest(pCreature.Guid, questTypeID, delegate
		{
			if (m_pCurQuest.GetQuestProto().questPublisher.objID == pCreature.GetQuestConditionId((QuestObjType)m_pCurQuest.GetQuestProto().questPublisher.objType))
			{
				DialogueForm.StartQuestDialogue(pCreature, m_pCurQuest.GetQuestProto().questAfterDialogues[0], null);
			}
			AppGame.Instance.RefreshTaskState();
			TutorialMgr.Instance.TaskTrigger(questTypeID, isFinish: false);
		});
		CloseTaskForm();
	}

	private void CloseTaskForm()
	{
		MainWindow.Instance.OnClick_taskBtn();
		SafeClose();
	}
}
