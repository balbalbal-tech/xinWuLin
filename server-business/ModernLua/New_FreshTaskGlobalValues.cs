namespace Jianxia2.BusinessScripts;

// One fresh process-equivalent owner, shared by all script VMs in that owner.
// g_TaskGlobalValue BSS: 5000 signed I32 slots. This does not run autoexec.main.
public sealed class New_FreshTaskGlobalValues : IDisposable
{
    private readonly object _gate=new();
    private readonly int[] _values=new int[5000];
    private bool _disposed;
    internal int Access(bool write,int key,int value)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(key is <1 or >5000)throw new ArgumentOutOfRangeException(nameof(key));
            if(write)_values[key-1]=value;
            return _values[key-1];
        }
    }
    public void Dispose(){lock(_gate){_disposed=true;Array.Clear(_values);}}
}
