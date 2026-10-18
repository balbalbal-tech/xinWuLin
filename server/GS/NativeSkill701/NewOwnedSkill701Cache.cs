namespace Jianxia2.Server.GS.NativeSkill701;

public enum NewSkill701CacheResult { Loaded, Reused, UnsupportedDomain }
public readonly record struct NewSkill701CacheStep(ulong SourcePc, int LoadedFlag, bool CacheContainsSkill);
public readonly record struct NewSkill701CacheLifetime(bool Held, int Allocations, int CacheEntries, int SkillReleases);

/// <summary>NEW isolated exclusive owner of the recovered ordinary 701/L2 cache slice.
/// No global manager replacement, original script cache, NPC installation or scene exposure.</summary>
public sealed partial class NewOwnedSkill701Cache : IDisposable
{
    private readonly object gate = new();
    private readonly Recovered_Skill701ManagerInputs inputs = new();
    private NewOwnedOriginalSkill701?[]? entries;
    private readonly List<NewSkill701CacheStep> steps = [];
    private NewBorrowedSkill701? borrowed;
    private bool released;
    private int allocations;
    private int skillReleases;
    private NewOwnedSkill701Cache() => entries = new NewOwnedOriginalSkill701?[inputs.TableRows]; // 6bef17 / 6bef4e
    public static NewOwnedSkill701Cache NewCreateUnpublished701Only() => new();

    public NewSkill701ManagerInputObservation NewInspectInputs()
    { lock (gate) { RequireHeld(); return inputs.Observe(); } }

    /// <summary>Finite original5d7250 metadata lookup: only actual missing0 and701.
    /// This reads this owner's metadata/index, not a separate skill-type projection.</summary>
    public bool NewTryReadOriginalType(int id,out int index,out int type)
    {
        lock(gate)
        {
            RequireHeld();index=-1;type=-1;
            if(id is not(0 or 701))return false;
            index=inputs.Find(id);type=inputs.ReadOriginalType(id);return true;
        }
    }

    public NewSkill701CacheResult NewGetOriginal(int skillId, int level, out NewBorrowedSkill701? view)
    {
        lock (gate)
        {
            RequireHeld(); view = null;
            // NEW finite capability: other IDs/levels, alternate original mode and player-local
            // caches are unsupported before allocating/loading anything.
            if (skillId != 701 || level != 2) return NewSkill701CacheResult.UnsupportedDomain;
            int index = inputs.Find(skillId); // 6c048b -> 5d7476
            if (index <= 0 || level <= 0 || inputs.MaxExpand701(skillId) < level)
                return NewSkill701CacheResult.UnsupportedDomain; // 6c0493..6c04df
            var existing = entries![index];
            if (existing is not null)
            {
                existing.RecoveredReuseLoaded701Level2(); // 6c057b, virtual+28 existing=true
                Record(existing, 0x6aa7e5); Record(existing, 0x6aa82f);
                view = borrowed ?? throw new InvalidOperationException("Missing private cache view.");
                return NewSkill701CacheResult.Reused;
            }
            // 6c0594 allocation -> 69c01c; no pointer is admitted until virtual+28 succeeds.
            var skill = NewOwnedOriginalSkill701.NewAllocateUnpublished(); allocations++;
            try
            {
                skill.RecoveredLoadOriginal701Level2Prefix(); Record(skill, 0x6a6c8e);
                skill.NewContinueOriginal701Level2WithLua55(); Record(skill, 0x6a712e);
                skill.RecoveredFinish701Level2(inputs, pc => Record(skill, pc));
                // Prepare the NEW borrowed view before the source store, so allocation failure
                // cannot leave a cache pointer to a disposed object.
                var newView = new NewBorrowedSkill701(this, skill);
                entries[index] = skill; // 6c064d: after loaded=1 AND virtual+28 return1
                borrowed = newView;
                Record(skill, 0x6c064d);
                view = newView;
                return NewSkill701CacheResult.Loaded; // 6c0677 returns this same identity
            }
            catch
            {
                // Failed pre-admission load cannot become a successful entry; original failure
                // branch 6c066e deletes the newly allocated skill. NEW managed exceptions propagate.
                skill.Dispose(); skillReleases++;
                entries[index] = null; borrowed = null;
                throw;
            }
        }
    }

    public NewSkill701CacheStep[] NewCopyLoadSteps() { lock (gate) return steps.ToArray(); }
    public NewSkill701CacheLifetime NewInspectLifetime()
    { lock (gate) return new(!released, allocations, entries?.Count(e => e is not null) ?? 0, skillReleases); }

    internal bool ReadBorrowed(NewOwnedOriginalSkill701 identity, int offset, out int value)
    {
        lock (gate)
        {
            value = 0;
            return !released && ReferenceEquals(entries![inputs.OriginalIndex701], identity)
                && identity.NewTryReadKnownInt32(offset, out value);
        }
    }
    internal bool BorrowedIsAlive(NewOwnedOriginalSkill701 identity)
    { lock (gate) return !released && ReferenceEquals(entries![inputs.OriginalIndex701], identity); }
    internal NewSkill701QueryObservation[] CopyBorrowedQueries(NewOwnedOriginalSkill701 identity)
    {
        lock (gate)
        {
            if (released || !ReferenceEquals(entries![inputs.OriginalIndex701], identity))
                throw new ObjectDisposedException(nameof(NewBorrowedSkill701));
            return identity.NewCopyLuaQueryObservations();
        }
    }
    public void Dispose()
    {
        lock (gate)
        {
            if (released) return;
            // Source 6be65b/6be664 drops metadata first. All access shares this NEW owner gate.
            inputs.ReleaseRecords();
            // 6be683 starts0; 6be73f..6be748 compares index < rows-1. Only 701 is admitted,
            // and its true index is checked to be strictly inside this source release bound.
            for (int index = 0; index < inputs.TableRows - 1; index++)
            {
                var skill = entries![index];
                if (skill is null) continue;
                skill.Dispose(); skillReleases++; // 6be716 virtual+8, once
                entries[index] = null; // 6be730, after delete
            }
            entries = null; // 6be771/6be77a delete[] cache and null
            inputs.ReleaseIndex(); newCooldownGroups?.Release(); borrowed = null; released = true;
        }
    }
    private void Record(NewOwnedOriginalSkill701 skill, ulong pc)
    {
        if (!skill.NewTryReadKnownInt32(0x98 + 2 * 0x160, out int loaded))
            throw new InvalidOperationException("Private load observation lost owned bytes.");
        steps.Add(new(pc, loaded, ReferenceEquals(entries![inputs.OriginalIndex701], skill)));
    }
    private void RequireHeld()
    { if (released) throw new ObjectDisposedException(nameof(NewOwnedSkill701Cache)); }
}

/// <summary>A read-only borrowed identity. It cannot dispose, reload, mutate or transfer the skill.
/// Every observation revalidates its owning cache, and disposal invalidates all old views.</summary>
public sealed class NewBorrowedSkill701
{
    private readonly NewOwnedSkill701Cache owner;
    private readonly NewOwnedOriginalSkill701 identity;
    internal NewBorrowedSkill701(NewOwnedSkill701Cache owner, NewOwnedOriginalSkill701 identity)
    { this.owner = owner; this.identity = identity; }
    public bool IsAlive => owner.BorrowedIsAlive(identity);
    public bool NewTryReadKnownInt32(int offset, out int value) => owner.ReadBorrowed(identity, offset, out value);
    public NewSkill701QueryObservation[] NewCopyLuaQueryObservations() => owner.CopyBorrowedQueries(identity);
}
