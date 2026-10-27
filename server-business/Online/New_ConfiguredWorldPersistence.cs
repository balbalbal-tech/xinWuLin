using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Native/readonly adapter delegates unchanged to the old store; execution never instantiates it.
public interface INewConfiguredWorldPersistence:IDisposable
{
    NewConfiguredWorldPosition Position{get;}
    bool IsFaulted{get;}
    bool Authorize(string token);
    void Commit(NewConfiguredWorldPosition position);
}
public sealed class NewConfiguredNativePersistence(NewConfiguredWorldSave original):INewConfiguredWorldPersistence
{
    public NewConfiguredWorldPosition Position=>original.Position;
    public bool IsFaulted=>original.IsFaulted;
    public bool Authorize(string token)=>original.Authorize(token);
    public void Commit(NewConfiguredWorldPosition position)=>original.Commit(position);
    public void Dispose()=>original.Dispose();
}
