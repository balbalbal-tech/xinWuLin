using Jianxia2.Server.GS.PlayerTaskStateBinding;
namespace Jianxia2.Server.GS.WalkStep;
public sealed partial class NewMobileRuntimeRegistry
{
    private sealed partial class Player
    {
        private Recovered_PlayerTaskStorage? taskStorage { get=>data!.TaskStorage; set=>data!.TaskStorage=value; }
        private New_PlayerSparseTaskReadBridge? taskReadBridge;
        private void ConstructTaskStorage()
        {
            taskStorage=Recovered_PlayerTaskStorage.Recovered_ConstructAt7e6104(checked(Address+0x68f8));
            // Count original constructor-known bytes; persisted-value permission
            // is a distinct sparse gate below, not inferred from these zeros.
            Mark(0x68f8,0x40802,true);Mark(0x68f8+0x40804,12,true);
        }
        internal void BindTaskReadBridge(Recovered_PlayerTaskConfiguration configuration,Func<int,int> readCurrent,IEnumerable<int> keys)
        {
            Live();if(taskStorage is null||taskReadBridge is not null||ConnectionRegistration is null)
                throw new InvalidOperationException("NEW registered fresh Player task binding required.");
            // NEW admission mapping of the later explicit enclosing-owner write;
            // it is not an eager part of7e6104 or proof of full Player construction.
            if(!data!.TaskOwnerBound)
            {taskStorage.Recovered_BindOwnerAt4d9512(Address);data.TaskOwnerBound=true;}
            object registration=ConnectionRegistration;
            int ReadUnderWrapper(int key)
            {
                Live();if(!ReferenceEquals(ConnectionRegistration,registration))throw new InvalidOperationException("NEW task registration revoked");
                int value=readCurrent(key);
                Live();if(!ReferenceEquals(ConnectionRegistration,registration))throw new InvalidOperationException("NEW task registration revoked");
                return value;
            }
            taskReadBridge=new(taskStorage,configuration,ReadUnderWrapper);
            foreach(int key in keys)taskReadBridge.ReadCurrent(key);
        }
        private bool TryReadTaskStorage(int offset,int width,out ulong value)
        {
            value=0;const int start=0x68f8,end=start+Recovered_PlayerTaskStorage.RepresentedExtent;
            if(offset>=end||offset+width<=start)return false;
            if(offset<start||offset+width>end)throw new InvalidOperationException("NEW read crosses task member.");
            if(taskStorage is null)throw new InvalidOperationException("NEW Player task unavailable.");
            int lastKey=-1;uint current=0;
            for(int i=0;i<width;i++)
            {
                int relative=offset+i-start;byte next;
                if(relative<0x40000)
                {
                    int key=relative/4;
                    if(key!=lastKey){current=unchecked((uint)(taskReadBridge??throw new InvalidOperationException("NEW task persisted value provider unavailable.")).ReadCurrent(key));lastKey=key;}
                    next=unchecked((byte)(current>>(8*(relative%4))));
                }
                else next=taskStorage.ObserveRelativeByte(relative)??throw new InvalidOperationException("NEW task source byte unknown.");
                value|=(ulong)next<<(8*i);
            }
            return true;
        }
        internal int InspectCurrentTaskValue(int key)
        {Live();return (taskReadBridge??throw new InvalidOperationException("NEW task persisted value provider unavailable.")).ReadWithoutMaterializing(key);}
        private void RetireTaskStorage(){taskReadBridge=null;taskStorage?.Dispose();taskStorage=null;}
    }
    public int InspectPlayerCurrentTaskValue(NewMobileRuntimeHandle handle,int key)
    {lock(gate)return ResolvePlayerBacking(handle).Player.InspectCurrentTaskValue(key);}
    public void BindPlayerTaskReadBridge(NewMobileRuntimeHandle handle,Recovered_PlayerTaskConfiguration configuration,Func<int,int> readCurrent,IEnumerable<int> initialKnownKeys)
    {
        ArgumentNullException.ThrowIfNull(initialKnownKeys);
        lock(gate){var e=ResolvePlayerBacking(handle);if(e.Published)throw new InvalidOperationException("NEW task binding must precede publication.");e.Player.BindTaskReadBridge(configuration,readCurrent,initialKnownKeys);}
    }
}
