using Jianxia2.Client.Business;
using System.Text.Json;

int checks = 0;
var assertions = new List<string>();
void Check(bool pass, string name) { if (!pass) throw new InvalidOperationException(name); checks++; assertions.Add(name); Console.WriteLine("PASS ICONS " + name); }
bool Resolve(CombatTestSkillIconIdentity row, int source, out CombatTestSkillIconIdentity? value) =>
    CombatTestSkillIconCatalog.TryResolve(row.GsSkillId, row.Name, row.Faction, row.Route, source, out value);
Check(CombatTestSkillIconCatalog.Entries.Count == 743, "743_explicit_icons");
Check(CombatTestSkillIconCatalog.Entries.Count(r => !r.FamilyIcon) == 362, "362_exact_unique_name_roots");
Check(CombatTestSkillIconCatalog.Entries.Count(r => r.FamilyIcon) == 381, "381_explicit_family_icons");
Check(CombatTestSkillIconCatalog.Entries.Select(r => r.GsSkillId).Distinct().Count() == 743, "unique_gs_ids");
Check(CombatTestSkillIconCatalog.Entries.Where(r => !r.FamilyIcon).Select(r => r.ClientSkillId).Distinct().Count() == 362, "unique_root_client_ids");
foreach (var row in CombatTestSkillIconCatalog.Entries)
{
    Check(Resolve(row, 0, out var zero) && zero == row, "zero_source_uses_explicit_new_crosswalk_" + row.GsSkillId);
    Check(Resolve(row, row.ClientSkillId, out var same) && same == row, "explicit_source_must_match_" + row.GsSkillId);
    Check(!Resolve(row, row.ClientSkillId + 1, out var wrong) && wrong is null, "wrong_source_rejected_" + row.GsSkillId);
    Check(!Resolve(row, -1, out _), "negative_source_rejected_" + row.GsSkillId);
    Check(!CombatTestSkillIconCatalog.TryResolve(row.GsSkillId, row.Name + " ", row.Faction, row.Route, 0, out _), "ordinal_name_no_trim_" + row.GsSkillId);
    Check(!CombatTestSkillIconCatalog.TryResolve(row.GsSkillId, row.Name, row.Faction + 1, row.Route, 0, out _), "faction_guard_" + row.GsSkillId);
    Check(!CombatTestSkillIconCatalog.TryResolve(row.GsSkillId, row.Name, row.Faction, row.Route + 1, 0, out _), "route_guard_" + row.GsSkillId);
    Check(!CombatTestSkillIconCatalog.TryResolve(row.ClientSkillId, row.Name, row.Faction, row.Route, 0, out _), "client_id_not_gs_id_" + row.GsSkillId);
    var origin = CombatTestSkillIconCatalog.Entries.Single(r => r.GsSkillId == row.SourceGsSkillId);
    Check(!origin.FamilyIcon && row.ClientSkillId == origin.ClientSkillId && row.ClientSkillName == origin.Name &&
        row.IconId == origin.IconId && row.IconKey == origin.IconKey, "explicit_original_root_picture_" + row.GsSkillId);
}
foreach (var (id, client, icon, key) in new (int, int, int, string)[]
{
    (24,11036,30045,"UI_Skill:zhan_mo_dao_fa"), (25,11040,30033,"UI_Skill:feng_mo_gun_fa"),
    (27,11037,30083,"UI_Skill:ran_mu_dao_fa"), (35,11069,30089,"UI_Skill:luo_han_quan"),
    (36,11070,30098,"UI_Skill:jia_ye_tui"), (78,11505,30307,"UI_Skill:yu_nv_jian_fa"),
    (110,11798,30149,"UI_Skill:liu_he_zhang_fa")
})
{
    var row = CombatTestSkillIconCatalog.Entries.Single(r => r.GsSkillId == id);
    Check(row.ClientSkillId == client && row.IconId == icon && row.IconKey == key, "original_exact_icon_chain_" + id);
}
foreach (int ambiguous in new[] { 354,388,389,390,356,391,392,393,358,394,395,396,360,397,398,399 })
    Check(!CombatTestSkillIconCatalog.Entries.Any(r => r.GsSkillId == ambiguous), "ambiguous_gs_name_no_guess_" + ambiguous);
Check(!CombatTestSkillIconCatalog.TryResolve(0, null, 0, 0, 0, out _), "null_and_unknown_rejected");
foreach (var (stage, parent) in new[] { (160,24),(161,24),(162,25),(177,35),(178,35),(179,36),(180,36) })
    Check(CombatTestSkillIconCatalog.Entries.Single(r => r.GsSkillId == stage) is { FamilyIcon: true } family && family.SourceGsSkillId == parent,
        "explicit_gs_family_chain_" + stage);
foreach (int rejected in new[] { 172,173,174,305,313,193,416 })
    Check(!CombatTestSkillIconCatalog.Entries.Any(r => r.GsSkillId == rejected), "ambiguous_cyclic_or_unmapped_parent_rejected_" + rejected);
Console.WriteLine(JsonSerializer.Serialize(new { status = "PASS", checks, assertions, mapped = 743, rootIcons = 362, familyIcons = 381,
    scope = "pure display identity crosswalk; no Godot, pixels, UI, server, or combat execution" }));
