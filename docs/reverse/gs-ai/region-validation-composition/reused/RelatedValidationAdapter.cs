using GsAiStaticRecovery.RelatedObject;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsAiStaticRecovery.RelatedValidation;
// Both conversions REQUIRED: implementer must enforce same actual backing,
// canonical identity and valid lifecycle. No fallback/new actor/snapshot supplied.
public interface IRelatedActorIdentity
{
    ulong RequireLiveAddress(IPredicateActorImage actor);
    IPredicateActorImage RequireLiveActor(ulong address);
}
// Only replaces Resolve5FFB94, not remaining IValidationNative operations.
public sealed class RelatedValidationAdapter(RelatedObjectCore core, IRelatedActorIdentity identities)
{
    public IPredicateActorImage? Resolve5FFB94(IPredicateActorImage actor)
    {
        ulong address = identities.RequireLiveAddress(actor);
        ulong related = core.Resolve5FFB94(address);
        return related == 0 ? null : identities.RequireLiveActor(related);
    }
}
