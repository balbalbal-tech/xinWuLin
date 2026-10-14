using System.Buffers.Binary;
using Jianxia2.MobileAttributeProtocol;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Server.GS.CheckerComposition;
using Jianxia2.Server.GS.CheckerDrain;
using Jianxia2.Server.GS.CheckerRouting;
using Jianxia2.Server.GS.InplaceAttributeCallers;
using Jianxia2.Server.GS.RelationVectorBinding;
using Jianxia2.Server.GS.Slot7RelationCaller;
using MobilePacket = Jianxia2.MobileWorldProtocol.Packet;

namespace Jianxia2.BusinessHost;

// NEW test admission only. No wire opcode can construct/consume this envelope.
// Reference identities are opaque managed lifetimes, never claimed native pointers.
internal sealed class OwnerHpAdmissionEnvelope
{
    internal readonly object Host, Peer, Selection;
    internal readonly uint Character;
    internal readonly long Link;
    internal readonly ObjGuid Hero;
    internal bool Consumed;
    internal OwnerHpAdmissionEnvelope(object host,object peer,object selection,uint character,long link,ObjGuid hero)
        =>(Host,Peer,Selection,Character,Link,Hero)=(host,peer,selection,character,link,hero);
}
internal sealed record OwnerHpAdmissionResult(string Profile,CheckerTickOutcome? Outcome,int Slot,int PendingCount,
    uint CacheHp,byte[]? NativePacket,string[] Trace);

public sealed partial class BusinessServer
{
    private OwnerHpAdmissionFixture? _ownerHpLastFixture;
    internal string OwnerHpAdmissionStatus=>_mobileOptions?.EnableOwnerHpAdmission==true
        ?"NEW server-only owner HP wire test fixture; not live Player scheduling or combat":"disabled";
    internal OwnerHpAdmissionResult? OwnerHpAdmissionDiagnostics
    {get{lock(_gate)return _ownerHpLastFixture?.Snapshot();}}

    internal OwnerHpAdmissionEnvelope CaptureOwnerHpAdmission(uint characterId)
    {
        lock(_gate)
        {
            ObjectDisposedException.ThrowIf(_disposed,this);
            if(_mobileOptions?.EnableOwnerHpAdmission!=true)throw new InvalidOperationException("owner_hp_fixture_disabled");
            if(!_selected.TryGetValue(characterId,out long link)||!_peers.TryGetValue(link,out var peer)||
                !MobileAuthority(peer)||peer.Stop.IsCancellationRequested||peer.MobileWorld is not{Ready:true,OwnerHpAdmission:true} selection)
                throw new InvalidOperationException("owner_hp_fixture_requires_ready_owner");
            return new(this,peer,selection,characterId,link,selection.Hero);
        }
    }
    private Peer ValidateOwnerHpEnvelope(OwnerHpAdmissionEnvelope envelope)
    {
        ObjectDisposedException.ThrowIf(_disposed,this);
        if(_mobileOptions?.EnableOwnerHpAdmission!=true||!ReferenceEquals(envelope.Host,this)||
            !_selected.TryGetValue(envelope.Character,out long link)||link!=envelope.Link||
            !_peers.TryGetValue(link,out var peer)||!ReferenceEquals(peer,envelope.Peer)||peer.Stop.IsCancellationRequested||
            !MobileAuthority(peer)||peer.MobileWorld is not{Ready:true,OwnerHpAdmission:true} selection||
            !ReferenceEquals(selection,envelope.Selection)||selection.Character!=envelope.Character||selection.Hero!=envelope.Hero)
            throw new InvalidOperationException("owner_hp_fixture_stale_envelope");
        return peer;
    }
    // One supplied fixture opportunity only. No timer, synthetic Player Visit,
    // persistence or network input reaches this method. Consume even on failure.
    internal OwnerHpAdmissionResult RunOwnerHpAdmissionFixture(OwnerHpAdmissionEnvelope envelope,uint hp=75)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        lock(_gate)
        {
            if(envelope.Consumed)throw new InvalidOperationException("owner_hp_fixture_envelope_used");
            envelope.Consumed=true;
            _=ValidateOwnerHpEnvelope(envelope);
            int link=checked((int)envelope.Link);
            var fixture=new OwnerHpAdmissionFixture(link,envelope.Hero,hp,packet=>
            {
                // Exact same gate as retirement and enqueue. No deferred callback.
                var peer=ValidateOwnerHpEnvelope(envelope);
                SendMobile(peer,packet);
                return 0; // Normal return is NOT an ACK or a delivery guarantee.
            });
            _ownerHpLastFixture=fixture;
            fixture.RunOnce();
            return fixture.Snapshot();
        }
    }
}

