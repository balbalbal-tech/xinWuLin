using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.ActiveAiOwnership;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewOrdinaryNpcRuntime
{
    /// <summary>NEW explicit finite native profile. The original capability produces1380
    /// and14d0; existing construction/claim precedes typed AI installation. Caller-supplied
    /// position and bounded HP remain NEW practice data, not a complete original template.
    /// No Host spawn factory, client model or scene admission calls this automatically.</summary>
    public static NewOrdinaryNpcRuntime NewCreateWithOriginalTable5(NewSourceTable5TemplateCapability template,
        Recovered_Table5RegistryOwner registry,uint sourceId,object regionOwner,int nativeX,int nativeY,sbyte direction,
        int hp=100,int maxHp=100)
    {
        ArgumentNullException.ThrowIfNull(template);ArgumentNullException.ThrowIfNull(registry);
        if(!NewSourceTable5TemplateCapability.IsCanonical(template) || registry.LookupSlot3At4F2EEE() is not{} handle || handle.IsReleased)
            throw new InvalidOperationException("Canonical table5 source capability and live registry required.");
        return new(sourceId,template.HpRecoveryFlag14D0,regionOwner,nativeX,nativeY,direction,hp,maxHp,
            null,null,null,null,null,false,template,registry);
    }
}
