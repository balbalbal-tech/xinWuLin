using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;
internal sealed partial class CombatTestService
{
    internal static string LearnedDigest(StoredCombatTestPlayer? player) => AdventureInitialPolicy.Digest(string.Join("\n",
        (player?.Learned ?? []).OrderBy(x => x.Key).Select(x => x.Key.ToString(CultureInfo.InvariantCulture) + ":" + x.Value.ToString(CultureInfo.InvariantCulture))));
    internal static string FreshProfileCode(OnlineState state, uint id)
    {
        if (state.CombatTestWorld is null || !state.AdventurePlayers.TryGetValue(id, out var p) || !state.Gameplay.Actors.TryGetValue(id, out var a) ||
            !AdventureInitialPolicy.ProfileValid(p) || p.Sect != 0 || p.Route != 0 || a.Potential is null ||
            p.OrdinaryGrowth is not null || p.OrdinaryProgression is not null || p.OrdinaryCrafting is not null || p.OrdinaryStorage is not null ||
            p.Quest283 is not null || p.FactionTravel is not null || p.CombatResources is not null ||
            p.StarterTraining is not null || p.StarterTown is not null || p.CityTour is not null || p.NoviceHunting is not null || p.HeadgearUse is not null ||
            state.ActiveSkills.ContainsKey(id) || state.CombatSkills.ContainsKey(id) || state.Training.ContainsKey(id) ||
            p.Tasks.Values.Any(v => v != 0) || a.Skills.Count != 0)
            return "combat_test_fresh_isolated_profile_required";
        if (!state.CombatTestWorld.Players.ContainsKey(id) && (a.Level != 1 || a.Potential != 0 || p.MaxHp != AdventureInitialPolicy.InitialHp ||
            p.Inventory.Items.Count != 0 || p.Inventory.Equipment.Count != 0 || p.CombatResources is not null))
            return "combat_test_fresh_isolated_profile_required";
        return "";
    }
    internal static void Validate(OnlineState state)
    {
        if (state.CombatTestWorld is not { } w) return;
        if (w.PolicyId != CombatTestContract.Policy || !Token(w.WorldId) || w.CreatedUnixMs < 0 ||
            w.ApproachRulesSha256 is not null&&!AdventureInitialPolicy.HashValid(w.ApproachRulesSha256) ||
            w.NavigationGeometryIdentity is not null&&!LegacyCombatNavigationSnapshot.IsIdentity(w.NavigationGeometryIdentity) ||
            w.Players is null || w.Players.Count > MaximumPlayers || state.Characters.Count != state.AdventurePlayers.Count ||
            state.Characters.Values.Any(c => c.ProvenanceKind != AdventureInitialPolicy.ProvenanceKind))
            throw new InvalidDataException("combat_test_world_schema");
        foreach (var (id, t) in w.Players)
        {
            if (t is null || t.CharacterId != id || !state.AdventurePlayers.TryGetValue(id, out var p) || !state.Gameplay.Actors.TryGetValue(id, out var a) ||
                t.Generation != p.CharacterGeneration || t.Generation != a.Generation || t.CatalogSha256 != CombatTestCatalog.Sha256 ||
                FreshProfileCode(state, id).Length != 0 || t.Resources is null || t.Receipts is null || t.Receipts.Count is < 1 or > MaximumReceipts ||
                t.Revision != t.Receipts.Count + (long)(t.Combat?.Respawns?.Count ?? 0) + (t.Combat?.PopulationUpgrade is null?0:1) + (t.Combat?.Moves?.Count??0) || t.Learned is null || t.Learned.Count != 0 && t.Learned.Count != CombatTestCatalog.Definitions.Count ||
                t.Learned.Any(k => k.Value != 1 || !CombatTestCatalog.TryGet(k.Key, out _)))
                throw new InvalidDataException("combat_test_player_schema");
            if (HasReturnReservation(state, id) && (t.Receipts.Count >= MaximumReceipts ||
                a.Revision >= AdventureInitialPolicy.MaximumRevision - 1 || p.Revision >= AdventureInitialPolicy.MaximumRevision - 1))
                throw new InvalidDataException("combat_test_return_reservation_missing");
            if (p.CreatedUtc.ToUnixTimeMilliseconds() < w.CreatedUnixMs) throw new InvalidDataException("combat_test_predates_world");
            HashSet<string> operations = []; long actor = 0, player = 0, stamp = w.CreatedUnixMs, revision = 0;
            var moves=t.Combat?.Moves??[];int move=0;
            if(moves.Count>CombatTestApproachRules.MaximumHistoryMoves||moves.Any(m=>m is null)||
                t.Combat is{} marked&&((w.ApproachRulesSha256 is null)!=(marked.Moves is null)))
                throw new InvalidDataException("combat_test_approach_journal_shape");
            var respawns=t.Combat?.Respawns??[];
            if(respawns.Count>MaximumReceipts||respawns.Any(r=>r is null)||t.Revision>AdventureInitialPolicy.MaximumRevision)
                throw new InvalidDataException("combat_test_respawn_journal_bound");
            var upgrade=t.Combat?.PopulationUpgrade;bool upgraded=false;
            int cursor=0,system=0;
            void ConsumeRespawns()
            {
                while(system<respawns.Count&&respawns[system].AfterReceiptCount==cursor||!upgraded&&upgrade is not null&&upgrade.AfterReceiptCount==cursor||move<moves.Count&&moves[move].AfterReceiptCount==cursor)
                {
                    if(move<moves.Count&&moves[move].AfterReceiptCount==cursor&&
                        (system==respawns.Count||respawns[system].AfterReceiptCount!=cursor||moves[move].TestRevisionBefore<respawns[system].TestRevisionBefore)&&
                        (upgraded||upgrade is null||upgrade.AfterReceiptCount!=cursor||moves[move].TestRevisionBefore<upgrade.TestRevisionBefore))
                    {
                        var m=moves[move++];
                        if(m.PolicyId!=CombatTestApproachRules.Identity||!Token(m.OperationId)||!operations.Add(m.OperationId)||!Token(m.Epoch)||
                            m.AfterReceiptCount<1||m.UnixMs<stamp||m.UnixMs<p.CreatedUtc.ToUnixTimeMilliseconds()||m.UnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
                            m.TestRevisionBefore!=revision||m.TestRevisionAfter!=checked(revision+1)||m.EntityId<105001||m.EntityId>105000+CombatTestDeployment.DenseCount||
                            m.Generation is <1 or >1_000_000||m.MonsterRevisionBefore<1||m.MonsterRevisionBefore>=AdventureInitialPolicy.MaximumRevision||
                            !CombatTestMap.CombatTestMapProfile.ValidFixed(m.From)||!CombatTestMap.CombatTestMapProfile.ValidFixed(m.To)||
                            !CombatTestMap.CombatTestMapProfile.ValidFixed(m.ServerObservedOwner)||m.From==m.To)
                            throw new InvalidDataException("combat_test_approach_journal_shape");
                        revision=m.TestRevisionAfter;stamp=m.UnixMs;continue;
                    }
                    if(!upgraded&&upgrade is not null&&upgrade.AfterReceiptCount==cursor&&
                        (system==respawns.Count||respawns[system].AfterReceiptCount!=cursor||upgrade.TestRevisionBefore<respawns[system].TestRevisionBefore))
                    {
                        var u=upgrade;
                        if(u.PolicyId!="new-test-population-upgrade-v5"||!Token(u.OperationId)||!operations.Add(u.OperationId)||!Token(u.Epoch)||
                            u.AfterReceiptCount<1||u.UnixMs<stamp||u.UnixMs<p.CreatedUtc.ToUnixTimeMilliseconds()||u.UnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
                            u.TestRevisionBefore!=revision||u.TestRevisionAfter!=checked(revision+1)||!CombatTestDeployment.Known(u.BeforeDeployment)||
                            u.BeforeDeployment==CombatTestDeployment.HumanoidDense||u.BeforeMaximumGeneration is <1 or >=1_000_000)
                            throw new InvalidDataException("combat_test_population_journal_shape");
                        revision=u.TestRevisionAfter;stamp=u.UnixMs;upgraded=true;continue;
                    }
                    var r=respawns[system++];
                    if(r.PolicyId!="new-test-field-respawn-10seconds-v1"||!Token(r.OperationId)||!operations.Add(r.OperationId)||!Token(r.Epoch)||
                        r.UnixMs<stamp||r.UnixMs<p.CreatedUtc.ToUnixTimeMilliseconds()||r.UnixMs>DateTimeOffset.MaxValue.ToUnixTimeMilliseconds()||
                        r.TestRevisionBefore!=revision||r.TestRevisionAfter!=checked(revision+1)||
                        r.Targets is not{Count:>0 and <=CombatTestDeployment.DenseCount}||r.Targets.Any(x=>x is null||x.EntityId<105001||x.EntityId>105000+CombatTestDeployment.DenseCount||
                            x.BeforeGeneration is <1 or >=1_000_000||x.BeforeRevision<1||x.BeforeRevision>=AdventureInitialPolicy.MaximumRevision||
                            x.DueUnixMs<0||x.DueUnixMs>r.UnixMs)||
                        !r.Targets.Select(x=>x.EntityId).SequenceEqual(r.Targets.Select(x=>x.EntityId).Distinct().Order()))
                        throw new InvalidDataException("combat_test_respawn_journal_shape");
                    revision=r.TestRevisionAfter;stamp=r.UnixMs;
                }
            }
            foreach (var r in t.Receipts)
            {
                ConsumeRespawns();
                if (r is null || !Token(r.OperationId) || !operations.Add(r.OperationId) || !AdventureInitialPolicy.HashValid(r.IntentSha256) ||
                    !KnownAction(r.Action) || r.AcceptedUnixMs < stamp || r.AcceptedUnixMs < p.CreatedUtc.ToUnixTimeMilliseconds() ||
                    r.AcceptedUnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() || r.ActorRevision <= actor || r.ActorRevision > a.Revision ||
                    r.PlayerRevision <= player || r.PlayerRevision > p.Revision || r.TestRevision != ++revision)
                    throw new InvalidDataException("combat_test_receipt_schema");
                actor = r.ActorRevision; player = r.PlayerRevision; stamp = r.AcceptedUnixMs; cursor++;
            }
            ConsumeRespawns();
            if(system!=respawns.Count||(upgrade is not null)!=upgraded||move!=moves.Count||revision!=t.Revision)throw new InvalidDataException("combat_test_respawn_cursor");
            if ((t.Learned.Count != 0 ? 1 : 0) != t.Receipts.Count(r => r.Action == "learn-all-skills"))
                throw new InvalidDataException("combat_test_learning_receipt_required");
            CombatTestSourcePrimaryPolicy.Validate(t);
            var resources = t.Resources;
            if (resources.Mana < 0 || resources.Mana > resources.MaxMana || resources.Stamina < 0 || resources.Stamina > resources.MaxStamina)
                throw new InvalidDataException("combat_test_resource_bounds");
            if (t.Growth is { } g)
            {
                if (g.PolicyId != "new-source-level60-unallocated-potential-v1" || g.FromLevel != 1 || g.PotentialBefore != 0 || g.PotentialGain != 333 ||
                    g.PotentialGain != CombatTestCatalog.EarnedPotential(1, 60) || g.UpLevelSha256 != CombatTestCatalog.UpLevelSha256 ||
                    g.LifeLevelSha256 != CombatTestCatalog.LifeLevelSha256 || g.MaxHpBefore != AdventureInitialPolicy.InitialHp || g.HpGain != 2900 ||
                    a.Level != 60 || a.Potential != (t.SourcePrimary is null?333:0) || p.MaxHp != 3000 || resources.MaxMana != 70 || resources.MaxStamina != 100 ||
                    t.Receipts.Count(r => r.Action == "level-60") != 1 || !t.Receipts.Any(r => r.Action == "level-60" && r.OperationId == g.OperationId))
                    throw new InvalidDataException("combat_test_growth_receipt_invalid");
            }
            else if (a.Level != 1 || a.Potential != 0 || p.MaxHp != AdventureInitialPolicy.InitialHp || resources.MaxMana != 0 || resources.MaxStamina != 0 ||
                t.Receipts.Any(r => r.Action == "level-60")) throw new InvalidDataException("combat_test_growth_required");
        }
        // Enforce in the cold reader and every Store.Write as well as admission.
        // This prevents any other/direct save from consuming another field owner's exit.
        if (OnlineSnapshotCapacity.Bytes(state) + ReturnReserveBytes(state) > OnlineSnapshotCapacity.MaximumBytes ||
            (long)Jianxia2.BusinessScripts.NpcLearningService.ActorDataBytes(state.Gameplay) + ReturnActorReserveBytes(state) >
                Jianxia2.BusinessScripts.NpcLearningService.MaximumActorDataBytes)
            throw new InvalidDataException("combat_test_return_snapshot_reservation_missing");
        if (JsonSerializer.SerializeToUtf8Bytes(w, BusinessStore.Json).Length + ReturnReserveBytes(state) > 2 * 1024 * 1024)
            throw new InvalidDataException("combat_test_snapshot_budget");
    }
}
