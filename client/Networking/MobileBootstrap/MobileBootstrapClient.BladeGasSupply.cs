using Jianxia2.Shared;

namespace Jianxia2.Client.Networking.MobileBootstrap;

// A confirmed NEW K operation authorizes exactly one current-owner Gas increase.
// HP/MP, combat receipts, cooldown deadlines and rendered effects are not touched.
public sealed partial class MobileBootstrapClient
{
    private sealed record BladeGasSupplyPending(MobileBladeGasSupplyRequest Request, object Hero,
        long Connection, long Epoch, long StateSequence, long NextCastSequence, MobileBladeGasState GasBefore,
        MobileBladeCooldownState[] Cooldowns, long RequestedAt)
    {
        public MobileBladeGasSupplyReceipt? Receipt { get; init; }
    }
    private BladeGasSupplyPending? _bladeGasSupply;
    private bool _bladeGasSupplySending;
    private string _bladeGasSupplyError = "";
    private long _bladeGasSupplySequence;
    public bool HasBladeTestGasSupply => CanUseBladeRootPresentation && _tumoState is { } s &&
        MobileBladeGasSupplyContract.IsPolicyValid(s.GasSupplyPolicy) &&
        MobileBladeGasSupplyContract.IsStateValid(s.Gas, s.GasSupplyPolicy);
    public bool BladeTestGasRefillPending => _bladeGasSupply is not null;
    public string BladeTestGasRefillError => _bladeGasSupplyError.Length != 0 ? _bladeGasSupplyError :
        _bladeGasSupply is { } pending && _milliseconds() >= pending.RequestedAt &&
        _milliseconds() - pending.RequestedAt >= 5000 ? "blade_root_gas_supply_waiting_for_completion" : "";
    public bool CanRefillBladeTestGas => HasBladeTestGasSupply && TumoIdle && !TumoPending &&
        EquipmentState is { Active: true, Busy: false } &&
        _tumoState is { Saved: true, PendingCastSerial: 0, RootImpact: null, Revision: > 0 and < long.MaxValue,
            Gas: { Current: < 10, Revision: < long.MaxValue } };
    public bool TryRefillBladeTestGas()
    {
        if (!CanRefillBladeTestGas || _tumoState is not { Gas: { } gas, Cooldowns: { } cooldowns } s ||
            Presentation.Hero is not { } hero) return false;
        var request = new MobileBladeGasSupplyRequest
        {
            RequestId = Guid.NewGuid().ToString("N"), CharacterId = HeroGuid.Uid, Generation = s.Generation,
            MovementSession = s.MovementSession, MapId = s.MapId, PositionRevision = s.PositionRevision,
            ExpectedOwnerRevision = s.Revision, ExpectedGasRevision = gas.Revision, ExpectedGasCurrent = gas.Current
        };
        _bladeGasSupplySending = true;
        try
        {
            string id = SendControl(MobileBladeGasSupplyContract.Request, request);
            if (id != request.RequestId) throw new InvalidOperationException("blade_root_gas_supply_request_id");
            _bladeGasSupply = new(request, hero, ConnectionGeneration, ScopeEpoch, s.StateSequence,
                s.NextCastSequence, gas, cooldowns.ToArray(), _milliseconds());
            _bladeGasSupplyError = ""; return true;
        }
        finally { _bladeGasSupplySending = false; }
    }
    private bool AdmitBladeGasSupplyControl(ushort opcode, Versioned value) =>
        opcode == MobileBladeGasSupplyContract.Request && _bladeGasSupplySending && CanRefillBladeTestGas &&
        value is MobileBladeGasSupplyRequest;
    private bool CurrentBladeGasSupply(BladeGasSupplyPending held) => CanUseBladeRootPresentation &&
        held.Connection == ConnectionGeneration && held.Epoch == ScopeEpoch && ReferenceEquals(held.Hero, Presentation.Hero) &&
        _tumoState is { } s && s.CharacterId == held.Request.CharacterId && s.Generation == held.Request.Generation &&
        s.MovementSession == held.Request.MovementSession && s.MapId == held.Request.MapId;
    private static bool BladeGasSupplyReplyMatches(MobileBladeGasSupplyReply reply, BladeGasSupplyPending held)
    {
        var request = held.Request;
        if (reply.RequestId != request.RequestId || reply.PolicyId != MobileBladeGasSupplyContract.PolicyId ||
            reply.CharacterId != request.CharacterId || reply.Generation != request.Generation ||
            reply.MovementSession != request.MovementSession || reply.MapId != request.MapId ||
            reply.Code is null || reply.Code.Length > 256) return false;
        if (!reply.Accepted) return !reply.WasReplay && reply.Receipt is null && reply.Code.Length != 0;
        if (!reply.Saved || reply.Code.Length != 0 || !MobileBladeGasSupplyContract.IsReceiptValid(reply.Receipt) ||
            reply.Receipt is not { } receipt) return false;
        return receipt.CharacterId == request.CharacterId && receipt.Generation == request.Generation &&
            receipt.MovementSession == request.MovementSession && receipt.MapId == request.MapId &&
            receipt.OperationId == MobileBladeGasSupplyContract.OperationIdFor(request.RequestId, request.MovementSession) &&
            receipt.RequestHash == MobileBladeGasSupplyContract.RequestHashFor(request) &&
            receipt.OwnerRevisionBefore == request.ExpectedOwnerRevision && receipt.GasBefore == held.GasBefore &&
            receipt.AfterCastSequence == held.NextCastSequence - 1;
    }
    private void ReceiveBladeGasSupplyReply(Jianxia2.Shared.Packet packet)
    {
        if (!CanUseBladeRootPresentation) throw new InvalidDataException("blade_root_gas_supply_scope");
        var reply = ReadControl<MobileBladeGasSupplyReply>(packet);
        if (_bladeGasSupply is not { } held || reply.RequestId != held.Request.RequestId) return;
        if (!CurrentBladeGasSupply(held) || !BladeGasSupplyReplyMatches(reply, held))
            throw new InvalidDataException("blade_root_gas_supply_reply");
        if (held.Receipt is not null) return; // Duplicate reply cannot rearm or replace an authorization.
        if (reply.Accepted && reply.Receipt!.Sequence <= _bladeGasSupplySequence)
            throw new InvalidDataException("blade_root_gas_supply_sequence");
        if (!Correlate(reply.RequestId, MobileBladeGasSupplyContract.Request)) return;
        if (!reply.Accepted) { _bladeGasSupply = null; _bladeGasSupplyError = reply.Code; return; }
        _bladeGasSupplySequence = reply.Receipt!.Sequence;
        _bladeGasSupply = held with { Receipt = reply.Receipt };
        _bladeGasSupplyError = ""; // The exact following2961, not this reply, updates the visible Gas.
    }
    private bool ValidateBladeGasStateTransition(MobileTumoDemoState state)
    {
        if (!BladeRootMode || _tumoState?.Gas is not { } oldGas || state.Gas is not { } gas) return false;
        bool authorized = _bladeGasSupply is { Receipt: { } receipt } held && CurrentBladeGasSupply(held) &&
            MobileBladeGasSupplyContract.IsPolicyValid(state.GasSupplyPolicy) &&
            state.StateSequence > held.StateSequence && state.Revision == receipt.OwnerRevisionAfter &&
            state.NextCastSequence == held.NextCastSequence && state.PendingCastSerial == 0 && state.RootImpact is null &&
            state.Saved && state.Gas == receipt.GasAfter && oldGas == receipt.GasBefore &&
            state.Cooldowns is { } cooldowns && held.Cooldowns.SequenceEqual(cooldowns);
        if (gas.Revision < oldGas.Revision || gas.Revision == oldGas.Revision && gas != oldGas ||
            (gas.Current > oldGas.Current || gas.PolicyId != oldGas.PolicyId || gas.Version != oldGas.Version) && !authorized)
            throw new InvalidDataException("mobile_blade_gas_regression");
        return authorized;
    }
    private bool ReceiveBladeGasSupplyFailure(ActionResult result)
    {
        if (result.RequestOpcode != MobileBladeGasSupplyContract.Request || _bladeGasSupply is not { } held ||
            result.RequestId != held.Request.RequestId) return false;
        if (result.Success || held.Receipt is not null) throw new InvalidDataException("blade_root_gas_supply_unexpected_result");
        _bladeGasSupply = null; _bladeGasSupplyError = result.Error; return true;
    }
    private void RetireBladeGasSupply()
    {
        if (_bladeGasSupply is { } held) { _pending.Remove(held.Request.RequestId); _controlDeadline.Complete(held.Request.RequestId); }
        _bladeGasSupply = null; _bladeGasSupplySending = false; _bladeGasSupplyError = ""; _bladeGasSupplySequence = 0;
    }
}
