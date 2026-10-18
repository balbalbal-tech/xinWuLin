namespace Jianxia2.Server.GS.Actors;

internal readonly record struct NewOriginalTimerFind(bool Supported,bool Found,int? Timestamp,int ComparedNodes);
public sealed partial class Recovered_NpcChild14d8
{
    internal NewOriginalTimerFind NewFindOriginalFreshCooldown(int skillId)
    {
        EnsureLive();var h=trees[1]; //actual6b2a98/69ba7c owner, retained through6b2b57 clear
        if(h.CountAt28!=0||!ReferenceEquals(h.LeftAt18,h.HeaderAt08)||!ReferenceEquals(h.RightAt20,h.HeaderAt08))
            return new(false,false,null,0);
        //6bba64 obtains end, then6bc39e lower_bound(root+10,header+8,key).
        //6bd168 starts candidate=end. The real null root takes zero comparisons;
        //nonempty nodes/timestamp assignment and native RB tree maintenance are unsupported.
        object candidate=h.HeaderAt08;object? node=h.RootAt10;int comparisons=0;
        if(node is not null)return new(false,false,null,comparisons);
        bool found=!ReferenceEquals(candidate,h.HeaderAt08); //6bc40a/6bbaa9 iterator equality
        return new(true,found,null,comparisons);
    }
}
