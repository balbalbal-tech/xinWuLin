// Headless fixture only. The three other files are unchanged production sources.
// No production Main base/constructor/cctor, Godot assembly, UI, socket or auth is linked.
global using System;
global using System.Collections.Generic;
global using System.Linq;
using Godot;
using Jianxia2.Client.Business;

internal static class FixtureEntry
{
    public static void Main() => BusinessMain.RunRouterChecks();
}

// Input data seams, not Godot events or delivery. Key values are symbolic here.
namespace Godot
{
    public enum Key { Key1 = 1, Key2, Key3, Key4, Key5, Key6, K, Escape, W }
    public class InputEvent { }
    public sealed class InputEventKey : InputEvent
    {
        public Key Keycode { get; init; }
        public bool Pressed { get; init; } = true;
        public bool Echo { get; init; }
        public bool AltPressed { get; init; }
        public bool CtrlPressed { get; init; }
        public bool MetaPressed { get; init; }
        public bool ShiftPressed { get; init; }
    }
}

namespace Jianxia2.Client.Business
{
    // Same-named partial shell solely to compile the complete real dispatcher.
    // This is NOT the production Main type/assembly and runs none of its lifecycle.
    public partial class BusinessMain
    {
        private readonly object _mobile = new();
        private bool _ownerCurrent = true;
        private bool MobileCombatWindowFocused = true;
        private bool MobileCombatOwnerCurrent(object candidate) => _ownerCurrent && ReferenceEquals(candidate, _mobile);
        private readonly List<string> _trace = new();
        private readonly FixtureUi _ui;
        private readonly FixtureViewport _viewport;
        private object? _heldPress, _queuedRelease;
        private BusinessMain()
        {
            _ui = new FixtureUi(_trace, () => _heldPress is not null || _queuedRelease is not null);
            _viewport = new FixtureViewport(_trace);
        }
        // Existing cancellation is an explicit seam; test only call order/state supplied here.
        private void CancelMobileCombatGesture()
        { _trace.Add("cancel"); _heldPress = _queuedRelease = null; }
        private FixtureViewport GetViewport() => _viewport;
        private sealed class FixtureViewport(List<string> trace)
        { internal void SetInputAsHandled() => trace.Add("handled"); }
        private sealed class FixtureUi
        {
            private readonly List<string> _trace;
            private readonly Func<bool> _hasGesture;
            internal readonly object Owner = new();
            internal readonly MobileCombatShortcutBook Book = new();
            internal readonly HashSet<int> Castable = new();
            internal readonly List<int> CastIntents = new();
            internal readonly List<string> Notices = new();
            internal readonly List<MobileCombatShortcutAction> Actions = new();
            internal bool TextFocused, MobileCombatSkillsOpen, OtherModal;
            internal bool ToggleAccepted = true;
            internal bool? GestureSeenAtToggle;
            internal string SuppliedReason = "服务器状态尚不可提交";
            internal bool ModalOpen => OtherModal || MobileCombatSkillsOpen;
            internal FixtureUi(List<string> trace, Func<bool> hasGesture)
            {
                _trace = trace; _hasGesture = hasGesture;
                Book.Observe(Owner, new[] { 35, 36, 46 });
            }
            internal void CloseMobileCombatSkills()
            { _trace.Add("close"); MobileCombatSkillsOpen = false; }
            internal bool ToggleMobileCombatSkills()
            {
                _trace.Add("toggle"); GestureSeenAtToggle = _hasGesture();
                if (!ToggleAccepted) return false;
                MobileCombatSkillsOpen = !MobileCombatSkillsOpen; return true;
            }
            internal bool HandleMobileCombatShortcut(int slot)
            {
                _trace.Add("route:" + slot);
                // Real book and real action. Castable/reason are controlled premises;
                // the resulting intent is NOT an actual accepted cast or GameUi callback.
                var action = MobileCombatShortcutAction.Resolve(Book, slot, Castable, SuppliedReason);
                Actions.Add(action);
                if (!action.Handled) return false;
                if (action.RequestCast) { CastIntents.Add(action.Skill); _trace.Add("intent:" + action.Skill); }
                else { Notices.Add(action.Message); _trace.Add("notice:" + action.Skill); }
                return true;
            }
        }

