using Jianxia2.Server.GS.Actors;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // NEW bounded actual NPC membership. Opt-in shared registries also register
    // ordinary roots in this same table. This is not the original GS allocator.
    private sealed class AvatarNpcReservation(NewMobileRuntimeRegistry registry,int index)
    {
        internal NewMobileRuntimeRegistry Registry=registry;
        internal readonly int Index=index;
        internal Recovered_NpcFreshConstruction? Root;
        internal string? Identity;
        internal uint SourceId;
        internal bool Ordinary;
    }
    private sealed class AvatarNpcPoolState
    {
        private readonly object gate;
        private readonly AvatarNpcReservation?[] members;
        internal bool HasOrdinaryOwner(NewMobileRuntimeRegistry registry)
        {RequireGate();return members.Any(x=>x?.Ordinary==true&&ReferenceEquals(x.Registry,registry));}
        internal int OrdinaryCount {get {RequireGate();return members.Count(x=>x?.Ordinary==true);}}
        internal int Count=>members.Length; // source-style exclusive upper bound, slot0 invalid
        internal bool HasReservations {get {RequireGate();return members.Any(x=>x is not null);}}
        internal AvatarNpcPoolState(object gate,NewMobilePopulationBudget populationBudget)
        {
            this.gate=gate??throw new ArgumentNullException(nameof(gate));
            ArgumentNullException.ThrowIfNull(populationBudget);
            members=new AvatarNpcReservation?[populationBudget.NpcSlotArrayLength];
        }
        internal AvatarNpcReservation Acquire(NewMobileRuntimeRegistry registry,int? preferredIndex=null)
        {
            RequireGate();ArgumentNullException.ThrowIfNull(registry);
            // Existing nonshared admission retains its established allocation order;
            // the index still becomes a real reservation in this independent table.
            if(preferredIndex is {} preferred)
            {
                if(preferred<=0||preferred>=members.Length||members[preferred] is not null)
                    throw new InvalidOperationException("Requested player-avatar NPC index is unavailable.");
                return members[preferred]=new AvatarNpcReservation(registry,preferred);
            }
            for(int i=1;i<members.Length;i++)
                if(members[i] is null)return members[i]=new AvatarNpcReservation(registry,i);
            throw new InvalidOperationException("Bounded shared player-avatar NPC pool is reserved or live.");
        }
        internal void Bind(AvatarNpcReservation reservation,NewMobileRuntimeRegistry registry,
            Recovered_NpcFreshConstruction root,string identity)
        {
            RequireExact(reservation,registry);ArgumentNullException.ThrowIfNull(root);ArgumentException.ThrowIfNullOrWhiteSpace(identity);
            if(reservation.Root is not null||reservation.Identity is not null||root.CurrentIndexAt0c!=reservation.Index||root.CurrentIdentityAt08==0)
                throw new InvalidOperationException("Exact unbound player-avatar NPC reservation required.");
            if(members.Any(x=>x?.Root is not null && x.SourceId==root.CurrentIdentityAt08))
                throw new InvalidOperationException("Duplicate live NPC source identity.");
            // Check every read before committing membership. No copy of the root.
            uint sourceId=root.CurrentIdentityAt08;
            reservation.Root=root;reservation.Identity=identity;reservation.SourceId=sourceId;
        }
        internal void Validate(AvatarNpcReservation reservation,NewMobileRuntimeRegistry registry,Recovered_NpcFreshConstruction root)
        {
            RequireExact(reservation,registry);
            if(!ReferenceEquals(reservation.Root,root)||reservation.Identity is null||root.CurrentIndexAt0c!=reservation.Index||root.CurrentIdentityAt08!=reservation.SourceId)
                throw new InvalidOperationException("Exact live player-avatar NPC membership required.");
        }
        internal Recovered_NpcFreshConstruction? Resolve(int index)
        {
            RequireGate();
            if(index<=0||index>=members.Length)return null;
            var member=members[index];
            if(member?.Root is not {} root)return null;
            Validate(member,member.Registry,root);return root;
        }
        internal string? IdentityAt(int index)
        {
            RequireGate();
            return Resolve(index) is null?null:members[index]!.Identity;
        }
        internal void ValidateTransfer(AvatarNpcReservation reservation,NewMobileRuntimeRegistry source,NewMobileRuntimeRegistry target,Recovered_NpcFreshConstruction root)
        {
            Validate(reservation,source,root);
            if(target.disposed||!ReferenceEquals(source.playerPoolState,target.playerPoolState)||!ReferenceEquals(target.playerPoolState?.AvatarNpcs,this))
                throw new InvalidOperationException("Exact shared avatar transfer owner required");
        }
        // Only after ValidateTransfer under this uninterrupted shared gate.
        internal void CommitValidatedTransfer(AvatarNpcReservation reservation,NewMobileRuntimeRegistry target)
        {reservation.Registry=target;}
        internal void Release(AvatarNpcReservation reservation,NewMobileRuntimeRegistry registry,Recovered_NpcFreshConstruction? expectedRoot)
        {
            RequireExact(reservation,registry);
            if(!ReferenceEquals(reservation.Root,expectedRoot))
                throw new InvalidOperationException("Exact player-avatar NPC root required for release.");
            // Terminal cleanup may already have disposed the root; do not read its
            // fields here. Exact reservation and root references prevent ABA release.
            members[reservation.Index]=null;
        }
        private void RequireExact(AvatarNpcReservation reservation,NewMobileRuntimeRegistry registry)
        {
            RequireGate();ArgumentNullException.ThrowIfNull(reservation);
            if(!ReferenceEquals(reservation.Registry,registry)||reservation.Index<=0||reservation.Index>=members.Length||!ReferenceEquals(members[reservation.Index],reservation))
                throw new InvalidOperationException("Exact player-avatar NPC reservation owner required.");
        }
        private void RequireGate()
        {if(!Monitor.IsEntered(gate))throw new InvalidOperationException("Shared player-avatar NPC pool gate required.");}
    }
}
