using System.Text.Json.Serialization;
namespace Jianxia2.Server.GS.PassiveRegeneration1228;

public readonly record struct Contributions([property: JsonRequired] int Point, [property: JsonRequired] int Percent);
public sealed record HpWrite(string Operation, int Before, int Delta, int After);
public sealed record HpResult(int Before, int After, int PointDelta, int PercentDelta,
    bool ConsumerSkippedByDeathFlag, IReadOnlyList<HpWrite> Writes);

/// <summary>Finite recovered GS1228 arithmetic and local HP consumption, not a
/// complete heartbeat. See runtime1228/binary-evidence.json and golden-vectors.
/// The Source* functions preserve signed32 source arithmetic; Consume adds NEW
/// explicit finite-domain admission before calculating any HP writes.</summary>
public static class Recovered_RegenerationMath
{
    public const int SkillId = 1228;
    public const int MaximumSourceLevel = 8;
    public const string SourceLuaBlob = "3073d6b1f019774cfc445052a5db6bef591c472a";
    public const string SourceElfSha256 = "ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf";

    public static Contributions SourceValues(int level)
    {
        if (level is < 1 or > MaximumSourceLevel)
            throw new Unsupported1228Input("source_level_outside_1_8");
        return new(25 * level, level <= 3 ? 1 : level <= 6 ? 2 : 3);
    }

    // 0x60abe0 mode1: signed32 saturation, including raw removal.
    public static int SourceSaturatingAdd(int value, int delta)
        => (int)Math.Clamp((long)value + delta, int.MinValue, int.MaxValue);

    // ID4 -> 0x71cff0 -> slot0x62, ID6 -> 0x71d0c8 -> slot0x64.
    // Native dispatch order follows the evaluated Lua state list: percent then
    // point. These independent slots have no interleaving callbacks in this slice.
    public static Contributions SourceApply(Contributions aggregate, Contributions snapshot, bool remove)
        => new(SourceSaturatingAdd(aggregate.Point, remove ? unchecked(-snapshot.Point) : snapshot.Point),
            SourceSaturatingAdd(aggregate.Percent, remove ? unchecked(-snapshot.Percent) : snapshot.Percent));

    // 0x5b1176..0x5b1249: threshold is strictly >10000; native multiplication
    // wraps BEFORE low-HP division. C# signed integer division truncates to zero.
    public static int SourcePercentDelta(int maxHp, int percent)
        => maxHp > 10000 ? unchecked((maxHp / 100) * percent) : unchecked(maxHp * percent) / 100;

    public static HpResult Consume(HpInputs inputs, ExecutionPurpose purpose)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        int hp = Admission.Read(inputs.Hp, purpose, "hp");
        int maximum = Admission.Read(inputs.MaxHp, purpose, "max_hp");
        int point = Admission.Read(inputs.PointSlot62, purpose, "point_slot62");
        int percent = Admission.Read(inputs.PercentSlot64, purpose, "percent_slot64");
        int cantRestore = Admission.Read(inputs.CantRestoreLifeSlotC6, purpose, "cant_restore_life_c6", true);
        int slot188 = Admission.Read(inputs.Slot188, purpose, "slot188", true);
        int slot189 = Admission.Read(inputs.Slot189, purpose, "slot189", true);
        bool dead = Admission.Read(inputs.DeadFlag80, purpose, "dead_flag80", true);
        int frame = Admission.Read(inputs.SharedFrame, purpose, "shared_frame");
        Admission.Require(inputs.DeathQueueResolved, purpose, "death_queue_resolved", true);
        Admission.Require(inputs.EarlierHeartbeatEffectsResolved, purpose, "earlier_heartbeat_effects_resolved", true);
        Admission.Require(inputs.NoInterleavingHpOrMaxHpWrites, purpose, "no_interleaving_hp_writes");
        Admission.Require(inputs.SingleActorInvocationForFrame, purpose, "single_actor_invocation_for_frame");
        if (frame < 0 || (purpose == ExecutionPurpose.SourceFaithfulHost && frame == 0))
            throw new Unsupported1228Input("frame_outside_normal_incremented_clock_domain");
        if (maximum < 1 || point < 0 || percent < 0)
            throw new Unsupported1228Input("outside_positive_contribution_domain");
        if (slot188 != 0 || slot189 != 0)
            throw new Unsupported1228Input("unclosed_hp_writer_modifier");
        if (!dead && hp <= 0)
            throw new Unsupported1228Input("unclosed_hp_zero_death_lifecycle");
        int calculatedPercent = SourcePercentDelta(maximum, percent);
        // NEW admission restriction, NOT an original GS rejection. Check even
        // when this frame would skip healing so unsupported inputs never enter.
        if (calculatedPercent < 0)
            throw new Unsupported1228Input("unclosed_negative_percent_writer");
        int before = hp, pointDelta = 0, percentDelta = 0;
        List<HpWrite> writes = [];
        if (!dead && frame % 9 == 0)
        {
            if (frame % 180 == 0 && cantRestore == 0)
            {
                pointDelta = point;
                int next = SourceSaturatingAdd(hp, pointDelta);
                writes.Add(new("point_slot62", hp, pointDelta, next)); hp = next;
                if (percent != 0)
                {
                    percentDelta = calculatedPercent;
                    next = SourceSaturatingAdd(hp, percentDelta);
                    writes.Add(new("percent_slot64", hp, percentDelta, next)); hp = next;
                }
            }
            if (hp > maximum)
            {
                writes.Add(new("shared_late_max_clamp", hp, maximum - hp, maximum)); hp = maximum;
            }
        }
        return new(before, hp, pointDelta, percentDelta, dead, writes.AsReadOnly());
    }
}
