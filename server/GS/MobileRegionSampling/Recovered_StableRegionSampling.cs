using Jianxia2.Server.GS.Lifecycle;

namespace Jianxia2.Server.GS.MobileRegionSampling;

/// <summary>NEW typed handoff from the existing lifecycle's accepted result.
/// This is not an original GS structure, wire field, clock or timer. Its frame
/// is diagnostic context, never a per-frame deduplication key.</summary>
public sealed class AcceptedCoreFrame
{
    private AcceptedCoreFrame(FrameContext context) => Context = context;
    public FrameContext Context { get; }

    /// <summary>NEW handoff from an actual ICoreWorldSet.MainLoop invocation.
    /// Retains the already incremented Core context; does not prove a recovered WorldSet prefix.</summary>
    public static AcceptedCoreFrame FromCoreStage(FrameContext context)
    {
        if (context.Frame < 1) throw new ArgumentOutOfRangeException(nameof(context));
        if (context.ElapsedMilliseconds < 0) throw new ArgumentOutOfRangeException(nameof(context));
        return new(context);
    }

    public static AcceptedCoreFrame From(CoreBreatheResult result, long elapsedMilliseconds)
    {
        if (!result.Advanced) throw new ArgumentException("A rejected core result is not an accepted-frame event", nameof(result));
        if (result.Frame < 1) throw new ArgumentOutOfRangeException(nameof(result), "Existing lifecycle accepted frames start at one");
        if (elapsedMilliseconds < 0) throw new ArgumentOutOfRangeException(nameof(elapsedMilliseconds));
        return new(new FrameContext(result.Frame, elapsedMilliseconds));
    }
}

/// <summary>Already normalized source sample, not mobile world units or a
/// complete object-create payload. HP is only the source's lossy byte ratio.</summary>
public readonly record struct ObjectSampleState(int NativeX, int NativeY,
    byte Direction64, int ActionState, byte HpRatio8);

/// <summary>Pure, externally supplied view at the source program point. The
/// first slice excludes source getter callbacks with side effects and expiry
/// producers. A full GS object layout is not reconstructed here.</summary>
public readonly record struct SourceSubjectState(
    int FlagsAt138,
    int AttributeC1,
    int CorpseCounter1358,
    int CorpseCounter135C,
    int BuilderState133C,
    ObjectSampleState Sample,
    int ExpiryFrame1840 = -1);

public sealed class StableSourceSubject
{
    public StableSourceSubject(uint sourceNpcId, int sourceTypeAt15C, Func<SourceSubjectState> readState)
    {
        if (sourceNpcId == 0) throw new ArgumentOutOfRangeException(nameof(sourceNpcId), "NEW narrow-domain identity must be nonzero");
        if (sourceTypeAt15C < 0 || sourceTypeAt15C is 4 or 14)
            throw new NotSupportedException("Only ordinary primary-list types are supported; type4 and type14 have different source paths");
        ArgumentNullException.ThrowIfNull(readState);
        SourceNpcId = sourceNpcId; SourceTypeAt15C = sourceTypeAt15C; ReadState = readState;
    }
    public uint SourceNpcId { get; }
    public int SourceTypeAt15C { get; }
    internal Func<SourceSubjectState> ReadState { get; }
}

/// <summary>Source ordinary receiver semantics. A negative link may still
/// produce a self send-intent: the mobile transport must validate delivery.
/// This is not a promise that such an intent can be delivered.</summary>
public readonly record struct SourceReceiver(int PlayerIndex, uint SourceNpcId, int Link, bool Flag4);

public readonly record struct ObjectSampleForRecipient(
    long SourceLogicFrame, int SourceRegionIndex, uint SourceNpcId,
    int RecipientPlayerIndex, int RecipientLink, ObjectSampleState Sample);

public sealed record RegionVisitResult(bool RegionVisited, int CursorBefore, int CursorAfter,
    int ActivationAfter, IReadOnlyList<ObjectSampleForRecipient> Samples, IReadOnlyList<uint> NpcUpdateOrder);

/// <summary>
/// Source-derived cursor and current-region ordinary receiver slice only.
/// Source: 6ce6a4 candidate6ce88b..6ce986 BEFORE NPC update6ce992;
/// 64a1ae broadcast gate and budget;6d1478 receiver gate/budget.
/// NEW restrictions: valid unique primary membership with explicit between-visit mutation; no expiry,
/// secondary list, objects, missiles, players' own update stage, auxiliary or
/// neighboring receivers; pure state readers; serialized nonreentrant calls.
/// The omitted stages must be empty for the modeled activation tail. This
/// class does not replace or claim equivalence to the complete RegionLoop.
/// </summary>
public sealed class StableCurrentRegionSampler
{
    private readonly List<StableSourceSubject> _subjects;
    private readonly List<SourceReceiver> _receivers;
    private bool _visiting;
    private StableSourceSubject? _updatingSubject;

