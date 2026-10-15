# Current Registry source-point reader

This is a NEW read-only bridge to the published finite source-point projection.
It is not native membership, native movement, a transfer plan, or commit authority.
There is no caller-coordinate argument and no caller-supplied calibration policy.

CreateSourcePointReader resolves the exact published, unfrozen registry handle,
then requires reference-equal actual Registry navigation, world.Navigation and
MobileMapDefinition. It creates the already-published finite25/8 policy. Under
the authority gate it validates the actual held root, live MetricSpatialBinding,
actual one-root membership dictionary, current MetricState position, navigation
walkability and original WOR location. The current metric lifetime must match
that exact handle's character/generation/selection epoch.

The reader fixes that handle/root/spatial-binding/epoch and chosen typedWorld.
Every Capture takes Registry gate then authority gate, repeats actual membership
and Metric reads, and rejects replacement/revoked bindings, mismatched navigation
or definition, frozen/stale handles and retired worlds. It returns root lifetime,
source ID, root identity, slot generation, actual opaque SpatialBindingLifetime, MetricLifetime and speed epoch, plus
the actual immutable current Metric snapshot and computed NEW source point.
No cached position is used as the current position. Out-of-WOR points explicitly
throw unsupported rather than returning a fabricated region or clamping.

Important boundary: the Registry previously has no native typedWorld membership.
The caller selects an actual live typedWorld with the exact navigation owner;
this reader fixes its identity for projection only. This does not establish that
original World/NPC/Player lists own that root. Multiple independently constructed
world sets can share one navigation object; matching navigation is not evidence
of native membership. Neither the returned record nor its retained identities is
a capability to apply a transfer. Any future commit must reread all current facts
under the same relevant gates, with a separate actual spatial/world binding.

The finite projection keeps the published NEW cross-version policy:25 uses the
existing(1607,2970) source anchor;8 pairs actual mobile portal115 arrival with GS
script(1594,3198). The latter pairing and scale/axis remain NEW. Fresh map8 spawn
is only read as a current state, not relabeled as an original arrival anchor.
Business mirrors, current client positions, root native location fields, queues,
receivers, known sets and AOI admission are untouched by this bridge.

Tests prepare/publish actual two-map Registries with their actual navigation and
WOR-backed typed worlds, then read their current MetricState through the bridge.
A real managed Core.Breathe acceptance feeds the existing Registry heartbeat and
walk path: a subsequent read follows the moved current point while the previous
snapshot remains historical. No original ELF is executed. Negative replacement
of the private spatial binding is test-only reflection, restored immediately;
there is no production rebind/test hook. Foreign world, stale handle, reselect,
old binding, and retired typedWorld cases reject. This is managed component
integration, not BusinessHost/TCP, native transfer, membership or visual testing.

Validation: driver74796 natural exit0; .NET8 Debug 0 warnings/errors;48 checks passed. Initial build failed because the isolated dependency tree omitted the already-published WorldSlotAllocation project; the dependency overlay was supplied and the successful build rerun. No production change was needed for that setup failure.
