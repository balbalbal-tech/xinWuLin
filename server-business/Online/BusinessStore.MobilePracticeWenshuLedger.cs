using Jianxia2.BusinessHost.ActiveSkills;
namespace Jianxia2.BusinessHost;

internal static partial class MobilePracticeSkillPolicy
{
    internal const string WenshuLedgerPolicy="new-wenshu39-sourceframe-ledger-v1";
    internal sealed record WenshuReplay(uint Probability,uint Bytes,uint Selection,string Status,long LastMs);
    internal static WenshuReplay ReplayWenshu(MobilePracticeRootReceipt root,uint probability,uint bytes,uint selection,long maxRevision)
    {
        int rootSkill=RootSkill(root);
        if(root.MissileLedger is not {} ledger||ledger.Policy!=MobilePracticeMissileSource.LedgerPolicy(rootSkill)||ledger.Events is null||ledger.Events.Count>64||
            root.Impacts.Count!=0||root.NextStage!=0||root.Mana is not null||root.RootSub is not null)
            throw new InvalidDataException("wenshu_ledger_domain");
        var dispatched=new HashSet<int>();
        var stageOrigins=new Dictionary<int,MobileWenshuOrigin>();
        var allocations=new Dictionary<MobileWenshuMissileKey,(MobileWenshuAllocation Allocation,long Frame,string State)>();
        var lastCollision=new Dictionary<MobileWenshuMissileKey,long>();
        var activationFrames=new Dictionary<MobileWenshuMissileKey,long>();
        var collidedFrames=new Dictionary<MobileWenshuMissileKey,long>();
        long sequence=0,frame=-1,revision=0,time=root.AcceptedMs,rootFrame=-1;
        MobileWenshuOrigin? origin=null;long dispatchTargetRevision=root.Target.Revision;bool cancelled=false;
        foreach(var e in ledger.Events)
        {
            if(e is null||cancelled||e.Sequence!=++sequence||e.Frame<0||e.Frame<frame||e.AcceptedMs<time||e.AcceptedMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()-2000||
                e.MetricRevisionBefore<revision||e.MetricRevisionBefore<1||e.MetricRevisionAfter!=e.MetricRevisionBefore+1||e.MetricRevisionAfter>maxRevision)
                throw new InvalidDataException("wenshu_event_order");
            RequireWenshuEventShape(e);
            frame=e.Frame;revision=e.MetricRevisionAfter;time=e.AcceptedMs;
            switch(e.Kind)
            {
                case "dispatch":
                {
                    if(e.StageOrdinal is not(0 or 1)||e.StageOrdinal>=MobilePracticeMissileSource.StageCount(rootSkill)||e.StageSkill!=MobilePracticeMissileSource.StageSkill(rootSkill,e.StageOrdinal.Value)||!dispatched.Add(e.StageOrdinal.Value)||
                        e.Allocations is null||e.Origin is null||e.Origin.MapId!=8||e.Missile is not null||e.DirectCells is not null||e.AreaCells is not null||e.Cells is not null)
                        throw new InvalidDataException("wenshu_dispatch_shape");
                    int stage=e.StageOrdinal.Value;
                    stageOrigins.Add(stage,e.Origin);
                    if(e.DispatchTarget is {} target)
                    {
                        RequireTarget(target);
                        if(target.SessionEpoch!=root.Target.SessionEpoch||target.TargetUid!=root.Target.TargetUid||
                            target.CreationGeneration!=root.Target.CreationGeneration||target.Revision<dispatchTargetRevision)
                            throw new InvalidDataException("wenshu_dispatch_target_identity");
                        dispatchTargetRevision=target.Revision;
                    }
                    if(stage==0){rootFrame=e.Frame;origin=e.Origin;}
                    else
                    {
                        if(rootFrame<0||e.Frame<checked(rootFrame+MobilePracticeMissileSource.NextWait(rootSkill))||origin is null||e.Origin.MapId!=origin.MapId||e.Origin.Region!=origin.Region||e.DispatchTarget is null&&e.Origin!=origin)throw new InvalidDataException("wenshu_next_stage_due");
                        
                    }
                    var sub=MobilePracticeMissileSource.DispatchSub(rootSkill,stage,bytes);
                    if(e.DispatchSub!=sub)throw new InvalidDataException("wenshu_dispatch_sub_rng");
                    if(sub is not null)bytes=sub.SeedAfter;
                    if(e.Allocations.Count!=MobilePracticeMissileSource.MissileCount(rootSkill,stage))throw new InvalidDataException("wenshu_allocation_count");
                    for(int i=0;i<e.Allocations.Count;i++)
                    {
                        var a=e.Allocations[i];var expected=MobilePracticeMissileSource.Allocation(rootSkill,stage,i);
                        if(a is null||a.Key is null||a.Key.StageOrdinal!=stage||a.Key.MissileOrdinal!=i||a.Key.AllocationGeneration<=0||
                            a.Prototype!=expected.Prototype||a.DelayFrames!=expected.DelayFrames||a.LifeFrames!=expected.LifeFrames||
                            !allocations.TryAdd(a.Key,(a,e.Frame,"allocated")))throw new InvalidDataException("wenshu_allocation_identity");
                    }
                    break;
                }
                case "activate":
                {
                    if(e.Missile is null||!allocations.TryGetValue(e.Missile,out var a)||a.State!="allocated"||MobilePracticeMissileSource.InspectTick(rootSkill,e.Missile.StageOrdinal,e.Missile.MissileOrdinal,a.Frame,e.Frame,null,null)!=MobileWenshuCollision.TickAction.Activate)
                        throw new InvalidDataException("wenshu_activation");
                    activationFrames.Add(e.Missile,e.Frame);
                    allocations[e.Missile]=(a.Allocation,a.Frame,"active");break;
                }
                case "collision":
                {
                    if(e.Missile is null||!allocations.TryGetValue(e.Missile,out var a)||a.State!="active"||e.DirectCells is null||e.AreaCells is null||e.Cells is null||
                        e.SelectionSeedBefore!=selection)throw new InvalidDataException("wenshu_collision_shape");
                    if(lastCollision.TryGetValue(e.Missile,out long priorCollision)&&e.Frame<=priorCollision)throw new InvalidDataException("wenshu_duplicate_collision_visit");
                    lastCollision[e.Missile]=e.Frame;
                    if(MobilePracticeMissileSource.InspectTick(rootSkill,e.Missile.StageOrdinal,e.Missile.MissileOrdinal,a.Frame,e.Frame,activationFrames[e.Missile],null)!=MobileWenshuCollision.TickAction.ProbeCollision)throw new InvalidDataException("wenshu_collision_frame");
                    var fixedOrigin=stageOrigins[e.Missile.StageOrdinal];
                    int width=MobilePracticeMissileSource.Allocation(rootSkill,e.Missile.StageOrdinal,e.Missile.MissileOrdinal).Width;
                    CheckRectangle(e.DirectCells);if(e.AreaCells.Count>0)CheckRectangle(e.AreaCells);
                    void CheckRectangle(IReadOnlyList<MobileWenshuCell> cells)
                    {
                        if(cells.Count!=width*width)throw new InvalidDataException("wenshu_dispatch_rectangle_size");
                        int cx=fixedOrigin.NativeX>>5,cy=fixedOrigin.NativeY>>5;
                        for(int i=0;i<cells.Count;i++)
                            if(cells[i].X!=cx-width/2+i/width||cells[i].Y!=cy-width/2+i%width)
                                throw new InvalidDataException("wenshu_dispatch_rectangle_origin");
                    }
                    var calculated=ResolveWenshuCollision(root,e.Missile,e.AcceptedMs,e.DirectCells,e.AreaCells,probability,selection);
                    if(PracticeHash(calculated.Cells)!=PracticeHash(e.Cells)||calculated.Selection!=e.SelectionSeedAfter)
                        throw new InvalidDataException("wenshu_collision_replay");
                    probability=calculated.Probability;selection=calculated.Selection;
                    if(calculated.Collided){collidedFrames.Add(e.Missile,e.Frame);allocations[e.Missile]=(a.Allocation,a.Frame,"collided");}
                    break;
                }
                case "retire":
                {
                    if(e.Missile is null||!allocations.TryGetValue(e.Missile,out var a)||a.State=="retired"||
                        e.Reason is not("collision" or "expired"))throw new InvalidDataException("wenshu_retirement");
                    if((e.Reason=="collision")!=(a.State=="collided"))throw new InvalidDataException("wenshu_retirement_without_collision");
                    if(MobilePracticeMissileSource.InspectTick(rootSkill,e.Missile.StageOrdinal,e.Missile.MissileOrdinal,a.Frame,e.Frame,activationFrames.TryGetValue(e.Missile,out var activated)?activated:null,collidedFrames.TryGetValue(e.Missile,out var collision)?collision:null)!=MobileWenshuCollision.TickAction.Retire)throw new InvalidDataException("wenshu_retirement_frame");
                    allocations[e.Missile]=(a.Allocation,a.Frame,"retired");break;
                }
                case "cancel":
                    if(string.IsNullOrEmpty(e.Reason)||e.Reason.Length>64)throw new InvalidDataException("wenshu_cancel_reason");
                    cancelled=true;break;
                default:throw new InvalidDataException("wenshu_event_kind");
            }
        }
        string status=cancelled?"cancelled":dispatched.Count==MobilePracticeMissileSource.StageCount(rootSkill)&&allocations.Values.All(a=>a.State=="retired")?"resolved":"pending";
        if(root.Status!=status)throw new InvalidDataException("wenshu_terminal_status");
        return new(probability,bytes,selection,status,time);
    }
    private static void RequireWenshuEventShape(MobileWenshuEvent e)
    {
        bool dispatch=e.Kind=="dispatch",collision=e.Kind=="collision",retire=e.Kind=="retire",cancel=e.Kind=="cancel";
        if(!dispatch&&(e.StageOrdinal is not null||e.StageSkill is not null||e.DispatchSub is not null||e.Allocations is not null||e.Origin is not null||e.DispatchTarget is not null)||
            !collision&&(e.DirectCells is not null||e.AreaCells is not null||e.Cells is not null||e.SelectionSeedBefore is not null||e.SelectionSeedAfter is not null)||
            !retire&&!cancel&&e.Reason is not null||(dispatch||cancel)&&e.Missile is not null)
            throw new InvalidDataException("wenshu_event_extra_fields");
    }
    internal sealed record WenshuCollisionCalculation(IReadOnlyList<MobileWenshuCellImpact> Cells,uint Probability,uint Selection,bool Collided);
    internal static WenshuCollisionCalculation ResolveWenshuCollision(MobilePracticeRootReceipt root,MobileWenshuMissileKey key,long now,
        IReadOnlyList<MobileWenshuCell> directCells,IReadOnlyList<MobileWenshuCell> areaCells,uint probability,uint selection)
    {
        int rootSkill=RootSkill(root);
        var definition=MobilePracticeMissileSource.Allocation(rootSkill,key.StageOrdinal,key.MissileOrdinal);
        if(directCells.Count!=definition.Width*definition.Width)throw new InvalidDataException("wenshu_collision_rectangle");
        foreach(var cell in directCells.Concat(areaCells))
            foreach(var target in cell.Candidates){RequireTarget(target);if(target.SessionEpoch!=root.Target.SessionEpoch)throw new InvalidDataException("wenshu_cross_session_candidate");}
        var direct=MobileWenshuCollision.Resolve(directCells,selection,true,rootSkill);selection=direct.NextSeed;
        if(direct.Selections.Count==0)
        {
            if(areaCells.Count!=0)throw new InvalidDataException("wenshu_area_without_direct");
            return new(Array.Empty<MobileWenshuCellImpact>(),probability,selection,false);
        }
        if(areaCells.Count!=directCells.Count||areaCells[0].X!=directCells[0].X||areaCells[0].Y!=directCells[0].Y)throw new InvalidDataException("wenshu_stationary_area_origin");
        var area=MobileWenshuCollision.Resolve(areaCells,selection,rootSkill:rootSkill);selection=area.NextSeed;
        var hp=new Dictionary<(uint,long),int>();var results=new List<MobileWenshuCellImpact>();
        foreach(var chosen in area.Selections)
        {
            var target=chosen.Target;RequireTarget(target);
            if(target.SessionEpoch!=root.Target.SessionEpoch)throw new InvalidDataException("wenshu_cross_session_target");
            var identity=(target.TargetUid,target.CreationGeneration);
            int before=hp.GetValueOrDefault(identity,target.Hp);
            if(before<=0)throw new InvalidDataException("wenshu_selected_already_dead");
            var actual=target with{Hp=before};int skill=MobilePracticeMissileSource.StageSkill(rootSkill,key.StageOrdinal);
            var resolved=MobilePracticeMissileSource.Resolve(rootSkill,key.StageOrdinal,before,probability);
            var trace=resolved.Trace;probability=trace.SeedAfter;
            var impact=new MobilePracticeImpactReceipt(skill,now,actual,trace.Damage?.HpAfter??before,trace.Damage?.Damage??0,trace,null){Daxumi=resolved.Daxumi};
            hp[identity]=impact.HpAfter;
            results.Add(new(chosen.CellX,chosen.CellY,chosen.Candidates,chosen.SeedBefore,chosen.SeedAfter,chosen.Draw,chosen.SelectedIndex,impact));
        }
        return new(results.ToArray(),probability,selection,true);
    }
}
