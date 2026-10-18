using Jianxia2.Server.GS.NativeSkill701;
namespace Jianxia2.Server.GS.Actors;

public sealed record NewOriginal701CooldownQuery(bool Supported,uint BoundaryPc,string Detail,int? Remaining,
    bool RootChildHeaderMatches,int TimerLookups,int ComparedNodes,NewOriginal701GroupQuery[] GroupQueries);
public sealed partial class Recovered_NpcFreshConstruction
{
    internal NewOriginal701CooldownQuery NewQueryHeldOriginal701Cooldown(object owner,NewOwnedSkill701Cache cache,int id,uint frame,
        Action<NewNpc701AdmissionStep> mark)
    {
        NewAssertAuthority(owner);
        var child=child14d8??throw new InvalidOperationException("Missing real child14d8.");
        if(!NewHasInstalledOriginal701(owner)||id!=701||CurrentKindAt15c!=0||ReadKnownDword(0x14d8)!=(uint)CurrentIndexAt0c)
            throw new InvalidOperationException("Actual installed original701 root/child index required.");
        var header=child.HeaderAt278;int at=0x14d8+0x278;
        bool same=NewPointerIsNull(owner,at+0x10)==(header.RootAt10 is null)&&
            NewTryReadScalar(owner,at+0x28,8,out ulong count)&&count==header.CountAt28&&
            new[]{0x18,0x20}.All(o=>currentReferences.TryGetValue(at+o,out var p)&&ReferenceEquals(p,header.HeaderAt08));
        if(!same)throw new InvalidOperationException("Current root278 projection differs from its actual held child.");
        var groups=new List<NewOriginal701GroupQuery>();int lookups=0,comparisons=0;
        NewOriginal701CooldownQuery Stop(uint pc,string why)=>new(false,pc,why,null,same,lookups,comparisons,groups.ToArray());
        bool Find(int key,uint pc)
        {
            var found=child.NewFindOriginalFreshCooldown(key);lookups++;comparisons+=found.ComparedNodes;
            mark(new(pc,"OriginalTimerFind",at,0,found.Supported?(found.Found?1u:0u):null));
            return found.Supported&&!found.Found; //Only genuinely constructed empty-tree path, never a default timestamp.
        }
        if(!Find(id,0x6b5459))return Stop(0x6b5459,"Nonempty/unknown actual timer tree requires the unrecovered timestamp producer.");
        mark(new(0x6b5484,"MissingOwnTimerRemaining0",-1,4,0));
        for(int index=0;;index++)
        {
            var group=cache.NewQueryOriginal701CooldownGroup(id,index);groups.Add(group);
            mark(new(0x6b54b3,"OriginalGroupQuery",index,4,group.Value is{} v?unchecked((uint)v):null));
            if(!group.Supported||group.Value is null)return Stop(group.BoundaryPc,"Original group producer/normalizer is unavailable.");
            if(group.Value<=0)
            {
                mark(new(0x6b551c,"CooldownReturned0",-1,4,0));
                return new(true,0x6b5522,"Real empty timer find and finite owned group query completed.",0,same,lookups,comparisons,groups.ToArray());
            }
            if(!Find(group.Value.Value,0x6b54d7))return Stop(0x6b54d7,"Related nonempty timer path is unsupported.");
            mark(new(0x6b5502,"MissingGroupTimerRemaining0",-1,4,0));
        }
    }
}
