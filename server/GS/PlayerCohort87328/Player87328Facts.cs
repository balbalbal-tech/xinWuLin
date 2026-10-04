namespace Jianxia2.Server.GS.Actors;
internal static class Player87328Facts
{
    internal static readonly int[] Entries = [0x4f2a98,0xa2491c,0xa3cfa4];
    internal static readonly int[] Offsets = [0x87328,0x874f8,0x87558];
    internal static readonly int[] Extents = [16,92,72];
    internal static readonly Recovered_Player87328FunctionIdentity[] Functions = [
        new("_ZN14KPlayerXclData9CreateInsEv",0xa43402),new("_ZN16KPlayerTitleData9CreateInsEv",0xa576b6),
        new("_ZN13KPlayerLsData9CreateInsEv",0xa43b10),new("_ZN13KPlayerSqData9CreateInsEv",0xa43f2c)];
    internal static readonly Recovered_Player87328Call[][] Calls = [[],[
        new(0xa24933,0xa2c1ca),new(0xa2c1dd,0xa2c37e),new(0xa2c394,0xa2c4e6),new(0xa2c4f9,0xa2c5d6),
        new(0xa2c5e9,0xa2c654),new(0xa2c3a0,0xa2c4c4),new(0xa24949,0x44b268)],
        [new(0xa3cfd1,0x44b268),new(0xa3cfdd,0xa3d08e)]];
    internal static readonly Recovered_Player87328Write[][] Writes = [
        [new(0x4f2aaf,0,8,Recovered_Player87328ByteKind.SymbolicVtable,0x1c20d70)],
        [new(0xa2c502,72,8,Recovered_Player87328ByteKind.Scalar,0),new(0xa2c50d,80,8,Recovered_Player87328ByteKind.Scalar,0),
         new(0xa2c4d4,72,8,Recovered_Player87328ByteKind.SelfReference,72),new(0xa2c4df,80,8,Recovered_Player87328ByteKind.SelfReference,72),
         new(0xa24949,0,72,Recovered_Player87328ByteKind.Scalar,0),new(0xa24952,88,4,Recovered_Player87328ByteKind.Scalar,0)],
        [new(0xa3cfb4,32,8,Recovered_Player87328ByteKind.Scalar,0),new(0xa3cfd1,40,32,Recovered_Player87328ByteKind.Scalar,0),
         new(0xa3d0a1,0,8,Recovered_Player87328ByteKind.SymbolicFunction,0xa43402),new(0xa3d0af,8,8,Recovered_Player87328ByteKind.SymbolicFunction,0xa576b6),
         new(0xa3d0be,16,8,Recovered_Player87328ByteKind.SymbolicFunction,0xa43b10),new(0xa3d0cd,24,8,Recovered_Player87328ByteKind.SymbolicFunction,0xa43f2c)]];
    internal static readonly Recovered_Player87328Write[] AntiCleanupWrites = [new(0x4f2acf,0,8,Recovered_Player87328ByteKind.SymbolicVtable,0x1c20d70),new(0x4f2ad6,8,8,Recovered_Player87328ByteKind.Scalar,0)];
    internal static readonly Recovered_Player87328Call[] CircularCleanupCalls = [new(0x4f2b4d,0x4f2b1c),new(0x4f2b2f,0x4f3944),new(0x4f395a,0x4f5aee),new(0x4f3987,0x4f392a),new(0x4f393d,0x4f5ad4),new(0x4f5ae7,0x4f94e2)];
}
