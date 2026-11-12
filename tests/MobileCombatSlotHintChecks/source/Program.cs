using Jianxia2.Client.Business;
using Jianxia2.Client.Networking.MobileBootstrap;

// Actual production text/book/action methods with controlled observations.
// No GameUi, Main, authentication, packet, server-state or persistence claim.
internal static class Program
{
    private static int checks;
    private const string Ready = "本技能：点击提交一次施放。";
    private const string Blocked = "本技能当前不可提交";
    private static void Check(bool value, string name)
    { if (!value) throw new InvalidDataException(name); checks++; Console.WriteLine("CHECK " + name); }
    private static void Main()
    {
        const string shared = "当前目标：受控目标。\nNEW练习资源 Gas：1/10（服务器记录）\n大须弥窗口未确认或已关闭。";
        string available = MobileCombatSlotHint.Compose(shared, true);
        string unavailable = MobileCombatSlotHint.Compose(shared, false);
        Check(MobileCombatSlotHint.Common(shared).StartsWith("公共状态（不代表各技能可提交）：") && !MobileCombatSlotHint.Common(shared).Contains(Ready), "common_status_is_not_slot_permission");
        Check(available.Contains(Ready) && !available.Contains(Blocked), "allowed35_has_own_submit_hint");
        Check(unavailable.Contains(Blocked) && !unavailable.Contains(Ready), "blocked41_cannot_inherit_allowed35_hint");
        Check(new[] { 38, 39, 41 }.All(_ => MobileCombatSlotHint.Compose(shared, false) == unavailable), "controlled_gas_or_window_denials_keep_neutral_reason");
        string fuhu = unavailable + "\n" + MobileFuhuMpFeedback.Observe(7).Detail;
        Check(fuhu.Contains("MP不足（服务器记录7，需要8）") && !fuhu.Contains(Ready), "existing_fuhu_MP_detail_preserved");
        Check(new[] { "服务器冷却：1.0秒。", "冷却状态未同步", "等待服务器确认", "受控错误状态" }.All(s => MobileCombatSlotHint.Compose(s, false).Contains(Blocked) && !MobileCombatSlotHint.Compose(s, false).Contains(Ready)), "cooldown_unknown_pending_error_do_not_imply_ready");
        Check(MobileCombatShortcutBook.Skills.Count == 6 && MobileCombatShortcutBook.Skills.All(_ => !MobileCombatSlotHint.Compose(shared, false).Contains(Ready)), "all_six_disabled_remain_nonaffirmative");
        Check(MobileCombatSlotHint.Compose(shared, true) != MobileCombatSlotHint.Compose(shared, false) && MobileCombatSlotHint.Compose(shared, false) == unavailable, "state_changes_reproject_no_stale_affirmation");
        var book = new MobileCombatShortcutBook(); var owner = new object();
        book.BeginSession(new object(), 1, 1, 1); book.Observe(owner, MobileCombatShortcutBook.Skills.Select(s => s.Id).ToArray());
        var castable = new HashSet<int> { 35 };
        var yes = MobileCombatShortcutAction.Resolve(book, book.SlotOf(35), castable, available);
        var no = MobileCombatShortcutAction.Resolve(book, book.SlotOf(41), castable, unavailable);
        Check(yes.Handled && yes.RequestCast && yes.Skill == 35, "existing_action_uses_castable_for35");
        Check(no.Handled && !no.RequestCast && no.Skill == 41 && no.Message == unavailable, "existing_denial_notice_uses_current_slot_hint");
        long epoch = book.Epoch;
        Check(book.Swap(owner, epoch, 41, 0) && MobileCombatShortcutAction.Resolve(book, 0, castable, unavailable) is { Skill: 41, RequestCast: false }, "swap_moves_skill_not_permission");
        book.Suspend();
        Check(!book.Current(owner, epoch) && !MobileCombatShortcutAction.Resolve(book, 0, castable, available).Handled, "retirement_rejects_old_ready_hint_and_action");
        var replacement = new object(); book.Observe(replacement, new[] { 35, 41 });
        Check(!book.Current(owner, book.Epoch) && book.Current(replacement, book.Epoch), "replacement_owner_not_old_owner");
        Check(!MobileCombatShortcutAction.Resolve(book, book.SlotOf(35), new HashSet<int>(), MobileCombatSlotHint.Compose(shared, false)).RequestCast, "new_owner_requires_current_castable_set");
        book.Clear();
        Check(!book.Ready && book.Resolve(0) is null && book.Slots[0] == 35, "session_clear_keeps_no_learned_permission");
        book.Observe(owner, new[] { 42 });
        Check(!book.Ready && !MobileCombatShortcutAction.Resolve(book, 0, castable, available).Handled, "unchanged_six_skill_book_rejects42");
        if (checks != 16) throw new InvalidDataException("assertion_count");
        Console.WriteLine("PASS MOBILE_COMBAT_SLOT_HINT_METHOD 16");
    }
}
