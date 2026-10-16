namespace Jianxia2.Server.GS.Actors;

public sealed partial class Recovered_NpcFreshConstruction
{
    // Exact admitted raw path only. Original strncpy80 pads, then explicitly
    // terminates byte79, before storing the hash of the original full path.
    internal void Recovered_AssignPlayerLearningScriptAtE4b265(object owner,ReadOnlySpan<byte> path,uint scriptId)
    {
        NewAssertAuthority(owner);
        if(!path.SequenceEqual(learningScriptPath)||scriptId!=0x4d26ea8f)
            throw new NotSupportedException("player_script_assignment_fixed_path_required");
        for(int i=0;i<80;i++)
            WriteCurrent(0x1058+i,new(0x1058+i,true,i<path.Length?path[i]:(byte)0,null,null));
        WriteCurrent(0x10a7,new(0x10a7,true,0,null,null));
        for(int i=0;i<4;i++)
            WriteCurrent(0x10f8+i,new(0x10f8+i,true,unchecked((byte)(scriptId>>(i*8))),null,null));
    }
}
