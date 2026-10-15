using System.Buffers.Binary;
using System.Collections;
namespace Jianxia2.Server.GS.WalkStep;

public sealed partial class NewMobileRuntimeRegistry
{
    // NEW opaque-address namespace, independent of source ID, peer ID and GUID.
    // Persistent per-owned-slot address. Each admission still receives a new wrapper.
    private static long nextPlayerAddress=0x1000000000000000;
    public const int NewPlayerRepresentedExtent=0x92e90; // inspected native array stride
    private static ulong AllocatePlayerAddress()
    {
        while(true)
        {
            long prior=Interlocked.Read(ref nextPlayerAddress);
            long next=checked(prior+0x100000);
            if(Interlocked.CompareExchange(ref nextPlayerAddress,next,prior)==prior)return checked((ulong)prior);
        }
    }
    private sealed partial class Player
    {
        private readonly int legacyIndex;
        // Idle-only compatibility state; Metric getters never use this fallback.
        private readonly uint legacyFlags8721C=0;
        private readonly byte[]? bytes;
        private readonly BitArray? known; // one bit/byte, never one object/byte
        private bool retired;
        private readonly OwnedPlayerSlot? ownedSlot;
        private readonly NewOwnedPlayerData.Lease? dataLease;
        private readonly PlayerData? data;
        private int knownByteCount { get=>data!.KnownByteCount; set=>data!.KnownByteCount=value; }
        internal readonly ulong Address;
        internal object? ConnectionRegistration;
        internal Player(int index,bool canonical,OwnedPlayerSlot? slot=null)
        {
            legacyIndex=index;
            if(!canonical)return; // legacy idle projection has no new raw interface
            ownedSlot=slot??throw new InvalidOperationException("NEW actual owned Player slot required");
            Address=slot.Address;dataLease=slot.Claim(this);data=slot.Children!;bytes=dataLease.Bytes(this);known=dataLease.Known(this);
            try
            {
            ConstructScriptMenuStorage();
            ConstructCompanionStorage();
            ConstructTeamStorage();
            ConstructEventSwitchStorage();
            ConstructMissionStorage();
            ConstructCheckerStorage();
            ConstructLocalQueueStorage();
            ConstructTaskStorage();
            ConstructSaveOwnerStorage();
            ConstructStatus6838Storage();
            // NEW admission reset on the persistent owned slot: the source ctor
            // 4d964d and cleanup 4db6e4 both write -1; checker-owner reset does not.
            // This remains mutable same-P storage, never a per-tick constant.
            Put32(0x8731c,uint.MaxValue);
            // Supported NEW admission subset of explicit constructor stores:
            // 4d952b / 4d96af / 4d97bf / 4d9b87. Byte neighbors stay unknown.
            Put32(0xb0,0);Put8(0xbc,1);Put8(0x144,0);Put32(0x300,uint.MaxValue);
            // NEW metric admission mapping of actual pool membership. This does
            // not claim execution of 4d9010/4dacd6/4dcf06 or their earlier calls.
            Put32(0x0c,checked((uint)index));Put32(0x5f60,checked((uint)index));Put32(0x5fb8,checked((uint)index));
            // Existing explicit metric-profile observations now share this store.
            foreach(int offset in new[]{0x6008,0x6010,0x8720c,0x8721c})Put32(offset,0);
            }
            catch{RetireCanonical();throw;}
        }
        internal int Index=>bytes is null?legacyIndex:unchecked((int)Read(0x0c,4));
        internal int Active=>bytes is null?1:Index;
        internal int Field6008=>bytes is null?0:unchecked((int)Read(0x6008,4));
        internal int Field6010=>bytes is null?0:unchecked((int)Read(0x6010,4));
        internal uint Flags8720C=>bytes is null?0:checked((uint)Read(0x8720c,4));
        internal uint Flags8721C=>bytes is null?legacyFlags8721C:checked((uint)Read(0x8721c,4));
        internal uint Control5B20=>bytes is null?0:checked((uint)Read(0x5b20,4));
        internal uint Control5B24=>bytes is null?0:checked((uint)Read(0x5b24,4));
        // Legacy idle projection only; canonical Players read the source-known byte.
        internal byte Companion=>bytes is null?(byte)255:checked((byte)Read(0x5b2c,1));
        private void Live()
        {if(bytes is null||known is null||retired||dataLease is null)throw new InvalidOperationException("NEW metric Player backing is unavailable or retired.");dataLease.RequireCurrent(this);}
        private void Range(int offset,int width)
        {Live();if(offset<0||width<1||offset>NewPlayerRepresentedExtent-width)throw new ArgumentOutOfRangeException(nameof(offset));}
        private void Mark(int offset,int width,bool value)
        {for(int i=offset;i<offset+width;i++){if(known![i]!=value)knownByteCount+=value?1:-1;known[i]=value;}}
        private void Put8(int offset,byte value)
        {Range(offset,1);bytes![offset]=value;Mark(offset,1,true);}
        private void Put32(int offset,uint value)
        {Range(offset,4);BinaryPrimitives.WriteUInt32LittleEndian(bytes!.AsSpan(offset,4),value);Mark(offset,4,true);}
        private void Put64(int offset,ulong value)
        {Range(offset,8);BinaryPrimitives.WriteUInt64LittleEndian(bytes!.AsSpan(offset,8),value);Mark(offset,8,true);}
        internal void NewBindNpc(int npcIndex,ulong npcAddress)
        {
            Live();if(npcIndex<=0||npcAddress==0||known![0x178])throw new InvalidOperationException("NEW exact NPC association required once.");
            Put32(0x178,checked((uint)npcIndex));Put64(0x180,npcAddress);
        }
        internal void BindConnection(object registration,int link)
        {
            ArgumentNullException.ThrowIfNull(registration);Live();
            if(link<0||link>=1800||ConnectionRegistration is not null)throw new InvalidOperationException("NEW connection already bound or outside source-link domain.");
            Put32(0x2fc,checked((uint)link));ConnectionRegistration=registration;
        }
        internal void UnbindConnection(object registration)
        {
            Live();if(!ReferenceEquals(ConnectionRegistration,registration))throw new InvalidOperationException("NEW exact connection registration required.");
            ConnectionRegistration=null;Mark(0x2fc,4,false);
        }
        internal ulong Read(int offset,int width)
        {
            Range(offset,width);
            if(offset<0x300&&offset+width>0x2fc&&ConnectionRegistration is null)
                throw new InvalidOperationException("NEW Player link is unreadable before successful registration.");
            if(TryReadTaskStorage(offset,width,out ulong taskValue))return taskValue;
            ulong value=0;
            for(int i=0;i<width;i++)
            {if(!known![offset+i])throw new InvalidOperationException("NEW Player source byte is unknown.");value|=(ulong)(TryReadScriptMenuByte(offset+i,out byte scriptByte)?scriptByte:TryReadQueueLinkByte(offset+i,out byte liveLink)?liveLink:bytes![offset+i])<<(8*i);}
            return value;
        }
        internal ulong ReadAbsolute(ulong address,int width)
        {
            Live();if(address<Address||address>checked(Address+(ulong)NewPlayerRepresentedExtent-(ulong)width))throw new ArgumentOutOfRangeException(nameof(address));
            return Read(checked((int)(address-Address)),width);
        }
        internal int KnownCount(){Live();return knownByteCount;}
        internal void RetireCanonical()
        {
            if(bytes is null||retired)return;
            dataLease!.RequireCurrent(this); // destruction must never run through a stale wrapper
            ResetPairedNpcIdentity(); // source 4dbadd, before this wrapper is revoked
            retired=true;ConnectionRegistration=null; // revoke wrapper before any child cleanup
            RetireEventSwitchStorage();
            try {RetireMissionStorage();}
            finally {try {RetireTaskStorage();}
                finally {try {RetireLocalQueueStorage();}
                    finally {knownByteCount=0;ownedSlot!.Release(this);}}}
        }
    }
    private Entry ResolvePlayerBacking(NewMobileRuntimeHandle handle,bool published=false)
    {
        if(!IsMetric)throw new InvalidOperationException("NEW Player backing is metric-profile only; idle projection is not a canonical Player.");
        var e=Resolve(handle,published);if(e.Frozen)throw new InvalidOperationException("NEW Player backing is frozen.");return e;
    }
    public NewMobilePlayerBackingInspection InspectPlayerBacking(NewMobileRuntimeHandle handle)
    {
        lock(gate)
        {
            var e=ResolvePlayerBacking(handle);var p=e.Player;
            return new(p,p.Address,e.Root,e.Topology,p.Index,e.NpcPoolIndex,handle.SlotGeneration,
                NewPlayerRepresentedExtent,p.KnownCount(),p.ConnectionRegistration is not null);
        }
    }
    public byte ReadPlayer8(NewMobileRuntimeHandle handle,ulong address)
    {lock(gate)return checked((byte)ResolvePlayerBacking(handle).Player.ReadAbsolute(address,1));}
    public ushort ReadPlayer16(NewMobileRuntimeHandle handle,ulong address)
    {lock(gate)return checked((ushort)ResolvePlayerBacking(handle).Player.ReadAbsolute(address,2));}
    public uint ReadPlayer32(NewMobileRuntimeHandle handle,ulong address)
    {lock(gate)return checked((uint)ResolvePlayerBacking(handle).Player.ReadAbsolute(address,4));}
    public ulong ReadPlayer64(NewMobileRuntimeHandle handle,ulong address)
    {lock(gate)return ResolvePlayerBacking(handle).Player.ReadAbsolute(address,8);}
    // Trusted admission owner supplies its actual lease identity, never just a link.
    // GS does not authenticate the opaque Peer object; BusinessHost owns that gate.
    public void BindPlayerConnection(NewMobileRuntimeHandle handle,object registration,int link)
    {
        lock(gate){var e=ResolvePlayerBacking(handle);if(e.Published)throw new InvalidOperationException("NEW bind must precede runtime publication.");e.Player.BindConnection(registration,link);}
    }
    public void UnbindPlayerConnection(NewMobileRuntimeHandle handle,object registration)
    {lock(gate){if(!IsMetric)throw new InvalidOperationException("NEW metric connection required.");Resolve(handle,false).Player.UnbindConnection(registration);}}
    public bool IsPlayerConnectionCurrent(NewMobileRuntimeHandle handle,object registration,int link)
    {
        lock(gate)
        {
            var e=ResolvePlayerBacking(handle,true);
            return ReferenceEquals(e.Player.ConnectionRegistration,registration)&&unchecked((int)e.Player.Read(0x2fc,4))==link;
        }
    }
}
