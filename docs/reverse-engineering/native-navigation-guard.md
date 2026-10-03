# Native navigation authority guard

Follow-up to compressed-native checkpoint 03ae4c014b4441c90b7edf4b1078b459d9922de8.

A published source map is identified by its root `sourceCommit` provenance.
If its adjacent `navigation.json.gz` is missing, the server now rejects it with
`native_navigation_sidecar_missing`. It cannot silently become an older road
MeshCollider map. Invalid gzip and a non-native sidecar are also rejected.
Synthetic triangle fixtures without source provenance remain usable. The focused
regression fixture explicitly labels its geometry `test-triangle-fixture`.

Fresh component checks (six assertions):

1. Explicit triangle fixture still loads
2. Source-provenance map without native sidecar fails closed
3. Corrupt gzip does not fall back to road triangles
4. Triangle JSON cannot masquerade as a native sidecar
5. Actual source 10001 compressed native geometry still loads
6. A compressed 65-MiB expansion exceeds the shared 64-MiB bound and is rejected

Run:

    dotnet run --project tests/NativeNavigationGuard -- client/assets/maps/10001_wulingmeng/navigation.json.gz

This test compiles the actual server adapter against shared navigation, without
invented TCP replies or copying a substitute adapter. All 29 maps / 73,287 native
polygons / 145 source paths / 515 shared assertions also pass after this guard.

After the guard, the current integrated server/tests build also passed with zero
warnings/errors; the four navigation TCP scenarios repeated successfully (347
assertions: destination/swept safety, real source map, forced detour, 29-map world).
