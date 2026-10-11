using Godot;
using System.Text.Json;
using Jianxia2.Client.Business;
using Jianxia2.Client.UI;

namespace Jianxia2.Client.QA;

// Real original PNG/AtlasTexture smoke. UI layout and actual screen pixels have
// their own integration probes; this fixture never connects to a server.
public partial class CombatTestSkillIconsProbe : Node
{
    private readonly List<string> _checks = [];
    private void Check(bool pass, string label)
    {
        if (!pass) throw new InvalidOperationException(label);
        _checks.Add(label); GD.Print("PASS " + label);
    }
    public override void _Ready()
    {
        string status = "FAIL", error = "";
        CombatTestRuntimeProducer.Evidence? producer = null;
        try
        {
            using var runtime = JsonDocument.Parse(Godot.FileAccess.GetFileAsString("res://assets/ui/source/runtime-skill-ui.json"));
            var skills = runtime.RootElement.GetProperty("skills"); var icons = runtime.RootElement.GetProperty("icons");
            using var original = Image.LoadFromFile(ProjectSettings.GlobalizePath("res://assets/ui/source/UI_Skill_2d6a19a9b3.png"));
            Check(original.GetWidth() == 2048 && original.GetHeight() == 2048, "original_atlas_2048_square");
            Check(CombatTestSkillIcons.Get(null) is null, "null_view_no_fallback");
            Texture2D? sharedAtlas = null;
            Check(CombatTestSkillIconCatalog.Entries.Count == 743, "743_explicit_original_or_family_icons");
            Check(CombatTestSkillIconCatalog.Entries.Count(r => !r.FamilyIcon) == 362 &&
                CombatTestSkillIconCatalog.Entries.Count(r => r.FamilyIcon) == 381, "362_root_381_labeled_family_icons");
            foreach (var row in CombatTestSkillIconCatalog.Entries)
            {
                var view = new CombatTestSkillView(row.GsSkillId, row.Name, row.Faction, row.Route,
                    1, 1, false, "not_executable", "server only", SourceClientSkillId: 0);
                var source = skills.GetProperty(row.ClientSkillId.ToString());
                Check(source.GetProperty("name").GetString() == row.ClientSkillName && source.GetProperty("iconId").GetInt32() == row.IconId &&
                    source.GetProperty("iconKey").GetString() == row.IconKey, "original_client_icon_identity_" + row.GsSkillId);
                var texture = CombatTestSkillIcons.Get(view);
                Check(texture is AtlasTexture, "native_atlas_texture_" + row.GsSkillId);
                var atlas = (AtlasTexture)texture!;
                var icon = icons.GetProperty(row.IconKey); var rect = icon.GetProperty("rect"); var pad = icon.GetProperty("padding");
                var expected = new Rect2(rect[0].GetSingle(), rect[1].GetSingle(), rect[2].GetSingle(), rect[3].GetSingle());
                var margin = new Rect2(pad[0].GetSingle(), pad[1].GetSingle(), pad[0].GetSingle() + pad[2].GetSingle(), pad[1].GetSingle() + pad[3].GetSingle());
                Check(atlas.Region == expected && atlas.Margin == margin && atlas.FilterClip, "exact_sprite_region_padding_" + row.GsSkillId);
                Check(ReferenceEquals(texture, CombatTestSkillIcons.Get(view)), "repeated_lookup_shared_sprite_" + row.GsSkillId);
                if (sharedAtlas is null)
                {
                    sharedAtlas = atlas.Atlas;
                    using var uploaded = sharedAtlas.GetImage();
                    Check(uploaded.GetWidth() == original.GetWidth() && uploaded.GetHeight() == original.GetHeight() &&
                        uploaded.GetData().SequenceEqual(original.GetData()), "native_atlas_pixels_equal_original_png_decode");
                }
                Check(ReferenceEquals(sharedAtlas, atlas.Atlas), "one_shared_original_atlas_" + row.GsSkillId);
                bool visible = false;
                for (int y = (int)expected.Position.Y; y < (int)expected.End.Y && !visible; y++)
                    for (int x = (int)expected.Position.X; x < (int)expected.End.X; x++)
                        if (original.GetPixel(x, y).A > 0) { visible = true; break; }
                Check(visible, "original_sprite_not_all_transparent_" + row.GsSkillId);
                Check(CombatTestSkillIcons.Get(view with { SourceClientSkillId = row.ClientSkillId }) == texture,
                    "matching_explicit_source_identity_" + row.GsSkillId);
                Check(CombatTestSkillIcons.Get(view with { SourceClientSkillId = row.ClientSkillId + 1 }) is null &&
                    CombatTestSkillIcons.Get(view with { Name = row.Name + " " }) is null &&
                    CombatTestSkillIcons.Get(view with { Faction = row.Faction + 1 }) is null,
                    "mismatched_identity_has_no_art_" + row.GsSkillId);
            }
            Check(CombatTestSkillIcons.Get(new CombatTestSkillView(354, "毒蛊", 4, 0, 1, 1, true, "", "")) is null,
                "ambiguous_gs_name_has_no_placeholder");
            var generic = CombatTestSkillIcons.GetUnmappedIcon();
            Check(generic is AtlasTexture marker && marker.Region == new Rect2(221, 641, 72, 72) &&
                marker.Margin == new Rect2(4, 4, 8, 8) && marker.FilterClip, "explicit_unmapped_original_generic_skills_art");
            Check(ReferenceEquals(generic, CombatTestSkillIcons.GetUnmappedIcon()), "unmapped_marker_shared_no_reallocation");
            producer = CombatTestRuntimeProducer.Capture(GetType().Assembly);
            status = "PASS";
        }
        catch (Exception ex) { error = ex.ToString(); GD.PrintErr(error); }
        var result = JsonSerializer.Serialize(new { status, checks = _checks.Count, assertions = _checks, error, producer,
            mapped = 743, rootIcons = 362, familyIcons = 381, scope = "original native atlas and display identity only; no integrated UI pixels or Host cast" });
        string output = OS.GetEnvironment("JIANXIA_SKILL_ICON_PROBE_OUTPUT");
        if (!string.IsNullOrWhiteSpace(output)) System.IO.File.WriteAllText(output, result + "\n");
        GD.Print("COMBAT_TEST_SKILL_ICONS_RESULT " + result);
        GetTree().Quit(status == "PASS" ? 0 : 1);
    }
}
