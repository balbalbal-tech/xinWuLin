using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit)]
public struct ObjectValue64
{
	[FieldOffset(0)]
	public long _s64;

	[FieldOffset(0)]
	public double _f64;
}
