namespace Jianxia2.Client.Networking.MobileBootstrap;

/// <summary>NEW in-memory ticket adaptation. Original ReconnectManager supplies
/// the 500ms initial delay and reauthenticate/reselect order; 5s auth budget is NEW.</summary>
internal sealed class NewMobileReconnectState
{
    internal enum Stage { Idle, Waiting, Authenticating, Selecting, Failed }
    private string ticket = "", account = "";
    private long due, deadline;
    internal Stage Current { get; private set; }
    internal uint CharacterId { get; private set; }
    internal bool Active => Current is Stage.Waiting or Stage.Authenticating or Stage.Selecting;
    internal bool CanRetry => Current == Stage.Failed && ticket.Length != 0;
    internal string TicketForAuthentication => Current == Stage.Authenticating ? ticket : throw new InvalidOperationException("mobile_resume_not_authenticating");
    internal void RememberLogin(string username, string token)
    {
        Clear();
        if (username.Length is > 0 and <= 64 && token.Length is >= 20 and <= 128) { account = username; ticket = token; }
    }
    internal void RememberCharacter(uint id) { if (Current == Stage.Idle) CharacterId = id; }
    internal void ForgetCharacter() => CharacterId = 0;
    internal bool Begin(long now, string reason)
    {
        if (Current != Stage.Idle || ticket.Length == 0 || !Recoverable(reason)) return false;
        Current = Stage.Waiting; due = checked(now + 500); return true;
    }
    internal bool Retry(long now)
    {
        if (!CanRetry) return false;
        Current = Stage.Waiting; due = now; return true;
    }
    internal bool StartDue(long now)
    {
        if (Current != Stage.Waiting || now < due) return false;
        Current = Stage.Authenticating; deadline = checked(now + 5000); return true;
    }
    internal bool Expired(long now) => Current == Stage.Authenticating && now >= deadline;
    internal bool AcceptAuthentication(string username, string token, bool ownsPreviousCharacter)
    {
        if (Current != Stage.Authenticating || !string.Equals(account, username, StringComparison.Ordinal) ||
            token.Length is < 20 or > 128 || CharacterId != 0 && !ownsPreviousCharacter) { Clear(); return false; }
        ticket = token; Current = CharacterId == 0 ? Stage.Idle : Stage.Selecting; return true;
    }
    internal void SelectionComplete() { if (Current == Stage.Selecting) Current = Stage.Idle; }
    internal void Failed() { if (Active) Current = Stage.Failed; }
    internal void Clear() { ticket = account = ""; CharacterId = 0; due = deadline = 0; Current = Stage.Idle; }
    internal static bool Recoverable(string reason) => reason is "peer_closed" or "receive_io_error" or
        "send_io_error" or "binary_send_io_error" or "path_send_io_error" or "keepalive_ack_timeout";
}
