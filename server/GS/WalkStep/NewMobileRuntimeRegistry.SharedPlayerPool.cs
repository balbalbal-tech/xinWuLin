using Jianxia2.MobileMetric;
using Jianxia2.Server.GS.CheckerRouting;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // Explicit NEW finite shared Player pool. It is not the original global 1800
    // pool and does not transfer NPCs, Player wrappers, regions or authorizations.
    public sealed class SharedPlayerPool : IDisposable
    {
        private readonly PlayerPoolState state;
        public SharedPlayerPool(int capacity=2,int ordinaryNpcCapacity=0)=>state=new(capacity,true,ordinaryNpcCapacity);
        // Capacity-only opt-in. Existing Host/profile constructors still use Legacy.
        public SharedPlayerPool(NewMobilePopulationBudget populationBudget)=>state=new(populationBudget,true);
        public NewMobilePopulationBudget PopulationBudget=>state.PopulationBudget;
        public NewMobileRuntimeRegistry CreateRegistry(MetricNavigation navigation,int rootCapacity=2,Func<uint>? readSaveOwnerFrame=null)
        {
            lock(state.Gate)
            {
                state.RequireLive();
                return new(navigation,NewMobileAdmissionMode.MetricRepeatedV1,rootCapacity,readSaveOwnerFrame,state);
            }
        }
        public void Dispose()
        {
            lock(state.Gate)
            {
                if(state.Disposed)return;
                if(state.Registries!=0||state.Reservations.Any(x=>x is not null)||state.AvatarNpcs.HasReservations)
                    throw new InvalidOperationException("Shared Player pool still has registry owners or reservations");
                state.Disposed=true;
            }
        }
    }
    private sealed class PlayerReservation(NewMobileRuntimeRegistry registry,int index)
    {
        internal NewMobileRuntimeRegistry Registry=registry;
        internal readonly int Index=index;
    }
    private sealed class PlayerPoolState
    {
        internal readonly object Gate=new();
        internal readonly AvatarNpcPoolState AvatarNpcs;
        internal readonly OwnedPlayerSlot?[] Slots;
        internal readonly Player?[] Players;
        internal readonly PlayerReservation?[] Reservations;
        internal readonly Recovered_LoadedPlayerPool Pool;
        internal readonly bool Shared;
        internal int Registries;
        internal bool Disposed;
        internal readonly int OrdinaryNpcCapacity;
        internal readonly NewMobilePopulationBudget PopulationBudget;
        internal PlayerPoolState(int capacity,bool shared,int ordinaryNpcCapacity=0)
            :this(LegacyBudget(capacity,ordinaryNpcCapacity),shared) { }
        private static NewMobilePopulationBudget LegacyBudget(int capacity,int ordinaryNpcCapacity)
        {
            if(capacity is <1 or >NewMobilePopulationBudget.MaximumPlayers)throw new ArgumentOutOfRangeException(nameof(capacity));
            return NewMobilePopulationBudget.Legacy(capacity,ordinaryNpcCapacity);
        }
        internal PlayerPoolState(NewMobilePopulationBudget populationBudget,bool shared)
        {
            PopulationBudget=populationBudget??throw new ArgumentNullException(nameof(populationBudget));
            if(!shared&&populationBudget.OrdinaryNpcCapacity!=0)throw new ArgumentOutOfRangeException("ordinaryNpcCapacity");
            int capacity=populationBudget.PlayerCapacity,count=populationBudget.PlayerSlotArrayLength;
            OrdinaryNpcCapacity=populationBudget.OrdinaryNpcCapacity;AvatarNpcs=new(Gate,populationBudget);Shared=shared;
            Slots=new OwnedPlayerSlot?[count];Players=new Player?[count];Reservations=new PlayerReservation?[count];
            var addresses=new ulong[count];
            for(int i=1;i<=capacity;i++){Slots[i]=new();addresses[i]=Slots[i]!.Address;}
            Pool=new(count,count,addresses);
        }
        internal void RequireLive(){ObjectDisposedException.ThrowIf(Disposed,this);}
        internal PlayerReservation Acquire(NewMobileRuntimeRegistry registry)
        {
            RequireGate();RequireLive();
            int index=Pool.Acquire(out _);
            if(index==0)throw new InvalidOperationException("Bounded Player pool is reserved or live");
            try
            {
                if(Reservations[index] is not null||Players[index] is not null)throw new InvalidOperationException("Player pool reservation mismatch");
                return Reservations[index]=new PlayerReservation(registry,index);
            }
            catch{Pool.Release(index);throw;}
        }
        internal void Validate(PlayerReservation reservation,NewMobileRuntimeRegistry registry,Player? player)
        {
            RequireGate();RequireLive();int index=reservation.Index;
            if(!ReferenceEquals(reservation.Registry,registry)||index<=0||index>=Reservations.Length||
               !ReferenceEquals(Reservations[index],reservation)||!ReferenceEquals(Players[index],player))
                throw new InvalidOperationException("Exact Player reservation owner required");
        }
        internal void ValidateTransfer(PlayerReservation reservation,NewMobileRuntimeRegistry source,NewMobileRuntimeRegistry target,Player previous)
        {
            Validate(reservation,source,previous);
            if(!ReferenceEquals(target.playerPoolState,this)||target.disposed)
                throw new InvalidOperationException("Exact shared Player transfer owner required");
        }
        // Only after ValidateTransfer under this uninterrupted shared gate.
        internal void CommitValidatedTransfer(PlayerReservation reservation,NewMobileRuntimeRegistry target,Player replacement)
        {reservation.Registry=target;Players[reservation.Index]=replacement;}
        internal void Release(PlayerReservation reservation,NewMobileRuntimeRegistry registry)
        {
            Validate(reservation,registry,null);
            if(!Pool.Release(reservation.Index))throw new InvalidOperationException("Player pool membership missing");
            Reservations[reservation.Index]=null;
        }
        private void RequireGate(){if(!Monitor.IsEntered(Gate))throw new InvalidOperationException("Shared Player pool gate required");}
    }
    private int FindAvailableRootSlot()
    {
        for(int i=1;i<roots.Length;i++)if(roots[i] is null&&rootSlots[i] is null&&!incomingTransfers.ContainsKey(i))return i;
        throw new InvalidOperationException("Bounded root registry is reserved or live");
    }
}
