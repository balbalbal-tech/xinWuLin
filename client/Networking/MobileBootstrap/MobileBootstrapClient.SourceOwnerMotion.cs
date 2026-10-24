using Jianxia2.Shared.SourceWorld;
using LegacyPacket = Jianxia2.Shared.Packet;

namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileBootstrapClient
{
    private readonly bool _sourceOwnerMotionRequested = Environment.GetEnvironmentVariable("SOURCE_OWNER_MOTION_V1") == "1";
    private bool RequestSourceOwnerMotion => EnableSingleMapPlayer ? EnableSingleMapOwnerMotion : EnableSourceWorld && _sourceOwnerMotionRequested;
    private bool _sourceOwnerMotionAccepted;
    private int _sourceOwnerMotionAcceptedVersion;
    private int RequestedSourceOwnerMotionVersion => EnableSingleMapOwnerProgress ? 2 : RequestSourceOwnerMotion ? 1 : 0;
    private double SourceOwnerSegmentMetres()
    {
        if(EnableSingleMapOwnerMotion)return SourceSingleMapPlayerContract.AuthoritativeSegmentMetres;
        string? raw=Environment.GetEnvironmentVariable("SOURCE_OWNER_MOTION_SEGMENT_METRES");
        if(string.IsNullOrEmpty(raw))return SourceOwnerMotionClient.DefaultSegmentMetres;
        if(!double.TryParse(raw,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out double value)||
            !double.IsFinite(value)||value<.25||value>SourceOwnerMotionClient.MaximumSegmentMetres)
            throw new InvalidDataException("owner_motion_segment_metres");
        return value;
    }
    private bool TryReceiveSourceOwnerMotion(LegacyPacket packet)
    {
        if(packet.Opcode is not (SourceOwnerMotionWire.Scope or SourceOwnerMotionWire.Terminal or SourceOwnerProgressCodec.Opcode))return false;
        if(packet.Payload.Length is <1 or >128)throw new InvalidDataException("owner_motion_control_size");
        if(Phase==MobileBootstrapPhase.Leaving)return true;
        if(!_sourceOwnerMotionAccepted||(EnableSingleMapOwnerMotion?!SingleMapPlayerAccepted:!EnableSourceWorld||!SourceWorldAccepted)||!WorldOwnerCurrent||
            Phase!=MobileBootstrapPhase.InMap||EnteredMap is null||RepeatedPath is null)
            throw new InvalidDataException("owner_motion_control_scope");
        if(packet.Opcode==SourceOwnerMotionWire.Scope)
        {
            var scope=SourceOwnerMotionCodec.DecodeScope(packet.Payload);
            if(scope.Hero!=HeroGuid.Raw||scope.Instance!=EnteredMap.InstanceGuid.Raw)
                throw new InvalidDataException("owner_motion_control_identity");
            RepeatedPath.InstallSourceOwnerMotion(scope,SourceOwnerSegmentMetres(),EnableSingleMapOwnerProgress);
        }
        else if(packet.Opcode==SourceOwnerProgressCodec.Opcode)
        {
            if(!EnableSingleMapOwnerProgress||_sourceOwnerMotionAcceptedVersion!=2)throw new InvalidDataException("owner_progress_unnegotiated");
            RepeatedPath.ApplySourceOwnerProgress(SourceOwnerProgressCodec.Decode(packet.Payload));
        }
        else if(RepeatedPath.ApplySourceOwnerTerminal(SourceOwnerMotionCodec.DecodeTerminal(packet.Payload)))QueueRepeatedBatch();
        return true;
    }
}
