using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Pure transport-owner state. UI callbacks do not own sequence, tokens, targets or expiry.
public sealed class NewConfiguredNpcReadClientState
{
    private readonly TimeProvider clock;
    private long sequence,issuedAt;
    public NewConfiguredNpcReadRequest? Pending {get;private set;}
    public NewConfiguredNpcReadResult? Menu {get;private set;}
    public NewConfiguredNpcReadClientState(TimeProvider? clock=null){this.clock=clock??TimeProvider.System;}
    public void Cancel(){Pending=null;Menu=null;}
    public void Reset(){Cancel();sequence=0;}
    public bool IsExpired=>(Pending is not null||Menu is not null)&&clock.GetElapsedTime(issuedAt,clock.GetTimestamp()).TotalSeconds>NewConfiguredNpcReadProtocol.MenuSeconds;
    public bool Expire()
    {if(IsExpired){Cancel();return true;}return false;}
    public NewConfiguredNpcReadRequest Open(NewConfiguredWorldPosition position,NewConfiguredEntityState state)
    {
        Cancel();var e=state.Entity;
        issuedAt=clock.GetTimestamp();return Pending=new(checked(++sequence),position.MapEpoch,position.Revision,position.ClientMapId,e.EntityId,e.SourceId,e.PrototypeId,state.Generation);
    }
    public NewConfiguredNpcReadRequest Read(NewConfiguredWorldPosition position,string key,int page)
    {
        if(Expire()||Pending is not null||Menu is not{} menu||menu.MapEpoch!=position.MapEpoch||menu.ClientMapId!=position.ClientMapId)throw Bad("menu_unavailable");
        issuedAt=clock.GetTimestamp();return Pending=new(checked(++sequence),position.MapEpoch,position.Revision,position.ClientMapId,menu.EntityId,menu.SourceSpawnId,menu.PrototypeId,menu.Generation,menu.MenuToken,key,page);
    }
    public bool Reject(NewConfiguredWorldRejected value)
    {
        if(Pending is not{} request||value.NpcRequestId!=request.RequestId||value.MapEpoch!=request.MapEpoch)return false;
        Cancel();return true;
    }
    public bool Accept(NewConfiguredNpcReadResult value,NewConfiguredWorldPosition position,IEnumerable<NewConfiguredEntityState> roster,NewConfiguredNpcSourceCatalog source)
    {
        if(Expire()||Pending is not{} request||value.RequestId!=request.RequestId||value.MapEpoch!=position.MapEpoch)return false;
        if(value.Version!=1||value.SourceSha256!=source.IdentitySha256||value.MapEpoch!=request.MapEpoch||value.Revision!=request.Revision||value.Revision!=position.Revision||
            value.ClientMapId!=request.ClientMapId||value.ClientMapId!=position.ClientMapId||value.EntityId!=request.EntityId||value.SourceSpawnId!=request.SourceSpawnId||
            value.PrototypeId!=request.PrototypeId||value.Generation!=request.Generation||value.ChoiceKey!=request.ChoiceKey||value.Page!=request.Page||
            value.ExecutionEnabled||value.ExecutionStatus!="unsupported-read-only"||value.MenuToken is not{Length:64}||value.MenuToken.Any(c=>!char.IsAsciiHexDigit(c))||
            request.MenuToken.Length!=0&&value.MenuToken==request.MenuToken||value.ExpiresAfterSeconds!=(int)NewConfiguredNpcReadProtocol.MenuSeconds||
            value.Choices is null||value.Choices.Length>NewConfiguredNpcReadProtocol.ChoicesPerPage||value.Lines is null||value.Lines.Length>NewConfiguredNpcReadProtocol.LinesPerPage||
            value.Lines.Any(x=>x is null||x.Length>NewConfiguredNpcReadProtocol.MaximumLineCharacters)||value.Page<0||value.Pages<1||value.Page>=value.Pages)throw Bad("result_contract");
        var entity=roster.SingleOrDefault(x=>x.Entity.EntityId==value.EntityId&&x.Entity.SourceId==value.SourceSpawnId&&x.Entity.PrototypeId==value.PrototypeId&&x.Generation==value.Generation&&x.Alive&&x.Entity.IsNpc);
        if(entity is null||entity.Entity.Name!=value.NpcName||entity.Entity.SourceRecordSha256!=value.SourceRecordSha256)throw Bad("result_identity");
        source.ValidateResultContent(value);
        // Retain the issuing Open/Read timestamp: reply delivery must not renew the server token.
        Pending=null;Menu=value;return true;
    }
    private static InvalidDataException Bad(string reason)=>new("configured_npc_client_"+reason);
}
