namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // Immutable capability declaration, not proof that a suffix ran. The result
    // reports execution separately. Legacy independent registries may be unbound.
    public bool HasQueuedSourceSuffixProvider=>readSaveOwnerFrame is not null;
}
