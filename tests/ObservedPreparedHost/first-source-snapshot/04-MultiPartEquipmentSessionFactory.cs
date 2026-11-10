using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;

// Trusted composition identity, not a login capability or a replacement WorldSave marker.
public static class MultiPartEquipmentSessionFactory
{
    public static string IdentitySha256 {get;}=Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(new{
        Version=1,Schema=15,Profile=FreshCombatQuestStore.MultiPartEquipmentProfile,
        Protocol=NewMultiPartEquipmentProtocol.Mode,ProtocolVersion=NewMultiPartEquipmentProtocol.Version,
        ClaimPolicy=FreshCombatQuestStore.MultiPartClaimPolicySha256,MovePolicy=FreshCombatQuestStore.MultiPartMovePolicySha256,
        Entry="actual-committed-map-owner",Pose="exact-trusted-live-and-stored-position",Lifetime="one-map-entry"}))).ToLowerInvariant();

    // No BindAuthenticatedOwner, root creation or migration here. The caller must
    // already possess the genuine authenticated lease and committed map journal.
    public static MultiPartEquipmentService Create(object hostGate,FreshCombatQuestStore store,AggregateLease lease,MapJournal journal,
        Func<TrustedCombatContext> liveContext,Func<bool> connectionActive,string expectedIdentity,Func<long>? milliseconds=null)
    {
        ArgumentNullException.ThrowIfNull(hostGate);ArgumentNullException.ThrowIfNull(store);ArgumentNullException.ThrowIfNull(lease);
        ArgumentNullException.ThrowIfNull(journal);ArgumentNullException.ThrowIfNull(liveContext);ArgumentNullException.ThrowIfNull(connectionActive);
        lock(hostGate)
        {
            if(expectedIdentity!=IdentitySha256||store.StorageSchemaVersion!=15||store.StorageProfileId!=FreshCombatQuestStore.MultiPartEquipmentProfile||!store.IsMultiPartEquipmentProfile)throw new InvalidOperationException("multipart_session_identity");
            var initial=store.Read();string character=initial.CharacterId;long generation=initial.ConnectionGeneration,epoch=initial.Position.MapEpoch;uint map=checked((uint)initial.Position.MapId);
            bool Current()
            {
                if(!connectionActive()||!store.IsCurrentMapOwner(lease,journal,character,generation,map,epoch))return false;
                var root=store.Read();var live=liveContext();
                return live is not null&&live.CharacterId==character&&live.ConnectionGeneration==generation&&live.Alive&&root.PlayerLife?.Hp is >0&&
                    live.Position==root.Position&&root.Position.MapId==map&&root.Position.MapEpoch==epoch;
            }
            if(!Current())throw new InvalidOperationException("multipart_session_requires_committed_live_map_owner");
            return new MultiPartEquipmentService(hostGate,store,lease,Current,milliseconds);
        }
    }
}