        private static int _checks, _groups;
        private static void Check(bool value, string label)
        {
            if (!value) throw new InvalidOperationException("FAIL SIX_SKILL_ROUTER " + label);
            ++_checks; Console.WriteLine("CHECK SIX_SKILL_ROUTER " + label);
        }
        private static void Group(string label)
        { ++_groups; Console.WriteLine("GROUP SIX_SKILL_ROUTER " + label); }
        private static InputEventKey KeyEvent(Key key, bool pressed = true, bool echo = false, int modifiers = 0) => new()
        {
            Keycode = key, Pressed = pressed, Echo = echo,
            AltPressed = (modifiers & 1) != 0, CtrlPressed = (modifiers & 2) != 0,
            MetaPressed = (modifiers & 4) != 0, ShiftPressed = (modifiers & 8) != 0
        };
        private bool Send(Key key, bool pressed = true, bool echo = false, int modifiers = 0) =>
            MobileCombatShortcutInput(KeyEvent(key, pressed, echo, modifiers));
        private bool Quiet => _trace.Count == 0 && _ui.Actions.Count == 0 && _ui.CastIntents.Count == 0 && _ui.Notices.Count == 0;
        private void ClearObservation() { _trace.Clear(); _ui.Actions.Clear(); _ui.CastIntents.Clear(); _ui.Notices.Clear(); }
        private bool Trace(params string[] expected) => _trace.SequenceEqual(expected);
        private static BusinessMain Ready(params int[] castable)
        { var b = new BusinessMain(); b._ui.Castable.UnionWith(castable); return b; }

