namespace Jianxia2.Client.Business;

/// <summary>Pure ordering gate. A post-draw alone can never admit a newly-created warning.
/// This proves callback ordering only, not human observation or continuous visibility.</summary>
internal sealed class NewWarningRenderTicket
{
    private long _revision, _preDrawRevision = -1, _frame, _armedFrame = -1;
    private bool _consumed;
    private ulong _creationFrame, _armedProcessFrame;
    internal long Revision => _revision;
    internal void Invalidate(ulong creationFrame = 0)
    { _creationFrame = creationFrame; checked { _revision++; } _preDrawRevision = -1; _armedFrame = -1; _consumed = false; }
    internal void PreDraw(bool eligible, ulong processFrame = ulong.MaxValue)
    {
        eligible = eligible && processFrame > _creationFrame;
        checked { _frame++; }
        _armedProcessFrame = processFrame;
        _preDrawRevision = eligible && !_consumed ? _revision : -1;
        _armedFrame = eligible && !_consumed ? _frame : -1;
    }
    internal bool PostDraw(bool eligible, ulong processFrame = ulong.MaxValue)
    {
        bool admit = eligible && processFrame == _armedProcessFrame && !_consumed && _armedFrame == _frame && _preDrawRevision == _revision;
        _preDrawRevision = -1; _armedFrame = -1;
        if (admit) _consumed = true;
        return admit;
    }
}
