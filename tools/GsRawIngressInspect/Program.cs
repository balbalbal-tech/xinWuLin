using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Server.GS;

// NEW own-peer loopback lifetime probe. It neither starts original GS nor accepts external clients.
try
{
    int count=4, capacity=256, queue=2, frames=4, seconds=10;
    var seen = new HashSet<string>(StringComparer.Ordinal);
    for(int i=0;i<args.Length;i+=2)
    {
        if(i+1>=args.Length || !seen.Add(args[i]) || !int.TryParse(args[i+1],out int value)) throw new ArgumentException("Options require unique integer values.");
        switch(args[i]) { case "--connections":count=value;break;case "--capacity":capacity=value;break;case "--queue":queue=value;break;case "--frames":frames=value;break;case "--timeout-seconds":seconds=value;break;default:throw new ArgumentException("Unknown option."); }
    }
    var profile=new Recovered_LoopbackIngressProfile(count,capacity,queue);
    if(frames<1||frames>64||seconds<1||seconds>60)throw new ArgumentException("NEW bounds: frames1..64; timeout-seconds1..60.");
    int accepted=0,observed=0,peak=0;bool listenerClosed=false,allStreamsClosed=false,localPoolReleased=false;
    var pairs=new List<(Socket Client,Socket Server,Recovered_RawIngressLease Lease)>();
    using var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(seconds));
    var listener=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
    var owner=new Recovered_RawIngressOwner(profile);
    try
    {
        listener.Bind(new IPEndPoint(IPAddress.Loopback,0));listener.Listen(count);
        var endpoint=(IPEndPoint)listener.LocalEndPoint!;
        for(int i=0;i<count;i++)
        {
            var client=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);Socket? server=null;
            try
            {
                await client.ConnectAsync(endpoint,deadline.Token);server=await listener.AcceptAsync(deadline.Token);
                if(!Equals(server.RemoteEndPoint,client.LocalEndPoint)||!Equals(server.LocalEndPoint,client.RemoteEndPoint))throw new IOException("Unexpected loopback peer interrupted own-peer probe.");
                if(owner.Recovered_TakeAcceptedLoopbackStream(server,0,out var lease)!=Recovered_RawIngressAcceptStatus.LocallyOwned)throw new InvalidOperationException("Probe registration refused.");
                pairs.Add((client,server,lease!));accepted++;peak=Math.Max(peak,owner.ActiveConnectionCount);
            }
            catch { client.Dispose();server?.Dispose();throw; }
        }
        foreach(var pair in pairs)
        {
            // Each synthetic envelope has the minimum valid structural size. Identify/payload are arbitrary unverified bytes.
            var data=new byte[frames*6];
            for(int i=0;i<frames;i++){BinaryPrimitives.WriteUInt32LittleEndian(data.AsSpan(i*6),6);data[i*6+4]=unchecked((byte)i);data[i*6+5]=unchecked((byte)(0xff-i));}
            int sent=0;while(sent<data.Length){int n=await pair.Client.SendAsync(data.AsMemory(sent),SocketFlags.None,deadline.Token);if(n==0)throw new IOException("Own-peer send stopped.");sent+=n;}
            int peerObserved=0;
            while(peerObserved<frames)
            {
                var status=await owner.Recovered_ReceiveAsync(pair.Lease,pair.Server,deadline.Token);
                if(status.Status is not(Recovered_RawIngressIoStatus.BytesBuffered or Recovered_RawIngressIoStatus.UnverifiedEnvelopesAvailable or Recovered_RawIngressIoStatus.Backpressure))throw new IOException("Probe receive terminated: "+status.Status);
                while(owner.Recovered_TryDequeue(pair.Lease,pair.Server,out var observation)==Recovered_RawIngressIoStatus.UnverifiedEnvelopesAvailable)
                {
                    if(observation is null||peerObserved>=frames||!observation.UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(data.AsSpan(peerObserved*6,6)))throw new InvalidDataException("Own-peer raw byte mismatch.");
                    if(observation.AuthenticationEstablished||observation.UnverifiedEnvelope.IsApplicationDispatchAllowed||observation.UnverifiedEnvelope.IsPayloadDecoded||observation.UnverifiedEnvelope.IsIdentifyVerified)throw new InvalidDataException("Unexpected trust promotion.");
                    peerObserved++;observed++;
                }
            }
            pair.Client.Shutdown(SocketShutdown.Send);
            var eof=await owner.Recovered_ReceiveAsync(pair.Lease,pair.Server,deadline.Token);
            if(eof.Status!=Recovered_RawIngressIoStatus.EndOfStreamClosed)throw new IOException("Expected own-peer EOF.");
        }
    }
    finally
    {
        owner.Dispose();listener.Dispose();foreach(var pair in pairs){pair.Client.Dispose();pair.Server.Dispose();}
        listenerClosed=listener.SafeHandle.IsClosed;allStreamsClosed=pairs.All(p=>p.Client.SafeHandle.IsClosed&&p.Server.SafeHandle.IsClosed);localPoolReleased=owner.ActiveConnectionCount==0;
    }
    // No external payloads are logged. Cleanup is complete before writing even if output subsequently fails.
    Console.WriteLine(JsonSerializer.Serialize(new { Probe="NEW_LOOPBACK_RAW_INGRESS_ONLY",Profile=new { profile.ConnectionLimit,profile.EnvelopeCapacity,profile.QueuedEnvelopeLimit,profile.MaximumQueuedBytesPerConnection,profile.MaximumOwnedByteArrayPayload },ActualAcceptedConnections=accepted,PeakActualOwnedConnections=peak,UnverifiedEnvelopesObserved=observed,ListenerClosed=listenerClosed,AllOwnedStreamsClosed=allStreamsClosed,LocalPoolReleased=localPoolReleased,NativeExecuted=false,AuthenticationEstablished=false,NativeDisconnectCompleted=false,ServerReady=false }));
    return 0;
}
catch(Exception e) when(e is ArgumentException or IOException or SocketException or OperationCanceledException or InvalidOperationException)
{
    Console.Error.WriteLine("Raw ingress probe stopped: "+e.GetType().Name+": "+e.Message);return 2;
}
