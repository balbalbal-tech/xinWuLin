using System.Collections.Generic;
using System.Text;

public static class BinaryHelper
{
	public interface ISerializable
	{
		void LoadFromBuffer(NetBuffer buffer);

		void SaveToBuffer(NetBuffer buffer);
	}

	public static void ReadFromBuffer<T>(out T entity, NetBuffer buffer)
	{
		GenericBinaryHelper.Specializer<T>.CallFrom(out entity, buffer);
	}

	public static void WriteToBuffer<T>(T entity, NetBuffer buffer)
	{
		GenericBinaryHelper.Specializer<T>.CallTo(entity, buffer);
	}

	public static void ReadFromBuffer(out char entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out bool entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out float entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out double entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out sbyte entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out byte entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out short entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out ushort entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out int entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out uint entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out long entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out ulong entity, NetBuffer buffer)
	{
		buffer.Read(out entity);
	}

	public static void ReadFromBuffer(out string entity, NetBuffer buffer)
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = Encoding.UTF8.GetString(buffer.GetBuffer(), buffer.Skip((int)num), (int)num);
		}
		else
		{
			entity = null;
		}
	}

	public static void ReadFromBuffer(out byte[] entity, NetBuffer buffer)
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new byte[num];
			buffer.Take(entity, 0, (int)num);
		}
		else
		{
			entity = null;
		}
	}

	public static void WriteToBuffer(char entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(bool entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(float entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(double entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(sbyte entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(byte entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(short entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(ushort entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(int entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(uint entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(long entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(ulong entity, NetBuffer buffer)
	{
		buffer.Write(entity);
	}

	public static void WriteToBuffer(string entity, NetBuffer buffer)
	{
		WriteToBuffer((entity != null && entity.Length != 0) ? Encoding.UTF8.GetBytes(entity) : null, buffer);
	}

	public static void WriteToBuffer(byte[] entity, NetBuffer buffer)
	{
		int num = ((entity != null) ? entity.Length : 0);
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num != 0)
		{
			buffer.Append(entity, 0, num);
		}
	}

	public static void ArrayReadFromBuffer<T>(T[] entity, NetBuffer buffer)
	{
		int num = entity.Length;
		for (int i = 0; i < num; i++)
		{
			ReadFromBuffer(out entity[i], buffer);
		}
	}

	public static void ArrayWriteToBuffer<T>(T[] entity, NetBuffer buffer)
	{
		for (int i = 0; i < entity.Length; i++)
		{
			WriteToBuffer(entity[i], buffer);
		}
	}

	public static void BlockArrayReadFromBuffer<T>(T[] entity, NetBuffer buffer) where T : ISerializable, new()
	{
		int num = entity.Length;
		for (int i = 0; i < num; i++)
		{
			LoadFromBuffer<T>(out entity[i], buffer);
		}
	}

	public static void BlockArrayWriteToBuffer<T>(T[] entity, NetBuffer buffer) where T : ISerializable, new()
	{
		for (int i = 0; i < entity.Length; i++)
		{
			SaveToBuffer(entity[i], buffer);
		}
	}

	public static void SequenceReadFromBuffer<T>(out List<T> entity, NetBuffer buffer)
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new List<T>((int)num);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				ReadFromBuffer(out T entity2, buffer);
				entity.Add(entity2);
			}
		}
		else
		{
			entity = null;
		}
	}

	public static void SequenceWriteToBuffer<T>(List<T> entity, NetBuffer buffer)
	{
		int num = entity?.Count ?? 0;
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num == 0)
		{
			return;
		}
		foreach (T item in entity)
		{
			WriteToBuffer(item, buffer);
		}
	}

	public static void Sequence2dReadFromBuffer<T>(out List<List<T>> entity, NetBuffer buffer)
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new List<List<T>>((int)num);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				SequenceReadFromBuffer(out List<T> entity2, buffer);
				entity.Add(entity2);
			}
		}
		else
		{
			entity = null;
		}
	}

	public static void Sequence2dWriteToBuffer<T>(List<List<T>> entity, NetBuffer buffer)
	{
		int num = entity?.Count ?? 0;
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num == 0)
		{
			return;
		}
		foreach (List<T> item in entity)
		{
			SequenceWriteToBuffer(item, buffer);
		}
	}

	public static void BlockSequenceReadFromBuffer<T>(out List<T> entity, NetBuffer buffer) where T : ISerializable, new()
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

	public static void BlockSequenceWriteToBuffer<T>(List<T> entity, NetBuffer buffer) where T : ISerializable, new()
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

	public static void AssociativeReadFromBuffer<K, V>(out Dictionary<K, V> entity, NetBuffer buffer)
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new Dictionary<K, V>((int)num);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				ReadFromBuffer(out K entity2, buffer);
				ReadFromBuffer(out V entity3, buffer);
				entity[entity2] = entity3;
			}
		}
		else
		{
			entity = null;
		}
	}

	public static void AssociativeWriteToBuffer<K, V>(Dictionary<K, V> entity, NetBuffer buffer)
	{
		int num = entity?.Count ?? 0;
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<K, V> item in entity)
		{
			WriteToBuffer(item.Key, buffer);
			WriteToBuffer(item.Value, buffer);
		}
	}

	public static void BlockAssociativeReadFromBuffer<K, V>(out Dictionary<K, V> entity, NetBuffer buffer) where V : ISerializable, new()
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new Dictionary<K, V>((int)num);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				ReadFromBuffer(out K entity2, buffer);
				LoadFromBuffer<V>(out var entity3, buffer);
				entity[entity2] = entity3;
			}
		}
		else
		{
			entity = null;
		}
	}

	public static void BlockAssociativeWriteToBuffer<K, V>(Dictionary<K, V> entity, NetBuffer buffer) where V : ISerializable, new()
	{
		int num = entity?.Count ?? 0;
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num == 0)
		{
			return;
		}
		foreach (KeyValuePair<K, V> item in entity)
		{
			WriteToBuffer(item.Key, buffer);
			SaveToBuffer(item.Value, buffer);
		}
	}

	public static void UniqueReadFromBuffer<T>(out HashSet<T> entity, NetBuffer buffer)
	{
		uint num = Utils.ReadFromBuffer7BitEncodedInt(buffer);
		if (num != 0)
		{
			entity = new HashSet<T>();
			for (uint num2 = 0u; num2 < num; num2++)
			{
				ReadFromBuffer(out T entity2, buffer);
				entity.Add(entity2);
			}
		}
		else
		{
			entity = null;
		}
	}

	public static void UniqueWriteToBuffer<T>(HashSet<T> entity, NetBuffer buffer)
	{
		int num = entity?.Count ?? 0;
		Utils.WriteToBuffer7BitEncodedInt((uint)num, buffer);
		if (num == 0)
		{
			return;
		}
		foreach (T item in entity)
		{
			WriteToBuffer(item, buffer);
		}
	}

	public static void LoadFromBuffer<T>(out T entity, NetBuffer buffer) where T : ISerializable, new()
	{
		entity = new T();
		entity.LoadFromBuffer(buffer);
	}

	public static void SaveToBuffer<T>(T entity, NetBuffer buffer) where T : ISerializable, new()
	{
		entity = ((entity != null) ? entity : new T());
		entity.SaveToBuffer(buffer);
	}
}
