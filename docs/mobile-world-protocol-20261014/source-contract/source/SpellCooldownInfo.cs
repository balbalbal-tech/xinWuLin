using System;
using UnityEngine;

public struct SpellCooldownInfo
{
	public ulong RecoveryTime;

	public uint StorageMax;

	public long StartTime;

	public float MoreCount;

	public int CDTime;

	public int CDPctTime;

	public float ExtraMax;

	public float ExtraRecover;

	public void Load(NetPacket pck)
	{
		pck.Read(out RecoveryTime);
		pck.Read(out StorageMax);
		pck.Read(out long value);
		pck.Read(out MoreCount);
		pck.Read(out CDTime);
		pck.Read(out CDPctTime);
		pck.Read(out ExtraMax);
		pck.Read(out ExtraRecover);
		StartTime = ((value < 0) ? int.MinValue : ((long)(Time.realtimeSinceStartup * 1000f) - value));
	}

	public void Flush()
	{
		float cooldownStorageMax = GetCooldownStorageMax();
		long cooldownRecoveryTime = GetCooldownRecoveryTime();
		if (cooldownRecoveryTime == 0L)
		{
			MoreCount = cooldownStorageMax;
			StartTime = -2147483648L;
			return;
		}
		if (StartTime != int.MinValue)
		{
			long num = ((long)(Time.realtimeSinceStartup * 1000f) - StartTime) / cooldownRecoveryTime;
			if (num > 0)
			{
				float num2 = ExtraRecover + 1f;
				if (num2 > 0f)
				{
					MoreCount += num2 * (float)num;
				}
				StartTime += cooldownRecoveryTime * num;
			}
		}
		if (MoreCount >= cooldownStorageMax)
		{
			MoreCount = cooldownStorageMax;
			StartTime = -2147483648L;
		}
		else if (StartTime == int.MinValue)
		{
			StartTime = (long)(Time.realtimeSinceStartup * 1000f);
		}
	}

	public float GetCooldownStorageMax()
	{
		return Math.Max((float)Math.Max(StorageMax, 1u) + ExtraMax, 1f);
	}

	public long GetCooldownRecoveryTime()
	{
		long s64Value = Hero.Instance.GetS64Value(14u);
		s64Value += CDPctTime;
		long s64Value2 = Hero.Instance.GetS64Value(13u);
		s64Value2 += CDTime;
		return Math.Max((long)RecoveryTime * (100 + s64Value) / 100 + s64Value2, 0L);
	}

	public bool CanCast()
	{
		return GetRemainder() == 0;
	}

	public ulong GetRemainder()
	{
		if (MoreCount >= 1f)
		{
			return 0uL;
		}
		long cooldownRecoveryTime = GetCooldownRecoveryTime();
		long num = StartTime + cooldownRecoveryTime - (long)(Time.realtimeSinceStartup * 1000f);
		if (num <= 0)
		{
			return 0uL;
		}
		return (ulong)num;
	}
}