    public StableCurrentRegionSampler(int regionIndex, int worldGate0C, int worldGate10,
        int activationValue, int initialSharedCursor,
        IEnumerable<StableSourceSubject> subjects,
        IEnumerable<SourceReceiver>? initialLinkedReceivers = null,
        bool hasNeighborReceivers = false, bool hasAuxiliaryReceivers = false,
        bool hasOtherRegionStages = false)
    {
        if (regionIndex < 0) throw new ArgumentOutOfRangeException(nameof(regionIndex));
        if (activationValue < 0) throw new NotSupportedException("Source negative activation is active; this narrow implementation explicitly rejects that domain");
        if (hasNeighborReceivers || hasAuxiliaryReceivers || hasOtherRegionStages)
            throw new NotSupportedException("Current-region ordinary receivers and empty omitted stages only; never approximate full AOI");
        ArgumentNullException.ThrowIfNull(subjects);
        _subjects = subjects.ToList();
        if (_subjects.Any(s => s is null)) throw new ArgumentException("Null subject", nameof(subjects));
        if (_subjects.Select(s => s.SourceNpcId).Distinct().Count() != _subjects.Count)
            throw new ArgumentException("Duplicate source identity is outside stable unique membership", nameof(subjects));
        int limit = checked(_subjects.Count * 2);
        if (initialSharedCursor < 0 || (limit == 0 ? initialSharedCursor != 0 : initialSharedCursor >= limit))
            throw new ArgumentOutOfRangeException(nameof(initialSharedCursor), "Provide a normal stable cursor; Ready never resets it");
        _receivers = initialLinkedReceivers?.ToList() ?? [];
        foreach (var r in _receivers) ValidateReceiver(r);
        if (_receivers.Select(r => r.PlayerIndex).Distinct().Count() != _receivers.Count)
            throw new ArgumentException("Duplicate linked receiver", nameof(initialLinkedReceivers));
        RegionIndex = regionIndex; WorldGate0C = worldGate0C; WorldGate10 = worldGate10;
        ActivationValue = activationValue; SharedCursor = initialSharedCursor;
    }

    public int RegionIndex { get; }
    public int WorldGate0C { get; }
    public int WorldGate10 { get; }
    public int ActivationValue { get; private set; }
    public int SharedCursor { get; private set; }
    public int LinkedReceiverCount => _receivers.Count;

    public int SubjectCount => _subjects.Count;
    // NEW inspection seam for bounded fast discovery. No cursor, receiver, activation or source state is mutated.
    public bool ContainsSubject(StableSourceSubject subject)=>_subjects.Any(s=>ReferenceEquals(s,subject));
    public bool IsEligibleForRecipient(StableSourceSubject subject,int playerIndex,int link)
    {
        if(WorldGate0C==-1||WorldGate10==-1||ActivationValue==0||!ContainsSubject(subject))return false;
        var state=subject.ReadState();ValidateState(state);if(!SampleStateEligible(state))return false;
        int budget=subject.SourceTypeAt15C==6?1024:100;
        foreach(var r in _receivers)
        {if(budget--<=0)break;if(r.PlayerIndex==playerIndex&&r.Link==link)return ReceiverEligible(r,subject);}
        return false;
    }
    private static bool ReceiverEligible(SourceReceiver receiver,StableSourceSubject subject)
        =>(receiver.Link>=0&&!receiver.Flag4)||receiver.SourceNpcId==subject.SourceNpcId;
    private static bool SampleStateEligible(SourceSubjectState state)
        =>(state.AttributeC1&2)==0&&((state.FlagsAt138&0x200)!=0||state.Sample.ActionState is not(5 or 6)||
            state.CorpseCounter1358<=0&&state.CorpseCounter135C<=0)&&state.BuilderState133C!=10;

