using System.Runtime.InteropServices;

[StructLayout(LayoutKind.Explicit)]
public struct ObjectValue32
{
	[FieldOffset(0)]
	public int _s32;

	[FieldOffset(0)]
	public float _f32;
}
