namespace Jianxia2.Client.World;

// Presentation receipt only. Callers already admitted Saved/current-world data.
// No timers, damage formulas, interpolation, inferred max HP or resurrection.
internal sealed class OverheadHealthState(uint entityId, int generation)
{
    internal uint EntityId { get; } = entityId;
    internal int Generation { get; } = generation;
    internal long Revision { get; private set; } = -1;
    internal int Hp { get; private set; }
    internal int MaxHp { get; private set; }
    internal bool HasValue => Revision >= 0;
    internal float Fraction => HasValue ? (float)Hp / MaxHp : 0;
    // UnitIcon2D.ShowHpValue: exactly 0.5 is green; exactly 0.2 is yellow.
    internal string ColorName => Fraction >= .5f ? "green" : Fraction >= .2f ? "yellow" : "red";
    internal bool TryApply(uint entity, int life, long revision, int hp, int maxHp)
    {
        if (entity == 0 || entity != EntityId || life <= 0 || life != Generation ||
            revision < 0 || maxHp <= 0 || hp < 0 || hp > maxHp || revision < Revision ||
            revision == Revision && HasValue && (hp != Hp || maxHp != MaxHp)) return false;
        Revision = revision; Hp = hp; MaxHp = maxHp; return true;
    }
    // NEW: dead actors hide the bar. A visually held death keeps an EMPTY bar,
    // never the original slider's artificial 0.0011 nonzero minimum.
    internal bool Show(bool actorVisible, bool presentedDead, bool inViewport) =>
        HasValue && actorVisible && !presentedDead && inViewport;
}
