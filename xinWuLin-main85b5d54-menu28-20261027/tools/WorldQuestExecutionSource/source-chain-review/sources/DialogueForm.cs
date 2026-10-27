using System;
using System.Collections.Generic;
using CodeShare;
using UnityEngine;

public class DialogueForm : TableForm
{
	public UILabel m_connectLbl;

	public GameObject m_clicksBtn;

	private Action m_cbFinished;

	private List<string> m_msgStrs;

	private int m_chatIndex;

	private bool m_isReplyReq;

	private Queue<Action> m_cbFinishedStandbys;

	private Queue<List<string>> m_msgStrsStandbys;

	private Queue<bool> m_isReplyReqStandbys;

	private static bool m_isReplyReqStatus;

	public override FormType GetFormType()
	{
		return FormType.NPC_DIALOGUES_FORM;
	}

	public override void SetupArg(FormParamter p)
	{
		base.SetupArg(p);
		m_msgStrs = (List<string>)p.mArg0;
		m_cbFinished = (Action)p.mArg1;
		m_isReplyReq = (bool)p.mArg2;
		m_chatIndex = -1;
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		AppGame.SetActiveSafe(m_clicksBtn, TutorialMgr.Instance.IsTutorialEd());
		ShowNextDialogue();
	}

	protected override void OnMPEventHandler(MPEventArgs args)
	{
		base.OnMPEventHandler(args);
		if (args.Type == MPETypes.Tutorial_2)
		{
			ShowNextDialogue();
		}
	}

	private void ShowNextDialogue()
	{
		m_chatIndex++;
		AudioController.Play("fan_shu");
		if (m_chatIndex < m_msgStrs.Count)
		{
			m_connectLbl.text = ColorTools.GetStringWithColor(ColorType.UnitIcon_PlayerGreen, m_msgStrs[m_chatIndex].Replace("\\n", "\n"));
			return;
		}
		if (m_msgStrsStandbys != null && m_msgStrsStandbys.Count > 0)
		{
			m_msgStrs = m_msgStrsStandbys.Dequeue();
			m_cbFinished = m_cbFinishedStandbys.Dequeue();
			m_isReplyReq = m_isReplyReqStandbys.Dequeue();
			m_chatIndex = -1;
			ShowNextDialogue();
		}
		else
		{
			SafeClose();
		}
		m_cbFinished?.Invoke();
	}

	public void OnClick_closeBtn()
	{
		if (m_isReplyReq)
		{
			m_cbFinished?.Invoke();
		}
		SafeClose();
	}

	public void OnClick_clicksBtn()
	{
		ShowNextDialogue();
	}

	public void SetupArg4Standby(List<string> msgStrs, Action cb, bool isReplyReq)
	{
		if (m_cbFinishedStandbys == null)
		{
			m_cbFinishedStandbys = new Queue<Action>();
		}
		if (m_msgStrsStandbys == null)
		{
			m_msgStrsStandbys = new Queue<List<string>>();
		}
		if (m_isReplyReqStandbys == null)
		{
			m_isReplyReqStandbys = new Queue<bool>();
		}
		m_msgStrsStandbys.Enqueue(msgStrs);
		m_cbFinishedStandbys.Enqueue(cb);
		m_isReplyReqStandbys.Enqueue(isReplyReq);
	}

	public static void StartQuestDialogue(Creature pNPC, uint dialogueId, Action cb)
	{
		StartDialogue(GetDialogueMsgStrs(dialogueId, pNPC.GetEntry()), cb);
	}

	public static void StartDialogue(uint npcId, uint dialogueId, Action cb = null)
	{
		StartDialogue(GetDialogueMsgStrs(dialogueId, npcId), cb);
	}

	public static void StartDialogue(string msgStr, Action cb = null)
	{
		StartDialogue(new List<string> { msgStr }, cb);
	}

	public static void StartDialogue(List<string> msgStrs, Action cb = null, bool isReplyReq = false)
	{
		if (!UIMainLayer.Instance.IsTopmostFormByType(FormType.NPC_DIALOGUES_FORM))
		{
			UIMainLayer.Instance.PushForm("DialogueForm", new FormParamter(msgStrs, cb, isReplyReq));
		}
		else
		{
			((DialogueForm)UIMainLayer.Instance.PeekTopmostForm()).SetupArg4Standby(msgStrs, cb, isReplyReq);
		}
	}

	public static List<string> GetDialogueMsgStrs(uint dialogueId, uint npcId)
	{
		List<string> list = new List<string>();
		string text = ((npcId != 0) ? TextMgr.GetCharName(npcId) : "Unknown");
		SortedList<ulong, QuestDialogue> sortTable = DBMgr.Instance.tblQuestDialogue.GetSortTable();
		int i = Utils.lower_bound(sortTable, dialogueId);
		for (int count = sortTable.Count; i < count; i++)
		{
			QuestDialogue questDialogue = sortTable.Values[i];
			if (questDialogue.groupId != dialogueId)
			{
				break;
			}
			string dialogue = TextMgr.GetDialogue(questDialogue.dialogueId);
			dialogue = dialogue.Replace("PlayerName", Hero.Instance.Name);
			dialogue = dialogue.Replace("NpcName", (questDialogue.who != 0) ? TextMgr.GetCharName(questDialogue.who) : text);
			list.Add(dialogue);
		}
		return list;
	}

	public static void FormatDialogueMsgStrs(List<string> msgStrs)
	{
		if (msgStrs != null)
		{
			string newValue = NpcPanelCache.Instance.name;
			int i = 0;
			for (int count = msgStrs.Count; i < count; i++)
			{
				msgStrs[i] = msgStrs[i].Replace("PlayerName", Hero.Instance.Name);
				msgStrs[i] = msgStrs[i].Replace("NpcName", newValue);
			}
		}
	}

	public static void SetReplyReqStatus()
	{
		m_isReplyReqStatus = true;
	}

	public static bool TestAndResetReplyReqStatus()
	{
		if (m_isReplyReqStatus)
		{
			m_isReplyReqStatus = false;
			return true;
		}
		return false;
	}
}
