using System;
using System.Collections.Generic;

public class NpcPanelCache : ComponentBase
{
	public struct Button
	{
		public string name;

		public int order;
	}

	private static NpcPanelCache m_instance;

	private List<Button> m_btnList;

	private string m_msg;

	private string m_name;

	public static NpcPanelCache Instance => m_instance ?? (m_instance = MapState.Instance.GetComponent<NpcPanelCache>());

	public List<Button> btnList => m_btnList;

	public string msg => m_msg;

	public string name => m_name;

	public void AddButton(string name, int order)
	{
		if (m_btnList == null)
		{
			m_btnList = new List<Button>();
		}
		m_btnList.Add(new Button
		{
			name = name,
			order = order
		});
	}

	public void SetMsg(string msg)
	{
		m_msg = msg;
	}

	public void SetName(string name)
	{
		m_name = name;
	}

	public void Clear()
	{
		if (m_btnList != null)
		{
			m_btnList.Clear();
		}
		m_msg = null;
		m_name = null;
	}

	public override bool Reset()
	{
		Clear();
		return true;
	}

	public static void Reply(int i, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(240);
		netPacket.Write(i);
		GameSession.Instance.AsyncRPCInvoke(netPacket, (Action<NetBuffer, bool>)delegate
		{
			cb?.Invoke();
		}, 5f);
	}

	public static void Reply(int i, string udata, Action cb = null)
	{
		NetPacket netPacket = NetPacket.New(240);
		netPacket.Write(i);
		netPacket.Write(udata);
		GameSession.Instance.AsyncRPCInvoke(netPacket, (Action<NetBuffer, bool>)delegate
		{
			cb?.Invoke();
		}, 5f);
	}
}
