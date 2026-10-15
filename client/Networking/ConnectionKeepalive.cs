using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.Client.Networking;

/// <summary>
/// NEW connection-control policy on the existing 1400/1401 JSON protocol. This is
/// neither jian2Code's 3/4 wire/clock sync nor its independent 7/54 movement proof.
/// Main-thread owned. A Pong proves only responsiveness, never gameplay readiness.
/// </summary>
public sealed class ConnectionKeepalive
{
    public const long IntervalMs = 1000, AckTimeoutMs = 5000;
    private long _connection, _authentication, _nextPing, _started;
    private bool _bound;
    public EmptyRequest? Pending { get; private set; }
    public int Attempts { get; private set; }
    public long SentCount { get; private set; }
    public long AckCount { get; private set; }
    public long LastPingMs { get; private set; } = -1;
    public long LastAckMs { get; private set; } = -1;
    public long LastRttMs { get; private set; } = -1;
    public string Failure { get; private set; } = "";

    public void Retire()
    {
        _bound = false; Pending = null; Attempts = 0; Failure = "";
    }
    // One request owner, at most one retry of its identical ID, and a total 10s
    // deadline. Ordinary traffic never acknowledges or postpones this probe.
    public EmptyRequest? Update(long now, long connection, long authentication, bool connected)
    {
        if (!connected) { Retire(); return null; }
        if (!_bound || _connection != connection || _authentication != authentication)
        {
            Retire(); _bound = true; _connection = connection; _authentication = authentication;
            _nextPing = now + IntervalMs; LastPingMs = LastAckMs = LastRttMs = -1;
            SentCount = AckCount = 0;
        }
        if (Failure.Length != 0) return null;
        if (Pending is not null)
        {
            if (now - _started >= 2 * AckTimeoutMs) { Failure = "keepalive_ack_timeout"; return null; }
            if (Attempts == 1 && now - _started >= AckTimeoutMs)
            { Attempts = 2; LastPingMs = now; SentCount++; return Pending; }
            return null;
        }
        if (now < _nextPing) return null;
        Pending = new EmptyRequest { RequestId = Guid.NewGuid().ToString("N") };
        _started = LastPingMs = now; Attempts = 1; SentCount++;
        return Pending;
    }
    // This only admits an already-arrived FIFO prefix for normal dispatch.
    // It does NOT acknowledge, retry, reset or extend the current request.
    internal bool CanDrainTimelyPrefix(long? receivedAt, long connection, long authentication)
        => receivedAt is long at && _bound && Failure.Length == 0 && Pending is not null &&
           _connection == connection && _authentication == authentication &&
           at >= _started && at - _started < 2 * AckTimeoutMs;

    // Consume all 1401, and only an exactly correlated 1009 failure. An old or
    // malformed response cannot retire the new owner or a business pending slot.
    public bool Handle(Packet packet, long now, long connection, long authentication)
    {
        if (packet.Opcode is not (Op.Pong or Op.Result)) return false;
        if (!TryDecodeResult(packet, out var result)) return packet.Opcode == Op.Pong;
        return HandleDecoded(packet.Opcode, result, now, connection, authentication);
    }
    // Caller owns JSON decoding and strict wire-envelope validation. The mobile
    // facade uses this seam so Ping has one parser and one correlation owner.
    // The legacy Packet wrapper above retains its exact envelope/consume rules.
    public bool HandleDecoded(ushort opcode, ActionResult result, long now, long connection, long authentication)
    {
        if (opcode is not (Op.Pong or Op.Result)) return false;
        if (result.Version != 1 || result.RequestOpcode != Op.Ping || result.RequestId is not { Length: 32 } ||
            result.Error is null || result.Error.Length > 128 || result.Message is null || result.Message.Length > 512)
            return opcode == Op.Pong;
        bool current = _bound && _connection == connection && _authentication == authentication &&
            Pending is { } pending && result.RequestId == pending.RequestId && result.RequestOpcode == Op.Ping;
        if (!current) return opcode == Op.Pong;
        if (opcode == Op.Result && result.Success) return false;
        if (Failure.Length != 0 || now < _started) return true;
        // Caller may dispatch a queued reply later than its actual receive time.
        // A genuinely late reply still cannot revive this deadline.
        if (now - _started >= 2 * AckTimeoutMs) { Failure = "keepalive_ack_timeout"; return true; }
        if (!result.Success)
        {
            Failure = result.Error switch
            {
                "session_expired_or_revoked" => "keepalive_session_expired_or_revoked",
                "authentication_required" => "keepalive_authentication_required",
                "business_cold_reload_required" or "cold_reload_required" => "keepalive_server_recovery_required",
                _ => "keepalive_rejected"
            };
            return true;
        }
        if (result.Error.Length != 0) return true;
        if (Attempts == 1) LastRttMs = Math.Max(0, now - _started); // No ambiguous RTT sample after a retry.
        LastAckMs = now; AckCount++; Pending = null; Attempts = 0;
        _nextPing = Math.Max(now, _started + IntervalMs);
        return true;
    }
    // Decode once, including duplicate/unknown-property rejection. All ActionResult
    // control messages share this envelope; the Ping-specific checks stay in the
    // typed handler, preserving legacy acceptance without a second parse.
    public static bool TryDecodeResult(Packet packet, out ActionResult result)
    {
        result = null!;
        if (packet.Payload.Length > 2048) return false;
        try
        {
            using var json = JsonDocument.Parse(packet.Payload, new JsonDocumentOptions { MaxDepth = 2 });
            var root = json.RootElement;
            if (root.ValueKind != JsonValueKind.Object) return false;
            var keys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var field in root.EnumerateObject())
                if (field.Name is not ("version" or "requestId" or "requestOpcode" or "success" or "error" or "message") || !keys.Add(field.Name)) return false;
            if (keys.Count != 6 || !root.GetProperty("version").TryGetInt32(out int version) || version != 1 ||
                !root.GetProperty("requestOpcode").TryGetUInt16(out ushort opcode) ||
                root.GetProperty("requestId").ValueKind != JsonValueKind.String || root.GetProperty("error").ValueKind != JsonValueKind.String ||
                root.GetProperty("message").ValueKind != JsonValueKind.String || root.GetProperty("success").ValueKind is not (JsonValueKind.True or JsonValueKind.False)) return false;
            string id = root.GetProperty("requestId").GetString()!, error = root.GetProperty("error").GetString()!, message = root.GetProperty("message").GetString()!;
            if (id.Length > 64 || error.Length > 128 || message.Length > 512) return false;
            result = new() { RequestId = id, RequestOpcode = opcode, Success = root.GetProperty("success").GetBoolean(), Error = error, Message = message };
            return true;
        }
        catch (Exception error) when (error is JsonException or InvalidOperationException or FormatException) { return false; }
    }
}
