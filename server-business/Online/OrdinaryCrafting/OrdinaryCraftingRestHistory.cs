using System.Globalization;
using System.Text.Json;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.OrdinaryCrafting;

// Actual crafting-history adapter. Original craft source/product/ownership checks
// still run first. This must never be a replacement for full root validation.
internal static class OrdinaryCraftingRestHistory
{
    internal static bool PolicyMatches(OnlineState state,StoredAdventurePlayer p,StoredOrdinaryCrafting c)
    {
        if(p.RestCreation is null)
            return c.Version==Jianxia2.Shared.OrdinaryCraftingDefinitions.Version&&c.PolicyId==OrdinaryCraftingPolicy.Id&&c.RestReceipts is null;
        var receipts=state.AdventureCreations.Values.Where(r=>r.CharacterId==p.CharacterId).ToArray();
        return receipts.Length==1&&OrdinaryRestCreationPolicy.PairValid(p,receipts[0])&&
            OrdinaryRestCreationPolicy.Known(p.RestCreation.Intent)&&c.Version==OrdinaryRestModel.Version&&
            c.PolicyId==OrdinaryRestModel.Policy&&c.RestReceipts is not null;
    }
    internal static RestRecord? Pending(StoredAdventurePlayer p)=>p.OrdinaryCrafting?.RestReceipts?.LastOrDefault() is {Status:"pending"} r?r:null;
    internal static string Position(AdventurePosition p)=>string.Create(CultureInfo.InvariantCulture,$"{p.Map}:{p.XQ16}:{p.YQ16}");
    private static bool PositionValid(string? text)
    {
        if(text is null)return false;
        var parts=text.Split(':');
        return parts.Length==3&&int.TryParse(parts[0],NumberStyles.Integer,CultureInfo.InvariantCulture,out int map)&&
            long.TryParse(parts[1],NumberStyles.Integer,CultureInfo.InvariantCulture,out long x)&&long.TryParse(parts[2],NumberStyles.Integer,CultureInfo.InvariantCulture,out long y)&&
            AdventureInitialPolicy.PositionDomain(new(map,x,y))&&text==Position(new(map,x,y));
    }
    internal static void ValidateResourceHistory(OnlineState state,StoredAdventurePlayer p,long actorRevision)
    {
        var c=p.OrdinaryCrafting!;
        if(!PolicyMatches(state,p,c))throw new InvalidDataException("craft_rest_policy_binding");
        if(p.RestCreation is null)
        {
            if(c.Stamina!=OrdinaryCraftingPolicy.ExpectedStamina(c.Receipts))throw new InvalidDataException("craft_stamina_history");
            return;
        }
        var rests=c.RestReceipts!;
        if(rests.Count>OrdinaryRestModel.MaximumAttempts||rests.Any(r=>r is null||r.Start is null||r.StartHash is null||r.Status is null||r.Reason is null||r.CancelHash is null||
            !PositionValid(r.Position)||!long.TryParse(r.OwnerSession,NumberStyles.None,CultureInfo.InvariantCulture,out long owner)||owner<=0||r.OwnerSession!=owner.ToString(CultureInfo.InvariantCulture)||
            r.Start.ActorRevision>=actorRevision||r.Start.PlayerRevision>=p.Revision||r.Start.PlayerRevision>AdventureInitialPolicy.MaximumRevision-2||
            r.TerminalActorRevision>actorRevision||r.TerminalPlayerRevision>p.Revision||r.StartedUtcMs<p.CreatedUtc.ToUnixTimeMilliseconds()||
            r.Status=="pending"&&(actorRevision==long.MaxValue||p.Revision>=AdventureInitialPolicy.MaximumRevision)))
            throw new InvalidDataException("craft_rest_receipt_domain");
        var crafts=c.Receipts.Select(r=>new CraftStaminaProjection(r.RequestId,r.RecipeId,checked(r.ExpectedActorRevision+1),checked(r.ExpectedPlayerRevision+1),
            r.TerminalActorRevision,r.TerminalPlayerRevision,r.Status,r.CancelRequestId)).ToArray();
        if(!OrdinaryRestLedger.Validate(c.Version,p.CharacterId,p.CharacterGeneration,c.Stamina,crafts,rests))
            throw new InvalidDataException("craft_stamina_rest_history");
    }
    internal static IEnumerable<long> PlayerChanges(StoredAdventurePlayer p)=>(p.OrdinaryCrafting?.RestReceipts??[])
        .SelectMany(r=>r.Status=="pending"?new[]{checked(r.Start.PlayerRevision+1)}:new[]{checked(r.Start.PlayerRevision+1),r.TerminalPlayerRevision});
    internal static IEnumerable<long> ActorChanges(StoredAdventurePlayer p)=>(p.OrdinaryCrafting?.RestReceipts??[])
        .SelectMany(r=>r.Status=="pending"?new[]{checked(r.Start.ActorRevision+1)}:new[]{checked(r.Start.ActorRevision+1),r.TerminalActorRevision});
    internal static IEnumerable<long> Times(StoredAdventurePlayer p)=>(p.OrdinaryCrafting?.RestReceipts??[])
        .SelectMany(r=>new[]{r.StartedUtcMs,r.TerminalUtcMs});
    internal static long ReserveBytes(OnlineState state)
    {
        long bytes=0;
        foreach(var p in state.AdventurePlayers.Values)
        {
            var pending=Pending(p);if(pending is null)continue;
            // A serialized upper bound for the exact mutable terminal fields.
            // Start/owner/epoch/position stay identical. Cancel IDs are bounded32
            // lowercase hex; all numbers below have maximal decimal width.
            var widest=pending with{Status="cancelled",Reason="rest_revision_interrupted",Credit=20,StaminaAtTerminal=100,
                TerminalActorRevision=long.MaxValue,TerminalPlayerRevision=long.MaxValue,TerminalUtcMs=long.MaxValue,TerminalMonotonicMs=long.MaxValue,
                Cancel=new(new string('f',32),new string('f',32),uint.MaxValue,int.MaxValue,long.MaxValue,long.MaxValue),CancelHash=new string('f',64)};
            // Match the persisted record depth: root/AdventurePlayers/player/
            // OrdinaryCrafting/RestReceipts/record. With WriteIndented, a new
            // multiline Cancel also adds this outer indentation on every line.
            int AtPersistedDepth(RestRecord record)=>JsonSerializer.SerializeToUtf8Bytes(new
            {
                AdventurePlayers=new Dictionary<uint,object>
                {
                    [p.CharacterId]=new {OrdinaryCrafting=new {RestReceipts=new[]{record}}}
                }
            },BusinessStore.Json).Length;
            // Both existing positive Int64 revision tokens need at most19 digits,
            // and stamina0..100 at most3: their entire replacement tokens total
            // 2*19+3=41 bytes.64 rounds up that bound; keys/separators already exist.
            bytes=checked(bytes+Math.Max(0,AtPersistedDepth(widest)-AtPersistedDepth(pending))+64);
        }
        return bytes;
    }
}
