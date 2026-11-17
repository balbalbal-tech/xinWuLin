using Jianxia2.Client.SkillVisual.Wubu;

int checks = 0;
void Check(bool value, string label)
{
    if (!value) throw new Exception(label);
    checks++;
    Console.WriteLine("PASS " + label);
}

Check(MobileWubuImpactReceiptPolicy.Admits(2360, 11027, true, 1, 2, 1, 1),
    "exact_Wubu_root_positive_confirmed_first_hit_admitted");
foreach (var input in new[]
{
    (2360, 1038, true, 1, 2, 1L, 1),
    (2359, 11027, true, 1, 2, 1L, 1),
    (2360, 11027, false, 1, 2, 1L, 1),
    (2360, 11027, true, 2, 2, 1L, 1),
    (2360, 11027, true, 1, 1, 0L, 1),
    (2360, 11027, true, 1, 2, 0L, 1),
    (2360, 11027, true, 1, 2, -1L, 1),
    (2360, 11027, true, 1, 2, 1L, 2)
})
    Check(!MobileWubuImpactReceiptPolicy.Admits(input.Item1, input.Item2, input.Item3, input.Item4,
            input.Item5, input.Item6, input.Item7), "invalid_receipt_rejected_" + checks);

if (args.Length != 1) throw new ArgumentException("repository root required");
var root = Path.GetFullPath(args[0]);
var caller = File.ReadAllText(Path.Combine(root, "client/Business/AdventureView.MobileBladeRootCombat.cs"));
var lifecycle = File.ReadAllText(Path.Combine(root, "client/Business/AdventureView.MobileTumoDemo.cs"));
var effect = File.ReadAllText(Path.Combine(root, "client/Business/AdventureView.MobileRootWubuImpact.cs"));
Check(caller.Contains("PresentMobileRootWubuImpact(owner, binding, receipt, target)") &&
      caller.IndexOf("ForwardMobileBladeRootConfirmedDamage", StringComparison.Ordinal) <
      caller.IndexOf("PresentMobileRootWubuImpact(owner, binding, receipt, target)", StringComparison.Ordinal),
    "production_dispatch_follows_actual176_consumer");
Check(lifecycle.Contains("AdvanceMobileRootWubuImpact(owner)") &&
      lifecycle.Contains("ClearMobileRootWubuImpact()"), "effect_advances_and_retires_with_visual_owner_lifecycle");
Check(effect.Contains("WubuHitSourceData.Load()") && effect.Contains("effect.Initialize(WubuHitSourceData.Load(), target, receipt.Sequence") &&
      effect.Contains("ordinaryObjects.CurrentCombatActor(entry, creation)"),
    "existing_source_hit_renderer_stays_bound_to_current_target_creation");
Console.WriteLine($"PASS {checks} focused Wubu impact receipt checks (policy plus production wiring)");
