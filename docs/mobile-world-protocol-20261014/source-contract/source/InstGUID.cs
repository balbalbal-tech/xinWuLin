using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit)]
public struct InstGUID
{
	[FieldOffset(0)]
	public ulong instGUID;

	[FieldOffset(0)]
	public uint UID;

	[FieldOffset(4)]
	public ushort MAPID;

	[FieldOffset(6)]
	public ushort TID;

	public static InstGUID InstGUID_NULL = new InstGUID
	{
		instGUID = 0uL
	};

	public static bool operator ==(InstGUID arg1, InstGUID arg2)
	{
		return arg1.instGUID == arg2.instGUID;
	}

	public static bool operator !=(InstGUID arg1, InstGUID arg2)
	{
		return arg1.instGUID != arg2.instGUID;
	}

	public override bool Equals(object other)
	{
		if (other is InstGUID instGUID)
		{
			return instGUID == this;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return instGUID.GetHashCode();
	}

	public static InstGUID GetInstGuidFromValue(ulong instGUID)
	{
		return new InstGUID
		{
			instGUID = instGUID
		};
	}

	public static InstGUID MakeInstGuid(ushort TID, ushort MAPID, uint UID = uint.MaxValue)
	{
		return new InstGUID
		{
			TID = TID,
			MAPID = MAPID,
			UID = UID
		};
	}

	public bool IsCompatible(ushort TID, ushort MAPID, uint UID = uint.MaxValue)
	{
		if (this.TID == TID && this.MAPID == MAPID)
		{
			if (this.UID != UID)
			{
				return UID == uint.MaxValue;
			}
			return true;
		}
		return false;
	}
}
