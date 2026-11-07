namespace XinWuLin.All31Combat.InstanceSource;

public readonly record struct AttackPair(int Minimum, int Maximum);
public readonly record struct WeaponTemplate(int Genre, int Detail, int Series,
    int MaximumDurability, int PhysicalPacked, int MagicPacked);
public readonly record struct RebuiltWeapon(int PhysicalPacked, int MagicPacked,
    int Series, ushort MaximumDurability, uint LocalFinalSeed, int LcgDraws);
public readonly record struct WeaponModifiers(int PrimaryType, int PrimaryPercent, int PrimaryFlat,
    int SecondaryType, int SecondaryPercent, int SecondaryFlat);
public readonly record struct EquippedWeapon(bool PlayerResolved, int EquipSlot2ItemIndex,
    bool ItemResolved, int Detail, ushort CurrentDurability, byte Active,
    int PhysicalPacked, int MagicPacked);
public enum ModifierSelection { None, Primary, Secondary }
public readonly record struct WeaponContribution(AttackPair Physical, AttackPair Magic,
    ModifierSelection Selection, bool Eligible);
public enum ResolvedAttackOverride { None, Maximum, Midpoint }
public readonly record struct DualAttackSample(int Attack, int Weapon, int ExternalRandDraws);

/// <summary>
/// Pure, bounded recovery of selected native weapon-pair stages. No actor store, clock,
/// global RNG, persistence, protocol, item grant or mobile fixed-profile integration.
/// Function addresses and exact bytes are pinned in docs/gs-foundation/equipment-attack-source.
/// </summary>
public static class EquipmentAttackSource
{
    public const uint QualityTimeBoundary = 0x52221300;
    public const int PhysicalMinimumAttribute = 0x1e;
    public const int PhysicalMaximumAttribute = 0x1f;
    public const int MagicMinimumAttribute = 0x20;
    public const int MagicMaximumAttribute = 0x21;

    // x86 sar high16 and and low16, deliberately asymmetric signedness.
    public static AttackPair DecodePair(int packed) => new(packed & 0xffff, packed >> 16);

    public static int PackPair(AttackPair pair)
    {
        if (pair.Minimum is < 0 or > ushort.MaxValue || pair.Maximum is < short.MinValue or > short.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(pair), "equipment_pair_unrepresentable");
        return unchecked((pair.Maximum << 16) + pair.Minimum);
    }

    /// <summary>
    /// NEW strict input boundary around the valid decimal/semicolon subset of 4b3a3a.
    /// Empty cell is zero. Single decimal occupies low16 only. Malformed, quoted,
    /// signed or out-of-range cells are rejected rather than imitating atoi ambiguity.
    /// </summary>
    public static int ParseSourceCell(string cell)
    {
        ArgumentNullException.ThrowIfNull(cell);
        if (cell.Length == 0) return 0;
        string[] parts = cell.Split(';');
        if (parts.Length is < 1 or > 2) throw new FormatException("equipment_pair_cell_invalid");
        int Read(string text, int maximum)
        {
            if (text.Length is < 1 or > 7 || text.Any(c => c < '0' || c > '9') ||
                !int.TryParse(text, System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture, out int result) || result > maximum)
                throw new FormatException("equipment_pair_cell_invalid");
            return result;
        }
        return PackPair(new(Read(parts[0], ushort.MaxValue), parts.Length == 1 ? 0 : Read(parts[1], short.MaxValue)));
    }

