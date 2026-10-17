using Jianxia2.Client.Business;
using Jianxia2.Client.World;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); checks++; Console.WriteLine("PASS " + name); }
ItemInSlot Weapon(uint type, uint slot = 10, uint count = 1) => new() { Slot = slot, Item = new() { TypeId = type, Count = count } };
var source = new CombatTestItemSnapshot { Genre=0, Detail=6, Particular=97, Name="铁枪", AllowedEquipmentSlot=2,
    Quantity=1, WeaponType=6, SourceCatalogSha256=CombatTestEquipmentAppearance.WeaponSourceSha256 };
var spear = CombatTestEquipmentAppearance.IronSpear;
Check(CombatTestEquipmentAppearance.Find(source)==spear && CombatTestEquipmentAppearance.Registered(spear), "exact_gs_tuple_registered");
Check(spear.UnityItem==1006 && spear.Model==3008 && spear.HandType==2 && spear.Resource=="wea_spear_4", "exact_original_model_and_right_hand");
foreach (var wrong in new[] { source with { Particular=17219 }, source with { Name="铁枪同名替代" }, source with { WeaponType=7 },
    source with { SourceCatalogSha256="wrong" }, source with { Quantity=2 }, source with { AllowedEquipmentSlot=10 } })
    Check(CombatTestEquipmentAppearance.Find(wrong) is null, "wrong_gs_identity_not_mapped");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1006)]).Weapon==spear, "mobile_type1006_exact_model");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1006)], true).Weapon==spear, "remote_walk_preserves_spear");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1088)]).Weapon is null, "unadmitted_alternate_type_not_inferred");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1006, 9)]).Weapon is null, "wrong_mobile_slot_not_mapped");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1006, 10, 2)]).Weapon is null, "wrong_mobile_count_not_mapped");
Check(OrdinaryPlayerEquipmentAppearance.Select([]).Weapon is null, "unequip_clears_model");
Check(SourceEquippedLocomotion.ThirdClass(1006)==7 && SourceEquippedLocomotion.ThirdClass(1088)==-1, "exact_mobile_third_class");
foreach (var (running,walking,index,clip) in new[] { (false,false,10700,"q_stand2_m1"), (true,true,10702,"q_move_m1"), (true,false,10703,"q_walk_m1") })
{
    var actual=SourceEquippedLocomotion.Select(1,7,running,walking);
    Check(actual.Index==index && actual.SourceClip==clip && !actual.Diagnostic.Contains("fallback"), clip+"_original_state");
}
Check(SourceEquippedLocomotion.Select(2,7,false).SourceClip=="", "female_spear_not_invented");
bool femaleWalkRejected=false;try { _=SourceEquippedLocomotion.Select(2,7,true,true); }
catch(InvalidOperationException e) when(e.Message=="source_walk_contract") { femaleWalkRejected=true; }
Check(femaleWalkRejected, "female_spear_walk_not_invented");
foreach (uint type in new uint[] { 1001,1010,2249,2171,2177 })
{
    var actual=OrdinaryPlayerEquipmentAppearance.Select([Weapon(type)],true);
    int cls=SourceEquippedLocomotion.ThirdClass(type);
    Check(actual.Weapon is not null && SourceEquippedLocomotion.Select(1,cls,true,true).SourceClip==(cls==9?"c_move_m1":"d_move_m1") &&
        SourceEquippedLocomotion.Select(1,cls,true).SourceClip==(cls==9?"c_walk_m1":"d_walk_m1"), "existing_weapon_"+type+"_unchanged");
}
var icon=CombatTestItemIconCatalog.Find(source);
Check(icon is not null && icon==CombatTestItemIconCatalog.FindMobile(1006) && icon.IconId==10006 && icon.IconKey=="UI_Item_1:wea_qan_001a0", "original_spear_icon_identity");
Check(icon is { X:766,Y:1182,Width:112,Height:108,Left:8,Top:12,Right:0,Bottom:0 } && icon.TexturePath=="res://assets/ui/source/UI_Item_1_48766e6738.png", "original_atlas_rect_and_padding");
Check(CombatTestItemIconCatalog.FindMobile(1088) is null && CombatTestItemIconCatalog.FindMobile(999999) is null, "unknown_mobile_icon_not_inferred");
foreach(uint type in new uint[]{1001,1010,2249,2171,2177,7595}) Check(CombatTestItemIconCatalog.FindMobile(type) is not null, "existing_icon_"+type+"_preserved");
if(args.Length!=1 || !Path.IsPathRooted(args[0])) throw new ArgumentException("Pass the absolute complete project root.");
byte[] bytes=File.ReadAllBytes(Path.Combine(args[0],"client/LocomotionSource/spear-clips.json.gz"));
using var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0],"client/LocomotionSource/spear-manifest.json")));
Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==manifest.RootElement.GetProperty("bundle").GetProperty("sha256").GetString(), "bundle_exact_source_manifest_hash");
using var stream=new MemoryStream(bytes);using var gzip=new GZipStream(stream,CompressionMode.Decompress);using var doc=JsonDocument.Parse(gzip);
var clips=doc.RootElement.GetProperty("clips").EnumerateArray().ToArray();
Check(doc.RootElement.GetProperty("version").GetInt32()==1 && clips.Length==3, "three_original_spear_clips");
foreach(var (name,duration) in new[]{("q_stand2_m1",1.2666668),("q_move_m1",.9333334),("q_walk_m1",.6333334)})
{
    var clip=clips.Single(c=>c.GetProperty("name").GetString()==name);
    var tracks=clip.GetProperty("tracks").EnumerateArray().ToArray();
    Check(tracks.Length==123 && tracks.Select(t=>(t.GetProperty("path").GetString(),t.GetProperty("kind").GetString())).Distinct().Count()==123 &&
        clip.GetProperty("rate").GetInt32()==30 && Math.Abs(clip.GetProperty("duration").GetDouble()-duration)<1e-9, name+"_exact_curve_shape_and_extent");
}
Console.WriteLine(JsonSerializer.Serialize(new { passed=true, checks, scope="Production pure selectors, exact item/icon mapping and pinned three-clip bundle; no issuance, inventory, TCP or visual claim" }));
