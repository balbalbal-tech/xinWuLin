using Jianxia2.Client.Business;
int count = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception("FAIL " + label); Console.WriteLine("PASS " + label); count++; }
Check(OriginalSkillUiCatalog.Careers.Count == 22, "original_22_careers");
Check(OriginalSkillUiCatalog.Studies.Count == 395, "original_395_study_rows");
Check(OriginalSkillUiCatalog.Studies.Select(x => x.Id).Distinct().Count() == 395, "study_ids_unique");
foreach (var c in OriginalSkillUiCatalog.Careers)
{
    Check(OriginalSkillUiProjection.Career(c.GsSect, c.GsRoute) == c, "career_exact_pair_" + c.Id);
    Check(Enumerable.Range(97, 3).Count(i => OriginalSkillUiProjection.Study(c.Id, i) is not null) == (c.Id == 10 ? 2 : 3), "career_original_basic_count_" + c.Id);
}
Check(OriginalSkillUiProjection.Career(0, 0) is null, "test_sect_zero_has_no_invented_career");
Check(OriginalSkillUiProjection.Career(1, 18) is null, "cross_sect_route_rejected");
Check(OriginalSkillUiProjection.Career(999, 999) is null, "unknown_career_rejected");
var study = OriginalSkillUiProjection.Study(3, 3)!;
Check(study.ClientSkillId == 11069 && study.Name == "罗汉拳", "original_luohan_study_303");
var skill = new CombatTestSkillView(35, "罗汉拳", 1, 4, 3, 7, true, "", "拳套", 11069, MaximumExecutableLevel: 3);
var snapshot = new CombatTestSkillBookSnapshot(7, 1, 2, "qa", true, 0, [skill], 0, true);
Check(OriginalSkillUiProjection.Learned(study, snapshot) == skill, "saved_exact_identity_projects_learned");
Check(OriginalSkillUiProjection.Learned(study, snapshot with { Saved = false }) is null, "unsaved_does_not_grant");
Check(OriginalSkillUiProjection.Learned(study, snapshot with { Skills = [] }) is null, "catalog_does_not_grant");
Check(OriginalSkillUiProjection.Learned(study, snapshot with { Skills = [skill with { Name = "假罗汉拳" }] }) is null, "wrong_name_rejected");
Check(OriginalSkillUiProjection.Learned(study, snapshot with { Skills = [skill with { SourceClientSkillId = 11036 }] }) is null, "wrong_source_rejected");
Check(OriginalSkillUiProjection.Learned(study, snapshot with { Skills = [skill, skill] }) is null, "ambiguous_identity_rejected");
Check(OriginalSkillUiProjection.Learned(study, snapshot with { Skills = [skill with { Level = 0 }] }) is null, "zero_level_rejected");
var book = new CombatTestSkillBook();
Check(book.Observe(snapshot) && book.Select(35, 2) && book.Bind(0), "original_level_slot_uses_server_book");
Check(book.Bindings[0] == new CombatTestSkillBinding(35, 2), "selected_level_preserved");
Check(!book.Select(35, 4), "unlearned_level_cannot_bind");
Check(!book.Observe(snapshot with { Revision = 1 }), "older_snapshot_rejected");
foreach (int start in new[] { 5, 8, 11, 14, 17, 20 })
    Check(Enumerable.Range(start, 3).All(i => OriginalSkillUiProjection.Study(6, i) is not null), "wudang_original_three_slots_" + start);
Console.WriteLine("SUMMARY " + count);