    /// <summary>
    /// 77c27e ordinary genre0/detail0..14 path, with actual item seed and creation time.
    /// Native saves/restores the global LCG; this implementation never touches a global stream.
    /// It does not choose a seed/time or pretend the template pair is the final item pair.
    /// </summary>
    public static RebuiltWeapon RebuildOrdinaryWeapon(WeaponTemplate template, uint itemSeed, uint creationTime)
    {
        if (template.Genre != 0 || template.Detail is < 0 or > 14)
            throw new ArgumentOutOfRangeException(nameof(template), "equipment_template_domain_not_recovered");
        if (template.MaximumDurability is < 0 or > ushort.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(template), "equipment_durability_unrepresentable");
        AttackPair physical = DecodePair(template.PhysicalPacked), magic = DecodePair(template.MagicPacked);
        ValidateTemplatePair(physical); ValidateTemplatePair(magic);
        var rng = new LocalLcg(itemSeed);
        int series = template.Series == -1 ? (int)rng.Next(5) + 1 : template.Series;
        // 77c450 consumes this draw even though 77c455 overwrites its result.
        _ = rng.Next((uint)(2 * (template.MaximumDurability / 20) + 1));
        int Rebuild(AttackPair pair)
        {
            // Native order is maximum, then minimum, physical before magic.
            int maximum = pair.Maximum == 0 ? 0 : QualityEndpoint(pair.Maximum, creationTime, rng);
            int minimum = pair.Minimum == 0 ? 0 : QualityEndpoint(pair.Minimum, creationTime, rng);
            if (minimum > maximum) minimum = maximum;
            return PackPair(new(minimum, maximum));
        }
        int physicalPacked = Rebuild(physical), magicPacked = Rebuild(magic);
        return new(physicalPacked, magicPacked, series, (ushort)template.MaximumDurability, rng.Seed, rng.Draws);
    }

    // This is only the weapon component at 6089ab..608bbf, not full actor attack recomputation.
    public static WeaponContribution ProjectWeaponContribution(EquippedWeapon item, WeaponModifiers modifiers)
    {
        if (!item.PlayerResolved || item.EquipSlot2ItemIndex <= 0 || !item.ItemResolved ||
            item.CurrentDurability == 0 || item.Active == 0)
            return new(default, default, ModifierSelection.None, false);
        int detailBit = 1 << (item.Detail & 31);
        ModifierSelection selection = ModifierSelection.None;
        int percent = 0, flat = 0;
        // Native compares exact equality, not (type & detailBit) != 0.
        if (modifiers.PrimaryType == 0 || modifiers.PrimaryType == detailBit)
        {
            selection = ModifierSelection.Primary;
            percent = modifiers.PrimaryPercent; flat = modifiers.PrimaryFlat;
        }
        else if (modifiers.SecondaryType == detailBit)
        {
            selection = ModifierSelection.Secondary;
            percent = modifiers.SecondaryPercent; flat = modifiers.SecondaryFlat;
        }
        int Apply(int endpoint) => unchecked(unchecked(endpoint * unchecked(100 + percent)) / 100 + flat);
        AttackPair Project(int packed)
        {
            AttackPair pair = DecodePair(packed);
            return new(Apply(pair.Minimum), Apply(pair.Maximum));
        }
        // Later full-actor stages/clamping in 60877c are deliberately not synthesized here.
        return new(Project(item.PhysicalPacked), Project(item.MagicPacked), selection, true);
    }

    /// <summary>
    /// 5c372a dual sampler. Actor pairs must already be produced by the real attribute owner.
    /// nextExternalRand supplies nonnegative original-rand-shaped values, not the quality LCG.
    /// resolvedOverride is the already-resolved mode0 branch; probability generation is outside.
    /// No durability/active guard exists on the native raw Weapon sample path.
    /// </summary>
    public static DualAttackSample SampleAttackAndWeapon(AttackPair physicalActor, AttackPair magicActor,
        int damageType, int mode, ResolvedAttackOverride resolvedOverride,
        EquippedWeapon item, Func<int> nextExternalRand)
    {
        if (!Enum.IsDefined(resolvedOverride))
            throw new ArgumentOutOfRangeException(nameof(resolvedOverride), "equipment_sampling_domain_not_recovered");
        return SampleAttackAndWeaponResolving(physicalActor, magicActor, damageType, mode,
            () => resolvedOverride, item, nextExternalRand);
    }

