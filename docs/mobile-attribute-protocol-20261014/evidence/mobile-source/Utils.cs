using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public class Utils : Utils0
{
	public static void Swap<T>(ref T lhs, ref T rhs)
	{
		T val = lhs;
		lhs = rhs;
		rhs = val;
	}

	public static bool IsInRange<T>(T v, T minVal, T maxVal) where T : IComparable<T>
	{
		if (v.CompareTo(minVal) >= 0)
		{
			return v.CompareTo(maxVal) <= 0;
		}
		return false;
	}

	public static void BIT_SET(ref ulong value, int pos)
	{
		value |= (ulong)(1L << pos);
	}

	public static void BIT_SET(ref ulong value, int pos, params int[] positions)
	{
		value |= (ulong)(1L << pos);
		foreach (int num in positions)
		{
			value |= (ulong)(1L << num);
		}
	}

	public static void BIT_CLR(ref ulong value, int pos)
	{
		value &= (ulong)(~(1L << pos));
	}

	public static bool BIT_ISSET(ulong value, int pos)
	{
		return (value & (ulong)(1L << pos)) != 0;
	}

	public static bool BIT_ISSET(ulong value, int pos, params int[] positions)
	{
		bool flag = (value & (ulong)(1L << pos)) != 0;
		foreach (int num in positions)
		{
			flag = flag && (value & (ulong)(1L << num)) != 0;
		}
		return flag;
	}

	public static float LerpValue(float fract, float minFract, float maxFract, float minVal, float maxVal)
	{
		if (maxFract == minFract)
		{
			return minVal;
		}
		return minVal + (maxVal - minVal) * (fract - minFract) / (maxFract - minFract);
	}

	public static void ResizeList<T>(ref List<T> list, int size)
	{
		if (list != null)
		{
			if (list.Count > size)
			{
				list.RemoveRange(size, list.Count - size);
			}
			else if (list.Count < size)
			{
				list.AddRange(Enumerable.Repeat(default(T), size - list.Count));
			}
		}
		else
		{
			list = new List<T>(Enumerable.Repeat(default(T), size));
		}
	}

	public static T PopList<T>(List<T> list)
	{
		T result = list[list.Count - 1];
		list.RemoveAt(list.Count - 1);
		return result;
	}

	public static void AssignList<T>(ref List<T> list, T[] array)
	{
		ResizeList(ref list, array.Length);
		int i = 0;
		for (int num = array.Length; i < num; i++)
		{
			list[i] = array[i];
		}
	}

	public static void FillList<T>(List<T> list, T value = default(T))
	{
		int i = 0;
		for (int count = list.Count; i < count; i++)
		{
			list[i] = value;
		}
	}

	public static void EnsureListIndex<T>(ref List<T> list, int i)
	{
		if (list == null || list.Count < i + 1)
		{
			ResizeList(ref list, i + 1);
		}
	}

	public static bool ListTryAt<T>(List<T> list, int i, out T value)
	{
		if (list != null)
		{
			int count = list.Count;
			if (i >= 0)
			{
				if (count > i)
				{
					value = list[i];
					return true;
				}
			}
			else if (count >= -i)
			{
				value = list[count + i];
				return true;
			}
		}
		value = default(T);
		return false;
	}

	public static T ListAt<T>(List<T> list, int i)
	{
		if (!ListTryAt(list, i, out var value))
		{
			return default(T);
		}
		return value;
	}

	public static T ListLast<T>(List<T> list)
	{
		if (!ListTryAt(list, -1, out var value))
		{
			return default(T);
		}
		return value;
	}

	public static int ListCount<T>(List<T> list)
	{
		return list?.Count ?? 0;
	}

	public static void FillArray<T>(T[] list, T value = default(T))
	{
		int i = 0;
		for (int num = list.Length; i < num; i++)
		{
			list[i] = value;
		}
	}

	public static void ReserveDictionary<K, V>(ref Dictionary<K, V> dict, int cap)
	{
		if (dict == null)
		{
			dict = new Dictionary<K, V>(cap);
		}
		else
		{
			dict.Clear();
		}
	}

	public static int lower_bound<TKey, TValue>(SortedList<TKey, TValue> list, TKey key) where TKey : IComparable<TKey>
	{
		IList<TKey> keys = list.Keys;
		int num = 0;
		int num2 = keys.Count;
		while (num < num2)
		{
			int num3 = (num + num2) / 2;
			int num4 = keys[num3].CompareTo(key);
			if (num4 == 0)
			{
				return num3;
			}
			if (num4 < 0)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		return num2;
	}

	public static int upper_bound<TKey, TValue>(SortedList<TKey, TValue> list, TKey key) where TKey : IComparable<TKey>
	{
		IList<TKey> keys = list.Keys;
		int num = 0;
		int num2 = keys.Count;
		while (num < num2)
		{
			int num3 = (num + num2) / 2;
			int num4 = keys[num3].CompareTo(key);
			if (num4 == 0)
			{
				return num3 + 1;
			}
			if (num4 < 0)
			{
				num = num3 + 1;
			}
			else
			{
				num2 = num3;
			}
		}
		return num2;
	}

	public static uint ReadFromBuffer7BitEncodedInt(NetBuffer buffer)
	{
		uint num = 0u;
		int num2 = 0;
		byte value;
		do
		{
			buffer.Read(out value);
			num += (uint)((value & 0x7F) << num2++ * 7);
		}
		while (value > 127);
		return num;
	}

	public static void WriteToBuffer7BitEncodedInt(uint value, NetBuffer buffer)
	{
		while (true)
		{
			int num = ((value > 127) ? 128 : 0);
			buffer.Write((byte)((uint)num | value));
			if (num > 0)
			{
				value >>= 7;
				continue;
			}
			break;
		}
	}

	public static T MemberwiseClone<T>(T obj) where T : new()
	{
		T val = new T();
		FieldInfo[] fields = typeof(T).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			fieldInfo.SetValue(val, fieldInfo.GetValue(obj));
		}
		return val;
	}

	public static void ShuffleList<T>(List<T> list)
	{
		if (list == null || list.Count <= 1)
		{
			return;
		}
		Random random = new Random();
		int i = 0;
		for (int count = list.Count; i < count - 1; i++)
		{
			int num = random.Next(i, count);
			if (i != num)
			{
				T value = list[i];
				list[i] = list[num];
				list[num] = value;
			}
		}
	}

	public static void StableSort<T>(List<T> list, Comparison<T> comparison)
	{
		if (list == null || list.Count <= 1)
		{
			return;
		}
		int i = 1;
		for (int count = list.Count; i < count; i++)
		{
			bool flag = false;
			int j = 0;
			for (int num = count - i; j < num; j++)
			{
				if (comparison(list[j], list[j + 1]) > 0)
				{
					int index = j + 1;
					int index2 = j;
					T val = list[j];
					T val2 = list[j + 1];
					T val3 = (list[index] = val);
					val3 = (list[index2] = val2);
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
		}
	}

	public static int SkipStringCount(string str, char delimiter, int count)
	{
		int num = -1;
		while (count > 0)
		{
			if ((num = str.IndexOf(delimiter, num + 1)) == -1)
			{
				return num;
			}
			count--;
		}
		return num + 1;
	}

	public static string ReadMsgArgs(NetBuffer pck, string msg)
	{
		pck.Read(out ushort value);
		if (value != 0)
		{
			NetBuffer args = new NetBuffer(pck.GetBuffer(), pck.GetPosition(), pck.GetPosition() + value);
			msg = FormatArgs.NetPacket_Format(msg, args);
			pck.AdjustReadPosition(value);
		}
		return msg;
	}
}
