using Jianxia2.Shared.ConfiguredWorld;

namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>One NEW map-entry owner. All callbacks require the map epoch and entity generation.</summary>
public sealed class NewConfiguredPopulationSession : IDisposable
{
    private sealed class Slot(NewConfiguredEntity entity)
    {
        internal readonly NewConfiguredEntity Entity=entity;
        internal long Generation=1;
        internal bool Alive=true;
        internal long? DiedAt;
    }
    private readonly object gate=new();
    private readonly TimeProvider time;
    private readonly Dictionary<uint,Slot> slots;
    private long revision=1;
    private bool closed;
    public uint ClientMapId {get;}
    public long MapEpoch {get;}
    public int Count {get{lock(gate)return slots.Count;}}
    public bool IsClosed {get{lock(gate)return closed;}}
    private NewConfiguredPopulationSession(IReadOnlyList<NewConfiguredEntity> entities,uint map,long epoch,TimeProvider time)
    {
        if(epoch<1||entities.Count>NewConfiguredPopulationContract.MaximumEntitiesPerMap)throw new InvalidDataException("configured_population_session_budget_or_epoch");
        ClientMapId=map;MapEpoch=epoch;this.time=time;
        slots=entities.ToDictionary(x=>x.EntityId,x=>new Slot(x));
    }
    public static NewConfiguredPopulationSession Create(NewConfiguredPopulationCatalog catalog,uint map,long epoch,TimeProvider? time=null)
    {ArgumentNullException.ThrowIfNull(catalog);return new(catalog.GetMap(map),map,epoch,time??TimeProvider.System);}
    public NewConfiguredPopulationSnapshot Snapshot()
    {
        lock(gate)
        {
            RequireOpen();
            return new(ClientMapId,MapEpoch,revision,slots.Values.OrderBy(s=>s.Entity.EntityId).Select(s=>new NewConfiguredEntityState(s.Entity,s.Generation,s.Alive)).ToArray());
        }
    }
    // This lifecycle hook does not authorize combat damage or rewards. The caller must validate combat first.
    public bool TryMarkDead(long mapEpoch,uint entityId,long generation)
    {
        lock(gate)
        {
            if(closed||mapEpoch!=MapEpoch||!slots.TryGetValue(entityId,out var slot)||slot.Generation!=generation||!slot.Alive||!slot.Entity.IsMonster)return false;
            slot.Alive=false;slot.DiedAt=time.GetTimestamp();revision=checked(revision+1);return true;
        }
    }
    public int Tick(long mapEpoch)
    {
        lock(gate)
        {
            if(closed||mapEpoch!=MapEpoch)return 0;
            int restored=0;long now=time.GetTimestamp();
            foreach(var slot in slots.Values)
            {
                if(slot.Alive||!slot.Entity.IsMonster||!slot.Entity.Respawn||slot.DiedAt is not long died||time.GetElapsedTime(died,now).TotalSeconds<NewConfiguredPopulationContract.RespawnSeconds)continue;
                slot.Generation=checked(slot.Generation+1);slot.Alive=true;slot.DiedAt=null;restored++;
            }
            if(restored>0)revision=checked(revision+1);
            return restored;
        }
    }
    public void Dispose(){lock(gate){if(closed)return;closed=true;slots.Clear();revision=checked(revision+1);}}
    private void RequireOpen(){if(closed)throw new ObjectDisposedException(nameof(NewConfiguredPopulationSession));}
}
