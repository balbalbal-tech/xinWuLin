using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>One authenticated TCP owner's ephemeral, single-use read menu. No save or task writer.</summary>
public sealed class NewConfiguredNpcReadSession : IDisposable
{
    private readonly NewConfiguredNpcSourceCatalog source;
    private readonly TimeProvider clock;
    private long lastRequest,issuedAt;
    private string token="";
    private (long Epoch,uint Entity,long Generation)? contact;
    private bool closed;
    public NewConfiguredNpcReadSession(NewConfiguredNpcSourceCatalog source,TimeProvider? clock=null)
    {this.source=source??throw new ArgumentNullException(nameof(source));this.clock=clock??TimeProvider.System;}
    public void Invalidate(){token="";contact=null;}
    public void Dispose(){closed=true;Invalidate();}
    public NewConfiguredNpcReadResult Open(NewConfiguredNpcReadRequest request,NewConfiguredWorldPosition position,NewConfiguredPopulationSnapshot population)
    {
        ConsumeRequest(request);
        // An attempted new contact retires the old token even when the new target is rejected.
        Invalidate();
        if(request.MenuToken.Length!=0||request.ChoiceKey.Length!=0||request.Page!=0)throw Bad("open_shape");
        var entity=ValidateContact(request,position,population);
        return Issue(request,position,entity,"",0);
    }
    public NewConfiguredNpcReadResult Read(NewConfiguredNpcReadRequest request,NewConfiguredWorldPosition position,NewConfiguredPopulationSnapshot population)
    {
        ConsumeRequest(request);
        if(contact is not{} active||active!=(request.MapEpoch,request.EntityId,request.Generation)||token.Length!=64||
            request.MenuToken.Length!=64||!CryptographicOperations.FixedTimeEquals(System.Text.Encoding.ASCII.GetBytes(token),System.Text.Encoding.ASCII.GetBytes(request.MenuToken))||
            clock.GetElapsedTime(issuedAt,clock.GetTimestamp()).TotalSeconds>NewConfiguredNpcReadProtocol.MenuSeconds)throw Bad("menu_stale_or_replayed");
        // Single use before resolution: invalid choices cannot retain a capability.
        Invalidate();
        var entity=ValidateContact(request,position,population);
        return Issue(request,position,entity,request.ChoiceKey,request.Page);
    }
    private void ConsumeRequest(NewConfiguredNpcReadRequest request)
    {
        if(closed)throw Bad("session_closed");
        if(request is null||request.RequestId<=lastRequest||request.RequestId<=0)throw Bad("request_replayed");
        lastRequest=request.RequestId;
        if(request.MenuToken is null||request.ChoiceKey is null||request.MenuToken.Length>64||request.ChoiceKey.Length>80||request.Page<0||request.Page>4096)throw Bad("request_shape");
    }
    private NewConfiguredEntityState ValidateContact(NewConfiguredNpcReadRequest request,NewConfiguredWorldPosition position,NewConfiguredPopulationSnapshot population)
    {
        if(request.MapEpoch!=position.MapEpoch||request.Revision!=position.Revision||request.ClientMapId!=position.ClientMapId||
            population.MapEpoch!=position.MapEpoch||population.ClientMapId!=position.ClientMapId)throw Bad("stale_scope");
        var entity=population.Entities.SingleOrDefault(x=>x.Entity.EntityId==request.EntityId);
        if(entity is null||entity.Generation!=request.Generation||!entity.Alive||!entity.Entity.IsNpc||entity.Entity.SourceTable!="creature_spawn"||
            entity.Entity.ClientMapId!=position.ClientMapId||entity.Entity.SourceId!=request.SourceSpawnId||entity.Entity.PrototypeId!=request.PrototypeId)throw Bad("target_identity");
        double dx=position.X-entity.Entity.X,dz=position.Z-entity.Entity.Z;
        if(!double.IsFinite(dx)||!double.IsFinite(dz)||dx*dx+dz*dz>NewConfiguredNpcReadProtocol.ContactDistance*NewConfiguredNpcReadProtocol.ContactDistance)throw Bad("too_far");
        source.RequireEntity(entity.Entity);
        return entity;
    }
    private NewConfiguredNpcReadResult Issue(NewConfiguredNpcReadRequest request,NewConfiguredWorldPosition position,NewConfiguredEntityState entity,string key,int page)
    {
        var content=source.Page(entity.Entity.EntityId,key,page);
        token=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();issuedAt=clock.GetTimestamp();contact=(position.MapEpoch,entity.Entity.EntityId,entity.Generation);
        var e=entity.Entity;
        return new(1,source.IdentitySha256,request.RequestId,position.MapEpoch,position.Revision,e.ClientMapId,e.EntityId,e.SourceId,e.PrototypeId,
            entity.Generation,token,(int)NewConfiguredNpcReadProtocol.MenuSeconds,e.Name,e.SourceRecordSha256,content.Kind,key,content.Title,content.Lines,content.Choices,page,content.Pages);
    }
    private static InvalidOperationException Bad(string code)=>new("configured_npc_"+code);
}
