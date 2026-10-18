using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed record MobileNpcMenuOption(int Index, string? Text, int Order);
public sealed record MobileNpcDialogueSnapshot(bool Active, bool Pending, ObjGuid Npc,
    string? Name, string? Text, IReadOnlyList<MobileNpcMenuOption> Options,
    ulong? PendingSequence, ulong? CompletedSequence, int? Error, bool EndOfResponse, long KeepAliveCount,
    bool AwaitingRetiredCompletion = false, ulong? RetiredSequence = null);

// NEW explicit network-test domain. No automatic input, window or Lua execution.
public sealed partial class MobileBootstrapClient
{
    public bool EnableNpcDialogue { get; }
    private static readonly ObjGuid NpcDialogueGuid = ObjGuid.Create(24860, 10);
    // Original RPC U64 sequence domain; JSON control RequestId is unrelated.
    // Never reset this sequence on map/auth/connection retirement.
    private ulong _rpcSequence;
    private New_OrdinaryObject? _dialogueOwner;
    private CancellationTokenSource _dialogueSendScope = new();
    private ulong? _dialoguePending, _dialogueCompleted, _retiredDialogueSequence;
    private bool _retiredDialogueWindow, _retiredDialogueAwaitingCompletion;
    private long _dialogueRequestedAt, _dialogueKeepAlive;
    private int? _dialogueError;
    private bool _dialogueEof;
    private string? _dialogueName, _dialogueText;
    private readonly List<MobileNpcMenuOption> _dialogueOptions = [];
    public MobileNpcDialogueSnapshot NpcDialogue => new(
        DialogueOwnerCurrent, _dialoguePending.HasValue, NpcDialogueGuid,
        _dialogueName, _dialogueText, Array.AsReadOnly(_dialogueOptions.ToArray()),
        _dialoguePending, _dialogueCompleted, _dialogueError, _dialogueEof, _dialogueKeepAlive,
        _retiredDialogueAwaitingCompletion, _retiredDialogueSequence);

    private New_OrdinaryObject? CurrentDialogueNpc => CanMutateLivingHero && EnableNpcDialogue && EnableCrossMap &&
        WorldOwnerCurrent && Phase == MobileBootstrapPhase.InMap && Connection.Connected &&
        _objects.TryGetValue(HeroGuid, out var hero) && hero.Body is HeroCreateBody &&
        EnteredMap?.InstanceGuid.MapId == 25 && OrdinaryScope is { Registry.Active: true } scope
            ? scope.Registry.FindController(NpcDialogueGuid) : null;
    private bool DialogueOwnerCurrent => _dialogueOwner is not null &&
        ReferenceEquals(_dialogueOwner, CurrentDialogueNpc);

