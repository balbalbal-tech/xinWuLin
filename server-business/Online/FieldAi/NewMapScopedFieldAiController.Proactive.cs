namespace Jianxia2.BusinessHost.ConfiguredWorld;
// NEW modern single-owner experiment, not restored GS AI. No production registration.
internal enum NewFieldAggroSource { None, PlayerHit, NewProactiveAcquisition, NewCompanionHit }
internal sealed record NewFieldProactiveOptions(bool Enabled=false,double Vision=6,int IntervalMilliseconds=250,bool EnrageAtQuarterHealth=false,bool IdlePatrol=false,bool HitDisplacement=false,bool CompanionAssist=false)
{
    internal void Validate()
    {if(CompanionAssist&&(!Enabled||!IdlePatrol||EnrageAtQuarterHealth||HitDisplacement))throw new InvalidDataException("NEW_assist_distinct_patrol_profile");if(HitDisplacement&&(!Enabled||IdlePatrol||EnrageAtQuarterHealth))throw new InvalidDataException("NEW_hit_displacement_distinct_profile");if(IdlePatrol&&!Enabled)throw new InvalidDataException("NEW_patrol_requires_proactive");if(!double.IsFinite(Vision)||Vision<=0||Vision>6||IntervalMilliseconds is <1 or >60_000)throw new InvalidDataException("NEW_proactive_options");}
}
internal sealed partial class NewMapScopedFieldAiController
{
    NewFieldProactiveOptions proactive=new();long nextAcquisition;
    // Only the explicit current policy object may enable this once, before combat.
    internal void ConfigureProactive(object authorityGate,NewMapScopedFieldPolicySet exactPolicy,NewFieldProactiveOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);options.Validate();
        lock(gate)
        {
            if(!ReferenceEquals(authorityGate,gate)||!ReferenceEquals(exactPolicy,policySet)||retired||busy||proactive.Enabled||
                slots.Values.Any(s=>s.LastHit>=0||s.LastStrike>=0||s.Pending is not null)||windups.Count!=0)
                throw new InvalidOperationException("NEW_proactive_exact_fresh_binding");
            if(options.Enabled&&(windupLife is null||mapId!=93||!slots.Values.Any(SourceSenseAdmitted)||slots.Values.Where(SourceSenseAdmitted).Any(s=>s.Settings is null||options.Vision>s.Settings.Leash)))
                throw new InvalidDataException("NEW_proactive_source_scope");
            if(options.EnrageAtQuarterHealth&&(!options.Enabled||!interruptOnHit||slots.Values.Where(SourceSenseAdmitted).Any(s=>s.Settings!.StrikeCooldownMilliseconds!=1500||s.Selection.Rule.Attack!.WindupMilliseconds!=500)))throw new InvalidDataException("NEW_enrage_exact_scope_timing");
            proactive=options;
        }
    }
    // worlddb char_prototype 2009 / model4343: isSensePlayer=true, senseRadius6,
    // combatRadius12. NOT a native GS template identity or GS range conversion.
    // V4 source binding lacks these fields: this separate narrow admission is explicit.
    bool SourceSenseAdmitted(Slot s)=>mapId==93&&s.Selection.Source.PrototypeId==2009&&s.Selection.Source.ModelId==4343&&
        s.Target.Identity.PrototypeId==2009&&s.Selection.Rule.SourceModelId==4343&&s.Selection.Rule.MotionKind=="NEW-Chase"&&
        policySet.Actors.TryGetValue(s.Target.Identity.EntityId,out var canonical)&&ReferenceEquals(canonical.Rule,s.Selection.Rule)&&
        ReferenceEquals(canonical.Source,s.Selection.Source)&&Eligible(s.Target.Identity);
    static void ClearAggro(Slot s){s.ProtectNextWindup=false;s.LastHit=-1;s.AcquiredAt=-1;s.AggroLife=-1;s.AggroSource=NewFieldAggroSource.None;}
    bool HasAggro(Slot s,long now)
    {
        long at=s.AggroSource==NewFieldAggroSource.PlayerHit?s.LastHit:s.AggroSource is NewFieldAggroSource.NewProactiveAcquisition or NewFieldAggroSource.NewCompanionHit?s.AcquiredAt:-1;
        long expectedLife=s.AggroLife;
        if((s.AggroSource is NewFieldAggroSource.NewProactiveAcquisition or NewFieldAggroSource.NewCompanionHit)&&(ReadProactiveLife()!=expectedLife||retired))return false;
        return s.Settings is {} settings&&at>=0&&now>=at&&now-at<settings.AggroMilliseconds;
    }
    long ReadProactiveLife()
    {
        if(retired||busy||windupLife is null)return -1;
        try{busy=true;return windupLife();}catch{Retire();return -1;}finally{busy=false;}
    }
    int TryAcquireProactive(long now,NewFieldAiOwner frame)
    {
        if(!proactive.Enabled||!frame.Alive||now<nextAcquisition)return 0;
        long life=ReadProactiveLife();if(life<1)return 0;
        nextAcquisition=checked(now+proactive.IntervalMilliseconds); // No catch-up scans.
        foreach(var s in slots.Values.OrderBy(s=>s.Target.Identity.EntityId))
        {
            if(!SourceSenseAdmitted(s)||s.Settings is not {} settings||s.Mode!=NewFieldAiMode.Idle||s.Target.Hp<=0||
                s.Pending is not null||windups.ContainsKey(s.Target.Identity.EntityId)||
                Distance(s.X,s.Z,frame.Position.X,frame.Position.Z)>proactive.Vision||
                Distance(frame.Position.X,frame.Position.Z,s.Target.Identity.X,s.Target.Identity.Z)>settings.Leash||
                !navigation.Contains(mapId,frame.Position.X,frame.Position.Z))continue;
            // Validate complete authoritative road route without moving the actor.
            var route=navigation.FindAuthoritativePath(mapId,s.X,s.Z,frame.Position.X,frame.Position.Z);
            if(route is null||route.Count is <1 or >256)continue;
            double x=s.X,z=s.Z,length=0;bool valid=true;
            foreach(var p in route)
            {
                if(!double.IsFinite(p.X)||!double.IsFinite(p.Z)||Distance(p.X,p.Z,s.Target.Identity.X,s.Target.Identity.Z)>settings.Leash||!navigation.ContainsSegment(mapId,x,z,p.X,p.Z)){valid=false;break;}
                length+=Distance(x,z,p.X,p.Z);x=p.X;z=p.Z;
            }
            if(!valid||length>settings.Leash*4||Distance(x,z,frame.Position.X,frame.Position.Z)>.001)continue;
            // Re-read exact live owner and generation immediately before transient consume.
            var target=s.Target;var pose=Pose(s);
            if(!TryOwner(true,out var current)||!Synchronize())return 0;
            if(ReadProactiveLife()!=life||current.Position!=frame.Position||current.Alive!=frame.Alive||s.Target!=target||Pose(s)!=pose||s.Mode!=NewFieldAiMode.Idle)return 0;
            s.AggroSource=NewFieldAggroSource.NewProactiveAcquisition;s.AcquiredAt=now;s.AggroLife=life;
            SetMode(s,NewFieldAiMode.Chasing);return 1; // Bounded one actor per due controller check.
        }
        return 0;
    }
}
