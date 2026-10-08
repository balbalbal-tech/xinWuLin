using System;
using System.Collections.Generic;

public class CoolDownMgr : MonoSimpleAdapter
{
	public delegate void t_handler_ptr(CoolDown pCoolDown);

	public static t_handler_ptr[] m_handlerType;

	public static t_handler_ptr[] m_handlerSubTypeSpell;

	public static t_handler_ptr[] m_handlerSubTypeCategory;

	private Dictionary<uint, CoolDown> m_mapSpell;

	private Dictionary<uint, CoolDown> m_mapItem;

	private CoolDown m_pGlobalCoolDown;

	private Dictionary<uint, CoolDown> m_mapSpellCategory;

	private Dictionary<uint, CoolDown> m_mapItemCategory;

	private Dictionary<uint, CoolDown> m_mapFinished;

	private Dictionary<uint, SpellCooldownInfo>[] m_cooldownMap;

	private List<uint> m_TmpKeys = new List<uint>();

	public static CoolDownMgr Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
	}

	public CoolDownMgr()
	{
		m_handlerType = new t_handler_ptr[3];
		m_handlerSubTypeSpell = new t_handler_ptr[2];
		m_handlerSubTypeCategory = new t_handler_ptr[2];
		m_mapSpell = new Dictionary<uint, CoolDown>();
		m_mapItem = new Dictionary<uint, CoolDown>();
		m_mapSpellCategory = new Dictionary<uint, CoolDown>();
		m_mapItemCategory = new Dictionary<uint, CoolDown>();
		m_mapFinished = new Dictionary<uint, CoolDown>();
		m_cooldownMap = new Dictionary<uint, SpellCooldownInfo>[3];
		for (int i = 0; i < 3; i++)
		{
			m_cooldownMap[i] = new Dictionary<uint, SpellCooldownInfo>();
		}
		ref t_handler_ptr reference = ref m_handlerType[0];
		reference = (t_handler_ptr)Delegate.Combine(reference, new t_handler_ptr(Handler_AddSpell));
		ref t_handler_ptr reference2 = ref m_handlerType[1];
		reference2 = (t_handler_ptr)Delegate.Combine(reference2, new t_handler_ptr(Handler_AddCategory));
		ref t_handler_ptr reference3 = ref m_handlerType[2];
		reference3 = (t_handler_ptr)Delegate.Combine(reference3, new t_handler_ptr(Handler_AddGlobal));
		ref t_handler_ptr reference4 = ref m_handlerSubTypeSpell[0];
		reference4 = (t_handler_ptr)Delegate.Combine(reference4, new t_handler_ptr(Handler_AddSpell_Spell));
		ref t_handler_ptr reference5 = ref m_handlerSubTypeSpell[1];
		reference5 = (t_handler_ptr)Delegate.Combine(reference5, new t_handler_ptr(Handler_AddSpell_Item));
		ref t_handler_ptr reference6 = ref m_handlerSubTypeCategory[0];
		reference6 = (t_handler_ptr)Delegate.Combine(reference6, new t_handler_ptr(Handler_AddCategory_Spell));
		ref t_handler_ptr reference7 = ref m_handlerSubTypeCategory[1];
		reference7 = (t_handler_ptr)Delegate.Combine(reference7, new t_handler_ptr(Handler_AddCategory_Item));
	}

	public void AddCoolDownEx(uint nType, uint nSubType, uint nKey, uint nTime, uint nRemainTime, uint nId)
	{
		if (nType >= 0 && nType < 3 && nSubType >= 0 && nSubType < 2)
		{
			CoolDown coolDown = new CoolDown(nType, nSubType, nKey, nTime, nRemainTime, nId);
			if (coolDown != null)
			{
				m_handlerType[nType](coolDown);
			}
		}
	}

	public void AddCoolDown(uint Type, uint Key, SpellCooldownInfo spellCooldownInfo)
	{
		m_cooldownMap[Type][Key] = spellCooldownInfo;
	}

	public void RemoveCoolDown(uint Type, uint Key)
	{
		m_cooldownMap[Type].Remove(Key);
	}

	public bool GetCoolDown(uint Type, uint Key, out SpellCooldownInfo pCoolDown)
	{
		if (!m_cooldownMap[Type].TryGetValue(Key, out pCoolDown))
		{
			return false;
		}
		pCoolDown.Flush();
		if (pCoolDown.GetRemainder() == 0 && pCoolDown.MoreCount == 0f)
		{
			m_cooldownMap[Type].Remove(Key);
			return false;
		}
		return true;
	}

	public void RemoveSpellCoolDown(uint nId)
	{
		if (m_mapSpell.ContainsKey(nId))
		{
			m_mapSpell[nId].m_nDeltaTime = m_mapSpell[nId].m_nTime;
		}
	}

	public bool GetCoolDownSpell(uint spellID, out SpellCooldownInfo pCoolDown)
	{
		return GetCoolDown(0u, spellID, out pCoolDown);
	}

	public void AddCoolDownFast(uint spellID, ushort count)
	{
	}

	public void ClearAllCoolDown()
	{
		m_pGlobalCoolDown = null;
		CLEAR_COOL_DOWN_MAP(m_mapSpell);
		CLEAR_COOL_DOWN_MAP(m_mapItem);
		CLEAR_COOL_DOWN_MAP(m_mapSpellCategory);
		CLEAR_COOL_DOWN_MAP(m_mapItemCategory);
		CLEAR_COOL_DOWN_MAP(m_mapFinished);
	}

	private void DoCoolDownFinish()
	{
		if (m_mapFinished.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, CoolDown> item in m_mapFinished)
		{
			item.Value.IsNeedNotifyObserver();
		}
		m_mapFinished.Clear();
	}

	private void Handler_AddGlobal(CoolDown pCoolDown)
	{
		if (m_pGlobalCoolDown == null || (m_pGlobalCoolDown != null && m_pGlobalCoolDown.GetRemainTime() < pCoolDown.m_nTime))
		{
			m_pGlobalCoolDown = pCoolDown;
		}
	}

	private void Handler_AddSpell(CoolDown pCoolDown)
	{
		m_handlerSubTypeSpell[pCoolDown.m_nSubType](pCoolDown);
	}

	private void Handler_AddCategory(CoolDown pCoolDown)
	{
		m_handlerSubTypeCategory[pCoolDown.m_nSubType](pCoolDown);
	}

	private void Handler_AddSpell_Spell(CoolDown pCoolDown)
	{
		ADD_COOL_DOWN_TO_MAP(m_mapSpell, pCoolDown, pCoolDown.m_nId);
	}

	private void Handler_AddSpell_Item(CoolDown pCoolDown)
	{
		ADD_COOL_DOWN_TO_MAP(m_mapItem, pCoolDown, pCoolDown.m_nId);
	}

	private void Handler_AddCategory_Spell(CoolDown pCoolDown)
	{
		ADD_COOL_DOWN_TO_MAP(m_mapSpellCategory, pCoolDown, pCoolDown.m_nKey);
	}

	public void Handler_AddCategory_Item(CoolDown pCoolDown)
	{
		ADD_COOL_DOWN_TO_MAP(m_mapItemCategory, pCoolDown, pCoolDown.m_nKey);
	}

	private void ADD_COOL_DOWN_TO_MAP(Dictionary<uint, CoolDown> theMap, CoolDown pCoolDown, uint nKey)
	{
		theMap[nKey] = pCoolDown;
	}

	private void CLEAR_COOL_DOWN_MAP(Dictionary<uint, CoolDown> theMap)
	{
		theMap.Clear();
	}

	private void UPDATE_COOL_DOWN_MAP(Dictionary<uint, CoolDown> theMap, uint dt, Dictionary<uint, CoolDown> mapFinished)
	{
		if (theMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<uint, CoolDown> item in theMap)
		{
			item.Value.Update();
			if (item.Value.GetRemainTime() == 0)
			{
				mapFinished[item.Key] = item.Value;
				m_TmpKeys.Add(item.Key);
			}
		}
		if (m_TmpKeys.Count > 0)
		{
			List<uint>.Enumerator enumerator2 = m_TmpKeys.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				theMap.Remove(enumerator2.Current);
			}
			enumerator2.Dispose();
			m_TmpKeys.Clear();
		}
	}
}
