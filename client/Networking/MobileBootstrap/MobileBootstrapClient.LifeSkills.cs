using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public enum MobileLifeSkillLoadState { Unknown, Loading, Loaded, Error }
public sealed record MobileLifeSkillSnapshot(MobileLifeSkillLoadState State,
    IReadOnlyList<MobileLifeSkillRecord> Records, ulong? PendingSequence, int? Error,
    uint CharacterId, long ConnectionGeneration, long AuthenticationGeneration);

public sealed partial class MobileBootstrapClient
{
    private MobileLifeSkillLoadState _lifeSkillState;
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
                _lifeSkillCharacter,_lifeSkillConnection,_lifeSkillAuthentication);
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
        _lifeSkillRecords=Array.AsReadOnly(Array.Empty<MobileLifeSkillRecord>());
        var packet=MobileWorldCodec.EncodeLifeSkillInfoRequest(new(4,sequence));
        _=Connection.SendPacketAsync(new(packet.Opcode,packet.Payload),_lifeSkillSendScope.Token);
        return true;
    }
    private bool TryHandleLifeSkillRpc(Packet packet)
    {
        var reply=MobileWorldCodec.DecodeRpcResponse(packet);
        if(!_lifeSkillOutstanding.Contains(reply.Sequence)&&_lifeSkillCompleted!=reply.Sequence)return false;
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
    private void TickLifeSkills()
    {
        if(_lifeSkillCharacter!=0&&!LifeSkillOwnerCurrent){RetireLifeSkills();return;}
        if(_lifeSkillPending.HasValue&&_milliseconds()-_lifeSkillRequestedAt>=5000)
        {
            _lifeSkillPending=null;_lifeSkillState=MobileLifeSkillLoadState.Error;_lifeSkillError=1;
            _lifeSkillRecords=Array.AsReadOnly(Array.Empty<MobileLifeSkillRecord>());
        }
    }
    private void RetireLifeSkills()
    {
        _lifeSkillSendScope.Cancel();_lifeSkillSendScope.Dispose();_lifeSkillSendScope=new();
        _lifeSkillPending=null;_lifeSkillState=MobileLifeSkillLoadState.Unknown;_lifeSkillError=null;
        _lifeSkillRecords=Array.AsReadOnly(Array.Empty<MobileLifeSkillRecord>());
        _lifeSkillCharacter=0;_lifeSkillConnection=_lifeSkillAuthentication=-1;
    }
    private void ResetLifeSkillConnection()
    { _lifeSkillOutstanding.Clear();_lifeSkillCompleted=null; }
}
