using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // Exact reservation token, shared by construction, sampling, death and retirement.
    internal sealed class OrdinaryNpcMembership
    {
        private readonly NewMobileRuntimeRegistry registry;
        private readonly AvatarNpcReservation reservation;
        internal object Gate=>registry.gate;
        internal int Index=>reservation.Index;
        internal int Count=>registry.playerPoolState!.AvatarNpcs.Count;
        private OrdinaryNpcMembership(NewMobileRuntimeRegistry registry,AvatarNpcReservation reservation)
        {this.registry=registry;this.reservation=reservation;}
        internal void Bind(Recovered_NpcFreshConstruction root,string identity)
        {lock(Gate)registry.playerPoolState!.AvatarNpcs.Bind(reservation,registry,root,identity);}
        internal bool Resolves(Recovered_NpcFreshConstruction root)
        {lock(Gate){var pool=registry.playerPoolState!.AvatarNpcs;pool.Validate(reservation,registry,root);return ReferenceEquals(pool.Resolve(Index),root)&&pool.Resolve(0) is null;}}
        internal void Release()
        {lock(Gate)registry.playerPoolState!.AvatarNpcs.Release(reservation,registry,reservation.Root);}
        internal static OrdinaryNpcMembership? Acquire(NewMobileRuntimeRegistry registry)
        {
            lock(registry.gate)
            {
                ObjectDisposedException.ThrowIf(registry.disposed,registry);
                var state=registry.playerPoolState;
                if(state is null||state.OrdinaryNpcCapacity==0)return null;
                state.RequireLive();
                if(state.AvatarNpcs.OrdinaryCount>=state.OrdinaryNpcCapacity)
                    throw new InvalidOperationException("Bounded ordinary NPC capacity exhausted.");
                var reservation=state.AvatarNpcs.Acquire(registry);reservation.Ordinary=true;
                return new(registry,reservation);
            }
        }
    }
    internal OrdinaryNpcMembership? NewAcquireOrdinaryNpc()=>OrdinaryNpcMembership.Acquire(this);
    // Diagnostic reads the same table that actual avatar/ordinary admission consumes.
    public object? InspectActualNpcPoolRoot(int index)
    {lock(gate){ObjectDisposedException.ThrowIf(disposed,this);return playerPoolState?.AvatarNpcs.Resolve(index);}}
}
