using System.Collections.Generic;

public class jx_NpcFuncMgr
{
	private static jx_NpcFuncMgr m_instance;

	public Dictionary<uint, List<npc_function>> m_NpcFuncDir = new Dictionary<uint, List<npc_function>>();

	public Dictionary<uint, Dictionary<uint, List<ItemTransmit>>> m_LimitlessTransDir = new Dictionary<uint, Dictionary<uint, List<ItemTransmit>>>();

	public Dictionary<CharFuncType, List<npc_function>> m_FuncNpcDir = new Dictionary<CharFuncType, List<npc_function>>();

	public static jx_NpcFuncMgr Instance
	{
		get
		{
			if (m_instance == null)
			{
				m_instance = new jx_NpcFuncMgr();
			}
			return m_instance;
		}
	}

	private jx_NpcFuncMgr()
	{
		IList<npc_function> list = DBMgr.Instance.tblNpcFunction.GetSortTable()?.Values;
		if (list == null)
		{
			return;
		}
		foreach (npc_function item in list)
		{
			if (item.protoIDs == null)
			{
				continue;
			}
			foreach (uint protoID in item.protoIDs)
			{
				if (m_NpcFuncDir.TryGetValue(protoID, out var value))
				{
					value.Add(item);
					continue;
				}
				List<npc_function> value2 = new List<npc_function> { item };
				m_NpcFuncDir.Add(protoID, value2);
			}
			if (m_FuncNpcDir.TryGetValue((CharFuncType)item.funcType, out var value3))
			{
				value3.Add(item);
				continue;
			}
			List<npc_function> value4 = new List<npc_function> { item };
			m_FuncNpcDir.Add((CharFuncType)item.funcType, value4);
		}
		foreach (ItemTransmit item2 in DBMgr.Instance.tblItemTransmit.GetSortTable()?.Values)
		{
			if (!m_LimitlessTransDir.ContainsKey(item2.transmitGroup))
			{
				Dictionary<uint, List<ItemTransmit>> dictionary = new Dictionary<uint, List<ItemTransmit>>();
				List<ItemTransmit> value5 = new List<ItemTransmit> { item2 };
				dictionary.Add(item2.transmitFolder, value5);
				m_LimitlessTransDir.Add(item2.transmitGroup, dictionary);
				continue;
			}
			Dictionary<uint, List<ItemTransmit>> dictionary2 = m_LimitlessTransDir[item2.transmitGroup];
			if (dictionary2.TryGetValue(item2.transmitFolder, out var value6))
			{
				value6.Add(item2);
				continue;
			}
			List<ItemTransmit> value7 = new List<ItemTransmit> { item2 };
			dictionary2.Add(item2.transmitFolder, value7);
		}
	}

	public bool HasNpcFuncByNpcProtoID(uint id)
	{
		return m_NpcFuncDir.ContainsKey(id);
	}

	public List<npc_function> GetNpcFuncByNpcProtoID(uint id)
	{
		List<npc_function> result = new List<npc_function>();
		if (m_NpcFuncDir == null || m_NpcFuncDir.Count == 0)
		{
			return result;
		}
		if (m_NpcFuncDir.TryGetValue(id, out var value))
		{
			if (value.Count == 1)
			{
				return value;
			}
			value.Sort(SortByCFG);
			return value;
		}
		return result;
	}

	private int SortByCFG(npc_function x, npc_function y)
	{
		if (x.buttonSort < y.buttonSort)
		{
			return -1;
		}
		if (x.buttonSort > y.buttonSort)
		{
			return 1;
		}
		return 0;
	}

	public List<ItemTransmit> GetTransmitListByNpcFuncData(npc_function func)
	{
		List<ItemTransmit> list = new List<ItemTransmit>();
		if (m_LimitlessTransDir.TryGetValue(func.funcParam1, out var value))
		{
			foreach (List<ItemTransmit> value2 in value.Values)
			{
				foreach (ItemTransmit item in value2)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}
}
