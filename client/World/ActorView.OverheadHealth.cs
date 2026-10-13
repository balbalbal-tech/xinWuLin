using Godot;

namespace Jianxia2.Client.World;

public partial class ActorView
{
    private ActorOverheadHealthBar? _overheadHealth;
    internal ActorOverheadHealthBar? OverheadHealth => _overheadHealth;

    // Exactly one persistent draw node per actor life. Generation replacement
    // already replaces the owning ActorView; a stale life cannot retarget it.
    internal bool SetOverheadHealth(int generation, long revision, int hp, int maxHp)
    {
        if (EntityId == 0 || generation <= 0 || revision < 0 || maxHp <= 0 || hp < 0 || hp > maxHp) return false;
        if (_overheadHealth is null)
        {
            _overheadHealth = new ActorOverheadHealthBar();
            _overheadHealth.Bind(this, generation);
            AddChild(_overheadHealth);
        }
        return _overheadHealth.Apply(EntityId, generation, revision, hp, maxHp);
    }
}
