namespace Jianxia2.BusinessHost.ActiveSkills;

// NEW finite contribution owner and projection. No native state dispatch, learned
// registry, live root, save writer, packet or permission is implied by these types.
internal readonly record struct DachengKnownInt
{
    internal bool IsKnown{get;}
    private readonly int value;
    private DachengKnownInt(int value){this.value=value;IsKnown=true;}
    internal static DachengKnownInt FromKnown(int value)=>new(value);
    internal int Require()=>IsKnown?value:throw new InvalidDataException("dacheng_unknown_input");
}
internal sealed record DachengBaselineInput(DachengKnownInt MaxHp,DachengKnownInt MaxMp,DachengKnownInt Accuracy);
internal sealed record DachengCurrentInput(DachengKnownInt Hp,DachengKnownInt Mp);
internal sealed record DachengBaseValues(int MaxHp,int MaxMp,int Accuracy);
internal sealed record DachengOwner(uint Character,int Generation);
internal sealed record DachengPassiveState(string Policy,int Version,DachengOwner Owner,long Revision,
    bool Selected,bool Retired,DachengBaseValues Baseline);
internal sealed record DachengPassiveProjection(int Hp,int MaxHp,int Mp,int MaxMp,int Accuracy,DachengPassiveValues Contribution);
internal sealed record DachengPassiveProposal(DachengPassiveState State,DachengPassiveProjection Projection,bool Changed);
internal static class NewDachengPassiveContributions
{
    internal const string Policy="NEW-source30-L1-known-baseline-no-stack-no-free-heal-v1";
    private const int Maximum=1000000;
    private static DachengPassiveValues SourceValues=>DachengPassiveSource.Original.Values;
    private static readonly DachengPassiveValues None=new(0,0,0);
    internal static DachengPassiveState Create(DachengOwner owner,DachengPassiveSource source,DachengBaselineInput baseline)
    {
        ArgumentNullException.ThrowIfNull(source);
        if(source.Values!=SourceValues)throw new InvalidDataException("dacheng_values");
        var value=new DachengPassiveState(Policy,1,owner,1,false,false,ReadBaseline(baseline));Validate(value);return value;
    }
    internal static void Validate(DachengPassiveState s)
    {
        ArgumentNullException.ThrowIfNull(s);
        if(s.Policy!=Policy||s.Version!=1||s.Owner is not{Character:>0,Generation:>0}||s.Revision<1||
           s.Baseline is null||s.Retired&&s.Selected)throw new InvalidDataException("dacheng_owner_state");
        RequireBase(s.Baseline);_=Maximums(s);
    }
    private static DachengBaseValues ReadBaseline(DachengBaselineInput b)
    {
        ArgumentNullException.ThrowIfNull(b);var value=new DachengBaseValues(b.MaxHp.Require(),b.MaxMp.Require(),b.Accuracy.Require());RequireBase(value);return value;
    }
    private static void RequireBase(DachengBaseValues b)
    {
        if(b.MaxHp is <1 or >Maximum||b.MaxMp is <1 or >Maximum||b.Accuracy is <0 or >Maximum)
            throw new InvalidDataException("dacheng_baseline_domain");
    }
    private static DachengBaseValues Maximums(DachengPassiveState s)
    {
        if(!s.Selected)return s.Baseline;
        // Explicit NEW aggregation, not a recovered native HP/MP/accuracy formula.
        // Always recompute from the supplied passive-free baseline; never feed
        // the previous augmented output back as the base.
        var values=SourceValues;
        var b=s.Baseline;var after=new DachengBaseValues(checked(b.MaxHp+(int)((long)b.MaxHp*values.MaximumLifePercent/100)),checked(b.MaxMp+values.MaximumManaPoints),checked(b.Accuracy+values.AccuracyPoints));
        RequireBase(after);return after;
    }
    private static (int Hp,int Mp) ReadCurrent(DachengPassiveState before,DachengCurrentInput current)
    {
        ArgumentNullException.ThrowIfNull(current);int hp=current.Hp.Require(),mp=current.Mp.Require();var max=Maximums(before);
        if(hp<0||hp>max.MaxHp||mp<0||mp>max.MaxMp)throw new InvalidDataException("dacheng_current_resource_domain");
        return(hp,mp);
    }
    private static DachengPassiveProjection ProjectAfter(DachengPassiveState s,int hp,int mp)
    {
        var max=Maximums(s);return new(Math.Min(hp,max.MaxHp),max.MaxHp,Math.Min(mp,max.MaxMp),max.MaxMp,max.Accuracy,s.Selected?SourceValues:None);
    }
    internal static DachengPassiveProjection Project(DachengPassiveState state,DachengCurrentInput current)
    {
        Validate(state);var before=ReadCurrent(state,current);return ProjectAfter(state,before.Hp,before.Mp);
    }
    private static void Own(DachengPassiveState s,DachengOwner owner,long revision)
    {
        Validate(s);
        if(s.Owner!=owner||s.Revision!=revision)throw new InvalidOperationException("dacheng_stale_owner_or_revision");
    }
    internal static DachengPassiveProposal Select(DachengPassiveState s,DachengOwner owner,long revision,bool selected,DachengCurrentInput current)
    {
        Own(s,owner,revision);if(s.Retired)throw new InvalidOperationException("dacheng_retired");
        var before=ReadCurrent(s,current);
        if(s.Selected==selected)return new(s,ProjectAfter(s,before.Hp,before.Mp),false);
        var next=s with{Selected=selected,Revision=checked(s.Revision+1)};Validate(next);
        return new(next,ProjectAfter(next,before.Hp,before.Mp),true);
    }
    // The caller must supply a new known equipment/character baseline excluding
    // this passive. This module cannot infer that provenance or mutate equipment.
    internal static DachengPassiveProposal Rebase(DachengPassiveState s,DachengOwner owner,long revision,DachengBaselineInput baseline,DachengCurrentInput current)
    {
        Own(s,owner,revision);if(s.Retired)throw new InvalidOperationException("dacheng_retired");
        var before=ReadCurrent(s,current);var b=ReadBaseline(baseline);
        if(b==s.Baseline)return new(s,ProjectAfter(s,before.Hp,before.Mp),false);
        var next=s with{Baseline=b,Revision=checked(s.Revision+1)};Validate(next);
        return new(next,ProjectAfter(next,before.Hp,before.Mp),true);
    }
    internal static DachengPassiveProposal Retire(DachengPassiveState s,DachengOwner owner,long revision,DachengCurrentInput current)
    {
        Own(s,owner,revision);var before=ReadCurrent(s,current);
        if(s.Retired)return new(s,ProjectAfter(s,before.Hp,before.Mp),false);
        var next=s with{Selected=false,Retired=true,Revision=checked(s.Revision+1)};
        Validate(next);return new(next,ProjectAfter(next,before.Hp,before.Mp),true);
    }
}
