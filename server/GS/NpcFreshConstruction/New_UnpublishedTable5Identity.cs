namespace Jianxia2.Server.GS.Actors;
public sealed partial class Recovered_NpcFreshConstruction
{
    private NewSourceTable5TemplateCapability? newTable5Template;
    /// <summary>NEW narrow template application before claim/publication. This writes
    /// only1380 from an actual original-row producer. No arbitrary numeric key import.</summary>
    internal void NewInitializeUnpublishedTable5Identity(NewSourceTable5TemplateCapability template)
    {
        ArgumentNullException.ThrowIfNull(template);
        lock(NewSerialGate)
        {
            NewAssertUnclaimed();
            if(!NewSourceTable5TemplateCapability.IsCanonical(template) || newTable5Template is not null || !mobileInitialized ||
                CurrentKindAt15c!=0 || CurrentIdentityAt08==0 || CurrentIndexAt0c<=0 || CurrentFrameStampAt18e8!=0 ||
                queue.OwnedRawQueue.Count!=0 || !ReferenceEquals(CurrentOwnerAt118,this) ||
                ReadKnownDword(0x14d0)!=(uint)template.HpRecoveryFlag14D0 || !IsKnownNull(0xfa0) || !IsKnownNull(0xfa8))
                throw new InvalidOperationException("Canonical source capability and unused unclaimed ordinary root required.");
            // The source fresh constructor leaves1380 unknown. Never overwrite an
            // earlier original/foreign template identity, even if the number matches.
            for(int i=0;i<4;i++)if(ReadCurrent(0x1380+i).IsKnown)throw new InvalidOperationException("Original template identity already established.");
            uint key=template.OriginalTemplateKey1380;
            for(int i=0;i<4;i++)WriteCurrent(0x1380+i,new(0x1380+i,true,unchecked((byte)(key>>(8*i))),null,null)); //5ad46a
            newTable5Template=template;
        }
    }
    public NewSourceTable5TemplateCapability? NewReadAppliedTable5Capability()
    { lock(NewSerialGate){RequireLive();return newTable5Template;} }
}
