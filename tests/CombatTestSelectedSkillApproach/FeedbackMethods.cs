using Godot;
namespace Jianxia2.Client.Business;
public partial class BusinessMain
{
    internal sealed partial class Ui
    {
    // Identity is per logical notice write, including an equal-text write.
    private object _adventureNoticeWrite = new();
    public void SetAdventureNotice(string message, bool prominent = false)
    { WriteAdventureNotice(message, prominent); }
    public object WriteOwnedAdventureNotice(string message)
        => WriteAdventureNotice(message, false);
    public void ReplaceOwnedAdventureNotice(object token, string message)
    {
        // Do not introduce a synchronous UI callback into intent cancellation.
        // Recheck ownership at delivery, after any newer operation has written.
        Callable.From(() =>
        {
            if (GodotObject.IsInstanceValid(this) && Page == "adventure" && ReferenceEquals(_adventureNoticeWrite, token))
                SetAdventureNotice(message);
        }).CallDeferred();
    }
    private object WriteAdventureNotice(string message, bool prominent)
    {
        var token = new object(); _adventureNoticeWrite = token;
        AdventureNotice = message;
        if (Page != "adventure" || WantedEnvelopeProbeOnly) return token;
        _adventureHud?.SetText("$chatLabel", message);
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        var notice = _adventureHud?.Object("$chatLabel");
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        if (notice is not null) notice.TooltipText = message;
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        if (_status is not null && GodotObject.IsInstanceValid(_status)) _status.Text = message;
        if (!ReferenceEquals(_adventureNoticeWrite, token)) return token;
        if (prominent) ShowAdventureShortNotice(message);
        // Return this call's token, not a later reentrant writer's identity.
        return token;
    }
    }
}