    public bool TryRequestNpcMain(out ulong sequence)
    {
        sequence = 0; TickNpcDialogue();
        if (_dialoguePending.HasValue || _retiredDialogueAwaitingCompletion || CurrentDialogueNpc is not { } npc || _rpcSequence == ulong.MaxValue) return false;
        _retiredDialogueWindow = false;
        _dialogueOwner = npc;
        sequence = ++_rpcSequence;
        BeginNpcRequest(sequence, MobileWorldCodec.EncodeNpcMainRequest(new(NpcDialogueGuid, sequence)));
        return true;
    }
    public bool TryReplyNpc(int index, out ulong sequence)
    {
        sequence = 0; TickNpcDialogue();
        if (!DialogueOwnerCurrent || _dialoguePending.HasValue || _dialogueError != 0 || index < 0 || index >= _dialogueOptions.Count || _rpcSequence == ulong.MaxValue) return false;
        sequence = ++_rpcSequence;
        BeginNpcRequest(sequence, MobileWorldCodec.EncodeNpcReplyRequest(new(index, sequence)));
        return true;
    }
    private void BeginNpcRequest(ulong sequence, Packet packet)
    {
        _dialoguePending = sequence; _dialogueRequestedAt = _milliseconds();
        _dialogueCompleted = null; _dialogueError = null; _dialogueEof = false;
        _ = Connection.SendPacketAsync(new(packet.Opcode, packet.Payload), _dialogueSendScope.Token);
    }
    private static bool IsNpcDialogueOpcode(ushort opcode) => opcode is 41 or 228 or 229 or 230 or 242 or 243;
    private void HandleNpcDialogue(Packet packet)
    {
        // Decode even an obsolete finite event: malformed data is not hidden.
        if (packet.Opcode == 41)
        {
            var reply = MobileWorldCodec.DecodeRpcResponse(packet);
            if (reply.Body.Length != 0 || !reply.EndOfResponse)
                throw new InvalidDataException("mobile_npc_rpc_outside_single_completion");
            if (_dialoguePending != reply.Sequence)
            {
                if (_retiredDialogueSequence == reply.Sequence)
                {
                    _retiredDialogueAwaitingCompletion = false;
                    return;
                }
                if (_dialogueCompleted == reply.Sequence) return;
                throw new InvalidDataException("mobile_npc_rpc_unrequested_sequence");
            }
            if (!DialogueOwnerCurrent) throw new InvalidDataException("mobile_npc_rpc_owner_lost");
            _dialoguePending = null; _dialogueCompleted = reply.Sequence;
            _dialogueError = reply.Error; _dialogueEof = reply.EndOfResponse;
            // Error remains explicit; preceding229 reason text is still observable.
            return;
        }
        var command = MobileWorldCodec.DecodeNpcMenuCommand(packet);
        if (!DialogueOwnerCurrent)
        {
            if (_retiredDialogueWindow) return;
            throw new InvalidDataException("mobile_npc_menu_without_request");
        }
        switch (command.Opcode)
        {
            case 242: _dialogueOptions.Clear(); _dialogueName = _dialogueText = null; break;
            case 243: _dialogueKeepAlive++; break;
            case 230: _dialogueName = command.Text; break;
            case 229: _dialogueText = command.Text; break;
            case 228:
                if (_dialogueOptions.Count >= ProtocolLimits.Default.MaxCollectionCount)
                    throw new ProtocolException("NPC menu exceeds bounded option capacity.");
                _dialogueOptions.Add(new(_dialogueOptions.Count, command.Text, command.Order)); break;
        }
    }
    private void TickNpcDialogue()
    {
        if (_dialogueOwner is not null && !DialogueOwnerCurrent) { RetireNpcDialogue(); return; }
        if (_dialoguePending is { } sequence && _milliseconds() - _dialogueRequestedAt >= 5000)
        {
            RetireNpcDialogue(); _dialogueCompleted = sequence; _dialogueError = 1;
        }
    }
    // A correlated successful AuthResult/CharacterLeave ACK is a server FIFO
    // boundary: preceding actor frames have completed or their revoked authority
    // dropped them. Timeout/request initiation alone provides no such boundary.
    // Keep the retired SN and menu window; only release the missing-41 wait.
    private void AcknowledgeNpcDialogueRetirementFence()
    {
        _retiredDialogueAwaitingCompletion = false;
    }
    private void ResetNpcDialogueConnection()
    {
        _retiredDialogueWindow = false; _retiredDialogueSequence = null; _retiredDialogueAwaitingCompletion = false;
    }
    private void RetireNpcDialogue()
    {
        if (_dialogueOwner is not null)
        {
            _retiredDialogueWindow = true;
            _retiredDialogueSequence = _dialoguePending ?? _dialogueCompleted;
            _retiredDialogueAwaitingCompletion = _dialoguePending.HasValue;
        }
        _dialogueSendScope.Cancel(); _dialogueSendScope.Dispose(); _dialogueSendScope = new();
        _dialogueOwner = null; _dialoguePending = _dialogueCompleted = null;
        _dialogueName = _dialogueText = null; _dialogueOptions.Clear();
        _dialogueError = null; _dialogueEof = false; _dialogueKeepAlive = 0;
    }
}
