using Godot;
using Jianxia2.Client.Business;

namespace Jianxia2.Client.UI;

/// <summary>Original sprite art selected by a separately documented NEW display
/// crosswalk. Does not change any server identity, binding, learned state or gate.</summary>
public static class CombatTestSkillIcons
{
    private static AtlasTexture? _unmappedIcon;
    public static bool TryResolve(CombatTestSkillView? skill, out CombatTestSkillIconIdentity? identity)
    {
        identity = null;
        return skill is not null && CombatTestSkillIconCatalog.TryResolve(skill.SkillId, skill.Name,
            skill.Faction, skill.Route, skill.SourceClientSkillId, out identity);
    }

    // SourceIcons owns its shared native atlas and cached sprite resources.
    // Callers must not dispose, resize or otherwise mutate the returned texture.
    // An unresolved identity stays null; there is no text/generic-art substitute.
    public static Texture2D? Get(CombatTestSkillView? skill) =>
        TryResolve(skill, out var identity) ? SourceIcons.Get(identity!.IconKey) : null;

    // NEW explicit unknown marker using the original generic skills-menu art.
    // This is NOT an assertion that the unknown skill owns this original icon.
    // UI must accompany it with an "unmapped" label/tooltip. Empty slots remain empty.
    public static Texture2D? GetUnmappedIcon()
    {
        if (_unmappedIcon is not null) return _unmappedIcon;
        if (SourceIcons.Get("icon_jiNeng") is not AtlasTexture source) return null;
        _unmappedIcon = new AtlasTexture { Atlas = source.Atlas, Region = source.Region,
            Margin = new Rect2(4, 4, 8, 8), FilterClip = true };
        return _unmappedIcon;
    }
}
