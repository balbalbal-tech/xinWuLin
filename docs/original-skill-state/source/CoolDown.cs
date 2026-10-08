using UnityEngine;

public class CoolDown
{
	public uint m_nType;

	public uint m_nSubType;

	public uint m_nKey;

	public int m_nTime;

	public uint m_nId;

	public int m_nDeltaTime;

	public int m_nStartTime;

	public int m_nEndTime;

	public int m_nRemainTime;

	public CoolDown(uint nType, uint nSubType, uint nKey, uint nTime, uint nRemainTime, uint nId)
	{
		m_nType = nType;
		m_nSubType = nSubType;
		m_nKey = nKey;
		m_nTime = (int)nTime;
		m_nId = nId;
		m_nDeltaTime = 0;
		m_nRemainTime = (int)nRemainTime;
		m_nStartTime = (int)(Time.time * 1000f);
		if (m_nTime > m_nRemainTime)
		{
			m_nStartTime -= m_nTime - m_nRemainTime;
		}
		m_nEndTime = m_nStartTime + m_nTime;
	}

	public uint GetRemainTime()
	{
		if (m_nTime > m_nDeltaTime)
		{
			return (uint)(m_nTime - m_nDeltaTime);
		}
		return 0u;
	}

	public bool IsNeedNotifyObserver()
	{
		if (m_nType != 2)
		{
			return m_nSubType == 0;
		}
		return false;
	}

	public void Update()
	{
		if (GetRemainTime() == 0)
		{
			return;
		}
		int num = (int)(Time.time * 1000f);
		if (m_nEndTime >= m_nStartTime)
		{
			if (num >= m_nEndTime)
			{
				m_nDeltaTime = m_nTime;
			}
			else
			{
				m_nDeltaTime = num - m_nStartTime;
			}
		}
		else if (num < m_nStartTime && num >= m_nEndTime)
		{
			m_nDeltaTime = m_nTime;
		}
		else if (num > m_nStartTime)
		{
			m_nDeltaTime = num - m_nStartTime;
		}
		else if (m_nEndTime >= num)
		{
			m_nDeltaTime = 65535 - m_nStartTime + (m_nEndTime - num);
		}
		else
		{
			m_nDeltaTime = m_nTime;
		}
	}
}
