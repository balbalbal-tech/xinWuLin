using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit)]
public struct ObjGUID
{
	[FieldOffset(0)]
	public ulong objGUID;

	[FieldOffset(0)]
	public uint UID;

	[FieldOffset(4)]
	public ushort TID;

	[FieldOffset(6)]
	public ushort SID;

	public static ObjGUID ObjGUID_NULL = new ObjGUID
	{
		objGUID = 0uL
	};

	public uint High => (uint)((SID << 16) + TID);

	public static bool operator ==(ObjGUID arg1, ObjGUID arg2)
	{
		return arg1.objGUID == arg2.objGUID;
	}

	public static bool operator !=(ObjGUID arg1, ObjGUID arg2)
	{
		return arg1.objGUID != arg2.objGUID;
	}

	public override bool Equals(object other)
	{
		if (other is ObjGUID objGUID)
		{
			return objGUID == this;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return objGUID.GetHashCode();
	}

	public static ObjGUID GetGuidFromValue(ulong objGUID)
	{
		return new ObjGUID
		{
			objGUID = objGUID
		};
	}

	public static ObjGUID GetGuidFromValue(ushort SID, ulong objGUID)
	{
		return new ObjGUID
		{
			objGUID = objGUID,
			SID = SID
		};
	}

	public static ObjGUID GetGuidFromLowGuid(ushort TID, uint UID)
	{
		return new ObjGUID
		{
			SID = 0,
			TID = TID,
			UID = UID
		};
	}

	public static ObjGUID GetGuid4Gs(ObjGUID objGuid)
	{
		objGuid.SID = 0;
		return objGuid;
	}

	public static ObjGUID MakeGuid(ushort SID, ushort TID, uint UID)
	{
		return new ObjGUID
		{
			SID = SID,
			TID = TID,
			UID = UID
		};
	}

	public static ObjGUID MakeGuid(uint High, uint UID)
	{
		return new ObjGUID
		{
			SID = (ushort)(High >> 16),
			TID = (ushort)(High & 0xFFFF),
			UID = UID
		};
	}
}
