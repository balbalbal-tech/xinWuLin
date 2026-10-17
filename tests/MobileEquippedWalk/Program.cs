using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using System.IO.Compression;
using System.Text.Json;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; Console.WriteLine("PASS " + name); }
ItemInSlot Weapon(uint type) => new() { Slot = 10, Item = new() { TypeId = type, Count = 1 } };
foreach (uint type in new uint[] { 1001, 1010, 2249, 2171, 2177 })
{
    var idle = OrdinaryPlayerEquipmentAppearance.Select([Weapon(type)]);
    var walk = OrdinaryPlayerEquipmentAppearance.Select([Weapon(type)], walking: true);
    Check(walk.Weapon is not null && walk.Weapon == idle.Weapon, $"item_{type}_walk_keeps_authoritative_weapon");
    int thirdClass = SourceEquippedLocomotion.ThirdClass(type);
    var actualWalk = SourceEquippedLocomotion.Select(1, thirdClass, running: true, walking: true);
    var actualRun = SourceEquippedLocomotion.Select(1, thirdClass, running: true);
    Check(actualWalk.Index == 10002 + thirdClass * 100 && actualWalk.SourceClip == (thirdClass == 9 ? "c_move_m1" : "d_move_m1"), $"item_{type}_exact_original_walk2");
    Check(actualRun.Index == 10003 + thirdClass * 100 && actualRun.SourceClip == (thirdClass == 9 ? "c_walk_m1" : "d_walk_m1"), $"item_{type}_accepted_run3_unchanged");
}
Check(SourceEquippedLocomotion.Select(1, 0, true, true).SourceClip == "z_move_m1", "unarmed_walk_unchanged");
Check(SourceEquippedLocomotion.Select(1, 4, false, true).SourceClip == "d_stand2_m1", "stopped_walk_mode_original_stand");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(999999)], true).Weapon is null, "unknown_item_not_invented");
Check(OrdinaryPlayerEquipmentAppearance.Select([], true).Weapon is null, "unequip_clears_weapon");
foreach (var pair in new[] { (1, 5), (1, -1), (2, 3), (2, 9) })
{
    bool rejected = false;
    try { _ = SourceEquippedLocomotion.Select(pair.Item1, pair.Item2, true, true); }
    catch (InvalidOperationException error) when (error.Message == "source_walk_contract") { rejected = true; }
    Check(rejected, $"unsupported_walk_{pair.Item1}_{pair.Item2}_not_guessed");
}
if (args.Length != 1) throw new ArgumentException("Pass the absolute project root.");
using var file = File.OpenRead(Path.Combine(args[0], "client/LocomotionSource/equipped-walk-clips.json.gz"));
using var gzip = new GZipStream(file, CompressionMode.Decompress);
using var document = JsonDocument.Parse(gzip);
var clips = document.RootElement.GetProperty("clips").EnumerateArray().ToArray();
Check(document.RootElement.GetProperty("version").GetInt32() == 1 && clips.Length == 2, "two_exact_walk_clips");
foreach (var name in new[] { "d_move_m1", "c_move_m1" })
{
    var clip = clips.Single(c => c.GetProperty("name").GetString() == name);
    Check(clip.GetProperty("tracks").GetArrayLength() == 123 && clip.GetProperty("rate").GetInt32() == 30 && Math.Abs(clip.GetProperty("duration").GetDouble() - .9333334) < 1e-9, name + "_authored_curve_extent");
}
Console.WriteLine(JsonSerializer.Serialize(new { passed = true, checks, scope = "Production pure equipment and locomotion selectors plus pinned curve bundle; no TCP or visual claim" }));
