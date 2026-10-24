# Owned Stream transport seam

NEW internal, unauthenticated transport-only entry points. Host allocates the peer, enforces initialization/disposal/shutdown/capacity, and uses the existing dispatch, authentication and character lifecycle. Client uses the existing binary FrameCodec, send lock, receive queues and generation leases. Production TCP still uses TcpClient, NoDelay and GetStream. No listener is started by this test.

Build `dotnet build tests/OwnedStreamTransport/OwnedStreamTransport.csproj -c Release -m:1 -p:UseSharedCompilation=false`. Run the resulting Jianxia2.BusinessHost.Tests.dll with four absolute paths: original business script-data directory; maps package; a nonexistent fresh save directory; original adventure navigation. Native business Lua library must be available as for ordinary Host tests. This uses only new test accounts/saves; never point it at an existing save.

34 checks cover real framed registration, creation catalog, character creation, selection, disconnect/login/reselection, receive-generation rejection, cancellation, bounded writer replacement, capacity, invalid capability, disposal and cancellation faults. Test-only bounded duplex streams use distinct paired endpoints. A single endpoint cannot be registered twice within either component; giving the identical endpoint to both components is invalid caller usage.

Scope: no TCP listener integration run, no original GS executable, no GUI, no mobile scheduler start, no world-epoch/NPC-distance claim, no authentication or business identity injection. This prerequisite does not enable a map profile or bypass its startup approval.
