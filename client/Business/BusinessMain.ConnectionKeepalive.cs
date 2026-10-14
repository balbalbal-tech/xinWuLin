using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

public partial class BusinessMain
{
    private readonly ConnectionKeepalive _keepalive = new();
    private string _lastConnectionDiagnostic = "";

    private bool ProcessConnectionKeepalive()
    {
        if (!LegacyGameplayEnabled) return false;
        var request = _keepalive.Update(System.Environment.TickCount64, _connectionGeneration, _authenticationGeneration, _connection.Connected);
        if (_keepalive.Failure.Length != 0) { FailConnectionKeepalive(); return false; }
        // Dedicated control channel: never goes through map gameplay admission or
        // the 32-slot business pending dictionary, and can only emit Empty Ping.
        if (request is not null) _ = _connection.SendAsync(Op.Ping, request);
        return true;
    }
    private bool HandleConnectionKeepalive(Packet packet)
    {
        if (!LegacyGameplayEnabled) return false;
        if (!_keepalive.Handle(packet, System.Environment.TickCount64, _connectionGeneration, _authenticationGeneration)) return false;
        if (_keepalive.Failure.Length != 0) FailConnectionKeepalive();
        return true;
    }
    private void FailConnectionKeepalive()
    {
        string reason = _keepalive.Failure;
        RecordConnectionDiagnostic(reason);
        ConnectionLost(reason == "keepalive_session_expired_or_revoked" || reason == "keepalive_authentication_required"
            ? "登录已失效，请重新登录后确认角色状态。" : "连接响应超时或被服务器拒绝（" + reason + "）。请重新登录；保存结果需向服务器确认。");
    }
    private void RecordConnectionDiagnostic(string reason)
    {
        long now = System.Environment.TickCount64;
        static long Age(long now, long then) => then < 0 ? -1 : Math.Max(0, now - then);
        // Bounded metadata only. Never include credentials, ticket, request ID,
        // account/character names, packet payloads, or untrusted error strings.
        _lastConnectionDiagnostic = $"connection_control reason={reason} connection={_connectionGeneration} authentication={_authenticationGeneration}" +
            $" last_send_age_ms={Age(now, _connection.LastSentMs)} last_receive_age_ms={Age(now, _connection.LastReceivedMs)}" +
            $" last_pong_age_ms={Age(now, _keepalive.LastAckMs)} rtt_ms={_keepalive.LastRttMs} ping_attempts={_keepalive.Attempts}" +
            $" receive_queue={_connection.Incoming.Count} receive_queue_peak={_connection.ReceiveQueuePeak}";
        GD.Print(_lastConnectionDiagnostic);
    }
}
