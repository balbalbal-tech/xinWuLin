using System.Diagnostics.CodeAnalysis;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.CombatTest;
using Jianxia2.BusinessHost.CombatTestItems;
using Jianxia2.BusinessHost.FactionTravel;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.CombatTestPassive;

// Concrete Host provider. The original combat replay (including RNG and final HP)
// must finish before a source projection can be read. The passive journal and
// supplied authority window are never the source of expected facts here.
internal sealed class Passive1228HostIndependentSource(
    BusinessStore store,OnlineState snapshot,CombatTestCombatService combat,AdventureMapCatalog maps)
    :IPassive1228IndependentSource
{
    public Passive1228IndependentSourceResult ReadWindow(Passive1228SourceWindowKey key,Passive1228SourceView view)
    {
        Need(Enum.IsDefined(view),"view");
        if(view==Passive1228SourceView.Committed)
            Need(ReferenceEquals(snapshot,store.State)&&!store.WholeTransitionUnpublished,"committed_snapshot_required");
        Need(snapshot.Passive1228World is not null&&snapshot.Passive1228World.Owners.TryGetValue(key.Owner.CharacterId,out _),"owner_missing");
        var owner=snapshot.Passive1228World.Owners[key.Owner.CharacterId];
        Need(owner.Generation==key.Owner.Generation,"owner_generation");
        var cursor=combat.Validate(snapshot,key.Owner.CharacterId)??throw new InvalidDataException("passive1228_host_source_missing_cursor");
        var projection=cursor.ReadVerifiedProjection();
        Need(Passive1228AuthorityWindow.Key(projection.Window)==key,"source_window_key");
        ValidateCanonicalSnapshot(snapshot,key.Owner.CharacterId,projection.Window.Final.HostContext,maps);
        foreach(var row in owner.Source.Records)
        {
            if(row.Kind!=Passive1228HostSourceKind.NpcSelection)continue;
            var n=row.Npc!;var p=n.ActualPosition;
            Need(row.Before.Context.Map==100&&p.X==row.Before.Movement.X&&p.Y==0&&p.Z==row.Before.Movement.Z&&
                n.ActualMovementSession==row.Before.Movement.Session&&!row.Before.Movement.Moving&&
                AdventureNavigation.Distance(p,new(76,0,79))<=AdventureNavigation.InteractionRadius&&
                AdventureNavigation.TryQuantize(p.X,p.Z,out var from)&&
                AdventureNavigation.TryQuantize(76,79,out var to)&&maps.ContainsSegment(from,to),"npc_original_contact_geometry");
        }
        return new(view,projection.Window,Passive1228HostSourceLedger.Digest(owner.Source));
    }
    internal static void ValidateCanonicalSnapshot(OnlineState snapshot,uint id,Passive1228HostCanonical observed,AdventureMapCatalog maps)
    {
        var p=snapshot.AdventurePlayers[id];var a=snapshot.Gameplay.Actors[id];var t=snapshot.CombatTestWorld!.Players[id];
        var c=observed.Context;var point=AdventureMapCatalog.Project(p.Position);
        Need(c.Owner==new PassiveOwner(id,p.CharacterGeneration)&&a.Generation==p.CharacterGeneration&&
            c.Map==p.Position.Map&&c.MapEpoch==MapEpoch(snapshot,id)&&c.Level==a.Level&&c.Sect==p.Sect&&c.Route==p.Route&&
            c.Learned1228==t.Learned.GetValueOrDefault(1228)&&c.PrerequisiteKnown==(t.Learned.GetValueOrDefault(1223)>=1||t.Learned.GetValueOrDefault(1224)>=1)&&
            c.WeaponType==CombatTestItemPolicy.EquippedStats(p).WeaponType&&c.Hp==p.Hp&&c.MaxHp==p.MaxHp&&
            c.ActorRevision==a.Revision&&c.PlayerRevision==p.Revision&&c.CombatReceiptCount==t.Receipts.Count&&
            observed.Movement.X==point.X&&observed.Movement.Z==point.Z&&maps.BindingMatches(p)&&maps.Contains(p.Position),
            "final_original_canonical_snapshot");
    }
    internal static string MapEpoch(OnlineState snapshot,uint id)=>snapshot.CombatTestWorld!.Players[id].Combat is{} c?
        AdventureInitialPolicy.Digest("combat-test-map-epoch:"+c.Epoch):"initial";
    private static void Need([DoesNotReturnIf(false)]bool valid,string code)
    {if(!valid)throw new InvalidDataException("passive1228_host_source_"+code);}
}
