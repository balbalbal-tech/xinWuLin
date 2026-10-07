using System.Text;
using System.Text.Json.Nodes;
using Jianxia2.Client.Business;
using Jianxia2.Shared;

var cases = new List<string>();
void Check(bool value, string name) { if (!value) throw new InvalidOperationException(name); cases.Add(name); }
var state = new AdventureMovementState
{
    CharacterId = 1, CharacterGeneration = 1, PositionRevision = 1, Session = new string('a', 32),
    PolicyId = AdventureEnvelope.MovementPolicy, PolicyVersion = 1, NavigationSha256 = AdventureEnvelope.NavigationHash,
    GsMap = 100, ClientMap = 10025, XQ16 = 1450 * 65536L, YQ16 = 2805 * 65536L,
    Position = new(75.316f, 0, 78.8006f), Destination = new(75.316f, 0, 78.8006f), Saved = true, Speed = 4
};
var reply = new AdventureMovementReply { RequestId = new string('b', 32), RequestOpcode = AdventureMovementOp.StateRequest, Accepted = true, State = state };
bool Decode(string json) => AdventureEnvelope.TryMovement(new(AdventureMovementOp.Reply, Encoding.UTF8.GetBytes(json)), out _);
string Json(AdventureMovementReply r) => Encoding.UTF8.GetString(WireJson.Encode(r));
Check(Decode(Json(reply)), "complete_server_state");
var original = JsonNode.Parse(Json(reply))!.AsObject();
foreach (string key in original.Select(p => p.Key).ToArray())
{
    var node = original.DeepClone().AsObject(); node.Remove(key);
    Check(!Decode(node.ToJsonString()), "missing_envelope_" + key);
}
foreach (string key in original["state"]!.AsObject().Select(p => p.Key).ToArray())
{
    var node = original.DeepClone(); node["state"]!.AsObject().Remove(key);
    Check(!Decode(node.ToJsonString()), "missing_state_" + key);
}
foreach (string vector in new[] { "position", "destination" }) foreach (string axis in new[] { "x", "y", "z" })
{
    var node = original.DeepClone(); node["state"]![vector]!.AsObject().Remove(axis);
    Check(!Decode(node.ToJsonString()), "missing_" + vector + "_" + axis);
}
Check(!Decode(Json(reply).Replace("\"version\":1", "\"version\":1,\"version\":1")), "duplicate_envelope_refused");
Check(!Decode(Json(reply).Replace("\"speed\":4", "\"speed\":4,\"speed\":4")), "duplicate_nested_refused");
Check(!Decode(Json(reply).Replace("\"version\":1", "\"version\":1,\"unknown\":1")), "unknown_envelope_refused");
Check(!Decode(Json(reply with { State = state with { Position = new(999, 0, 999) } })), "fixed_point_projection_mismatch");
Check(!Decode(Json(reply with { State = state with { PolicyId = "original-gs" } })), "unknown_projection_policy");
Check(!Decode(Json(reply with { State = state with { NavigationSha256 = new string('c', 64) } })), "wrong_navigation_hash");
Check(!Decode(Json(reply with { State = state with { GsMap = 200 } })), "wrong_logical_map");
Check(!Decode(Json(reply with { State = state with { ClientMap = 10001 } })), "wrong_asset_map");
Check(!Decode(Json(reply with { State = state with { Moving = true, Saved = false } })), "unsaved_moving_rejected");
Check(!Decode(Json(reply with { State = state with { Speed = 999 } })), "unknown_speed_policy");
Check(Decode(Json(reply with { State = null, Accepted = false, Code = "adventure_character_required" })), "explicit_unavailable_state");
Console.WriteLine(System.Text.Json.JsonSerializer.Serialize(new { count = cases.Count, passed = cases }));
