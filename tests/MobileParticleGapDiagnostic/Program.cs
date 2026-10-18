using Jianxia2.Client.SkillVisual;

int checks = 0;
void Check(bool condition, string name)
{
    if (!condition) throw new InvalidOperationException(name);
    checks++; Console.WriteLine("PASS " + name);
}
var reporter = new OriginalParticleDiagnosticOnce();
var messages = new List<string>();
Check(!reporter.TryReport(11069, messages.Add) && !reporter.TryReport(0, messages.Add) && messages.Count == 0,
    "normal_and_unknown_resources_emit_nothing");
Check(reporter.TryReport(11075, messages.Add) && messages.Count == 1, "first_daxumi_emits_once");
Check(messages[0].Contains("skill=41 display=11075 phase=195/Go resource=sfx_sl_skr3014"), "exact_daxumi_identity_and_phase");
Check(messages[0].Contains("Shape19 Sprite未绑定，原null发射语义未恢复"), "unknown_native_null_semantics_explicit");
for (int i = 0; i < 100; i++) reporter.TryReport(11075, messages.Add);
Check(messages.Count == 1, "repeated_casts_do_not_repeat_daxumi_notice");
Check(reporter.TryReport(11046, messages.Add) && messages.Count == 2, "first_fuhu_is_independent");
Check(messages[1].Contains("skill=46 display=11046 phase=176/Hit resource=sfx_sl_skr2001_hit"), "exact_fuhu_identity_and_phase");
for (int i = 0; i < 100; i++) { reporter.TryReport(11075, messages.Add); reporter.TryReport(11046, messages.Add); }
Check(messages.Count == 2, "two_fixed_keys_stay_bounded");
Check(ReferenceEquals(OriginalParticleDiagnosticOnce.Process, OriginalParticleDiagnosticOnce.Process), "one_shared_process_reporter");
var failedSink = new OriginalParticleDiagnosticOnce(); int attempts = 0;
Check(!failedSink.TryReport(11046, _ => { attempts++; throw new IOException("test_sink_failure"); }), "sink_failure_cannot_escape_into_visual_path");
Check(!failedSink.TryReport(11046, _ => attempts++) && attempts == 1, "sink_failure_is_not_retried");
Check(failedSink.TryReport(11075, _ => attempts++) && attempts == 2, "sink_failure_does_not_consume_other_resource");
var parallel = new OriginalParticleDiagnosticOnce(); int count = 0;
Parallel.For(0, 64, i => parallel.TryReport(i % 2 == 0 ? 11075u : 11046u, _ => Interlocked.Increment(ref count)));
Check(count == 2, "concurrent_callers_cannot_duplicate_each_key");
// Explicit static wiring checks, separate from the executing production helper.
// These do not claim renderer execution or server-receipt acceptance.
string root = args.Length == 1 ? Path.GetFullPath(args[0]) : throw new ArgumentException("production root required");
string daxumi = File.ReadAllText(Path.Combine(root, "client/SkillVisual/Daxumi/MobileDaxumiVisuals.cs"));
string fuhu = File.ReadAllText(Path.Combine(root, "client/SkillVisual/Fuhu/FuhuUnityVisuals.cs"));
Check(daxumi.IndexOf("_cast = cast; _caster = caster;") < daxumi.IndexOf("OriginalParticleDiagnosticOnce.Process.TryReport(11075") &&
    daxumi.IndexOf("OriginalParticleDiagnosticOnce.Process.TryReport(11075") < daxumi.IndexOf("ZhanmoSourceAnimation? animation"),
    "static_daxumi_notice_after_actual195_owner_gate_before_loading");
Check(fuhu.IndexOf("OriginalParticleDiagnosticOnce.Process.TryReport(11046") > fuhu.IndexOf("return Reject(\"original_humanoid_target_required\")") &&
    fuhu.IndexOf("OriginalParticleDiagnosticOnce.Process.TryReport(11046") < fuhu.IndexOf("var stream = AudioStreamOggVorbis"),
    "static_fuhu_notice_after_admission_and_target_before_independent_audio");
Check(daxumi.Split("OriginalParticleDiagnosticOnce.Process.TryReport").Length == 2 &&
    fuhu.Split("OriginalParticleDiagnosticOnce.Process.TryReport").Length == 2, "static_only_one_event_hook_in_each_renderer");
Console.WriteLine($"FINALPASS MOBILE_PARTICLE_GAP_DIAGNOSTIC {checks}");