    /// <summary>NEW bounded primary-list admission seam. Append never resets the
    /// shared cursor or receivers; the caller owns serialization and lifetime.</summary>
    public bool TryAddSubject(StableSourceSubject subject)
    {
        RequireBetweenVisits(); ArgumentNullException.ThrowIfNull(subject);
        if (_subjects.Count >= 1800 || _subjects.Any(s => s.SourceNpcId == subject.SourceNpcId)) return false;
        _subjects.Add(subject); return true;
    }
    /// <summary>Remove by exact object identity, not recycled numeric identity.
    /// Preserve the cursor's subject and parity when possible; when removing its
    /// current subject visit the successor at the same parity, wrapping at end.</summary>
    public bool TryRemoveSubject(StableSourceSubject subject)
    {
        RequireBetweenVisits();
        int index = _subjects.FindIndex(s => ReferenceEquals(s, subject));
        if (index < 0) return false;
        int ordinal = SharedCursor / 2, parity = SharedCursor & 1;
        _subjects.RemoveAt(index);
        if (_subjects.Count == 0) SharedCursor = 0;
        else
        {
            if (index < ordinal) ordinal--;
            if (ordinal >= _subjects.Count) ordinal = 0;
            SharedCursor = ordinal * 2 + parity;
        }
        return true;
    }

    /// <summary>Source current-region part of receiver attach and activation.
    /// Caller guarantees it is not linked in another region. The eight-neighbor
    /// updates are outside this explicitly current-region-only domain.</summary>
    public bool TryAttachReceiver(SourceReceiver receiver, bool alreadyLinkedElsewhere = false)
    {
        RequireBetweenVisits();
        if (receiver.PlayerIndex is < 1 or > 1799 || alreadyLinkedElsewhere ||
            _receivers.Any(r => r.PlayerIndex == receiver.PlayerIndex)) return false;
        ValidateReceiver(receiver);
        int nextActivation = ActivationValue <= 18 ? 19 : checked(ActivationValue + 1);
        _receivers.Add(receiver); ActivationValue = nextActivation;
        return true; // SharedCursor is deliberately untouched.
    }

    public bool TryDetachReceiver(int playerIndex)
    {
        RequireBetweenVisits();
        int index = _receivers.FindIndex(r => r.PlayerIndex == playerIndex);
        if (index < 0) return false;
        _receivers.RemoveAt(index);
        if (ActivationValue > 18) ActivationValue--;
        // At <=18 source reports a diagnostic, and does not decrement.
        // Diagnostics are not invented here; cursor is never reset.
        return true;
    }

    /// <summary>NEW explicit receiver state handoff between source visits.</summary>
    public bool TryUpdateReceiver(SourceReceiver receiver)
    {
        RequireBetweenVisits(); ValidateReceiver(receiver);
        int index = _receivers.FindIndex(r => r.PlayerIndex == receiver.PlayerIndex);
        if (index < 0) return false;
        _receivers[index] = receiver; return true;
    }

