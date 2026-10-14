using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectProperty
{
	public delegate void OnAttrDataChanged(uint type);

	private ObjectValue32[] m_values32;

	private ushort m_valuesCount32;

	private BitMask m_bitMask32;

	private ObjectValue64[] m_values64;

	private ushort m_valuesCount64;

	private BitMask m_bitMask64;

	private ObjectDef.OBJECT_TYPE m_objType;

	public OnAttrDataChanged onAttrDataChanged;

	public static uint OBJECT_VALUE64_START = 1000u;

	private List<OnAttrDataChanged> m_toRemoveHandlers = new List<OnAttrDataChanged>();

	public ObjectProperty(ObjectDef.OBJECT_TYPE objType)
	{
		InitBuffer(objType);
	}

	public void InitBuffer(ObjectDef.OBJECT_TYPE objType)
	{
		switch (objType)
		{
		case ObjectDef.OBJECT_TYPE.TYPE_STATICOBJECT:
			m_valuesCount32 = 4;
			m_valuesCount64 = 3;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_EFFECTOBJECT:
			m_valuesCount32 = 4;
			m_valuesCount64 = 3;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_AURAOBJECT:
			m_valuesCount32 = 4;
			m_valuesCount64 = 3;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_PET:
			m_valuesCount32 = 23;
			m_valuesCount64 = 24;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_SWORD:
			m_valuesCount32 = 23;
			m_valuesCount64 = 21;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_MARTEN:
			m_valuesCount32 = 23;
			m_valuesCount64 = 21;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_SUMMON:
			m_valuesCount32 = 24;
			m_valuesCount64 = 24;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_CREATURE:
			m_valuesCount32 = 25;
			m_valuesCount64 = 24;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_PLAYER:
		case ObjectDef.OBJECT_TYPE.TYPE_HERO:
			m_valuesCount32 = 38;
			m_valuesCount64 = 80;
			break;
		case ObjectDef.OBJECT_TYPE.TYPE_AUTOPLAYER:
			m_valuesCount32 = 39;
			m_valuesCount64 = 81;
			break;
		}
		m_values32 = new ObjectValue32[m_valuesCount32];
		m_bitMask32 = new BitMask(m_valuesCount32);
		for (int i = 0; i < m_valuesCount32; i++)
		{
			m_values32[i] = default(ObjectValue32);
		}
		m_values64 = new ObjectValue64[m_valuesCount64];
		m_bitMask64 = new BitMask(m_valuesCount64);
		for (int j = 0; j < m_valuesCount64; j++)
		{
			m_values64[j] = default(ObjectValue64);
		}
		SetObjectType(objType);
	}

	public void BoardCastAttrDataChanged(uint type)
	{
		if (onAttrDataChanged != null)
		{
			try
			{
				onAttrDataChanged(type);
			}
			catch (Exception ex)
			{
				Debug.Log((object)ex.ToString());
			}
		}
	}

	public void RemoveAllAttrEventHandlerOfObj(object obj)
	{
		if (onAttrDataChanged == null)
		{
			return;
		}
		m_toRemoveHandlers.Clear();
		Delegate[] invocationList = onAttrDataChanged.GetInvocationList();
		for (int i = 0; i < invocationList.Length; i++)
		{
			if (obj == invocationList[i].Target)
			{
				m_toRemoveHandlers.Add((OnAttrDataChanged)invocationList[i]);
			}
		}
		for (int j = 0; j < m_toRemoveHandlers.Count; j++)
		{
			onAttrDataChanged = (OnAttrDataChanged)Delegate.Remove(onAttrDataChanged, m_toRemoveHandlers[j]);
		}
		m_toRemoveHandlers.Clear();
	}

	public void AddAttrEventHandlerOfObj(object obj, OnAttrDataChanged handler)
	{
		if (onAttrDataChanged != null)
		{
			Delegate[] invocationList = onAttrDataChanged.GetInvocationList();
			if (invocationList == null || invocationList.Length == 0)
			{
				return;
			}
			for (int i = 0; i < invocationList.Length; i++)
			{
				if (obj == invocationList[i].Target)
				{
					return;
				}
			}
			onAttrDataChanged = (OnAttrDataChanged)Delegate.Combine(onAttrDataChanged, handler);
		}
		else
		{
			onAttrDataChanged = (OnAttrDataChanged)Delegate.Combine(onAttrDataChanged, handler);
		}
	}

	public virtual void ReadFromCreatePacket(NetPacket recvPacket)
	{
		for (short num = 0; num < m_valuesCount32; num++)
		{
			recvPacket.Read(out m_values32[num]._s32);
		}
		for (short num2 = 0; num2 < m_valuesCount64; num2++)
		{
			recvPacket.Read(out m_values64[num2]._s64);
		}
	}

	public void LoadUpdateValue32FromPacket(NetPacket recvPack)
	{
		m_bitMask32.Load(recvPack);
		for (int num = m_bitMask32.FindFirst(); num != -1; num = m_bitMask32.FindNext(num))
		{
			recvPack.Read(out m_values32[num]._s32);
			BoardCastAttrDataChanged((uint)num);
		}
	}

	public void LoadUpdateValue64FromPacket(NetPacket recvPack)
	{
		m_bitMask64.Load(recvPack);
		for (int num = m_bitMask64.FindFirst(); num != -1; num = m_bitMask64.FindNext(num))
		{
			recvPack.Read(out m_values64[num]._s64);
			BoardCastAttrDataChanged(OBJECT_VALUE64_START + (uint)num);
		}
	}

	public void LoadUpdateOneValue32FromPacket(NetPacket recvPack)
	{
		recvPack.Read(out ushort value);
		recvPack.Read(out m_values32[value]._s32);
	}

	public void LoadUpdateOneValue64FromPacket(NetPacket recvPack)
	{
		recvPack.Read(out ushort value);
		recvPack.Read(out m_values64[value]._s64);
	}

	public void SetS32Value(uint index, int value)
	{
		m_values32[index]._s32 = value;
	}

	public void SetF32Value(uint index, float value)
	{
		m_values32[index]._f32 = value;
	}

	public int GetS32Value(uint index)
	{
		return m_values32[index]._s32;
	}

	public float GetF32Value(uint index)
	{
		return m_values32[index]._f32;
	}

	public void SetS64Value(uint index, long value)
	{
		m_values64[index]._s64 = value;
	}

	public void SetF64Value(uint index, double value)
	{
		m_values64[index]._f64 = value;
	}

	public long GetS64Value(uint index)
	{
		return m_values64[index]._s64;
	}

	public double GetF64Value(uint index)
	{
		return m_values64[index]._f64;
	}

	public bool HasFlag(uint index, uint flag)
	{
		return (GetS32Value(index) & flag) == flag;
	}

	public bool HasOneOfFlag(uint index, uint flag)
	{
		return (GetS32Value(index) & flag) != 0;
	}

	public void SetFlag(uint index, int newFlag)
	{
		int s32Value = GetS32Value(index);
		if ((s32Value & newFlag) != newFlag)
		{
			s32Value |= newFlag;
			SetS32Value(index, s32Value);
		}
	}

	public void RemoveFlag(uint index, int oldFlag)
	{
		int s32Value = GetS32Value(index);
		if ((s32Value & oldFlag) != 0)
		{
			s32Value &= ~oldFlag;
			SetS32Value(index, s32Value);
		}
	}

	public void SetObjectType(ObjectDef.OBJECT_TYPE objType)
	{
		m_objType = objType;
	}

	public ObjectDef.OBJECT_TYPE GetObjectType()
	{
		return m_objType;
	}

	public bool IsType(ObjectDef.OBJECT_TYPE type)
	{
		return ObjectDef.IS_TYPE(m_objType, type);
	}

	public bool IsKindOf(ObjectDef.OBJECT_TYPE type)
	{
		return ObjectDef.IS_KIND_OF(m_objType, type);
	}
}
