using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;
internal static class OrdinaryCraftingEnvelope
{
    internal static bool TryReply(Packet packet, out OrdinaryCraftingReply reply)
    {
        reply = null!;
        try
        {
            if (packet.Opcode is not (OrdinaryCraftingOp.Reply or OrdinaryCraftingOp.Changed)) return false;
            using var doc = JsonDocument.Parse(packet.Payload);
            if (!AdventureEnvelope.Object(doc.RootElement,"version","requestId","requestOpcode","accepted","saved","wasReplay","code","state")) return false;
            var p = packet.Json<OrdinaryCraftingReply>();
            if (p.Version != 1 || p.RequestId is null || p.RequestId.Length > 128 || p.Code is null || p.Code.Length > 256 ||
                p.RequestOpcode is not (OrdinaryCraftingOp.StateRequest or OrdinaryCraftingOp.Start or OrdinaryCraftingOp.Cancel or OrdinaryCraftingOp.Changed or OrdinaryRestOp.Start or OrdinaryRestOp.Cancel) || p.Accepted && p.State is null) return false;
            if (packet.Opcode == OrdinaryCraftingOp.Changed ? p.RequestOpcode != OrdinaryCraftingOp.Changed || p.RequestId.Length != 0 || p.WasReplay || p.State is null : p.RequestOpcode == OrdinaryCraftingOp.Changed || p.RequestId.Length == 0) return false;
            if (p.State is {} s && !Valid(s)) return false;
            reply = p; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException or KeyNotFoundException) { return false; }
    }
    internal static bool Valid(OrdinaryCraftingState s) => s.CharacterId > 0 && s.Generation > 0 && s.ActorRevision >= 0 && s.PlayerRevision > 0 &&
        s.PolicyId is {Length: >0 and <=128} && s.PolicyVersion > 0 && s.Code is {Length: <=256} && s.Stamina >= 0 && s.MaximumStamina >= s.Stamina &&
        s.ReservedStamina >= 0 && s.ReservedStamina <= s.MaximumStamina && s.AvailableStamina == s.Stamina &&
        (s.BagFreeCells is null or >=0 and <=64) &&
        OrdinaryCraftingDefinitions.KnownPolicy(s) &&
        s.Recipe == OrdinaryCraftingDefinitions.Recipe(1) && OrdinaryCraftingDefinitions.KnownOffers(s) &&
        s.CanStart == s.Offers![0].CanStart && s.Code == s.Offers[0].Code &&
        s.ReservedStamina == (s.Pending is null ? 0 : OrdinaryCraftingDefinitions.KnownId(s.Pending.RecipeId) ? OrdinaryCraftingDefinitions.Recipe(s.Pending.RecipeId).StaminaCost : -1) &&
        (!s.CanStart || s.Pending is null && s.AvailableStamina >= s.Recipe.StaminaCost && (!s.Adopted || s.Recipe.KnownLevel >= s.Recipe.RequiredLevel)) &&
        (s.Pending is null || s.Pending.CraftRequestId is {Length:>0 and <=128} && s.Pending.StartedUnixMs > 0 && s.Pending.DueUnixMs > s.Pending.StartedUnixMs && !s.CanStart) &&
        (s.LastReceipt is null || OrdinaryCraftingDefinitions.KnownId(s.LastReceipt.RecipeId) && s.LastReceipt.CraftRequestId is {Length:>0 and <=128} && s.LastReceipt.Status is {Length:>0 and <=64} && s.LastReceipt.Code is {Length:<=256} && s.LastReceipt.ItemInstanceId >= 0);
}