    /// <summary>
    /// Same source sampler, with the already-owned probability resolution performed
    /// in its original position: after mode0 Attack sampling, before raw Weapon.
    /// Modes1/2/3 never call resolveOverride. Original probability RNG is separate
    /// from nextExternalRand; this overload does not invent either global stream.
    /// </summary>
    public static DualAttackSample SampleAttackAndWeaponResolving(AttackPair physicalActor, AttackPair magicActor,
        int damageType, int mode, Func<ResolvedAttackOverride> resolveOverride,
        EquippedWeapon item, Func<int> nextExternalRand)
    {
        if (damageType is < 0 or > 2 || mode is < 0 or > 3)
            throw new ArgumentOutOfRangeException(nameof(mode), "equipment_sampling_domain_not_recovered");
        ArgumentNullException.ThrowIfNull(resolveOverride);
        ArgumentNullException.ThrowIfNull(nextExternalRand);
        AttackPair actor = damageType switch { 0 => physicalActor, 1 => magicActor, _ => new(0, 1) };
        if (unchecked(actor.Minimum + actor.Maximum) <= 0) return default;
        ValidateSamplePair(actor);
        int draws = 0;
        int Sample(AttackPair pair)
        {
            ValidateSamplePair(pair);
            if (pair.Minimum == pair.Maximum) return pair.Minimum;
            int draw = nextExternalRand();
            if (draw < 0) throw new ArgumentOutOfRangeException(nameof(nextExternalRand), "equipment_rand_negative");
            draws++;
            return checked(pair.Minimum + draw % checked(pair.Maximum - pair.Minimum));
        }
        int Midpoint(AttackPair pair) => unchecked(pair.Minimum + pair.Maximum) / 2;
        int attack = mode switch { 0 => Sample(actor), 1 => actor.Minimum, 2 => actor.Maximum, _ => Midpoint(actor) };
        if (mode == 0)
        {
            ResolvedAttackOverride resolvedOverride = resolveOverride();
            if (!Enum.IsDefined(resolvedOverride))
                throw new ArgumentOutOfRangeException(nameof(resolveOverride), "equipment_sampling_override_invalid");
            attack = resolvedOverride switch { ResolvedAttackOverride.Maximum => actor.Maximum,
                ResolvedAttackOverride.Midpoint => Midpoint(actor), _ => attack };
        }
        int weapon = 0;
        if (item.PlayerResolved && item.EquipSlot2ItemIndex > 0 && item.ItemResolved)
        {
            AttackPair raw = damageType switch { 0 => DecodePair(item.PhysicalPacked),
                1 => DecodePair(item.MagicPacked), _ => default };
            weapon = Sample(raw); // Modes1/2 do NOT select raw weapon endpoints.
            if (mode == 3) weapon = Midpoint(raw); // Original still consumed unequal-pair draw.
        }
        return new(attack, weapon, draws);
    }

    private static void ValidateTemplatePair(AttackPair pair)
    {
        // NEW bound keeps every quality-adjusted endpoint nonnegative and signed-high16 representable.
        if (pair.Minimum is < 0 or > 29700 || pair.Maximum is < 0 or > 29700)
            throw new ArgumentOutOfRangeException(nameof(pair), "equipment_template_pair_outside_bounded_recovery");
    }

    private static void ValidateSamplePair(AttackPair pair)
    {
        if (pair.Maximum < pair.Minimum || (long)pair.Maximum - pair.Minimum > int.MaxValue)
            throw new ArgumentOutOfRangeException(nameof(pair), "equipment_sample_pair_invalid");
    }

    private static int QualityEndpoint(int value, uint time, LocalLcg rng)
    {
        if (time <= QualityTimeBoundary)
            return value - value / 20 + (int)rng.Next((uint)((2 * value) / 20 + 1));
        // Exact 5 rows at 13edac0. Ordered binary64 operations mirror 77c882..77c94f.
        int choice = (int)rng.Next(100) + 1;
        (int low, int high) = choice switch
        {
            <= 50 => (-10, 0), <= 85 => (0, 4), <= 95 => (4, 7), <= 99 => (7, 9), _ => (9, 10)
        };
        double midpoint = (low + high) / 2.0;
        double halfWidth = (high - low) / 2.0;
        double adjusted = (value * midpoint) / 100.0 + value;
        uint limit = (uint)(int)(((adjusted + adjusted) * halfWidth) / 100.0) + 1;
        double draw = rng.Next(limit);
        double offset = (adjusted * halfWidth) / -100.0;
        return (int)((draw + offset) + adjusted);
    }

    private sealed class LocalLcg(uint initialSeed)
    {
        public uint Seed { get; private set; } = initialSeed;
        public int Draws { get; private set; }
        public uint Next(uint limit)
        {
            if (limit == 0) return 0;
            Seed = unchecked(Seed * 3877u + 29573u);
            Draws++;
            return Seed % limit;
        }
    }
}
