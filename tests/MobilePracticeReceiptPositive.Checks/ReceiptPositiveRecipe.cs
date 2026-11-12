// PREPARED, NOT COMPILED/RUN. A controlled in-memory schema fixture, not a saved
// player or authenticated lesson transaction. Uses production types/constructors;
// no BusinessServer, BusinessStore instance, socket, account credential or sentinel.
using System;
using System.Linq;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryGrowth;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;
internal static class ReceiptPositiveRecipe
{
    internal static OnlineState Build()
    {
        const uint id = 1;
        const long created = 1_700_000_000_000, growthTime = created + 1000, learned35 = created + 3000, learned39 = created + 4000;
        var state = new OnlineState();
        var player = AdventureInitialPolicy.NewPlayer(id, DateTimeOffset.FromUnixTimeMilliseconds(created), 1011, "male");
        state.AdventurePlayers.Add(id, player);
        state.Characters.Add(id, new OwnedCharacter(id, "controlled-receipt-fixture", "receipt-fixture", AdventureInitialPolicy.ProvenanceKind,
            "CONTROLLED SCHEMA FIXTURE ONLY; not authenticated, earned, saved or accepted gameplay", []));
        var actor = new LearningActor { Id = id, Generation = 1, Level = 2, Potential = 3, Revision = 5, Map = 100,
            X = player.Position.ScriptX, Y = player.Position.ScriptY, Economy = new() { Cash = 0, Skill3Recipes = [] },
            Travel = new() { FightState = 0, InteractionDomain = "owned-npc-only" } };
        state.Gameplay.Actors.Add(id, actor);
        player.Revision = 5;
        // Explicit test inputs satisfying the finite validator's schema, not proof of
        // actual task261 completion or a live upgrade callback. No receipt is imported.
        player.Tasks[2968] = 0; player.Tasks[3016] = 4096; player.Tasks[3359] = 1;
        player.OrdinaryGrowth = new StoredOrdinaryGrowth { Receipts = [new StoredOrdinaryGrowthReceipt {
            RequestId = "fixture-growth-1", Generation = 1, ExpectedActorRevision = 1, ExpectedPlayerRevision = 1,
            TargetLevel = 2, Cost = 10, PotentialGain = 3, AcceptedUnixMs = growthTime,
            Timer = new() { Handle = 1, DueUnixMs = growthTime + 1000, Completed = true,
                CompletedUnixMs = growthTime + 1000, CompletedActorRevision = 3, CompletedPlayerRevision = 3 }
        }] };
        var map = MobileMapDefinition.Resolve(25, true);
        player.MovementProfileId = map.WorldPolicy;
        var metric = new StoredMobileMetric {
            CharacterId = id, CharacterGeneration = 1, Version = 1, Policy = NewMobileRepeatedMetricProfile.PolicyId,
            PolicySha256 = NewMobileMetricProfile.HashFor(map, true), GrowthPolicy = MobileMetricGrowthPolicy.Id,
            GlobalR = 18, WorldPolicy = map.WorldPolicy, Scene = map.SceneIdentity,
            NavigationSchema = MobileMetricStorePolicy.NavSchema, ResumePolicy = MobileMetricStorePolicy.Resume,
            Migration = "fresh-portal25-8-v1", Revision = 5,
            XBits = MobileMetricStorePolicy.Bits(map.SpawnX), ZBits = MobileMetricStorePolicy.Bits(map.SpawnZ),
            FacingXBits = MobileMetricStorePolicy.Bits(0), FacingZBits = MobileMetricStorePolicy.Bits(1),
            Resources = StoredMobileMetricResources.From(new NewMobileResourceState(100, 100, 100, 100, 100, 100))
        };
        // The fixed snapshot follows canonical metric mirroring as well, although
        // ReadValidatedAvailability39 is not a substitute for full Store.Validate.
        player.Position = MobileMetricStorePolicy.Mirror(MobileMetricStorePolicy.Point(metric), map);
        actor.X = player.Position.ScriptX; actor.Y = player.Position.ScriptY;
        state.MobileMetricRecords.Add(id, metric);
        var learning = new MobilePracticeLearnReceipt("fixture-learn35", learned35, 1, 2, 35, 1,
            MobilePracticeSkillPolicy.SourceSha256, MobilePracticeSkillPolicy.ProfileHashFor(state), 123, 456);
        var prefix = new StoredMobilePracticeSkill { Policy = MobilePracticeSkillPolicy.ProfileFor(state).Policy,
            Learning = learning, Gas = 10, ProbabilitySeed = 123, ByteSeed = 456, Casts = [] };
        var lesson = new MobilePracticeWenshuLearningReceipt(MobilePracticeSkillPolicy.WenshuPolicy, id, 1, 2, 39, 1,
            "fixture-learn39", learned39, new MobilePracticeSupplyContact("fixture-contact", 24849, 1), 789,
            MobilePracticeSkillPolicy.WenshuSourceSha256, MobilePracticeSkillPolicy.WenshuProfileSha256,
            prefix, MobilePracticeSkillPolicy.PracticeHash(prefix));
        state.MobileMetricRecords[id] = metric with { PracticeSkill = prefix with { WenshuLearning = lesson, SelectionSeed = 789 } };
        return state;
    }
}
