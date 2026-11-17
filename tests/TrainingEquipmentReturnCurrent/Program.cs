using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared.ConfiguredWorld;

static class Program
{
    private static int checks;
    private static void Check(bool condition, string name)
    {
        if (!condition) throw new InvalidOperationException(name);
        checks++;
        Console.WriteLine($"PASS {name}");
    }

    private static string Hex(char c) => new(c, 64);
    private static NewTrainingEquipmentSnapshot Equipment(NewTrainingEquipmentClientContext c, long revision = 1,
        string root = "a", bool equipped = false, string inventory = "b", string last = "d") =>
        new(c.Owner, NewTrainingEquipmentProtocol.SchemaVersion, NewTrainingEquipmentProtocol.StorageProfile,
            NewTrainingEquipmentProtocol.PolicySha256, revision, Hex(root[0]), Hex(inventory[0]),
            NewTrainingEquipmentProtocol.RawKey, NewTrainingEquipmentProtocol.DisplayItemType, 1, true, equipped,
            Hex('c'), Hex(last[0]), NewTrainingEquipmentProtocol.DamagePolicySha256,
            equipped ? 43 : 25, equipped ? 43 : 25, equipped ? 61 : 25);

    private static NewTrainingEquipmentReply EquipmentReply(NewTrainingEquipmentRequest q, string code,
        NewTrainingEquipmentSnapshot s, NewTrainingEquipmentPrompt? prompt = null) =>
        NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(
            new(1, NewTrainingEquipmentProtocol.Mode, q.RequestId, true, code, s, prompt)));

    private static NewTrainingEquipmentReply UnknownReply(NewTrainingEquipmentRequest q) =>
        NewTrainingEquipmentProtocol.DecodeReply(NewTrainingEquipmentProtocol.EncodeReply(
            new(1, NewTrainingEquipmentProtocol.Mode, q.RequestId, false, "Rejected:outcome_unknown")));

    private static NewInventoryReadReply InventoryReply(NewInventoryReadRequest q, long storeRevision = 1,
        string root = "a", string inventory = "b")
    {
        var rows = System.Collections.Immutable.ImmutableArray.Create(new NewInventoryReadRow(NewTrainingEquipmentProtocol.RawKey, 1));
        var owner = q.Owner;
        var scope = new NewInventoryReadScope(owner.CharacterId, owner.ConnectionGeneration, owner.MapId,
            owner.MapEpoch, owner.WorldRevision, storeRevision, Hex(root[0]), NewConfiguredInventoryRead.InventorySha256(rows));
        var page = new NewInventoryReadPage(1, 0, 1, rows);
        return NewConfiguredInventoryRead.DecodeReply(NewConfiguredInventoryRead.EncodeReply(
            new(1, NewConfiguredInventoryRead.Mode, q.RequestId, owner, "Page", "ok", scope, page)));
    }

    private static (NewTrainingEquipmentClientState State, NewTrainingEquipmentClientContext Context) Ready()
    {
        var state = new NewTrainingEquipmentClientState();
        var context = new NewTrainingEquipmentClientContext(new object(), 1, 1,
            new("equipment-return-current", 1, 25, 1, 1, 1));
        state.Authenticate(context, NewTrainingEquipmentProtocol.PolicySha256);
        var read = state.Open(context)!;
        state.Receive(EquipmentReply(read, "state", Equipment(context)), context);
        return (state, context);
    }

    public static void Main()
    {
        var (state, context) = Ready();
        Check(state.CanReturnToInventory(context), "settled_current_owner_can_return");

        var pendingRead = state.Read(context)!;
        Check(!state.CanReturnToInventory(context), "pending_equipment_read_blocks_return");
        state.Receive(EquipmentReply(pendingRead, "state", Equipment(context)), context);
        Check(state.CanReturnToInventory(context), "settled_read_restores_return");

        var prepare = state.Prepare(context, NewTrainingEquipmentAction.Equip, false, 0)!;
        Check(!state.CanReturnToInventory(context), "pending_prepare_blocks_return");
        var prompt = new NewTrainingEquipmentPrompt(Guid.NewGuid(), NewTrainingEquipmentAction.Equip,
            10000, NewTrainingEquipmentProtocol.Notice);
        state.Receive(EquipmentReply(prepare, "prepared", Equipment(context), prompt), context);
        Check(state.CanConfirm(context) && !state.CanReturnToInventory(context), "prepared_cap_blocks_return");
        var confirm = state.Confirm(context, state.ViewGeneration)!;
        Check(state.Confirm(context, state.ViewGeneration) is null && state.ConfirmPending,
            "duplicate_confirm_is_rejected_while_first_confirm_is_pending");
        Check(!state.CanReturnToInventory(context), "pending_confirm_blocks_return");
        Check(state.TransportFailed(confirm.RequestId), "confirm_transport_failure_observed");
        Check(state.OutcomeUnknown && !state.CanReturnToInventory(context), "unknown_confirm_locks_return");

        var committed = Equipment(context, 2, "e", true, "b", "f");
        state.Receive(EquipmentReply(confirm, "committed", committed), context);
        Check(state.OutcomeUnknown && !state.CanReturnToInventory(context), "late_commit_does_not_clear_unknown_lock");
        var close = state.Close(context);
        Check(close is null && state.OutcomeUnknown && !state.CanReturnToInventory(context), "unknown_close_does_not_cancel_or_unlock");

        // Compose the same production state transition used by Main's return handler:
        // Close (existing cancel semantics) followed by inventory Activate + Refresh.
        (state, context) = Ready();
        var inventory = new NewConfiguredInventoryReadClientState();
        int cancelCount = 0, inventoryReadCount = 0;
        void ReturnToInventory()
        {
            if (!state.CanReturnToInventory(context)) return;
            var cancel = state.Close(context);
            if (cancel?.Operation == NewTrainingEquipmentOperation.Cancel) cancelCount++;
            var owner = new NewInventoryClientOwner(context.Transport, context.LocalGeneration, context.ReceiveGeneration,
                new(context.Owner.CharacterId, context.Owner.Connection, context.Owner.Map, context.Owner.Epoch, context.Owner.WorldRevision));
            inventory.Activate(owner, NewConfiguredInventoryRead.Mode);
            if (inventory.Refresh(owner) is not null) inventoryReadCount++;
        }
        ReturnToInventory();
        Check(cancelCount == 1 && inventoryReadCount == 1 && inventory.Loading,
            "return_sends_existing_cancel_and_one_fresh_inventory_read");
        var inventoryOwner = new NewInventoryClientOwner(context.Transport, context.LocalGeneration, context.ReceiveGeneration,
            new(context.Owner.CharacterId, context.Owner.Connection, context.Owner.Map, context.Owner.Epoch, context.Owner.WorldRevision));
        var requestId = inventory.PendingRequestId!.Value;
        var ingress = new NewInventoryClientIngress(context.Transport, context.LocalGeneration, context.ReceiveGeneration);
        var inventoryReply = InventoryReply(new(NewConfiguredInventoryRead.Version, NewConfiguredInventoryRead.Mode,
            requestId, inventoryOwner.Source));
        var encoded = NewConfiguredInventoryRead.EncodeReply(inventoryReply);
        Check(inventory.Receive(ingress, inventoryOwner, true, encoded), "fresh_inventory_reply_accepted");
        Check(inventory.Status == "Confirmed" && inventory.Display(inventoryOwner) is not null,
            "inventory_refresh_settles_for_exact_owner");

        // Unknown result must not enter the inventory return/refresh path.
        (state, context) = Ready();
        var unknownMutation = state.Prepare(context, NewTrainingEquipmentAction.Equip, false, 0)!;
        state.TransportFailed(unknownMutation.RequestId);
        var blockedInventory = new NewConfiguredInventoryReadClientState();
        int blockedReads = 0;
        void ReturnWhileUnknown()
        {
            if (!state.CanReturnToInventory(context)) return;
            var owner = new NewInventoryClientOwner(context.Transport, context.LocalGeneration, context.ReceiveGeneration,
                new(context.Owner.CharacterId, context.Owner.Connection, context.Owner.Map, context.Owner.Epoch, context.Owner.WorldRevision));
            blockedInventory.Activate(owner, NewConfiguredInventoryRead.Mode);
            if (blockedInventory.Refresh(owner) is not null) blockedReads++;
        }
        ReturnWhileUnknown();
        Check(state.OutcomeUnknown && !state.CanReturnToInventory(context) && blockedReads == 0 && !blockedInventory.IsOpen,
            "unknown_result_prevents_return_and_inventory_refresh");

        (state, context) = Ready();
        var uncertain = state.Prepare(context, NewTrainingEquipmentAction.Equip, false, 0)!;
        state.Receive(UnknownReply(uncertain), context);
        Check(state.OutcomeUnknown && !state.CanReturnToInventory(context),
            "server_outcome_unknown_rejection_locks_return");

        // A genuinely new authenticated session is the only local state transition that clears the lock.
        var nextContext = context with { Transport = new object(), LocalGeneration = 2, ReceiveGeneration = 2,
            Owner = context.Owner with { Connection = 2 } };
        state.Authenticate(nextContext, NewTrainingEquipmentProtocol.PolicySha256);
        Check(!state.OutcomeUnknown, "new_authenticated_session_resets_session_lock");

        Console.WriteLine($"TRAINING_EQUIPMENT_RETURN_CURRENT PASS {checks}");
    }
}
