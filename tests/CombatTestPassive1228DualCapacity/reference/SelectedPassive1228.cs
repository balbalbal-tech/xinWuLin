using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.PassiveRegeneration1228;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// NEW isolated pure policy. No network, native-profile fabrication, timers, HP writes,
// publication or disk I/O. The future host must provide authenticated current observations,
// enforce the original NPC contact, and stage/save/replay before publishing any proposal.
public readonly record struct PassiveOwner(uint CharacterId, int Generation);
public sealed record PassiveContext(PassiveOwner Owner, string MapEpoch, int Map,
    int Level, int Sect, int Route, int Learned1228, bool PrerequisiteKnown,
    int WeaponType, int Hp, int MaxHp, long ActorRevision, long PlayerRevision,
    long CombatReceiptCount, bool Online);
public sealed record PassiveSelection(string OperationId, int SkillId, int SkillLevel,
    long ExpectedSequence, long ExpectedActorRevision, long ExpectedPlayerRevision,
    long ExpectedCombatReceiptCount);
public sealed record PassiveSelectionReceipt(string OperationId, string Digest,
    PassiveSelectionReceipt? Previous);
public sealed record PassiveState(string PolicyId, PassiveContext Context, bool Selected,
    bool Retired, long Sequence, long LastFrame, long LastTickFrame,
    PassiveSelectionReceipt? SelectionReceipts);
public enum PassiveBoundaryKind { Move, Cast, Equip, Unequip, UsePotion, TravelOut, TravelReturn, Disconnect, Reconnect, Retire }
// An external boundary is NOT independently authenticated/replayed by this pure unit.
// The real host must join it to its actual Saved command/movement/session journal.
public sealed record PassiveBoundary(PassiveBoundaryKind Kind, PassiveContext Before, PassiveContext After);
public sealed record PassiveTick(int PointContribution, int PercentContribution, int PercentDelta,
    int HpBefore, int AfterPoint, int AfterPercent, int HpAfter, int ActualHeal, string Reason);
public sealed record PassiveEntry(long Sequence, long Frame, long AfterCombatReceiptCount,
    long SkippedDueThroughFrame, string Kind, PassiveOwner Caller, string ExpectedEpoch, PassiveSelection? Selection,
    PassiveBoundary? Boundary, PassiveTick? Tick, string BeforeDigest, string AfterDigest);
public sealed record PassiveProposal(PassiveState State, PassiveEntry? Entry, bool Replay);
public sealed class PassivePolicyFailure(string code) : InvalidOperationException(code)
{ public string Code { get; } = code; }