// Fixture addresses and every known input below are explicitly synthetic. They
// are never bindings to BusinessStore, native allocations or a real Player state.
internal sealed class OwnerHpAdmissionFixture:IRecovered_CheckerRawMemory,IExternal_CheckerRoutingBoundaries
{
    internal const ulong Player=0x100000,Npc=0x200000,Global=0x300000,Function=0x400000;
    internal const ulong NpcPool=0x500000,PlayerPool=0x510000,NpcTable=0x520000,PlayerTable=0x530000,Sender=0x600000;
    internal const uint RawNpcId=0x11223344,InitialHp=100;
    internal const ulong HpAddress=Npc+0x1c0+4*2;
    internal readonly byte[] Checker=new byte[448];
    private readonly Dictionary<(ulong Address,int Width),ulong> _known=new();
    private readonly Dictionary<(ulong Address,int Width),Queue<ulong>> _observations=new();
    internal readonly List<string> Trace=[];
    private readonly int _link;
    private readonly ObjGuid _hero;
    private readonly Func<MobilePacket,int> _send;
    private readonly Recovered_CheckerComposition _checker;
    internal byte[]? NativePacket {get;private set;}
    internal CheckerTickOutcome? Outcome {get;private set;}
    internal OwnerHpAdmissionFixture(int link,ObjGuid hero,uint hp,Func<MobilePacket,int> send)
    {
        _link=link;_hero=hero;_send=send??throw new ArgumentNullException(nameof(send));
        // Explicit test entry at slot1. All cache fields other than HP, pending slots/count
        // and relation header are declared zero fixture values. No unknown live byte
        // receives a default. Default method dispatch is supplied by the published
        // composition, not a claim of native member-pointer initialization.
        // This is not a constructor/reset recovery.
        BinaryPrimitives.WriteInt32LittleEndian(Checker.AsSpan(0xa0),1);
        BinaryPrimitives.WriteUInt32LittleEndian(Checker.AsSpan(0xb0),InitialHp);
        BinaryPrimitives.WriteUInt64LittleEndian(Checker.AsSpan(0x1a0),Player);
        Put64(Recovered_CheckerRoutingSource.GlobalVariableGot,Global);
        Put64(Recovered_CheckerRoutingSource.GlobalFunctionGot,Function);
        Put64(Global+0x12a9e8,NpcPool);Put64(Global+0x12a9e0,PlayerPool);Put64(Global+0x130b20,Sender);
        Put64(NpcPool,NpcTable);Put32(NpcPool+8,2);Put64(NpcTable+8,Npc);
        Put64(PlayerPool,PlayerTable);Put32(PlayerPool+8,2);Put64(PlayerTable+8,Player);
        Put32(Player+0x178,1);Put32(Player+0x2fc,unchecked((uint)link));Put32(Player+0x87180,0);
        Put32(Npc+8,RawNpcId);Put32(Npc+0x138,0x200);Put32(Npc+0x13c,1);Put64(Npc+0x1800,0);
        Put32(HpAddress,hp);
        foreach(int index in new[]{0x0f,0x04,0x03,0x17,0x44})Put32(Npc+0x1c0+checked((ulong)index*4),0);
        // Empty test relation arena/header is explicit and never visited at slot1.
        var arena=new New_RelationArena(0,1,ReadOnlySpan<byte>.Empty);
        var records=new Recovered_RecordStore(Array.Empty<(byte[],int)>(),0,Array.Empty<ulong?>(),new Dictionary<ulong,Recovered_RelationRecord>());
        _checker=new(Checker,1,arena,this,this,records,new Recovered_RelationState(),
            n=>throw new InvalidOperationException("owner_hp_fixture_excess_pending:"+n));
    }
    internal OwnerHpAdmissionResult Snapshot()=>new("NEW owner-HP source-checker test fixture",Outcome,
        BinaryPrimitives.ReadInt32LittleEndian(Checker.AsSpan(0xa0)),unchecked((sbyte)Checker[0x1bc]),
        BinaryPrimitives.ReadUInt32LittleEndian(Checker.AsSpan(0xb0)),NativePacket?.ToArray(),Trace.ToArray());
    internal void RunOnce(){Trace.Add("run-once");Outcome=_checker.RunOnce();Trace.Add("normal-return");}
    internal void Put32(ulong address,uint value)=>_known[(address,4)]=value;
    internal void Put64(ulong address,ulong value)=>_known[(address,8)]=value;
    internal void Forget(ulong address,int width)=>_known.Remove((address,width));
    internal void Observe32(ulong address,params uint[] values)=>_observations[(address,4)]=new(values.Select(v=>(ulong)v));
    internal void Observe64(ulong address,params ulong[] values)=>_observations[(address,8)]=new(values);
    private ulong Read(ulong address,int width)
    {
        Trace.Add($"r{width}:{address:x}");
        if(_observations.TryGetValue((address,width),out var queue)&&queue.Count>0)return queue.Dequeue();
        if(_known.TryGetValue((address,width),out ulong value))return value;
        throw new InvalidOperationException($"owner_hp_fixture_unknown_read:{width}:{address:x}");
    }
    public byte Read8(ulong address)=>checked((byte)Read(address,1));
    public ushort Read16(ulong address)=>checked((ushort)Read(address,2));
    public uint Read32(ulong address)=>checked((uint)Read(address,4));
    public ulong Read64(ulong address)=>Read(address,8);
    public int DirectSender130b20(ulong sender,int link,ReadOnlySpan<byte> packet,int length)
    {
        NativePacket=packet.ToArray();
        Trace.Add($"sender:{sender:x}:{link}:slot={Snapshot().Slot}:count={Snapshot().PendingCount}");
        MobilePacket mobile=ProjectNativeHp(sender,link,packet,length,_link,_hero);
        int result=_send(mobile);
        Trace.Add("sender-normal:"+result);
        return result;
    }
    public void Aoi64844a(ulong command,ulong npc,Span<byte> packet,int length,int budget)
        =>throw new InvalidOperationException("owner_hp_fixture_forbids_aoi");
    internal static MobilePacket ProjectNativeHp(ulong sender,int link,ReadOnlySpan<byte> packet,int length,int expectedLink,ObjGuid hero)
    {
        if(hero.TypeId!=11||hero.Uid==0)throw new InvalidOperationException("owner_hp_fixture_requires_registered_hero");
        if(sender!=Sender||link!=expectedLink)throw new InvalidOperationException("owner_hp_fixture_sender_identity");
        if(length!=17||packet.Length!=length||packet[0]!=0x34||BinaryPrimitives.ReadUInt32LittleEndian(packet[1..])!=16||
            BinaryPrimitives.ReadUInt32LittleEndian(packet[5..])!=RawNpcId||
            BinaryPrimitives.ReadUInt16LittleEndian(packet[9..])!=0x12||BinaryPrimitives.ReadUInt16LittleEndian(packet[13..])!=0x13)
            throw new InvalidDataException("owner_hp_fixture_requires_exact_hp_pair_group");
        uint hp=((uint)BinaryPrimitives.ReadUInt16LittleEndian(packet[11..])<<16)|BinaryPrimitives.ReadUInt16LittleEndian(packet[15..]);
        if(hp>int.MaxValue)throw new InvalidDataException("owner_hp_fixture_hp_signedness_domain");
        // HeroCreateBody is established by the capture's ready owner selection.
        return AttributeCodec.Encode(AttributeCodec.CreateMasked(85,hero,ObjectPropertyType.Hero,[new AttributeValue(3,hp)]));
    }
}