    /// <summary>Caller invokes once per actual source visit. Reusing the same
    /// accepted-frame object is allowed: GS does not deduplicate Player/Region
    /// semantic visits here. Callback exceptions propagate without rollback or
    /// retry; callbacks and this managed exception policy are NEW boundaries.</summary>
    public RegionVisitResult Visit(AcceptedCoreFrame frame,
        Action<ObjectSampleForRecipient> onSample,
        Action<StableSourceSubject, FrameContext> onNpcUpdate)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(onSample);
        ArgumentNullException.ThrowIfNull(onNpcUpdate);
        RequireBetweenVisits();
        int before = SharedCursor;
        if (WorldGate0C == -1 || WorldGate10 == -1 || ActivationValue == 0)
            return new(false, before, before, ActivationValue, Array.Empty<ObjectSampleForRecipient>(), Array.Empty<uint>());
        _visiting = true;
        var samples = new List<ObjectSampleForRecipient>();
        var updates = new List<uint>();
        try
        {
            for (int i = 0; i < _subjects.Count; i++)
            {
                var subject = _subjects[i];
                // NEW pure supplied view at this subject's visit, after any
                // earlier subject callback. Never pre-snapshot the whole list.
                var state = subject.ReadState(); ValidateState(state);
                if ((SharedCursor & 1) != 0 && SharedCursor / 2 == i)
                {
                    if (SampleStateEligible(state))
                    {
                        int budget = subject.SourceTypeAt15C == 6 ? 1024 : 100;
                        foreach (var receiver in _receivers)
                        {
                            if (budget <= 0) break;
                            bool gate = ReceiverEligible(receiver,subject);
                            if (gate)
                            {
                                var sample = new ObjectSampleForRecipient(frame.Context.Frame, RegionIndex,
                                    subject.SourceNpcId, receiver.PlayerIndex, receiver.Link, state.Sample);
                                samples.Add(sample);
                                onSample(sample); // Intentionally before this NPC's update.
                            }
                            budget--; // Filtered nodes consume budget too.
                        }
                    }
                }
                updates.Add(subject.SourceNpcId);
                _updatingSubject=subject;
                try { onNpcUpdate(subject, frame.Context); }
                finally { _updatingSubject=null; }
            }
            SharedCursor++;
            if (SharedCursor >= _subjects.Count * 2) SharedCursor = 0;
            // Remaining stages are explicitly empty in this bounded module.
            if (ActivationValue is >= 1 and <= 18) ActivationValue--;
            return new(true, before, SharedCursor, ActivationValue,
                samples.AsReadOnly(), updates.AsReadOnly());
        }
        finally { _visiting = false; }
    }

    /// <summary>64935a ->64844a ->6d1478 current-region command notification.
    /// Uses the actual linked list at the NPC update point; no cursor/sample gate.
    /// The constructor's admitted domain has no neighboring or auxiliary receivers.
    /// Every encountered node consumes the shared ordinary budget, including rejects.</summary>
    public void VisitOrdinaryCommandReceivers(StableSourceSubject subject,Action<SourceReceiver> onRecipient)
    {
        ArgumentNullException.ThrowIfNull(onRecipient);
        if(!_visiting||!ReferenceEquals(_updatingSubject,subject)||subject.SourceTypeAt15C!=0)
            throw new InvalidOperationException("ordinary_command_requires_current_npc_update");
        VisitCommandReceiverNodes(subject,onRecipient);
    }

    /// <summary>Player-root PC26 notification at5afa98. Same64844a ordinary
    /// budget100 and6d1478 receiver gate; no object-sample or cursor advancement.
    /// The caller must first resolve the actual Player and honor Player+5b20.
    /// sourceFlagsAt138 is the held-root observation at that event source point.
    /// Do not call the sampling reader here: it can reenter a busy authority.</summary>
    public void VisitPlayerCommandReceivers(StableSourceSubject subject,int sourceFlagsAt138,Action<SourceReceiver> onRecipient)
    {
        ArgumentNullException.ThrowIfNull(onRecipient);
        if(!_visiting||!ReferenceEquals(_updatingSubject,subject)||(sourceFlagsAt138&0x200)==0)
            throw new InvalidOperationException("player_command_requires_current_player_update");
        VisitCommandReceiverNodes(subject,onRecipient);
    }

    /// <summary>NEW mobile immediate-input handoff at the existing receive stage.
    /// Reuses the same source64844a/6d1478 list, budget and receiver predicate.
    /// Caller has resolved the actual Player and committed a changed direction.</summary>
    public void VisitImmediatePlayerCommandReceivers(StableSourceSubject subject,int sourceFlagsAt138,Action<SourceReceiver> onRecipient)
    {
        ArgumentNullException.ThrowIfNull(onRecipient);RequireBetweenVisits();
        if((sourceFlagsAt138&0x200)==0||!_subjects.Any(x=>ReferenceEquals(x,subject)))
            throw new InvalidOperationException("immediate_player_requires_actual_membership");
        VisitCommandReceiverNodes(subject,onRecipient);
    }

    private void VisitCommandReceiverNodes(StableSourceSubject subject,Action<SourceReceiver> onRecipient)
    {
        int budget=100;
        foreach(var receiver in _receivers)
        {
            if(budget<=0)break;
            bool allowed=(receiver.Link>=0&&!receiver.Flag4)||receiver.SourceNpcId==subject.SourceNpcId;
            if(allowed)onRecipient(receiver);
            budget--;
        }
    }

    private void RequireBetweenVisits()
    {
        if (_visiting) throw new InvalidOperationException("NEW stable-domain guard rejects reentry or receiver membership mutation during a visit");
    }
    private static void ValidateReceiver(SourceReceiver receiver)
    {
        if (receiver.PlayerIndex is < 1 or > 1799) throw new ArgumentOutOfRangeException(nameof(receiver), "Source receiver index must be1..1799");
        if (receiver.SourceNpcId == 0) throw new ArgumentOutOfRangeException(nameof(receiver), "NEW narrow-domain associated NPC must be nonzero");
    }
    private static void ValidateState(SourceSubjectState state)
    {
        if (state.ExpiryFrame1840 != -1) throw new NotSupportedException("Expiry/lifecycle removal is not implemented in this fixed-chain slice");
        if (state.Sample.Direction64 > 63) throw new NotSupportedException("Only the source64-direction normal domain is supported");
    }
}
