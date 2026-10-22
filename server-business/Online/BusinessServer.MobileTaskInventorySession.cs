using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // NEW task-only inventory contact. Native metric/clock persistence increments
    // player.Revision without changing inventory or actor.Revision. Bind the exact
    // issued revision AND semantic state, not a silently refreshed generic token.
    private sealed record MobileTaskInventorySession(string Token,string MenuToken,uint Owner,int Generation,long IssuedRevision,
        string Fingerprint,long Started,long Expires);
    private readonly Dictionary<long,MobileTaskInventorySession> _mobileTaskInventorySessions=[];
    private string MobileTaskInventoryFingerprint(StarterStoryCaller caller)
    {
        var p=_store.State.AdventurePlayers[caller.CharacterId];var a=_store.State.Gameplay.Actors[caller.CharacterId];
        return Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new {
            p.CharacterId,p.CharacterGeneration,p.Inventory,p.Tasks,p.MobileTaskFlow,p.Experience,p.OrdinaryGrowth,p.Hp,p.MaxHp,
            ActorLevel=a.Level,ActorRevision=a.Revision,a.Economy
        },BusinessStore.Json))).ToLowerInvariant();
    }
    private bool ValidMobileTaskInventory(Peer peer,StarterStoryCaller caller,MobileTaskInventorySession held,MobileStarter261Menu menu)
    {
        var p=_store.State.AdventurePlayers[caller.CharacterId];double age=_time.GetElapsedTime(held.Started,_time.GetTimestamp()).TotalSeconds;
        return HasMobileTaskFlow(peer)&&_mobileTaskFlowV2Catalog!.EquipmentEnabled&&held.Owner==caller.CharacterId&&held.Generation==caller.Generation&&
            p.CharacterGeneration==held.Generation&&held.IssuedRevision==menu.IssuedRevision&&p.Revision>=held.IssuedRevision&&
            held.MenuToken==menu.Token&&double.IsFinite(age)&&age>=0&&age<StarterMenuLifetimeSeconds&&
            ValidateMobileStarter261Menu(peer,menu)&&held.Fingerprint==MobileTaskInventoryFingerprint(caller);
    }
    private StarterStoryInventoryContext? CurrentMobileTaskInventory(Peer peer,StarterStoryCaller caller)
    {
        if(!_mobileStarter261Menus.TryGetValue(peer.Id,out var menu)||!ValidateMobileStarter261Menu(peer,menu))
        {_mobileTaskInventorySessions.Remove(peer.Id);return null;}
        if(!_mobileTaskInventorySessions.TryGetValue(peer.Id,out var held)||!ValidMobileTaskInventory(peer,caller,held,menu))
        {
            // A new token is minted only at a current menu's exact snapshot.
            // An expired older menu must be reopened rather than re-authorized.
            if(_store.State.AdventurePlayers[caller.CharacterId].Revision!=menu.IssuedRevision)
            {_mobileTaskInventorySessions.Remove(peer.Id);return null;}
            held=new(Convert.ToHexString(RandomNumberGenerator.GetBytes(32)),menu.Token,caller.CharacterId,caller.Generation,
                menu.IssuedRevision,MobileTaskInventoryFingerprint(caller),_time.GetTimestamp(),checked(Now+StarterMenuLifetimeSeconds*1000));
            _mobileTaskInventorySessions[peer.Id]=held;
        }
        return new(held.Token,held.Owner,held.Generation,held.IssuedRevision,held.Expires);
    }
    private string? MobileTaskInventoryCode(Peer peer,StarterStoryCaller caller,string token,long revision)
    {
        if(!_mobileTaskInventorySessions.TryGetValue(peer.Id,out var held)||token!=held.Token||revision!=held.IssuedRevision||
            !_mobileStarter261Menus.TryGetValue(peer.Id,out var menu)||!ValidMobileTaskInventory(peer,caller,held,menu))
            return "task_equipment_inventory_session_stale";
        return null;
    }
}
