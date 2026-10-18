using Jianxia2.Client.Business;

int checks = 0, casts = 0, notices = 0;
void Check(bool condition, string label) { if (!condition) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
var book = new MobileCombatShortcutBook(); object owner = new();
HashSet<int> none = [], ready = [35];
void Consume(MobileCombatShortcutAction action) { if (!action.Handled) return; if (action.RequestCast) casts++; else notices++; }
Check(!MobileCombatShortcutAction.Resolve(book, 0, ready, "unknown").Handled, "unknown learned book cannot become an actionable button");
book.Observe(owner, [35, 41]);
Check(!MobileCombatShortcutAction.Resolve(book, 1, ready, "unlearned").Handled && !MobileCombatShortcutAction.Resolve(book, 6, ready, "invalid").Handled, "unlearned and invalid shortcuts remain inert");
const string noTarget = "点击场景中的真实无赖选中目标，再靠近施放。";
var click = MobileCombatShortcutAction.Resolve(book, 0, none, noTarget);
var key = MobileCombatShortcutAction.Resolve(book, 0, none, noTarget);
Consume(click); Consume(key);
Check(click == key && !click.RequestCast && click.Message == noTarget && casts == 0 && notices == 2, "one notice per blocked mouse or number-key intent and no cast");
const string window = "大须弥掌：窗口未确认或已关闭。";
var combo = MobileCombatShortcutAction.Resolve(book, 5, none, window);
Check(combo.Handled && !combo.RequestCast && combo.Message == window, "existing combo-window feedback is preserved without prediction");
const string rejected = "服务器战斗状态：existing_server_rejection_code";
Check(MobileCombatShortcutAction.Resolve(book, 0, none, rejected).Message == rejected, "server reason is passed through without invented interpretation");
var unknown = MobileCombatShortcutAction.Resolve(book, 0, none, null);
Check(unknown.Handled && !unknown.RequestCast && unknown.Message.Contains("未同步") && !unknown.Message.Contains("距离不足"), "absent reason stays unknown rather than inventing distance");
var allowed = MobileCombatShortcutAction.Resolve(book, 0, ready, "old reason"); Consume(allowed);
Check(allowed.RequestCast && allowed.Skill == 35 && allowed.Message == "" && casts == 1 && notices == 2, "existing positive qualification emits only one cast intent");
book.Swap(owner, book.Epoch, 41, 0); var swapped = MobileCombatShortcutAction.Resolve(book, 0, ready, window); book.Clear();
Check(swapped.Skill == 41 && !swapped.RequestCast && !MobileCombatShortcutAction.Resolve(book, 0, ready, noTarget).Handled, "swapped keys use the same book and disconnect clears feedback access");
Console.WriteLine($"FINALPASS {checks} shortcut feedback model checks; no network, casting or rendered UI claim");
