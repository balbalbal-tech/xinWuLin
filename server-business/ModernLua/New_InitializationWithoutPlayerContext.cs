namespace Jianxia2.BusinessScripts;

// Explicit construction-only absence of a current Player. This is not a pool
// containing synthetic Players, nor an account/character selected by a caller.
// The shared construction owner disposes it when this phase is no longer valid.
public sealed class New_InitializationWithoutPlayerContext : IDisposable
{
    private readonly object _gate=new();
    private bool _closed;
    internal void Require(int operation)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_closed,this);
            if(operation is not (1 or 2 or 3))throw new NotSupportedException("construction_player_operation");
        }
    }
    public void Dispose(){lock(_gate){_closed=true;}}
}
