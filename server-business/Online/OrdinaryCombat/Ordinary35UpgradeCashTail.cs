using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.OrdinaryCombat;

internal sealed record Ordinary35CashCheckpoint(
    [property:JsonRequired] int TaskId,
    [property:JsonRequired] long PlayerRevisionBefore,
    [property:JsonRequired] long PlayerRevisionAfter,
    [property:JsonRequired] long ActorRevisionBefore,
    [property:JsonRequired] long ActorRevisionAfter,
    [property:JsonRequired] long CashBefore,
    [property:JsonRequired] long CashAfter,
    [property:JsonRequired] string SourceReceiptSha256);

// Both sources carry the SAME actor-revision clock. Never infer interleaving
// from balances or compare unrelated player and NPC event revision counters.
internal static class Ordinary35UpgradeCashTail
{
    private sealed record TaskCash(int Task,long Revision,long Before,long After,string Hash);
    private static string Hash(object value)=>AdventureInitialPolicy.Digest(JsonSerializer.Serialize(value,BusinessStore.Json));
    private static IEnumerable<TaskCash> TaskReceipts(StoredAdventurePlayer p)
    {
        foreach(var r in p.CityTour?.Completions.Values.AsEnumerable()??[])
            yield return new(r.TaskId,r.CompletedAtPlayerRevision,r.CashBefore,r.CashAfter,Hash(r));
        if(p.StarterTraining?.Completion is{} training)
            yield return new(273,training.PlayerRevision,training.CashBefore,training.CashAfter,Hash(training));
        foreach(var r in p.StarterTown?.Completions.Values.AsEnumerable()??[])
            yield return new(r.TaskId,r.PlayerRevision,r.CashBefore,r.CashAfter,Hash(r));
        foreach(var r in p.NoviceHunting?.Completions.Values.AsEnumerable()??[])
            yield return new(r.Task,r.Revision,r.CashBefore,r.CashAfter,Hash(r));
    }
    // Called only after the private task stage increments both true revisions,
    // before whole validation and the existing atomic transaction publication.
    internal static void Capture(StoredAdventurePlayer player,LearningActor actor,long priorCash,long priorActorRevision)
    {
        if(player.Ordinary35Upgrade is null)return;
        var receipts=TaskReceipts(player).Where(r=>r.Revision==player.Revision).ToArray();
        if(receipts.Length==0)
        {
            if(player.OrdinaryPractice?.Grant is{} grant&&grant.ExpectedPlayerRevision+1==player.Revision)
            {
                if(grant.ExpectedActorRevision!=priorActorRevision||actor.Revision!=priorActorRevision+1||grant.CashBefore!=priorCash||grant.CashAfter!=actor.Economy?.Cash)
                    throw new InvalidDataException("practice_grant_cash_capture");
                return;
            }
            if(actor.Economy?.Cash!=priorCash)throw new InvalidDataException("ordinary35_cash_unrecorded_task");
            return;
        }
        if(receipts.Length!=1||player.Ordinary35CashCheckpoints is null||player.Ordinary35CashCheckpoints.Count>=32||
            actor.Revision!=checked(priorActorRevision+1))throw new InvalidDataException("ordinary35_cash_task_scope");
        var source=receipts[0];
        if(source.Before!=priorCash||source.After!=actor.Economy?.Cash)throw new InvalidDataException("ordinary35_cash_task_source");
        player.Ordinary35CashCheckpoints.Add(new(source.Task,checked(player.Revision-1),player.Revision,
            priorActorRevision,actor.Revision,source.Before,source.After,source.Hash));
    }
    internal static void Require(StoredAdventurePlayer player,LearningActor actor)
    {
        if(player.Ordinary35Upgrade is not{} upgrade||player.Ordinary35CashCheckpoints is not{} tasks||tasks.Count>32||actor.CashHistory is not{} npc)
            throw new InvalidDataException("ordinary35_cash_owner");
        NpcCashLedger.Validate(npc,actor.Id,actor.Generation,actor.Revision);
        if(npc.AnchorRevision!=checked(upgrade.ExpectedActorRevision+1)||npc.AnchorCash!=upgrade.CashAfter||
            npc.AnchorSha256!=Hash(upgrade))throw new InvalidDataException("ordinary35_cash_anchor");
        var actual=TaskReceipts(player).Where(r=>r.Revision>checked(upgrade.ExpectedPlayerRevision+1)).ToArray();
        if(actual.Length!=tasks.Count)throw new InvalidDataException("ordinary35_cash_task_bijection");
        List<Ordinary35CashChange> changes=[];
        long previousPlayer=checked(upgrade.ExpectedPlayerRevision+1);
        foreach(var task in tasks)
        {
            var match=actual.SingleOrDefault(r=>r.Task==task.TaskId&&r.Revision==task.PlayerRevisionAfter);
            if(match is null||task.PlayerRevisionBefore<previousPlayer||task.PlayerRevisionAfter!=checked(task.PlayerRevisionBefore+1)||
                task.PlayerRevisionAfter>player.Revision||task.ActorRevisionAfter!=checked(task.ActorRevisionBefore+1)||
                task.SourceReceiptSha256!=match.Hash||task.CashBefore!=match.Before||task.CashAfter!=match.After)
                throw new InvalidDataException("ordinary35_cash_task_receipt");
            previousPlayer=task.PlayerRevisionAfter;
            changes.Add(new(task.ActorRevisionBefore,task.ActorRevisionAfter,task.CashBefore,task.CashAfter));
        }
        if(player.OrdinaryPractice?.Grant is{} grant)
            changes.Add(new(grant.ExpectedActorRevision,checked(grant.ExpectedActorRevision+1),grant.CashBefore,grant.CashAfter));
        // The separate GS36 receipt is authenticated by its whole-root policy.
        // Keep the GS35 anchor and every earlier income/debit on the same actor clock.
        if(player.Ordinary36Upgrade is{} secondUpgrade)
            changes.Add(new(secondUpgrade.ExpectedActorRevision,checked(secondUpgrade.ExpectedActorRevision+1),secondUpgrade.CashBefore,secondUpgrade.CashAfter));
        foreach(var receipt in npc.Receipts)
            changes.Add(new(receipt.Change.ActorRevisionBefore,receipt.Change.ActorRevisionAfter,receipt.Change.CashBefore,receipt.Change.CashAfter));
        if(actor.Economy?.Cash is not{} actualCash)throw new InvalidDataException("ordinary35_cash_balance");
        Ordinary35CashOrder.Require(changes,npc.AnchorRevision,upgrade.CashAfter,actor.Revision,actualCash);
    }
}
