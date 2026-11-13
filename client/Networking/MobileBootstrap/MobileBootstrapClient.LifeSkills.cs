using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileLifeSkillLoadState { Unknown, Loading, Loaded, Error }
public sealed record MobileLifeSkillSnapshot(MobileLifeSkillLoadState State,
    IReadOnlyList<MobileLifeSkillRecord> Records, ulong? PendingSequence, int? Error,
    uint CharacterId, long ConnectionGeneration, long AuthenticationGeneration)
{
    // GS values are not original mobile Grade/Experience.
    public IReadOnlyList<MobileGsLifeSkillRecord> GsRecords { get; init; } = Array.Empty<MobileGsLifeSkillRecord>();
    public int GsVersion { get; init; }
    public int ActorGeneration { get; init; }
    public long ActorRevision { get; init; }
}

public sealed partial class MobileBootstrapClient
{
    private MobileLifeSkillLoadState _lifeSkillState;
    private int _gsLifeSkillVersion, _lifeSkillResultVersion, _lifeSkillActorGeneration;
    private long _gsLifeSkillConnection = -1, _gsLifeSkillAuthentication = -1, _lifeSkillActorRevision;
    private IReadOnlyList<MobileGsLifeSkillRecord> _gsLifeSkillRecords = Array.Empty<MobileGsLifeSkillRecord>();
    private readonly HashSet<ulong> _gsLifeSkillOutstanding = [];
    public bool GsLifeSkillJournalAccepted => _gsLifeSkillVersion == 1 && Connection.Connected &&
        _gsLifeSkillConnection == ConnectionGeneration && _gsLifeSkillAuthentication == AuthenticationGeneration;
    private void AcceptGsLifeSkillJournalAuthentication(int version)
    {
        // Unknown future versions fall back to the unchanged original request.
        _gsLifeSkillVersion = !EnableSingleMapPlayer && !EnableSourceWorld && version == 1 ? 1 : 0;
        _gsLifeSkillConnection = ConnectionGeneration; _gsLifeSkillAuthentication = AuthenticationGeneration;
    }
    private void ClearLifeSkillRows()
    {
        _lifeSkillRecords = Array.AsReadOnly(Array.Empty<MobileLifeSkillRecord>());
        _gsLifeSkillRecords = Array.Empty<MobileGsLifeSkillRecord>();
        _lifeSkillResultVersion = _lifeSkillActorGeneration = 0; _lifeSkillActorRevision = 0;
    }
    private IReadOnlyList<MobileLifeSkillRecord> _lifeSkillRecords=Array.AsReadOnly(Array.Empty<MobileLifeSkillRecord>());
    private ulong? _lifeSkillPending,_lifeSkillCompleted;
    // Only unresolved requests need retirement tombstones; bounded NEW memory policy.
    private readonly HashSet<ulong> _lifeSkillOutstanding=[];
    private long _lifeSkillRequestedAt,_lifeSkillConnection=-1,_lifeSkillAuthentication=-1;
    private uint _lifeSkillCharacter;
    private int? _lifeSkillError;
    private CancellationTokenSource _lifeSkillSendScope=new();
    private bool LifeSkillOwnerCurrent => Connection.Connected && _lifeSkillCharacter!=0 &&
        _lifeSkillCharacter==_selectingCharacter && _lifeSkillConnection==ConnectionGeneration &&
        _lifeSkillAuthentication==AuthenticationGeneration &&
        Phase is MobileBootstrapPhase.InMap or MobileBootstrapPhase.Loading or MobileBootstrapPhase.AwaitingEnter or MobileBootstrapPhase.AwaitingLoad;
    public MobileLifeSkillSnapshot LifeSkills
    {
        get
        {
            if(_lifeSkillCharacter!=0&&!LifeSkillOwnerCurrent)RetireLifeSkills();
            return new(_lifeSkillState,_lifeSkillRecords,_lifeSkillPending,_lifeSkillError,
                _lifeSkillCharacter,_lifeSkillConnection,_lifeSkillAuthentication)
            { GsRecords = _gsLifeSkillRecords, GsVersion = _lifeSkillResultVersion,
                ActorGeneration = _lifeSkillActorGeneration, ActorRevision = _lifeSkillActorRevision };
        }
    }
    public bool CanQueryLifeSkills => (EnableOnePath||EnableRepeatedPath||EnableOrdinaryCreature) &&
        Phase==MobileBootstrapPhase.InMap && WorldOwnerCurrent && Connection.Connected && _selectingCharacter!=0;
    public bool TryRequestLifeSkills(out ulong sequence)
    {
        sequence=0;TickLifeSkills();
        if(_lifeSkillPending.HasValue)return false;
        if(!CanQueryLifeSkills||
           _rpcSequence==ulong.MaxValue||_lifeSkillOutstanding.Count>=64){RetireLifeSkills();return false;}
        _lifeSkillCharacter=_selectingCharacter;_lifeSkillConnection=ConnectionGeneration;_lifeSkillAuthentication=AuthenticationGeneration;
        sequence=++_rpcSequence;_lifeSkillOutstanding.Add(sequence);_lifeSkillPending=sequence;
        _lifeSkillRequestedAt=_milliseconds();_lifeSkillState=MobileLifeSkillLoadState.Loading;_lifeSkillError=null;
        ClearLifeSkillRows();
        bool gs = GsLifeSkillJournalAccepted;
        if (gs) _gsLifeSkillOutstanding.Add(sequence);
        var packet = gs ? MobileWorldCodec.EncodeGsLifeSkillJournalRequest(new(_lifeSkillCharacter, sequence))
            : MobileWorldCodec.EncodeLifeSkillInfoRequest(new(4,sequence));
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_lifeSkillSendScope.Token);
        return true;
    }
    private bool TryHandleLifeSkillRpc(Packet packet)
    {
        var reply=MobileWorldCodec.DecodeRpcResponse(packet);
        if (TryHandleLifeCostPointRpc(reply)) return true;
        if(!_lifeSkillOutstanding.Contains(reply.Sequence)&&_lifeSkillCompleted!=reply.Sequence)return false;
        if (_gsLifeSkillOutstanding.Contains(reply.Sequence)) throw new InvalidDataException("gs_life_reply_contract_mismatch");
        // Parse success bodies even if stale; malformed wire is never hidden.
        IReadOnlyList<MobileLifeSkillRecord>? records=reply.Error==0?MobileWorldCodec.DecodeLifeSkillInfoBody(reply.Body):null;
        if(!reply.EndOfResponse)throw new InvalidDataException("mobile_life_skill_multi_response_unavailable");
        if(reply.Error!=0&&reply.Body.Length!=0)throw new InvalidDataException("mobile_life_skill_error_body_unavailable");
        _lifeSkillOutstanding.Remove(reply.Sequence);
        if(_lifeSkillPending!=reply.Sequence)return true;
        if(!LifeSkillOwnerCurrent){RetireLifeSkills();return true;}
        _lifeSkillPending=null;_lifeSkillCompleted=reply.Sequence;_lifeSkillError=reply.Error;
        _lifeSkillState=reply.Error==0?MobileLifeSkillLoadState.Loaded:MobileLifeSkillLoadState.Error;
        _lifeSkillRecords=records??Array.AsReadOnly(Array.Empty<MobileLifeSkillRecord>());
        return true;
    }
    private bool TryHandleGsLifeSkillJournal(Packet packet)
    {
        // Always decode first, including stale packets, to reject malformed data.
        var reply = MobileWorldCodec.DecodeGsLifeSkillJournalReply(packet);
        if (!_gsLifeSkillOutstanding.Remove(reply.Sequence)) return true;
        _lifeSkillOutstanding.Remove(reply.Sequence);
        if (_lifeSkillPending != reply.Sequence) return true;
        if (!LifeSkillOwnerCurrent || !GsLifeSkillJournalAccepted) { RetireLifeSkills(); return true; }
        if (reply.CharacterId != _lifeSkillCharacter) throw new InvalidDataException("gs_life_reply_foreign_character");
        _lifeSkillPending = null; _lifeSkillCompleted = reply.Sequence; _lifeSkillError = reply.Error;
        ClearLifeSkillRows();
        _lifeSkillState = reply.Error == 0 ? MobileLifeSkillLoadState.Loaded : MobileLifeSkillLoadState.Error;
        if (reply.Error == 0)
        {
            _gsLifeSkillRecords = reply.Records; _lifeSkillResultVersion = 1;
            _lifeSkillActorGeneration = reply.Generation; _lifeSkillActorRevision = reply.ActorRevision;
        }
        return true;
    }
    private void TickLifeSkills()
    {
        TickLifeCostPoints();
        if(_lifeSkillCharacter!=0&&!LifeSkillOwnerCurrent){RetireLifeSkills();return;}
        if(_lifeSkillPending.HasValue&&_milliseconds()-_lifeSkillRequestedAt>=5000)
        {
            _lifeSkillPending=null;_lifeSkillState=MobileLifeSkillLoadState.Error;_lifeSkillError=1;
            ClearLifeSkillRows();
        }
    }
    private void RetireLifeSkills()
    {
        CancelLifeCostPointQuery();
        _lifeSkillSendScope.Cancel();_lifeSkillSendScope.Dispose();_lifeSkillSendScope=new();
        _lifeSkillPending=null;_lifeSkillState=MobileLifeSkillLoadState.Unknown;_lifeSkillError=null;
        ClearLifeSkillRows();
        _lifeSkillCharacter=0;_lifeSkillConnection=_lifeSkillAuthentication=-1;
    }
    private void ResetLifeSkillConnection()
    { ResetLifeCostPointConnection();
        _lifeSkillOutstanding.Clear(); _gsLifeSkillOutstanding.Clear(); _lifeSkillCompleted=null;
        _gsLifeSkillVersion = 0; _gsLifeSkillConnection = _gsLifeSkillAuthentication = -1; }
}
