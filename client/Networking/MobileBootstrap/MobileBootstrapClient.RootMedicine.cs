using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.MobileAttributeProtocol;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed record RootMedicineSnapshot(MobileMedicineLoadState State, MobileRootMedicineState? Value, bool Pending, string Error);
public sealed partial class MobileBootstrapClient
{
    private sealed class RootMedicineOperation(MobileRootMedicineRequest request, object hero, long epoch, long connection, long started)
    {
        internal readonly MobileRootMedicineRequest Request = request;
        internal readonly object Hero = hero;
        internal readonly long Epoch = epoch, Connection = connection, Started = started;
        internal MobileRootMedicineAuthorization? Authorization;
        internal bool Sent88, QuantitySeen, AckSeen;
        internal (int Current, int Maximum)? Resource85;
        internal string LastOwner85 = "none";
    }
    private sealed record RootMedicineRetired(RootMedicineOperation Operation, long Connection, long Epoch);
    private RootMedicineRetired? _rootMedicineRetired;
    private RootMedicineRetired? CaptureRootMedicineLeavingPrefix() => _rootMedicineOperation is {} p && CurrentRootMedicineOperation(p)
        ? new(p, ConnectionGeneration, ScopeEpoch) : null;
    private bool TryDrainRootMedicinePacket(Jianxia2.Shared.Packet packet)
    {
        if(Phase!=MobileBootstrapPhase.Leaving||_rootMedicineRetired is not {} retired||retired.Connection!=ConnectionGeneration||retired.Epoch+1!=ScopeEpoch)return false;
        var held=retired.Operation;var request=held.Request;
        if(packet.Opcode==MobileRootMedicineContract.State)
        {
            var s=ReadControl<MobileRootMedicineState>(packet);
            return s.RequestId==request.RequestId&&MobileRootMedicineV2Contract.AnyState(s)&&s.PolicyVersion==_rootMedicineVersion&&s.CharacterId==request.CharacterId&&
                s.Generation==request.Generation&&s.MovementSession==request.MovementSession&&s.MapId==request.MapId;
        }
        if(packet.Opcode==MobileRootMedicineContract.Reply)
        {
            var r=ReadControl<MobileRootMedicineReply>(packet);
            return r.RequestId==request.RequestId&&r.Action==request.Action&&r.PolicyId==RootMedicinePolicyId&&r.PolicyVersion==_rootMedicineVersion&&
                r.CharacterId==request.CharacterId&&r.Generation==request.Generation&&r.MovementSession==request.MovementSession&&r.MapId==request.MapId;
        }
        if(packet.Opcode==102&&request.Action=="configured-supply")
        {
            var added=MobileWorldCodec.DecodeInventoryCreate(new(packet.Opcode,packet.Payload));var item=added.Item.Item;
            return _rootMedicineVersion==3&&added.Storage==1&&added.Item.Slot<64&&ConfiguredMedicineNamespace(item.Guid,request.CharacterId)&&item.SerialNumber==item.Guid&&
                item.Count==1&&item.TypeId is>=900000 and<=999999&&item.Owner==request.CharacterId&&item.Creator==request.CharacterId&&item.Status==0;
        }
        if(packet.Opcode==102&&request.Action=="supply")
        {
            var added=MobileWorldCodec.DecodeInventoryCreate(new(packet.Opcode,packet.Payload));var item=added.Item.Item;
            long instance=(long)(item.Guid>>24)-0x63;
            var value=new MobileRootMedicineItem(instance,1,item.Guid,item.SerialNumber,added.Storage,added.Item.Slot,item.Count,item.TypeId);
            return MobileRootMedicineContract.IsItemValid(value,request.CharacterId)&&item.Count==MobileRootMedicineContract.InitialQuantity(instance)&&item.Owner==request.CharacterId&&item.Creator==request.CharacterId&&item.Status==0;
        }
        if(!held.Sent88||request.Item is not {} before)return false;
        if(packet.Opcode==89)return packet.Payload.Length==0;
        if(packet.Opcode==109){var v=MobileWorldCodec.DecodeInventoryCount(new(packet.Opcode,packet.Payload));return before.Count>1&&v.Storage==before.Storage&&v.Slot==before.Slot&&v.Count==before.Count-1&&v.Number==1;}
        if(packet.Opcode==103){var v=MobileWorldCodec.DecodeInventoryDelete(new(packet.Opcode,packet.Payload));return before.Count==1&&v.Storage==before.Storage&&v.Slot==before.Slot;}
        return false;
    }
    private bool _rootMedicineAccepted, _rootMedicineSending;
    private int _rootMedicineVersion=1;
    private string RootMedicinePolicyId=>_rootMedicineVersion==3?MobileRootMedicineV3Contract.PolicyId:_rootMedicineVersion==2?MobileRootMedicineV2Contract.PolicyId:MobileRootMedicineContract.PolicyId;
    private MobileMedicineExecution? RootMedicineExecution(MobileRootMedicineItem item)=>_rootMedicineState?.ExecutionDefinitions?.SingleOrDefault(d=>MedicineExecutionMatches(d,item));
    private RootMedicineOperation? _rootMedicineOperation;
    private MobileRootMedicineState? _rootMedicineState;
    private readonly Dictionary<long, MobileRootMedicineItem> _rootMedicineWire = [];
    private string _rootMedicineError = "";
    private MobileMedicineLoadState _rootMedicineLoad;
    private CancellationTokenSource _rootMedicineCancellation = new();
    public bool CanUseBladeRootMedicine => BladeRootMode && _rootMedicineAccepted && CanUseBladeRootPresentation;
    public RootMedicineSnapshot RootMedicine => new(_rootMedicineLoad, _rootMedicineState, _rootMedicineOperation is not null,
        _rootMedicineError.Length > 0 ? _rootMedicineError : _rootMedicineOperation is { } p && _milliseconds() >= p.Started &&
        _milliseconds() - p.Started >= 5000 ? "root_medicine_waiting_for_completion" : "");
    private bool RootMedicineIdle => CanUseBladeRootMedicine && TumoIdle && !TumoPending && EquipmentState is { Active: true, Busy: false };
    public bool CanSupplyRootMedicine => RootMedicineIdle && _rootMedicineState is { Granted: false, CanSupply: true, Saved: true, Busy: false };
    public bool CanUseRootMedicine(MobileRootMedicineItem item) => RootMedicineIdle &&
        _rootMedicineState is { Granted: true, Saved: true, Busy: false } s && s.Items.Contains(item) &&
        _rootMedicineWire.GetValueOrDefault(item.SourceInstanceId) == item &&
        (_rootMedicineVersion<2||MedicineExecutionMatches(RootMedicineExecution(item),item)) &&
        (MedicineItemHp(item)
            ? Presentation.CurrentHp is > 0 and < 105 && Presentation.CurrentMaxHp == 105
            : Presentation.CurrentHp is > 0 && Presentation.CurrentMp is >= 0 and < 110 && Presentation.CurrentMaxMp == 110);
    public bool TryRequestRootMedicineState() => SubmitRootMedicine("state", null);
    public bool TrySupplyRootMedicine() => CanSupplyRootMedicine && SubmitRootMedicine("supply", null);
    public bool TryUseRootMedicine(MobileRootMedicineItem item) => CanUseRootMedicine(item) && SubmitRootMedicine("use", item);
    private bool SubmitRootMedicine(string action, MobileRootMedicineItem? item)
    {
        if (!CanUseBladeRootMedicine || _rootMedicineOperation is not null || _tumoState is not { } owner || Presentation.Hero is not { } hero) return false;
        var request = new MobileRootMedicineRequest { ExecutionVersion=_rootMedicineVersion>=2?_rootMedicineVersion:0,DefinitionSha256=action=="configured-supply"?_rootMedicineState?.ConfiguredOffer?.DefinitionSha256:action=="use"&&item is not null&&_rootMedicineVersion>=2?RootMedicineExecution(item)?.DefinitionSha256:null,RequestId = Guid.NewGuid().ToString("N"), Action = action,
            CharacterId = owner.CharacterId, Generation = owner.Generation, MovementSession = owner.MovementSession, MapId = owner.MapId,
            ExpectedMedicineRevision = _rootMedicineState?.Revision ?? 0,
            // Supply binds the exact issued medicine view, never a revision
            // synthesized by taking max across unrelated owner publications.
            ExpectedPlayerRevision = action is "supply" or "configured-supply" ? _rootMedicineState?.PlayerRevision ?? 0 : Math.Max(_rootMedicineState?.PlayerRevision ?? 0, owner.PlayerRevision), Item = item };
        _rootMedicineSending = true;
        try
        {
            SendControl(MobileRootMedicineContract.Request, request);
            _rootMedicineOperation = new(request, hero, ScopeEpoch, ConnectionGeneration, _milliseconds());
            _rootMedicineLoad = MobileMedicineLoadState.Loading; _rootMedicineError = ""; return true;
        }
        finally { _rootMedicineSending = false; }
    }
    private bool AdmitRootMedicineControl(ushort op, Versioned value) => op == MobileRootMedicineContract.Request &&
        _rootMedicineSending && CanUseBladeRootMedicine && _rootMedicineOperation is null && value is MobileRootMedicineRequest;
    private Versioned PrepareRootMedicineAuthentication(ushort opcode, Versioned value)
    {
        if (opcode is Op.AuthLogin or Op.AuthRegister && value is AuthRequest a)
        {
            if (a.BladeRootMedicine && !BladeRootMode) throw new InvalidOperationException("root_medicine_profile");
            _rootMedicineAccepted = false; return a with { BladeRootMedicine = BladeRootMode,RootMedicineMaxVersion=BladeRootMode?3:0 };
        }
        if (opcode == Op.AuthResume && value is ResumeRequest r)
        {
            if (r.BladeRootMedicine && !BladeRootMode) throw new InvalidOperationException("root_medicine_profile");
            _rootMedicineAccepted = false; return r with { BladeRootMedicine = BladeRootMode,RootMedicineMaxVersion=BladeRootMode?3:0 };
        }
        if (opcode == Op.Logout) _rootMedicineAccepted = false;
        return value;
    }
    private readonly record struct RootMedicineAuthenticationDecision(int Version, bool Accepted);
    // Pure preflight. The caller commits only after every feature has passed authentication.
    private RootMedicineAuthenticationDecision PreflightRootMedicineAuthentication(AuthResult auth)
    {
        if (auth.BladeRootMedicineAccepted && !BladeRootMode) throw new InvalidDataException("root_medicine_unrequested_capability");
        if(auth.RootMedicineSelectedVersion is not(0 or 2 or 3)||!auth.BladeRootMedicineAccepted&&auth.RootMedicineSelectedVersion!=0)throw new InvalidDataException("root_medicine_unrequested_version");
        return new(auth.RootMedicineSelectedVersion >= 2 ? auth.RootMedicineSelectedVersion : 1, BladeRootMode && auth.BladeRootMedicineAccepted);
    }
    private void CommitRootMedicineAuthentication(RootMedicineAuthenticationDecision decision)
    {
        _rootMedicineVersion = decision.Version;
        _rootMedicineAccepted = decision.Accepted;
    }
    private bool RootMedicineScope(uint character, int generation, string session, int map) => CanUseBladeRootMedicine &&
        _tumoState is { } s && s.CharacterId == character && s.Generation == generation && s.MovementSession == session && s.MapId == map;
    private bool CurrentRootMedicineOperation(RootMedicineOperation p) => p.Connection == ConnectionGeneration && p.Epoch == ScopeEpoch &&
        ReferenceEquals(p.Hero, Presentation.Hero) && RootMedicineScope(p.Request.CharacterId, p.Request.Generation, p.Request.MovementSession, p.Request.MapId);
    private static bool RootMedicineNamespace(uint guid, uint character) => Enumerable.Range(4, 4).Any(i => guid == MobileRootMedicineContract.WireGuid(character, i));
    private MobileRootMedicineItem ReadRootMedicineItem(int storage, ItemInSlot wire)
    {
        var item = wire.Item;
        long instance = (item.Guid >> 24) - 0x63;
        var value = new MobileRootMedicineItem(instance, 1, item.Guid, item.SerialNumber, storage, wire.Slot, item.Count, item.TypeId);
        if (!MobileRootMedicineContract.IsItemValid(value, _selectingCharacter) || item.Owner != _selectingCharacter ||
            item.Creator != _selectingCharacter || item.Status != 0) throw new InvalidDataException("root_medicine_wire_item");
        return value;
    }
    private IReadOnlyList<ItemInSlot>? ExtractRootMedicineInventory(ObjGuid hero, HeroCreateBody body)
    {
        if (!BladeRootMode || !_rootMedicineAccepted) return null;
        if (hero.Uid != _selectingCharacter) throw new InvalidDataException("root_medicine_hero");
        _rootMedicineWire.Clear();_rootMedicineConfiguredWire=null;
        var rest = new List<ItemInSlot>();
        foreach (var wire in body.Hero.Inventory.Bag)
        {
            if(ConfiguredMedicineNamespace(wire.Item.Guid,hero.Uid)){ReadConfiguredMedicineWire(1,wire);continue;}
            if (!RootMedicineNamespace(wire.Item.Guid, hero.Uid)) { rest.Add(wire); continue; }
            var item = ReadRootMedicineItem(1, wire);
            if (_rootMedicineConfiguredWire?.Slot==item.Slot || !_rootMedicineWire.TryAdd(item.SourceInstanceId, item)) throw new InvalidDataException("root_medicine_duplicate_item");
        }
        if (_rootMedicineWire.Values.Select(x => x.Slot).Distinct().Count() != _rootMedicineWire.Count ||
            rest.Any(x => _rootMedicineWire.Values.Any(i => i.Slot == x.Slot)||_rootMedicineConfiguredWire?.Slot==x.Slot)) throw new InvalidDataException("root_medicine_inventory_slot");
        return rest;
    }
    private void SyncRootMedicineSlots()
    {
        var slots=_rootMedicineWire.Values.Select(i=>i.Slot).ToList();
        if(_rootMedicineConfiguredWire is{} w)
        {
            // A validated configured item has both a raw wire and a bound identity, not two inventory entries.
            var bound=_rootMedicineWire.Values.Where(i=>i.WireGuid==w.Item.Guid).ToArray();
            if(bound.Length>1||bound.Any(i=>i.Storage!=1||i.Slot!=w.Slot||i.SerialNumber!=w.Item.SerialNumber||i.DisplayTypeId!=w.Item.TypeId||i.Count!=w.Item.Count))
                throw new InvalidDataException("configured_medicine_slot_binding");
            if(bound.Length==0)slots.Add(w.Slot);
        }
        if(slots.Distinct().Count()!=slots.Count)throw new InvalidDataException("root_medicine_inventory_slot");
        EquipmentState?.SetRootMedicineSlots(slots,_rootMedicineVersion==3);
    }
    private bool TryReceiveRootMedicineWorld(MobilePacket packet)
    {
        if (!BladeRootMode || !_rootMedicineAccepted || packet.Opcode is not (89 or 102 or 103 or 109)) return false;
        if (Phase == MobileBootstrapPhase.Leaving) return false;
        if (!WorldOwnerCurrent || Presentation.Hero is null) throw new InvalidDataException("root_medicine_world_scope");
        var held = _rootMedicineOperation;
        if (packet.Opcode == 102)
        {
            var add = MobileWorldCodec.DecodeInventoryCreate(packet);
            if(ConfiguredMedicineNamespace(add.Item.Item.Guid,_selectingCharacter))
            {
                if(held is null||held.Request.Action!="configured-supply"||!CurrentRootMedicineOperation(held)||EquipmentState is not{Active:true,Busy:false} eq||eq.Items.Any(i=>i.Storage==1&&i.Slot==add.Item.Slot))throw new InvalidDataException("configured_medicine_unsolicited_grant");
                ReadConfiguredMedicineWire(add.Storage,add.Item);SyncRootMedicineSlots();return true;
            }
            if (!RootMedicineNamespace(add.Item.Item.Guid, _selectingCharacter)) return false;
            if (held is null || held.Request.Action != "supply" || !CurrentRootMedicineOperation(held)) throw new InvalidDataException("root_medicine_unsolicited_grant");
            var value = ReadRootMedicineItem(add.Storage, add.Item);
            if (value.Count != MobileRootMedicineContract.InitialQuantity(value.SourceInstanceId) ||
                _rootMedicineWire.Values.Any(x => x.Slot == value.Slot) || _rootMedicineConfiguredWire?.Slot==value.Slot ||
                EquipmentState is not { Active: true, Busy: false } equipment || equipment.Items.Any(x => x.Storage == 1 && x.Slot == value.Slot) ||
                !_rootMedicineWire.TryAdd(value.SourceInstanceId, value)) throw new InvalidDataException("root_medicine_grant_item");
            SyncRootMedicineSlots(); return true;
        }
        if (held is not { Sent88: true, Request.Item: { } before } || !CurrentRootMedicineOperation(held))
        {
            if (packet.Opcode == 89) return true; // No receipt or state is granted by an old acknowledgement.
            throw new InvalidDataException("root_medicine_quantity_without_use");
        }
        if (packet.Opcode == 89)
        {
            if (!held.QuantitySeen || held.Resource85 is null || held.AckSeen || packet.Payload.Length != 0) throw new InvalidDataException($"root_medicine_ack_order:q={held.QuantitySeen};r={held.Resource85 is not null};a={held.AckSeen};len={packet.Payload.Length};last85={held.LastOwner85}");
            held.AckSeen = true; return true;
        }
        if (held.QuantitySeen || _rootMedicineWire.GetValueOrDefault(before.SourceInstanceId) != before)
            throw new InvalidDataException("root_medicine_quantity_duplicate");
        if (packet.Opcode == 109)
        {
            var value = MobileWorldCodec.DecodeInventoryCount(packet);
            if (before.Count <= 1 || value.Storage != before.Storage || value.Slot != before.Slot || value.Count != before.Count - 1 || value.Number != 1)
                throw new InvalidDataException("root_medicine_quantity_change");
            _rootMedicineWire[before.SourceInstanceId] = before with { Count = value.Count };
        }
        else
        {
            var value = MobileWorldCodec.DecodeInventoryDelete(packet);
            if (before.Count != 1 || value.Storage != before.Storage || value.Slot != before.Slot) throw new InvalidDataException("root_medicine_delete");
            _rootMedicineWire.Remove(before.SourceInstanceId);if(ConfiguredMedicineNamespace(before.WireGuid,_selectingCharacter))_rootMedicineConfiguredWire=null; SyncRootMedicineSlots();
        }
        held.QuantitySeen = true; return true;
    }
    private void ObserveRootMedicineHealth(AttributeUpdate update)
    {
        if (_rootMedicineOperation is not { Sent88: true, Request.Item: { } item } held || update.Guid != HeroGuid) return;
        bool operationCurrent = CurrentRootMedicineOperation(held);
        held.LastOwner85 = $"guid={update.Guid};current={operationCurrent};quantity={held.QuantitySeen};indices={string.Join(',', update.Values.Select(v => v.Index))}";
        if (!held.QuantitySeen || held.Resource85 is not null || !operationCurrent) return;
        int index = (held.Authorization?.Execution is{} effect?MedicineExecutionHp(effect):MobileRootMedicineContract.IsHp(item.SourceInstanceId)) ? 3 : 5;
        var values = update.Values.ToArray();
        if (values.Length != 2 || values.Count(v => v.Index == index) != 1 || values.Count(v => v.Index == index + 1) != 1) return;
        long current = checked((long)values.Single(v => v.Index == index).RawBits);
        long maximum = checked((long)values.Single(v => v.Index == index + 1).RawBits);
        if (current < 0 || current > int.MaxValue || maximum < 1 || maximum > int.MaxValue) throw new InvalidDataException("root_medicine_resource85");
        held.Resource85 = ((int)current, (int)maximum);
    }
    private void ValidateRootMedicineState(MobileRootMedicineState state, bool mutation)
    {
        if (!MobileRootMedicineV2Contract.AnyState(state)||state.PolicyVersion!=_rootMedicineVersion || !RootMedicineScope(state.CharacterId, state.Generation, state.MovementSession, state.MapId) ||
            !state.Items.OrderBy(x => x.SourceInstanceId).SequenceEqual(RootMedicineWireFor(state).Values.OrderBy(x => x.SourceInstanceId)))
            throw new InvalidDataException("root_medicine_state_shape_or_inventory");
        if (_rootMedicineState is { } old && (state.StateSequence <= old.StateSequence || state.Revision < old.Revision ||
            state.PlayerRevision < old.PlayerRevision || state.HpUsed < old.HpUsed || state.MpUsed < old.MpUsed || old.Granted && !state.Granted ||
            !mutation && (state.Revision != old.Revision || state.Granted != old.Granted))) throw new InvalidDataException("root_medicine_state_regression");
    }
    private void PublishRootMedicineState(MobileRootMedicineState state, string error)
    {
        var validatedWire=RootMedicineWireFor(state);_rootMedicineWire.Clear();foreach(var (key,value) in validatedWire)_rootMedicineWire.Add(key,value);SyncRootMedicineSlots();
        _rootMedicineState = state; _rootMedicineLoad = MobileMedicineLoadState.Ready; _rootMedicineError = error;
    }
    private void ReceiveRootMedicineControl(Jianxia2.Shared.Packet packet)
    {
        if (!BladeRootMode || !_rootMedicineAccepted) throw new InvalidDataException("root_medicine_capability");
        if (Phase == MobileBootstrapPhase.Leaving) return;
        if (_rootMedicineOperation is not { } held) return;
        if (packet.Opcode == MobileRootMedicineContract.State)
        {
            var state = ReadControl<MobileRootMedicineState>(packet);
            if (state.RequestId != held.Request.RequestId) return;
            if (held.Request.Action != "state" || !CurrentRootMedicineOperation(held)) throw new InvalidDataException("root_medicine_state_request");
            ValidateRootMedicineState(state, false);
            if (!Correlate(state.RequestId, MobileRootMedicineContract.Request)) return;
            _rootMedicineOperation = null; PublishRootMedicineState(state, state.Code); return;
        }
        var reply = ReadControl<MobileRootMedicineReply>(packet);
        if (reply.RequestId != held.Request.RequestId) return;
        if (!CurrentRootMedicineOperation(held) || reply.PolicyId != RootMedicinePolicyId || reply.PolicyVersion != _rootMedicineVersion ||
            reply.Action != held.Request.Action || reply.CharacterId != held.Request.CharacterId || reply.Generation != held.Request.Generation ||
            reply.MovementSession != held.Request.MovementSession || reply.MapId != held.Request.MapId || reply.Code is null || reply.Code.Length > 256)
            throw new InvalidDataException("root_medicine_reply_identity");
        string operation = MobileRootMedicineContract.OperationIdFor(held.Request), hash = MobileRootMedicineContract.RequestHashFor(held.Request);
        if (reply.Stage == "authorized")
        {
            if (held.Authorization is not null) return;
            if (!reply.Accepted || !reply.Saved || reply.Code.Length != 0 || reply.Action != "use" || reply.Grant is not null || reply.ConfiguredGrant is not null || reply.Use is not null || reply.Authorization is not { } auth ||
                auth.OperationId != operation || auth.RequestHash != hash || auth.MedicineRevision != held.Request.ExpectedMedicineRevision ||
                auth.Item != held.Request.Item || auth.ExpiresUnixMs <= 0 || !CanMutateLivingHero ||
                (_rootMedicineVersion>=2? !MedicineExecutionMatches(auth.Execution,auth.Item)||auth.Execution!.DefinitionSha256!=held.Request.DefinitionSha256||auth.Execution!=RootMedicineExecution(auth.Item):auth.Execution is not null))
                throw new InvalidDataException("root_medicine_authorization");
            held.Authorization = auth; held.Sent88 = true;
            var use = MobileWorldCodec.EncodeItemUse(new(checked((uint)auth.Item.Storage), auth.Item.Slot, 1));
            _ = Connection.SendPacketAsync(new(use.Opcode, use.Payload), _rootMedicineCancellation.Token); return;
        }
        if (reply.Stage is not ("completed" or "rejected") || reply.State is not { } final || reply.Authorization is not null)
            throw new InvalidDataException("root_medicine_completion_shape");
        if (!reply.Accepted)
        {
            if (reply.Stage != "rejected" || reply.Grant is not null || reply.ConfiguredGrant is not null || reply.Use is not null || held.QuantitySeen || held.Resource85 is not null ||
                reply.Code.Length == 0) throw new InvalidDataException("root_medicine_rejected_mutation");
            ValidateRootMedicineState(final, false);
        }
        else
        {
            if (reply.Stage != "completed" || !reply.Saved || !final.Saved || reply.Code.Length != 0) throw new InvalidDataException("root_medicine_unsaved_completion");
            if (reply.Action == "supply")
            {
                if (!MobileRootMedicineContract.IsGrantValid(reply.Grant) || reply.Grant is not { } grant || reply.Use is not null || reply.ConfiguredGrant is not null ||
                    grant.OperationId != operation || grant.RequestHash != hash || grant.CharacterId != reply.CharacterId ||
                    grant.Generation != reply.Generation || grant.MovementSession != reply.MovementSession || grant.MapId != reply.MapId ||
                    final.Revision != 1 || final.HpUsed != 0 || final.MpUsed != 0 || final.PlayerRevision != grant.PlayerRevision ||
                    !final.Items.OrderBy(x => x.SourceInstanceId).SequenceEqual(grant.Items.OrderBy(x => x.SourceInstanceId)))
                    throw new InvalidDataException("root_medicine_grant_receipt");
            }
            else if(reply.Action=="configured-supply")
            {
                if(_rootMedicineVersion!=3||!MobileRootMedicineV3Contract.GrantValid(reply.ConfiguredGrant)||reply.ConfiguredGrant is not{} grant||reply.Grant is not null||reply.Use is not null||
                 grant.OperationId!=operation||grant.RequestHash!=hash||grant.CharacterId!=reply.CharacterId||grant.Generation!=reply.Generation||grant.MovementSession!=reply.MovementSession||grant.MapId!=reply.MapId||
                 grant.RevisionBefore!=held.Request.ExpectedMedicineRevision||grant.Execution.DefinitionSha256!=held.Request.DefinitionSha256||final.ConfiguredGrant!=grant||final.ExecutionPhase!="configured"||
                 final.Revision!=grant.RevisionAfter||final.PlayerRevision!=grant.PlayerRevision||final.ConfiguredUsed!=0)throw new InvalidDataException("configured_medicine_grant_receipt");
            }
            else if (reply.Action == "use")
            {
                if (!MobileRootMedicineV2Contract.AnyUse(reply.Use) || reply.Use is not { } used || reply.Grant is not null || reply.ConfiguredGrant is not null ||
                    held.Authorization is null || used.Execution!=held.Authorization.Execution || used.PolicyVersion!=MedicineUseVersion || !held.QuantitySeen || !held.AckSeen || held.Resource85 is not { } observed ||
                    used.OperationId != operation || used.RequestHash != hash || used.CharacterId != reply.CharacterId || used.Generation != reply.Generation ||
                    used.MovementSession != reply.MovementSession || used.MapId != reply.MapId || used.ItemBefore != held.Request.Item ||
                    used.RevisionBefore != held.Request.ExpectedMedicineRevision || final.Revision != used.RevisionAfter || final.PlayerRevision != used.PlayerRevision || final.Hp != used.HpAfter || final.Mp != used.MpAfter ||
                    _rootMedicineState is not { } previous || final.HpUsed != previous.HpUsed + (MobileRootMedicineContract.IsHp(used.ItemBefore.SourceInstanceId) ? 1 : 0) ||
                    final.MpUsed != previous.MpUsed + (used.ItemBefore.SourceInstanceId is 6 or 7 ? 1 : 0) ||
                    observed != (MedicineItemHp(used.ItemBefore) ? (used.HpAfter, used.MaxHp) : (used.MpAfter, used.MaxMp)))
                    throw new InvalidDataException("root_medicine_use_receipt_or_wire");
            }
            else throw new InvalidDataException("root_medicine_completion_action");
            ValidateRootMedicineState(final, true);
        }
        if (!Correlate(reply.RequestId, MobileRootMedicineContract.Request)) return;
        _rootMedicineOperation = null; PublishRootMedicineState(final, reply.Code);
    }
    private bool ReceiveRootMedicineFailure(ActionResult result)
    {
        if(result.RequestOpcode!=MobileRootMedicineContract.Request||_rootMedicineOperation is not {} held||result.RequestId!=held.Request.RequestId)return false;
        if(result.Success||held.QuantitySeen||held.Resource85 is not null)throw new InvalidDataException("root_medicine_unexpected_result");
        RetireRootMedicineOperation();_rootMedicineError=result.Error;_rootMedicineLoad=MobileMedicineLoadState.Error;return true;
    }
    private void RetireRootMedicineOperation()
    {
        if (_rootMedicineOperation is { } held) { _pending.Remove(held.Request.RequestId); _controlDeadline.Complete(held.Request.RequestId); }
        _rootMedicineCancellation.Cancel(); _rootMedicineCancellation.Dispose(); _rootMedicineCancellation = new();
        _rootMedicineOperation = null; _rootMedicineError = "";
    }
    private void RetireRootMedicine()
    {
        RetireRootMedicineOperation(); _rootMedicineRetired = null; _rootMedicineState = null; _rootMedicineWire.Clear();_rootMedicineConfiguredWire=null; _rootMedicineLoad = MobileMedicineLoadState.Unknown;
    }
}
