using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Client.Networking.OrdinaryObjects;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using Godot;

return Jianxia2.Client.Business.BusinessMain.Run(args);

// Whole production partial is compiled separately. Every surrounding type here
// is a controlled managed double, not a real Godot node, network owner or server.
namespace Godot
{
    public readonly record struct Vector2(float X, float Y);
    public enum Key { Escape }
    public enum MouseButton { Left }
    public class InputEvent { }
    public sealed class InputEventKey : InputEvent { public bool Pressed { get; set; } public Key Keycode { get; set; } }
    public sealed class InputEventMouseButton : InputEvent
    { public bool Pressed { get; set; } public MouseButton ButtonIndex { get; set; } public Vector2 Position { get; set; } }
}
namespace Jianxia2.Shared { public sealed class FixtureNamespaceMarker { } }
namespace Jianxia2.MobileWorldProtocol
{
    public readonly record struct ObjGuid(uint Uid, int TypeId)
    { public static ObjGuid Create(uint uid, int type) => new(uid, type); }
    public sealed record OrdinaryCombatTargetState(uint TargetUid, long CreationGeneration);
    public sealed record OrdinaryCombatState
    {
        public string RequestId { get; init; } = "same-request";
        public long ActorRevision { get; init; } = 3;
        public long PlayerRevision { get; init; } = 4;
        public int Generation { get; init; } = 1;
        public long? TargetCreationGeneration { get; init; } = 7;
        public IReadOnlyList<OrdinaryCombatTargetState>? Targets { get; init; }
    }
}
namespace Jianxia2.Client.World
{
    public static class OrdinaryAssetContract { public const string Creature1183 = "fixture-creature-1183"; }
}
namespace Jianxia2.Client.Networking.OrdinaryObjects
{
    public sealed class FixtureUnit { public bool IsDead { get; set; } = true; }
    public sealed class FixtureBody { public FixtureUnit Unit { get; } = new(); }
    public sealed class FixtureObjectSnapshot { public FixtureBody Body { get; } = new(); }
    public sealed class New_OrdinaryObject
    {
        public ObjGuid Guid { get; init; } = ObjGuid.Create(28732, 10);
        public object CreationIdentity { get; set; } = new();
        public object DeathIdentity { get; set; } = new();
        public FixtureObjectSnapshot State { get; } = new();
        public FixtureObjectSnapshot Snapshot() => State;
    }
    public sealed record New_OrdinaryRenderProjection(ObjGuid Guid, string Asset, string Name, long? Health64, long? MaximumHealth64);
    public sealed class New_OrdinaryRenderScope
    {
        public New_OrdinaryObject? CurrentEntry { get; set; }
        public bool Current(New_OrdinaryObject entry) => ReferenceEquals(CurrentEntry, entry);
        public New_OrdinaryRenderProjection Project(New_OrdinaryObject entry) => new(entry.Guid, OrdinaryAssetContract.Creature1183, "controlled corpse", 1, 144);
    }
}
namespace Jianxia2.Client.Networking.MobileBootstrap
{
    public enum MobileCombatPracticeLoadState { Unknown, Loading, Ready, Error }
    public sealed record MobileCombatPracticeSnapshot(MobileCombatPracticeLoadState State, OrdinaryCombatState? Lesson, string Error);
    public sealed class MobileBootstrapClient
    {
        public New_OrdinaryRenderScope? OrdinaryScope { get; set; }
        public bool EnableGsNpcHealthV2 { get; init; }
        public bool EnableCombatDensity { get; init; }
        public bool EnableCombatField { get; init; }
        public bool Eligible { get; set; } = true;
        public bool Pending { get; private set; }
        public int QueryCount { get; private set; }
        public int SubmitCount { get; private set; }
        public List<string> Trace { get; } = new();
        public MobileCombatPracticeSnapshot CombatPractice { get; set; } = new(MobileCombatPracticeLoadState.Unknown, null, "");
        public bool CanRebuildCombatPractice(New_OrdinaryObject entry) => Eligible && !Pending && CombatPractice.State == MobileCombatPracticeLoadState.Ready && CombatPractice.Lesson is not null && OrdinaryScope?.Current(entry) == true && entry.Snapshot().Body.Unit.IsDead;
        public bool TryRequestCombatPracticeState()
        {
            if (Pending) return false;
            QueryCount++; Pending = true; Trace.Add("query");
            CombatPractice = CombatPractice with { State = MobileCombatPracticeLoadState.Loading, Error = "" };
            return true;
        }
        public void SupplyControlledReply(OrdinaryCombatState lesson)
        { Pending = false; CombatPractice = new(MobileCombatPracticeLoadState.Ready, lesson, ""); Trace.Add("supplied-reply"); }
        public bool TryRebuildCombatPractice(New_OrdinaryObject entry)
        {
            if (!CanRebuildCombatPractice(entry)) return false;
            SubmitCount++; Pending = true; Trace.Add("submit");
            CombatPractice = CombatPractice with { State = MobileCombatPracticeLoadState.Loading, Error = "" };
            return true;
        }
    }
}
namespace Jianxia2.Client.Business
{
    public sealed class SourceClickGesture
    {
        public void Cancel() { }
        public void Observe(InputEvent input, object transform) { }
        public void Begin(InputEventMouseButton input, object transform) { }
        public bool TryRelease(InputEventMouseButton input) => false;
        public static bool IsPointerOverGui(FixtureViewport viewport, Vector2 position) => false;
    }
    public sealed class FixtureViewport
    { public object GetScreenTransform() => this; public void SetInputAsHandled() { } }
    public sealed class FixtureAdventure
    { public New_OrdinaryObject? PickMobileNpc(Vector2 position, bool current) => null; public void ClearMobileNpcVisualSelection() { } }
    public sealed record RenderCall(MobileCombatPracticeSnapshot Snapshot, object Token, New_OrdinaryRenderProjection Projection, long? Generation, bool QueryQueued, bool CanRebuild, Func<bool> Rebuild, Action Close);
    public sealed class FixtureUi
    {
        public bool MobileCombatRebuildOpen { get; private set; }
        public bool ModalOpen => MobileCombatRebuildOpen;
        public object? CurrentToken { get; private set; }
        public List<RenderCall> Calls { get; } = new();
        public List<string> Errors { get; } = new();
        public bool MobileCombatRebuildCurrent(object token) => MobileCombatRebuildOpen && ReferenceEquals(CurrentToken, token);
        public void CloseMobileCombatRebuild() { MobileCombatRebuildOpen = false; CurrentToken = null; }
        public void ShowMobileCombatRebuildError(string text) => Errors.Add(text);
        public void ShowMobileCombatRebuild(MobileCombatPracticeSnapshot snapshot, object token, New_OrdinaryRenderProjection projection, long? generation, bool queryQueued, bool canRebuild, Func<bool> rebuild, Action close)
        { MobileCombatRebuildOpen = true; CurrentToken = token; Calls.Add(new(snapshot, token, projection, generation, queryQueued, canRebuild, rebuild, close)); }
    }
    public partial class BusinessMain
    {
        private FixtureUi _ui = new();
        private readonly FixtureAdventure _adventure = new();
        private MobileBootstrapClient? _mobile;
        private object? _mobileNpcChosen, _mobileNpcChosenDeath;
        private bool MobileCombatInputReady => _mobile is not null;
        private readonly FixtureViewport _viewport = new();
        private FixtureViewport GetViewport() => _viewport;
        private bool MobileCombatOwnerCurrent(MobileBootstrapClient owner) => ReferenceEquals(_mobile, owner);
        private static bool MobileCombatPracticeTarget(MobileBootstrapClient owner, New_OrdinaryRenderScope scope, New_OrdinaryObject entry) => ReferenceEquals(owner.OrdinaryScope, scope) && scope.Current(entry);
        private void ClearMobileCombatTarget() { }
        private void CancelMobileNpcInput() { }
        private void CancelMobileNpcApproach() { }
        private void ClearMobileRemotePlayerSelection() { }
        private sealed record MobileCombatSelection(MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope, New_OrdinaryObject Entry, object Creation);
        private sealed record Fixture(BusinessMain Main, MobileBootstrapClient Owner, New_OrdinaryRenderScope Scope, New_OrdinaryObject Entry, OrdinaryCombatState Lesson);
        private static Fixture Ready()
        {
            var entry = new New_OrdinaryObject();
            var scope = new New_OrdinaryRenderScope { CurrentEntry = entry };
            var owner = new MobileBootstrapClient { OrdinaryScope = scope };
            var b = new BusinessMain { _mobile = owner };
            b.OpenMobileCombatRebuild(new(owner, scope, entry, entry.CreationIdentity, entry.DeathIdentity));
            var lesson = new OrdinaryCombatState(); owner.SupplyControlledReply(lesson); b.ProcessMobileCombatRebuild();
            return new(b, owner, scope, entry, lesson);
        }
        private static RenderCall Current(Fixture f) => f.Main._ui.Calls[^1];
        private static int _checks;
        private static void Check(bool ok, string label)
        { if (!ok) throw new InvalidOperationException("FAIL " + label); _checks++; Console.WriteLine("CHECK REBUILD_SNAPSHOT " + label); }
        private static object? RenderedState(BusinessMain b) => typeof(BusinessMain).GetField("_mobileCombatRebuildRenderedState", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)?.GetValue(b);
        internal static int Run(string[] args)
        {
            if (args.Length == 1 && args[0] == "--baseline-negative")
            {
                var f = Ready(); var a = Current(f); int count = f.Main._ui.Calls.Count;
                f.Owner.SupplyControlledReply(f.Lesson with { }); f.Main.ProcessMobileCombatRebuild();
                Check(f.Main._ui.Calls.Count == count && ReferenceEquals(Current(f).Token, a.Token) && !a.Rebuild() && f.Owner.SubmitCount == 0, "original_same_signature_replacement_retains_rejecting_callback");
                Console.WriteLine("BASELINE_EXPECTED_GAP REBUILD_SNAPSHOT 1"); return 0;
            }
            if (args.Length != 0) throw new ArgumentException("no arguments, or --baseline-negative with original source");
            {
                var f = Ready(); var a = Current(f); int count = f.Main._ui.Calls.Count;
                f.Main.ProcessMobileCombatRebuild();
                Check(a.CanRebuild && a.QueryQueued && a.Generation == 7 && ReferenceEquals(a.Snapshot.Lesson, f.Lesson), "ready_arguments_bind_supplied_lesson");
                Check(f.Main._ui.Calls.Count == count && ReferenceEquals(Current(f).Token, a.Token) && f.Owner.SubmitCount == 0, "same_reference_same_signature_is_memoized");
            }
            {
                var f = Ready(); var a = Current(f); int count = f.Main._ui.Calls.Count; var replacement = f.Lesson with { };
                f.Owner.SupplyControlledReply(replacement); f.Main.ProcessMobileCombatRebuild(); var b = Current(f);
                Check(f.Main._ui.Calls.Count == count + 1 && !ReferenceEquals(a.Token, b.Token) && ReferenceEquals(b.Snapshot.Lesson, replacement) && b.CanRebuild, "equal_signature_new_reference_rebinds");
                Check(!a.Rebuild() && f.Owner.SubmitCount == 0, "retained_old_callback_rejects_after_rebind");
                Check(b.Rebuild() && f.Owner.SubmitCount == 1 && f.Owner.Trace[^1] == "submit", "new_current_callback_submits_once");
            }
            {
                var f = Ready(); var a = Current(f); int count = f.Main._ui.Calls.Count;
                f.Owner.SupplyControlledReply(f.Lesson with { });
                Check(!a.Rebuild() && f.Owner.SubmitCount == 0 && f.Main._ui.Calls.Count == count, "replacement_before_render_fails_closed");
                f.Main.ProcessMobileCombatRebuild();
                Check(Current(f).Rebuild() && f.Owner.SubmitCount == 1, "next_render_restores_only_current_action");
            }
            {
                var f = Ready(); var a = Current(f); int count = f.Main._ui.Calls.Count;
                f.Owner.CombatPractice = new(MobileCombatPracticeLoadState.Error, f.Lesson, "controlled-error-a"); f.Main.ProcessMobileCombatRebuild(); var error = Current(f);
                Check(f.Main._ui.Calls.Count == count + 1 && ReferenceEquals(error.Snapshot.Lesson, f.Lesson) && !error.CanRebuild && error.Snapshot.Error == "controlled-error-a", "same_lesson_error_state_rerenders");
                Check(!a.Rebuild() && !error.Rebuild() && f.Owner.SubmitCount == 0, "error_state_callbacks_cannot_submit");
                f.Owner.CombatPractice = f.Owner.CombatPractice with { Error = "controlled-error-b" }; f.Main.ProcessMobileCombatRebuild();
                Check(f.Main._ui.Calls.Count == count + 2 && Current(f).Snapshot.Error == "controlled-error-b", "same_lesson_changed_error_text_rerenders");
                f.Owner.SupplyControlledReply(f.Lesson); f.Main.ProcessMobileCombatRebuild();
                Check(f.Main._ui.Calls.Count == count + 3 && Current(f).CanRebuild && Current(f).Rebuild(), "same_lesson_ready_state_recovers_current_action");
            }
            {
                var f = Ready(); var a = Current(f); int count = f.Main._ui.Calls.Count;
                f.Owner.CombatPractice = new(MobileCombatPracticeLoadState.Loading, null, ""); f.Main.ProcessMobileCombatRebuild(); var empty = Current(f);
                Check(f.Main._ui.Calls.Count == count + 1 && empty.Generation is null && !empty.CanRebuild && RenderedState(f.Main) is null, "null_lesson_clears_cached_reference_and_eligibility");
                Check(!a.Rebuild() && !empty.Rebuild() && f.Owner.SubmitCount == 0, "null_lesson_retains_no_submittable_callback");
                f.Main.ProcessMobileCombatRebuild();
                Check(f.Main._ui.Calls.Count == count + 1, "same_null_reference_is_memoized");
                var replacement = f.Lesson with { }; f.Owner.SupplyControlledReply(replacement); f.Main.ProcessMobileCombatRebuild();
                Check(ReferenceEquals(RenderedState(f.Main), replacement) && Current(f).CanRebuild && Current(f).Rebuild(), "nonnull_lesson_after_null_rebinds");
            }
            {
                var f = Ready(); var old = Current(f); old.Close();
                Check(!f.Main._ui.MobileCombatRebuildOpen && RenderedState(f.Main) is null && f.Main._mobileCombatRebuildToken is null && f.Main._mobileCombatRebuildPriorState is null && f.Main._mobileCombatCorpse is null && f.Main._mobileCombatRebuildSignature == "", "close_clears_reference_token_and_owner");
                Check(!old.Rebuild() && f.Owner.SubmitCount == 0, "close_invalidates_retained_action");
                var entry = new New_OrdinaryObject(); var scope = new New_OrdinaryRenderScope { CurrentEntry = entry }; var owner = new MobileBootstrapClient { OrdinaryScope = scope };
                f.Main._mobile = owner; f.Main.OpenMobileCombatRebuild(new(owner, scope, entry, entry.CreationIdentity, entry.DeathIdentity)); var lesson = f.Lesson with { }; owner.SupplyControlledReply(lesson); f.Main.ProcessMobileCombatRebuild(); var current = f.Main._ui.Calls[^1];
                Check(!old.Rebuild() && owner.SubmitCount == 0 && f.Owner.SubmitCount == 0 && ReferenceEquals(RenderedState(f.Main), lesson), "new_owner_does_not_revive_old_action");
                Check(current.CanRebuild && current.Rebuild() && owner.SubmitCount == 1 && f.Owner.SubmitCount == 0, "new_owner_query_binds_only_new_action");
            }
            {
                var f = Ready(); var a = Current(f);
                Check(a.Rebuild() && !a.Rebuild() && f.Owner.SubmitCount == 1 && f.Owner.Pending, "repeated_click_while_pending_submits_once");
                f.Main.ProcessMobileCombatRebuild(); var loading = Current(f);
                Check(loading.Snapshot.State == MobileCombatPracticeLoadState.Loading && !loading.CanRebuild && !loading.Rebuild() && f.Owner.SubmitCount == 1, "pending_render_is_nonactionable");
            }
            {
                var f = Ready(); var a = Current(f); f.Entry.CreationIdentity = new();
                Check(!a.Rebuild() && f.Owner.SubmitCount == 0, "changed_corpse_creation_rejects_retained_action");
                f.Main.ProcessMobileCombatRebuild();
                Check(!f.Main._ui.MobileCombatRebuildOpen && RenderedState(f.Main) is null, "invalid_corpse_process_closes_and_clears_cache");
                f = Ready(); a = Current(f); f.Entry.DeathIdentity = new();
                Check(!a.Rebuild() && f.Owner.SubmitCount == 0, "changed_corpse_death_rejects_retained_action");
                f = Ready(); a = Current(f); f.Owner.SupplyControlledReply(f.Lesson with { TargetCreationGeneration = 8 });
                Check(!a.Rebuild() && f.Owner.SubmitCount == 0, "changed_generation_lesson_rejects_old_action");
                f = Ready(); a = Current(f); f.Main._mobile = new MobileBootstrapClient();
                Check(!a.Rebuild() && f.Owner.SubmitCount == 0, "changed_owner_rejects_retained_action");
            }
            // Read fields that the untouched pointer methods write; no pointer test is claimed.
            var fieldRead = new BusinessMain(); _ = fieldRead._mobileNpcChosen; _ = fieldRead._mobileNpcChosenDeath;
            Console.WriteLine($"PASS REBUILD_SNAPSHOT {_checks}"); return 0;
        }
    }
}
