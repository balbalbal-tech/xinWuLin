using System;
using UnityEngine;

public class AppTime
{
	private int m_lastFrameCount;

	private float m_lastFameTime;

	private float m_deltaTime;

	private long OffsetServerTime;

	private int OffsetServerTZ;

	private TimeSpan OffsetServerTS;

	public static AppTime Instance { get; } = new AppTime();

	public float deltaTime
	{
		get
		{
			if (m_lastFrameCount != Time.frameCount)
			{
				m_lastFrameCount = Time.frameCount;
				float realtimeSinceStartup = MonotonicTime.realtimeSinceStartup;
				m_deltaTime = realtimeSinceStartup - m_lastFameTime;
				m_lastFameTime = realtimeSinceStartup;
			}
			return m_deltaTime;
		}
	}

	public float surplusTime => MonotonicTime.realtimeSinceStartup - m_lastFameTime;

	public int lastframeCount => m_lastFrameCount;

	public float lastFrameTime => m_lastFameTime;

	public float deltaTimeView => m_deltaTime;

	public long StartServerTime { get; private set; }

	public long StartServerDayTime { get; private set; }

	public long RealServerTime
	{
		get
		{
			return (DateTimeOffset.Now.ToUnixTimeMilliseconds() + OffsetServerTime) / 1000;
		}
		set
		{
			OffsetServerTime = value - DateTimeOffset.Now.ToUnixTimeMilliseconds();
		}
	}

	public long RealServerDayTime => CalcServerDayTime(RealServerTime);

	public DateTimeOffset RealServerDateTime => DateTimeOffset.Now.ToOffset(OffsetServerTS).AddMilliseconds(OffsetServerTime);

	public long CalcServerDayTime(long st)
	{
		return st - (st - OffsetServerTZ) % 86400;
	}

	public void SetOffsetServerTZ(int tz)
	{
		OffsetServerTZ = tz;
		OffsetServerTS = new TimeSpan((long)(-tz) * 10000000L);
	}

	public void SetStartServerTime(long startServerTime)
	{
		StartServerTime = startServerTime;
		StartServerDayTime = CalcServerDayTime(startServerTime);
	}

	public int GetStartServerDays()
	{
		return (int)((RealServerTime - StartServerDayTime) / 86400) + 1;
	}
}