public static class SelectedPassive1228
{
    public const string PolicyId = "new-gs105-selected-passive1228-lv1-v1";
    public const int PeriodFrames = 180, MaximumEntries = 256, TerminalReserve = 4,
        NormalEntryLimit = MaximumEntries-TerminalReserve, MaximumSelections = 16;
    public const string SourceLuaSha256 = "42941014c7df51ea1dd876fae8cf114875cb291d5c618cf2c6ca45f5bfc6a621";
    public static PassiveState Begin(PassiveContext context, long savedFrame = 0)
    {
        ContextValid(context); Need(savedFrame >= 0 && savedFrame < long.MaxValue-PeriodFrames, "frame_domain");
        Need(context.Map == 100 && context.Online, "fresh_town_required");
        return new(PolicyId, context, false, false, 0, savedFrame, -1, null);
    }
    public static string Digest(PassiveState state) => Hash(state);
    private static string Hash<T>(T value) => Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(value))).ToLowerInvariant();
    private static void Need([DoesNotReturnIf(false)] bool condition, string code) { if (!condition) throw new PassivePolicyFailure(code); }
    private static void ContextValid(PassiveContext c)
    {
        Need(c is not null && c.Owner.CharacterId > 0 && c.Owner.Generation > 0, "owner_domain");
        Need(c.Map is 100 or 105 && !string.IsNullOrWhiteSpace(c.MapEpoch) && c.MapEpoch.Length <= 64, "map_domain");
        Need(c.Level == 60 && c.Sect == 0 && c.Route == 0 && c.Learned1228 is 0 or 1, "explicit_test_profile");
        Need(c.WeaponType is >= -1 and <= 14 && c.MaxHp == 3000 && c.Hp >= 0 && c.Hp <= c.MaxHp, "hp_or_weapon_domain");
        Need(c.ActorRevision > 0 && c.PlayerRevision > 0 && c.ActorRevision < long.MaxValue-1 &&
            c.PlayerRevision < long.MaxValue-1 && c.CombatReceiptCount >= 0, "revision_domain");
    }
    private static void Validate(PassiveState s)
    {
        Need(s is not null && s.PolicyId == PolicyId, "policy_version"); ContextValid(s.Context);
        Need(s.Sequence >= 0 && s.Sequence <= MaximumEntries && s.LastFrame >= 0 &&
            s.LastFrame < long.MaxValue-PeriodFrames && s.LastTickFrame <= s.LastFrame &&
            (s.LastTickFrame == -1 || s.LastTickFrame > 0 && s.LastTickFrame % PeriodFrames == 0), "state_domain");
        Need(!s.Retired || !s.Selected, "retired_selection");
        Need(s.Sequence<=NormalEntryLimit || s.Retired,"terminal_reserve_state");
        int count=0; HashSet<string> ids=[];
        for (var r=s.SelectionReceipts;r is not null;r=r.Previous)
        { Need(++count<=MaximumSelections && Id(r.OperationId) && ids.Add(r.OperationId) && r.Digest.Length==64 && r.Digest.All(char.IsAsciiHexDigit), "selection_receipts"); }
        Need(!s.Selected || count>0 && s.Context.Learned1228==1 && s.Context.PrerequisiteKnown, "selected_source_admission");
    }
    private static bool Id(string value) => value is {Length:32} && value.All(c=>char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    private static void Own(PassiveState s, PassiveOwner caller, string epoch, bool allowRetired=false)
    {
        Validate(s); Need((!s.Retired || allowRetired) && caller==s.Context.Owner && epoch==s.Context.MapEpoch, "stale_owner_or_epoch");
    }
    public static long NextTickFrame(PassiveState s) { Validate(s); return checked((s.LastFrame/PeriodFrames+1)*PeriodFrames); }
    private static void FrameForCommand(PassiveState s,long frame)
    {
        Need(frame>=s.LastFrame && frame<long.MaxValue-PeriodFrames,"frame_rewind");
        Need(frame<NextTickFrame(s),"due_tick_must_precede_command");
    }
    public static string ActiveReason(PassiveState s)
    {
        Validate(s);
        if(s.Retired)return "retired";
        if(!s.Selected)return "not_selected";
        if(s.Sequence>=NormalEntryLimit)return "journal_capacity";
        if(!s.Context.Online)return "offline";
        if(s.Context.Map!=105)return "field105_required";
        if(s.Context.Hp<=0)return "dead";
        if(s.Context.WeaponType!=12)return "flute_type12_required";
        return "";
    }
    public static PassiveProposal Select(PassiveState s,PassiveOwner caller,string epoch,PassiveSelection q,long frame)
    {
        Own(s,caller,epoch); Need(q is not null && Id(q.OperationId),"selection_request");
        string digest=Hash(q);
        for(var r=s.SelectionReceipts;r is not null;r=r.Previous)
            if(r.OperationId==q.OperationId) { Need(r.Digest==digest,"selection_operation_conflict"); return new(s,null,true); }
        Need(s.Sequence<NormalEntryLimit,"normal_budget_reserved");
        FrameForCommand(s,frame);
        Need(q.SkillId==1228 && q.SkillLevel==1,"unregistered_passive_or_level");
        var c=s.Context;
        Need(c.Map==100 && c.Online && c.Hp>0 && c.Learned1228==1 && c.PrerequisiteKnown,"selection_source_gate");
        Need(q.ExpectedSequence==s.Sequence && q.ExpectedActorRevision==c.ActorRevision && q.ExpectedPlayerRevision==c.PlayerRevision &&
            q.ExpectedCombatReceiptCount==c.CombatReceiptCount,"selection_revision_stale");
        Need(!s.Selected,"one_selected_passive");
        var after=s with {Selected=true,Sequence=checked(s.Sequence+1),LastFrame=frame,
            Context=c with {ActorRevision=checked(c.ActorRevision+1),PlayerRevision=checked(c.PlayerRevision+1)},
            SelectionReceipts=new(q.OperationId,digest,s.SelectionReceipts)};
        return Finish(s,after,caller,epoch,"select",q,null,null);
    }
    public static PassiveProposal ObserveBoundary(PassiveState s,PassiveOwner caller,string epoch,PassiveBoundary b,long frame)
    {
        Own(s,caller,epoch,allowRetired:true);
        Need(b is not null && Enum.IsDefined(b.Kind) && b.Before==s.Context,"boundary_before");
        bool terminal=b.Kind is PassiveBoundaryKind.TravelReturn or PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire;
        if(s.Retired && (b.Kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire))
            return new(s,null,true); // Passive component is already safely terminal; no new journal work.
        Need(!s.Retired || b.Kind==PassiveBoundaryKind.TravelReturn,"stale_owner_or_epoch");
        Need(s.Sequence<NormalEntryLimit || terminal,"normal_budget_reserved");
        // Offline gaps are not replayed as ticks. Safety invalidation and a reserved
        // normal return can skip uncommitted due periods, explicitly journaled.
        bool skipDue=b.Kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire ||
            b.Kind==PassiveBoundaryKind.TravelReturn && (s.Retired || s.Sequence>=NormalEntryLimit);
        if(skipDue) Need(frame>=s.LastFrame && frame<long.MaxValue-PeriodFrames,"frame_rewind");
        else FrameForCommand(s,frame);
        ContextValid(b.After);
        var a=b.Before;var n=b.After;
        Need(n.Owner==a.Owner && n.Level==a.Level && n.Sect==a.Sect && n.Route==a.Route && n.Learned1228==a.Learned1228 &&
            n.PrerequisiteKnown==a.PrerequisiteKnown && n.MaxHp==a.MaxHp,"boundary_immutable_identity");
        bool command=b.Kind is PassiveBoundaryKind.Cast or PassiveBoundaryKind.Equip or PassiveBoundaryKind.Unequip or
            PassiveBoundaryKind.UsePotion or PassiveBoundaryKind.TravelOut or PassiveBoundaryKind.TravelReturn;
        Need(n.CombatReceiptCount==a.CombatReceiptCount+(command?1:0),"boundary_receipt_anchor");
        Need(n.ActorRevision>=a.ActorRevision && n.PlayerRevision>=a.PlayerRevision &&
            (!command || n.ActorRevision>a.ActorRevision && n.PlayerRevision>a.PlayerRevision),"boundary_revision_order");
        Need(b.Kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire ||
            s.Retired && b.Kind==PassiveBoundaryKind.TravelReturn || n.Online==a.Online,"boundary_online_change");
        if(b.Kind is not (PassiveBoundaryKind.TravelOut or PassiveBoundaryKind.TravelReturn))
            Need(n.Map==a.Map && n.MapEpoch==a.MapEpoch,"boundary_map_change");
        if(b.Kind is not (PassiveBoundaryKind.Equip or PassiveBoundaryKind.Unequip))Need(n.WeaponType==a.WeaponType,"boundary_weapon_change");
        if(b.Kind is not (PassiveBoundaryKind.Cast or PassiveBoundaryKind.UsePotion or PassiveBoundaryKind.TravelReturn))Need(n.Hp==a.Hp,"boundary_hp_change");
        switch(b.Kind)
        {
            case PassiveBoundaryKind.Cast: Need(a.Map==105 && a.Hp>0 && n.Hp<=a.Hp,"cast_hp_boundary"); break;
            case PassiveBoundaryKind.UsePotion: Need(a.Hp>0 && n.Hp>=a.Hp,"potion_hp_boundary"); break;
            case PassiveBoundaryKind.Equip: Need(n.WeaponType>=0,"equip_weapon_boundary"); break;
            case PassiveBoundaryKind.Unequip: Need(n.WeaponType==-1,"unequip_weapon_boundary"); break;
            case PassiveBoundaryKind.TravelOut: Need(a.Map==100 && n.Map==105 && a.Hp>0 && n.MapEpoch!=a.MapEpoch,"departure_boundary"); break;
            case PassiveBoundaryKind.TravelReturn: Need(a.Map==105 && n.Map==100 && n.Hp==n.MaxHp && n.MapEpoch!=a.MapEpoch,"return_boundary"); break;
            case PassiveBoundaryKind.Disconnect: Need(a.Online && !n.Online,"disconnect_boundary"); break;
            case PassiveBoundaryKind.Reconnect: Need(!a.Online && n.Online,"reconnect_boundary"); break;
            case PassiveBoundaryKind.Retire: Need(!n.Online,"retire_boundary"); break;
        }
        bool retire=s.Retired || b.Kind==PassiveBoundaryKind.Retire || s.Sequence>=NormalEntryLimit;
        var after=s with {Context=n,Sequence=checked(s.Sequence+1),LastFrame=frame,
            Selected=s.Selected && !retire && b.Kind!=PassiveBoundaryKind.TravelReturn,Retired=retire};
        return Finish(s,after,caller,epoch,"boundary",null,b,null);
    }
    public static PassiveProposal Tick(PassiveState s,PassiveOwner caller,string epoch,long frame)
    {
        Own(s,caller,epoch);
        if(frame==s.LastTickFrame)return new(s,null,true);
        Need(s.Sequence<NormalEntryLimit,"normal_budget_reserved");
        Need(s.Context.Online,"offline_tick_forbidden");
        Need(frame==NextTickFrame(s),"tick_order_or_duplicate_history");
        string reason=ActiveReason(s);var c=s.Context;int point=0,percent=0,delta=0,afterPoint=c.Hp,afterPercent=c.Hp,hp=c.Hp;
        if(reason.Length==0)
        {
            var values=Recovered_RegenerationMath.SourceValues(1);point=values.Point;percent=values.Percent;
            delta=Recovered_RegenerationMath.SourcePercentDelta(c.MaxHp,percent);
            if(c.Hp==c.MaxHp)reason="full_hp_no_heal";
            else {afterPoint=Recovered_RegenerationMath.SourceSaturatingAdd(c.Hp,point);
                afterPercent=Recovered_RegenerationMath.SourceSaturatingAdd(afterPoint,delta);hp=Math.Min(c.MaxHp,afterPercent);}
        }
        var tick=new PassiveTick(point,percent,delta,c.Hp,afterPoint,afterPercent,hp,hp-c.Hp,reason);
        var after=s with {Sequence=checked(s.Sequence+1),LastFrame=frame,LastTickFrame=frame,
            Context=hp==c.Hp?c:c with {Hp=hp,ActorRevision=checked(c.ActorRevision+1),PlayerRevision=checked(c.PlayerRevision+1)}};
        return Finish(s,after,caller,epoch,"tick",null,null,tick);
    }
    private static PassiveProposal Finish(PassiveState before,PassiveState after,PassiveOwner caller,string epoch,string kind,
        PassiveSelection? selection,PassiveBoundary? boundary,PassiveTick? tick)
    {
        Need(after.Sequence<=MaximumEntries,"journal_capacity");Validate(after);
        bool skippedBoundary=boundary?.Kind is PassiveBoundaryKind.Disconnect or PassiveBoundaryKind.Reconnect or PassiveBoundaryKind.Retire ||
            boundary?.Kind==PassiveBoundaryKind.TravelReturn && (before.Retired || before.Sequence>=NormalEntryLimit);
        long skipped=skippedBoundary && after.LastFrame>=NextTickFrame(before)
            ? after.LastFrame-after.LastFrame%PeriodFrames : -1;
        var entry=new PassiveEntry(after.Sequence,after.LastFrame,before.Context.CombatReceiptCount,skipped,kind,caller,epoch,
            selection,boundary,tick,Digest(before),Digest(after));
        return new(after,entry,false);
    }
    public static PassiveState Replay(PassiveState initial,IReadOnlyList<PassiveEntry> entries,
        Func<PassiveBoundary,bool> verifyExternalBoundary)
    {
        ArgumentNullException.ThrowIfNull(verifyExternalBoundary);Validate(initial);
        Need(entries is not null && entries.Count<=MaximumEntries,"journal_capacity");var state=initial;
        foreach(var entry in entries)
        {
            Need(entry is not null && entry.Sequence==state.Sequence+1 && entry.BeforeDigest==Digest(state) &&
                entry.AfterCombatReceiptCount==state.Context.CombatReceiptCount,"journal_order_or_before");
            PassiveProposal next;
            if(entry.Kind=="select")
            {Need(entry.Selection is not null && entry.Boundary is null && entry.Tick is null,"journal_select_shape");next=Select(state,entry.Caller,entry.ExpectedEpoch,entry.Selection!,entry.Frame);}
            else if(entry.Kind=="boundary")
            {Need(entry.Boundary is not null && entry.Selection is null && entry.Tick is null && verifyExternalBoundary(entry.Boundary),"external_boundary_not_verified");next=ObserveBoundary(state,entry.Caller,entry.ExpectedEpoch,entry.Boundary!,entry.Frame);}
            else if(entry.Kind=="tick")
            {Need(entry.Selection is null && entry.Boundary is null && entry.Tick is not null,"journal_tick_shape");next=Tick(state,entry.Caller,entry.ExpectedEpoch,entry.Frame);}
            else throw new PassivePolicyFailure("journal_kind");
            Need(!next.Replay && next.Entry==entry,"journal_recomputation_mismatch");state=next.State;
        }
        return state;
    }
}

// Pure monotonic test-policy clock. Original-runtime integration must consume the
// accepted CombatSharedFrames producer instead; this class does not prove GS clock parity.
public sealed class PassiveAcceptedClock
{
    private readonly TimeProvider time; private readonly long origin, epoch; private long last;
    public PassiveAcceptedClock(TimeProvider time,long savedFrame)
    {ArgumentNullException.ThrowIfNull(time);if(savedFrame<0)throw new ArgumentOutOfRangeException(nameof(savedFrame));this.time=time;origin=time.GetTimestamp();epoch=last=savedFrame;}
    public long Observe()
    {
        long ticks=time.GetElapsedTime(origin,time.GetTimestamp()).Ticks;
        if(ticks<0)throw new PassivePolicyFailure("clock_rewind");
        long frame=checked(epoch+(ticks/TimeSpan.TicksPerSecond)*18+(ticks%TimeSpan.TicksPerSecond)*18/TimeSpan.TicksPerSecond);
        if(frame<last)throw new PassivePolicyFailure("clock_rewind");last=frame;return frame;
    }
}
