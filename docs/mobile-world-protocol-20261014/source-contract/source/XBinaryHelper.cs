using System.Collections.Generic;

public static class XBinaryHelper
{
	public static void BlockArrayReadFromBuffer<T>(T[] entity, NetBuffer buffer) where T : BinaryHelper.ISerializable, new()
	{
		int num = entity.Length;
		for (int i = 0; i < num; i++)
		{
			LoadFromBuffer<T>(out entity[i], buffer);
		}
	}

	public static void BlockArrayWriteToBuffer<T>(T[] entity, NetBuffer buffer) where T : BinaryHelper.ISerializable, new()
	{
		for (int i = 0; i < entity.Length; i++)
		{
			SaveToBuffer(entity[i], buffer);
		}
	}

	public static void BlockSequenceReadFromBuffer<T>(out List<T> entity, NetBuffer buffer) where T : BinaryHelper.ISerializable, new()
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new List<T>((int)num);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				LoadFromBuffer<T>(out var entity2, buffer);
				entity.Add(entity2);
			}
		}
		else
		{
			entity = null;
		}
	}

	public static void BlockSequenceWriteToBuffer<T>(List<T> entity, NetBuffer buffer) where T : BinaryHelper.ISerializable, new()
	{
		int num = entity?.Count ?? 0;
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num == 0)
		{
			return;
		}
		foreach (T item in entity)
		{
			SaveToBuffer(item, buffer);
		}
	}

	public static void BlockAssociativeReadFromBuffer<K, V>(out Dictionary<K, V> entity, NetBuffer buffer) where V : BinaryHelper.ISerializable, new()
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new Dictionary<K, V>((int)num);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				BinaryHelper.ReadFromBuffer(out K entity2, buffer);
				LoadFromBuffer<V>(out var entity3, buffer);
				entity[entity2] = entity3;
			}
		}
		else
		{
			entity = null;
		}
	}

	public static void BlockAssociativeWriteToBuffer<K, V>(Dictionary<K, V> entity, NetBuffer buffer) where V : BinaryHelper.ISerializable, new()
	{
		int num = entity?.Count ?? 0;
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<K, V> item in entity)
		{
			BinaryHelper.WriteToBuffer(item.Key, buffer);
			SaveToBuffer(item.Value, buffer);
		}
	}

	public static void LoadFromBuffer<T>(out T entity, NetBuffer buffer) where T : BinaryHelper.ISerializable, new()
	{
		entity = new T();
		entity.LoadFromBuffer(buffer);
	}

	public static void SaveToBuffer<T>(T entity, NetBuffer buffer) where T : BinaryHelper.ISerializable, new()
	{
		entity = ((entity != null) ? entity : new T());
		entity.SaveToBuffer(buffer);
	}
}
