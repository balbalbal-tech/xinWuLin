namespace Jianxia2.Client.Business;

// Display only: exact server/control reasons, no inferred capacity or account identity.
public static class MobileLoginFeedback
{
    public static string Describe(string? reason) => reason switch
    {
        "mobile_account_already_in_world" => "当前账号已有其他角色在线。双客户端测试请使用不同账号。",
        "mobile_world_capacity" => "本测试人数已满，请等待在线角色退出世界后重试。",
        "mobile_bootstrap_character_unsupported" => "当前角色配置未受此启动模式支持，请核对配对的测试入口。",
        "mobile_session_replaced" => "当前连接已被本账号的新登录替代。双客户端测试请使用不同账号。",
        _ => string.IsNullOrEmpty(reason) ? "连接中断" :
            new string(reason.Where(c => !char.IsControl(c)).Take(160).ToArray())
    };
}

// One existing catalog request may rebuild the selector after its refusal notice.
// Display identity includes the current connection/authentication and selected role.
public readonly record struct MobileSelectionNoticeScope(Guid Facade, long Connection, long Authentication, uint Character);
public sealed class MobileSelectionRejectionNotice
{
    private MobileSelectionNoticeScope _scope;
    private string? _requestId, _message;
    public void Bind(MobileSelectionNoticeScope scope, string? catalogRequestId, string? message)
    {
        Clear();
        if (scope.Character == 0 || message is null || catalogRequestId is null) return;
        _scope = scope; _requestId = catalogRequestId; _message = message;
    }
    public string? Consume(MobileSelectionNoticeScope scope, string catalogRequestId)
    {
        if (_requestId != catalogRequestId) return null;
        string? message = _scope == scope ? _message : null; Clear(); return message;
    }
    public void Clear() { _scope = default; _requestId = _message = null; }
}
