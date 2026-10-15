namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    internal void NewCommitImmediateCommandStamps(object owner,Func<uint> readFrame)
    {
        ArgumentNullException.ThrowIfNull(readFrame);
        NewFiniteScalar(owner,0x18e4,4,readFrame()); //5ab27a/5ab288
        NewFiniteScalar(owner,0x18d8,4,readFrame()); //5ab298 ->5cdf78, independent read
    }
}
