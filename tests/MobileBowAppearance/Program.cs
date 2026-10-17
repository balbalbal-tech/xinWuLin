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
var source = new CombatTestItemSnapshot { Genre=0, Detail=4, Particular=108, Name="竹木弓", AllowedEquipmentSlot=2,
    Quantity=1, WeaponType=4, SourceCatalogSha256=CombatTestEquipmentAppearance.WeaponSourceSha256 };
var bow = CombatTestEquipmentAppearance.BambooBow;
Check(CombatTestEquipmentAppearance.Find(source)==bow && CombatTestEquipmentAppearance.Registered(bow), "exact_gs_tuple_registered");
Check(bow.UnityItem==1008 && bow.Model==4237 && bow.HandType==1 && bow.Resource=="wea_bow_3", "exact_original_model_and_left_hand");
foreach (var wrong in new[] { source with { Particular=17219 }, source with { Name="竹木弓同名替代" }, source with { WeaponType=7 },
    source with { SourceCatalogSha256="wrong" }, source with { Quantity=2 }, source with { AllowedEquipmentSlot=10 } })
    Check(CombatTestEquipmentAppearance.Find(wrong) is null, "wrong_gs_identity_not_mapped");
Check(bow.SourceSocket=="$zuoshou", "source_left_socket");
Check(!CombatTestEquipmentAppearance.Registered(bow with { HandType=2 }), "mutated_hand_not_registered");
Check(!CombatTestEquipmentAppearance.Registered(bow with { Resource="wea_bow_4" }), "mutated_resource_not_registered");
bool unknownHandRejected=false;try { _=(bow with { HandType=3 }).SourceSocket; } catch(InvalidDataException) { unknownHandRejected=true; }
Check(unknownHandRejected,"unclosed_dual_hand_not_aliased");
foreach(var previous in new[]{CombatTestEquipmentAppearance.Blade,CombatTestEquipmentAppearance.Staff,CombatTestEquipmentAppearance.OriginalSword,CombatTestEquipmentAppearance.OriginalBlade,CombatTestEquipmentAppearance.OriginalStaff,CombatTestEquipmentAppearance.IronSpear})
    Check(previous.SourceSocket=="$youshou", "existing_right_socket_"+previous.UnityItem);
