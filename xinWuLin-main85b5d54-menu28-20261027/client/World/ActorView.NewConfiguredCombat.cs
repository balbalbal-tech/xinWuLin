using Godot;
namespace Jianxia2.Client.World;

public partial class ActorView
{
    private long _newConfiguredCombatLife;
    // Only the NEW map1 source-bound placeholder adapter calls this. Other actor systems are untouched.
    internal bool ApplyNewConfiguredCombatHealth(long generation, long targetRevision, int hp, int maxHp)
    {
        if (!NativePresentation || ModelPath != "res://assets/characters/monster_10019.gltf" || generation is <= 0 or > int.MaxValue || generation < _newConfiguredCombatLife || targetRevision < 1 || hp is < 0 or > 100 || maxHp != 100) return false;
        if (generation != _newConfiguredCombatLife)
        {
            // A bar binds one life permanently. Retire it before the server's new life is displayed.
            if (_overheadHealth is not null)
            {
                _overheadHealth.Hide(); RemoveChild(_overheadHealth); _overheadHealth.QueueFree(); _overheadHealth = null;
            }
            _newConfiguredCombatLife = generation;
        }
        if (!SetOverheadHealth((int)generation, targetRevision, hp, maxHp)) return false;
        if (ActorOverheadHealthBar.ResourceDiagnostic != "original_bg_0033_bg_0038_ready") throw new InvalidDataException("combat_original_health_atlas_unavailable");
        if (hp == 0) SetSelected(false);
        UpdateState(Position, moving: false, dead: hp == 0, snap: true);
        Visible = hp > 0; // Explicit NEW disappearance, not recovered monster death animation/effect.
        return true;
    }
}
