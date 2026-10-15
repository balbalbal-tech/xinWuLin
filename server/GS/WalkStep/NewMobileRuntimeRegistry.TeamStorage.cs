namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        private void ConstructTeamStorage()
        {
            // 4f247e -> 53a1a0 with null owner: no NPC flag calls are reached.
            Put64(0x5f38,0);Put8(0x5f30,0);Put32(0x5f28,0);Put32(0x5f40,0);
        }
        internal int ReadFreshTeamSize()
        {
            // 53aed8(this=P+5f28,unused=null,maximum=8), original read order.
            if(Read(0x5f30,1)!=1)return 0;
            if(unchecked((int)Read(0x5f28,4))<=0)return 0;
            throw new NotSupportedException("live_player_team_pool_not_bound");
        }
    }
    public int ReadPlayerTeamSize(NewMobileRuntimeHandle handle)
    {lock(gate)return ResolvePlayerBacking(handle).Player.ReadFreshTeamSize();}
}
