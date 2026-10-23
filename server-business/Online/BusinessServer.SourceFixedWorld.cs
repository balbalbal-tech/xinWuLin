using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

namespace Jianxia2.BusinessHost;

public sealed partial class BusinessServer
{
    // Null means legacy dynamic-only client, never implicit fixed opt-in.
    private bool SourceFixedAuthentication(SourceFixedIdentity? identity)=>identity is null
        ?_sourceWorldStartup?.FixedWorldV2Mode!=true
        :SourceWorldEnabled&&_sourceWorldStartup?.FixedPublicContract?.Identity==identity;
    private static bool RefuseFixedSnapshot(out CreatureCreateBody? body,out string? refusal)
    {body=null;refusal="fixed_snapshot_not_negotiated";return false;}
    private void AppendFixedRosterFrames(Peer peer,MobileSelection selection,SourceWorldPopulation population,List<byte[]> frames)
    {
        if(peer.SourceFixedAccepted is not {} accepted)return;
        var contract=population.Startup.FixedPublicContract??throw new InvalidDataException("fixed_contract_missing");
        if(accepted!=contract.Identity)throw new InvalidDataException("fixed_contract_changed");
        var instances=population.FixedRoster(selection.Instance.MapId);
        var dynamicInstances=population.Roster(selection.Instance.MapId);
        if(checked(instances.Length+dynamicInstances.Length)>SourceFixedWire.MaximumInstances||
            instances.Select(i=>i.RuntimeUid).Intersect(dynamicInstances.Select(i=>i.RuntimeUid)).Any())
            throw new InvalidDataException("fixed_combined_roster_identity_or_capacity");
        string digest=SourceFixedWire.Digest(contract.Identity,population.WorldEpoch,peer.WholeSelectionEpoch,
            selection.Instance.Raw,contract.Templates,instances);
        int chunks=(instances.Length+SourceFixedWire.InstancesPerChunk-1)/SourceFixedWire.InstancesPerChunk;
        var begin=new SourceFixedRosterBegin(1,contract.Identity,population.WorldEpoch,peer.WholeSelectionEpoch,
            selection.Instance.Raw,instances.Length,chunks,digest,contract.Templates);
        SourceFixedWire.ValidateBegin(begin,accepted,selection.Instance.Raw);
        long total=0;
        void Add<T>(ushort opcode,T value)
        {
            byte[] payload=SourceFixedWire.Encode(value);total=checked(total+payload.Length);
            if(total>SourceFixedWire.MaximumRosterPayloadBytes)throw new InvalidDataException("fixed_roster_total_bytes");
            frames.Add(FrameCodec.Encode(opcode,payload));
        }
        Add(SourceFixedWire.RosterBegin,begin);
        for(int i=0;i<chunks;i++)
        {
            var chunk=new SourceFixedRosterChunk(1,population.WorldEpoch,peer.WholeSelectionEpoch,selection.Instance.Raw,i,
                instances.Skip(i*SourceFixedWire.InstancesPerChunk).Take(SourceFixedWire.InstancesPerChunk).ToArray());
            SourceFixedWire.ValidateChunk(chunk,begin,i);Add(SourceFixedWire.RosterChunk,chunk);
        }
        var commit=new SourceFixedRosterCommit(1,population.WorldEpoch,peer.WholeSelectionEpoch,selection.Instance.Raw,
            instances.Length,chunks,digest);
        Add(SourceFixedWire.RosterCommit,commit);
        SourceFixedWire.ValidateCommit(commit,begin,chunks,instances,total);
        // Both roster commits, including empty rosters, precede every initial create82.
        // The existing bounded delivery cursor covers this combined frame sequence.
    }
    private sealed partial class Peer
    {
        internal SourceFixedIdentity? SourceFixedAccepted;
        private bool SourceFixedRosterFrameAuthorized(byte[] frame,ushort opcode)=>
            ReferenceEquals(frame,sourceRosterAuthorizedFrame)&&SourceWorldAccepted is not null&&SourceFixedAccepted is not null&&
            MobileWorld is {Ready:true}&&opcode is SourceFixedWire.RosterBegin or SourceFixedWire.RosterChunk or SourceFixedWire.RosterCommit;
    }
}
