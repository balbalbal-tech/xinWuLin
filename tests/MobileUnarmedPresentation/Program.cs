using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.SkillVisual.Unarmed;

if (args.Length != 1) throw new ArgumentException("SOURCE_ROOT");
string root = Path.GetFullPath(args[0]); int checks = 0;
void Check(bool value, string name) { if (!value) throw new InvalidDataException(name); Console.WriteLine("PASS UNARMED " + ++checks + " " + name); }
void Reject(Action action, string name) { bool rejected = false; try { action(); } catch (Exception e) when (e is InvalidDataException or System.Text.Json.JsonException) { rejected = true; } Check(rejected, name); }
byte[] raw = File.ReadAllBytes(Path.Combine(root, "client/SkillVisual/Unarmed/Source/unarmed-m1.json"));
var source = UnarmedSourceData.Parse(raw);
Check(source.Tracks.Count == 123, "actual_production_parser_123_tracks");
Check(source.Tracks.Select(t => t.Path).Distinct().Count() == 41, "41_original_paths");
Check(UnarmedSourceData.KeyExtent == 1.0666667 && UnarmedSourceData.SerializedStopTime == 1, "retain_original_tail_separate_from_serialized_stop");
Check(source.Tracks.SelectMany(t => t.Components).All(c => new[] { 0d, 1d, UnarmedSourceData.KeyExtent }.All(t => double.IsFinite(c.Sample(t)))), "actual_Hermite_curves_sample_finite_including_tail");
Check(source.Tracks.SelectMany(t => t.Components).Any(c => Math.Abs(c.Sample(1) - c.Sample(UnarmedSourceData.KeyExtent)) > 1e-6), "tail_contains_real_changed_pose_not_duplicate_padding");
void Mutate(Action<JsonObject> change, string name) { var json = JsonNode.Parse(raw)!.AsObject(); change(json); Reject(() => UnarmedSourceData.Parse(Encoding.UTF8.GetBytes(json.ToJsonString())), name); }
Mutate(j => j["Clip"] = "act_d1_m1", "no_sword_or_generic_attack_alias");
Mutate(j => j["UnitySpellId"] = 11069, "no_Luohan_relabel");
Mutate(j => j["AppearanceId"] = 10212, "male1011_only");
Mutate(j => j["SourceKeyExtent"] = 1, "no_tail_cut");
Mutate(j => j["OriginalGameplayRestored"] = true, "source_foundation_cannot_claim_gameplay");
Mutate(j => j["Tracks"]!.AsArray().RemoveAt(0), "missing_track_fails_closed");
Mutate(j => j["Tracks"]![1] = j["Tracks"]![0]!.DeepClone(), "duplicate_track_fails_closed");
Reject(() => UnarmedSourceData.Parse(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(raw).Replace("\"Version\":1", "\"Version\":1,\"Version\":1"))), "duplicate_property_fails_closed");
foreach (var item in new[] { (UnarmedSourceData.ChannelSoundPath, "b770e8f4e6fa0dbd778fd765ec9635ffcb43587adf34b7c36b58d23fa33c26be"), (UnarmedSourceData.HurtSoundPath, "5c470ae5e2ee0d6e8d942ad6c1490c879c2eb7182c0961622c4155e7503b1985") })
{
    byte[] bytes = File.ReadAllBytes(Path.Combine(root, "client", item.Item1));
    Check(Convert.ToHexString(SHA256.HashData(bytes)).Equals(item.Item2, StringComparison.OrdinalIgnoreCase), "offline_original_audio_sha_" + Path.GetFileName(item.Item1));
    Check(bytes.AsSpan(0, 4).SequenceEqual("OggS"u8), "actual_original_ogg_header_" + Path.GetFileName(item.Item1));
}
var s = new UnarmedReceiptSequence(); var id = new UnarmedVisualIdentity(new(), new(), new(), 7, 19);
Check(!s.BindAccepted188(1, id with { Serial = 0 }) && !s.BindAccepted188(1, id with { Instance = 0 }), "nonzero188_identity_required");
Check(!s.BindAccepted188(0, id) && s.BindAccepted188(1, id), "positive_monotonic_owner");
UnarmedVisualAction Send(ushort op, long receipt, int duration = 0, int damage = 0, UnarmedVisualIdentity? identity = null, int skill = 11001, int level = 1) => s.Observe(1, identity ?? id, receipt, op, skill, level, duration, damage);
Check(Send(194, 1, 667) == UnarmedVisualAction.None, "channel_before_chant_rejected");
Check(Send(193, 1, identity: id with { Scope = new() }) == UnarmedVisualAction.None, "new_scope_cannot_inherit_receipt");
Check(Send(193, 1, identity: id with { CasterCreation = new() }) == UnarmedVisualAction.None, "new_caster_creation_rejected");
Check(Send(193, 1, identity: id with { TargetCreation = new() }) == UnarmedVisualAction.None, "same_target_GUID_different_creation_rejected");
Check(Send(193, 1, identity: id with { Instance = 20 }) == UnarmedVisualAction.None, "wrong_instance_rejected");
Check(Send(193, 1, skill: 11069) == UnarmedVisualAction.None && Send(193, 1, level: 2) == UnarmedVisualAction.None, "exact_display_and_level");
Check(Send(193, 1) == UnarmedVisualAction.Chant, "actual193_owns_action");
Check(Send(193, 2) == UnarmedVisualAction.None, "duplicate193_no_action_replay");
Check(Send(176, 2, damage: 5) == UnarmedVisualAction.PositiveHurtSound, "GS_actual176_after193_can_precede_mobile195");
Check(Send(194, 3, 666) == UnarmedVisualAction.None, "exact_source_channel_duration");
Check(Send(194, 3, 667) == UnarmedVisualAction.ChannelSound, "actual194_owns_one_quan");
Check(Send(194, 4, 667) == UnarmedVisualAction.None, "no_duplicate_channel_sound");
Check(Send(195, 4, 400) == UnarmedVisualAction.CastWithoutReplay, "actual195_empty_go_no_action_replay");
Check(Send(176, 5) == UnarmedVisualAction.ZeroHurt, "actual_zero176_no_audio");
Check(Send(176, 6, damage: 5) == UnarmedVisualAction.PositiveHurtSound, "positive_actual176_owns_catalog_audio");
Check(Send(176, 6, damage: 5) == UnarmedVisualAction.None, "duplicate_positive176_no_audio");
Check(s.Active, "sequence_has_no_local_time_completion_or_damage");
s.Retire(1);
Check(!s.Active && Send(176, 7, damage: 5) == UnarmedVisualAction.None, "explicit_scope_cancel_retirement");
Check(!s.BindAccepted188(1, id) && s.BindAccepted188(2, id with { Serial = 8, Instance = 20 }), "retirement_keeps_monotonic_owner");
Check(s.Observe(2, id, 1, 193, 11001, 1) == UnarmedVisualAction.None, "prior_cast_cannot_reappear");
Console.WriteLine("FINALPASS " + checks + " actual_source_parser_and_presentation_sequence; synthetic_receipts; no_Host_TCP_or_rendered_audio_claim");