        internal static void RunRouterChecks()
        {
            Group("non_action_events");
            var b = Ready(35); b._heldPress = new(); b._queuedRelease = new();
            object press = b._heldPress, release = b._queuedRelease;
            bool ignored = !b.MobileCombatShortcutInput(new InputEvent()) && !b.Send(Key.W);
            foreach (var key in new[] { Key.K, Key.Key1, Key.Escape })
                ignored &= !b.Send(key, pressed: false) && !b.Send(key, echo: true);
            Check(ignored && b.Quiet && ReferenceEquals(press, b._heldPress) && ReferenceEquals(release, b._queuedRelease),
                "nonkey_release_echo_unmapped_preserve_supplied_intent");

            Group("readiness_and_modifiers");
            bool allBlocked = true;
            foreach (var key in new[] { Key.K, Key.Key1 })
            {
                for (int mask = 1; mask < 16; ++mask)
                { var x = Ready(35); allBlocked &= !x.Send(key, modifiers: mask) && x.Quiet; }
                for (int gate = 0; gate < 3; ++gate)
                {
                    var x = Ready(35);
                    if (gate == 0) x.MobileCombatWindowFocused = false;
                    if (gate == 1) x._ui.TextFocused = true;
                    if (gate == 2) x._ownerCurrent = false;
                    allBlocked &= !x.Send(key) && x.Quiet;
                    x.MobileCombatWindowFocused = true; x._ui.TextFocused = false; x._ownerCurrent = true;
                    allBlocked &= !x.Send(key, pressed: false) && x.Quiet;
                }
            }
            Check(allBlocked, "blocked_press_then_recovery_release_does_not_replay");

            Group("k_cancel_before_toggle");
            b = Ready(35); b._heldPress = new(); b._queuedRelease = new();
            Check(b.Send(Key.K) && b.Trace("cancel", "toggle", "handled") && b._ui.MobileCombatSkillsOpen &&
                b._ui.GestureSeenAtToggle == false && b._heldPress is null && b._queuedRelease is null,
                "k_success_observes_cancel_before_toggle_and_handled");
            Check(b._ui.Actions.Count == 0 && b._ui.CastIntents.Count == 0 && b._ui.Notices.Count == 0,
                "k_open_is_not_skill_dispatch");

            Group("k_toggle_refused");
            b = Ready(35); b._ui.ToggleAccepted = false; b._heldPress = new(); b._queuedRelease = new();
            Check(!b.Send(Key.K) && b.Trace("cancel", "toggle") && !b._ui.MobileCombatSkillsOpen &&
                b._ui.GestureSeenAtToggle == false && b._heldPress is null && b._queuedRelease is null && b._ui.Actions.Count == 0,
                "failed_toggle_keeps_cancel_without_handled_or_cast");
            b.ClearObservation(); b._ui.ToggleAccepted = true;
            Check(!b.Send(Key.K, pressed: false) && b.Quiet && !b._ui.MobileCombatSkillsOpen,
                "toggle_becoming_available_does_not_replay_release");

            Group("k_repeated_and_number_during_panel");
            b = Ready(35); bool opened = b.Send(Key.K); b.ClearObservation();
            Check(opened && !b.Send(Key.Key1) && !b.Send(Key.K, pressed: false) && !b.Send(Key.K, echo: true) &&
                b.Quiet && b._ui.MobileCombatSkillsOpen, "panel_blocks_number_and_k_release_or_echo");
            Check(b.Send(Key.K) && b.Trace("cancel", "toggle", "handled") && !b._ui.MobileCombatSkillsOpen,
                "fresh_k_closes_once");
            b.ClearObservation();
            Check(!b.Send(Key.Key1, pressed: false) && b.Quiet, "number_pressed_in_panel_is_not_replayed_on_close_release");
            Check(b.Send(Key.Key1) && b.Trace("route:0", "intent:35", "handled") && b._ui.CastIntents.SequenceEqual(new[] { 35 }),
                "new_number_press_after_close_routes_once");

            Group("escape_preserves_existing_early_close");
            b = Ready(35); b._ui.MobileCombatSkillsOpen = true; b.MobileCombatWindowFocused = false;
            b._ui.TextFocused = true; b._ownerCurrent = false; b._heldPress = new(); press = b._heldPress;
            Check(b.Send(Key.Escape, modifiers: 15) && b.Trace("close", "handled") && !b._ui.MobileCombatSkillsOpen &&
                ReferenceEquals(press, b._heldPress) && b._ui.Actions.Count == 0,
                "open_escape_precedes_later_gates_without_invented_cancel");
            b.ClearObservation();
            Check(!b.Send(Key.Escape) && b.Quiet, "closed_escape_has_no_extra_close");

            Group("modal_and_all_six_slot_routes");
            b = Ready(); b._ui.OtherModal = true;
            Check(!b.Send(Key.Key1) && b.Quiet, "unrelated_modal_does_not_route");
            b._ui.OtherModal = false;
            Check(!b.Send(Key.Key1, pressed: false) && b.Quiet, "modal_exit_does_not_replay_release");
            bool slotsExact = true;
            for (int slot = 0; slot < 6; ++slot)
            {
                b.ClearObservation(); bool handled = b.Send((Key)((int)Key.Key1 + slot));
                int[] known = { 35, 36, 46 };
                slotsExact &= b._ui.Actions.Count == 1 && b._ui.CastIntents.Count == 0 &&
                    (slot < known.Length ? handled && b.Trace("route:" + slot, "notice:" + known[slot], "handled") &&
                        b._ui.Actions[0].Skill == known[slot] && !b._ui.Actions[0].RequestCast :
                        !handled && b.Trace("route:" + slot) && !b._ui.Actions[0].Handled);
            }
            Check(slotsExact, "keys_one_to_six_map_exact_slots_without_unlearned_permission");

            Group("swapped_disabled_action");
            b = Ready(); b._ui.SuppliedReason = "当前目标已失效，请重新选择";
            long epoch = b._ui.Book.Epoch; bool swapped = b._ui.Book.Swap(b._ui.Owner, epoch, 36, 0);
            Check(swapped && b.Send(Key.Key1) && b.Trace("route:0", "notice:36", "handled") &&
                b._ui.Actions.Single() is { Handled: true, RequestCast: false, Skill: 36 } &&
                b._ui.Notices.SequenceEqual(new[] { b._ui.SuppliedReason }) && b._ui.CastIntents.Count == 0,
                "real_disabled_action_after_swap_notifies_without_intent");
            Check(!b._ui.Book.Swap(b._ui.Owner, epoch, 35, 0) && b._ui.Book.Resolve(0) == 36,
                "stale_swap_epoch_cannot_restore_previous_binding");

            Group("press_release_crosses_binding_change");
            b = Ready(35, 36);
            Check(b.Send(Key.Key1) && b._ui.CastIntents.SequenceEqual(new[] { 35 }), "first_fresh_press_uses_old_current_binding_once");
            bool newBinding = b._ui.Book.Swap(b._ui.Owner, b._ui.Book.Epoch, 36, 0);
            int actionCount = b._ui.Actions.Count, traceCount = b._trace.Count;
            Check(newBinding && !b.Send(Key.Key1, pressed: false) && !b.Send(Key.Key1, echo: true) &&
                b._ui.Actions.Count == actionCount && b._trace.Count == traceCount && b._ui.CastIntents.SequenceEqual(new[] { 35 }),
                "release_echo_after_swap_neither_replays_old_nor_casts_new");
            Check(b.Send(Key.Key1) && b._ui.CastIntents.SequenceEqual(new[] { 35, 36 }) &&
                b.Trace("route:0", "intent:35", "handled", "route:0", "intent:36", "handled"),
                "fresh_press_after_swap_uses_new_binding_once");

            Group("book_suspended_then_restored");
            b = Ready(35); b._ui.Book.Suspend();
            Check(!b.Send(Key.Key1) && b.Trace("route:0") && !b._ui.Actions.Single().Handled && b._ui.CastIntents.Count == 0,
                "suspended_real_book_keeps_dispatch_unhandled");
            b.ClearObservation(); b._ui.Book.Observe(b._ui.Owner, new[] { 35, 36, 46 });
            Check(!b.Send(Key.Key1, pressed: false) && b.Quiet, "book_recovery_and_release_do_not_replay");
            Check(b.Send(Key.Key1) && b._ui.CastIntents.SequenceEqual(new[] { 35 }), "fresh_press_required_after_book_recovery");
            b.ClearObservation(); b._ui.Book.Observe(b._ui.Owner, new[] { 36 });
            Check(!b.Send(Key.Key1) && b.Trace("route:0") && !b._ui.Actions.Single().Handled && b._ui.CastIntents.Count == 0,
                "removed_learned_skill_cannot_use_retained_slot");
            if (_groups != 10 || _checks != 24) throw new InvalidOperationException("fixture_totals_mismatch");
            Console.WriteLine("PASS SIX_SKILL_ROUTER 10 24");
        }
    }
}
