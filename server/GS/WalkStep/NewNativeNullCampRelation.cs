using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed record NativeNullCampRelationResult(bool Supported,uint BoundaryPc,int Relation,string Detail);
internal readonly record struct NativeKindAndCamp(int? Kind,bool? CampIsNull);
public sealed partial class FiniteWalkAuthority
{
    internal NativeKindAndCamp NewReadNativeKindAndCamp()
    {
        lock(state.Gate)
        {
            RefuseReentry();RequireLiveHeldBinding();
            var value=heldRoot!.NewReadNativeKindAndCamp(owner);return new(value.Kind,value.CampIsNull);
        }
    }
}
public sealed partial class NewOrdinaryNpcRuntime
{
    internal NativeNullCampRelationResult NewReadTable5RelationTo(Func<NativeKindAndCamp,NativeNullCampRelationResult> read)
    {
        lock(gate)
        {
            RequireLive();
            if(root.NewReadAppliedTable5Capability() is not{} capability || !NewSourceTable5TemplateCapability.IsCanonical(capability))
                return new(false,0x4c8dc8,0,"Canonical original table5 ordinary source required.");
            return read(authority.NewReadNativeKindAndCamp());
        }
    }
}
internal static class Recovered_NullCampTable5ToPlayer
{
    internal static NativeNullCampRelationResult Read(NativeKindAndCamp source,NativeKindAndCamp target)
    {
        NativeNullCampRelationResult Stop(uint pc,string why)=>new(false,pc,0,why);
        //4c8de0/4c8e24: kind7 owner resolution is not represented by this finite pair.
        if(source.Kind!=0 || target.Kind!=5)return Stop(0x4c8de0,"Exact original kind0/kind5 pair required; kind7 owner resolution unsupported.");
        if(source.CampIsNull is null)return Stop(0x4c8e7e,"Unknown source camp pointer.");
        if(source.CampIsNull==false)
        {
            if(target.CampIsNull is null)return Stop(0x4c8e8e,"Unknown target camp pointer.");
            if(target.CampIsNull==false)return Stop(0x4c8ec1,"Non-null KCamp pair/cache/lifecycle unsupported.");
        }
        //4c8efd loads g_cNpcToOthersRelation[0*16+5] at1e94e74. Exact source cell8.
        return new(true,0x4c8f08,8,"Actual null-camp kind0 -> original-created kind5 source matrix cell; read-only.");
    }
}