Check(CombatTestEquipmentAppearance.Description(source).Contains("原左手挂点"),"left_socket_description");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1008)]).Weapon==bow, "mobile_type1008_exact_model");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1008)], true).Weapon==bow, "remote_walk_preserves_bow");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1090)]).Weapon is null, "unadmitted_alternate_type_not_inferred");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1008, 9)]).Weapon is null, "wrong_mobile_slot_not_mapped");
Check(OrdinaryPlayerEquipmentAppearance.Select([Weapon(1008, 10, 2)]).Weapon is null, "wrong_mobile_count_not_mapped");
Check(OrdinaryPlayerEquipmentAppearance.Select([]).Weapon is null, "unequip_clears_model");
Check(SourceEquippedLocomotion.ThirdClass(1008)==5 && SourceEquippedLocomotion.ThirdClass(1090)==-1, "exact_mobile_third_class");
foreach (var (running,walking,index,clip) in new[] { (false,false,10500,"g_stand2_m1"), (true,true,10502,"g_move_m1"), (true,false,10503,"g_walk_m1") })
{
    var actual=SourceEquippedLocomotion.Select(1,5,running,walking);
    Check(actual.Index==index && actual.SourceClip==clip && !actual.Diagnostic.Contains("fallback"), clip+"_original_state");
}
Check(SourceEquippedLocomotion.Select(2,5,false).SourceClip=="", "female_bow_not_invented");
bool femaleWalkRejected=false;try { _=SourceEquippedLocomotion.Select(2,5,true,true); }
catch(InvalidOperationException e) when(e.Message=="source_walk_contract") { femaleWalkRejected=true; }
Check(femaleWalkRejected, "female_bow_walk_not_invented");
foreach (uint type in new uint[] { 1001,1010,2249,2171,2177 })
{
    var actual=OrdinaryPlayerEquipmentAppearance.Select([Weapon(type)],true);
    int cls=SourceEquippedLocomotion.ThirdClass(type);
    Check(actual.Weapon is not null && SourceEquippedLocomotion.Select(1,cls,true,true).SourceClip==(cls==9?"c_move_m1":"d_move_m1") &&
        SourceEquippedLocomotion.Select(1,cls,true).SourceClip==(cls==9?"c_walk_m1":"d_walk_m1"), "existing_weapon_"+type+"_unchanged");
}
var icon=CombatTestItemIconCatalog.Find(source);
Check(icon is not null && icon==CombatTestItemIconCatalog.FindMobile(1008) && icon.IconId==30619 && icon.IconKey=="UI_Item:wea_gon_001a0", "original_bow_icon_identity");
Check(icon is { X:1494,Y:980,Width:88,Height:94,Left:14,Top:14,Right:18,Bottom:12 } && icon.TexturePath=="res://assets/ui/source/UI_Item_d6c2b728b1.png", "original_atlas_rect_and_padding");
Check(CombatTestItemIconCatalog.FindMobile(1090) is null && CombatTestItemIconCatalog.FindMobile(999999) is null, "unknown_mobile_icon_not_inferred");
foreach(uint type in new uint[]{1001,1010,2249,2171,2177,7595}) Check(CombatTestItemIconCatalog.FindMobile(type) is not null, "existing_icon_"+type+"_preserved");
Check(SourceEquippedLocomotion.Select(1,7,true,true).SourceClip=="q_move_m1" && SourceEquippedLocomotion.Select(1,7,true).SourceClip=="q_walk_m1" && OrdinaryPlayerEquipmentAppearance.Select([Weapon(1006)]).Weapon==CombatTestEquipmentAppearance.IronSpear,"published_spear_selection_preserved");
if(args.Length!=1 || !Path.IsPathRooted(args[0])) throw new ArgumentException("Pass the absolute complete project root.");
byte[] bytes=File.ReadAllBytes(Path.Combine(args[0],"client/LocomotionSource/bow-clips.json.gz"));
using var manifest=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0],"client/LocomotionSource/bow-manifest.json")));
Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()==manifest.RootElement.GetProperty("bundle").GetProperty("sha256").GetString(), "bundle_exact_source_manifest_hash");
using var stream=new MemoryStream(bytes);using var gzip=new GZipStream(stream,CompressionMode.Decompress);using var doc=JsonDocument.Parse(gzip);
var clips=doc.RootElement.GetProperty("clips").EnumerateArray().ToArray();
Check(doc.RootElement.GetProperty("version").GetInt32()==1 && clips.Length==3, "three_original_bow_clips");
foreach(var (name,duration) in new[]{("g_stand2_m1",1.6666667),("g_move_m1",.9333334),("g_walk_m1",.6333334)})
{
    var clip=clips.Single(c=>c.GetProperty("name").GetString()==name);
    var tracks=clip.GetProperty("tracks").EnumerateArray().ToArray();
    Check(tracks.Length==123 && tracks.Select(t=>(t.GetProperty("path").GetString(),t.GetProperty("kind").GetString())).Distinct().Count()==123 &&
        clip.GetProperty("rate").GetInt32()==30 && Math.Abs(clip.GetProperty("duration").GetDouble()-duration)<1e-9, name+"_exact_curve_shape_and_extent");
}
using var pins=JsonDocument.Parse(File.ReadAllBytes(Path.Combine(args[0],"docs/mobile-bow-appearance/SOURCE_PINS.json")));
int modelAssetsVerified=0, modelAssetsSkipped=0;
foreach(var asset in pins.RootElement.GetProperty("existingModelAssets").EnumerateArray())
{
    string relative=asset.GetProperty("path").GetString()!;
    string assetPath=Path.Combine(args[0],relative);
    if(!File.Exists(assetPath)) { modelAssetsSkipped++; Console.WriteLine("SKIP existing_model_bytes_not_restored "+relative+" expected="+asset.GetProperty("gitBlob").GetString()); continue; }
    byte[] raw=File.ReadAllBytes(assetPath);
    byte[] header=System.Text.Encoding.ASCII.GetBytes("blob "+raw.Length+"\0");
    Check(Convert.ToHexString(SHA1.HashData(header.Concat(raw).ToArray())).ToLowerInvariant()==asset.GetProperty("gitBlob").GetString(),"existing_model_asset_"+relative); modelAssetsVerified++;
}
Console.WriteLine(JsonSerializer.Serialize(new { passed=true, checks, modelAssetsVerified, modelAssetsSkipped, scope="Production pure selectors, exact item/icon mapping and pinned three-clip bundle; no issuance, inventory, TCP or visual claim" }));
