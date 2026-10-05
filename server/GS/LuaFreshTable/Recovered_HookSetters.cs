namespace Jianxia2.Server.GS.LuaFreshTable;

public sealed partial class Recovered_ColdStorage
{
    // Exact exported names. These opaque 64-bit observations are data, never executable
    // pointers or delegates. NEW managed disposal admission precedes the source effects.
    public ulong lua_setcallhook(ulong hookBits)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ulong previous = FieldB8.Value; // f870ee: read receiver +b8
        FieldB8 = new(hookBits, 0xf87101); // write the same held word
        return previous;
    }

    public ulong lua_setlinehook(ulong hookBits)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ulong previous = FieldC0.Value; // f8711e: read receiver +c0
        FieldC0 = new(hookBits, 0xf87131);
        return previous;
    }

    public ulong lua_settraphook(ulong hookBits)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        ulong previous = FieldC8.Value; // f8714e: read receiver +c8
        FieldC8 = new(hookBits, 0xf87161);
        return previous;
    }
}
