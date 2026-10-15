namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // Exists only for one synchronous heartbeat under the shared Registry gate.
    private sealed class ActualCompanionStopSource(NewMobileRuntimeRegistry registry,Entry entry):IExternal_CompanionStopPrefix
    {
        private Player? resolved;
        private void Check()
        {
            if(!System.Threading.Monitor.IsEntered(registry.gate))throw new InvalidOperationException("Shared Player gate required.");
            if(!ReferenceEquals(registry.Resolve(entry.Handle),entry))throw new InvalidOperationException("Exact current Player entry required.");
        }
        public uint ReadNpc32(int offset)
        {Check();if(offset is not (0x138 or 0x13c or 8))throw new InvalidOperationException("Prefix read exceeded.");return entry.Root.ReadKnownDword(offset);}
        public ulong ResolvePlayer4d4f3c(int index)
        {
            Check();ulong address=registry.ownedPlayerPool!.Find(index);
            if(address==0)return 0;
            if(index<=0||index>=registry.players.Length||registry.players[index] is not {} player||player.Address!=address)
                throw new InvalidOperationException("Actual loaded Player backing has no current lease.");
            var reservation=registry.playerPoolState!.Reservations[index]??throw new InvalidOperationException("Player reservation missing.");
            registry.playerPoolState.Validate(reservation,reservation.Registry,player);
            if(!ReferenceEquals(player,entry.Player))throw new InvalidOperationException("NPC owner differs from exact Player.");
            _=player.Index;resolved=player;return address;
        }
        private Player Exact(ulong address)
        {Check();return resolved is {} p&&p.Address==address?p:throw new InvalidOperationException("Prefix Player was not actually resolved.");}
        public byte ReadPlayer8(ulong player,int offset)=>checked((byte)Exact(player).Read(offset,1));
        public uint ReadPlayer32(ulong player,int offset)=>checked((uint)Exact(player).Read(offset,4));
    }
}
