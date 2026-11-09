namespace Jianxia2.SourceComponents;
public sealed partial class ActivationRecord
{
    internal void CopyReplacement6164fa(ActivationRecord source)
    {
        // NEW safe memcpy domain, checked before native field writes would start.
        int count=unchecked((sbyte)source.Count34);
        if(count<0||count>20||source.items3C.Length<count*8||items3C.Length<160||ReferenceEquals(source,this))
            throw new NotSupportedException("Replacement requires distinct complete node payloads and signed count0..20.");
        skill18=source.Skill18;level1C=source.Level1C;Field20=source.Field20;
        identity24=source.Identity24;sourceIndex28=source.SourceIndex28;deadline2C=source.Deadline2C;
        Field30=source.Field30;Field31=source.Field31;Field32=source.Field32;Field33=source.Field33;
        count34=source.Count34;Field35=source.Field35;argument38=source.Argument38;
        Active36=source.Active36;field37=source.Field37;FlagDC=source.FlagDC;
        source.items3C.AsSpan(0,count*8).CopyTo(items3C);
        // Native copies only count*8: stale destination tail and linked identity remain.
    }
    internal void MarkReplacementTemporaryReleased()=>TemporaryReleased=true;
}
public sealed partial class HeldEffectActivation
{
    // Explicit reached60c1b9 AFTER matching/old33/40-cell/AF8/revoke/notification work.
    // Does not claim that these predecessor operations have been executed by this API.
    public NewRegistrationStop ContinueB58ReplacementReached60c1b9(ActivationRecord held,ActivationRecord incoming,
        int activateArgument,object? capturedSource,object? capturedTarget,
        Action<ActivationCall> apply70f8ae,Action<int> writeOwner9c0,
        Action<ActivationRecord> releaseVirtual8,Func<int,int> type5d7250)
        =>ReplacementCore(held,incoming,activateArgument,capturedSource,capturedTarget,apply70f8ae,writeOwner9c0,releaseVirtual8,type5d7250,null);
    // Reached60bea7 with the previously resolved target explicitly null. No40-cell/AF8 path.
    public NewRegistrationStop ReplaceNullTargetReached60bea7(ActivationRecord held,ActivationRecord incoming,
        int activateArgument,object? capturedSource,object? capturedTarget,
        Action<DeactivationCall> revoke710bfe,Action<ActivationCall> apply70f8ae,Action<int> writeOwner9c0,
        Action<ActivationRecord> releaseVirtual8,Func<int,int> type5d7250)
    {
        if(capturedTarget is not null)throw new NotSupportedException("Nonnull target requires actual overlapping40-field/AF8/notification predecessors.");
        ArgumentNullException.ThrowIfNull(revoke710bfe);
        return ReplacementCore(held,incoming,activateArgument,capturedSource,null,apply70f8ae,writeOwner9c0,releaseVirtual8,type5d7250,revoke710bfe);
    }
    private NewRegistrationStop ReplacementCore(ActivationRecord held,ActivationRecord incoming,
        int activateArgument,object? capturedSource,object? capturedTarget,
        Action<ActivationCall> apply70f8ae,Action<int> writeOwner9c0,
        Action<ActivationRecord> releaseVirtual8,Func<int,int> type5d7250,Action<DeactivationCall>? revoke710bfe)
    {
        if(busy||Faulted||!lists[(int)HeldEffectList.B58].Contains(held)||incoming.Owned||incoming.TemporaryReleased||incoming.ConstructionFaulted||incoming.SourceCaptureFaulted||incoming.RetiredByMutexRemoval)
            throw new InvalidOperationException("NEW live held B58 node and unpublished incoming required.");
        ArgumentNullException.ThrowIfNull(apply70f8ae);ArgumentNullException.ThrowIfNull(writeOwner9c0);
        ArgumentNullException.ThrowIfNull(releaseVirtual8);ArgumentNullException.ThrowIfNull(type5d7250);
        busy=true;
        try
        {
            if(revoke710bfe is not null)
            {
                writeOwner9c0(1);
                if(held.Active36!=0)
                {
                    held.Active36=0;
                    revoke710bfe(new(held,unchecked((sbyte)held.Count34),held.Skill18==incoming.Skill18?0:1,null,0));
                }
                _=type5d7250(held.Skill18); // still read before null-target notice gate
            }
            held.CopyReplacement6164fa(incoming);
            if(CD4!=0&&activateArgument!=0){held.Active36=1;apply70f8ae(new(held,capturedSource,unchecked((sbyte)held.Count34),1));}
            writeOwner9c0(0);
            releaseVirtual8(incoming);incoming.MarkReplacementTemporaryReleased();
            // Native rebinds its local incoming pointer to the old held identity; no BB8 write here.
            return type5d7250(held.Skill18)==25&&capturedTarget is not null
                ?NewRegistrationStop.NeedsType25Notification60c523:NewRegistrationStop.Returned60c601;
        }
        catch{Faulted=true;throw;}
        finally{busy=false;}
    }
}
