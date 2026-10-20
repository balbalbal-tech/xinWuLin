using Godot;
using Jianxia2.Shared;
using Jianxia2.Client.Networking.MobileBootstrap;
using System.Text.Json;
using System.Security.Cryptography;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    internal async Task<int> RunMenu25Smoke(string output)
    {
        string phase = "profile", status = "FAIL", error = "";
        int skill = int.TryParse(OS.GetEnvironment("MENU25_SMOKE_SKILL"), out int value) ? value : 1038;
        bool roundtrip = OS.GetEnvironment("MENU25_SMOKE_ROUNDTRIP") == "1";
        var rows = new List<object>(); var maps = new List<uint>();
        var seen = new HashSet<long>(); var casts = new HashSet<(uint, ulong)>();
        bool bound = false, bindingAtImpact = false, impact = false, hit = false, miss = false, stop = false, submitted = false, presentationReceipt = false;
        int impactCount = 0, expectedImpacts = 1;
        ulong submittedAt = 0; string visual = "unobserved";
        long deadline = System.Environment.TickCount64 + 300_000;
        async Task Frame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        async Task Until(Func<bool> condition, string label)
        {
            phase = label;
            while (!condition())
            { if (System.Environment.TickCount64 >= deadline) throw new TimeoutException(label); await Frame(); }
        }
        T Ui<T>(string name) where T : Node => _ui.FindChild(name, true, false) as T ?? throw new InvalidOperationException("missing_ui_" + name);
        void Press(string name)
        { var button = Ui<Button>(name); if (button.Disabled) throw new InvalidOperationException("disabled_ui_" + name); button.EmitSignal(Button.SignalName.Pressed); }
        try
        {
            if (!_mobileBladeRootEnduranceEnabled || !MobileBootstrapEnabled || LegacyGameplayEnabled)
                throw new InvalidOperationException("menu25_only");
            // Fresh generated account, credentials never persisted or reported.
            Press("RegisterButton");
            Ui<LineEdit>("RegistrationUsername").Text = "m25qa" + Guid.NewGuid().ToString("N")[..12];
            Ui<LineEdit>("RegistrationPassword").Text = Convert.ToHexString(System.Security.Cryptography.RandomNumberGenerator.GetBytes(20));
            Press("RegisterConfirmButton");
            await Until(() => _authenticated && _mobileCatalog is { CanCreate: true } && _ui.FindChild("CreateCharacterButton", true, false) is Button, "fresh_registration");
            Ui<LineEdit>("CharacterName").Text = "试刀" + Guid.NewGuid().ToString("N")[..8]; Press("CreateCharacterButton");
            await Until(() => _ui.FindChild("EnterSelectedCharacter", true, false) is Button { Disabled: false }, "fresh_character");
            Press("EnterSelectedCharacter");
            GD.Print("MENU25_SMOKE: I equip the appropriate weapon; walk through the real 25→8 portal; select a living target; K select skill " + skill + "; close K. The harness submits once when the normal gate is ready. Do not press 1.");
            phase = "manual_setup_then_one_normal_cast";
            while (System.Environment.TickCount64 < deadline)
            {
                await Frame();
                if (_mobile is not { } owner) continue;
                if (owner.EnteredMap is { } entered && (maps.Count == 0 || maps[^1] != entered.InstanceGuid.MapId)) maps.Add(entered.InstanceGuid.MapId);
                if (owner.EquipmentState is { Active: true } equipment && _adventure.Player is { } player)
                {
                    var expected = OrdinaryPlayerEquipmentAppearance.Select(equipment.AppearanceEquipment).Weapon;
                    bound = player.Menu25SmokeEquipmentBound(expected);
                }
                foreach (var receipt in owner.BladeRootEnduranceEvents)
                {
                    if (!seen.Add(receipt.Sequence)) continue;
                    if (!submitted) throw new InvalidOperationException("unexpected_manual_cast_before_harness");
                    if (receipt.SkillId != skill) throw new InvalidOperationException("unexpected_skill");
                    casts.Add((receipt.CastSerial, receipt.CastInstance));
                    if (casts.Count > 1) throw new InvalidOperationException("one_cast_limit_exceeded");
                    rows.Add(new { receipt.Sequence, kind = receipt.Kind.ToString(), receipt.SkillId, receipt.CastSerial, receipt.CastInstance, receipt.ScopeEpoch, receipt.AttackResult, receipt.Damage, receipt.FinalHp, receipt.ImpactOrdinal, receipt.IsCanceled });
                    if (receipt.Kind == MobileTumoDemoEventKind.Hurt && owner.CurrentBladeRootEnduranceEvent(receipt))
                    { impact = true; impactCount++; expectedImpacts = MobileBladeRootCombatContract.ExpectedImpactCount(receipt.Definition); bindingAtImpact = bound; hit |= receipt.Damage > 0; miss |= receipt.AttackResult == 1; if (!bound) throw new InvalidOperationException("equipment_not_bound_at_impact"); }
                    if (receipt.Kind == MobileTumoDemoEventKind.Stop) { stop = true; if (receipt.IsCanceled) throw new InvalidOperationException("cast_canceled"); }
                }
                visual = _adventure.MobileTumoDemoVisualDiagnostic;
                if (submitted && (visual.Contains("unavailable", StringComparison.Ordinal) || visual.Contains("rejected", StringComparison.Ordinal)))
                    throw new InvalidOperationException("native_presentation_" + visual);
                presentationReceipt |= submitted && visual.StartsWith("receipt_", StringComparison.Ordinal);
                if (!submitted && casts.Count == 0 && bound && maps.LastOrDefault() == 8 &&
                    BuildMobileTumoView(owner).SelectedDisplaySkillId == skill && MobileTumoInputReady && BuildMobileTumoView(owner).Ready)
                {
                    submitted = true; submittedAt = Time.GetTicksMsec();
                    CastMobileTumoDemo(skill); // Existing gated normal command path; no synthetic receipts or fixture state.
                }
                if (submitted && !impact && Time.GetTicksMsec() - submittedAt > 20_000) throw new TimeoutException("one_cast_impact_timeout_no_retry");
                if (impact && impactCount == expectedImpacts && stop && presentationReceipt && (!roundtrip || (bound && maps.SequenceEqual(new uint[] { 25, 8, 25 }))))
                {
                    // Native presentation is sampled, not asserted to be pixel/audio correct.
                    status = hit ? "PASS_HIT" : miss ? "PASS_MISS" : "PASS_NO_DAMAGE";
                    if (DisplayServer.GetName() != "headless")
                    {
                        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
                        using var image = GetViewport().GetTexture().GetImage();
                        if (image.SavePng(Path.Combine(output, "final-world.png")) != Error.Ok) throw new IOException("capture_failed");
                    }
                    break;
                }
            }
            if (status == "FAIL") throw new TimeoutException("bounded_manual_setup_or_roundtrip");
        }
        catch (Exception exception) { status = "FAIL"; error = exception.GetType().Name + ":" + exception.Message; }
        finally
        {
            File.WriteAllText(Path.Combine(output, "RESULT.json"), JsonSerializer.Serialize(new
            {
                schema = "menu25-smoke-v1", status, phase, error, skill, submitted, bound, bindingAtImpact, impact, impactCount, expectedImpacts, hit, miss, stop, presentationReceipt, maps,
                roundtripRequested = roundtrip, visualDiagnostic = visual, receipts = rows,
                scope = new { manualEquipmentMovementAndSelection = true, automaticSingleNormalCast = true, legacyCombatTest = false,
                    nativeEquipmentSocketChecked = true, forcedRandom = false, syntheticReceipt = false, pixelReview = false,
                    audioReview = false, cleanupVerified = false, noDamageIsNotProofOfMiss = true, timeoutSeconds = 300 }
            }, new JsonSerializerOptions { WriteIndented = true }));
        }
        return status.StartsWith("PASS", StringComparison.Ordinal) ? 0 : 1;
    }
}
