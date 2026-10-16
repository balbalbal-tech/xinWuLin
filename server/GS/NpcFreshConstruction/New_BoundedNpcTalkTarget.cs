namespace Jianxia2.Server.GS.Actors;
public sealed partial class Recovered_NpcFreshConstruction
{
    internal void NewStoreBoundedTalkTargetIndex(object authority,int targetIndex)
    {
        NewAssertAuthority(authority);
        if(targetIndex<=0)throw new InvalidOperationException("bounded_talk_target_index");
        for(int i=0;i<4;i++)WriteCurrent(0xf00+i,new(0xf00+i,true,unchecked((byte)((uint)targetIndex>>(8*i))),null,null));
    }
}
