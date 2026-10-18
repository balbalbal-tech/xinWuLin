namespace Jianxia2.Client.Networking.MobileBootstrap;

// NEW presentation-only adapter. Reads actual request/fence state; it never sends,
// clears a safety fence, samples randomness or interprets a timeout as a rejection.
// The caller resets this finite notice state when the client/map scope changes.
public sealed class MobileNpcRequestFeedback
{
    public const string Waiting = "正在等待 NPC 请求的服务器回复，请勿重复选择。";
    public const string UnknownResult = "NPC 请求尚未收到完成回复，结果未知。请等待服务器回复，或返回角色列表再进入；不会自动重发。";
    public const string TimedOut = "NPC 请求等待超时，结果未知。请等待服务器回复，或返回角色列表再进入；不会自动重发。";
    private ulong? _lastWaiting, _lastUnconfirmed;

    public string? Observe(MobileNpcDialogueSnapshot snapshot)
    {
        if (snapshot.AwaitingRetiredCompletion && snapshot.RetiredSequence is { } retired)
        {
            if (_lastUnconfirmed == retired) return null;
            _lastUnconfirmed = retired;
            return snapshot.CompletedSequence == retired && !snapshot.EndOfResponse && snapshot.Error == 1
                ? TimedOut : UnknownResult;
        }
        if (snapshot.Pending && snapshot.PendingSequence is { } pending && _lastWaiting != pending)
        { _lastWaiting = pending; return Waiting; }
        return null;
    }
    public void Reset() { _lastWaiting = _lastUnconfirmed = null; }
}
