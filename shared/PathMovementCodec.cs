using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

public static class PathMovementCodec
{
    private static readonly JsonSerializerOptions Json=new(){PropertyNamingPolicy=JsonNamingPolicy.CamelCase,
        UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=16,PropertyNameCaseInsensitive=false};
    public static Packet Encode(PathWireMessage message)
    {
        Validate(message);ushort op=Opcode(message.GetType());byte[] bytes=JsonSerializer.SerializeToUtf8Bytes(message,message.GetType(),Json);
        if(bytes.Length>PathMovementLimits.MaximumPayloadBytes)throw Bad("payload_budget");return new(op,bytes);
    }
    // Endpoint-specific entry points prevent a client from injecting a server
    // authority packet. Generic Decode is for tools/tests and trusted dispatch.
    public static PathWireMessage DecodeClientCommand(Packet packet)
    {
        if(packet.Opcode is not (PathMovementOp.Negotiate or PathMovementOp.Intent or PathMovementOp.Stop or PathMovementOp.Heartbeat))throw Bad("client_command_direction");
        return Decode(packet);
    }
    public static PathWireMessage DecodeServerUpdate(Packet packet)
    {
        if(packet.Opcode is PathMovementOp.Negotiate or PathMovementOp.Intent or PathMovementOp.Stop or PathMovementOp.Heartbeat)throw Bad("server_update_direction");
        return Decode(packet);
    }
    public static PathWireMessage Decode(Packet packet)
    {
        Type type=MessageType(packet.Opcode);
        if(packet.Payload.Length is 0 or >PathMovementLimits.MaximumPayloadBytes)throw Bad("payload_budget");
        try
        {
            using var document=JsonDocument.Parse(packet.Payload,new(){MaxDepth=16});CheckTree(document.RootElement);
            var message=(PathWireMessage?)JsonSerializer.Deserialize(packet.Payload,type,Json)??throw Bad("null_message");
            Validate(message);return message;
        }
        catch(JsonException e){throw new InvalidDataException("path_wire_json",e);}
    }
    public static bool TryDecode(Packet packet,out PathWireMessage? message)
    {try{message=Decode(packet);return true;}catch(Exception e)when(e is InvalidDataException or ArgumentException or OverflowException){message=null;return false;}}
    private static void CheckTree(JsonElement node)
    {
        if(node.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.Ordinal);foreach(var p in node.EnumerateObject()){if(!seen.Add(p.Name))throw Bad("duplicate_field");CheckTree(p.Value);}}
        else if(node.ValueKind==JsonValueKind.Array){if(node.GetArrayLength()>PathMovementLimits.MaximumPoints)throw Bad("array_budget");foreach(var v in node.EnumerateArray())CheckTree(v);}
    }
    private static ushort Opcode(Type t)=>t==typeof(PathReset)?PathMovementOp.Reset:t==typeof(PathHeartbeat)?PathMovementOp.Heartbeat:t==typeof(PathHeartbeatAck)?PathMovementOp.HeartbeatAck:t==typeof(PathNegotiate)?PathMovementOp.Negotiate:t==typeof(PathNegotiated)?PathMovementOp.Negotiated:
        t==typeof(PathIntent)?PathMovementOp.Intent:t==typeof(PathAccepted)?PathMovementOp.Accepted:t==typeof(PathCorrection)?PathMovementOp.Correction:
        t==typeof(PathStop)?PathMovementOp.Stop:t==typeof(PathStopped)?PathMovementOp.Stopped:t==typeof(PathRejected)?PathMovementOp.Rejected:throw Bad("message_type");
    private static Type MessageType(ushort op)=>op switch{PathMovementOp.Reset=>typeof(PathReset),PathMovementOp.Heartbeat=>typeof(PathHeartbeat),PathMovementOp.HeartbeatAck=>typeof(PathHeartbeatAck),PathMovementOp.Negotiate=>typeof(PathNegotiate),PathMovementOp.Negotiated=>typeof(PathNegotiated),
        PathMovementOp.Intent=>typeof(PathIntent),PathMovementOp.Accepted=>typeof(PathAccepted),PathMovementOp.Correction=>typeof(PathCorrection),
        PathMovementOp.Stop=>typeof(PathStop),PathMovementOp.Stopped=>typeof(PathStopped),PathMovementOp.Rejected=>typeof(PathRejected),_=>throw Bad("opcode")};
    public static void Validate(PathWireMessage m)
    {
        if(m is null||m.Version!=1||m.Binding is null||!Hex(m.RequestId,32))throw Bad("envelope");
        var b=m.Binding;bool negotiating=m is PathNegotiate or PathNegotiated;
        if(b.CharacterId==0||b.Generation<=0||!Hex(b.Session,32)||(!Hex(b.WorldEpoch,32)&&!(negotiating&&b.WorldEpoch==""))||
            b.GsMap!=100||b.ClientMap!=10025||b.Coordinates!=PathMovementLimits.Coordinates||!Hex(b.NavigationSemantics,64))throw Bad("binding");
        switch(m)
        {
            case PathReset r:
                Sequence(r.ServerSequence);if(r.CancelThroughInputSequence<0||r.CancelThroughInputSequence==long.MaxValue||!Code(r.Code)||r.Code.Length==0)throw Bad("reset");
                if(r.Cursor is not null){Cursor(r.Cursor);if(r.Cursor.ServerSequence!=r.ServerSequence)throw Bad("reset_cursor_sequence");}break;
            case PathHeartbeat h:
                if(h.LastAcknowledgedServerSequence<0||h.LastAcknowledgedServerSequence==long.MaxValue||h.LastInputSequence<0||h.LastInputSequence==long.MaxValue)throw Bad("heartbeat");break;
            case PathHeartbeatAck h:
                Sequence(h.ServerSequence);if(h.LastInputSequence<0||h.LastInputSequence==long.MaxValue||h.LeaseMilliseconds!=PathMovementLimits.LeaseMilliseconds)throw Bad("heartbeat_ack");break;
            case PathNegotiate n:if(n.RequestedMode!=PathMovementLimits.Mode||b.WorldEpoch!="")throw Bad("negotiate");break;
            case PathNegotiated n:
                if(!Code(n.Code)||n.Enabled&&(n.SelectedMode!=PathMovementLimits.Mode||n.Code!=""||!Hex(b.WorldEpoch,32))||
                    !n.Enabled&&(n.SelectedMode!="legacy"||n.Code.Length==0))throw Bad("negotiated");break;
            case PathIntent i:Sequence(i.InputSequence);if(i.LastAcknowledgedServerSequence<0||i.LastAcknowledgedServerSequence==long.MaxValue)throw Bad("ack_sequence");Point(i.Destination);break;
            case PathStop s:Sequence(s.InputSequence);Sequence(s.CancelThroughInputSequence);if(s.CancelThroughInputSequence!=s.InputSequence)throw Bad("stop_fence");break;
            case PathRejected r:
                Sequence(r.InputSequence);if(r.Cursor is null||!Code(r.Code)||r.Code.Length==0)throw Bad("rejected");Cursor(r.Cursor);break;
            case PathServerMessage s:
                Sequence(s.InputSequence);
                bool idleStop=s is PathStopped&&s.RouteId==""&&s.RouteGeneration==0;
                if(!idleStop){Sequence(s.RouteGeneration);if(!Hex(s.RouteId,32))throw Bad("route");}
                if(s.Cursor is null)throw Bad("route");Cursor(s.Cursor);
                if(s is PathAccepted a)ValidateAccepted(a);
                else if(s is PathStopped stopped){Sequence(stopped.CancelThroughInputSequence);if(stopped.CancelThroughInputSequence!=stopped.InputSequence||stopped.Cursor.Moving||!Code(stopped.Code))throw Bad("stopped");}
                break;
            default:throw Bad("type");
        }
    }
    private static void Cursor(PathAuthorityCursor c)
    {
        Sequence(c.ServerSequence);Sequence(c.PositionRevision);Sequence(c.SpeedEpoch);Point(c.Position);
        if(c.ServerTimeMilliseconds<0||c.ServerTimeMilliseconds==long.MaxValue||c.XQ16 is <65536 or >6553600000||c.YQ16 is <65536 or >6553600000||
            c.PathIndex is <0 or >PathMovementLimits.MaximumPoints||!double.IsFinite(c.SegmentDistance)||c.SegmentDistance<0||c.SegmentDistance>256||
            !double.IsFinite(c.Speed)||c.Speed<=0||c.Speed>PathMovementLimits.MaximumSpeed||c.Moving&&!c.Saved)throw Bad("cursor");
        double x=125.55599975585938+.32*(c.XQ16/65536d-1607),z=52.40060043334961-.16*(c.YQ16/65536d-2970);
        if(Math.Abs(c.Position.X-x)>.0001||Math.Abs(c.Position.Z-z)>.0001)throw Bad("cursor_projection");
    }
    private static void ValidateAccepted(PathAccepted a)
    {
        if(!a.Cursor.Saved||a.Points is null||a.Points.Length is <1 or >PathMovementLimits.MaximumPoints)throw Bad("path_points");Point(a.Destination);
        Point(a.Origin);double length=Distance(a.Origin,a.Points[0]);foreach(var p in a.Points)Point(p);for(int i=1;i<a.Points.Length;i++)length+=Distance(a.Points[i-1],a.Points[i]);
        if(length>PathMovementLimits.MaximumPathLength+1e-6||Distance(a.Points[^1],a.Destination)>.0001)throw Bad("path_budget_or_end");
        ValidateCursorOnPath(a.Cursor,new[]{a.Origin}.Concat(a.Points).ToArray());
    }
    public static void ValidateCursorOnPath(PathAuthorityCursor c,IReadOnlyList<PathPoint> points)
    {
        if(points.Count==0||c.PathIndex>=points.Count)throw Bad("path_index");
        var from=points[c.PathIndex];if(c.PathIndex==points.Count-1){if(c.Moving||c.SegmentDistance!=0||Distance(from,c.Position)>.0001)throw Bad("terminal_cursor");return;}
        var to=points[c.PathIndex+1];double length=Distance(from,to);
        if(c.SegmentDistance>length+1e-6)throw Bad("segment_progress");
        double u=length<=1e-9?0:c.SegmentDistance/length;
        var expected=new PathPoint{X=from.X+(to.X-from.X)*u,Z=from.Z+(to.Z-from.Z)*u};
        if(Distance(expected,c.Position)>.0001)throw Bad("cursor_not_on_path");
    }
    public static double Distance(PathPoint a,PathPoint b){double x=b.X-a.X,z=b.Z-a.Z;return Math.Sqrt(x*x+z*z);}
    private static void Point(PathPoint p){if(!double.IsFinite(p.X)||!double.IsFinite(p.Z)||Math.Abs(p.X)>100000||Math.Abs(p.Z)>100000)throw Bad("point");}
    private static void Sequence(long value){if(value<=0||value==long.MaxValue)throw Bad("sequence");}
    private static bool Hex(string? value,int count)=>value?.Length==count&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Code(string? code)=>code is not null&&code.Length<=64&&code.All(c=>c is >= 'a' and <= 'z' or >= '0' and <= '9' or '_');
    private static InvalidDataException Bad(string code)=>new("path_wire_"+code);
}
