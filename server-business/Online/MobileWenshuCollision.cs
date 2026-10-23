using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

// Pure replayable selection only. Cells must first be issued by the Host's exact
// world proof; persisted cells are evidence to replay, never runtime authority.
internal static class MobileWenshuCollision
{
    internal const string Profile = "NEW-wenshu39-L1-stationary-v1;enemy=live-practice-exactknown-capability;one-ordinary-chain;order=observed-insertion;terrain=loaded-navigation-origin;no-special-cell;no-reflection;no-special-immunity;no-skill-filter;speed=100;lifemodifier=0;interval=0;vanish44=0;selection=lcg1664525+1013904223-u32;not-native-libc-rand";
    internal static string ProfileSha256 {get;} = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Profile))).ToLowerInvariant();
    internal const string SourceSha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";
    internal sealed record Selection(int CellX,int CellY,IReadOnlyList<MobilePracticeTargetStamp> Candidates,
        uint SeedBefore,uint SeedAfter,uint Draw,int SelectedIndex,MobilePracticeTargetStamp Target);
    internal sealed record Result(IReadOnlyList<Selection> Selections,uint NextSeed);

    internal static (int Prototype,int Width,int DelayFrames,int LifeFrames) Allocation(int stageOrdinal,int missileOrdinal)
        =>(stageOrdinal,missileOrdinal) switch
        {
            (0,0)=>(76,5,1,7), (0,1)=>(76,5,4,10), (1,0)=>(77,7,0,6),
            _=>throw new NotSupportedException("wenshu_allocation_outside_closed_profile")
        };

    internal enum TickAction { Wait, Activate, ProbeCollision, Retire }

    // NEW accepted-Core frame clock substitutes for native per-missile visit +88.
    // Native E236AE dispatches one state only, then increments +88. Activation
    // never falls through into collision in the same visit.
    internal static TickAction InspectTick(int stageOrdinal,int missileOrdinal,long dispatchFrame,long frame,
        long? activationFrame,long? collisionFrame)
    {
        var allocation = Allocation(stageOrdinal, missileOrdinal);
        return Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Inspect(
            allocation.DelayFrames, allocation.LifeFrames, dispatchFrame, frame, activationFrame, collisionFrame,
            "wenshu_missile_frame_order") switch
        {
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Wait => TickAction.Wait,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Activate => TickAction.Activate,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.ProbeCollision => TickAction.ProbeCollision,
            Jianxia2.BusinessHost.ActiveSkills.StationaryMissileLifecycle.Action.Retire => TickAction.Retire,
            _ => throw new InvalidDataException("stationary_missile_unknown_action")
        };
    }

    // Input order is actual source X-outer/Y-inner order. No UID sorting and no
    // damage RNG use. Nonempty count1 still consumes exactly one selection draw.
    internal static Result Resolve(IReadOnlyList<MobileWenshuCell> cells,uint seed,bool firstOnly=false,int rootSkill=39)
    {
        ArgumentNullException.ThrowIfNull(cells);
        if(rootSkill is not(38 or 39 or 41)|| (rootSkill is 38 or 41?cells.Count!=9:cells.Count is not(25 or 49)))throw new InvalidDataException("wenshu_rectangle_size");
        int width=rootSkill is 38 or 41?3:cells.Count==25?5:7;int x0=cells[0].X,y0=cells[0].Y;
        var result=new List<Selection>();
        var allIdentities=new HashSet<uint>();
        // Validate the complete receipt before consuming any RNG.
        for(int i=0;i<cells.Count;i++)
        {
            var cell=cells[i]??throw new InvalidDataException("wenshu_null_cell");
            if(cell.X!=checked(x0+i/width)||cell.Y!=checked(y0+i%width)||cell.Candidates is null||cell.Candidates.Count>4)
                throw new InvalidDataException("wenshu_cell_order_or_capacity");
            var identities=new HashSet<uint>();
            foreach(var target in cell.Candidates)
                if(target is null||!MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,target.TargetUid,true,true)||
                    !identities.Add(target.TargetUid)||!allIdentities.Add(target.TargetUid)||target.CreationGeneration<=0||target.Hp<=0||target.Hp>144||target.MaxHp!=144||target.TargetLevel!=9)
                    throw new InvalidDataException("wenshu_candidate_outside_closed_profile");
        }
        foreach(var cell in cells)
        {
            if(cell.Candidates.Count==0)continue;
            uint before=seed;seed=unchecked(seed*1664525u+1013904223u);uint draw=seed;
            int selected=(int)(draw%(uint)cell.Candidates.Count);
            var candidates=Array.AsReadOnly(cell.Candidates.ToArray());
            result.Add(new(cell.X,cell.Y,candidates,before,seed,draw,selected,candidates[selected]));
            if(firstOnly)break;
        }
        return new(result.AsReadOnly(),seed);
    }
}
