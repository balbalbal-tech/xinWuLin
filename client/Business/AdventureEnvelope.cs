using System.Text.Json.Nodes;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

internal static class AdventureEnvelope
{
    // Reject missing, unknown and duplicated fields before defaults could convert
    // a malformed response into a valid position or unlock an in-flight command.
    internal static bool Object(JsonElement value, params string[] names)
    {
        if (value.ValueKind != JsonValueKind.Object) return false;
        var expected = names.ToHashSet(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject()) if (!expected.Remove(property.Name)) return false;
        return expected.Count == 0;
    }
    private static bool Vector(JsonElement value) => Object(value, "x", "y", "z") &&
        value.EnumerateObject().All(p => p.Value.TryGetSingle(out float number) && float.IsFinite(number));
    internal static bool TryMovement(Packet packet, out AdventureMovementReply reply)
    {
        reply = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload);
            var root = doc.RootElement;
            if (!Object(root, "version", "requestId", "requestOpcode", "accepted", "code", "state")) return false;
            var state = root.GetProperty("state");
            if (state.ValueKind != JsonValueKind.Null && (!Object(state,
                "characterId", "characterGeneration", "positionRevision", "session", "lastSequence", "policyId", "policyVersion", "navigationSha256",
                "gsMap", "clientMap", "xQ16", "yQ16", "position", "destination", "moving", "saved", "speed", "code") ||
                !Vector(state.GetProperty("position")) || !Vector(state.GetProperty("destination")))) return false;
            var parsed = packet.Json<AdventureMovementReply>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.Code is null || parsed.RequestOpcode is not
                (AdventureMovementOp.StateRequest or AdventureMovementOp.Move or AdventureMovementOp.Stop or AdventureMovementOp.Changed)) return false;
            if (parsed.State is { } s && !StateValid(s)) return false;
            reply = parsed; return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException or OverflowException) { return false; }
    }
    internal static bool TryCatalog(Packet packet, out AdventureCreationCatalog catalog)
    {
        catalog = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload); var root = doc.RootElement;
            if (!OptionalCreationOffers(root, "version", "requestId", "enabled", "canCreate", "code", "policyId", "policyVersion", "policySha256", "maximumCharacters", "ownedCharacters", "choices")) return false;
            var choices = root.GetProperty("choices");
            if (choices.ValueKind != JsonValueKind.Array || choices.EnumerateArray().Any(c => !Object(c, "appearanceId", "gender", "name") && !Object(c, "appearanceId", "gender", "name", "policyId", "policyVersion", "policySha256"))) return false;
            var parsed = packet.Json<AdventureCreationCatalog>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.Code is null || parsed.Choices is null ||
                parsed.MaximumCharacters != 4 || parsed.OwnedCharacters is < 0 or > 4 || parsed.CanCreate && (!parsed.Enabled || parsed.OwnedCharacters >= parsed.MaximumCharacters)) return false;
            if (parsed.Enabled)
            {
                if (parsed.PolicyId != CreationPolicy || parsed.PolicyVersion != 1 || !Hash(parsed.PolicySha256) ||
                    parsed.Choices.Count is < 1 or > 2 || parsed.Choices[0] is not { AppearanceId: 1011, Gender: "male" } || parsed.Choices.Any(c => !ChoiceValid(c)) || parsed.Choices.Select(c => c.AppearanceId).Distinct().Count() != parsed.Choices.Count) return false;
            }
            else if (parsed.CanCreate || parsed.PolicyId != "" || parsed.PolicyVersion != 0 || parsed.PolicySha256 != "" || parsed.Choices.Count != 0) return false;
            catalog = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException) { return false; }
    }
    internal static bool TryCreate(Packet packet, out AdventureCreateResult result)
    {
        result = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload); var root = doc.RootElement;
            if (!OptionalRestObject(root,"createdRestIdentity", "version", "requestId", "requestOpcode", "accepted", "saved", "code", "characterId", "wasReplay", "characters")) return false;
            if (root.GetProperty("characters").ValueKind != JsonValueKind.Array) return false;
            foreach (var c in root.GetProperty("characters").EnumerateArray())
                if (!Object(c, "id", "name", "level", "appearanceId", "mapId", "archetype", "gender", "archived")) return false;
            var parsed = packet.Json<AdventureCreateResult>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.Code is null || parsed.RequestOpcode is not (AdventureOp.Create or OrdinaryRestOp.CreateCharacter) || parsed.Characters is null ||
                parsed.Characters.Count > 4 || parsed.Characters.Any(c => c is null || c.Id == 0 || c.Name is null || c.Gender is null || c.Archetype is null || c.Level <= 0 || c.Archived) ||
                parsed.Characters.Select(c => c.Id).Distinct().Count() != parsed.Characters.Count) return false;
            if(parsed.RequestOpcode==AdventureOp.Create&&parsed.CreatedRestIdentity is not null)return false;
            result = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException) { return false; }
    }
    private static bool OptionalCreationOffers(JsonElement root,params string[] required)
    {
        if(root.ValueKind!=JsonValueKind.Object)return false;
        var names=required.ToHashSet(StringComparer.Ordinal);
        if(root.TryGetProperty("restOffer",out var rest))names.Add("restOffer");
        if(root.TryGetProperty("quest293Offer",out var quest))names.Add("quest293Offer");
        if(root.TryGetProperty("headgearFocusOffer",out var headgear))names.Add("headgearFocusOffer");
        if(!Object(root,names.ToArray()))return false;
        if(headgear.ValueKind!=JsonValueKind.Undefined && (!Object(headgear,"policy","version","definitionSha256") ||
            !OrdinaryHeadgearFocusDefinitions.Known(headgear.Deserialize<OrdinaryHeadgearFocusIdentity>(new JsonSerializerOptions{PropertyNameCaseInsensitive=false,PropertyNamingPolicy=JsonNamingPolicy.CamelCase}))))return false;
        if(rest.ValueKind!=JsonValueKind.Undefined && (!Object(rest,"id","version","sha256") ||
            !OrdinaryRestDefinitions.Known(rest.Deserialize<OrdinaryRestIdentity>(new JsonSerializerOptions{PropertyNameCaseInsensitive=false,PropertyNamingPolicy=JsonNamingPolicy.CamelCase}))))return false;
        if(quest.ValueKind!=JsonValueKind.Undefined && (!Object(quest,"policy","version","sourceSha256") ||
            quest.GetProperty("policy").GetString()!="NEW-ordinary-quest293-fresh-v1" ||quest.GetProperty("version").GetInt32()!=1||
            quest.GetProperty("sourceSha256").GetString()!="aa351240ca6bd6f9cc00736fd1c07a4e6e93533869933512bb44046a5d794ea0"))return false;
        return true;
    }
    private static bool OptionalRestObject(JsonElement root,string optional,params string[] required)
    {
        if(!Object(root,required)&&!Object(root,required.Append(optional).ToArray()))return false;
        if(!root.TryGetProperty(optional,out var value))return true;
        // Optional means absent, not arbitrary/null nested data.
        if(!Object(value,"id","version","sha256"))return false;
        try{return OrdinaryRestDefinitions.Known(value.Deserialize<OrdinaryRestIdentity>(new JsonSerializerOptions{PropertyNameCaseInsensitive=false,PropertyNamingPolicy=JsonNamingPolicy.CamelCase}));}
        catch(JsonException){return false;}
    }
    private static bool PlayerShape(JsonElement value) => Object(value, "characterId", "characterGeneration", "revision", "appearanceId", "gender", "sect", "route", "hp", "maxHp", "experience", "policyId", "policyVersion", "policySha256");
    private static bool Hash(string? hash) => hash is { Length: 64 } && hash.All(c => char.IsAsciiHexDigit(c) && !char.IsAsciiLetterUpper(c));
    internal const string CreationPolicy = "new-quanzhou-player-onboarding-v1";
    internal const string FemaleCreationPolicy = "new-quanzhou-female-onboarding-v2";
    internal static bool AppearanceValid(uint appearance, string gender) => (appearance, gender) is (1011, "male") or (10212, "female");
    internal static bool ChoiceValid(AdventureCreationChoice? choice) => choice is not null && choice.Name is { Length: > 0 and <= 128 } &&
        ((choice.AppearanceId,choice.Gender) == (1011u,"male") && choice.PolicyId == "" && choice.PolicyVersion == 0 && choice.PolicySha256 == "" ||
         (choice.AppearanceId,choice.Gender) == (10212u,"female") && choice.PolicyId == FemaleCreationPolicy && choice.PolicyVersion == 2 && Hash(choice.PolicySha256));
    internal static (string Id, int Version) ChoicePolicy(AdventureCreationCatalog catalog, AdventureCreationChoice choice) =>
        choice.PolicyId.Length == 0 ? (catalog.PolicyId,catalog.PolicyVersion) : (choice.PolicyId,choice.PolicyVersion);
    private static bool PlayerPolicyValid(AdventurePlayerSummary player) =>
        (player.AppearanceId,player.Gender,player.PolicyId,player.PolicyVersion) is (1011,"male",CreationPolicy,1) or (10212,"female",FemaleCreationPolicy,2);
    internal static bool SamePlayerIdentity(AdventurePlayerSummary current, AdventurePlayerSummary? owner) => owner is not null &&
        current.CharacterId == owner.CharacterId && current.CharacterGeneration == owner.CharacterGeneration &&
        current.AppearanceId == owner.AppearanceId && current.Gender == owner.Gender && current.PolicyId == owner.PolicyId &&
        current.PolicyVersion == owner.PolicyVersion && current.PolicySha256 == owner.PolicySha256;
    internal static bool PlayerValid(AdventurePlayerSummary? player) => player is not null && player.CharacterId != 0 && player.CharacterGeneration > 0 &&
        player.Revision is >= 1 and <= 1_000_000_000 && AppearanceValid(player.AppearanceId,player.Gender) && player.Sect >= 0 && player.Route >= 0 &&
        player.Hp >= 0 && player.MaxHp > 0 && player.Hp <= player.MaxHp && player.Experience >= 0 && PlayerPolicyValid(player) && Hash(player.PolicySha256);
    internal static bool TryWorld(Packet packet, out AdventureWorldState world)
    {
        world = null!;
        try
        {
            using var doc = JsonDocument.Parse(packet.Payload); var root = doc.RootElement;
            if (!CombatTestWorldContract.TryWorldShape(root, out bool combatTest) || !PlayerShape(root.GetProperty("self"))) return false;
            if (root.GetProperty("players").ValueKind != JsonValueKind.Array || root.GetProperty("npcs").ValueKind != JsonValueKind.Array) return false;
            foreach (var p in root.GetProperty("players").EnumerateArray())
                if (!Object(p, "characterId", "characterGeneration", "name", "appearanceId", "gender", "level", "hp", "maxHp", "positionRevision", "position", "destination", "moving") || !Vector(p.GetProperty("position")) || !Vector(p.GetProperty("destination"))) return false;
            foreach (var n in root.GetProperty("npcs").EnumerateArray())
                if (!Object(n, "key", "name", "modelResource", "position", "headingDegrees", "canContact", "interactionImplemented") || !Vector(n.GetProperty("position"))) return false;
            // Reuse the complete mandatory movement shape without accepting its
            // ownership here; the live controller checks current session next.
            var movementEnvelope = new JsonObject { ["version"] = 1, ["requestId"] = "", ["requestOpcode"] = AdventureMovementOp.StateRequest, ["accepted"] = true, ["code"] = "", ["state"] = System.Text.Json.Nodes.JsonNode.Parse(root.GetProperty("movement").GetRawText()) };
            if (!TryMovement(new(AdventureMovementOp.Reply, System.Text.Encoding.UTF8.GetBytes(movementEnvelope.ToJsonString())), out var movement) || movement.State is null) return false;
            var parsed = packet.Json<AdventureWorldState>();
            if (parsed.Version != 1 || parsed.RequestId is null || parsed.CharacterId == 0 || parsed.CharacterGeneration <= 0 || parsed.Sequence < 1 ||
                !AdventureMapProfiles.Matches(parsed.GsMap, parsed.ClientMap, parsed.PolicyId, parsed.PolicyVersion, parsed.NavigationSha256) ||
                !AdventureMapProfiles.Matches(parsed, movement.State) || parsed.CharacterId != movement.State.CharacterId || parsed.CharacterGeneration != movement.State.CharacterGeneration ||
                parsed.MapName != AdventureMapProfiles.Find(parsed.GsMap, parsed.ClientMap)?.Name || !PlayerValid(parsed.Self) || parsed.Self.CharacterId != parsed.CharacterId || parsed.Self.CharacterGeneration != parsed.CharacterGeneration ||
                parsed.Players is null || parsed.Npcs is null || parsed.Players.Count > 16 || !NpcsWithinMapBudget(parsed.GsMap, parsed.Npcs, combatTest) ||
                parsed.Players.Any(p => p is null || p.CharacterId == 0 || p.CharacterGeneration <= 0 || p.Name is null || !AppearanceValid(p.AppearanceId,p.Gender) || p.Level < 1 || p.MaxHp <= 0 || p.Hp < 0 || p.Hp > p.MaxHp || p.PositionRevision < 1 || !p.Position.IsFinite || !p.Destination.IsFinite) ||
                parsed.Players.Select(p => p.CharacterId).Distinct().Count() != parsed.Players.Count ||
                parsed.Npcs.Any(n => n is null || n.Key == (parsed.Self.Gender == "female" ? "mens-clothing" : "womens-clothing") || string.IsNullOrEmpty(n.Key) || n.Name is null || !AdventureNpcAssets.NpcValid(n, parsed.GsMap, combatTest)) || parsed.Npcs.Select(n => n.Key).Distinct().Count() != parsed.Npcs.Count) return false;
            world = parsed; return true;
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException) { return false; }
    }
    internal const string MovementPolicy = "new-quanzhou-gs100-unity10025-v1";
    internal const string NavigationHash = "ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293";
    internal static bool StateValid(AdventureMovementState state)
    {
        if (state.CharacterId == 0 || state.CharacterGeneration <= 0 || state.PositionRevision < 1 || state.PositionRevision > 1_000_000_000 ||
            state.Session is not { Length: 32 } || !state.Session.All(char.IsAsciiHexDigit) || state.LastSequence < 0 || state.LastSequence == long.MaxValue ||
            !AdventureMapProfiles.Matches(state.GsMap, state.ClientMap, state.PolicyId, state.PolicyVersion, state.NavigationSha256) || state.Code is null || !state.Position.IsFinite || !state.Destination.IsFinite ||
            state.XQ16 is < 65536 or > 6553600000 || state.YQ16 is < 65536 or > 6553600000 ||
            state.Speed != 4 || state.Moving && !state.Saved) return false;
        return AdventureMapProfiles.ProjectedPosition(state);
    }
    private static bool NpcsWithinMapBudget(int gsMap, IReadOnlyList<AdventureVisibleNpc> npcs, bool combatTest)
    {
        if (gsMap == 105) return combatTest && npcs.Count == 0;
        if (gsMap == 204) return npcs.Count <= 3;
        if (gsMap != 100) return false;
        int tests = npcs.Count(n => n is not null && n.Key == CombatTestContract.NpcKey);
        if (tests > 1 || tests != 0 && !combatTest) return false;
        int ordinary = npcs.Count(n => n is not null && n.Key != FactionTravelAssets.GuideKey && n.Key != CombatTestContract.NpcKey);
        return npcs.Count <= OrdinaryStorageNpcIdentity.MaximumVisibleNpcs + 1 + tests && ordinary <= OrdinaryStorageNpcIdentity.MaximumVisibleNpcs &&
            (ordinary < 16 || npcs.Any(n => n is not null && OrdinaryStorageNpcIdentity.IsNorthDisplay(n))) &&
            (ordinary < OrdinaryStorageNpcIdentity.MaximumVisibleNpcs || npcs.Any(n => n is not null && OrdinaryStorageNpcIdentity.IsEastDisplay(n)));
    }
}
